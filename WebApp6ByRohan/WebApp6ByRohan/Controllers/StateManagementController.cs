using Microsoft.AspNetCore.Mvc;
using System;

namespace WebApp6ByRohan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StateManagementController : ControllerBase
    {
        // Demonstrates the use of Session State
        [HttpGet("session-state")]
        public IActionResult SessionState()
        {
            // Set a value in the session
            HttpContext.Session.SetString("SessionKey", "This is Session Data");
            return Ok("Session data set.");
        }

        // Demonstrates the use of HttpContext
        [HttpGet("httpcontext-state")]
        public IActionResult HttpContextState()
        {
            // Setting value using HttpContext
            HttpContext.Items["HttpContextKey"] = "This is HttpContext Data";
            return Ok("HttpContext data set.");
        }

        // Removed TempData (because it doesn't work in API controllers)
        // If you need TempData-like behavior, consider using Session or HttpContext.Items.
        [HttpGet("tempdata-state")]
        public IActionResult TempDataState()
        {
            // Use session or HttpContext.Items instead of TempData
            HttpContext.Session.SetString("TempDataKey", "This is TempData-like Data");
            return Ok("TempData-like data set using session.");
        }

        // Displays TempData-like using Session (as TempData is unavailable)
        [HttpGet("display-tempdata")]
        public IActionResult DisplayTempData()
        {
            var tempData = HttpContext.Session.GetString("TempDataKey");
            return Ok(tempData ?? "No TempData set.");
        }

        // Demonstrates the use of Cookies
        [HttpGet("cookies-state")]
        public IActionResult CookiesState()
        {
            // Setting value using Cookies
            Response.Cookies.Append("CookieKey", "This is Cookie Data", new Microsoft.AspNetCore.Http.CookieOptions
            {
                Expires = DateTime.Now.AddDays(1)
            });
            return Ok("Cookie data set.");
        }

        // Demonstrates the use of Query String
        [HttpGet("querystring-state")]
        public IActionResult QueryStringState()
        {
            // Passing data through Query String in the URL
            return Ok("This is Query String Data");
        }

        // Displays the Query String Data
        [HttpGet("display-querystring")]
        public IActionResult DisplayQueryString(string data)
        {
            return Ok(data);
        }

        // Demonstrates the use of Hidden Field
        [HttpGet("hiddenfield-state")]
        public IActionResult HiddenFieldState()
        {
            // Hidden fields don't apply in API controllers, this is more relevant for MVC
            return Ok("This is Hidden Field Data (not relevant for API).");
        }
    }
}
