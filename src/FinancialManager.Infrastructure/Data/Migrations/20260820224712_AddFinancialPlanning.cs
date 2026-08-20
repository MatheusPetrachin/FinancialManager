using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinancialManager.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFinancialPlanning : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "BudgetDestinationMonth",
                table: "financial_entries",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "MonthlyLimitCents",
                table: "categories",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "financial_plans",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Mode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    MonthlyBudgetCents = table.Column<long>(type: "INTEGER", nullable: false),
                    ReserveBalanceCents = table.Column<long>(type: "INTEGER", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_financial_plans", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000001"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a1000000-0000-0000-0000-000000000002"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000001"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000002"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000003"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000004"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000005"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000006"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000007"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000008"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a2000000-0000-0000-0000-000000000009"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.UpdateData(
                table: "categories",
                keyColumn: "Id",
                keyValue: new Guid("a3000000-0000-0000-0000-000000000001"),
                column: "MonthlyLimitCents",
                value: null);

            migrationBuilder.InsertData(
                table: "financial_plans",
                columns: new[] { "Id", "Mode", "MonthlyBudgetCents", "ReserveBalanceCents", "UpdatedAtUtc" },
                values: new object[] { new Guid("c1000000-0000-0000-0000-000000000001"), "Transition", 250000L, 0L, new DateTime(2026, 8, 20, 0, 0, 0, 0, DateTimeKind.Utc) });

            migrationBuilder.CreateIndex(
                name: "IX_financial_entries_BudgetDestinationMonth",
                table: "financial_entries",
                column: "BudgetDestinationMonth");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "financial_plans");

            migrationBuilder.DropIndex(
                name: "IX_financial_entries_BudgetDestinationMonth",
                table: "financial_entries");

            migrationBuilder.DropColumn(
                name: "BudgetDestinationMonth",
                table: "financial_entries");

            migrationBuilder.DropColumn(
                name: "MonthlyLimitCents",
                table: "categories");
        }
    }
}
