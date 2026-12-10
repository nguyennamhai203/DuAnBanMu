# Báo cáo đồng bộ giao diện BeHat Admin

## Mục tiêu

Chuẩn hóa các màn quản trị đang dùng nhiều cách trình bày khác nhau về cùng một hệ thống giao diện Bootstrap 5: màu xanh dương làm màu nhấn, nền sáng, kiểu chữ Inter, khoảng cách và trạng thái tương tác nhất quán. Giữ nguyên route, controller, nghiệp vụ và cấu trúc Code First hiện có.

## Hệ thống giao diện mới

- Thanh header cố định cao 72px, nền trắng, nhận diện BeHat, nút thu gọn menu và menu tài khoản.
- Sidebar cố định rộng 264px, nền navy, chia nhóm: Tổng quan, Vận hành, Sản phẩm, Kinh doanh, Báo cáo & Hệ thống.
- Menu tự mở nhóm đang chứa trang hiện tại; liên kết hiện trạng thái active.
- Trên màn hình nhỏ, sidebar chuyển thành menu trượt và có lớp nền để đóng menu.
- Nội dung có nền xám xanh rất nhạt, tiêu đề/breadcrumb thống nhất; các trang cũ đã có `pagetitle` được giữ nội dung và dùng lại style chung. Trang chưa có tiêu đề được bổ sung tiêu đề mặc định theo controller.
- Chuẩn hóa card, bảng, input, select, textarea, nút, badge, modal, dropdown, tab, phân trang và thành phần DataTables.
- Loại bỏ cụm thông báo/tin nhắn giả lập trên header; menu tài khoản chỉ giữ hồ sơ và đăng xuất.

## File được chỉnh sửa

1. `AdminApp/Views/Shared/_Layout.cshtml`
   - Dùng chung header/sidebar/content/footer cho các trang quản trị.
   - Nạp stylesheet theme sau stylesheet cũ và CSS scoped để các quy tắc chung được ưu tiên.
   - Thêm tiêu đề mặc định cho trang cũ chưa có page title.
   - Bổ sung hành vi đóng sidebar trên thiết bị nhỏ.

2. `AdminApp/Views/Shared/_Header.cshtml`
   - Thay header cũ nhiều thành phần minh họa bằng header gọn, có brand, nút sidebar, trạng thái hệ thống và menu tài khoản.
   - Giữ đường dẫn hồ sơ `NguoiDung/Index` và đăng xuất `Home/Logout`.

3. `AdminApp/Views/Shared/_Slidebar.cshtml`
   - Tổ chức lại menu theo nhóm nghiệp vụ, giữ các route hiện có.
   - Hiển thị trạng thái active theo controller/action.
   - Chỉ hiện mục quản lý nhân viên cho role Admin; các route nghiệp vụ hiện có vẫn được giữ.

4. `AdminApp/Views/Shared/_Footer.cshtml`
   - Footer tối giản, cùng style với hệ thống.

5. `AdminApp/wwwroot/css/admin-theme.css`
   - File design system mới: biến màu, typography, shell, responsive layout và style component dùng chung.

## Phạm vi giữ nguyên

- Không sửa Entity, DbContext hoặc schema database.
- Không sửa 7 file Migration/Snapshot trong bản ZIP đầu vào.
- Không đổi tên controller/action trong các module.
- Không xóa form đăng nhập Admin; `Home/Login.cshtml` tiếp tục là trang độc lập, không hiển thị sidebar quản trị.
- `WebApp` tiếp tục dùng layout cửa hàng trực tuyến riêng; không áp sidebar Admin lên trải nghiệm khách hàng. Theme cửa hàng vẫn dùng bảng màu xanh dương đã có.
- Một số view có CSS inline phục vụ riêng cho biểu đồ, bộ lọc hoặc thao tác đặc thù vẫn được giữ; theme chung chuẩn hóa các thành phần phổ biến nhưng không xóa mù các style chuyên biệt có nguy cơ làm hỏng tính năng.

## Kiểm tra đã thực hiện

- CSS mới được phân tích cú pháp bằng PostCSS: đạt.
- Kiểm tra sự tồn tại của Bootstrap 5 bundle và stylesheet theme: đạt.
- Kiểm tra stylesheet theme được nạp sau CSS scoped của AdminApp: đạt.
- Kiểm tra các trang Admin kế thừa `_Layout` qua `_ViewStart`; login là trang duy nhất chủ ý dùng layout độc lập: đạt.
- Đối chiếu 17 liên kết trong sidebar với controller/action hiện có (đã tính quy tắc bỏ hậu tố `Async` mặc định của MVC): đạt.
- So sánh byte của 7 file migration/snapshot với ZIP đầu vào: không thay đổi.
- Các file layout/header/sidebar/footer đều tồn tại và không rỗng.

## Chưa thể xác nhận

Môi trường chỉnh sửa không có .NET SDK/SQL Server và không chạy ứng dụng trong trình duyệt. Vì vậy chưa thực hiện được `dotnet build`, đăng nhập thực tế, kiểm thử tương tác modal/JS hoặc chụp ảnh các màn hình sau khi render. Các kiểm tra trên là kiểm tra tĩnh, không phải xác nhận runtime.

## Cách kiểm tra trên máy phát triển

1. Giải nén bản ZIP mới vào thư mục riêng.
2. Mở `DuAnBanMu.sln` bằng Visual Studio.
3. Restore NuGet Packages, sau đó Rebuild Solution.
4. Chạy `Shop_API` cùng `AdminApp`.
5. Đăng nhập Admin và lần lượt mở: Dashboard, Bán hàng tại quầy, Hóa đơn, Sản phẩm chi tiết, Chất liệu, Loại, Thương hiệu, Màu sắc, Xuất xứ, Voucher, Khuyến mãi, Thống kê và Quản lý nhân viên.
6. Kiểm tra sidebar trên màn hình desktop và thu nhỏ cửa sổ để kiểm tra menu trượt trên mobile/tablet.

Nếu gặp lỗi compile hoặc runtime, cần xử lý lỗi đó riêng; thay đổi giao diện này không yêu cầu tạo migration mới hay chạy `Update-Database`.
