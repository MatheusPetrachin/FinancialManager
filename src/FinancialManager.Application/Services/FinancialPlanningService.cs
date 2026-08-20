using FinancialManager.Application.Abstractions;
using FinancialManager.Application.Models;
using FinancialManager.Domain.Entities;
using FinancialManager.Domain.Enums;

namespace FinancialManager.Application.Services;

public sealed class FinancialPlanningService(IFinancialStore store)
{
    public async Task<PlanningSummary> GetAsync(
        DateOnly month,
        CancellationToken cancellationToken = default)
    {
        var monthStart = new DateOnly(month.Year, month.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);

        var planTask = store.GetFinancialPlanAsync(cancellationToken);
        var entriesTask = store.GetEntriesAffectingBudgetMonthAsync(monthStart, monthEnd, cancellationToken);
        var categoriesTask = store.GetCategoriesAsync(false, cancellationToken);
        await Task.WhenAll(planTask, entriesTask, categoriesTask);

        return Build(
            await entriesTask,
            await categoriesTask,
            await planTask,
            monthStart);
    }

    public async Task SavePlanAsync(
        AppMode mode,
        long monthlyBudgetCents,
        long reserveBalanceCents,
        CancellationToken cancellationToken = default)
    {
        if (monthlyBudgetCents < 0)
        {
            throw new ArgumentException("O orçamento mensal não pode ser negativo.");
        }

        if (reserveBalanceCents < 0)
        {
            throw new ArgumentException("A reserva não pode ser negativa.");
        }

        var plan = await store.GetFinancialPlanAsync(cancellationToken);
        plan.Mode = mode;
        plan.MonthlyBudgetCents = monthlyBudgetCents;
        plan.ReserveBalanceCents = reserveBalanceCents;
        await store.SaveFinancialPlanAsync(plan, cancellationToken);
    }

    public async Task SaveCategoryLimitAsync(
        Guid categoryId,
        long? limitCents,
        CancellationToken cancellationToken = default)
    {
        if (limitCents < 0)
        {
            throw new ArgumentException("O limite da categoria não pode ser negativo.");
        }

        var categories = await store.GetCategoriesAsync(false, cancellationToken);
        var category = categories.FirstOrDefault(item => item.Id == categoryId)
            ?? throw new InvalidOperationException("Categoria não encontrada.");

        if (category.Type != EntryType.Expense)
        {
            throw new ArgumentException("Somente categorias de despesa possuem limite mensal.");
        }

        category.MonthlyLimitCents = limitCents;
        await store.SaveCategoryAsync(category, cancellationToken);
    }

    public static PlanningSummary Build(
        IEnumerable<FinancialEntry> source,
        IEnumerable<Category> categorySource,
        FinancialPlan plan,
        DateOnly month)
    {
        var monthStart = new DateOnly(month.Year, month.Month, 1);
        var monthEnd = monthStart.AddMonths(1).AddDays(-1);
        var entries = source
            .Where(entry => entry.Status != EntryStatus.Cancelled)
            .ToArray();
        var entriesInMonth = entries
            .Where(entry => entry.ExpectedDate >= monthStart && entry.ExpectedDate <= monthEnd)
            .ToArray();

        var usableIncome = entries
            .Where(entry => entry.Type == EntryType.Income)
            .Where(entry =>
                entry.BudgetDestinationMonth == monthStart ||
                (entry.ExpectedDate >= monthStart &&
                 entry.ExpectedDate <= monthEnd &&
                 entry.BudgetDestinationMonth is null))
            .Sum(entry => entry.EffectiveAmountCents);

        var allocatedToOtherMonths = entriesInMonth
            .Where(entry => entry.Type == EntryType.Income &&
                            entry.BudgetDestinationMonth is not null &&
                            entry.BudgetDestinationMonth != monthStart)
            .Sum(entry => entry.EffectiveAmountCents);

        var allocatedFromOtherMonths = entries
            .Where(entry => entry.Type == EntryType.Income &&
                            entry.BudgetDestinationMonth == monthStart &&
                            (entry.ExpectedDate < monthStart || entry.ExpectedDate > monthEnd))
            .Sum(entry => entry.EffectiveAmountCents);

        var expenses = entriesInMonth.Where(entry => entry.Type == EntryType.Expense).ToArray();
        var investments = entriesInMonth.Where(entry => entry.Type == EntryType.Investment).ToArray();
        var spent = expenses
            .Where(entry => entry.Status == EntryStatus.Completed)
            .Sum(entry => entry.EffectiveAmountCents);
        var committed = expenses.Sum(entry => entry.EffectiveAmountCents);
        var projectedOutflow = committed + investments.Sum(entry => entry.EffectiveAmountCents);
        decimal? runway = plan.MonthlyBudgetCents == 0
            ? null
            : decimal.Round((decimal)plan.ReserveBalanceCents / plan.MonthlyBudgetCents, 1);

        var expenseCategories = categorySource
            .Where(category => category.Type == EntryType.Expense)
            .OrderBy(category => category.SortOrder)
            .ThenBy(category => category.Name)
            .Select(category =>
            {
                var categoryEntries = expenses.Where(entry => entry.CategoryId == category.Id).ToArray();
                var categorySpent = categoryEntries
                    .Where(entry => entry.Status == EntryStatus.Completed)
                    .Sum(entry => entry.EffectiveAmountCents);
                var categoryCommitted = categoryEntries.Sum(entry => entry.EffectiveAmountCents);
                return new CategoryBudgetSummary(
                    category,
                    categorySpent,
                    categoryCommitted,
                    category.MonthlyLimitCents,
                    category.MonthlyLimitCents - categorySpent);
            })
            .ToArray();

        return new PlanningSummary(
            monthStart,
            monthEnd,
            plan,
            spent,
            committed,
            usableIncome,
            projectedOutflow,
            usableIncome - projectedOutflow,
            allocatedToOtherMonths,
            allocatedFromOtherMonths,
            plan.MonthlyBudgetCents - spent,
            runway,
            expenseCategories);
    }
}
