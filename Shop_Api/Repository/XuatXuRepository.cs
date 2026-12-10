using Shop_Api.AppDbContext;
using Shop_Api.Repository.IRepository;
using Shop_Models.Dto;
using Shop_Models.Entities;
using Microsoft.EntityFrameworkCore;
namespace Shop_Api.Repository
{
    public class XuatXuRepository : IXuatXuRepository
    {
        private readonly ApplicationDbContext contextXX;
        private const int PAGE_SIZE = 10;
        public XuatXuRepository(ApplicationDbContext context)
        {
            contextXX = context;
        }
        public async Task<ResponseDto> CreateXX(XuatXu add)
        {
            if (add == null || string.IsNullOrWhiteSpace(add.MaXuatXu) ||
                string.IsNullOrWhiteSpace(add.TenXuatXu))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Mã và tên xuất xứ không được để trống." };
            }

            var normalizedCode = add.MaXuatXu.Trim();
            if (await contextXX.XuatXus.AnyAsync(x => x.MaXuatXu == normalizedCode))
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Mã xuất xứ đã tồn tại." };
            }

            try
            {
                add.MaXuatXu = normalizedCode;
                add.TenXuatXu = add.TenXuatXu.Trim();
                await contextXX.XuatXus.AddAsync(add);
                await contextXX.SaveChangesAsync();
                return new ResponseDto { IsSuccess = true, Code = 201, Message = "Tạo xuất xứ thành công." };
            }
            catch (DbUpdateException)
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Không thể lưu xuất xứ do dữ liệu bị trùng hoặc đang được sử dụng." };
            }
            catch (Exception)
            {
                return new ResponseDto { IsSuccess = false, Code = 500, Message = "Không thể tạo xuất xứ. Vui lòng thử lại." };
            }
        }

        public async Task<ResponseDto> DeleteXX(Guid id)
        {
            var existing = await contextXX.XuatXus.FindAsync(id);
            if (existing == null)
            {
                return new ResponseDto { IsSuccess = false, Code = 404, Message = "Không tìm thấy xuất xứ." };
            }


            try
            {
                contextXX.XuatXus.Remove(existing);
                await contextXX.SaveChangesAsync();
                return new ResponseDto { IsSuccess = true, Code = 200, Message = "Xóa xuất xứ thành công." };
            }
            catch (DbUpdateException)
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Xuất xứ đang được sử dụng, không thể xóa." };
            }
            catch (Exception)
            {
                return new ResponseDto { IsSuccess = false, Code = 500, Message = "Không thể xóa xuất xứ. Vui lòng thử lại." };
            }
        }

        public async Task<List<XuatXu>> GetListXuatXu(int? status, int page = 1)
        {
            page = Math.Max(page, 1);
            var query = contextXX.XuatXus.AsNoTracking();
            if (status.HasValue)
            {
                query = query.Where(x => x.TrangThai == status.Value);
            }

            return await query
                .OrderBy(x => x.TenXuatXu)
                .Skip((page - 1) * PAGE_SIZE)
                .Take(PAGE_SIZE)
                .ToListAsync();
        }

        public async Task<List<XuatXu>> GetXuatXu()
        {
            return await contextXX.XuatXus
                .AsNoTracking()
                .OrderBy(x => x.TenXuatXu)
                .ToListAsync();
        }

        public async Task<ResponseDto> UpdateXX(XuatXu update)
        {
            if (update == null || string.IsNullOrWhiteSpace(update.MaXuatXu) ||
                string.IsNullOrWhiteSpace(update.TenXuatXu))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Mã và tên xuất xứ không được để trống." };
            }

            var existing = await contextXX.XuatXus.FindAsync(update.Guid);
            if (existing == null)
            {
                return new ResponseDto { IsSuccess = false, Code = 404, Message = "Không tìm thấy xuất xứ." };
            }

            var normalizedCode = update.MaXuatXu.Trim();
            var duplicateCode = await contextXX.XuatXus.AnyAsync(x =>
                x.Guid != update.Guid && x.MaXuatXu == normalizedCode);
            if (duplicateCode)
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Mã xuất xứ đã được sử dụng." };
            }

            try
            {
                existing.MaXuatXu = normalizedCode;
                existing.TenXuatXu = update.TenXuatXu.Trim();
                existing.TrangThai = update.TrangThai;
                await contextXX.SaveChangesAsync();
                return new ResponseDto { IsSuccess = true, Code = 200, Message = "Cập nhật xuất xứ thành công." };
            }
            catch (Exception)
            {
                return new ResponseDto { IsSuccess = false, Code = 500, Message = "Không thể cập nhật xuất xứ. Vui lòng thử lại." };
            }
        }

        public async Task<ResponseDto> GetByIdXuatXu(Guid id)
        {
            try
            {
                var item = await contextXX.XuatXus.AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Guid == id);
                if (item == null)
                {
                    return new ResponseDto { IsSuccess = false, Code = 404, Message = "Không tìm thấy xuất xứ." };
                }

                return new ResponseDto { IsSuccess = true, Content = item, Code = 200, Message = "Tìm thấy xuất xứ." };
            }
            catch (Exception)
            {
                return new ResponseDto { IsSuccess = false, Code = 500, Message = "Không thể truy xuất xuất xứ." };
            }
        }

    }
}