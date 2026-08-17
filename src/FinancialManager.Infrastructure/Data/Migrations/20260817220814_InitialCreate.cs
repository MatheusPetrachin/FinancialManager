using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinancialManager.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Color = table.Column<string>(type: "TEXT", maxLength: 9, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "payment_methods",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payment_methods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "financial_entries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 160, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    ExpectedAmountCents = table.Column<long>(type: "INTEGER", nullable: false),
                    ActualAmountCents = table.Column<long>(type: "INTEGER", nullable: true),
                    ExpectedDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    ActualDate = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    CategoryId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PaymentMethodId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    RecurrenceGroupId = table.Column<Guid>(type: "TEXT", nullable: true),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_financial_entries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_financial_entries_categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_financial_entries_payment_methods_PaymentMethodId",
                        column: x => x.PaymentMethodId,
                        principalTable: "payment_methods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "categories",
                columns: new[] { "Id", "Color", "IsActive", "Name", "SortOrder", "Type" },
                values: new object[,]
                {
                    { new Guid("a1000000-0000-0000-0000-000000000001"), "#16A34A", true, "Salário", 1, "Income" },
                    { new Guid("a1000000-0000-0000-0000-000000000002"), "#22C55E", true, "Outras receitas", 2, "Income" },
                    { new Guid("a2000000-0000-0000-0000-000000000001"), "#DC2626", true, "Moradia", 10, "Expense" },
                    { new Guid("a2000000-0000-0000-0000-000000000002"), "#EA580C", true, "Contas da casa", 20, "Expense" },
                    { new Guid("a2000000-0000-0000-0000-000000000003"), "#D97706", true, "Mercado e padaria", 30, "Expense" },
                    { new Guid("a2000000-0000-0000-0000-000000000004"), "#CA8A04", true, "Transporte", 40, "Expense" },
                    { new Guid("a2000000-0000-0000-0000-000000000005"), "#9333EA", true, "Assinaturas", 50, "Expense" },
                    { new Guid("a2000000-0000-0000-0000-000000000006"), "#7C3AED", true, "Educação", 60, "Expense" },
                    { new Guid("a2000000-0000-0000-0000-000000000007"), "#DB2777", true, "Lazer", 70, "Expense" },
                    { new Guid("a2000000-0000-0000-0000-000000000008"), "#E11D48", true, "Saúde", 80, "Expense" },
                    { new Guid("a2000000-0000-0000-0000-000000000009"), "#64748B", true, "Outros gastos", 90, "Expense" },
                    { new Guid("a3000000-0000-0000-0000-000000000001"), "#2563EB", true, "Investimentos", 100, "Investment" }
                });

            migrationBuilder.InsertData(
                table: "payment_methods",
                columns: new[] { "Id", "IsActive", "Name", "Type" },
                values: new object[,]
                {
                    { new Guid("b1000000-0000-0000-0000-000000000001"), true, "Conta corrente", "CheckingAccount" },
                    { new Guid("b1000000-0000-0000-0000-000000000002"), true, "Cartão de crédito", "CreditCard" },
                    { new Guid("b1000000-0000-0000-0000-000000000003"), true, "Pix", "Pix" },
                    { new Guid("b1000000-0000-0000-0000-000000000004"), true, "Dinheiro", "Cash" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_categories_Name_Type",
                table: "categories",
                columns: new[] { "Name", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_financial_entries_CategoryId",
                table: "financial_entries",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_financial_entries_ExpectedDate",
                table: "financial_entries",
                column: "ExpectedDate");

            migrationBuilder.CreateIndex(
                name: "IX_financial_entries_PaymentMethodId",
                table: "financial_entries",
                column: "PaymentMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_financial_entries_RecurrenceGroupId",
                table: "financial_entries",
                column: "RecurrenceGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_financial_entries_Status_ExpectedDate",
                table: "financial_entries",
                columns: new[] { "Status", "ExpectedDate" });

            migrationBuilder.CreateIndex(
                name: "IX_payment_methods_Name",
                table: "payment_methods",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "financial_entries");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "payment_methods");
        }
    }
}
