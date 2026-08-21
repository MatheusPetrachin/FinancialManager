using FinancialManager.Application.Services;
using FinancialManager.Domain.Entities;
using FinancialManager.Domain.Enums;

namespace FinancialManager.Tests;

public sealed class FinancialPlanningServiceTests
{
    private static readonly Guid ExpenseCategoryId = Guid.Parse("d1000000-0000-0000-0000-000000000001");
    private static readonly Guid IncomeCategoryId = Guid.Parse("d1000000-0000-0000-0000-000000000002");

    [Fact]
    public void IncomeAllocatedToNextMonthIsExcludedNowAndIncludedAtDestination()
    {
        var income = Entry(new DateOnly(2026, 9, 15), EntryType.Income, 251_865, IncomeCategoryId);
        income.BudgetDestinationMonth = new DateOnly(2026, 10, 1);
        var plan = new FinancialPlan { MonthlyBudgetCents = 250_000, ReserveBalanceCents = 1_000_000 };

        var september = FinancialPlanningService.Build([income], Categories(), plan, new DateOnly(2026, 9, 1));
        var october = FinancialPlanningService.Build([income], Categories(), plan, new DateOnly(2026, 10, 1));

        Assert.Equal(0, september.UsableIncomeCents);
        Assert.Equal(251_865, september.AllocatedToOtherMonthsCents);
        Assert.Equal(251_865, october.UsableIncomeCents);
        Assert.Equal(251_865, october.AllocatedFromOtherMonthsCents);
    }

    [Fact]
    public void CalculatesBudgetProgressAndRunway()
    {
        var completed = Entry(new DateOnly(2026, 8, 5), EntryType.Expense, 60_000, ExpenseCategoryId);
        completed.Status = EntryStatus.Completed;
        var planned = Entry(new DateOnly(2026, 8, 20), EntryType.Expense, 40_000, ExpenseCategoryId);
        var income = Entry(new DateOnly(2026, 8, 1), EntryType.Income, 1_225_000, IncomeCategoryId);
        var plan = new FinancialPlan { MonthlyBudgetCents = 250_000, ReserveBalanceCents = 9_999_999 };

        var summary = FinancialPlanningService.Build(
            [income, completed, planned],
            Categories(120_000),
            plan,
            new DateOnly(2026, 8, 1));

        Assert.Equal(60_000, summary.SpentCents);
        Assert.Equal(100_000, summary.CommittedCents);
        Assert.Equal(150_000, summary.BudgetRemainingCents);
        Assert.Equal(4.5m, summary.MonthsOfRunway);
        Assert.Equal(60_000, summary.Categories.Single().RemainingCents);
    }

    [Fact]
    public void InvestmentsReduceProjectedFundsButNotExpenseBudget()
    {
        var income = Entry(new DateOnly(2026, 8, 1), EntryType.Income, 300_000, IncomeCategoryId);
        var expense = Entry(new DateOnly(2026, 8, 5), EntryType.Expense, 100_000, ExpenseCategoryId);
        var investment = Entry(new DateOnly(2026, 8, 10), EntryType.Investment, 50_000, Guid.NewGuid());

        var summary = FinancialPlanningService.Build(
            [income, expense, investment],
            Categories(),
            new FinancialPlan(),
            new DateOnly(2026, 8, 1));

        Assert.Equal(100_000, summary.CommittedCents);
        Assert.Equal(150_000, summary.ProjectedOutflowCents);
        Assert.Equal(150_000, summary.AvailableBalanceCents);
        Assert.Equal(0.6m, summary.MonthsOfRunway);
    }

    private static FinancialEntry Entry(DateOnly date, EntryType type, long cents, Guid categoryId) =>
        new()
        {
            Description = "Teste",
            Type = type,
            Status = EntryStatus.Planned,
            ExpectedAmountCents = cents,
            ExpectedDate = date,
            CategoryId = categoryId
        };

    private static Category[] Categories(long? limitCents = null) =>
    [
        new Category
        {
            Id = ExpenseCategoryId,
            Name = "Moradia",
            Type = EntryType.Expense,
            MonthlyLimitCents = limitCents
        },
        new Category
        {
            Id = IncomeCategoryId,
            Name = "Receita",
            Type = EntryType.Income
        }
    ];
}
