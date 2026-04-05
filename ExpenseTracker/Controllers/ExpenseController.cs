    using ExpenseTracker.EntityFramework;
    using ExpenseTracker.Models;
    using ExpenseTracker.Models.ViewModels;
    using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.EntityFrameworkCore;
    using System.Diagnostics;

    namespace ExpenseTracker.Controllers
    {
        public class ExpenseController : Controller
        {
            private readonly ProjectContext _context;
            public ExpenseController(ProjectContext context)
            {
                _context = context;
            }
            public IActionResult Index()
            {

                ExpenseModel model = new ExpenseModel();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            List<ExpenseModel> expense = model.GetExpenses(_context,userId);
                return View(expense);
            }

            public IActionResult CreateExpense()
            {
            DropdownModel mdl = new DropdownModel();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            ViewBag.TopilList = mdl.GetTopicDetails(_context, userId);
            return PartialView(new ExpenseModel { Expense_date = DateTime.Today });
            }
            public IActionResult EditExpense(int id)
            {
                ExpenseModel mdl = new ExpenseModel();
                mdl = mdl.GetExpenseDetails(_context, id);
            DropdownModel dd = new DropdownModel();
            int userId = (int)HttpContext.Session.GetInt32("UserId");
            ViewBag.TopilList = dd.GetTopicDetails(_context, userId);
            return PartialView(mdl);
            }


        [HttpPost]
        public IActionResult Save(ExpenseModel model)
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

            // TEMP values (replace when dropdown binding is ready)           
            model.investor_id = 101;
            model.SaveExpense(model, _context);

            return Json(new { success = true });
        }


        // this will run after -force(nugget package);
        [HttpPost]
            public JsonResult DeleteExpense(int id)
            {
                try
                {
                    var model = new ExpenseModel();
                    bool result = model.DeleteExpense(_context, id);

                    if (!result)
                    {
                        return Json(new { success = false, message = "Expense not found" });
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

