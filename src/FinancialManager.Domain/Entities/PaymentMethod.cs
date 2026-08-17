using FinancialManager.Domain.Enums;

namespace FinancialManager.Domain.Entities;

public sealed class PaymentMethod
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public PaymentMethodType Type { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<FinancialEntry> Entries { get; set; } = new List<FinancialEntry>();

    public override string ToString() => Name;
}
