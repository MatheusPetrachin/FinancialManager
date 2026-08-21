using FinancialManager.Domain.Enums;

namespace FinancialManager.Domain.Entities;

public sealed class FinancialPlan
{
    public static readonly Guid DefaultId = Guid.Parse("c1000000-0000-0000-0000-000000000001");

    public Guid Id { get; set; } = DefaultId;
    public AppMode Mode { get; set; } = AppMode.Transition;
    public long MonthlyBudgetCents { get; set; } = 250_000;
    // Mantido no schema por compatibilidade; autonomia usa o saldo disponível calculado.
    public long ReserveBalanceCents { get; set; }
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
