using System.Net.Http;
using System.Net.Http.Json;
using _23010101070_dotNet.Models;

namespace _23010101070_dotNet
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;

           
            _httpClient.BaseAddress = new Uri("https://cmsback.sampaarsh.cloud/");
        }

        
        public void SetToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }


        public async Task<LoginResponse> Login(LoginRequest request)
        {
            var json = new
            {
                email = request.email,
                password = request.password
            };

            var response = await _httpClient.PostAsJsonAsync("auth/login", json);

            var content = await response.Content.ReadAsStringAsync();
            Console.WriteLine(content); 

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(content);
            }

            return await response.Content.ReadFromJsonAsync<LoginResponse>();
        }
    }
}