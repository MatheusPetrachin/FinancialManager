using FinancialManager.Application.Services;
using FinancialManager.Domain.Entities;
using FinancialManager.Domain.Enums;

namespace FinancialManager.Tests;

public sealed class DashboardServiceTests
{
    [Fact]
    public void CalculatesTheExampleSeparatingExpensesFromInvestments()
    {
        var entries = new[]
        {
            Entry(1, EntryType.Income, 449427),
            Entry(1, EntryType.Investment, 44942),
            Entry(1, EntryType.Expense, 65000),
            Entry(1, EntryType.Expense, 12000),
            Entry(1, EntryType.Expense, 320000),
            Entry(15, EntryType.Income, 248648),
            Entry(15, EntryType.Investment, 24864),
            Entry(15, EntryType.Expense, 117205),
            Entry(15, EntryType.Expense, 35000),
            Entry(15, EntryType.Expense, 101690)
        };

        var summary = DashboardService.Build(
            entries,
            new DateOnly(2026, 8, 1),
            new DateOnly(2026, 8, 31),
            new DateOnly(2026, 8, 1));

        Assert.Equal(698075, summary.IncomeCents);
        Assert.Equal(650895, summary.ExpenseCents);
        Assert.Equal(69806, summary.InvestmentCents);
        Assert.Equal(47180, summary.OperatingResultCents);
        Assert.Equal(-22626, summary.CashBalanceCents);
        Assert.Equal(7485, summary.DailyPoints[0].CumulativeBalanceCents);
        Assert.Equal(-22626, summary.DailyPoints[14].CumulativeBalanceCents);
    }

    [Fact]
    public void IgnoresCancelledEntries()
    {
        var cancelled = Entry(5, EntryType.Expense, 99900);
        cancelled.Status = EntryStatus.Cancelled;

        var summary = DashboardService.Build(
            [cancelled],
            new DateOnly(2026, 8, 1),
            new DateOnly(2026, 8, 31),
            new DateOnly(2026, 8, 1));

        Assert.Equal(0, summary.ExpenseCents);
        Assert.Equal(0, summary.CashBalanceCents);
    }

    private static FinancialEntry Entry(int day, EntryType type, long cents) =>
        new()
        {
            Description = "Teste",
            Type = type,
            Status = EntryStatus.Planned,
            ExpectedAmountCents = cents,
            ExpectedDate = new DateOnly(2026, 8, day),
            CategoryId = Guid.NewGuid()
        };
}
