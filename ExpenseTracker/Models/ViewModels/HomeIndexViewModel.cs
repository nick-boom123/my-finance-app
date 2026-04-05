using System;
using ExpenseTracker.Models;

namespace ExpenseTracker.Models.ViewModels
{
    public class HomeIndexViewModel
    {
        public StudentModel Student { get; set; } = new StudentModel();
        public UsersModel User { get; set; } = new UsersModel();
        public InvestorsModel Investor { get; set; } = new InvestorsModel();
        public IndustryModel Industry { get; set; } = new IndustryModel();
        public InvestmentModel Investment { get; set; } = new InvestmentModel();
        public ExpenseModel Expense { get; set; } = new ExpenseModel();


    }
}