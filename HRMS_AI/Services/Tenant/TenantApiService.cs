using HRMS.Business.DTOs.Datatable;
using HRMS.Business.DTOs.Tenant;
using HRMS.Data.StoredProcedures;
using HRMS.Entities;
using System.Text;
using System.Text.Json;

namespace HRMS.AI.Services.Comman
{
    public class TenantApiService
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor, IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("HRMSAPI");
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<DataTableResponse<TenantListDto>> GetTenantRecord(DataTableRequest request)
        {
            var dataTableResponse = new DataTableResponse<TenantListDto>();

            try
            {
                var requestBody = new
                {
                    draw = request.Draw,
                    start = request.Start,
                    length = request.Length,
                    search = new
                    {
                        value = request.Search?.Value ?? "string"
                    },
                    order = request.Order?.Select(x => new
                    {
                        column = x.Column,
                        dir = x.Dir ?? "string"
                    }).ToList()
                };

                var jsonRequest = JsonSerializer.Serialize(requestBody);

                Console.WriteLine("Request JSON: " + jsonRequest);

                using var httpRequest = new HttpRequestMessage(HttpMethod.Post,"https://localhost:7077/Tenant/GetTenantList");

                httpRequest.Content = new StringContent(
                    jsonRequest,
                    Encoding.UTF8,
                    "application/json"
                );

                var response = await _httpClient.SendAsync(httpRequest);

                var jsonResponse = await response.Content.ReadAsStringAsync();

                Console.WriteLine("Status: " + (int)response.StatusCode);
                Console.WriteLine("Response: " + jsonResponse);

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(jsonResponse);
                }

                var result = JsonSerializer.Deserialize<ReturnResponse>(
                    jsonResponse,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (result?.Data != null)
                {
                    var listOfData = JsonSerializer.Deserialize<List<TenantListDto>>(
                        result.Data.ToString(),
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                    dataTableResponse.RecordsTotal =
                        listOfData?.FirstOrDefault()?.RecordsTotal ?? 0;

                    dataTableResponse.RecordsFiltered =
                        listOfData?.FirstOrDefault()?.RecordsFiltered ?? 0;

                    dataTableResponse.Data =
                        listOfData ?? new List<TenantListDto>();
                }

                dataTableResponse.Draw = request.Draw;

                return dataTableResponse;
            }
            catch (Exception ex)
            {
                Console.WriteLine("GetTenantRecord Error: " + ex);
                throw;
            }
        }
        public async Task<ReturnResponse> CreateTenantAsync(Tenant tenant)
        {
            var response = await _httpClient.PostAsJsonAsync("Tenant/CreateTenant", tenant);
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
