# SMART PARKING SYSTEM – Đồ án môn Công nghệ .NET

Ae ơi, đây là bộ khung đồ án **hệ thống bãi đỗ xe thông minh** làm bằng **ASP.NET Core Razor Pages**, bám đúng kế hoạch nhóm (5 module, 27 bảng, Clean Architecture, REST API + Swagger, SignalR realtime, xUnit, Docker).
Tải về, dán vô, chạy được luôn. Đọc hết file này một lượt là biết làm gì tiếp.

Công nghệ: C# / .NET 8, Razor Pages, EF Core + SQL Server, JWT + cookie, SignalR, Swagger, xUnit, Docker.

---

## 1. Chuẩn bị máy (làm 1 lần)

Mỗi bạn cài:

1. **.NET 8 SDK**: https://dotnet.microsoft.com/download. Cài xong mở terminal gõ `dotnet --version`, thấy `8.x.x` là ổn.
   (Máy bạn đang cài bản 9 hoặc 10 cũng chạy được, xem mục 12 nếu báo lỗi.)
2. **Git**.
3. **Visual Studio 2022** (nhớ tick workload "ASP.NET and web development") hoặc **VS Code** + extension "C# Dev Kit".
4. **SQL Server**, chọn 1 trong 2 cách:
   - **Windows**: Visual Studio đã kèm sẵn **LocalDB**, không cần cài gì thêm (cấu hình mặc định trong code đang dùng cái này).
   - **Mac / Linux / máy không có LocalDB**: cài **Docker Desktop**, rồi dùng SQL Server trong Docker (hướng dẫn ở bước 2).

---

## 2. Tải về và chạy

### Cách A: dùng luôn file zip (nhanh nhất)

```bash
unzip SmartParkingSystem.zip
cd SmartParkingSystem
dotnet restore
dotnet run --project src/SmartParking.Web
```

Chờ terminal in ra dòng `Now listening on: http://localhost:5080`, rồi mở trình duyệt vào **http://localhost:5080**.

Lần chạy đầu web sẽ tự tạo database `SmartParkingDb` và đổ dữ liệu mẫu (3 vai trò, 4 người dùng, 1 bãi 30 chỗ, bảng giá, khuyến mãi...). Bạn không phải chạy script SQL nào.

**Nếu máy không có LocalDB** (Mac/Linux), bật SQL Server bằng Docker rồi chạy web trỏ vào nó:

```bash
docker compose up -d db
```

Mac/Linux (bash):
```bash
export ConnectionStrings__Default="Server=localhost,1433;Database=SmartParkingDb;User Id=sa;Password=SmartParking@123;TrustServerCertificate=True;MultipleActiveResultSets=true"
dotnet run --project src/SmartParking.Web
```

Windows (PowerShell):
```powershell
$env:ConnectionStrings__Default="Server=localhost,1433;Database=SmartParkingDb;User Id=sa;Password=SmartParking@123;TrustServerCertificate=True;MultipleActiveResultSets=true"
dotnet run --project src/SmartParking.Web
```

Chạy bằng Visual Studio: mở `SmartParking.sln`, chuột phải project **SmartParking.Web** chọn *Set as Startup Project*, bấm F5.

### Cách B: tự tạo solution bằng lệnh `dotnet` rồi dán code vô

Dùng khi nhóm muốn tự tạo repo mới cho đúng "chất đồ án". Chạy lần lượt:

```bash
mkdir SmartParkingSystem
cd SmartParkingSystem

dotnet new sln -n SmartParking
dotnet new classlib -n SmartParking.Domain         -o src/SmartParking.Domain         -f net8.0
dotnet new classlib -n SmartParking.Application    -o src/SmartParking.Application    -f net8.0
dotnet new classlib -n SmartParking.Infrastructure -o src/SmartParking.Infrastructure -f net8.0
dotnet new webapp   -n SmartParking.Web            -o src/SmartParking.Web            -f net8.0
dotnet new xunit    -n SmartParking.Tests          -o tests/SmartParking.Tests        -f net8.0

dotnet sln add src/SmartParking.Domain/SmartParking.Domain.csproj
dotnet sln add src/SmartParking.Application/SmartParking.Application.csproj
dotnet sln add src/SmartParking.Infrastructure/SmartParking.Infrastructure.csproj
dotnet sln add src/SmartParking.Web/SmartParking.Web.csproj
dotnet sln add tests/SmartParking.Tests/SmartParking.Tests.csproj

dotnet add src/SmartParking.Application reference src/SmartParking.Domain
dotnet add src/SmartParking.Infrastructure reference src/SmartParking.Application
dotnet add src/SmartParking.Web reference src/SmartParking.Application src/SmartParking.Infrastructure
dotnet add tests/SmartParking.Tests reference src/SmartParking.Application src/SmartParking.Infrastructure

dotnet add src/SmartParking.Application package Microsoft.EntityFrameworkCore --version "8.0.*"
dotnet add src/SmartParking.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer --version "8.0.*"
dotnet add src/SmartParking.Infrastructure package System.IdentityModel.Tokens.Jwt --version "7.*"
dotnet add src/SmartParking.Web package Microsoft.AspNetCore.Authentication.JwtBearer --version "8.0.*"
dotnet add src/SmartParking.Web package Microsoft.EntityFrameworkCore.Design --version "8.0.*"
dotnet add src/SmartParking.Web package Swashbuckle.AspNetCore --version "6.*"
dotnet add tests/SmartParking.Tests package Microsoft.EntityFrameworkCore.InMemory --version "8.0.*"
```

Sau đó:

1. Xóa file mẫu do template sinh ra: `Class1.cs` trong 3 project classlib, toàn bộ thư mục `Pages` + `wwwroot` + `Program.cs` trong `SmartParking.Web`, và `UnitTest1.cs` trong project test.
2. Giải nén zip, **copy nội dung từng thư mục** của zip đè vào thư mục cùng tên (`src/SmartParking.Domain`, `src/SmartParking.Application`, ... `tests/SmartParking.Tests`). Chép cả `appsettings.json` và thư mục `Properties` của Web.
3. Nếu muốn đỡ rắc rối, chép luôn 5 file `.csproj` của zip đè lên 5 file `.csproj` vừa tạo (trong đó đã có sẵn package và reference).
4. Chạy `dotnet run --project src/SmartParking.Web`.

---

## 3. Đăng nhập thử

| Vai trò | Email | Mật khẩu | Làm được gì |
|---|---|---|---|
| Admin | admin@smartparking.vn | Admin@123 | Mọi thứ, kể cả menu Quản trị |
| Nhân viên | staff@smartparking.vn | Staff@123 | Menu Vận hành: check-in/out, quản lý bãi, thiết bị |
| Khách hàng | customer@smartparking.vn | Customer@123 | Đặt chỗ, xe của tôi, ví, đánh giá, hỗ trợ |

Khách hàng này có sẵn 2 xe, ví 200.000đ và lịch sử gửi xe 7 ngày (để biểu đồ doanh thu có số liệu). Bạn cũng có thể bấm **Đăng ký** để tạo khách hàng mới.

Các địa chỉ cần nhớ:

| Địa chỉ | Là gì |
|---|---|
| http://localhost:5080 | Web chính (Razor Pages) |
| http://localhost:5080/swagger | Tài liệu và thử REST API |
| /hubs/parking | Cổng SignalR cho realtime (web tự kết nối, không cần mở tay) |

---

## 4. Thử ngay luồng chính (5 phút)

Mở 2 trình duyệt (hoặc 1 thường + 1 ẩn danh):

1. Trình duyệt 1: đăng nhập **customer** → *Sơ đồ chỗ đỗ*. Để nguyên đó, góc trên phải sẽ hiện "Realtime đang hoạt động". Cứ vài giây lại có ô đổi màu (cảm biến giả lập đang chạy).
2. Bấm vào một ô xanh nhạt (trống) loại ô tô (khu B hoặc C) → trang *Đặt chỗ* mở sẵn chỗ đó → chọn xe `51H-123.45` → **Đặt chỗ**. Ô đó chuyển sang màu vàng ở mọi trình duyệt đang mở sơ đồ.
3. Trình duyệt 2: đăng nhập **staff** → *Check-in / Check-out* → bấm **Check-in** ở đặt chỗ vừa tạo (ô chuyển xanh dương). Hệ thống phát hành vé.
4. Vẫn ở staff: bấm **Check-out** ở xe đó. Hệ thống tính tiền theo bảng giá và tạo hóa đơn.
5. Quay lại customer → *Hóa đơn & thanh toán* → nhập mã `WELCOME10` → chọn "Ví SmartParking" → **Thanh toán**.
6. Đăng nhập **admin** → *Tổng quan* thấy doanh thu hôm nay tăng.

---

## 5. Code được tổ chức như thế nào (Clean Architecture, giải thích kiểu dễ hiểu)

Có 4 project, phụ thuộc theo một chiều: **ngoài trỏ vào trong**.

```
SmartParking.Web  ──►  SmartParking.Application  ──►  SmartParking.Domain
        └──────►  SmartParking.Infrastructure  ──►  SmartParking.Application
```

| Project | Nó là gì | Ví dụ trong code |
|---|---|---|
| **Domain** | "Danh từ" của hệ thống: các lớp mô tả dữ liệu, không biết gì về database hay web | `ParkingSlot`, `Reservation`, `Invoice`... |
| **Application** | "Động từ": luật nghiệp vụ. Chỉ nói chuyện với database qua interface `IAppDbContext` | `BookingService.CreateReservationAsync`, `PricingCalculator` |
| **Infrastructure** | Phần nối với thế giới bên ngoài: SQL Server, tạo JWT, dữ liệu mẫu | `AppDbContext`, `DbSeeder`, `JwtTokenService` |
| **Web** | Cái người dùng thấy: Razor Pages, REST API, SignalR | `Pages/*`, `Api/*`, `Hubs/*` |

Vì sao tách vậy? Để **test được luật nghiệp vụ mà không cần chạy web hay SQL Server** (xem thư mục `tests`), và để mỗi người sửa module của mình ít đụng file của người khác.

Cấu trúc thư mục:

```
SmartParkingSystem/
├── SmartParking.sln
├── docker-compose.yml, Dockerfile
├── docs/                          ERD 27 bảng + phiếu phân công module
├── src/
│   ├── SmartParking.Domain/       27 entity + enum
│   ├── SmartParking.Application/
│   │   ├── Abstractions/          IAppDbContext, ITokenService, IRealtimeNotifier
│   │   ├── Common/                Result, Passwords, PricingCalculator
│   │   └── Services/              Auth, Parking, Booking, Payment, Notification, Dashboard, Audit
│   ├── SmartParking.Infrastructure/
│   │   ├── Persistence/           AppDbContext, DbSeeder
│   │   └── Security/              JwtTokenService
│   └── SmartParking.Web/
│       ├── Program.cs             cấu hình toàn bộ web
│       ├── Api/                   REST API (JWT)
│       ├── Hubs/ + Services/      SignalR + cảm biến giả lập
│       ├── Pages/                 giao diện Razor Pages
│       └── wwwroot/css/site.css   toàn bộ CSS
└── tests/SmartParking.Tests/      xUnit
```

---

## 6. Nên đọc code theo thứ tự nào

Đọc đúng thứ tự này là hiểu hết trong 1 buổi:

1. `Domain/Enums.cs` rồi `Domain/ParkingEntities.cs`: xem một chỗ đỗ, một khu, một bãi gồm những gì.
2. `docs/DATABASE-27-BANG.md`: bảng nào nối với bảng nào.
3. `Infrastructure/Persistence/AppDbContext.cs`: 27 `DbSet` + vài luật (email không trùng, mã chỗ đỗ không trùng, tiền lưu 2 số lẻ).
4. `Infrastructure/Persistence/DbSeeder.cs`: dữ liệu mẫu được tạo ở đâu. Muốn đổi dữ liệu demo thì sửa file này.
5. `Application/Common/Result.cs` và `PricingCalculator.cs`: hai file nhỏ nhưng dùng khắp nơi. Mọi service trả về `Result` (thành công/thất bại + câu thông báo), trang web chỉ việc hiện câu đó lên.
6. `Application/Services/BookingService.cs`: **file quan trọng nhất**. Đọc từ `CreateReservationAsync` đến `CheckOutAsync` là hiểu luồng nghiệp vụ trung tâm.
7. `Application/Services/PaymentService.cs`: trả hóa đơn bằng ví, áp mã giảm giá.
8. `Web/Program.cs`: đọc từ trên xuống, mỗi khối là một tính năng bật lên (Razor Pages, đăng nhập cookie, JWT, phân quyền, SignalR, Swagger).
9. `Web/Pages/Shared/_Layout.cshtml`: khung giao diện và menu theo vai trò.
10. `Web/Pages/Staff/Sessions.cshtml.cs` rồi `.cshtml`: ví dụ chuẩn của một trang Razor: `OnGet` nạp dữ liệu, `OnPost...` xử lý nút bấm rồi `RedirectToPage`.
11. `Web/Pages/Parking/Map.cshtml`: phần `@section Scripts` ở cuối là cách trình duyệt nhận tin realtime từ SignalR.
12. `Web/Api/*Controller.cs`: cùng nghiệp vụ nhưng phát ra dạng JSON cho Swagger/app di động.

Quy ước Razor Pages cần nhớ:
- `OnGet...` chạy khi mở trang, `OnPost<Tên>...` chạy khi form gửi lên. Form có `asp-page-handler="Create"` thì gọi `OnPostCreateAsync`.
- Sau mỗi `OnPost` đều `RedirectToPage()` để bấm F5 không gửi form lần nữa.
- `Flash(result)` đưa thông báo xanh/đỏ lên đầu trang kế tiếp (qua `TempData`).
- Trang đơn giản đọc thẳng `IAppDbContext`; thao tác có luật nghiệp vụ thì đi qua Service trong `Application`.

---

## 7. Phân module cho 5 người

Xem file **`docs/PHAN-CONG-MODULE.md`**: có phiếu tự chọn để điền tên, và danh sách **từng module nằm ở file nào** (bảng, service, API, trang, test) cùng gợi ý việc làm thêm.

Tóm tắt:

| Module | Bảng | Service chính | Trang chính |
|---|---|---|---|
| 1. Auth · User · Permission | 6 | `AuthService` | `Account/*`, `Admin/Users`, `Admin/System` |
| 2. Parking · Zone · Slot · Sensor | 5 | `ParkingService` | `Parking/Map`, `Staff/ManageParking`, `Staff/Devices` |
| 3. Booking · Vehicle · Check-in/out · Ticket | 4 | `BookingService` | `Bookings/*`, `Staff/Sessions` |
| 4. Payment · Pricing · Promotion · Wallet | 7 | `PaymentService` | `Payments/*`, `Admin/Pricing` |
| 5. Notification · Dashboard · Support | 5 | `NotificationService`, `DashboardService` | `Index`, `Support/*`, `Admin/Employees` |

Ghi chú quan trọng: code này là **bộ khung chạy được đủ 5 module** để cả nhóm có nền mà phát triển. Mỗi bạn nên nắm thật chắc module mình chọn (đọc từng dòng, tự thêm tính năng ở mục "Việc nên làm thêm") vì lúc demo thầy sẽ hỏi trực tiếp.

---

## 8. Realtime và cảm biến giả lập hoạt động ra sao

- Khi một chỗ đỗ đổi trạng thái (đặt chỗ, check-in, check-out, nhân viên chuyển bảo trì, cảm biến báo), service gọi `IRealtimeNotifier.SlotChangedAsync(...)`.
- `Web/Services/SignalRNotifier.cs` đẩy tin đó qua SignalR đến mọi trình duyệt đang mở trang Sơ đồ chỗ đỗ, JavaScript trong `Map.cshtml` đổi màu ô ngay.
- `Web/Services/SensorSimulator.cs` là một dịch vụ chạy nền: mỗi ~12 giây chọn ngẫu nhiên 1 chỗ không có phiên gửi xe và đảo Trống/Có xe, ghi vào bảng `SensorLogs`.
- Bật/tắt hoặc đổi chu kỳ trong **Admin → Hệ thống & nhật ký**: `Sensor.Simulator` = `on`/`off`, `Sensor.IntervalSeconds` = số giây (tối thiểu 3).
- Muốn tự bắn tín hiệu: **Vận hành → Thiết bị & cảm biến**, hoặc gọi API `POST /api/slots/sensor`.

---

## 9. Dùng REST API qua Swagger

1. Mở http://localhost:5080/swagger.
2. Gọi `POST /api/auth/login` với body:
   ```json
   { "email": "staff@smartparking.vn", "password": "Staff@123" }
   ```
3. Copy giá trị `accessToken` trong kết quả.
4. Bấm nút **Authorize** (ổ khóa góc trên phải), dán token (không cần gõ chữ Bearer), bấm Authorize.
5. Thử các API: `GET /api/slots`, `POST /api/sessions/check-in/walk-in`, `GET /api/dashboard`...

`accessToken` sống 60 phút. Hết hạn thì gọi `POST /api/auth/refresh` với `refreshToken` để lấy cặp mới (mỗi refresh token dùng được 1 lần).

Web (Razor) dùng **cookie**, API dùng **JWT**; hai cái chạy song song trong `Program.cs`.

---

## 10. Test

```bash
dotnet test
```

Có test cho: công thức tính tiền (làm tròn giờ, trần theo ngày), băm mật khẩu, đăng ký/đăng nhập/refresh token, luồng đặt chỗ → check-in → check-out → thanh toán bằng ví và mã giảm giá. Các test dùng database trong bộ nhớ nên không cần SQL Server.

Mỗi bạn nên viết thêm test cho module của mình ở thư mục `tests/SmartParking.Tests` (tuần 10 trong kế hoạch).

---

## 11. Làm việc nhóm với Git

Gợi ý Git flow gọn cho nhóm 5 người:

```bash
git init
git add .
git commit -m "chore: khoi tao du an SmartParking"
git branch -M main
git remote add origin <link repo github cua nhom>
git push -u origin main
git checkout -b develop
git push -u origin develop
```

- Mỗi người làm trên nhánh riêng tách từ `develop`: `feature/auth-...`, `feature/parking-...`, `feature/booking-...`, `feature/payment-...`, `feature/support-...`.
- Xong việc thì tạo Pull Request vào `develop`, **người kế bên review** (đúng tinh thần review chéo của kế hoạch).
- Mốc demo (tuần 6, tuần 13): gộp `develop` vào `main`, gắn tag `v0.6`, `v1.0`.
- Commit nhớ viết rõ: `feat(booking): huy dat cho`, `fix(payment): sai tong tien khi co khuyen mai`.
- Sửa chung 1 file (đặc biệt `Program.cs`, `_Layout.cshtml`, `site.css`, `DbSeeder.cs`) thì báo nhau trước để khỏi conflict.

Thêm một bảng hoặc đổi cấu trúc bảng (ví dụ thêm cột): sửa entity trong `Domain`, nhớ thêm vào `AppDbContext` nếu là bảng mới, rồi xem mục migration bên dưới.

---

## 12. Lỗi thường gặp

| Lỗi | Cách xử lý |
|---|---|
| `A network-related or instance-specific error ... SQL Server` | Máy chưa có LocalDB hoặc SQL chưa chạy. Dùng Docker như bước 2 và đặt biến `ConnectionStrings__Default`. Lần đầu SQL Docker mất ~20 giây mới sẵn sàng, web tự thử lại tối đa 10 lần. |
| `Address already in use` / cổng 5080 bận | Đổi `applicationUrl` trong `src/SmartParking.Web/Properties/launchSettings.json` hoặc tắt chương trình đang dùng cổng. |
| `You must install or update .NET to run this application` | Bạn đang chỉ có .NET 9/10 mà project đặt `net8.0`. Web và test đã đặt `RollForward=LatestMajor` nên thường chạy được; nếu vẫn lỗi thì cài .NET 8 hoặc sửa `net8.0` thành `net9.0`/`net10.0` trong cả 5 file `.csproj` và đổi `8.0.*` thành `9.0.*`/`10.0.*` cho các package `Microsoft.EntityFrameworkCore*` và `Microsoft.AspNetCore.Authentication.JwtBearer`. |
| `Cannot create database ... already exists` hoặc cấu trúc bảng cũ sau khi sửa entity | Xóa database cũ rồi chạy lại: `dotnet ef database drop -f --project src/SmartParking.Infrastructure --startup-project src/SmartParking.Web` (hoặc xóa trong SSMS/Azure Data Studio). Web sẽ tạo lại và seed. |
| Đăng nhập xong bị quay lại trang đăng nhập | Xóa cookie của `localhost` rồi thử lại. |
| Sơ đồ chỗ đỗ ghi "Không kết nối được realtime" | Không vào được `cdn.jsdelivr.net` (thư viện SignalR JS tải từ CDN). Kiểm tra mạng, hoặc tải file `signalr.min.js` bỏ vào `wwwroot/js` rồi sửa thẻ `<script>` trong `Map.cshtml`. |

Nếu build báo lỗi mà không biết sửa, copy nguyên thông báo lỗi (cả tên file và dòng) gửi cho người phụ trách module đó trước.

---

## 13. Migration (tuần 2 của kế hoạch)

Mặc định web tự tạo database bằng `EnsureCreated` nếu **chưa có** migration. Khi nhóm muốn dùng migration cho chuẩn:

```bash
dotnet tool install --global dotnet-ef

dotnet ef migrations add InitialCreate --project src/SmartParking.Infrastructure --startup-project src/SmartParking.Web --output-dir Persistence/Migrations
dotnet ef database update --project src/SmartParking.Infrastructure --startup-project src/SmartParking.Web
```

Từ lúc có thư mục `Migrations`, web tự chuyển sang `Migrate()` khi khởi động. Mỗi lần đổi entity thì chạy `migrations add <TenThayDoi>` rồi `database update`.
Lưu ý: nếu database đã được tạo bằng `EnsureCreated` trước đó thì phải **drop database** (xem bảng lỗi) rồi mới chạy migration.

---

## 14. Chạy cả hệ thống bằng Docker (tuần 12)

```bash
docker compose up --build
```

Mở http://localhost:5080. Lệnh này dựng cả SQL Server và web trong container. Dừng bằng `Ctrl+C`, xóa dữ liệu bằng `docker compose down -v`.

Trước khi đưa lên hosting thật nhớ **đổi `Jwt:Key`** trong `appsettings.json` (hoặc đặt biến môi trường `Jwt__Key`) và **đổi mật khẩu** các tài khoản mẫu.

---

## 15. Bản đồ kế hoạch 13 tuần so với code này

| Tuần | Kế hoạch | Trong code đã có | Nhóm làm tiếp |
|---|---|---|---|
| 1 | Use case, ERD nháp, repo | `docs/DATABASE-27-BANG.md` | Vẽ use case + ERD đẹp (draw.io), tạo board |
| 2 | Chốt schema, Clean Architecture, migration | Domain + AppDbContext + 4 project | Chạy migration (mục 13), chốt lại cột |
| 3 | Auth hoàn chỉnh | Đăng ký/đăng nhập, JWT, refresh, phân quyền | Quên mật khẩu, validation đẹp hơn |
| 4 | Parking/Slot FE, Booking BE | Sơ đồ, quản lý bãi/khu/chỗ | Sửa/xóa, lọc, tìm kiếm |
| 5 | Booking FE, Payment/Pricing | Đặt chỗ, bảng giá, khuyến mãi | Kiểm thử các ca biên |
| 6 | **DEMO GIỮA KỲ** | Luồng đặt chỗ → thanh toán chạy được | Diễn tập theo mục 4 |
| 7 | Check-in/out + Ticket, Notification | Có đủ | In vé QR, thông báo email |
| 8 | Ghép Booking + Payment + Session, Dashboard | Có đủ | Báo cáo chi tiết |
| 9 | SignalR + cảm biến giả lập | Có đủ | Thêm realtime cho thông báo |
| 10 | Test, sửa lỗi | `tests/` | Viết thêm test cho từng module |
| 11 | Hoàn thiện UI, bảo mật, tối ưu | CSS cơ bản, phân quyền | Chỉnh giao diện, rà quyền từng trang |
| 12 | Regression, Docker, tài liệu | Dockerfile, compose | Deploy, viết báo cáo |
| 13 | **DEMO FINAL** | | Slide, diễn tập, sửa lỗi cuối |

Chúc nhóm bảo vệ thật tốt!
