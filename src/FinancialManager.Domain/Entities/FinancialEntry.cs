using FinancialManager.Domain.Enums;

namespace FinancialManager.Domain.Entities;

public sealed class FinancialEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Description { get; set; } = string.Empty;
    public EntryType Type { get; set; }
    public EntryStatus Status { get; set; } = EntryStatus.Planned;
    public long ExpectedAmountCents { get; set; }
    public long? ActualAmountCents { get; set; }
    public DateOnly ExpectedDate { get; set; }
    public DateOnly? ActualDate { get; set; }
    public DateOnly? BudgetDestinationMonth { get; set; }
    public Guid CategoryId { get; set; }
    public Category? Category { get; set; }
    public Guid? PaymentMethodId { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public string? Notes { get; set; }
    public Guid? RecurrenceGroupId { get; set; }
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;

    public long EffectiveAmountCents => ActualAmountCents ?? ExpectedAmountCents;

    public long SignedAmountCents => Type == EntryType.Income
        ? EffectiveAmountCents
        : -EffectiveAmountCents;
}
