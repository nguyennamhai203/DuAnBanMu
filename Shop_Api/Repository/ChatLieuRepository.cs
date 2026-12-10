using Microsoft.EntityFrameworkCore;
using Shop_Api.AppDbContext;
using Shop_Api.Repository.IRepository;
using Shop_Models.Dto;
using Shop_Models.Entities;

namespace Shop_Api.Repository
{
    public class ChatLieuRepository : IChatLieuRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public static int PAGE_SIZE { get; set; } = 2;
        public ChatLieuRepository(ApplicationDbContext context)
        {
            _dbContext = context;
        }

        public async Task<ResponseDto> CreateAsync(ChatLieu model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.MaChatLieu) ||
                string.IsNullOrWhiteSpace(model.TenChatLieu))
            {
                return new ResponseDto
                {
                    Content = null,
                    IsSuccess = false,
                    Code = 400,
                    Message = "Mã chất liệu và tên chất liệu không được để trống.",
                };
            }

            var isDuplicate = await _dbContext.ChatLieus
                .AnyAsync(x => x.MaChatLieu == model.MaChatLieu.Trim());
            if (isDuplicate)
            {
                return new ResponseDto
                {
                    Content = null,
                    IsSuccess = false,
                    Code = 409,
                    Message = "Mã chất liệu đã tồn tại.",
                };
            }

            model.MaChatLieu = model.MaChatLieu.Trim();
            model.TenChatLieu = model.TenChatLieu.Trim();
            try
            {
                await _dbContext.ChatLieus.AddAsync(model);
                await _dbContext.SaveChangesAsync();
                return new ResponseDto
                {
                    Content = null,
                    IsSuccess = true,
                    Code = 200,
                    Message = "Thành Công",
                };
            }
            catch (Exception)
            {
                return new ResponseDto
                {
                    Content = null,
                    IsSuccess = false,
                    Code = 500,
                    Message = "Lỗi Hệ Thống",
                };
            }
        }

        public async Task<ResponseDto> UpdateAsync(ChatLieu model, Guid id)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.MaChatLieu) ||
                string.IsNullOrWhiteSpace(model.TenChatLieu))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Mã và tên chất liệu không được để trống." };
            }

            var chatLieu = await _dbContext.ChatLieus.FindAsync(id);
            if (chatLieu == null)
            {
                return new ResponseDto { IsSuccess = false, Code = 404, Message = "Không tìm thấy chất liệu." };
            }

            var normalizedCode = model.MaChatLieu.Trim();
            var isDuplicate = await _dbContext.ChatLieus.AnyAsync(x =>
                x.Guid != id && x.MaChatLieu == normalizedCode);
            if (isDuplicate)
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Mã chất liệu đã được sử dụng." };
            }

            try
            {
                chatLieu.MaChatLieu = normalizedCode;
                chatLieu.TenChatLieu = model.TenChatLieu.Trim();
                chatLieu.TrangThai = model.TrangThai;
                await _dbContext.SaveChangesAsync();
                return new ResponseDto { IsSuccess = true, Code = 200, Message = "Cập nhật chất liệu thành công." };
            }
            catch (DbUpdateException)
            {
                return new ResponseDto { IsSuccess = false, Code = 409, Message = "Không thể cập nhật chất liệu do dữ liệu đang được sử dụng." };
            }
            catch (Exception)
            {
                return new ResponseDto { IsSuccess = false, Code = 500, Message = "Không thể cập nhật chất liệu. Vui lòng thử lại." };
            }
        }

        public async Task<ResponseDto> DeleteAsync(Guid Id)
        {
            var chatLieu = await _dbContext.ChatLieus.FindAsync(Id);
            if (chatLieu == null)
            {
                return new ResponseDto
                {
                    Content = null,
                    IsSuccess = false,
                    Code = 404,
                    Message = "Không Tim Thấy Bản Ghi",
                };
            }
            try
            {
                _dbContext.ChatLieus.Remove(chatLieu);
                await _dbContext.SaveChangesAsync();
                return new ResponseDto
                {
                    Content = null,
                    IsSuccess = true,
                    Code = 200,
                    Message = "Xóa Thành Công",
                };
            }
            catch (Exception)
            {
                return new ResponseDto
                {
                    Content = null,
                    IsSuccess = false,
                    Code = 500,
                    Message = "Lỗi Hệ Thống",
                };
            }
        }

        public async Task<List<ChatLieu>> GetAllAsync()
        {
            return await _dbContext.ChatLieus
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<ChatLieu>> GetAsync(int? status, int page = 1)
        {
            page = Math.Max(page, 1);
            var query = _dbContext.ChatLieus.AsNoTracking();

            if (status.HasValue)
            {
                query = query.Where(x => x.TrangThai == status.Value);
            }

            return await query
                .OrderBy(x => x.TenChatLieu)
                .Skip((page - 1) * PAGE_SIZE)
                .Take(PAGE_SIZE)
                .Select(x => new ChatLieu
                {
                    Guid = x.Guid,
                    MaChatLieu = x.MaChatLieu,
                    TenChatLieu = x.TenChatLieu,
                    TrangThai = x.TrangThai
                })
                .ToListAsync();
        }

        public async Task<ChatLieu?> GetByIdAsync(Guid id)
        {
            return await _dbContext.ChatLieus.AsNoTracking()
                .FirstOrDefaultAsync(x => x.Guid == id);
        }
    }
}
