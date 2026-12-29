using HRMS.AI.Services.Comman;
using HRMS.Business.DTOs.Datatable;
using HRMS.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HRMS.AI
{
    public class TenantController : Controller
    {
        private readonly HRMSApiService _apiService;
        private readonly TenantApiService _tenantApiService;
        public TenantController(HRMSApiService apiService, TenantApiService tenantApiService)
        {
            _apiService = apiService;
            _tenantApiService = tenantApiService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await GetState();
            return View(new Tenant());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Tenant model, IFormFile? LogoFile)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await _tenantApiService.CreateTenantAsync(model);
                TempData["SuccessMessage"] = "Company created successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                await GetState();
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to create company. " + ex.Message
                );

                return View(model);
            }
        }

        [HttpGet]
        public async Task GetState()
        {
            var result = await _apiService.GetStatesAsync();

            if (result != null && result.Data != null)
            {
                var json = JsonSerializer.Serialize(result.Data);

                var states = JsonSerializer.Deserialize<List<State>>(json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                ViewBag.States = states ?? new List<State>();
            }
            else
            {
                ViewBag.States = new List<State>();
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCities(int stateId)
        {
            var result = await _apiService.GetCitiesAsync(stateId);
            if (result != null && result.Data != null)
            {
                var json = JsonSerializer.Serialize(result.Data);
                var cities = JsonSerializer.Deserialize<List<City>>(json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                return Json(cities ?? new List<City>());
            }
            else
            {
                return Json(new List<City>());
            }
        }

        [HttpPost("GetTenantList")]
        public async Task<IActionResult> GetTenantList([FromForm] DataTableRequest request)
        {
            var result = await _tenantApiService.GetTenantRecord(request);
            return Json(result);
        }
    }
}
