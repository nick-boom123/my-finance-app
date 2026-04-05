using System;
using System.Collections.Generic;

namespace ExpenseTracker.EntityFramework;

public partial class Industry
{
    public int IndustryId { get; set; }

    public DateTime? Createdate { get; set; }

    public int UserId { get; set; }

    public string? IndustryName { get; set; }

    public string? Discription { get; set; }

    public bool? IsActive { get; set; }

    public bool? IsDeleted { get; set; }

    public virtual ICollection<Expense> Expenses { get; set; } = new List<Expense>();

    public virtual ICollection<Investment> Investments { get; set; } = new List<Investment>();

    public virtual User User { get; set; } = null!;
}
