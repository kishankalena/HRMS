using HRMS.Entities;
using System.Text.Json;

namespace HRMS.AI.Services.Comman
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
            var response = await _httpClient.GetAsync("Comman/State");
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

        public async Task<ReturnResponse> GetCitiesAsync(int stateId)
        {
            var response = await _httpClient.GetAsync($"Comman/City?StateId={stateId}");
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
