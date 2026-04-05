using ExpenseTracker.EntityFramework;
using ExpenseTracker.Models;
using ExpenseTracker.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ExpenseTracker.Controllers
{
    public class InvestmentController : Controller
    {
        private readonly ProjectContext _context;
        public InvestmentController(ProjectContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            InvestmentModel model = new InvestmentModel();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            List<InvestmentModel> Inv = model.GetInvestment(_context, userId);
            return View(Inv);
        }

        public IActionResult CreateInvestment()
        {
            DropdownModel mdl=new DropdownModel();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            ViewBag.TopilList = mdl.GetTopicDetails(_context, userId);
            ViewBag.InvestorList = mdl.GetInvestmentDetails(_context, userId);
            return PartialView(new InvestmentModel());
        }
        public IActionResult EditInvestment(int id)
        {
            InvestmentModel mdl = new InvestmentModel();
            mdl = mdl.GetInvestmentDetails(_context, id);

            DropdownModel dd = new DropdownModel();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            ViewBag.TopicList = dd.GetTopicDetails(_context, userId);
            ViewBag.InvestorList = dd.GetInvestmentDetails(_context, userId);
            return PartialView(mdl);
        }


        [HttpPost]
        [HttpPost]
        public IActionResult SaveInvestment(InvestmentModel model)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        x => x.Key,
                        x => x.Value.Errors.First().ErrorMessage
                    );

                return Json(new { success = false, validationErrors = errors });
            }

            model.user_id = (int)HttpContext.Session.GetInt32("UserId");
            model.SaveInvestment(model, _context);

            return Json(new { success = true });
        }

        // this will run after -force(nugget package);
        [HttpPost]
        public JsonResult DeleteInvestment(int id)
        {
            try
            {
                var model = new InvestmentModel();
                bool result = model.DeleteInvestment(_context, id);

                if (!result)
                {
                    return Json(new { success = false, message = "Investment not found" });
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

