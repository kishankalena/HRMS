using HRMS.Entities;
using System.Text.Json;

namespace HRMS.AI.Services
{
    public class HRMSApiService
    {
        private readonly HttpClient _httpClient;

        public HRMSApiService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("HRMSAPI");
        }

        public async Task<ReturnResponse> GetStatesAsync()
        {
            var response = await _httpClient.GetAsync("Comman");
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();

            var result = JsonSerializer.Deserialize<ReturnResponse>(
                     json,
                     new JsonSerializerOptions
                     {
                         PropertyNameCaseInsensitive = true
                     });

            return result;
        }
    }
}
