using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.EntityFramework;

public partial class ProjectContext : DbContext
{
    public ProjectContext()
    {
    }

    public ProjectContext(DbContextOptions<ProjectContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Expense> Expenses { get; set; }

    public virtual DbSet<Industry> Industries { get; set; }

    public virtual DbSet<Investment> Investments { get; set; }

    public virtual DbSet<Investor> Investors { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Expense>(entity =>
        {
            entity.HasKey(e => e.ExpenseId).HasName("PK__expense__404B6A6B15E98738");

            entity.ToTable("expense");

            entity.Property(e => e.ExpenseId).HasColumnName("expense_id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("category");
            entity.Property(e => e.Discription)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("discription");
            entity.Property(e => e.ExpenseDate)
                .HasColumnType("datetime")
                .HasColumnName("Expense_date");
            entity.Property(e => e.IdDeleted).HasColumnName("Id_deleted");
            entity.Property(e => e.IndustryId).HasColumnName("industry_id");
            entity.Property(e => e.InvestorId).HasColumnName("investor_id");
            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("payment_method");
            entity.Property(e => e.Topic)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Industry).WithMany(p => p.Expenses)
                .HasForeignKey(d => d.IndustryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__expense__industr__00200768");

            entity.HasOne(d => d.Investor).WithMany(p => p.Expenses)
                .HasForeignKey(d => d.InvestorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__expense__investo__02084FDA");

            entity.HasOne(d => d.User).WithMany(p => p.Expenses)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__expense__user_id__01142BA1");
        });

        modelBuilder.Entity<Industry>(entity =>
        {
            entity.HasKey(e => e.IndustryId).HasName("PK__Industry__A9676AC83D806BDC");

            entity.ToTable("Industry");

            entity.Property(e => e.IndustryId).HasColumnName("industry_id");
            entity.Property(e => e.Createdate)
                .HasColumnType("datetime")
                .HasColumnName("createdate");
            entity.Property(e => e.Discription)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("discription");
            entity.Property(e => e.IndustryName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("industry_name");
            entity.Property(e => e.IsActive).HasColumnName("is_active");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Industries)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Industry__user_i__787EE5A0");
        });

        modelBuilder.Entity<Investment>(entity =>
        {
            entity.HasKey(e => e.InvestmentId).HasName("PK__Investme__2093C283368F6670");

            entity.ToTable("Investment");

            entity.Property(e => e.InvestmentId).HasColumnName("investment_id");
            entity.Property(e => e.Amount)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("amount");
            entity.Property(e => e.IndustryId).HasColumnName("industry_id");
            entity.Property(e => e.InvestmentDate)
                .HasColumnType("datetime")
                .HasColumnName("investment_date");
            entity.Property(e => e.InvestorId).HasColumnName("investor_id");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.IsDeleted1).HasColumnName("IsDeleted");
            entity.Property(e => e.Topic)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("topic");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Industry).WithMany(p => p.Investments)
                .HasForeignKey(d => d.IndustryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Investmen__indus__7B5B524B");

            entity.HasOne(d => d.Investor).WithMany(p => p.Investments)
                .HasForeignKey(d => d.InvestorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Investmen__inves__7D439ABD");

            entity.HasOne(d => d.User).WithMany(p => p.Investments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Investmen__user___7C4F7684");
        });

        modelBuilder.Entity<Investor>(entity =>
        {
            entity.HasKey(e => e.InvestorId).HasName("PK__investor__00ACE13FE6B223E5");

            entity.ToTable("investor");

            entity.Property(e => e.InvestorId).HasColumnName("investor_id");
            entity.Property(e => e.Amount).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Createdate)
                .HasColumnType("datetime")
                .HasColumnName("createdate");
            entity.Property(e => e.DeletedDate)
                .HasColumnType("datetime")
                .HasColumnName("deleted_date");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("first_name");
            entity.Property(e => e.InvestorAddress)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("investor_address");
            entity.Property(e => e.InvestorPassword)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("investor_password");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("last_name");
            entity.Property(e => e.Phonenumber)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("phonenumber");
            entity.Property(e => e.Topic)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("topic");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Investors)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__investor__user_i__75A278F5");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__B9BE370FD8CD7E01");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Createdate)
                .HasColumnType("datetime")
                .HasColumnName("createdate");
            entity.Property(e => e.DeletedDate)
                .HasColumnType("datetime")
                .HasColumnName("deleted_date");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("first_name");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.IsSuperAdmin).HasColumnName("is_super_admin");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("last_name");
            entity.Property(e => e.Phonenumber)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("phonenumber");
            entity.Property(e => e.UsersAddress)
                .HasMaxLength(250)
                .IsUnicode(false)
                .HasColumnName("users_address");
            entity.Property(e => e.UsersPassword)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("users_password");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
