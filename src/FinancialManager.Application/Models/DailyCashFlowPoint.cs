namespace FinancialManager.Application.Models;

public sealed record DailyCashFlowPoint(
    DateOnly Date,
    long IncomeCents,
    long OutflowCents,
    long CumulativeBalanceCents);
