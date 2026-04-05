using System;
using System.Collections.Generic;

namespace ExpenseTracker.EntityFramework;

public partial class Investment
{
    public int InvestmentId { get; set; }

    public DateTime? InvestmentDate { get; set; }

    public decimal? Amount { get; set; }

    public int IndustryId { get; set; }

    public int UserId { get; set; }

    public int InvestorId { get; set; }

    public int? IsDeleted { get; set; }

    public bool IsDeleted1 { get; set; }

    public string? Topic { get; set; }

    public virtual Industry Industry { get; set; } = null!;

    public virtual Investor Investor { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
