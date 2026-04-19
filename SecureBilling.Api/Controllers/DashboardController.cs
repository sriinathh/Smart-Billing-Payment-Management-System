using Microsoft.AspNetCore.Mvc;

namespace SecureBilling.Api.Controllers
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
