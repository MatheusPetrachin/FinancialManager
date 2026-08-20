using FinancialManager.Domain.Enums;

namespace FinancialManager.Application.Models;

public sealed record EntrySaveRequest(
    Guid? Id,
    string Description,
    EntryType Type,
    EntryStatus Status,
    long ExpectedAmountCents,
    long? ActualAmountCents,
    DateOnly ExpectedDate,
    DateOnly? ActualDate,
    DateOnly? BudgetDestinationMonth,
    Guid CategoryId,
    Guid? PaymentMethodId,
    string? Notes,
    RecurrenceFrequency Recurrence,
    DateOnly? RepeatUntil);
