using ExpenseTracker.EntityFramework;
using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;


namespace ExpenseTracker.Models
{
    public class ExpenseModel
    {
        
        public string? topic { get; set; }
        public int expense_id { get; set; }
        public int industry_id { get; set; }
        public int user_id { get; set; }
        [Required(ErrorMessage = "Amount is required")]
        public int amount { get; set; }

        public string? discription { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]

        public DateTime Expense_date { get; set; }
        public string? category { get; set; }
        public string? payment_method { get; set; }
        public int investor_id { get; set; }

       
        public List<ExpenseModel> GetExpenses(ProjectContext _context, int userId)
        {
            return (
                from e in _context.Expenses
                join i in _context.Industries
                    on e.IndustryId equals i.IndustryId
                where e.IdDeleted != true && e.UserId == userId
                select new ExpenseModel
                {
                    user_id = e.UserId,
                    expense_id = e.ExpenseId,
                    investor_id = e.InvestorId,
                    industry_id = e.IndustryId,
                    discription = e.Discription,
                    payment_method = e.PaymentMethod,
                    category = e.Category,

                    // 👇 same as: SELECT i.industry_name
                    topic = i.IndustryName,

                    Expense_date = e.ExpenseDate.Date,
                    amount = e.Amount ?? 0
                }
            ).ToList();
        }
        

        public void SaveExpense(ExpenseModel model, ProjectContext _context)
        {   
            if (model.expense_id == 0)
            {
                // INSERT
                var exp = new Expense
                {
                    ExpenseId=model.expense_id,
                    UserId = model.user_id,
                    InvestorId = model.investor_id,
                    IndustryId = model.industry_id,
                    Topic = model.topic,                 // ✅
                    Amount = model.amount,               // ✅
                    IdDeleted =false,
                    Category = model.category,
                    PaymentMethod = model.payment_method,
                    Discription = model.discription,
                    ExpenseDate = model.Expense_date,
                };

                _context.Expenses.Add(exp);
            }
            else
            {
                // UPDATE
                var exp = _context.Expenses.FirstOrDefault(u => u.ExpenseId == model.expense_id);
                if (exp == null)
                {
                    throw new Exception("Expense not found");
                }

                exp.Category = model.category;
                exp.PaymentMethod = model.payment_method;
                exp.Discription = model.discription;
                exp.Amount = model.amount;
                //exp.ExpenseDate = model.Expense_date;
            }

            _context.SaveChanges();
        }
         //this will run after -force(nugget package);
        public bool DeleteExpense(ProjectContext context, int expenseid)
        {
            var user = context.Expenses.FirstOrDefault(u => u.ExpenseId == expenseid);

            if (user == null)
                return false;

            user.IdDeleted = true; 
            context.SaveChanges();

            return true;
        }
        public ExpenseModel GetExpenseDetails(ProjectContext context, int id)
        {
            ExpenseModel mdl = new ExpenseModel();
            var user = context.Expenses.FirstOrDefault(u => u.ExpenseId == id);

            if (user != null)
            {
                mdl.user_id = user.UserId;
                mdl.investor_id = user.InvestorId;
                mdl.industry_id = user.IndustryId;
                mdl.expense_id = user.ExpenseId;
                mdl.discription = user.Discription;
                mdl.category = user.Category;
                mdl.amount = user.Amount ?? 0;
                mdl.payment_method = user.PaymentMethod;
                mdl.topic = user.Topic;
                mdl.Expense_date = new DateTime(user.ExpenseDate.Year, user.ExpenseDate.Month, user.ExpenseDate.Day);
            }
            return mdl;
        }

    }
}
