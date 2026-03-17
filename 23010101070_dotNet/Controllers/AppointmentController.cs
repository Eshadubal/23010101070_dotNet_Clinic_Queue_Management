using _23010101070_dotNet.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class AppointmentController : Controller
{
    private readonly HttpClient _httpClient;

    public AppointmentController(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient();
        _httpClient.BaseAddress = new Uri("https://cmsback.sampaarsh.cloud/");
    }

    
    public async Task<IActionResult> MyAppointments()
    {
        var token = HttpContext.Session.GetString("Token");

        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Login");

        
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.GetAsync("appointments/my");

        var content = await response.Content.ReadAsStringAsync();
        Console.WriteLine(content);

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = content;
            return View(new List<Appointment>());
        }

        var data = await response.Content.ReadFromJsonAsync<List<Appointment>>();

        return View(data);
    }

  
    public IActionResult Book()
    {
        return View();
    }

    
    [HttpPost]
    public async Task<IActionResult> Book(CreateAppointmentRequest model)
    {
        try
        {
            var token = HttpContext.Session.GetString("Token");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Login");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            
            var requestData = new
            {
                appointmentDate = model.appointmentDate.ToString("yyyy-MM-dd"),
                timeSlot = model.timeSlot
            };

            var response = await _httpClient.PostAsJsonAsync("appointments", requestData);

            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine(content);

            if (!response.IsSuccessStatusCode)
                throw new Exception(content);

            return RedirectToAction("MyAppointments");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View();
        }
    }
}