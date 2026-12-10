using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shop_Models.Dto;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;

namespace WebApp.Controllers
{
    public class LoginController : Controller
    {
        private readonly ILogger<LoginController> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public LoginController(ILogger<LoginController> logger, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index()
        {
            var token = HttpContext.Session.GetString("AccessToken");
            if (!string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        public IActionResult SignUp()
        {
            var token = HttpContext.Session.GetString("AccessToken");
            if (!string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LoginWithJWT(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                HttpContext.Session.SetString("ThongBao", "Vui lòng nhập tên tài khoản và mật khẩu.");
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var login = new LoginDto { NameAccount = username.Trim(), Password = password };
                var client = _httpClientFactory.CreateClient("BeHat");
                using var response = await client.PostAsJsonAsync("api/Account/Login", login);
                var jsonResponse = await response.Content.ReadAsStringAsync();
                var info = JsonConvert.DeserializeObject<LoginResponseDto>(jsonResponse);

                if (!response.IsSuccessStatusCode || info?.Success != true || string.IsNullOrWhiteSpace(info.Token))
                {
                    HttpContext.Session.SetString("ThongBao", info?.Message ?? "Tên đăng nhập hoặc mật khẩu không chính xác.");
                    return RedirectToAction(nameof(Index));
                }

                using var profileResponse = await client.GetAsync(
                    $"api/Account/FindProfileOfUser?userName={Uri.EscapeDataString(username.Trim())}");
                ProfileOfUserDto? profileUserJson = profileResponse.IsSuccessStatusCode
                    ? await profileResponse.Content.ReadFromJsonAsync<ProfileOfUserDto>()
                    : null;

                HttpContext.Session.SetString("AccessToken", info.Token);
                HttpContext.Session.SetString("username", username.Trim());
                HttpContext.Session.SetString("TokenCheck", info.Token);
                HttpContext.Session.SetString("Result", info.Role ?? string.Empty);

                if (profileUserJson != null)
                {
                    if (profileUserJson.TenNguoiDung != null)
                    {
                        HttpContext.Session.SetString("TenNguoiDung", profileUserJson.TenNguoiDung);
                    } 
                    
                    if (profileUserJson.Id != Guid.Empty)
                    {
                        HttpContext.Session.SetString("IdNguoiDung", profileUserJson.Id.ToString());
                    }

                    if (profileUserJson.TenTaiKhoan != null)
                    {
                        HttpContext.Session.SetString("UserName", profileUserJson.TenTaiKhoan);
                    }

                    if (profileUserJson.soDienThoai != null)
                    {
                        HttpContext.Session.SetString("soDienThoai", profileUserJson.soDienThoai);
                    }

                    if (profileUserJson.DiaChi != null)
                    {
                        HttpContext.Session.SetString("DiaChi", profileUserJson.DiaChi);
                    }

                    if (profileUserJson.Email != null)
                    {
                        HttpContext.Session.SetString("Email", profileUserJson.Email);
                    }

                    if (profileUserJson.GioiTinh != null)
                    {
                        HttpContext.Session.SetString("GioiTinh", profileUserJson.GioiTinh.ToString());
                    }
                }


                HttpContext.Session.Remove("ThongBao");
                return RedirectToAction("Index", "Home");
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Không thể kết nối Shop_API trong quá trình đăng nhập khách hàng.");
                HttpContext.Session.SetString("ThongBao", "Không thể kết nối máy chủ. Vui lòng thử lại sau.");
                return RedirectToAction(nameof(Index));
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Phản hồi đăng nhập từ Shop_API không hợp lệ.");
                HttpContext.Session.SetString("ThongBao", "Máy chủ trả về dữ liệu không hợp lệ. Vui lòng thử lại.");
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult LogOut()
        {

            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");

        }

        [HttpPost]
        public async Task<IActionResult> SignUpWithJWT(string SDT, string email, string tennguoidung, string username, string password, string repeatPassword)
        {
            SignUpDto login = new SignUpDto();
            login.UserName = username;
            login.PassWord = password;
            login.ConfirmPassWord = repeatPassword;
            login.TenNguoiDung = tennguoidung;
            login.Email = email;
            login.SDT = SDT;

            var apiUrl = $"/api/Account/SignUpKhacHangAsync";
            var httpclient = _httpClientFactory.CreateClient("BeHat");
            var requestdata = new StringContent(JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");
            var respone = await httpclient.PostAsync(apiUrl, requestdata);

            var jsonRespone = await respone.Content.ReadAsStringAsync();

            if (respone.IsSuccessStatusCode)
            {
                return Content(jsonRespone, "application/json");
            }
            return Content(jsonRespone, "application/json");
        }

        public IActionResult QuenMK()
        {
            var token = HttpContext.Session.GetString("AccessToken");
            if (!string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> GuiMail(string mail)
        {


            var apiUrl = $"/api/Account/MailToAdmin?mail={mail}";
            var httpclient = _httpClientFactory.CreateClient("BeHat");

            var respone = await httpclient.PostAsync(apiUrl, null);

            var jsonRespone = await respone.Content.ReadAsStringAsync();

            if (respone.IsSuccessStatusCode)
            {
                return Content(jsonRespone, "application/json");
            }
            return Content(jsonRespone, "application/json");
        }


        [HttpPost]
        public async Task<IActionResult> QuenMK(string mail, string codeconfirm, string newPass)
        {


            var apiUrl = $"/api/Account/QuenMK?mail={mail}&codeconfirm={codeconfirm}&newPass={newPass}";
            var httpclient = _httpClientFactory.CreateClient("BeHat");
            var requestData = new
            {
                mail,
                codeconfirm,
                newPass,
            };

            var requestdata = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");
            var respone = await httpclient.PostAsync(apiUrl, requestdata);

            var jsonRespone = await respone.Content.ReadAsStringAsync();

            if (respone.IsSuccessStatusCode)
            {
                return Content(jsonRespone, "application/json");
            }
            return Content(jsonRespone, "application/json");
        }

    }
}
