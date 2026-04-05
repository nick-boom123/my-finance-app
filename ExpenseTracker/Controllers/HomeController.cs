using ExpenseTracker.EntityFramework;
using ExpenseTracker.Models;
using ExpenseTracker.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace ExpenseTracker.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
       

        public IActionResult CreateStudent()
        {
            //var emptyStudent = new List<StudentModel> { new StudentModel() };
            StudentModel mdl = new StudentModel();
            return PartialView(mdl);
        }
        

        // POST: Save student
        [HttpPost]
        public IActionResult SaveStudent(StudentModel student)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Student saved successfully!";
                // Redirect or return JSON for AJAX
                return RedirectToAction("Index");
            }
            return View("Index", new List<StudentModel> { student });
        }
        [HttpPost]
        public IActionResult Save(HomeIndexViewModel model)
        {
            var student = model.Student;
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Student details saved successfully!";
                return View("Index", model);
            }
            return View("Index", model);
        }

        [HttpPost]
        public new IActionResult User(HomeIndexViewModel model)
        {
            var user = model.User;
            if (ModelState.IsValid)
            {
                ViewBag.Message = "User details saved successfully!";
                return View("Index", model);
            }
            return View("Index", model);
        }

        [HttpPost]
        public IActionResult Investor(HomeIndexViewModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Investor details saved successfully!";
                return View("Index", model);
            }
            return View("Index", model);
        }

        [HttpPost]
        public IActionResult Industry(HomeIndexViewModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Industry details saved successfully!";
                return View("Index", model);
            }
            return View("Index", model);
        }

        [HttpPost]
        public IActionResult Investment(HomeIndexViewModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Investment added successfully!";
                return View("Index", model);
            }
            return View("Index", model);
        }

        [HttpPost]
        public IActionResult Expense(HomeIndexViewModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Expense added successfully!";
                return View("Index", model);
            }
            return View("Index", model);
        }

        public IActionResult Privacy() => View();
        public IActionResult ContactUS() => View();
        public new IActionResult User() => View();
        public IActionResult Investorpage() => View();
        public IActionResult Industrypage() => View();
        public IActionResult Investmentpage() => View();
        public IActionResult Expensepage() => View();
        public IActionResult Loginpagee() => View();
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
            => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
