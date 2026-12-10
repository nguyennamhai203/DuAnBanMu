using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Shop_Models.Entities;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;

namespace AdminApp.Controllers
{
    public class SanPhamController : Controller
    {
        private readonly HttpClient _httpClient;

        public SanPhamController(IHttpClientFactory _httpClientFactory)
        {
            _httpClient = _httpClientFactory.CreateClient("BeHat");
        }

        public async Task<IActionResult> GetAllSP()
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
            var sp = JsonConvert.DeserializeObject<List<SanPham>>(await (await _httpClient.GetAsync("/api/SanPham/GetAll")).Content.ReadAsStringAsync());
            return View(sp);
        }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }
        public async Task<IActionResult> DetailTH(Guid id)
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
            // Make the HTTP GET request
                var response = await _httpClient.GetAsync($"/api/SanPham/{id}");

                // Check if the request was successful
                if (!response.IsSuccessStatusCode)
                {
                    // Handle unsuccessful status code
                    return StatusCode((int)response.StatusCode, "Error fetching data from API");
                }

                // Read the response content as a string
                var content = await response.Content.ReadAsStringAsync();

                // Deserialize the JSON content to a SanPham object
                var sanPham = JsonConvert.DeserializeObject<SanPham>(content);

                // Check if the deserialized object is not null
                if (sanPham == null)
                {
                    // Handle null object
                    return NotFound("Product not found");
                }

                // Return the view with the product
                return View(sanPham);
            }
            else
            {
           
                return RedirectToAction("Login", "Home");
            }

        }

        public ActionResult CreateSP()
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
        public async Task<IActionResult> CreateSP(SanPham sanPham)
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
            // Serialize the Loai object to JSON
            var jsonContent = JsonConvert.SerializeObject(sanPham);

            // Create a StringContent with the JSON data
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // Send the POST request with the content
            var response = await _httpClient.PostAsync("/api/SanPham/CreateAsync", content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("GetAllSP");
            }
            else
            {
                return BadRequest(response);
            }
        }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }

        public async Task<IActionResult> DeleteSP(Guid id)
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                var response = await _httpClient.DeleteAsync($"/api/SanPham/DeleteAsync?Id={id}");

                if (response.IsSuccessStatusCode)
                {
                    // Xóa thành công
                    return RedirectToAction("GetAllSP");
                }
                else
                {
                    // Xóa không thành công, in ra kết quả để debug
                    var responseContent = await response.Content.ReadAsStringAsync();
                    // Log hoặc in ra lỗi để kiểm tra
                    Console.WriteLine($"Error deleting SanPham: {responseContent}");

                    // Thêm thông báo lỗi vào ViewData hoặc TempData để hiển thị trong View
                    TempData["ErrorMessage"] = "Không thể xóa sản phẩm. Vui lòng thử lại.";

                    return RedirectToAction("GetAllSP");
                }
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }

        public async Task<IActionResult> EditSP(Guid Id)
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
            // Corrected URL with a slash before the Id
            var response = await _httpClient.GetAsync($"/api/SanPham/{Id}");

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var loai = JsonConvert.DeserializeObject<SanPham>(jsonString);

                if (loai != null)
                {
                    return View(loai);
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
        }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditSP(SanPham sanpham)
        {
            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                if (sanpham == null)
                {
                    return BadRequest("Dữ liệu sản phẩm không hợp lệ");
                }

                _httpClient.DefaultRequestHeaders.Accept.Clear();
                _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                var content = new StringContent(JsonConvert.SerializeObject(sanpham), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync("/api/SanPham/UpdateAsync", content);

                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction("GetAllSP");
                }

                var responseContent = await response.Content.ReadAsStringAsync();
                return BadRequest(responseContent);
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }
        }

    }
}
