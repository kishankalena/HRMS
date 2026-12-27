using Microsoft.AspNetCore.Mvc;

namespace HRMS.AI
{
    public class TenantController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
