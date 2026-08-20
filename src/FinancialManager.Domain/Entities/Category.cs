using FinancialManager.Domain.Enums;

namespace FinancialManager.Domain.Entities;

public sealed class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public EntryType Type { get; set; }
    public string Color { get; set; } = "#64748B";
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public long? MonthlyLimitCents { get; set; }

    public ICollection<FinancialEntry> Entries { get; set; } = new List<FinancialEntry>();

    public override string ToString() => Name;
}
