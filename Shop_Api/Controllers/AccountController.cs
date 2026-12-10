using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shop_Api.Repository.IRepository;
using Shop_Models.Dto;

namespace Shop_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountRepository _accountRepository;
        public AccountController(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        [HttpPost("SignUp")]
        public async Task<IActionResult> SignUp(SignUpDto signUpModel)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = await _accountRepository.SignUpAsync(signUpModel);
            if (result.Succeeded)
            {
                return Ok(new { message = "Đăng ký thành công." });
            }

            return BadRequest(new
            {
                message = "Đăng ký không thành công.",
                errors = result.Errors.Select(error => error.Description)
            });
        } 
        
        [HttpPost("SignUpKhacHangAsync")]
        public async Task<IActionResult> SignUpKhacHangAsync(SignUpDto signUpModel)
        {
            var result = await _accountRepository.SignUpKhacHangAsync(signUpModel);
            if (result.IsSuccess)
            {
                return Ok(result);
            }
			else return BadRequest(result);

		}

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new LoginResponseDto
                {
                    Success = false,
                    Code = 400,
                    Message = "Dữ liệu đăng nhập không hợp lệ."
                });
            }

            var result = await _accountRepository.LoginAsync(loginDto);
            if (result.Success != true)
            {
                var statusCode = result.Code switch
                {
                    400 => StatusCodes.Status400BadRequest,
                    403 => StatusCodes.Status403Forbidden,
                    _ => StatusCodes.Status401Unauthorized
                };
                return StatusCode(statusCode, result);
            }

            return Ok(result);
        }

        [HttpPut("UpdateTT")]
        public async Task<IActionResult> UpdateTT(Guid Id, UpdateUserInfoDto loginDto, string Pass)
        {
            var result = await _accountRepository.UpdateUserInfoAndSendVerificationEmail(Id, loginDto, Pass);
            if (result)
            {
                return Ok(result);
            }
            else return Unauthorized();
        }

        [HttpPost("MailToAdmin")]
        public async Task<IActionResult> Mail(string mail)
        {
            var result = await _accountRepository.SendEmailAsync(mail, null, null);
            return result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);
        }

        [HttpPost("QuenMK")]
        public async Task<IActionResult> QuenMK(string mail, string codeconfirm, string newPass)
        {
            var result = await _accountRepository.QuenMk(codeconfirm, mail, newPass);
            return result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);
        }


        [HttpPost("XacNhan")]
        public async Task<IActionResult> XacNhan(SignUpDto model, string mail, string codeconfirm)
        {
            var result = await _accountRepository.XacNhanTaoTkChoNhanVienAsync(model, codeconfirm, mail);
            return result.IsSuccess ? Ok(result) : StatusCode(result.Code, result);
        }
        
        [HttpGet("FindProfileOfUser")]
        public async Task<IActionResult> FindProfileOfUser(string userName)
        {
            var result = await _accountRepository.FindProfileOfUser(userName);
            return result is not null ? Ok(result) : NotFound(new { message = "Không tìm thấy người dùng." });
        }
        
        [HttpPut("CapNhatMatKhau")]
        public async Task<IActionResult> CapNhatMatKhau(DoiMatKhauDto obj)
        {
            var result = await _accountRepository.CapNhatMatKhau(obj);
            return StatusCode(result.Code, result);
        }
        
        [HttpPut("CapNhatSDTDiaChi")]
        public async Task<IActionResult> CapNhatSDTDiaChi(userSDTDiaChi obj)
        {
            var result = await _accountRepository.CapNhatSDTDiaChi(obj);
            return StatusCode(result.Code, result);
        }
        
        [HttpGet("GetNguoiDung")]
        public async Task<IActionResult> GetNguoiDung(int? status,int page)
        {
            var result = await _accountRepository.GetAllNguoiDungAsync(status,page);
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest(result);
        } 
        
        [HttpGet("DanhSachNhanVien")]
        public async Task<IActionResult> DanhSachNhanVien()
        {
            var result = await _accountRepository.DanhSachNhanVien();
            if (result != null)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
       
    }
}
