using ExpenseTracker.EntityFramework;
using ExpenseTracker.Models;
using ExpenseTracker.Models.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using System.Diagnostics;
using System.Net.Quic;

namespace ExpenseTracker.Controllers
{
    public class UserController : Controller
    {
        private readonly ProjectContext _context;

        public UserController(ProjectContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {           
            UsersModel model = new UsersModel();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            List <UsersModel> users = model.GetUsers(_context,userId);
            return View(users);
        }
       
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult GetDashboardChart()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            var data = (
                from i in _context.Investments
                join v in _context.Investors
                    on i.InvestorId equals v.InvestorId
                where i.UserId == userId
                select new
                {
                    Name = v.FirstName + " " + v.LastName,
                    Amount = i.Amount ?? 0
                }
            ).ToList();

            return Json(data);
        }
        public JsonResult GetRecentDetails()
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");

            var recentInvestor = _context.Investors
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.InvestorId)
                .Select(x => x.FirstName+ " " + x.LastName)
                .FirstOrDefault();

            var recentInvestment = _context.Investments
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.InvestmentId)
                .Select(x => x.Amount)
                .FirstOrDefault();

            var recentExpense = _context.Expenses
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.ExpenseId)
                .Select(x => x.Amount)
                .FirstOrDefault();

            return Json(new
            {
                investor = recentInvestor,
                investment = recentInvestment,
                expense = recentExpense
            });

        }


        [HttpPost]
        public IActionResult Login(UsersModel model)
        {
            if (ModelState.IsValid)
            {
            }
            return View("Login");
        }

        [HttpPost]
        public IActionResult Signup(UsersModel model)
        {
            if (ModelState.IsValid)
            {
            }
            return View("Login");
        }
        [HttpPost]
        public IActionResult UserLogin(string userName, string pwd)
        {
            UsersModel mdl = new UsersModel();
            mdl = mdl.GetUserInfos(_context, userName, pwd);

            if (mdl.user_id > 0)
            {
                HttpContext.Session.SetInt32("UserId", mdl.user_id);
                HttpContext.Session.SetString("FirstName", mdl.first_name);
                HttpContext.Session.SetString("LastName", mdl.last_name);
                HttpContext.Session.SetString("Email", mdl.email);
                HttpContext.Session.SetString("Address", mdl.users_address);
                HttpContext.Session.SetString("Phone", mdl.phonenumber);


                return Json(true);
            }

            return Json(false); 
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }



        //public IActionResult UserDashboard()
        //{
        //    int userId = HttpContext.Session.GetInt32("UserId") ?? 0;

        //    if (userId == 0)
        //        return RedirectToAction("Login");

        //    UsersModel mdl = new UsersModel();
        //    mdl = mdl.GetUserDetails(_context, userId);

        //    return View(mdl);  
        //}

        public IActionResult UserDashboard()
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            if (userId == 0)
                return RedirectToAction("Login");

            // NEW: Fetch industries for the logged-in user and pass them via ViewBag
            var userIndustries = _context.Industries // Assuming your table is named Industries
                .Where(i => i.UserId == userId)
                .Select(i => new {
                    DropdownId = i.IndustryId,
                    DropdownName = i.IndustryName // Replace with your actual column name
                }).ToList();

            ViewBag.IndustryList = userIndustries;

            UsersModel mdl = new UsersModel();
            mdl = mdl.GetUserDetails(_context, userId);

            return View(mdl);
        }
        [HttpGet]
        public IActionResult GetDashboardChart(int? industryId)
        {
            int userId = (int)HttpContext.Session.GetInt32("UserId");

            var query = from i in _context.Investments
                        join v in _context.Investors
                            on i.InvestorId equals v.InvestorId
                        where i.UserId == userId
                        select new { i, v };

            if (industryId.HasValue && industryId.Value > 0)
            {
                query = query.Where(q => q.i.IndustryId == industryId.Value);
            }

            var data = query.Select(q => new
            {
                Name = q.v.FirstName + " " + q.v.LastName,
                Amount = q.i.Amount ?? 0
            }).ToList();

            return Json(data);
        }
        [HttpPost]
        public IActionResult DownloadInvestmentPdf(int? industryId, string chartImage)
        {
            // Set QuestPDF License
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            int userId = (int)HttpContext.Session.GetInt32("UserId");

            // 1. Fetch User Info Safely
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            string userName = user?.FullName ?? "User"; // Works now because of [NotMapped]
            string userEmail = user?.Email ?? "N/A";

            // 2. Get Selected Industry Name for the header
            string selectedIndustryName = "All Industries";
            if (industryId.HasValue && industryId.Value > 0)
            {
                var ind = _context.Industries.FirstOrDefault(x => x.IndustryId == industryId.Value);
                selectedIndustryName = ind?.IndustryName ?? "Selected Industry";
            }

            // 3. Fetch Investment Data with Industry Join
            var query = from i in _context.Investments
                        join v in _context.Investors on i.InvestorId equals v.InvestorId
                        join m in _context.Industries on i.IndustryId equals m.IndustryId
                        where i.UserId == userId
                        select new { i, v, m };

            if (industryId.HasValue && industryId.Value > 0)
            {
                query = query.Where(q => q.i.IndustryId == industryId.Value);
            }

            var data = query.Select(q => new
            {
                Name = q.v.FirstName + " " + q.v.LastName,
                Amount = q.i.Amount ?? 0,
                Industry = q.m.IndustryName
            }).ToList<dynamic>();

            // 4. Convert Base64 Chart to Bytes
            byte[] chartBytes = null;
            if (!string.IsNullOrEmpty(chartImage))
            {
                var base64Data = chartImage.Contains(",") ? chartImage.Split(',')[1] : chartImage;
                chartBytes = Convert.FromBase64String(base64Data);
            }

            // 5. Generate PDF
            var document = new InvestmentReportDocument(data, chartBytes, userName, userEmail, selectedIndustryName);
            byte[] pdfBytes = document.GeneratePdf();

            return File(pdfBytes, "application/pdf", $"Report_{DateTime.Now:yyyyMMdd}.pdf");
        }
        //[HttpPost] // MUST BE POST to handle the large image string
        //public IActionResult DownloadInvestmentPdf(int? industryId, string chartImage)
        //{
        //    QuestPDF.Settings.License = LicenseType.Community;
        //    int userId = (int)HttpContext.Session.GetInt32("UserId");

        //    // 1. Fetch filtered data
        //    var query = from i in _context.Investments
        //                join v in _context.Investors on i.InvestorId equals v.InvestorId
        //                where i.UserId == userId
        //                select new { i, v };

        //    if (industryId.HasValue && industryId.Value > 0)
        //    {
        //        query = query.Where(q => q.i.IndustryId == industryId.Value);
        //    }

        //    var data = query.Select(q => new
        //    {
        //        Name = q.v.FirstName + " " + q.v.LastName,
        //        Amount = q.i.Amount ?? 0
        //    }).ToList<dynamic>();

        //    // 2. Convert Base64 Chart String to Bytes
        //    byte[] chartBytes = null;
        //    if (!string.IsNullOrEmpty(chartImage))
        //    {
        //        // Extract the actual base64 string from the DataURL
        //        var base64Data = chartImage.Contains(",") ? chartImage.Split(',')[1] : chartImage;
        //        chartBytes = Convert.FromBase64String(base64Data);
        //    }

        //    // 3. Generate PDF with both data and image
        //    var document = new InvestmentReportDocument(data, chartBytes);
        //    byte[] pdfBytes = document.GeneratePdf();

        //    return File(pdfBytes, "application/pdf", "Investment_Report.pdf");
        //}
        [HttpGet]
        public IActionResult GetExpensePieData(string period)
        {
            int userId = HttpContext.Session.GetInt32("UserId") ?? 0;

            DateTime startDate;
            DateTime endDate = DateTime.Now;

            switch (period)
            {
                case "prevMonth":
                    startDate = DateTime.Now.AddMonths(-1).AddDays(-DateTime.Now.Day + 1);
                    endDate = startDate.AddMonths(1).AddDays(-1);
                    break;

                case "thisYear":
                    startDate = new DateTime(DateTime.Now.Year, 1, 1);
                    break;

                case "lastYear":
                    startDate = new DateTime(DateTime.Now.Year - 1, 1, 1);
                    endDate = new DateTime(DateTime.Now.Year - 1, 12, 31);
                    break;

                default: // thisMonth
                    startDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                    break;
            }

            var data = _context.Expenses
                .Where(x => x.UserId == userId &&
                            x.ExpenseDate >= startDate &&
                            x.ExpenseDate <= endDate)
                .GroupBy(x => x.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Amount = g.Sum(x => x.Amount)
                })
                .ToList();

            return Json(new
            {
                labels = data.Select(x => x.Category).ToList(),
                values = data.Select(x => x.Amount).ToList()
            });
        }

        public IActionResult CreateUser()
        {
            return PartialView(new UsersModel());
        }
        public IActionResult EditUser(int id)
        {
            UsersModel mdl = new UsersModel();
            mdl = mdl.GetUserDetails(_context,id);
            return PartialView(mdl);
        }

        [HttpPost]

        public IActionResult SaveUser(UsersModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.First().ErrorMessage
                    );

                return Json(new
                {
                    success = false,
                    validationErrors = errors
                });
            }
            if (ModelState.IsValid)
            { 
                UsersModel mdl=new UsersModel();
                bool isduplicate = mdl.isDuplicate(_context, model.email);
                if (isduplicate)
                {
                    return Json(new
                    {
                        success = false,
                        field = "email",
                        message = "EmailId already exists"
                    });
                }
                bool phoneduplicate=mdl.isPhoneDuplicate(_context, model.phonenumber);
                if (phoneduplicate)
                {
                    return Json(new
                    {
                        success = false,
                        field = "PhoneNumber",
                        message = "Phonenumber already exists"
                    });
                }
                mdl.SaveUser(model, _context);
                TempData["Message"] = "User saved successfully!";
                return Json(new { success = true });
            }
            return PartialView("_CreateUser", model);
        }
       

        [HttpPost]
        public ActionResult CreateUser(UsersModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Save user to database here

            return RedirectToAction("Index");
        }

        [HttpPost]
        public JsonResult DeleteUser(int id)
        {
            try
            {               
                    var model = new UsersModel();
                    bool result = model.DeleteUser(_context, id);

                    if (!result)
                    {
                        return Json(new { success = false, message = "User not found" });
                    }
                    return Json(new { success = true });                
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}

