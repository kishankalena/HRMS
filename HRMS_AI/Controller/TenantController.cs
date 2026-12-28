using HRMS.Entities;
using Microsoft.AspNetCore.Mvc;

namespace HRMS.AI
{
    public class TenantController : Controller
    {
        [HttpGet]
        public IActionResult Create()
        {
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
    }
}
