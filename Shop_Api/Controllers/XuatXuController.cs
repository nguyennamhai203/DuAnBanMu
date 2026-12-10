using Microsoft.AspNetCore.Mvc;
using Shop_Api.Repository.IRepository;
using Shop_Models.Entities;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Shop_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class XuatXuController : ControllerBase
    {
        private readonly IXuatXuRepository res;
        public XuatXuController(IXuatXuRepository repository)
        {
            res = repository;
        }
        // GET: api/<XuatXuController>
        [HttpGet("Get-xuat-xu")]
        public async Task<IActionResult> GetXuatXuAsync(int? status,int page = 1)
        {
            try
            {
                var list = await res.GetListXuatXu(status,page);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        } 
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var list = await res.GetXuatXu();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        
        // POST api/<XuatXuController>
        [HttpPost("post-xuat-xu-param")]
        public async Task<IActionResult> PostXuatXuByParam(
            [FromQuery] Guid guid,
            [FromQuery] string maxuatxu,
            [FromQuery] string tenxuatxu,
            [FromQuery] int trangthai)
        {
            if (string.IsNullOrWhiteSpace(maxuatxu) || string.IsNullOrWhiteSpace(tenxuatxu))
            {
                return BadRequest(new { message = "Mã xuất xứ và tên xuất xứ không được để trống." });
            }

            var obj = new XuatXu
            {
                Guid = guid == Guid.Empty ? Guid.NewGuid() : guid,
                MaXuatXu = maxuatxu.Trim(),
                TenXuatXu = tenxuatxu.Trim(),
                TrangThai = trangthai
            };

            var result = await res.CreateXX(obj);
            return StatusCode(result.Code, result);
        }

        [HttpPut("put-xuat-xu")]
        public async Task<IActionResult> PutXuatXuAsync(
            [FromQuery] Guid id,
            [FromQuery] string maxuatxu,
            [FromQuery] string tenxuatxu,
            [FromQuery] int trangthai)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(new { message = "Id xuất xứ không hợp lệ." });
            }

            var obj = new XuatXu
            {
                Guid = id,
                MaXuatXu = maxuatxu,
                TenXuatXu = tenxuatxu,
                TrangThai = trangthai
            };

            var result = await res.UpdateXX(obj);
            return result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);
        }

        [HttpDelete("delete-xuat-xu")]
        public async Task<IActionResult> DeleteXuatXuAsync([FromQuery] Guid id)
        {
            if (id == Guid.Empty)
            {
                return BadRequest(new { message = "Id xuất xứ không hợp lệ." });
            }

            var result = await res.DeleteXX(id);
            return result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);
        }
    }
}