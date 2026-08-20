using FinancialManager.Domain.Entities;

namespace FinancialManager.Application.Models;

public sealed record CategoryBudgetSummary(
    Category Category,
    long SpentCents,
    long CommittedCents,
    long? LimitCents,
    long? RemainingCents);
