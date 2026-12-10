
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shop_Models.Entities;
using System.Text;


namespace AdminApp.Controllers
{
    public class XuatXuController : Controller
    {
        // GET: HomeController1
        private readonly HttpClient _httpClient;

        public XuatXuController(IHttpClientFactory _httpClientFactory)
        {
            _httpClient = _httpClientFactory.CreateClient("BeHat");
        }

        public IActionResult Index()
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                return View();
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }

            public IActionResult Privacy()
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                return View();
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }


        public async Task<IActionResult> GetAllXuatXu()
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var url = $"/api/XuatXu/GetAll";
            var response = await _httpClient.GetAsync(url);
            var apiData = await response.Content.ReadAsStringAsync();
            var XuatXu = JsonConvert.DeserializeObject<List<XuatXu>>(apiData);
                return View(XuatXu);
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }

            // GET: HomeController1/Details/5
            [HttpGet]
        public IActionResult Create()
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                return View();
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(XuatXu a)
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var url = $"/api/XuatXu/post-xuat-xu-param?guid={a.Guid}&maxuatxu={Uri.EscapeDataString(a.MaXuatXu ?? string.Empty)}&tenxuatxu={Uri.EscapeDataString(a.TenXuatXu ?? string.Empty)}&trangthai={a.TrangThai}";
                var response = await _httpClient.PostAsync(url, null);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Thêm xuất xứ thành công.";
                    return RedirectToAction("GetAllXuatXu");
                }

                ModelState.AddModelError(string.Empty, await response.Content.ReadAsStringAsync());
                return View(a);

            }
            else
            {

                return RedirectToAction("Login", "Home");
            }

        }






        // GET: HomeController1/Edit/5
        [HttpGet]
        public async Task<IActionResult> EditXuatXu(Guid id)
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var url = $"/api/XuatXu/GetAll";
            var response = await _httpClient.GetAsync(url);
            var apiData = await response.Content.ReadAsStringAsync();
            var XuatXu = JsonConvert.DeserializeObject<List<XuatXu>>(apiData).FirstOrDefault(x => x.Guid == id);
                return View(XuatXu);
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }

            [HttpPost]
        public async Task<IActionResult> EditXuatXu(XuatXu a)
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var url = $"/api/XuatXu/put-xuat-xu?id={a.Guid}&maxuatxu={Uri.EscapeDataString(a.MaXuatXu ?? string.Empty)}&tenxuatxu={Uri.EscapeDataString(a.TenXuatXu ?? string.Empty)}&trangthai={a.TrangThai}";
                var response = await _httpClient.PutAsync(url, null);
                if (response.IsSuccessStatusCode)
                {
                    TempData["SuccessMessage"] = "Cập nhật xuất xứ thành công.";
                    return RedirectToAction("GetAllXuatXu");
                }

                ModelState.AddModelError(string.Empty, await response.Content.ReadAsStringAsync());
                return View(a);
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }



        // GET: HomeController1/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var url = $"/api/XuatXu/delete-xuat-xu?id={id}";
            var response = await _httpClient.DeleteAsync(url);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Xóa xuất xứ thành công.";
                return RedirectToAction("GetAllXuatXu");
            }

            TempData["ErrorMessage"] = await response.Content.ReadAsStringAsync();
            return RedirectToAction("GetAllXuatXu");
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }


    }
}
