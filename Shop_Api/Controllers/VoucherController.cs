using Microsoft.AspNetCore.Mvc;
using Shop_Api.Repository.IRepository;
using Shop_Models.Entities;
using Shop_Models.ViewModels.Vouchers;

namespace Shop_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoucherController : ControllerBase
    {
        private readonly IVoucherRepository _repository;

        public VoucherController(IVoucherRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("get-voucher")]
        public async Task<IActionResult> GetVoucherAsync(int? status, int page = 1)
        {
            var list = await _repository.GetListVoucher(status, page);
            return Ok(list);
        }

        [HttpPost("post-voucher")]
        public async Task<IActionResult> PostVoucherAsync([FromBody] CreateVoucher? createVoucher)
        {
            if (createVoucher == null)
            {
                return BadRequest(new { message = "Dữ liệu voucher không hợp lệ." });
            }

            var voucher = new Voucher
            {
                Guid = Guid.NewGuid(),
                MaVoucher = createVoucher.MaVoucher,
                TenVoucher = createVoucher.TenVoucher,
                SoLuong = createVoucher.SoLuong,
                PhanTramGiam = createVoucher.PhanTramGiam,
                NgayBatDau = createVoucher.NgayBatDau,
                NgayHetHan = createVoucher.NgayHetHan,
                TrangThai = createVoucher.TrangThai ?? 0
            };

            var result = await _repository.CreateVoucher(voucher);
            if (!result.IsSuccess)
            {
                return StatusCode(result.Code, result);
            }

            return CreatedAtAction(nameof(GetByIdVoucher), new { id = voucher.Guid }, voucher);
        }

        [HttpPut("put-voucher/{id:Guid}")]
        public async Task<IActionResult> PutVoucherAsync([FromBody] Voucher? voucher, Guid id)
        {
            if (voucher == null)
            {
                return BadRequest(new { message = "Dữ liệu voucher không hợp lệ." });
            }

            var result = await _repository.UpdateVoucher(voucher, id);
            return result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);
        }

        [HttpDelete("removeVoucher/{id:Guid}")]
        public async Task<IActionResult> RemoveVoucherAsync(Guid id)
        {
            var result = await _repository.DeleteVoucher(id);
            return result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);
        }

        [HttpGet("getAllVoucher")]
        public async Task<IActionResult> GetVoucher()
        {
            var list = await _repository.GetVoucher();
            return Ok(list);
        }

        [HttpGet("get-byid-voucher/{id:Guid}")]
        public async Task<IActionResult> GetByIdVoucher(Guid id)
        {
            var voucher = await _repository.GetByIdVoucher(id);
            return voucher == null ? NotFound(new { message = "Không tìm thấy voucher." }) : Ok(voucher);
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            var list = await _repository.GetAll();
            return Ok(list);
        }
    }
}
