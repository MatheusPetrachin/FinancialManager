using FinancialManager.Application.Abstractions;
using FinancialManager.Application.Models;
using FinancialManager.Domain.Entities;
using FinancialManager.Domain.Enums;

namespace FinancialManager.Application.Services;

public sealed class DashboardService(IFinancialStore store)
{
    public async Task<DashboardSummary> GetAsync(
        DateOnly from,
        DateOnly to,
        DateOnly today,
        CancellationToken cancellationToken = default)
    {
        var entries = await store.GetEntriesAsync(from, to, cancellationToken);
        return Build(entries, from, to, today);
    }

    public static DashboardSummary Build(
        IEnumerable<FinancialEntry> source,
        DateOnly from,
        DateOnly to,
        DateOnly today)
    {
        var entries = source
            .Where(entry => entry.Status != EntryStatus.Cancelled && entry.ExpectedDate >= from && entry.ExpectedDate <= to)
            .OrderBy(entry => entry.ExpectedDate)
            .ToArray();

        var income = Sum(entries, EntryType.Income);
        var expenses = Sum(entries, EntryType.Expense);
        var investments = Sum(entries, EntryType.Investment);
        var operatingResult = income - expenses;
        var cashBalance = operatingResult - investments;
        var completedBalance = entries.Where(entry => entry.Status == EntryStatus.Completed).Sum(entry => entry.SignedAmountCents);
        var plannedBalance = entries.Where(entry => entry.Status == EntryStatus.Planned).Sum(entry => entry.SignedAmountCents);

        var byDate = entries.GroupBy(entry => entry.ExpectedDate).ToDictionary(group => group.Key, group => group.ToArray());
        var points = new List<DailyCashFlowPoint>();
        long cumulative = 0;

        for (var date = from; date <= to; date = date.AddDays(1))
        {
            byDate.TryGetValue(date, out var dailyEntries);
            dailyEntries ??= [];
            var dailyIncome = Sum(dailyEntries, EntryType.Income);
            var dailyOutflow = Sum(dailyEntries, EntryType.Expense) + Sum(dailyEntries, EntryType.Investment);
            cumulative += dailyIncome - dailyOutflow;
            points.Add(new DailyCashFlowPoint(date, dailyIncome, dailyOutflow, cumulative));
        }

        var upcoming = entries
            .Where(entry => entry.Status == EntryStatus.Planned && entry.ExpectedDate >= today)
            .Take(8)
            .ToArray();

        return new DashboardSummary(
            from,
            to,
            income,
            expenses,
            investments,
            operatingResult,
            cashBalance,
            completedBalance,
            plannedBalance,
            points,
            upcoming);
    }

    private static long Sum(IEnumerable<FinancialEntry> entries, EntryType type) =>
        entries.Where(entry => entry.Type == type).Sum(entry => entry.EffectiveAmountCents);
}
