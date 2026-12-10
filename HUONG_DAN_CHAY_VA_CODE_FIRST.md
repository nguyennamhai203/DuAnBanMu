# BeHat / DuAnBanMu – hướng dẫn chạy và Code First

## 1. Cấu trúc dự án

- `Shop_Models`: Entity, DTO và ViewModel dùng chung.
- `Shop_Api`: ASP.NET Core Web API, Identity, JWT và EF Core `ApplicationDbContext`.
- `AdminApp`: giao diện quản trị; đăng nhập tại `/Home/Login`.
- `WebApp`: giao diện cửa hàng; đăng nhập khách hàng tại `/Login/Index`.

Các form đăng nhập Admin và khách hàng được giữ lại trong bản refactor.

## 2. Entity Framework Code First

Dự án vẫn dùng **Code First**. Cấu trúc database được định nghĩa bởi các Entity trong `Shop_Models`, `ApplicationDbContext` và các cấu hình EF Core; các file migration hiện có trong `Shop_Api/Migrations` được giữ nguyên.

Không tạo database bằng Database First và không cần xóa migration cũ.

### Tạo/cập nhật database bằng Visual Studio

1. Mở `DuAnBanMu.sln`.
2. Mở **Tools → NuGet Package Manager → Package Manager Console**.
3. Chọn `Shop_API` ở ô **Default project**.
4. Chạy lệnh dưới đây. `ApplicationDbContextFactory` hỗ trợ EF tools tạo DbContext mà không cần khởi động API hoặc cấu hình JWT secret trước:

```powershell
Update-Database
```

### Tạo/cập nhật database bằng .NET CLI

Chạy tại thư mục chứa solution (hoặc thư mục `Shop_Api`):

```powershell
dotnet ef database update --project .\Shop_Api\Shop_API.csproj --startup-project .\Shop_Api\Shop_API.csproj
```

Khi thay đổi Entity hoặc cấu trúc `ApplicationDbContext` trong tương lai, tạo migration mới rồi cập nhật database:

```powershell
Add-Migration TenMigrationMoi -Project Shop_API -StartupProject Shop_API
Update-Database
```

Hoặc dùng `dotnet ef migrations add TenMigrationMoi` với `--project` và `--startup-project` tương ứng.

> Nên sao lưu database hiện tại trước khi cập nhật migration. Bản refactor này không thêm migration mới vì không chủ động thay đổi schema Entity/Database.

## 3. Cấu hình kết nối và secrets

Không đặt JWT secret, mật khẩu SMTP hoặc khóa VNPay trong source control. Các giá trị nhạy cảm được đọc từ **User Secrets** hoặc biến môi trường.

### Shop_Api

Mở PowerShell tại thư mục solution và cấu hình:

```powershell
dotnet user-secrets set "JWT:Secret" "THAY_BANG_CHUOI_BI_MAT_NGAU_NHIEN_TU_32_BYTE_TRO_LEN" --project .\Shop_Api\Shop_API.csproj
```

Nếu SQL Server Express trên máy bạn không dùng `SQLEXPRESS` hoặc tên database khác, cấu hình lại connection string:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.\SQLEXPRESS;Database=DATN_Website_SellLHat2;Trusted_Connection=True;TrustServerCertificate=True" --project .\Shop_Api\Shop_API.csproj
```

Để khởi tạo tài khoản Admin đầu tiên, cấu hình đủ ba giá trị sau trong User Secrets:

```powershell
dotnet user-secrets set "SeedAdmin:UserName" "ten_dang_nhap_admin" --project .\Shop_Api\Shop_API.csproj
dotnet user-secrets set "SeedAdmin:Email" "email_admin_cua_ban" --project .\Shop_Api\Shop_API.csproj
dotnet user-secrets set "SeedAdmin:Password" "MAT_KHAU_MANH_CUA_BAN" --project .\Shop_Api\Shop_API.csproj
```

Sau khi database đã được cập nhật bằng `Update-Database`, khi API khởi động ứng dụng sẽ tạo các role `Admin`, `NhanVien`, `KhachHang`. Nếu đã cấu hình `SeedAdmin`, ứng dụng sẽ tạo tài khoản Admin đầu tiên (nếu chưa có) và gán role `Admin`. Không có tài khoản/mật khẩu Admin mặc định hardcode trong source.

Cấu hình SMTP nếu dùng chức năng gửi mã xác nhận:

```powershell
dotnet user-secrets set "Email:Host" "smtp.gmail.com" --project .\Shop_Api\Shop_API.csproj
dotnet user-secrets set "Email:Port" "587" --project .\Shop_Api\Shop_API.csproj
dotnet user-secrets set "Email:UserName" "email_gui_ma" --project .\Shop_Api\Shop_API.csproj
dotnet user-secrets set "Email:SenderEmail" "email_gui_ma" --project .\Shop_Api\Shop_API.csproj
dotnet user-secrets set "Email:Password" "GMAIL_APP_PASSWORD_MOI" --project .\Shop_Api\Shop_API.csproj
```

### WebApp – VNPay

VNPay được gọi từ WebApp nên cấu hình các khóa trong User Secrets của WebApp:

```powershell
dotnet user-secrets set "VNPay:TmnCode" "MA_MERCHANT_CUA_BAN" --project .\WebApp\WebApp.csproj
dotnet user-secrets set "VNPay:HashSecret" "HASH_SECRET_CUA_BAN" --project .\WebApp\WebApp.csproj
```

Các thông tin không nhạy cảm như `BaseUrl`, `Version`, `Locale`, `CurrCode` và `PaymentBackUrl` vẫn nằm trong `WebApp/appsettings.json`.

## 4. Chạy toàn bộ hệ thống

Trong Visual Studio, vào **Solution → Set Startup Projects… → Multiple startup projects**, đặt cả ba project dưới đây thành **Start**:

| Project | URL theo `launchSettings.json` |
|---|---|
| `Shop_Api` | `https://localhost:7050/swagger` |
| `AdminApp` | `https://localhost:7146/Home/Login` |
| `WebApp` | `https://localhost:7082` |

`AdminApp` và `WebApp` đọc URL API từ `UrlApiAdmin` trong appsettings. Khi đổi port API, cập nhật `UrlApiAdmin` tại hai ứng dụng frontend và cấu hình CORS trong `Shop_Api/appsettings.json` nếu browser gọi API trực tiếp.

## 5. Tài khoản và quyền

- Đăng ký công khai chỉ tạo tài khoản khách hàng (`KhachHang`), không tự cấp quyền Admin.
- Tài khoản quản trị đầu tiên được tạo từ `SeedAdmin` trong User Secrets như hướng dẫn trên.
- Trang Admin chấp nhận role `Admin` và `NhanVien`; tài khoản `KhachHang` không thể vào khu vực quản trị.

## 6. Lưu ý bảo mật

Source gốc có chứa thông tin xác thực SMTP và các khóa dịch vụ trong file cấu hình/code. Các giá trị này đã được loại khỏi source đã refactor. Hãy thu hồi/đổi mật khẩu ứng dụng Gmail, khóa VNPay và khóa JWT cũ nếu chúng từng được chia sẻ hoặc đưa lên Git; sau đó chỉ lưu giá trị mới trong User Secrets/biến môi trường.

## 7. Kiểm thử

Container thực hiện refactor không có .NET SDK nên chưa thể chạy `dotnet build` hoặc chạy ứng dụng trong môi trường này. Đã kiểm tra cấu trúc JSON appsettings và XML csproj. Bạn cần restore NuGet, chạy `Update-Database`, cấu hình User Secrets rồi build/run bằng Visual Studio hoặc .NET SDK trên máy của bạn.
