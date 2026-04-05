using ExpenseTracker.EntityFramework;

namespace ExpenseTracker.Models
{
    public class DropdownModel
    {
        public int DropdownId { get; set; }
        public string DropdownName { get; set; }

        public List<DropdownModel> GetTopicDetails(ProjectContext _context,int userId)
        {
            return _context.Industries
                .Where(u => (bool)!u.IsDeleted && u.UserId == userId)
                .Select(Industry => new DropdownModel
                {
                    DropdownId = Industry.IndustryId,
                    DropdownName = Industry.IndustryName,
                })
                .ToList();
        }
        public List<DropdownModel> GetInvestmentDetails(ProjectContext _context, int userId)
        {
            return _context.Investors
                .Where(u => (bool)!u.IsDeleted && u.UserId == userId)
                .Select(Investor => new DropdownModel
                {
                    DropdownId = Investor.InvestorId,
                    DropdownName = Investor.FirstName + Investor.LastName,
                })
                .ToList();
        }

    }
}
