using FinancialManager.Application.Models;
using FinancialManager.Domain.Entities;
using FinancialManager.Domain.ValueObjects;

namespace FinancialManager.Desktop.Models;

public sealed class CategoryBudgetListItem(CategoryBudgetSummary summary)
{
    public CategoryBudgetSummary Summary { get; } = summary;
    public Category Category => Summary.Category;
    public string Name => Category.Name;
    public string LimitText => Summary.LimitCents is null ? "Sem limite" : Currency(Summary.LimitCents.Value);
    public string SpentText => Currency(Summary.SpentCents);
    public string CommittedText => Currency(Summary.CommittedCents);
    public string RemainingText => Summary.RemainingCents is null ? "—" : Currency(Summary.RemainingCents.Value);

    private static string Currency(long cents) => new Money(cents).ToCurrency();
}
