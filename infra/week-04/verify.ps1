# Chạy sau migration và create-topics.ps1. Các truy vấn chỉ đọc metadata.
$ErrorActionPreference = 'Stop'
$compose = Join-Path $PSScriptRoot 'compose.yaml'
function Assert-DatabaseCheck([string]$Service, [string]$Query) {
    $result = docker compose -f $compose exec -T $Service psql -X -U ticketing -d "ticketing_$Service" -At -v ON_ERROR_STOP=1 -c $Query
    if ($LASTEXITCODE -ne 0 -or $result -ne 't') { throw "Kiểm tra schema thất bại tại $Service" }
    Write-Host "$Service OK"
}
Assert-DatabaseCheck main @'
SELECT (SELECT count(*) FROM "__EFMigrationsHistory" WHERE "MigrationId" LIKE '%_InitialMain') = 1
   AND to_regclass('public.users') IS NOT NULL AND to_regclass('public.events') IS NOT NULL
   AND to_regclass('ai.interactions') IS NOT NULL AND to_regclass('ai.sales_history') IS NOT NULL
   AND to_regclass('ai.kb_documents') IS NOT NULL
   AND (SELECT format_type(atttypid, atttypmod) FROM pg_attribute
        WHERE attrelid = 'ai.kb_chunks'::regclass AND attname = 'embedding') = 'vector(1024)'
   AND EXISTS (SELECT FROM pg_indexes WHERE schemaname = 'ai' AND tablename = 'kb_chunks'
               AND indexdef LIKE '%USING hnsw (embedding vector_cosine_ops)%');
'@
$shardQuery = @'
SELECT (SELECT count(*) FROM "__EFMigrationsHistory" WHERE "MigrationId" LIKE '%_InitialShard') = 1
   AND to_regclass('public.ticket_types') IS NOT NULL AND to_regclass('public.payments') IS NOT NULL
   AND EXISTS (SELECT FROM pg_indexes WHERE tablename = 'orders' AND indexdef LIKE 'CREATE UNIQUE INDEX% (booking_id)')
   AND EXISTS (SELECT FROM pg_indexes WHERE tablename = 'tickets' AND indexdef LIKE 'CREATE UNIQUE INDEX% (code)');
'@
Assert-DatabaseCheck shard0 $shardQuery
Assert-DatabaseCheck shard1 $shardQuery
$pong = docker compose -f $compose exec -T redis redis-cli PING
if ($LASTEXITCODE -ne 0 -or $pong -ne 'PONG') { throw 'Redis PING thất bại' }
Write-Host 'Redis PONG'
$descriptions = docker compose -f $compose exec -T kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server kafka:29092 --describe
if ($LASTEXITCODE -ne 0) { throw 'Kafka không trả về metadata' }
foreach ($topic in 'booking.reserved', 'payment.succeeded', 'payment.failed', 'booking.expired', 'ticket.issued') {
    foreach ($name in @($topic, "$topic.DLT")) {
        $pattern = 'Topic:\s+' + [regex]::Escape($name) + '\s+.*PartitionCount:\s*3\s+ReplicationFactor:\s*1\b'
        if (-not ($descriptions -match $pattern)) { throw "Thiếu hoặc sai cấu hình topic $name" }
    }
}
Write-Host 'Kafka OK (10 topic, 3 partition/topic, replication factor 1)'
