using Microsoft.AspNetCore.Mvc;
using _23010101070_dotNet.Models;

namespace _23010101070_dotNet.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApiService _apiService;

        public LoginController(ApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromForm] LoginRequest model)
        {
            try
            {
                var result = await _apiService.Login(model);

                
                HttpContext.Session.SetString("Token", result.Token);

                return RedirectToAction("Dashboard", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View();
            }
        }
    }
}