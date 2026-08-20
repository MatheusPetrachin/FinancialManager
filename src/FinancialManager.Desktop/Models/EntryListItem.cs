using FinancialManager.Domain.Entities;
using FinancialManager.Domain.Enums;
using FinancialManager.Domain.ValueObjects;

namespace FinancialManager.Desktop.Models;

public sealed class EntryListItem
{
    public EntryListItem(FinancialEntry entry)
    {
        Entry = entry;
    }

    public FinancialEntry Entry { get; }
    public string DateText => Entry.ExpectedDate.ToString("dd/MM/yyyy");
    public string Description => Entry.Description;
    public string TypeText => DisplayText.For(Entry.Type);
    public string StatusText => DisplayText.For(Entry.Status);
    public string CategoryName => Entry.Category?.Name ?? "—";
    public string PaymentMethodName => Entry.PaymentMethod?.Name ?? "—";
    public string BudgetDestinationText => Entry.BudgetDestinationMonth?.ToString("MM/yyyy") ?? "—";
    public string AmountText => new Money(Entry.EffectiveAmountCents).ToCurrency();
    public string SignedAmountText => Entry.Type == EntryType.Income ? $"+ {AmountText}" : $"- {AmountText}";
    public string SearchText => $"{Description} {TypeText} {StatusText} {CategoryName} {PaymentMethodName} {BudgetDestinationText}";
}
