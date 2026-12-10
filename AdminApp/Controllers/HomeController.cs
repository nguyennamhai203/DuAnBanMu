using AdminApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shop_Models.Dto;
using System.Diagnostics;
using System.Net.Http.Json;

namespace AdminApp.Controllers;

public class HomeController : Controller
{
    private const string AccessTokenKey = "AccessToken";
    private const string JwtTokenKey = "TokenCheck";
    private const string RoleKey = "Result";

    private readonly ILogger<HomeController> _logger;
    private readonly IHttpClientFactory _httpClientFactory;

    public HomeController(ILogger<HomeController> logger, IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _httpClientFactory = httpClientFactory;
    }

    public IActionResult Index()
    {
        if (HasAdminAccess())
        {
            return View();
        }

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Login()
    {
        return HasAdminAccess() ? RedirectToAction(nameof(Index)) : View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> LoginWithJWT(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            SetLoginMessage("Vui lòng nhập đầy đủ tên tài khoản và mật khẩu.");
            return RedirectToAction(nameof(Login));
        }

        try
        {
            var client = _httpClientFactory.CreateClient("BeHat");
            using var response = await client.PostAsJsonAsync("api/Account/Login", new LoginDto
            {
                NameAccount = username.Trim(),
                Password = password
            });

            var responseJson = await response.Content.ReadAsStringAsync();
            var loginResult = JsonConvert.DeserializeObject<LoginResponseDto>(responseJson);

            if (!response.IsSuccessStatusCode || loginResult?.Success != true ||
                string.IsNullOrWhiteSpace(loginResult.Token))
            {
                SetLoginMessage(loginResult?.Message ?? "Tên tài khoản hoặc mật khẩu không chính xác.");
                return RedirectToAction(nameof(Login));
            }

            if (loginResult.Role is not ("Admin" or "NhanVien"))
            {
                SetLoginMessage("Tài khoản không có quyền truy cập trang quản trị.");
                return RedirectToAction(nameof(Login));
            }

            // Lấy hồ sơ từ cùng named HttpClient; không hard-code địa chỉ API ở từng action.
            using var profileResponse = await client.GetAsync(
                $"api/Account/FindProfileOfUser?userName={Uri.EscapeDataString(username.Trim())}");

            HttpContext.Session.Clear();
            HttpContext.Session.SetString(AccessTokenKey, loginResult.Token);
            HttpContext.Session.SetString(JwtTokenKey, loginResult.Token);
            HttpContext.Session.SetString(RoleKey, loginResult.Role);

            if (profileResponse.IsSuccessStatusCode)
            {
                var profile = await profileResponse.Content.ReadFromJsonAsync<ProfileOfUserDto>();
                if (profile is not null)
                {
                    HttpContext.Session.SetString("IdNguoiDung", profile.Id.ToString());
                    SetSessionValue("TenNguoiDung", profile.TenNguoiDung);
                    SetSessionValue("UserName", profile.TenTaiKhoan);
                    SetSessionValue("soDienThoai", profile.soDienThoai);
                    SetSessionValue("DiaChi", profile.DiaChi);
                    SetSessionValue("Email", profile.Email);
                    SetSessionValue("GioiTinh", profile.GioiTinh?.ToString());
                }
            }

            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Không thể kết nối Shop_API trong quá trình đăng nhập Admin.");
            SetLoginMessage("Không thể kết nối máy chủ. Hãy kiểm tra Shop_API và UrlApiAdmin.");
            return RedirectToAction(nameof(Login));
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Phản hồi đăng nhập từ Shop_API không đúng định dạng.");
            SetLoginMessage("Máy chủ trả về dữ liệu không hợp lệ. Vui lòng thử lại.");
            return RedirectToAction(nameof(Login));
        }
    }

    [HttpGet]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private bool HasAdminAccess()
    {
        var token = HttpContext.Session.GetString(AccessTokenKey);
        var role = HttpContext.Session.GetString(RoleKey);
        return !string.IsNullOrWhiteSpace(token) && (role == "Admin" || role == "NhanVien");
    }

    private void SetLoginMessage(string message)
    {
        HttpContext.Session.SetString("ThongBao", message);
    }

    private void SetSessionValue(string key, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            HttpContext.Session.SetString(key, value);
        }
    }
}
