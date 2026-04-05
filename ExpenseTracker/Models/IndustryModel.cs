using ExpenseTracker.Controllers;
using ExpenseTracker.EntityFramework;
using System.Security.Cryptography;
using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class IndustryModel
    {
        public int industry_id { get; set; }
        public DateOnly createdate { get; set; }
        public int user_id { get; set; }
        [Required(ErrorMessage = "Industry name is required")]
        public string? industry_name { get; set; }
        public string? discription { get; set; }
        public bool is_active { get; set; }
        public bool is_deleted { get; set; }

        public List<IndustryModel> GetIndustry(ProjectContext _context,int userId)

        {
            return _context.Industries
                .Where(m => (bool)!m.IsDeleted && m.UserId== userId)
                
                .Select(m => new IndustryModel
                {
                    user_id = m.UserId,
                    industry_id = m.IndustryId,
                    industry_name = m.IndustryName,
                    discription = m.Discription,
                    is_active =(bool) m.IsActive,
                    is_deleted = (bool)m.IsDeleted,
                    //createdate=m.ToString(Createdate)
                    //investor_address = m.InvestorAddress
                })
                .ToList();
        }
        public void SaveIndustry(IndustryModel model, ProjectContext _context)
        {
            if (model.industry_id == 0)
            {
                // INSERT
                var indus = new Industry
                {
                    IndustryId=model.industry_id,
                    UserId = model.user_id,
                    IndustryName = model.industry_name,
                    Createdate = DateTime.Now,
                    Discription = model.discription,
                    IsActive=true,
                    IsDeleted=false
                };

                _context.Industries.Add(indus);
            }
            else
            {
                // UPDATE
                var indus = _context.Industries.FirstOrDefault(u => u.IndustryId == model.industry_id);
                if (indus == null)
                {
                    throw new Exception("Industry not found");
                }

                indus.IndustryName = model.industry_name;
                indus.Discription = model.discription;
                indus.IsActive = model.is_active;
            }

            _context.SaveChanges();
        }
        public bool DeleteIndustry(ProjectContext context, int industryid)
        {
            var user = context.Industries.FirstOrDefault(u => u.IndustryId == industryid);

            if (user == null)
                return false;

            user.IsDeleted = true; // soft delete
            context.SaveChanges();

            return true;
        }
        public IndustryModel GetIndustryDetails(ProjectContext context, int id)
        {
            IndustryModel mdl = new IndustryModel();
            var user = context.Industries.FirstOrDefault(u => u.IndustryId == id);

            if (user != null)
            {
                mdl.user_id = user.UserId;
                mdl.industry_id = user.IndustryId;
                mdl.industry_name = user.IndustryName;
                mdl.discription = user.Discription;
                //mdl.createdate = user.Createdate
                mdl.is_active = (bool)user.IsActive;
                mdl.is_deleted = (bool)user.IsDeleted;

            }
            return mdl;
        }

    }
}
