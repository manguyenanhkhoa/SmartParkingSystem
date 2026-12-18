# SmartParking — triển khai Oracle Cloud VPS + Azure SQL + Docker + HTTPS

Tài liệu này được tạo dựa trên source đa project trong `SmartParking.sln` (Domain,
Application, Infrastructure, Web, Tests). Ứng dụng dùng EF Core SQL Server.
Không chuyển sang PostgreSQL hoặc MongoDB.

## 0. Kiến trúc triển khai

- Oracle Cloud Ubuntu ARM64 VPS: chạy ứng dụng ASP.NET Core .NET 8 trong Docker.
- Azure SQL Database: cơ sở dữ liệu tương thích SQL Server.
- Caddy: reverse proxy và tự xin/gia hạn chứng chỉ HTTPS.
- Cổng public trên VPS: TCP 22 (giới hạn IP quản trị), TCP 80 và TCP 443.
- Không public cổng 8080 hoặc 1433.

**Lưu ý chi phí:** Oracle Always Free và Azure SQL Free phụ thuộc điều kiện tài khoản,
khu vực, dung lượng/compute miễn phí, quota và khả năng cấp phát. Không đảm bảo luôn
có tài nguyên miễn phí hoặc không phát sinh phí. Kiểm tra giá/offer hiển thị trong
chính tài khoản trước khi tạo tài nguyên; đặt cảnh báo ngân sách. Azure SQL Free
offer (nếu tài khoản đủ điều kiện) có giới hạn compute và dung lượng, không phải
cam kết SLA production.

## 1. Những thay đổi đã chuẩn bị trong source

- Dockerfile build đúng project `src/SmartParking.Web/SmartParking.Web.csproj`
  và các project được tham chiếu.
- Docker image được build trên kiến trúc máy chủ; trên Oracle Ampere A1 sẽ build
  và chạy Linux ARM64 native.
- Thêm endpoint kiểm tra tình trạng `/healthz` (anonymous).
- Docker Compose chạy Web và Caddy; không chạy SQL Server container trên ARM VPS.
- Cấu hình bí mật lấy từ `.env`, không nhúng connection string/JWT key vào image.
- Không sửa nghiệp vụ, giao diện, entity hay seed data.

## 2. Chuẩn bị Azure SQL Database

1. Tạo Azure SQL logical server và database mới. Nếu muốn dùng Free offer, chọn
   offer miễn phí ngay lúc tạo database nếu Azure Portal hiển thị và tài khoản đủ
   điều kiện.
2. Tạo database tên `SmartParkingDb` (hoặc đổi `Initial Catalog` trong connection
   string cho khớp).
3. Tạo SQL authentication user riêng cho ứng dụng.
4. Vì source hiện chưa có EF Core migration files, `DbSeeder.InitializeAsync`
   dùng `EnsureCreatedAsync()` khi database chưa có migrations. Do đó hãy dùng
   **database mới, đang trống**. Không trỏ vào database hiện có có bảng/dữ liệu
   cần giữ lại.
5. Trong SQL server Networking/Firewall, cho phép địa chỉ IPv4 public của VPS.
   Không mở SQL 1433 ra toàn Internet.
6. Sao chép ADO.NET connection string. Dạng tham khảo:

   `Server=tcp:<server>.database.windows.net,1433;Initial Catalog=SmartParkingDb;Persist Security Info=False;User ID=<user>;Password=<password>;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;`

User ứng dụng cần quyền tạo bảng/index khi khởi tạo lần đầu (ví dụ `db_owner`
cho demo ban đầu). Sau khi tạo schema, có thể giảm quyền theo chính sách bảo mật.

`DbSeeder` tự khởi tạo schema và dữ liệu demo khi bảng Roles chưa có dữ liệu.
Không chạy nhiều bản app cùng lúc trong lần khởi tạo đầu tiên.

## 3. Tạo VPS Oracle Cloud

1. Tạo Ubuntu 22.04/24.04 VM với shape Ampere A1 ARM64 nếu tài khoản còn quota.
2. Gán public IPv4 tĩnh/ephemeral phù hợp và giữ lại địa chỉ này.
3. Trong VCN Security List hoặc Network Security Group, cho phép:
   - TCP 22: chỉ IP quản trị của bạn.
   - TCP 80: `0.0.0.0/0` và `::/0` để Caddy nhận HTTP/Let's Encrypt.
   - TCP 443: `0.0.0.0/0` và `::/0`.
   - Không mở 8080, 1433.
4. SSH vào máy:

   `ssh ubuntu@<VPS_PUBLIC_IP>`

Free capacity có thể không có ở mọi region/thời điểm. Không chọn VM AMD 1 GB RAM để
chạy SQL Server container; kiến trúc này dùng Azure SQL bên ngoài VPS.

## 4. Cài Docker trên Ubuntu

Chạy trên VPS:

```bash
sudo apt-get update
sudo apt-get install -y ca-certificates curl
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc
echo "deb [arch=$(dpkg --print-architecture) signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu $(. /etc/os-release && echo "$VERSION_CODENAME") stable" | sudo tee /etc/apt/sources.list.d/docker.list > /dev/null
sudo apt-get update
sudo apt-get install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin
sudo usermod -aG docker "$USER"
```

Thoát SSH rồi đăng nhập lại để group `docker` có hiệu lực. Kiểm tra:

```bash
docker --version
docker compose version
```

## 5. Đưa source lên VPS

Trên Windows, giải nén ZIP này. Upload toàn bộ thư mục có `Dockerfile`,
`docker-compose.yml`, `SmartParking.sln`, `src`, `tests` lên VPS. Ví dụ dùng SCP
từ PowerShell (đổi IP và đường dẫn cho đúng):

```powershell
scp -r "D:\Projects\SmartParkingDeploy" ubuntu@<VPS_PUBLIC_IP>:/home/ubuntu/smartparking
```

Hoặc dùng SFTP client. Trên VPS:

```bash
cd /home/ubuntu/smartparking
ls
```

Bạn phải nhìn thấy `Dockerfile`, `docker-compose.yml`, `Caddyfile`, `.env.example`,
`SmartParking.sln`, `src/` và `tests/` ngay trong thư mục hiện tại.

## 6. Cấu hình secrets và domain

Trỏ bản ghi DNS `A` của domain/subdomain (ví dụ `parking.example.com`) về public IPv4
của VPS. Nếu dùng IPv6, chỉ thêm AAAA khi VPS thực sự có IPv6 hoạt động.

Tạo file môi trường:

```bash
cp .env.example .env
nano .env
```

Điền các giá trị thật:
- `ConnectionStrings__Default`: connection string Azure SQL.
- `Jwt__Key`: secret ngẫu nhiên dài tối thiểu 32 bytes.
- `DOMAIN`: domain đã trỏ DNS về VPS, không có `https://` và không có dấu `/`.

Tạo JWT secret bằng:

```bash
openssl rand -base64 48
```

Dán kết quả vào `Jwt__Key`. Lưu `.env` an toàn; không gửi lên GitHub, không đưa
vào ZIP công khai, không gửi mật khẩu vào chat.

## 7. Build và chạy

Tại thư mục chứa `docker-compose.yml`:

```bash
docker compose up -d --build
```

Xem trạng thái:

```bash
docker compose ps
docker compose logs -f web
```

Xem log Caddy:

```bash
docker compose logs -f caddy
```

Khi DNS đã trỏ đúng và cổng 80/443 được mở, Caddy tự xin chứng chỉ TLS. Truy cập:

`https://<DOMAIN>`

Endpoint health:

`https://<DOMAIN>/healthz`

Kết quả mong đợi là HTTP 200. Nếu Caddy chưa cấp chứng chỉ, kiểm tra DNS A record,
firewall Oracle và log Caddy.

## 8. Cập nhật phiên bản sau này

Upload source mới lên VPS, sau đó chạy:

```bash
cd /home/ubuntu/smartparking
docker compose up -d --build
docker image prune -f
```

Không xóa volume `caddy_data` hoặc `caddy_config`. Database nằm trên Azure SQL,
không nằm trong container.

## 9. Lệnh chẩn đoán

```bash
docker compose ps
docker compose logs --tail=200 web
docker compose logs --tail=200 caddy
docker inspect smartparking-web --format '{{.State.Status}}'
```

Nếu app không khởi động, kiểm tra connection string, firewall Azure SQL cho phép
IP VPS, database rỗng mới, quyền tạo schema và `Jwt__Key` đã được thay thế.

## 10. Việc bảo mật bắt buộc trước khi public

- Đổi mật khẩu các tài khoản demo được seed trong `DbSeeder` hoặc vô hiệu hóa/xóa
  chúng sau khi tạo tài khoản quản trị cá nhân.
- Không dùng `Jwt__Key` mẫu hoặc connection string mẫu.
- Không public Swagger nếu API không cần thiết công khai; cân nhắc bảo vệ Swagger
  hoặc tắt trong Production sau khi kiểm thử.
- Chỉ cho phép SSH từ IP quản trị.
- Bật MFA cho Oracle/Azure, ngân sách/cảnh báo chi phí và sao lưu phù hợp.
- Dùng database riêng cho production; không thử nghiệm trên database đang có dữ liệu.

## 11. Phạm vi đã và chưa xác minh

Đã xác minh trên máy của bạn theo log bạn gửi: `dotnet restore` thành công,
`dotnet build` toàn Solution thành công, 29/29 xUnit test thành công và web local
mở được tại cổng 5080.

Chưa được xác minh trong môi trường này: Docker image build, kết nối Azure SQL,
Oracle VPS provisioning, DNS, HTTPS và deploy thực tế. Hãy chạy các bước theo thứ tự;
không xem ZIP này là bằng chứng đã deploy thành công.
