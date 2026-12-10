# Báo cáo chỉnh sửa – DuAnBanMu / BeHat

## 1. Tổng quan

Đối chiếu với `DuAnBanMu-master.zip` gốc:

- **82 file đã chỉnh sửa**.
- **4 file hỗ trợ mới** được thêm vào trước báo cáo này: hướng dẫn Code First, DbContext factory và 2 file seed Identity.
- **Không xóa file gốc nào**.
- Giữ nguyên các migration hiện có trong `Shop_Api/Migrations`.
- Giữ nguyên cả hai form đăng nhập: Admin và khách hàng.

Báo cáo này mô tả thay đổi trong source; không khẳng định dự án đã build/chạy thành công vì môi trường chỉnh sửa không có .NET SDK.

## 2. Đăng nhập và phân quyền

| File | Thay đổi |
|---|---|
| `AdminApp/Views/Home/Login.cshtml` | Giữ form đăng nhập Admin, làm mới bố cục Bootstrap 5, thêm nút hiện/ẩn mật khẩu và hiển thị lỗi. |
| `AdminApp/Controllers/HomeController.cs` | Kết nối API `POST /api/Account/Login` qua `IHttpClientFactory`, kiểm tra role Admin/NhanVien, lưu JWT và thông tin tài khoản vào Session, xử lý lỗi kết nối/API. |
| `WebApp/Views/Login/Index.cshtml` | Giữ form đăng nhập khách hàng gốc. |
| `WebApp/Controllers/LoginController.cs` | Gọi API bằng named HttpClient, kiểm tra phản hồi và lưu token/hồ sơ người dùng; sửa kiểm tra Guid và mã hóa username trong URL. |
| `Shop_Api/Repository/AccountRepository.cs` | Kiểm tra null trước khi xác thực mật khẩu; không trả đối tượng Identity chứa dữ liệu nhạy cảm; bổ sung claim role vào JWT; đăng ký công khai chỉ gán role `KhachHang`; gán trạng thái hoạt động mặc định cho tài khoản mới. |
| `Shop_Api/Controllers/AccountController.cs` | Kiểm tra ModelState và trả mã HTTP phù hợp cho lỗi dữ liệu, sai thông tin đăng nhập, hoặc thiếu quyền. |
| `Shop_Api/Seed/IdentitySeeder.cs` | Tạo role `Admin`, `NhanVien`, `KhachHang`; tùy chọn tạo Admin đầu tiên từ User Secrets, không hardcode mật khẩu. |
| `Shop_Api/Seed/IdentitySeedHostedService.cs` | Chạy seed Identity khi API khởi động (sau khi database đã được migrate). |

**Lưu ý:** Form Admin nằm tại `/Home/Login` của `AdminApp`; form khách hàng nằm tại `/Login/Index` của `WebApp`. Không form nào bị xóa.

## 3. Entity Framework Code First

- Giữ `ApplicationDbContext` và các `DbSet` hiện có; bổ sung chú thích nêu rõ Entity + DbContext là nguồn định nghĩa schema.
- Giữ nguyên các file trong `Shop_Api/Migrations`; không tự tạo migration mới vì đợt refactor này không chủ động đổi schema Entity.
- Thêm `Shop_Api/Factory/ApplicationDbContextFactory.cs` để EF Core Tools tạo DbContext phục vụ migration mà không cần khởi chạy API hoặc đọc JWT secret.
- Thêm `HUONG_DAN_CHAY_VA_CODE_FIRST.md`, hướng dẫn `Update-Database`, `Add-Migration`, cấu hình User Secrets và chạy ba project.
- Loại bỏ import/package EF6 cũ không phù hợp với EF Core; đồng bộ một số package của `Shop_Models` lên nhánh 6.0.27.

Lệnh cập nhật database trong Package Manager Console (Default project: `Shop_API`):

```powershell
Update-Database
```

Lệnh tương đương bằng .NET CLI từ thư mục solution:

```powershell
dotnet ef database update --project .\Shop_Api\Shop_API.csproj --startup-project .\Shop_Api\Shop_API.csproj
```

## 4. Giao diện Bootstrap 5

- Làm mới `AdminApp/Views/Shared/_Layout.cshtml`, `WebApp/Views/Shared/_Layout.cshtml` và hai file `wwwroot/css/site.css` theo tông xanh dương, nền sáng, card và khoảng cách tối giản.
- Đồng bộ Bootstrap của cả hai ứng dụng về **5.3.1**.
- Chuyển các thuộc tính tương tác cũ `data-toggle`, `data-target`, `data-dismiss`, `data-placement` sang chuẩn `data-bs-*` trong Razor Views.
- Điều chỉnh một số utility class cũ (`ml`/`mr` sang `ms`/`me`) và loại bỏ các bản Bootstrap CDN trùng lặp.
- Bổ sung lớp tương thích nhỏ cho các đoạn JavaScript cũ gọi `jQuery.modal()` để chúng sử dụng Bootstrap 5 Modal.

## 5. API, repository và cấu hình

- Cấu hình `UrlApiAdmin` làm địa chỉ API dùng chung; các controller frontend được chỉnh để không lặp URL `https://localhost:7050`.
- Chuyển các chỗ tự tạo `new HttpClient()` sang `IHttpClientFactory`/HttpClient được DI cấp.
- Sắp xếp lại đăng ký DI, JWT Bearer, CORS allowlist, middleware và Swagger trong `Shop_Api/Program.cs`.
- Chuyển bí mật JWT, SMTP và VNPay khỏi appsettings; đọc từ User Secrets/biến môi trường.
- Cải thiện xử lý giỏ hàng: kiểm tra đầu vào, tài khoản/sản phẩm, tồn kho, số lượng; tránh `.Result` đồng bộ; trả dữ liệu trong `ResponseDto.Content`.
- Bổ sung truy vấn chi tiết hóa đơn theo `HoaDonId` và tìm phương thức thanh toán theo mã/tên.
- Cải thiện xử lý tạo URL và xác minh callback VNPay: kiểm tra cấu hình bắt buộc, số tiền, mã đơn hàng và chữ ký; chỉ đánh dấu thành công khi response code là `00`.
- Thay các `NotImplementedException` trong phạm vi rà soát bằng xử lý có thông báo rõ ràng; riêng một hàm tạo hóa đơn tại quầy chưa đủ quy tắc nghiệp vụ nên trả HTTP/service code `501` thay vì giả vờ tạo hóa đơn thành công.

## 6. Danh sách file đã chỉnh sửa

### AdminApp

**Controllers:**
`BanHangTaiQuayController.cs`, `ChatLieuController.cs`, `HoaDonController.cs`, `HomeController.cs`, `KhuyenMaiChiTietController.cs`, `KhuyenMaiController.cs`, `LoaiController.cs`, `MauSacController.cs`, `NguoiDungController.cs`, `QuanLyTaiKhoanNhanVienController.cs`, `SanPhamChiTietController.cs`, `SanPhamController.cs`, `ThongKeController.cs`, `ThuonghieuController.cs`, `VoucherController.cs`, `XuatXuController.cs`, `testController.cs`.

**Views:**
`BanHangTaiQuay/DanhSachHoaDonCho.cshtml`, `Home/Login.cshtml`, `KhuyenMai/Index.cshtml`, `KhuyenMai/_LstSale.cshtml`, `KhuyenMaiChiTiet/ApllySale.cshtml`, `SanPhamChiTiet/CreatePartialView.cshtml`, `SanPhamChiTiet/DanhSachSanPhamDangKinhDoanh.cshtml`, `SanPhamChiTiet/DanhSachSanPhamNgungKinhDoanh.cshtml`, `SanPhamChiTiet/Index.cshtml`, `SanPhamChiTiet/_DetailSanPhamChiTietDto.cshtml`, `SanPhamChiTiet/_SanPhamUpdatePartialView.cshtml`, `SanPhamChiTiet/_getRelatedProduct.cshtml`, `Shared/_Layout.cshtml`, `ThongKe/Index.cshtml`, `test/_testDetailSanPhamChiTietDto.cshtml`, `test/_testgetRelatedProduct.cshtml`, `test/testChiTietSanPham.cshtml`.

**Khác:** `Program.cs`, `appsettings.json`, `wwwroot/css/site.css`.

### Shop_Api

`AppDbContext/ApplicationDbContext.cs`, `Controllers/AccountController.cs`, `Controllers/AnhController.cs`, `Program.cs`, `Repository/AccountRepository.cs`, `Repository/AnhRepository.cs`, `Repository/ChatLieuRepository.cs`, `Repository/ChiTietSanPhamRepository.cs`, `Repository/GioHangRepository.cs`, `Repository/HoaDonChiTietRepository.cs`, `Repository/HoaDonRepository.cs`, `Repository/IRepository/IAccountRepository.cs`, `Repository/MauSacRepository.cs`, `Repository/PhuongThucThanhToanChiTietRepository.cs`, `Repository/PhuongThucThanhToanRepository.cs`, `Repository/SanPhamYeuThichRepository.cs`, `Repository/ThongKeRepository.cs`, `Repository/VoucherRepository.cs`, `Services/GioHangChiTietServices.cs`, `Services/HoaDonServices.cs`, `Services/ThongKeSanPhamServices.cs`, `Shop_API.csproj`, `appsettings.json`.

### Shop_Models

`Entities/ChucVu.cs`, `Shop_Models.csproj`.

### WebApp

`Controllers/CartController.cs`, `Controllers/HoaDonController.cs`, `Controllers/LoginController.cs`, `Controllers/SanPhamYeuThichController.cs`, `Program.cs`, `Services/IServices/VNPayService.cs`, `Views/Login/Index.cshtml`, `Views/Login/QuenMK.cshtml`, `Views/SanPhamChiTiet/Details.cshtml`, `Views/SanPhamYeuThich/Details.cshtml`, `Views/SanPhamYeuThich/Index.cshtml`, `Views/Shared/SignUp.cshtml`, `Views/Shared/_Header.cshtml`, `Views/Shared/_Layout.cshtml`, `WebApp.csproj`, `appsettings.json`, `wwwroot/css/site.css`, `wwwroot/lib/bootstrap/dist/css/bootstrap.min.css`, `wwwroot/lib/bootstrap/dist/js/bootstrap.bundle.min.js`.

### File hỗ trợ mới

- `HUONG_DAN_CHAY_VA_CODE_FIRST.md`
- `Shop_Api/Factory/ApplicationDbContextFactory.cs`
- `Shop_Api/Seed/IdentitySeeder.cs`
- `Shop_Api/Seed/IdentitySeedHostedService.cs`

## 7. Những phần chưa thể xác nhận hoặc còn thiếu từ source

1. **Chưa chạy được `dotnet build`, test tự động hay đăng nhập thực tế**: container không có .NET SDK. Đã kiểm tra cú pháp JSON của appsettings, XML của csproj, số lượng migration, Bootstrap version và một số mẫu code/đường dẫn bằng kiểm tra tĩnh.
2. `ThongKeController` vẫn còn các action `Details`, `Create`, `Create2`, `Delete` dùng endpoint placeholder (`"api"`); chưa thể sửa đúng nếu chưa có API nghiệp vụ tương ứng. `ExportToExcel` cũng cần được kiểm tra lại với dữ liệu thực tế.
3. `CreateHoaDonTaiQuay(RequestBillDto)` vốn chưa có quy tắc tạo hóa đơn tương ứng; bản này trả trạng thái chưa triển khai (`501`) thay vì ném exception. Luồng tại quầy hiện có `TaoHoaDonTaiQuay(RequestHDTaiQuay)` vẫn được giữ.
4. `GetAllNguoiDungAsync(int? status, int page)` còn tham số `page` chưa được áp dụng; cần thống nhất kích thước trang trước khi triển khai phân trang.
5. Một số tích hợp DataTables/JavaScript của template cũ chưa được kiểm thử trực quan trên trình duyệt sau khi chuyển Bootstrap 5.
6. Một số API nghiệp vụ gốc chưa có `[Authorize]` hoặc chưa thống nhất việc gửi JWT từ AdminApp. Cần rà chính sách bảo vệ từng endpoint trước khi triển khai công khai; kiểm tra role ở giao diện không thay thế cho phân quyền phía API.

## 8. Cấu hình bắt buộc trước khi chạy

1. Cấu hình `JWT:Secret` tối thiểu 32 byte trong User Secrets của `Shop_Api`.
2. Cập nhật connection string phù hợp SQL Server máy của bạn.
3. Chạy `Update-Database` trước khi khởi động API (Identity seed chạy khi API start).
4. Cấu hình `SeedAdmin:UserName`, `SeedAdmin:Email`, `SeedAdmin:Password` nếu database chưa có Admin.
5. Cấu hình SMTP và VNPay trong User Secrets nếu sử dụng các chức năng tương ứng.
6. Chạy `Shop_Api`, `AdminApp`, `WebApp` theo URL trong file hướng dẫn.

Hãy đổi/thu hồi các khóa SMTP, VNPay hoặc JWT cũ nếu chúng từng được commit/chia sẻ; không tái sử dụng thông tin bí mật đã xuất hiện trong source gốc.
