# Hướng dẫn khởi động và kiểm thử BeHat

## 1. Chạy đủ 3 project

Chạy đồng thời `Shop_Api`, `AdminApp`, `WebApp` (Multiple startup projects). Các URL theo `launchSettings.json`:

- API: `https://localhost:7050/swagger`
- Admin: `https://localhost:7146`
- Website: `https://localhost:7082`

`AdminApp` và `WebApp` đọc `UrlApiAdmin` từ appsettings.Development.json; cả hai hiện trỏ tới `https://localhost:7050`. Nếu thay cổng API, cập nhật cả hai file này.

## 2. Lỗi HttpClient BaseAddress đã sửa

Các controller trước đây nhận `HttpClient` trực tiếp hoặc gọi `CreateClient()` không tên. Các client đó không dùng cấu hình named client `BeHat`, do đó request tương đối như `/api/Voucher/getAllVoucher` phát sinh: `An invalid request URI was provided... BaseAddress must be set.`

Đã chuyển các controller cũ sang `IHttpClientFactory.CreateClient("BeHat")` và chuẩn hóa các controller còn sót ở WebApp. Tất cả request tới API cần đi qua named client này. Named client được kiểm tra URL tuyệt đối ngay lúc khởi động và luôn có `BaseAddress` trỏ về Shop_API.

`SessionTokenHandler` được gắn vào named client của AdminApp và WebApp; JWT trong session (`AccessToken`/`TokenCheck`) được đính kèm theo từng request, không ghi token lên header dùng chung của `HttpClient`. Điều này hỗ trợ các API có `[Authorize]` khi người dùng đã đăng nhập.

Ngoài ra, API chuyển từ `ReferenceHandler.Preserve` sang `ReferenceHandler.IgnoreCycles` để trả JSON array/object bình thường, không tạo wrapper `$id`/`$values` khiến các MVC client không đọc được. Hai endpoint danh sách Chất liệu và Voucher cũng được sửa để trả object/list trực tiếp thay vì trả chuỗi JSON lồng trong JSON.

## 3. Code First

Không xóa hoặc tạo lại migration. `Shop_Api` là project duy nhất sở hữu `ApplicationDbContext` và thư mục `Migrations`; package `Microsoft.EntityFrameworkCore.Design` 6.0.27 được đặt tại `Shop_Api`. Package EF Design đã được bỏ khỏi `Shop_Models`, và AdminApp không còn tham chiếu trực tiếp project API hay các package EF không cần thiết.

Khi cần cập nhật database, chọn `Shop_Api` làm Startup Project, Default project trong Package Manager Console là `Shop_Api`, sau đó chạy `Update-Database`. Không chạy migration khi chưa cấu hình `ConnectionStrings:DefaultConnection` và SQL Server instance.

## 4. Checklist kiểm thử thủ công

1. Mở `https://localhost:7050/swagger`; xác nhận API khởi động thành công.
2. Mở `https://localhost:7146`; đăng nhập admin/nhân viên.
3. Mở từng màn danh mục: Chất liệu, Loại, Màu sắc, Thương hiệu, Xuất xứ, Voucher. Kiểm tra danh sách, xem chi tiết, thêm, sửa, xóa.
4. Kiểm tra Sản phẩm, Chi tiết sản phẩm, Khuyến mãi, Hóa đơn và Bán hàng tại quầy.
5. Mở `https://localhost:7082`; kiểm tra trang sản phẩm, đăng nhập khách hàng, giỏ hàng và trang hóa đơn.
6. Nếu API trả 401/403, kiểm tra access token/role; nếu API trả 404, đối chiếu endpoint trong Controller frontend với route attribute trong Shop_Api; nếu connection refused, kiểm tra API đang chạy đúng cổng 7050.

## 5. Cải thiện nghiệp vụ trong đợt này

- Thêm bộ lọc session Admin/Nhân viên ở cấp toàn bộ MVC AdminApp; các action login/error vẫn được truy cập công khai. Request AJAX không có quyền nhận 401 JSON, request trang thông thường được chuyển về màn Login.
- Kiểm tra null, dữ liệu bắt buộc và mã chất liệu trùng trước khi thêm.
- Phân trang chất liệu chuẩn hóa page tối thiểu là 1, sắp xếp theo tên, truy vấn async/no-tracking và giữ lại `Guid` trong projection để thao tác sửa/xóa không mất khóa.
- Sửa CRUD Voucher: kiểm tra dữ liệu đầu vào, mã trùng, phần trăm giảm 1–100, số lượng không âm, khoảng ngày hợp lệ; xóa/cập nhật bản ghi không tồn tại trả 404; thao tác EF sử dụng async/no-tracking phù hợp.
- Sửa CRUD Xuất xứ: kiểm tra dữ liệu bắt buộc, mã trùng, chuẩn hóa chuỗi, trả đúng 400/404/409/500 thay vì luôn trả thành công; encode dữ liệu query khi MVC gọi API.
- Sửa CRUD Chất liệu: kiểm tra null, trường bắt buộc, mã trùng và trả 404 khi không tìm thấy bản ghi.
- Giữ nguyên các migration Code First và snapshot.

## 6. Giới hạn kiểm thử trong môi trường tạo bản sửa

Đã chạy kiểm tra tĩnh source, cấu hình JSON, điểm tạo HttpClient, luồng đăng ký JWT handler và các kiểm tra nghiệp vụ Voucher/Xuất xứ/Chất liệu. Môi trường hiện tại không có .NET SDK/SQL Server nên không thể khẳng định `dotnet build`, migration hoặc luồng giao dịch chạy thành công. Cần chạy checklist trên máy phát triển có SQL Server để xác nhận tích hợp cuối cùng.
