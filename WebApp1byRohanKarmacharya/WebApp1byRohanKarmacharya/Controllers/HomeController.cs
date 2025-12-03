using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebApp1byRohanKarmacharya.Models;
using Microsoft.AspNetCore.Http;
using System;

namespace WebApp1byRohanKarmacharya.Controllers
{
    public class HomeController : Controller
    {
        // MyRazorPage action that displays current date, time, name, roll number, and multiplication table
        public IActionResult MyRazorPage()
        {
            // Store the current date and time, name, roll number
            ViewBag.CurrentDateTime = DateTime.Now;
            ViewBag.Name = "Rohan Karmacharya";
            ViewBag.RollNo = 15; // Your roll number
            ViewBag.MultiplicationTable = GetMultiplicationTable(15 + 1); // RollNo + 1 = 16 for multiplication table

            return View();
        }

        // Method to get multiplication table
        private string GetMultiplicationTable(int number)
        {
            string table = string.Empty;
            for (int i = 1; i <= 10; i++)
            {
                table += $"{number} x {i} = {number * i}<br/>";
            }
            return table;
        }

        // CreateStudent - Display GET Form
        [HttpGet]
        public IActionResult CreateStudent()
        {
            return View();
        }

        // CreateStudent - Handle POST request
        [HttpPost]
        public IActionResult CreateStudent(Student student)
        {
            if (ModelState.IsValid)
            {
                // Store the student object in session
                HttpContext.Session.SetString("Student", JsonConvert.SerializeObject(student));
                return RedirectToAction("StudentDetails");
            }
            return View(student);
        }

        // StudentDetails - Display the student details from session
        public IActionResult StudentDetails()
        {
            // Retrieve the student object from session
            var studentJson = HttpContext.Session.GetString("Student");
            if (!string.IsNullOrEmpty(studentJson))
            {
                var student = JsonConvert.DeserializeObject<Student>(studentJson);
                return View(student);
            }
            return View();
        }
    }
}
