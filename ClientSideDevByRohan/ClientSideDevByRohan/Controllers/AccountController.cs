using ClientSideDevByRohan.Models;
using Microsoft.AspNetCore.Mvc;
using ClientSideDevByRohan.Models;

namespace WebAppByRohan.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/SignUp
        public IActionResult SignUp()
        {
            return View();
        }

        // POST: /Account/SignUp
        [HttpPost]
        public IActionResult SignUp(SignUpViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Logic to save user info or handle sign up
                return RedirectToAction("SignUpSuccess");
            }

            return View(model);
        }

        public IActionResult SignUpSuccess()
        {
            return View();
        }
    }
}
