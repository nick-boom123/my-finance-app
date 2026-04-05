
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema; // 1. Add this namespace

namespace ExpenseTracker.EntityFramework;

public partial class User
{
    public int UserId { get; set; }
    public DateTime? Createdate { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? UsersPassword { get; set; }
    public string? UsersAddress { get; set; }
    public string? Phonenumber { get; set; }
    public bool? IsSuperAdmin { get; set; }
    public bool? IsDeleted { get; set; }
    public DateTime? DeletedDate { get; set; }

    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();
    public virtual ICollection<Industry> Industries { get; set; } = new List<Industry>();
    public virtual ICollection<Investment> Investments { get; set; } = new List<Investment>();
    public virtual ICollection<Investor> Investors { get; set; } = new List<Investor>();

    // 2. Add NotMapped so EF ignores this in SQL queries
    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";
}