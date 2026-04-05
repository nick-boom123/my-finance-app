using ExpenseTracker.EntityFramework;

namespace ExpenseTracker.Models
{
    public class DashboardChartModel
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public int InvestorId { get; set; }
        public int Investment { get; set; }
        public string Category { get; set; }

        public List<DashboardChartModel> GetDashboardChart(ProjectContext _context, int userId)
        {
            return (
                from i in _context.Investments
                join v in _context.Investors
                    on i.InvestorId equals v.InvestorId
                where i.UserId == userId
                select new DashboardChartModel
                {
                    Name = v.FirstName + " " + v.LastName,
                    Amount = i.Amount ?? 0,
                    InvestorId = v.InvestorId,
                    Investment = i.IndustryId
                }
            ).ToList();
        }

        //public List<DashboardChartModel> GetExpenseBarChart(ProjectContext _context, int userId)
        //{
        //    return (
        //        from e in _context.Expenses
        //        join u in _context.Users
        //            on e.UserId equals u.UserId
        //        where u.UserId == userId
        //        select new DashboardChartModel
        //        {
        //            Name = e.Category,        // category
        //            Amount = e.Amount ?? 0,   // amount
        //            InvestorId = u.UserId,    // user_id
        //            Investment = e.ExpenseId  // expense_id
        //        }
        //    ).ToList();
        //}


    }

}
