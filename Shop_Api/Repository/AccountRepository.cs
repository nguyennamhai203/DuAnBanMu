using MailKit.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MimeKit;
using Shop_Api.AppDbContext;
using Shop_Api.Repository.IRepository;
using Shop_Models.Dto;
using Shop_Models.Entities;
using Shop_Models.Heplers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Shop_Api.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly UserManager<NguoiDung> _userManager;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<ChucVu> _roleManager;
        private readonly ApplicationDbContext _context;


        public AccountRepository(UserManager<NguoiDung> userManager,
            IConfiguration configuration, RoleManager<ChucVu> roleManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _configuration = configuration;
            _roleManager = roleManager;
            _context = context;
        }


        public async Task<ProfileOfUserDto?> FindProfileOfUser(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                return null;
            }

            var user = await _userManager.FindByNameAsync(userName.Trim());
            if (user is null)
            {
                return null;
            }

            return new ProfileOfUserDto
            {
                Id = user.Id,
                TenTaiKhoan = user.UserName,
                TenNguoiDung = user.TenNguoiDung,
                soDienThoai = user.SoDienThoai,
                DiaChi = user.DiaChi,
                Email = user.Email,
                GioiTinh = user.GioiTinh
            };
        }


        public async Task<ResponseDto> CapNhatMatKhau(DoiMatKhauDto obj)
        {
            if (obj is null || string.IsNullOrWhiteSpace(obj.UserName) ||
                string.IsNullOrWhiteSpace(obj.OldPass) || string.IsNullOrWhiteSpace(obj.NewPass))
            {
                return new ResponseDto { IsSuccess = false, Message = "Vui lòng nhập đầy đủ thông tin.", Code = 400 };
            }

            if (obj.NewPass != obj.RemindNewPass)
            {
                return new ResponseDto { IsSuccess = false, Message = "Mật khẩu xác nhận không trùng khớp.", Code = 400 };
            }

            var user = await _userManager.FindByNameAsync(obj.UserName.Trim());
            if (user is null)
            {
                return new ResponseDto { IsSuccess = false, Message = "Không tìm thấy tài khoản.", Code = 404 };
            }

            if (!await _userManager.CheckPasswordAsync(user, obj.OldPass))
            {
                return new ResponseDto { IsSuccess = false, Message = "Mật khẩu cũ không chính xác.", Code = 400 };
            }

            if (await _userManager.CheckPasswordAsync(user, obj.NewPass))
            {
                return new ResponseDto { IsSuccess = false, Message = "Mật khẩu mới phải khác mật khẩu cũ.", Code = 400 };
            }

            var result = await _userManager.ChangePasswordAsync(user, obj.OldPass, obj.NewPass);
            return result.Succeeded
                ? new ResponseDto { IsSuccess = true, Message = "Cập nhật mật khẩu thành công.", Code = 200 }
                : new ResponseDto
                {
                    IsSuccess = false,
                    Message = string.Join(" ", result.Errors.Select(error => error.Description)),
                    Code = 400
                };
        }

        public async Task<ResponseDto> CapNhatSDTDiaChi(userSDTDiaChi obj)
        {
            if (obj is null || string.IsNullOrWhiteSpace(obj.userName) ||
                string.IsNullOrWhiteSpace(obj.SDT) || string.IsNullOrWhiteSpace(obj.DiaChi))
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Vui lòng nhập đầy đủ tên tài khoản, số điện thoại và địa chỉ.",
                    Code = 400
                };
            }

            if (!IsValidPhoneNumber(obj.SDT))
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Số điện thoại phải gồm 10 hoặc 11 chữ số và bắt đầu bằng số 0.",
                    Code = 400
                };
            }

            var user = await _userManager.FindByNameAsync(obj.userName.Trim());
            if (user is null)
            {
                return new ResponseDto { IsSuccess = false, Message = "Không tìm thấy người dùng.", Code = 404 };
            }

            user.SoDienThoai = obj.SDT.Trim();
            user.DiaChi = obj.DiaChi.Trim();
            var result = await _userManager.UpdateAsync(user);

            return result.Succeeded
                ? new ResponseDto { IsSuccess = true, Content = null, Message = "Cập nhật thông tin thành công.", Code = 200 }
                : new ResponseDto
                {
                    IsSuccess = false,
                    Message = string.Join(" ", result.Errors.Select(error => error.Description)),
                    Code = 400
                };
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto model)
        {
            if (model is null || string.IsNullOrWhiteSpace(model.NameAccount) || string.IsNullOrWhiteSpace(model.Password))
            {
                return new LoginResponseDto
                {
                    Message = "Vui lòng nhập tên tài khoản và mật khẩu.",
                    Success = false,
                    Code = 400
                };
            }

            var user = await _userManager.FindByNameAsync(model.NameAccount.Trim());
            if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                return new LoginResponseDto
                {
                    Message = "Thông tin tài khoản hoặc mật khẩu không chính xác.",
                    Success = false,
                    Code = 401
                };
            }

            var roles = await _userManager.GetRolesAsync(user);
            // Ưu tiên role quản trị để người có nhiều role vẫn đăng nhập đúng khu vực.
            var role = roles.Contains("Admin", StringComparer.OrdinalIgnoreCase)
                ? "Admin"
                : roles.Contains("NhanVien", StringComparer.OrdinalIgnoreCase)
                    ? "NhanVien"
                    : roles.FirstOrDefault();
            if (string.IsNullOrWhiteSpace(role))
            {
                return new LoginResponseDto
                {
                    Message = "Tài khoản chưa được phân quyền. Vui lòng liên hệ quản trị viên.",
                    Success = false,
                    Code = 403
                };
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.UserName ?? model.NameAccount.Trim()),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            claims.AddRange(roles.Select(userRole => new Claim(ClaimTypes.Role, userRole)));

            var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]!));
            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(30),
                claims: claims,
                signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

            // Không trả đối tượng NguoiDung ra response để tránh lộ PasswordHash/SecurityStamp.
            return new LoginResponseDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                Result = null,
                Role = role,
                Success = true,
                Code = 200,
                Message = "Đăng nhập thành công."
            };
        }



        public async Task<bool> CheckPass(string username, string Pass)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(Pass))
            {
                return false;
            }

            var user = await _userManager.FindByNameAsync(username.Trim());
            return user is not null && await _userManager.CheckPasswordAsync(user, Pass);
        }




        public async Task<IdentityResult> SignUpAsync(SignUpDto model)
        {
            if (model is null || string.IsNullOrWhiteSpace(model.UserName) ||
                string.IsNullOrWhiteSpace(model.PassWord))
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "InvalidRegistrationData",
                    Description = "Vui lòng nhập tên tài khoản và mật khẩu."
                });
            }

            var user = new NguoiDung
            {
                MaNguoiDung = GenerateUserCode(model.UserName),
                TenNguoiDung = model.TenNguoiDung?.Trim(),
                TrangThai = 1,
                UserName = model.UserName.Trim(),
                Email = model.Email?.Trim(),
                SoDienThoai = model.SDT
            };

            var result = await _userManager.CreateAsync(user, model.PassWord);
            if (!result.Succeeded)
            {
                return result;
            }

            // Endpoint đăng ký công khai không bao giờ được tự cấp quyền Admin.
            const string defaultRole = "KhachHang";
            if (!await _roleManager.RoleExistsAsync(defaultRole))
            {
                var roleResult = await _roleManager.CreateAsync(new ChucVu
                {
                    Name = defaultRole,
                    MaChucVu = $"KH-{Guid.NewGuid():N}",
                    TenChucVu = "Khách hàng",
                    TrangThai = 1
                });

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    return roleResult;
                }
            }

            var addRoleResult = await _userManager.AddToRoleAsync(user, defaultRole);
            if (!addRoleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
            }

            return addRoleResult;
        }



        private string GenerateUserCode(string userName)
        {
            var normalizedCode = Regex.Replace(userName.Trim(), @"[^a-zA-Z0-9_-]", string.Empty);
            if (string.IsNullOrWhiteSpace(normalizedCode))
            {
                normalizedCode = "USER";
            }

            normalizedCode = normalizedCode.Length > 40 ? normalizedCode[..40] : normalizedCode;
            var candidate = normalizedCode;
            var suffix = 1;

            while (_context.NguoiDungs.Any(user => user.MaNguoiDung == candidate))
            {
                candidate = $"{normalizedCode}_{suffix++}";
            }

            return candidate;
        }

        public async Task<bool> UpdateUserInfoAndSendVerificationEmail(Guid userId, UpdateUserInfoDto model, string Pass)
        {
            if (model is null || string.IsNullOrWhiteSpace(Pass))
            {
                return false;
            }

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user is null || !await CheckPass(user.UserName ?? string.Empty, Pass))
            {
                return false;
            }

            if (!IsValidPhoneNumber(model.SDT) || string.IsNullOrWhiteSpace(model.DiaChi))
            {
                return false;
            }

            user.SoDienThoai = model.SDT.Trim();
            user.DiaChi = model.DiaChi.Trim();

            var updateResult = await _userManager.UpdateAsync(user);
            return updateResult.Succeeded;
        }

        private static bool IsValidPhoneNumber(string? phoneNumber)
        {
            return !string.IsNullOrWhiteSpace(phoneNumber) &&
                   Regex.IsMatch(phoneNumber.Trim(), @"^0\d{9,10}$");
        }


        public async Task<ResponseDto> SignUpNhanVienAsync(SignUpDto model)
        {
            if (model is null || string.IsNullOrWhiteSpace(model.UserName) ||
                string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.PassWord))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Vui lòng nhập đầy đủ thông tin nhân viên." };
            }

            if (!model.PassWord.Any(char.IsUpper) || !model.PassWord.Any(char.IsDigit) ||
                (!model.PassWord.Any(char.IsSymbol) && !model.PassWord.Any(char.IsPunctuation)))
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = "Mật khẩu phải có ít nhất một chữ in hoa, một chữ số và một ký tự đặc biệt."
                };
            }

            if (!string.IsNullOrWhiteSpace(model.SDT) && !IsValidPhoneNumber(model.SDT))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Số điện thoại không hợp lệ." };
            }

            var user = new NguoiDung
            {
                MaNguoiDung = GenerateUserCode(model.UserName),
                TenNguoiDung = model.TenNguoiDung?.Trim(),
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                SoDienThoai = model.SDT?.Trim(),
                DiaChi = model.DiaChi?.Trim(),
                GioiTinh = model.GioiTinh,
                TrangThai = 1
            };

            var createResult = await _userManager.CreateAsync(user, model.PassWord);
            if (!createResult.Succeeded)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = string.Join(" ", createResult.Errors.Select(error => error.Description))
                };
            }

            if (!await _roleManager.RoleExistsAsync("NhanVien"))
            {
                var roleResult = await _roleManager.CreateAsync(new ChucVu
                {
                    Name = "NhanVien",
                    MaChucVu = $"NV-{Guid.NewGuid():N}",
                    TenChucVu = "Nhân viên",
                    TrangThai = 1
                });

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = string.Join(" ", roleResult.Errors.Select(error => error.Description))
                    };
                }
            }

            var addRoleResult = await _userManager.AddToRoleAsync(user, "NhanVien");
            if (!addRoleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = string.Join(" ", addRoleResult.Errors.Select(error => error.Description))
                };
            }

            return new ResponseDto { IsSuccess = true, Code = 200, Message = "Tạo tài khoản nhân viên thành công." };
        }

        public async Task<ResponseDto> SignUpKhacHangAsync(SignUpDto model)
        {
            if (model is null || string.IsNullOrWhiteSpace(model.TenNguoiDung) ||
                string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.UserName) ||
                string.IsNullOrWhiteSpace(model.PassWord))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Vui lòng nhập đầy đủ thông tin đăng ký." };
            }

            if (!string.Equals(model.PassWord, model.ConfirmPassWord, StringComparison.Ordinal))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Mật khẩu xác nhận không trùng khớp." };
            }

            if (!model.PassWord.Any(char.IsUpper) || !model.PassWord.Any(char.IsDigit) ||
                (!model.PassWord.Any(char.IsSymbol) && !model.PassWord.Any(char.IsPunctuation)))
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = "Mật khẩu phải có ít nhất một chữ in hoa, một chữ số và một ký tự đặc biệt."
                };
            }

            if (!string.IsNullOrWhiteSpace(model.SDT) && !IsValidPhoneNumber(model.SDT))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Số điện thoại không hợp lệ." };
            }

            if (await _userManager.FindByEmailAsync(model.Email.Trim()) is not null)
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Email đã được sử dụng." };
            }

            if (await _userManager.FindByNameAsync(model.UserName.Trim()) is not null)
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Tên tài khoản đã được sử dụng." };
            }

            var user = new NguoiDung
            {
                MaNguoiDung = GenerateUserCode(model.UserName),
                TenNguoiDung = model.TenNguoiDung.Trim(),
                UserName = model.UserName.Trim(),
                Email = model.Email.Trim(),
                SoDienThoai = model.SDT?.Trim(),
                TrangThai = 1
            };

            var createResult = await _userManager.CreateAsync(user, model.PassWord);
            if (!createResult.Succeeded)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = string.Join(" ", createResult.Errors.Select(error => error.Description))
                };
            }

            if (!await _roleManager.RoleExistsAsync("KhachHang"))
            {
                var roleResult = await _roleManager.CreateAsync(new ChucVu
                {
                    Name = "KhachHang",
                    MaChucVu = $"KH-{Guid.NewGuid():N}",
                    TenChucVu = "Khách hàng",
                    TrangThai = 1
                });

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);
                    return new ResponseDto
                    {
                        IsSuccess = false,
                        Code = 400,
                        Message = string.Join(" ", roleResult.Errors.Select(error => error.Description))
                    };
                }
            }

            var addRoleResult = await _userManager.AddToRoleAsync(user, "KhachHang");
            if (!addRoleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = string.Join(" ", addRoleResult.Errors.Select(error => error.Description))
                };
            }

            return new ResponseDto { IsSuccess = true, Code = 200, Message = "Đăng ký thành công." };
        }

        // Chỉ Admin đã nhận mã OTP qua email mới được tạo tài khoản nhân viên.
        public async Task<ResponseDto> XacNhanTaoTkChoNhanVienAsync(SignUpDto model, string maxacnhan, string emailAdmin)
        {
            if (model is null || string.IsNullOrWhiteSpace(maxacnhan) || string.IsNullOrWhiteSpace(emailAdmin))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Thông tin xác nhận không hợp lệ." };
            }

            var admin = await _userManager.FindByEmailAsync(emailAdmin.Trim());
            if (admin is null || !await _userManager.IsInRoleAsync(admin, "Admin"))
            {
                return new ResponseDto { IsSuccess = false, Code = 403, Message = "Bạn không có quyền tạo tài khoản nhân viên." };
            }

            if (string.IsNullOrWhiteSpace(admin.VerificationCode) ||
                admin.VerificationCode != maxacnhan || admin.VerificationCodeExpiry <= DateTime.UtcNow)
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Mã xác nhận không chính xác hoặc đã hết hạn." };
            }

            if (await _userManager.FindByNameAsync(model.UserName ?? string.Empty) is not null)
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Tên đăng nhập đã được sử dụng." };
            }

            if (!string.IsNullOrWhiteSpace(model.Email) &&
                await _userManager.FindByEmailAsync(model.Email.Trim()) is not null)
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Email đã được sử dụng." };
            }

            if (!IsValidPhoneNumber(model.SDT))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Số điện thoại không hợp lệ." };
            }

            var createResult = await SignUpNhanVienAsync(model);
            if (!createResult.IsSuccess)
            {
                return createResult;
            }

            admin.VerificationCode = null;
            admin.VerificationCodeExpiry = DateTime.MinValue;
            var updateResult = await _userManager.UpdateAsync(admin);
            if (!updateResult.Succeeded)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = "Tài khoản nhân viên đã được tạo nhưng không thể xóa mã xác nhận khỏi tài khoản Admin."
                };
            }

            return new ResponseDto { IsSuccess = true, Code = 200, Message = "Tạo tài khoản nhân viên thành công." };
        }

        public async Task<ResponseDto> QuenMk(string maxacnhan, string emailAdmin, string newPass)
        {
            if (string.IsNullOrWhiteSpace(maxacnhan) || string.IsNullOrWhiteSpace(emailAdmin) ||
                string.IsNullOrWhiteSpace(newPass))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Vui lòng nhập đầy đủ thông tin." };
            }

            var user = await _userManager.FindByEmailAsync(emailAdmin.Trim());
            if (user is null)
            {
                return new ResponseDto { IsSuccess = false, Code = 404, Message = "Email chưa được liên kết với tài khoản nào." };
            }

            if (string.IsNullOrWhiteSpace(user.VerificationCode) ||
                user.VerificationCode != maxacnhan || user.VerificationCodeExpiry <= DateTime.UtcNow)
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Mã xác nhận không chính xác hoặc đã hết hạn." };
            }

            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetResult = await _userManager.ResetPasswordAsync(user, resetToken, newPass);
            if (!resetResult.Succeeded)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 400,
                    Message = string.Join(" ", resetResult.Errors.Select(error => error.Description))
                };
            }

            user.VerificationCode = null;
            user.VerificationCodeExpiry = DateTime.MinValue;
            var updateResult = await _userManager.UpdateAsync(user);
            return updateResult.Succeeded
                ? new ResponseDto { IsSuccess = true, Code = 200, Message = "Đổi mật khẩu thành công." }
                : new ResponseDto { IsSuccess = false, Code = 500, Message = "Đổi mật khẩu thành công nhưng không thể cập nhật trạng thái mã xác nhận." };
        }

        // For Admin
        public async Task<ResponseDto> SendEmailAsync(string toEmail, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                return new ResponseDto { IsSuccess = false, Code = 400, Message = "Vui lòng nhập email nhận mã." };
            }

            var emailSettings = _configuration.GetSection("Email");
            var host = emailSettings["Host"];
            var userName = emailSettings["UserName"];
            var password = emailSettings["Password"];
            var senderName = emailSettings["SenderName"] ?? "BeHat";
            var senderEmail = emailSettings["SenderEmail"];
            if (string.IsNullOrWhiteSpace(senderEmail))
            {
                senderEmail = userName;
            }
            var port = int.TryParse(emailSettings["Port"], out var configuredPort) ? configuredPort : 587;

            if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(senderEmail))
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = "Chưa cấu hình dịch vụ gửi email. Vui lòng kiểm tra Email trong User Secrets."
                };
            }

            var user = _context.NguoiDungs.FirstOrDefault(x => x.Email == toEmail.Trim());
            if (user is null)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 404,
                    Message = "Email chưa được liên kết với tài khoản nào."
                };
            }

            var authenticationCode = RandomNumberGenerator.GetInt32(100000, 1_000_000).ToString();
            user.VerificationCode = authenticationCode;
            user.VerificationCodeExpiry = DateTime.UtcNow.AddMinutes(10);
            await _context.SaveChangesAsync();

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(senderName, senderEmail));
            message.To.Add(MailboxAddress.Parse(toEmail.Trim()));
            message.Subject = string.IsNullOrWhiteSpace(subject) ? "Mã xác nhận BeHat" : subject;

            var bodyBuilder = new BodyBuilder
            {
                HtmlBody = $"<p>Mã xác nhận của bạn là: <strong>{authenticationCode}</strong></p><p>Mã có hiệu lực trong 10 phút.</p>"
            };
            message.Body = bodyBuilder.ToMessageBody();

            try
            {
                using var smtpClient = new MailKit.Net.Smtp.SmtpClient();
                await smtpClient.ConnectAsync(host, port, SecureSocketOptions.StartTls);
                await smtpClient.AuthenticateAsync(userName, password);
                await smtpClient.SendAsync(message);
                await smtpClient.DisconnectAsync(true);

                return new ResponseDto
                {
                    IsSuccess = true,
                    Code = 200,
                    Message = "Đã gửi mã xác nhận. Vui lòng kiểm tra email."
                };
            }
            catch (Exception)
            {
                return new ResponseDto
                {
                    IsSuccess = false,
                    Code = 500,
                    Message = "Không thể gửi email lúc này. Vui lòng kiểm tra cấu hình SMTP."
                };
            }
        }


        public async Task<List<NguoiDung>> GetAllNguoiDungAsync(int? status, int page)
        {
            try
            {
                var list = _context.NguoiDungs.AsQueryable();
                if (status.HasValue)
                {
                    list = list.Where(x => x.TrangThai == status);
                }
                var result = list.Select(x => new NguoiDung
                {
                    Id = x.Id,
                    MaNguoiDung = x.MaNguoiDung,
                    TenNguoiDung = x.TenNguoiDung,
                    SoDienThoai = x.SoDienThoai,
                    DiaChi = x.DiaChi,
                    GioiTinh = x.GioiTinh,
                    TrangThai = x.TrangThai,
                });
                return await result.AsNoTracking().ToListAsync();
            }
            catch (Exception)
            {
                return new List<NguoiDung>();
            }
        }

        public async Task<List<NguoiDung>> DanhSachNhanVien()
        {
            try
            {
                // Kiểm tra role "NhanVien" đã tồn tại chưa
                if (!await _roleManager.RoleExistsAsync("NhanVien"))
                {
                    // Nếu chưa tồn tại, tạo mới chức vụ "NhanVien"
                    var newRole = new ChucVu
                    {
                        Name = "NhanVien",
                        MaChucVu = "1" + Guid.NewGuid(),
                        TenChucVu = "Nhân Viên",
                        TrangThai = 1 // Set trạng thái mặc định cho chức vụ
                    };
                    await _roleManager.CreateAsync(newRole);
                }

                // Lấy danh sách những người dùng có role là "NhanVien"
                var nhanVienRole = await _roleManager.FindByNameAsync("NhanVien");
                if (nhanVienRole == null)
                {
                    // Nếu không tìm thấy role "NhanVien", trả về danh sách rỗng
                    return new List<NguoiDung>();
                }

                var usersWithNhanVienRole = await _userManager.GetUsersInRoleAsync(nhanVienRole.Name);

                // Chuyển danh sách người dùng sang định dạng NguoiDung
                var result = usersWithNhanVienRole.Select(x => new NguoiDung
                {
                    Id = x.Id,
                    MaNguoiDung = x.MaNguoiDung,
                    TenNguoiDung = x.TenNguoiDung,
                    SoDienThoai = x.SoDienThoai,
                    UserName = x.UserName,
                    DiaChi = x.DiaChi,
                    GioiTinh = x.GioiTinh,
                    TrangThai = x.TrangThai,
                    Email = x.Email,
                }).ToList();

                return result;
            }
            catch (Exception)
            {
                return new List<NguoiDung>();
            }
        }

    }
}