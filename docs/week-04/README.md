# Tuần 4 · Thiết kế dữ liệu đặt vé

[Báo cáo thiết kế](week-4.docx) giải thích mô hình thực thể, cách định tuyến đơn, hợp đồng Redis/Kafka, chỉ mục vector và kế hoạch dữ liệu tổng hợp. [Tệp draw.io](so-do-tuan-4.drawio) có bốn trang gồm ERD của DB chính và shard, sơ đồ lớp đặt vé và sơ đồ lớp dữ liệu AI. [Cấu hình hạ tầng](../../infra/week-04/compose.yaml) và [mã migration EF Core](../../infra/week-04/migrations/) dùng riêng cho Tuần 4.

## Sơ đồ thiết kế

### ERD của cơ sở dữ liệu chính

![Quan hệ giữa tài khoản, sự kiện và các bảng dữ liệu AI trong ticketing_main](images/erd-main.png)

### ERD của shard đơn hàng

![Quan hệ giữa hạng vé, đơn hàng, thanh toán và vé trên mỗi shard](images/erd-shard.png)

### Sơ đồ lớp tài khoản và đặt vé

![Các lớp người dùng, sự kiện, hạng vé, đơn hàng, thanh toán và vé](images/uml-core.png)

### Sơ đồ lớp dữ liệu AI

![Các lớp tương tác, lịch sử bán vé, tài liệu tri thức và đoạn văn có vector](images/uml-ai.png)

## Chạy lại trên Windows

Từ thư mục gốc repository, dùng PowerShell, Docker Compose và .NET SDK 10. Cấu hình dùng PostgreSQL 16 trên ba cổng 55440–55442, Redis trên 56379 và Kafka trên 59092. Các cổng chỉ lắng nghe ở loopback. Kafka dùng KRaft một broker, ba partition mỗi topic và một bản sao. Năm dịch vụ dùng volume của project `ticketing-week04`.

Tệp cục bộ `infra/week-04/.env` lưu mật khẩu cho các volume hiện tại và đã được Git bỏ qua. Khối lệnh sau đọc lại mật khẩu đó. Trên máy mới có volume trống, khối lệnh tạo mật khẩu ngẫu nhiên cho lần khởi tạo đầu tiên. Khi chuyển volume sang máy khác, mang theo mật khẩu tương ứng.

```powershell
$configPath = 'infra/week-04/.env'
if (-not (Test-Path -LiteralPath $configPath)) {
    $bytes = New-Object byte[] 32
    $rng = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $rng.GetBytes($bytes) } finally { $rng.Dispose() }
    $secret = [BitConverter]::ToString($bytes).Replace('-', '')
    Set-Content -LiteralPath $configPath -Value "WEEK4_PG_PASSWORD=$secret" -Encoding ascii
}
$setting = Get-Content -LiteralPath $configPath | Where-Object { $_ -match '^WEEK4_PG_PASSWORD=' }
$env:WEEK4_PG_PASSWORD = $setting.Substring('WEEK4_PG_PASSWORD='.Length)
$compose = 'infra/week-04/compose.yaml'
docker compose -f $compose config --quiet
docker compose -f $compose up -d --wait main shard0 shard1 redis kafka
dotnet run --project infra/week-04/migrations -- apply
& ./infra/week-04/create-topics.ps1
& ./infra/week-04/verify.ps1
```

Lần chạy đầu có thể tải image còn thiếu. Trong môi trường đã có đủ image, thêm `--pull never` vào lệnh `up` để dùng bản trên máy. Cả migration lẫn lệnh tạo topic đều chạy lại được. Nếu một shard tạm ngưng, khởi động lại shard đó rồi chạy lại migration. EF sẽ đọc lịch sử riêng của từng DB.

## Kiểm tra và dừng

`verify.ps1` kiểm tra bảng và migration, kiểu `vector(1024)`, chỉ mục HNSW cosine, khóa duy nhất của lượt đặt và mã vé, Redis PING và cấu hình của năm topic nghiệp vụ cùng năm topic DLT. Lệnh dưới đây xem trạng thái và dừng đúng nhóm dịch vụ Tuần 4. Docker giữ volume khi dừng.

```powershell
docker compose -f $compose ps
docker compose -f $compose stop
docker compose -f $compose ps -a
docker volume ls --filter label=com.docker.compose.project=ticketing-week04
```

Để đối chiếu model với migration sau khi chỉnh thiết kế, dùng công cụ `dotnet-ef` phiên bản 10 và chạy:

```powershell
dotnet build infra/week-04/migrations
dotnet ef migrations has-pending-model-changes --project infra/week-04/migrations --context MainContext
dotnet ef migrations has-pending-model-changes --project infra/week-04/migrations --context ShardContext
```
