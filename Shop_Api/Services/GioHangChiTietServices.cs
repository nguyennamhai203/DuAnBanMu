using Microsoft.AspNetCore.Identity;
using Shop_Api.Repository.IRepository;
using Shop_Api.Services.IServices;
using Shop_Models.Dto;
using Shop_Models.Entities;

namespace Shop_Api.Services
{
    public class GioHangChiTietServices : IGioHangChiTietServices
    {
        private readonly IGioHangChiTietRepository _reposGioHangChiTiet;
        private readonly IGioHangRepository _reposGioHang;
        private readonly IChiTietSanPhamRepository _reposSanPhamChiTiet;
        private readonly UserManager<NguoiDung> _userManager;

        public GioHangChiTietServices(IGioHangChiTietRepository reposGioHangChiTiet, IGioHangRepository reposGioHang,
            IChiTietSanPhamRepository reposSanPhamChiTiet, UserManager<NguoiDung> userManager)
        {
            _reposGioHangChiTiet = reposGioHangChiTiet;
            _reposGioHang = reposGioHang;
            _reposSanPhamChiTiet = reposSanPhamChiTiet;
            _userManager = userManager;
        }
        public async Task<ResponseDto> AddCart(string userName, string codeProductDetail, int? soluong)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(codeProductDetail))
            {
                return ErrorResponse("Thiếu tên tài khoản hoặc mã sản phẩm.", 400);
            }

            if (soluong < 0)
            {
                return ErrorResponse("Số lượng phải lớn hơn 0.", 400);
            }

            var quantity = soluong.GetValueOrDefault(1);
            if (quantity == 0)
            {
                quantity = 1;
            }

            try
            {
                var user = await _userManager.FindByNameAsync(userName.Trim());
                if (user is null)
                {
                    return ErrorResponse("Không tìm thấy tài khoản.", 404);
                }

                var products = await _reposSanPhamChiTiet.GetAllAsync(1);
                var product = products.FirstOrDefault(item => item.MaSanPhamChiTiet == codeProductDetail);
                if (product is null)
                {
                    return ErrorResponse("Không tìm thấy sản phẩm.", 404);
                }

                if (!product.SoLuongTon.HasValue || product.SoLuongTon.Value <= 0)
                {
                    return ErrorResponse("Sản phẩm hiện đang hết hàng.", 409);
                }

                if (quantity > product.SoLuongTon.Value)
                {
                    return ErrorResponse("Số lượng yêu cầu vượt quá số lượng tồn kho.", 409);
                }

                var userCart = await _reposGioHang.GetByIdGioHang(user.Id);
                if (!userCart.IsSuccess && userCart.Code is not (404 or 405))
                {
                    return ErrorResponse("Không thể kiểm tra giỏ hàng hiện tại.", userCart.Code);
                }

                if (userCart.IsSuccess)
                {
                    var cartDetails = await _reposGioHangChiTiet.GetAll();
                    var existingDetail = cartDetails.FirstOrDefault(item =>
                        item.GioHangId == user.Id && item.ChiTietSanPhamId == product.Id);

                    if (existingDetail is not null)
                    {
                        var newQuantity = existingDetail.SoLuong + quantity;
                        if (newQuantity > product.SoLuongTon.Value)
                        {
                            return ErrorResponse("Tổng số lượng trong giỏ vượt quá số lượng tồn kho.", 409);
                        }

                        existingDetail.SoLuong = newQuantity;
                        if (!await _reposGioHangChiTiet.Updatesync(existingDetail))
                        {
                            return ErrorResponse("Không thể cập nhật số lượng sản phẩm trong giỏ hàng.", 500);
                        }

                        return SuccessResponse(existingDetail, 200, "Đã cập nhật giỏ hàng.");
                    }
                }
                else
                {
                    var newCart = new GioHang { IdNguoiDung = user.Id, TrangThai = 1 };
                    var createCartResult = await _reposGioHang.CreateGioHang(newCart);
                    if (!createCartResult.IsSuccess)
                    {
                        return ErrorResponse("Không thể tạo giỏ hàng.", createCartResult.Code);
                    }
                }

                var newCartDetail = new GioHangChiTiet
                {
                    Id = Guid.NewGuid(),
                    ChiTietSanPhamId = product.Id,
                    GioHangId = user.Id,
                    SoLuong = quantity,
                    TrangThai = 1
                };

                if (!await _reposGioHangChiTiet.CreateAsync(newCartDetail))
                {
                    return ErrorResponse("Không thể thêm sản phẩm vào giỏ hàng.", 500);
                }

                return SuccessResponse(newCartDetail, 200, "Thêm sản phẩm vào giỏ hàng thành công.");
            }
            catch (Exception)
            {
                return ErrorResponse("Đã xảy ra lỗi khi cập nhật giỏ hàng.", 500);
            }
        }

        private ResponseDto ErrorResponse(string message, int code)
        {
            return new ResponseDto
            {
                Content = null,
                IsSuccess = false,
                Code = code,
                Message = message
            };
        }

        private ResponseDto SuccessResponse(object result, int code, string message)
        {
            return new ResponseDto
            {
                Content = result,
                IsSuccess = true,
                Code = code,
                Message = message
            };
        }

        public async Task<ResponseDto> CongQuantityCartDetail(Guid idCartDetail)
        {
            return await CongOrTruQuantityCartDetail(idCartDetail, 1);
        }

        public async Task<ResponseDto> GetAllCarts()
        {
            var cartDetails = await _reposGioHangChiTiet.GetAll();
            var items = cartDetails.ToList();
            return new ResponseDto
            {
                Content = items,
                Count = items.Count,
                IsSuccess = true,
                Code = 200,
                Message = "Lấy danh sách giỏ hàng thành công."
            };
        }

        public async Task<ResponseDto> GetCartById(Guid id)
        {
            var cartDetail = await _reposGioHangChiTiet.GetById(id);
            return cartDetail is null
                ? ErrorResponse("Không tìm thấy sản phẩm trong giỏ hàng.", 404)
                : SuccessResponse(cartDetail, 200, "Lấy thông tin giỏ hàng thành công.");
        }

        public Task<ResponseDto> GetCartJoinForUser(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return Task.FromResult(ErrorResponse("Tên tài khoản không được để trống.", 400));
            }

            return _reposGioHangChiTiet.GetCartJoinForUser(username.Trim());
        }

        public async Task<ResponseDto> TruQuantityCartDetail(Guid idCartDetail)
        {
            return await CongOrTruQuantityCartDetail(idCartDetail, -1);
        }

        public async Task<ResponseDto> CapNhatSoLuongCartDetail(Guid idCartDetail, int soLuong)
        {
            try
            {
                var cartDetailX = await _reposGioHangChiTiet.GetById(idCartDetail);

                if (cartDetailX == null)
                {
                    return ErrorResponse("Không tìm thấy giỏ hàng chi tiết", 404);
                }

                if (soLuong <= 0)
                {
                    return ErrorResponse("Số lượng sản phẩm phải lớn hơn 0.", 400);
                }

                var products = await _reposSanPhamChiTiet.GetAsync();
                var product = products.FirstOrDefault(item => item.Id == cartDetailX.ChiTietSanPhamId);
                if (product?.SoLuongTon is int stock && soLuong > stock)
                {
                    return ErrorResponse("Số lượng yêu cầu vượt quá số lượng tồn kho.", 409);
                }

                cartDetailX.SoLuong = soLuong;
                if (await _reposGioHangChiTiet.Updatesync(cartDetailX))
                {
                    return SuccessResponse(cartDetailX, 200, "Cập nhật số lượng sản phẩm thành công.");
                }
                else
                {
                    return ErrorResponse("Thất bại", 404);
                }
            }
            catch (Exception)
            {
                return ErrorResponse("Đã xảy ra lỗi khi cập nhật giỏ hàng.", 500);
            }
        }

        public async Task<ResponseDto> DeleteCartDetail(Guid idCartDetail)
        {
            try
            {
                var cartDetailX = await _reposGioHangChiTiet.GetById(idCartDetail);

                if (cartDetailX == null)
                {
                    return ErrorResponse("Không tìm thấy giỏ hàng chi tiết", 404);
                }

                if (await _reposGioHangChiTiet.Deletesync(idCartDetail))
                {
                    return SuccessResponse(cartDetailX, 200, "Xóa sản phẩm khỏi giỏ hàng thành công.");
                }
                else
                {
                    return ErrorResponse("Thất bại", 404);
                }
            }
            catch (Exception)
            {
                return ErrorResponse("Đã xảy ra lỗi khi cập nhật giỏ hàng.", 500);
            }
        }

        public async Task<ResponseDto> CongOrTruQuantityCartDetail(Guid idCartDetail, int changeAmount)
        {
            try
            {
                var cartDetailX = await _reposGioHangChiTiet.GetById(idCartDetail);

                if (cartDetailX == null)
                {
                    return ErrorResponse("Không tìm thấy giỏ hàng chi tiết", 404);
                }

                var newQuantity = cartDetailX.SoLuong + changeAmount;
                if (newQuantity <= 0)
                {
                    return ErrorResponse("Số lượng sản phẩm không thể nhỏ hơn 1.", 400);
                }

                if (changeAmount > 0)
                {
                    var products = await _reposSanPhamChiTiet.GetAsync();
                    var product = products.FirstOrDefault(item => item.Id == cartDetailX.ChiTietSanPhamId);
                    if (product?.SoLuongTon is int stock && newQuantity > stock)
                    {
                        return ErrorResponse("Số lượng yêu cầu vượt quá số lượng tồn kho.", 409);
                    }
                }

                cartDetailX.SoLuong = newQuantity;
                if (await _reposGioHangChiTiet.Updatesync(cartDetailX))
                {
                    return SuccessResponse(cartDetailX, 200, $"{(changeAmount > 0 ? "Tăng" : "Giảm")} số lượng sản phẩm thành công.");
                }
                else
                {
                    return ErrorResponse("Thất bại", 404);
                }
            }
            catch (Exception)
            {
                return ErrorResponse("Đã xảy ra lỗi khi cập nhật giỏ hàng.", 500);
            }
        }
    }
}
