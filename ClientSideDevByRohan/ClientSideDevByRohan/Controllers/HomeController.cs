using Microsoft.AspNetCore.Mvc;

namespace ClientSideDevByRohan.Controllers
{
    public class HomeController : Controller
    {
        // Action method to return the SignUp view
        public IActionResult SignUp()
        {
            return View();
        }
    }
}
