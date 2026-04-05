using ExpenseTracker.Models;
using Microsoft.AspNetCore.Mvc;
//using System.Web.Mvc;

namespace ExpenseTracker.Controllers
{
    public class AccountController : Controller
    {
        [HttpPost]
        public ActionResult Login(string Username, string Password, bool RememberMe)
        {
            // Login logic
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public ActionResult Register(string FirstName, string LastName, string Email, string Password)
        {
            // Register logic
            return RedirectToAction("Index", "Home");
        }

        public ActionResult ForgotPassword()
        {
            return View();
        }
    }
}
