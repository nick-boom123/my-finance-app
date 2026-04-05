using ExpenseTracker.EntityFramework;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class InvestmentModel
    {
        public int investment_id { get; set; }
        public string? topic { get; set; }
        public DateTime investment_date { get; set; }
        [Required(ErrorMessage = "Amount is required")]
        public decimal amount { get; set; }
        [Required(ErrorMessage = "Industry is required")]
        public int industry_id { get; set; }
        public int user_id { get; set; }
        [Required(ErrorMessage = "Investor is required")]
        public int investor_id { get; set; }
        public string? name   { get; set; }    
        public int is_deleted { get; set; }
        public List<InvestmentModel> GetInvestment(ProjectContext _context,int userId)
        {
            return (
               from i in _context.Investments
               join u in _context.Industries
                   on i.IndustryId equals u.IndustryId
               join v in _context.Investors
                    on i.InvestorId equals v.InvestorId
               where !i.IsDeleted1 && i.UserId== userId
               select new InvestmentModel
               {
                   investment_id = i.InvestmentId,
                   amount = (decimal)i.Amount,
                   investment_date = (DateTime)i.InvestmentDate,
                   investor_id = i.InvestorId,
                   topic = u.IndustryName ,  // 👈 U.industry_name
                   name = v.FirstName + " " + v.LastName
               }
           ).ToList();
        }
        public void SaveInvestment(InvestmentModel model, ProjectContext _context)
        {
            if (model.investment_id == 0)
            {
                // INSERT
                var inv = new Investment
                {
                    InvestorId=model.investor_id,
                    InvestmentId=model.investment_id,
                    IndustryId=model.industry_id,
                    UserId=model.user_id,
                    InvestmentDate = model.investment_date,
                    Amount = model.amount,
                    Topic = model.topic,
                    IsDeleted =model.is_deleted,
                    

                };

                _context.Investments.Add(inv);
            }
            else
            {
                // UPDATE
                var inv = _context.Investments.FirstOrDefault(u => u.InvestmentId == model.investment_id);
                if (inv == null)
                {
                    throw new Exception("Investment not found");
                }
                inv.InvestmentDate = model.investment_date;
                inv.Amount = model.amount;
                inv.Topic = model.topic;
            }

            _context.SaveChanges();
        }
        
        // this will run after -force(nugget package);
        public bool DeleteInvestment(ProjectContext context, int Investmentid)
        {
            var user = context.Investments.FirstOrDefault(u => u.InvestmentId == Investmentid);

            if (user == null)
                return false;

            user.IsDeleted1 = true; 
            context.SaveChanges();

            return true;
        }
        public InvestmentModel GetInvestmentDetails(ProjectContext context, int id)
        {
            InvestmentModel mdl = new InvestmentModel();
            var user = context.Investments.FirstOrDefault(u => u.InvestmentId == id);

            if (user != null)
            {
                mdl.user_id = user.UserId;
               mdl.topic = user.Topic;
                mdl.investment_id = user.InvestmentId;
                mdl.amount = (decimal)user.Amount;
                mdl.industry_id = user.IndustryId;
                mdl.investor_id = user.InvestorId;
                    mdl.investment_date = (DateTime)user.InvestmentDate;
                //mdl.is_deleted = (bool)user.IsDeleted1;
            }
            return mdl;
        }

    }
}
