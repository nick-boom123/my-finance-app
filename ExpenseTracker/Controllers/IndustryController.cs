using ExpenseTracker.EntityFramework;
using ExpenseTracker.Models;
using ExpenseTracker.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ExpenseTracker.Controllers
{
    public class IndustryController : Controller
    {

        private readonly ProjectContext _context;
        public IndustryController(ProjectContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            IndustryModel model = new IndustryModel();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            List<IndustryModel> industry = model.GetIndustry(_context, userId);
            return View(industry);
        }

        public IActionResult CreateIndustry()
        {

            return PartialView( new IndustryModel());
        }
        public IActionResult EditIndustry(int id)
        {
            IndustryModel mdl = new IndustryModel();
            mdl = mdl.GetIndustryDetails(_context, id);
            return PartialView(mdl);
        }
        [HttpPost]
        public IActionResult Save(IndustryModel model)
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
            model.SaveIndustry(model, _context);

            return Json(new { success = true });
        }

        [HttpPost]
        public JsonResult DeleteIndustry(int id)
        {
            try
            {
                var model = new IndustryModel();
                bool result = model.DeleteIndustry(_context, id);

                if (!result)
                {
                    return Json(new { success = false, message = "Industry not found" });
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

