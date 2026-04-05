using System;
using System.Collections.Generic;

namespace ExpenseTracker.EntityFramework;

public partial class Investor
{
    public int InvestorId { get; set; }

    public int UserId { get; set; }

    public DateTime? Createdate { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public string? Email { get; set; }

    public string? InvestorPassword { get; set; }

    public string? InvestorAddress { get; set; }

    public string? Phonenumber { get; set; }

    public bool? IsDeleted { get; set; }

    public DateTime? DeletedDate { get; set; }

    public decimal? Amount { get; set; }

    public string? Topic { get; set; }

    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

    public virtual ICollection<Investment> Investments { get; set; } = new List<Investment>();

    public virtual User User { get; set; } = null!;
}
