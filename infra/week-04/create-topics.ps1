$ErrorActionPreference = 'Stop'
$compose = Join-Path $PSScriptRoot 'compose.yaml'
$topics = 'booking.reserved', 'payment.succeeded', 'payment.failed', 'booking.expired', 'ticket.issued'
foreach ($topic in $topics) {
    foreach ($name in @($topic, "$topic.DLT")) {
        docker compose -f $compose exec -T kafka /opt/kafka/bin/kafka-topics.sh --bootstrap-server kafka:29092 --create --if-not-exists --topic $name --partitions 3 --replication-factor 1
        if ($LASTEXITCODE -ne 0) { throw "Không thể tạo topic $name" }
    }
}
