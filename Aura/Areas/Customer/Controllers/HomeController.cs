using Microsoft.AspNetCore.Mvc;

namespace Aura.Areas.Customer.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
