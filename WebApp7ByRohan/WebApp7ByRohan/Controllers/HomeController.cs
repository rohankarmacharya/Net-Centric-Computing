using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebApp7ByRohan.Controllers
{
    public class HomeController : Controller
    {
        // Home page (requires authentication)
        [Authorize]
        public IActionResult Index()
        {
            return View();
        }

        // Public About page
        public IActionResult About()
        {
            return View();
        }
    }
}
