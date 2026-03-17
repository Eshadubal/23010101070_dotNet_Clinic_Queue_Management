using Microsoft.AspNetCore.Mvc;

namespace _23010101070_dotNet.Controllers
{
    public class HomeController : Controller
    {

        private readonly ApiService _apiService;

        public HomeController(ApiService apiService)
        {
            _apiService = apiService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> Dashboard()
        {
            var token = HttpContext.Session.GetString("Token");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Login");
            }

            _apiService.SetToken(token);

          
            ViewBag.Name = HttpContext.Session.GetString("UserName");

            return View();
        }
    }
}
