using ExpenseTracker.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Reflection.Metadata.Ecma335;
using System.ComponentModel.DataAnnotations;
namespace ExpenseTracker.Models
{
    public class UsersModel
    {
        public int user_id { get; set; }
        public DateOnly createdate { get; set; }
        [Required(ErrorMessage = "First name is required")]
        public string? first_name { get; set; }

        [Required(ErrorMessage = "Last name is required")]
        public string? last_name { get; set; }

        [Required(ErrorMessage = "EmailId is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string? email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        public string? users_password { get; set; }

        public string? users_address { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be 10 digits")]
        public string? phonenumber { get; set; }
        public bool is_super_admin { get; set; }
        public bool? is_deleted { get; set; }
        public DateOnly deleted_date { get; set; }

        
        public List<UsersModel> GetUsers(ProjectContext _context,int userId)                    
        {
            return _context.Users
                .Where(u => (bool)!u.IsDeleted && u.UserId== userId)
                .Select(u => new UsersModel
                {
                    user_id = u.UserId,
                    first_name = u.FirstName,
                    last_name = u.LastName,
                    email = u.Email,
                    phonenumber = u.Phonenumber,
                    users_address=u.UsersAddress,
                    is_super_admin = (bool)u.IsSuperAdmin
                })
                .ToList();
        }

        public string MapAddressUrl
        {
            get
            {
                if (string.IsNullOrWhiteSpace(users_address))
                    return "#";

                return "https://www.google.com/maps/search/?api=1&query="
                       + Uri.EscapeDataString(users_address);
            }
        }

        public string EmailLink
        {
            get
            {
                if (string.IsNullOrWhiteSpace(email))
                    return "#";

                return "mailto:" + email;
            }
        }

        public string PhoneLink
        {
            get
            {
                if (string.IsNullOrWhiteSpace(phonenumber))
                    return "#";

                // remove spaces / dashes for tel:
                var cleanPhone = phonenumber
                    .Replace(" ", "")
                    .Replace("-", "")
                    .Replace("(", "")
                    .Replace(")", "");

                return "tel:" + cleanPhone;
            }
        }
        public void SaveUser(UsersModel model, ProjectContext _context)
        {
            if (model.user_id == 0)
            {
                // INSERT
                var user = new User
                {
                    FirstName = model.first_name,
                    LastName = model.last_name,
                    Email = model.email,
                    UsersPassword = model.users_password,
                    UsersAddress = model.users_address,
                    Phonenumber = model.phonenumber,
                    IsSuperAdmin = model.is_super_admin,
                    IsDeleted = false,
                };

                _context.Users.Add(user);
            }
            else
            {
                // UPDATE
                var user = _context.Users.FirstOrDefault(u => u.UserId == model.user_id);
                if (user == null)
                {
                    throw new Exception("User not found");
                }

                user.FirstName = model.first_name;
                user.LastName = model.last_name;
                user.Email = model.email;
                user.UsersAddress = model.users_address;
                user.Phonenumber = model.phonenumber;
                user.IsSuperAdmin = model.is_super_admin;
            }

            _context.SaveChanges();
        }

        public bool DeleteUser(ProjectContext context, int userId)
        {
            var user = context.Users.FirstOrDefault(u => u.UserId == userId);

            if (user == null)
                return false;

            user.IsDeleted = true; // soft delete
            context.SaveChanges();

            return true;
        }

        public UsersModel GetUserDetails(ProjectContext context, int id)
        {
            UsersModel mdl = new UsersModel();
            var user = context.Users.FirstOrDefault(u => u.UserId == id);

            if (user != null)
            {
                mdl.user_id = user.UserId;
                mdl.first_name = user.FirstName;
                mdl.last_name = user.LastName;
                mdl.users_password = user.UsersPassword;
                mdl.phonenumber = user.Phonenumber;
                mdl.email = user.Email;
                mdl.is_super_admin = (bool)user.IsSuperAdmin;
                mdl.users_address = user.UsersAddress;
                mdl.is_deleted = user.IsDeleted;
                DateTime? createdate1 = user.Createdate;
                //mdl.createdate = createdate;
                //mdl.deleted_date = (bool)user.DeletedDate;
            }  
            return mdl;
        }

        public bool isDuplicate(ProjectContext context, string userEmail)
        {
            bool isDuplicate = false;
            UsersModel mdl = new UsersModel();
            var user = context.Users.FirstOrDefault(u => u.Email == userEmail );
            if (user != null)
            {
                isDuplicate = true;
            }
            return isDuplicate;
        }
        public bool isPhoneDuplicate(ProjectContext context, string phonenumber)
        {
            bool isDuplicate = false;
            UsersModel mdl = new UsersModel();

            var user = context.Users.FirstOrDefault(u => u.Phonenumber == phonenumber);
            if (user != null)
            {
                isDuplicate = true;
            }
            return isDuplicate;
        }


        public UsersModel GetUserInfos(ProjectContext context, string userEmail,string pwd)
        {
            UsersModel mdl = new UsersModel();
            var user = context.Users.FirstOrDefault(u => u.Email == userEmail && u.UsersPassword==pwd);

            if (user != null)
            {
                mdl.user_id = user.UserId;
                mdl.first_name = user.FirstName;
                mdl.last_name = user.LastName;
                mdl.users_password = user.UsersPassword;
                mdl.phonenumber = user.Phonenumber;
                mdl.email = user.Email;
                mdl.is_super_admin = (bool)user.IsSuperAdmin;
                mdl.users_address = user.UsersAddress;
                mdl.is_deleted = user.IsDeleted;
                DateTime? createdate1 = user.Createdate;
                //mdl.createdate = createdate;
                //mdl.deleted_date = (bool)user.DeletedDate;
            }
            return mdl;
        }
    }
}
