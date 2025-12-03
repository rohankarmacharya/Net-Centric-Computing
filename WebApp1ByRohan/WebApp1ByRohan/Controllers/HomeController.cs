using Microsoft.AspNetCore.Mvc;
using WebApp1ByRohan.Models;
using System;

namespace WebApp1ByRohan.Controllers
{
    public class HomeController : Controller
    {
        // Display current date, name, roll number, and multiplication table
        public IActionResult MyRazorPage()
        {
            ViewBag.CurrentDateTime = DateTime.Now;
            ViewBag.Name = "Rohan Karmacharya";
            ViewBag.RollNo = 15;
            return View();
        }

        // GET action to display CreateStudent form
        [HttpGet]
        public IActionResult CreateStudent()
        {
            return View();
        }

        // POST action to handle form submission and validation
        [HttpPost]
        public IActionResult CreateStudent(Student student)
        {
            if (ModelState.IsValid)
            {
                // If the model is valid, store the student object in TempData
                TempData["Student"] = student;
                return RedirectToAction("StudentDetails");
            }
            // If validation fails, return to the form with validation errors
            return View(student);
        }

        // Display student details after form submission
        public IActionResult StudentDetails()
        {
            var student = TempData["Student"] as Student;

            // If student is null, redirect to CreateStudent page (could happen if TempData is empty)
            if (student == null)
            {
                return RedirectToAction("CreateStudent");
            }

            return View(student);
        }
    }
}
