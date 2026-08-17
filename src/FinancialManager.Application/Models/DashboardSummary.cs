using FinancialManager.Domain.Entities;

namespace FinancialManager.Application.Models;

public sealed record DashboardSummary(
    DateOnly From,
    DateOnly To,
    long IncomeCents,
    long ExpenseCents,
    long InvestmentCents,
    long OperatingResultCents,
    long CashBalanceCents,
    long CompletedBalanceCents,
    long PlannedBalanceCents,
    IReadOnlyList<DailyCashFlowPoint> DailyPoints,
    IReadOnlyList<FinancialEntry> UpcomingEntries)
{
    public static DashboardSummary Empty(DateOnly from, DateOnly to) =>
        new(from, to, 0, 0, 0, 0, 0, 0, 0, [], []);
}
