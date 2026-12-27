using Microsoft.AspNetCore.Mvc;

namespace HRMS.AI
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
