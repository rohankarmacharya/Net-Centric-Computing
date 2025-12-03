using Microsoft.AspNetCore.Mvc;
using WebApp2ByRohan.Services;

namespace WebApp2ByRohan.Controllers
{
    public class HomeController : Controller
    {
        private readonly IGreetingService _greetingService;

        // Constructor with dependency injection
        public HomeController(IGreetingService greetingService)
        {
            _greetingService = greetingService;
        }

        // Action method
        public IActionResult Index()
        {
            var greetingMessage = _greetingService.GetGreetingMessage("Rohan");
            ViewData["Greeting"] = greetingMessage;
            return View();
        }
    }
}
