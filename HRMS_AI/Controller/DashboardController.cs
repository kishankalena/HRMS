using Microsoft.AspNetCore.Mvc;

namespace HRMS.AI
{
    public class DashboardController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
