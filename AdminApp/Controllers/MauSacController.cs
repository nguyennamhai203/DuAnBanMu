using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shop_Models.Entities;
using System.Text;


namespace AdminApp.Controllers
{
    public class MauSacController : Controller
    {
        // GET: HomeController1
        private readonly HttpClient _httpClient;

        public MauSacController(IHttpClientFactory _httpClientFactory)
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
            //return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }


        public async Task<IActionResult> GetAll()
        {


            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var url = $"/Get-All-MauSac";
                var response = await _httpClient.GetAsync(url);
                var apiData = await response.Content.ReadAsStringAsync();
                var a = JsonConvert.DeserializeObject<List<MauSac>>(apiData);
                return View(a);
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
        public async Task<IActionResult> Create(MauSac a)
        {


            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var url = $"/Create-MauSac?MaMau={a.MaMauSac}&tenMau={a.TenMauSac}&TrangThai={a.TrangThai}";
                var response = await _httpClient.PostAsync(url, null);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction("GetAll");
                return View();
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }

        }



        public async Task<IActionResult> DetailMauSac(Guid a)
        {



            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var url = $"/Get-MauSac?a={a}";
                var response = await _httpClient.GetAsync(url);
                var apiData = await response.Content.ReadAsStringAsync();
                var MS = JsonConvert.DeserializeObject<MauSac>(apiData);
                return View(MS);
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }

        }


        // GET: HomeController1/Edit/5
        [HttpGet]
        public async Task<IActionResult> EditMauSac(Guid id)
        {


            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var url = $"/Get-All-MauSac";
                var response = await _httpClient.GetAsync(url);
                var apiData = await response.Content.ReadAsStringAsync();
                var MS = JsonConvert.DeserializeObject<List<MauSac>>(apiData).FirstOrDefault(x => x.Guid == id);
                return View(MS);
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }

        }

        [HttpPost]
        public async Task<IActionResult> EditMauSac(MauSac a)
        {



            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var url = $"/Update-MS?id={a.Guid}&MaMau={a.MaMauSac}&tenMau={a.TenMauSac}&TrangThai={a.TrangThai}";
                var response = await _httpClient.PostAsync(url, null);
                if (response.IsSuccessStatusCode)
                    return RedirectToAction("GetAll");

                return View();
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }

        }



        // GET: HomeController1/Delete/5
        public async Task<IActionResult> Delete(Guid id)
        {
            var url = $"/delete-MS?id={id}";
            var response = await _httpClient.DeleteAsync(url);

            if (response.IsSuccessStatusCode)
                return RedirectToAction("GetAll");

            return View();
        }


    }
}