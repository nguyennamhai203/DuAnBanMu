using Microsoft.EntityFrameworkCore;
using Shop_Api.AppDbContext;
using Shop_Api.Repository.IRepository;
using Shop_Models.Dto;
using Shop_Models.Entities;

namespace Shop_Api.Repository
{
    public class VoucherRepository : IVoucherRepository
    {
        private const int PageSize = 10;
        private readonly ApplicationDbContext _context;

        public VoucherRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseDto> CreateVoucher(Voucher add)
        {
            var validationMessage = ValidateVoucher(add);
            if (validationMessage != null)
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = validationMessage };
            }

            var normalizedCode = add.MaVoucher!.Trim();
            var isDuplicate = await _context.Vouchers.AnyAsync(x =>
                x.MaVoucher != null && x.MaVoucher.ToUpper() == normalizedCode.ToUpper());
            if (isDuplicate)
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Mã voucher đã tồn tại." };
            }

            try
            {
                add.MaVoucher = normalizedCode;
                add.TenVoucher = add.TenVoucher!.Trim();
                add.Guid = add.Guid == Guid.Empty ? Guid.NewGuid() : add.Guid;
                await _context.Vouchers.AddAsync(add);
                await _context.SaveChangesAsync();
                return new ResponseDto { IsSuccess = true, Code = 201, Message = "Tạo voucher thành công.", Content = add };
            }
            catch (DbUpdateException)
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Không thể lưu voucher. Hãy kiểm tra mã voucher và dữ liệu liên quan." };
            }
            catch (Exception)
            {
                return new ResponseDto { IsSuccess = false, Code = 500, Message = "Không thể tạo voucher. Vui lòng thử lại." };
            }
        }

        public async Task<ResponseDto> DeleteVoucher(Guid id)
        {
            var voucher = await _context.Vouchers.FirstOrDefaultAsync(x => x.Guid == id);
            if (voucher == null)
            {
                return new ResponseDto { IsSuccess = false, Code = 404, Message = "Không tìm thấy voucher." };
            }

            try
            {
                _context.Vouchers.Remove(voucher);
                await _context.SaveChangesAsync();
                return new ResponseDto { IsSuccess = true, Code = 200, Message = "Xóa voucher thành công." };
            }
            catch (DbUpdateException)
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Voucher đang được sử dụng và không thể xóa." };
            }
            catch (Exception)
            {
                return new ResponseDto { IsSuccess = false, Code = 500, Message = "Không thể xóa voucher. Vui lòng thử lại." };
            }
        }

        public async Task<Voucher?> GetByIdVoucher(Guid id)
        {
            return await _context.Vouchers.AsNoTracking().FirstOrDefaultAsync(x => x.Guid == id);
        }

        public async Task<List<Voucher>> GetListVoucher(int? status, int page = 1)
        {
            page = Math.Max(page, 1);
            var query = _context.Vouchers.AsNoTracking();
            if (status.HasValue)
            {
                query = query.Where(x => x.TrangThai == status.Value);
            }

            return await query
                .OrderByDescending(x => x.NgayBatDau)
                .ThenBy(x => x.MaVoucher)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }

        public async Task<List<Voucher>> GetAll()
        {
            return await _context.Vouchers
                .AsNoTracking()
                .OrderByDescending(x => x.NgayBatDau)
                .ThenBy(x => x.MaVoucher)
                .ToListAsync();
        }

        public async Task<List<Voucher>> GetVoucher()
        {
            return await _context.Vouchers
                .AsNoTracking()
                .OrderByDescending(x => x.NgayBatDau)
                .ThenBy(x => x.MaVoucher)
                .ToListAsync();
        }

        public async Task<ResponseDto> UpdateVoucher(Voucher update, Guid id)
        {
            var validationMessage = ValidateVoucher(update);
            if (validationMessage != null)
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = validationMessage };
            }

            var existingVoucher = await _context.Vouchers.FirstOrDefaultAsync(x => x.Guid == id);
            if (existingVoucher == null)
            {
                return new ResponseDto { IsSuccess = false, Code = 404, Message = "Không tìm thấy voucher." };
            }

            var normalizedCode = update.MaVoucher!.Trim();
            var isDuplicate = await _context.Vouchers.AnyAsync(x =>
                x.Guid != id && x.MaVoucher != null && x.MaVoucher.ToUpper() == normalizedCode.ToUpper());
            if (isDuplicate)
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Mã voucher đã được sử dụng." };
            }

            try
            {
                existingVoucher.MaVoucher = normalizedCode;
                existingVoucher.TenVoucher = update.TenVoucher!.Trim();
                existingVoucher.PhanTramGiam = update.PhanTramGiam;
                existingVoucher.SoLuong = update.SoLuong;
                existingVoucher.NgayBatDau = update.NgayBatDau;
                existingVoucher.NgayHetHan = update.NgayHetHan;
                existingVoucher.TrangThai = update.TrangThai;

                await _context.SaveChangesAsync();
                return new ResponseDto { IsSuccess = true, Code = 200, Message = "Cập nhật voucher thành công." };
            }
            catch (DbUpdateException)
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Không thể cập nhật voucher do dữ liệu đang được sử dụng." };
            }
            catch (Exception)
            {
                return new ResponseDto { IsSuccess = false, Code = 500, Message = "Không thể cập nhật voucher. Vui lòng thử lại." };
            }
        }

        private static string? ValidateVoucher(Voucher? voucher)
        {
            if (voucher == null || string.IsNullOrWhiteSpace(voucher.MaVoucher) ||
                string.IsNullOrWhiteSpace(voucher.TenVoucher))
            {
                return "Mã voucher và tên voucher không được để trống.";
            }

            if (voucher.PhanTramGiam.HasValue &&
                (voucher.PhanTramGiam.Value < 1 || voucher.PhanTramGiam.Value > 100))
            {
                return "Phần trăm giảm phải nằm trong khoảng từ 1 đến 100.";
            }

            if (voucher.SoLuong.HasValue && voucher.SoLuong.Value < 0)
            {
                return "Số lượng voucher không được là số âm.";
            }

            if (voucher.NgayBatDau.HasValue && voucher.NgayHetHan.HasValue &&
                voucher.NgayHetHan.Value < voucher.NgayBatDau.Value)
            {
                return "Ngày hết hạn phải bằng hoặc sau ngày bắt đầu.";
            }

            return null;
        }
    }
}
