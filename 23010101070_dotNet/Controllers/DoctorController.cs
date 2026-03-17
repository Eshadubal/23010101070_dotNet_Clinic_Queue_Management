using _23010101070_dotNet.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class DoctorController : Controller
{
    private readonly HttpClient _httpClient;

    public DoctorController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient();
        _httpClient.BaseAddress = new Uri("https://cmsback.sampaarsh.cloud/");
    }

    [HttpPost]
    public async Task<IActionResult> AddPrescription(int appointmentId, string notes, string medicines)
    {
        try
        {
            var token = HttpContext.Session.GetString("Token");

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var body = new
            {
                notes = notes,
                medicines = medicines
            };

            var response = await _httpClient.PostAsJsonAsync($"prescriptions/{appointmentId}", body);

            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine(content);

            if (!response.IsSuccessStatusCode)
                throw new Exception(content);

            return RedirectToAction("Queue");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Queue");
        }
    }



    // ✅ ADD REPORT
    [HttpPost]
    public async Task<IActionResult> AddReport(int appointmentId, string reportName, string description)
    {
        try
        {
            var token = HttpContext.Session.GetString("Token");

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var body = new
            {
                reportName = reportName,
                description = description
            };

            var response = await _httpClient.PostAsJsonAsync($"reports/{appointmentId}", body);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception(error);
            }

            return RedirectToAction("Queue");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Queue");
        }
    }

    public async Task<IActionResult> Queue()
    {
        var token = HttpContext.Session.GetString("Token");

        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Login");

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.GetAsync("doctor/queue");

        var content = await response.Content.ReadAsStringAsync();
        Console.WriteLine(content);

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = content;
            return View(new List<DoctorQueueItem>());
        }

        var data = await response.Content.ReadFromJsonAsync<List<DoctorQueueItem>>();

        return View(data);
    }
}
