using ExpenseTracker.EntityFramework;
using ExpenseTracker.Models;
using ExpenseTracker.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ExpenseTracker.Controllers
{
    public class InvestorController : Controller
    {
        private readonly ProjectContext _context;

        public InvestorController(ProjectContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            InvestorsModel model = new InvestorsModel();
            int userId = (int)HttpContext.Session.GetInt32("UserId");

            List<InvestorsModel> Investor = model.GetInvestors(_context,userId );
            return View(Investor);
        }

        public IActionResult CreateInvestor()
        {
            return PartialView( new InvestorsModel());
        }

        public IActionResult EditInvestor(int id)
        {
            InvestorsModel mdl = new InvestorsModel();
            mdl = mdl.GetInvestorDetails(_context, id);
            return PartialView(mdl);
        }

        [HttpPost]
        public IActionResult Saveinvestor(InvestorsModel model)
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

            InvestorsModel mdl = new InvestorsModel();
            if (model.investor_id == 0)
            {
                if (mdl.isDuplicate(_context, model.email))
                {
                    return Json(new
                    {
                        success = false,
                        field = "email",
                        message = "EmailId already exists"
                    });
                }

                if (mdl.isPhoneDuplicate(_context, model.phonenumber))
                {
                    return Json(new
                    {
                        success = false,
                        field = "PhoneNumber",
                        message = "Phone number already exists"
                    });
                }
            }
            model.user_id = (int)HttpContext.Session.GetInt32("UserId");
            mdl.SaveInvestor(model, _context);

            return Json(new { success = true });
        }

        //public ActionResult CreateInvestor(InvestorsModel model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return View(model);
        //    }
        //    return RedirectToAction("Index");
        //}
        [HttpPost]
        public JsonResult DeleteInvestor(int id)
        {
            try
            {
                var model = new InvestorsModel();
                bool result = model.DeleteInvestor(_context, id);

                if (!result)
                {
                    return Json(new { success = false, message = "Investor not found" });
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

