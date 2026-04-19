using Microsoft.AspNetCore.Mvc;

namespace SecureBilling.Api.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }
}
