using ExpenseTracker.EntityFramework;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class InvestorsModel
    {
        public int investor_id { get; set; }
        public int user_id { get; set; }

        public string? topic { get; set; }

       
        public string? amount { get; set; }

        public DateTime createdate { get; set; }

        [Required(ErrorMessage = "First name is required")]
        public string? first_name { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        public string? last_name { get; set; }

        [Required(ErrorMessage = "EmailId is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? email { get; set; }
        public string? investor_address { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be 10 digits")]
        public string? phonenumber { get; set; }
        public bool? is_deleted { get; set; }
        public DateOnly deleted_date { get; set; }

        public List<InvestorsModel> GetInvestors(ProjectContext _context,int userid)
        {
            return _context.Investors
                .Where(i => i.IsDeleted == false && i.UserId == userid)
                .Select(i => new InvestorsModel
                {
                    investor_id = i.InvestorId,
                    user_id = i.UserId,
                    first_name = i.FirstName,
                    last_name = i.LastName,
                    email = i.Email,
                    phonenumber = i.Phonenumber,
                    investor_address = i.InvestorAddress,
                    is_deleted = i.IsDeleted,
                   

                })
                .ToList();
        }
        public void SaveInvestor(InvestorsModel model, ProjectContext _context)
        {
            if (model.investor_id == 0)
            {
                var investor = new Investor
                {
                    UserId = model.user_id,
                    FirstName = model.first_name,
                    LastName = model.last_name,
                    Email = model.email,
                    Phonenumber = model.phonenumber,
                    InvestorAddress = model.investor_address,
                    IsDeleted = false,
                    //CreateDate = DateOnly.FromDateTime(DateTime.Now)
                };

                _context.Investors.Add(investor);
            }
            else
            {
                // UPDATE
                var investor = _context.Investors
                    .FirstOrDefault(i => i.InvestorId == model.investor_id);

                if (investor == null)
                {
                    throw new Exception("Investor not found");
                }

                investor.FirstName = model.first_name;
                investor.LastName = model.last_name;
                investor.Email = model.email;
                investor.Phonenumber = model.phonenumber;
                //investor.Createdate = (DateTime)model.createdate;
                investor.InvestorAddress = model.investor_address;
            }

            _context.SaveChanges();
        }
        public bool DeleteInvestor(ProjectContext context, int investorId)
        {
            var user = context.Investors.FirstOrDefault(u => u.InvestorId == investorId);

            if (user == null)
                return false;

            user.IsDeleted = true; // soft delete
            context.SaveChanges();

            return true;
        }
        public bool isDuplicate(ProjectContext context, string userEmail)
        {
            bool isDuplicate = false;
            InvestorsModel mdl = new InvestorsModel();
            var user = context.Investors.FirstOrDefault(u => u.Email == userEmail);
            if (user != null)
            {
                isDuplicate = true;
            }
            return isDuplicate;
        }
        public bool isPhoneDuplicate(ProjectContext context, string phonenumber)
        {
            bool isDuplicate = false;
            InvestorsModel mdl = new InvestorsModel();

            var user = context.Users.FirstOrDefault(u => u.Phonenumber == phonenumber);
            if (user != null)
            {
                isDuplicate = true;
            }
            return isDuplicate;
        }
        public InvestorsModel GetInvestorDetails(ProjectContext context, int investorid)
        {
            InvestorsModel mdl = new InvestorsModel();
            var user = context.Investors.FirstOrDefault(u => u.InvestorId == investorid);

            if (user != null)
            {
                mdl.user_id = user.UserId;
                mdl.investor_id = user.InvestorId;
                //DateTime? createdate1 = user.Createdate;
                //mdl.createdate =(DateTime)user.Createdate;
                mdl.first_name = user.FirstName;
                mdl.last_name = user.LastName;
                mdl.phonenumber = user.Phonenumber;
                mdl.email = user.Email;
                //mdl.is_deleted = (bool)user.IsDeleted;
                mdl.investor_address = user.InvestorAddress;
                
                mdl.is_deleted = user.IsDeleted;
            }
            return mdl;
        }
    }
}
