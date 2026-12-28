using HRMS.AI.Services;
using HRMS.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace HRMS.AI
{
    public class TenantController : Controller
    {
        private readonly HRMSApiService _apiService;
        public TenantController(HRMSApiService apiService)
        {
            _apiService = apiService;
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
            // Server-side validation
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                if (LogoFile != null && LogoFile.Length > 0)
                {
                }

                TempData["SuccessMessage"] = "Company created successfully.";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Unable to create company. " + ex.Message
                );

                return View(model);
            }
        }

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
    }
}
