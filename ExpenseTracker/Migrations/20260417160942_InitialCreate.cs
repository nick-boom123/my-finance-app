using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExpenseTracker.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    createdate = table.Column<DateTime>(type: "datetime", nullable: true),
                    first_name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    last_name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    users_password = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                    users_address = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    phonenumber = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                    is_super_admin = table.Column<bool>(type: "bit", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__B9BE370FD8CD7E01", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "Industry",
                columns: table => new
                {
                    industry_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    createdate = table.Column<DateTime>(type: "datetime", nullable: true),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    industry_name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    discription = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    is_active = table.Column<bool>(type: "bit", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Industry__A9676AC83D806BDC", x => x.industry_id);
                    table.ForeignKey(
                        name: "FK__Industry__user_i__787EE5A0",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "investor",
                columns: table => new
                {
                    investor_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    createdate = table.Column<DateTime>(type: "datetime", nullable: true),
                    first_name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    last_name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    investor_password = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                    investor_address = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    phonenumber = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: true),
                    deleted_date = table.Column<DateTime>(type: "datetime", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    topic = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__investor__00ACE13FE6B223E5", x => x.investor_id);
                    table.ForeignKey(
                        name: "FK__investor__user_i__75A278F5",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "expense",
                columns: table => new
                {
                    expense_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    industry_id = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    discription = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    Expense_date = table.Column<DateTime>(type: "datetime", nullable: false),
                    category = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    payment_method = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                    investor_id = table.Column<int>(type: "int", nullable: false),
                    amount = table.Column<int>(type: "int", nullable: true),
                    Topic = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Id_deleted = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__expense__404B6A6B15E98738", x => x.expense_id);
                    table.ForeignKey(
                        name: "FK__expense__industr__00200768",
                        column: x => x.industry_id,
                        principalTable: "Industry",
                        principalColumn: "industry_id");
                    table.ForeignKey(
                        name: "FK__expense__investo__02084FDA",
                        column: x => x.investor_id,
                        principalTable: "investor",
                        principalColumn: "investor_id");
                    table.ForeignKey(
                        name: "FK__expense__user_id__01142BA1",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateTable(
                name: "Investment",
                columns: table => new
                {
                    investment_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    investment_date = table.Column<DateTime>(type: "datetime", nullable: true),
                    amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    industry_id = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    investor_id = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<int>(type: "int", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    topic = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Investme__2093C283368F6670", x => x.investment_id);
                    table.ForeignKey(
                        name: "FK__Investmen__indus__7B5B524B",
                        column: x => x.industry_id,
                        principalTable: "Industry",
                        principalColumn: "industry_id");
                    table.ForeignKey(
                        name: "FK__Investmen__inves__7D439ABD",
                        column: x => x.investor_id,
                        principalTable: "investor",
                        principalColumn: "investor_id");
                    table.ForeignKey(
                        name: "FK__Investmen__user___7C4F7684",
                        column: x => x.user_id,
                        principalTable: "Users",
                        principalColumn: "user_id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_expense_industry_id",
                table: "expense",
                column: "industry_id");

            migrationBuilder.CreateIndex(
                name: "IX_expense_investor_id",
                table: "expense",
                column: "investor_id");

            migrationBuilder.CreateIndex(
                name: "IX_expense_user_id",
                table: "expense",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Industry_user_id",
                table: "Industry",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_Investment_industry_id",
                table: "Investment",
                column: "industry_id");

            migrationBuilder.CreateIndex(
                name: "IX_Investment_investor_id",
                table: "Investment",
                column: "investor_id");

            migrationBuilder.CreateIndex(
                name: "IX_Investment_user_id",
                table: "Investment",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_investor_user_id",
                table: "investor",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "expense");

            migrationBuilder.DropTable(
                name: "Investment");

            migrationBuilder.DropTable(
                name: "Industry");

            migrationBuilder.DropTable(
                name: "investor");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
