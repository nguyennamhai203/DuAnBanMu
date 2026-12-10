using Microsoft.AspNetCore.Mvc;
using Shop_Models.Entities;
using Shop_Models.ViewModels.ChatLieu;

namespace AdminApp.Controllers
{
    public class ChatLieuController : Controller
    {
        private readonly HttpClient _httpClient;

        public ChatLieuController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("BeHat");
        }

        public async Task<IActionResult> Index(Guid id)
        {
           

            var accessToken = HttpContext.Session.GetString("AccessToken");
            var accessRole = HttpContext.Session.GetString("Result");
            if (!string.IsNullOrEmpty(accessToken) && (accessRole == "Admin" || accessRole == "NhanVien"))
            {
                if (id != Guid.Empty)
                {
                    var chatLieu = await _httpClient.GetFromJsonAsync<ChatLieu>($"/api/ChatLieu/GetById/{id}");
                    List<ChatLieu> c = new List<ChatLieu>();
                    c.Add(chatLieu);
                    ViewData["ChatLieu"] = c;
                }
                var chatLieus = await _httpClient.GetFromJsonAsync<IEnumerable<ChatLieu>>("/api/ChatLieu/GetAll");
                return View(chatLieus);
            }
            else
            {

                return RedirectToAction("Login", "Home");
            }

        }
        public async Task<IActionResult> GetAllChatLieu()
        {
            var chatLieus = await _httpClient.GetFromJsonAsync<IEnumerable<ChatLieu>>("/api/ChatLieu/GetAll");
            return Json(chatLieus);
        }
        public async Task<IActionResult> Detail(Guid id)
        {
            return RedirectToAction("Index", new { id = id });
        }
        public async Task<IActionResult> Create(CreateChatLieu chatLieu)
        {
            var response = await _httpClient.PostAsJsonAsync("/api/ChatLieu/post-chatlieu", chatLieu);
            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }
        public async Task<IActionResult> Update(Guid id, ChatLieu chatLieu)
        {
            var response = await _httpClient.PutAsJsonAsync($"/api/ChatLieu/Put/{id}", chatLieu);
            var result = await response.Content.ReadAsStringAsync();
            return Content(result, "application/json");
        }
        public async Task<IActionResult> Delete(Guid id)
        {
            var response = await _httpClient.DeleteAsync($"/api/ChatLieu/Delete/{id}");
            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true });
            }
            else
            {
                return Json(new { success = false });
            }
        }

    }
}
