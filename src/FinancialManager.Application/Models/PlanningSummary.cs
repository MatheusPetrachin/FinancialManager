using FinancialManager.Domain.Entities;

namespace FinancialManager.Application.Models;

public sealed record PlanningSummary(
    DateOnly MonthStart,
    DateOnly MonthEnd,
    FinancialPlan Plan,
    long SpentCents,
    long CommittedCents,
    long UsableIncomeCents,
    long ProjectedOutflowCents,
    long ProjectedAvailableCents,
    long AllocatedToOtherMonthsCents,
    long AllocatedFromOtherMonthsCents,
    long BudgetRemainingCents,
    decimal? MonthsOfRunway,
    IReadOnlyList<CategoryBudgetSummary> Categories);
