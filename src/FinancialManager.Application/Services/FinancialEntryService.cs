using FinancialManager.Application.Abstractions;
using FinancialManager.Application.Models;
using FinancialManager.Domain.Entities;
using FinancialManager.Domain.Enums;

namespace FinancialManager.Application.Services;

public sealed class FinancialEntryService(IFinancialStore store)
{
    public Task<IReadOnlyList<FinancialEntry>> ListAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        if (to < from)
        {
            throw new ArgumentException("A data final deve ser igual ou posterior à data inicial.");
        }

        return store.GetEntriesAsync(from, to, cancellationToken);
    }

    public async Task<IReadOnlyList<FinancialEntry>> SaveAsync(
        EntrySaveRequest request,
        CancellationToken cancellationToken = default)
    {
        Validate(request);

        if (request.Id is not null)
        {
            var existing = await store.GetEntryAsync(request.Id.Value, cancellationToken)
                ?? throw new InvalidOperationException("Lançamento não encontrado.");

            Apply(existing, request, request.ExpectedDate, existing.RecurrenceGroupId);
            await store.UpdateEntryAsync(existing, cancellationToken);
            return [existing];
        }

        Guid? recurrenceGroupId = request.Recurrence == RecurrenceFrequency.None ? null : Guid.NewGuid();
        var dates = BuildDates(request.ExpectedDate, request.Recurrence, request.RepeatUntil);
        var entries = dates.Select(date =>
        {
            var entry = new FinancialEntry();
            Apply(entry, request, date, recurrenceGroupId);
            return entry;
        }).ToArray();

        await store.AddEntriesAsync(entries, cancellationToken);
        return entries;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        store.DeleteEntryAsync(id, cancellationToken);

    private static void Validate(EntrySaveRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Description))
        {
            throw new ArgumentException("Informe uma descrição.");
        }

        if (request.ExpectedAmountCents <= 0)
        {
            throw new ArgumentException("O valor deve ser maior que zero.");
        }

        if (request.CategoryId == Guid.Empty)
        {
            throw new ArgumentException("Selecione uma categoria.");
        }

        if (request.Status == EntryStatus.Completed && request.ActualDate is null)
        {
            throw new ArgumentException("Informe a data efetiva para um lançamento realizado.");
        }

        if (request.BudgetDestinationMonth is not null && request.Type != EntryType.Income)
        {
            throw new ArgumentException("Somente receitas podem ser destinadas ao orçamento de outro mês.");
        }

        if (request.BudgetDestinationMonth is not null && request.Recurrence != RecurrenceFrequency.None)
        {
            throw new ArgumentException("Uma receita destinada a outro mês não pode ser criada como recorrente.");
        }

        if (request.Recurrence != RecurrenceFrequency.None && request.RepeatUntil is null)
        {
            throw new ArgumentException("Informe até quando o lançamento deve se repetir.");
        }

        if (request.RepeatUntil < request.ExpectedDate)
        {
            throw new ArgumentException("A data final da repetição não pode ser anterior à primeira data.");
        }
    }

    private static IReadOnlyList<DateOnly> BuildDates(
        DateOnly start,
        RecurrenceFrequency recurrence,
        DateOnly? repeatUntil)
    {
        if (recurrence == RecurrenceFrequency.None)
        {
            return [start];
        }

        var end = repeatUntil!.Value;
        var dates = new List<DateOnly>();

        for (var occurrence = 0; occurrence < 260; occurrence++)
        {
            var current = recurrence switch
            {
                RecurrenceFrequency.Weekly => start.AddDays(checked(occurrence * 7)),
                RecurrenceFrequency.Monthly => start.AddMonths(occurrence),
                RecurrenceFrequency.Yearly => start.AddYears(occurrence),
                _ => throw new ArgumentOutOfRangeException(nameof(recurrence))
            };

            if (current > end)
            {
                break;
            }

            dates.Add(current);
        }

        return dates;
    }

    private static void Apply(
        FinancialEntry entry,
        EntrySaveRequest request,
        DateOnly expectedDate,
        Guid? recurrenceGroupId)
    {
        entry.Description = request.Description.Trim();
        entry.Type = request.Type;
        entry.Status = request.Status;
        entry.ExpectedAmountCents = request.ExpectedAmountCents;
        entry.ActualAmountCents = request.ActualAmountCents;
        entry.ExpectedDate = expectedDate;
        entry.ActualDate = request.ActualDate;
        var destinationMonth = request.BudgetDestinationMonth is null
            ? (DateOnly?)null
            : new DateOnly(request.BudgetDestinationMonth.Value.Year, request.BudgetDestinationMonth.Value.Month, 1);
        var entryMonth = new DateOnly(expectedDate.Year, expectedDate.Month, 1);
        entry.BudgetDestinationMonth = destinationMonth == entryMonth ? null : destinationMonth;
        entry.CategoryId = request.CategoryId;
        entry.PaymentMethodId = request.PaymentMethodId;
        entry.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        entry.RecurrenceGroupId = recurrenceGroupId;
        entry.UpdatedAtUtc = DateTime.UtcNow;
    }
}
