using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop_Api.Repository.IRepository;
using Shop_Models.Entities;
using Shop_Models.Heplers;
using Shop_Models.ViewModels.ChatLieu;

namespace Shop_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatLieuController : ControllerBase
    {
        private readonly IChatLieuRepository _repository;

        public ChatLieuController(IChatLieuRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("Get")]
        public async Task<IActionResult> Get(int? status, int page = 1)
        {
            var result = await _repository.GetAsync(status, page);
            return Ok(result);
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _repository.GetAllAsync();
            return Ok(result);
        }
        [HttpGet("GetById/{id:Guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _repository.GetByIdAsync(id);
            return result == null ? NotFound(new { message = "Không tìm thấy chất liệu." }) : Ok(result);
        }

        /*[Authorize(Roles = AppRole.Admin)]*/
        [HttpPost("post-chatlieu")]
        public async Task<IActionResult> PostAsync(CreateChatLieu obj)
        {
            if (obj == null)
            {
                return BadRequest("Du lieu them bi trong");
            }
            try
            {
                ChatLieu chatLieu = new ChatLieu();
                chatLieu.Guid = Guid.NewGuid();
                chatLieu.MaChatLieu = obj.MaChatLieu;
                chatLieu.TenChatLieu = obj.TenChatLieu;
                chatLieu.TrangThai = 0;
                var result = await _repository.CreateAsync(chatLieu);
                if (!result.IsSuccess)
                {
                    return StatusCode(result.Code, result);
                }

                return CreatedAtAction(nameof(GetById), new { id = chatLieu.Guid }, chatLieu);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        /*[Authorize(Roles = AppRole.Admin)]*/
        [HttpPut("Put/{id:Guid}")]
        public async Task<IActionResult> PutAsync(ChatLieu obj, Guid id)
        {
            if (obj == null)
            {
                return BadRequest(new { message = "Dữ liệu chất liệu không hợp lệ." });
            }

            var result = await _repository.UpdateAsync(obj, id);
            return result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);
        }

        /*[Authorize(Roles = AppRole.Admin)]*/
        [HttpDelete("Delete/{id:Guid}")]
        public async Task<IActionResult> DeleteChatLieuAsync(Guid id)
        {
            var result = await _repository.DeleteAsync(id);
            return result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);
        }
    }
}
