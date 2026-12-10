# BeHat Premium UI refresh

## Phạm vi
- Làm mới hệ thống giao diện dùng chung cho WebApp (cửa hàng) và AdminApp (quản trị).
- Áp dụng thống nhất cho toàn bộ 109 Razor views `.cshtml` thông qua shared layouts và theme CSS.
- Không thay đổi Controller, Model, API, nghiệp vụ, truy vấn dữ liệu hoặc mã JavaScript xử lý chức năng.

## Tệp giao diện được cập nhật
- `WebApp/wwwroot/css/storefront-theme.css`: giao diện cửa hàng cao cấp, header, banner, thẻ sản phẩm, biểu mẫu, bảng, modal, giỏ hàng và responsive.
- `AdminApp/wwwroot/css/admin-theme.css`: giao diện quản trị, tiêu đề trang, thẻ nội dung, bảng dữ liệu, biểu mẫu, nút, modal, phân trang và responsive.

## Lưu ý
Dự án dùng Razor MVC (`.cshtml`), không có HTML tĩnh `.html`. Các view dùng chung layout sẽ nhận theme mới tự động. Các partial view cũng kế thừa giao diện từ layout trang cha.
