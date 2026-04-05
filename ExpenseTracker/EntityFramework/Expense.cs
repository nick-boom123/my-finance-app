using System;
using System.Collections.Generic;

namespace ExpenseTracker.EntityFramework;

public partial class Expense
{
    public int ExpenseId { get; set; }

    public int IndustryId { get; set; }

    public int UserId { get; set; }

    public string? Discription { get; set; }

    public DateTime ExpenseDate { get; set; }

    public string? Category { get; set; }

    public string? PaymentMethod { get; set; }

    public int InvestorId { get; set; }

    public int? Amount { get; set; }

    public string? Topic { get; set; }

    public bool? IdDeleted { get; set; }

    public virtual Industry Industry { get; set; } = null!;

    public virtual Investor Investor { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
