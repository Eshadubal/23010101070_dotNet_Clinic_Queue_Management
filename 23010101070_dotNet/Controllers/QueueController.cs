using _23010101070_dotNet.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Net.Http.Json;

public class QueueController : Controller
{
    private readonly HttpClient _httpClient;

    public QueueController(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient();
        _httpClient.BaseAddress = new Uri("https://cmsback.sampaarsh.cloud/");
    }

    
    public async Task<IActionResult> Index()
    {
        var token = HttpContext.Session.GetString("Token");

        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Login");

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.GetAsync("queue");

        var content = await response.Content.ReadAsStringAsync();
        Console.WriteLine(content);

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.Error = content;
            return View(new List<QueueEntry>());
        }

        var data = await response.Content.ReadFromJsonAsync<List<QueueEntry>>();

        return View(data);
    }

    
    [HttpPost]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        try
        {
            var token = HttpContext.Session.GetString("Token");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Login");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            var body = new QueueUpdateRequest
            {
                status = status
            };

            
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"queue/{id}")
            {
                Content = JsonContent.Create(body)
            };

            var response = await _httpClient.SendAsync(request);

            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine(content);

            if (!response.IsSuccessStatusCode)
                throw new Exception(content);

            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction("Index");
        }
    }
}