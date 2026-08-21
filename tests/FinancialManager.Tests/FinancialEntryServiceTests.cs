using FinancialManager.Application.Abstractions;
using FinancialManager.Application.Models;
using FinancialManager.Application.Services;
using FinancialManager.Domain.Entities;
using FinancialManager.Domain.Enums;

namespace FinancialManager.Tests;

public sealed class FinancialEntryServiceTests
{
    [Fact]
    public async Task MonthlyRecurrenceKeepsTheOriginalDayWheneverPossible()
    {
        var store = new InMemoryFinancialStore();
        var service = new FinancialEntryService(store);
        var request = new EntrySaveRequest(
            null,
            "Aluguel",
            EntryType.Expense,
            EntryStatus.Planned,
            150000,
            null,
            new DateOnly(2026, 1, 31),
            null,
            null,
            Guid.NewGuid(),
            null,
            null,
            RecurrenceFrequency.Monthly,
            new DateOnly(2026, 4, 30));

        var result = await service.SaveAsync(request);

        Assert.Equal(
            [new DateOnly(2026, 1, 31), new DateOnly(2026, 2, 28), new DateOnly(2026, 3, 31), new DateOnly(2026, 4, 30)],
            result.Select(entry => entry.ExpectedDate));
        Assert.Single(result.Select(entry => entry.RecurrenceGroupId).Distinct());
    }

    [Fact]
    public async Task RejectsCompletedEntryWithoutActualDate()
    {
        var service = new FinancialEntryService(new InMemoryFinancialStore());
        var request = new EntrySaveRequest(
            null,
            "Recebimento",
            EntryType.Income,
            EntryStatus.Completed,
            10000,
            null,
            new DateOnly(2026, 8, 1),
            null,
            null,
            Guid.NewGuid(),
            null,
            null,
            RecurrenceFrequency.None,
            null);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.SaveAsync(request));

        Assert.Contains("data efetiva", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task IncomeDestinationIsNormalizedToFirstDayOfMonth()
    {
        var service = new FinancialEntryService(new InMemoryFinancialStore());
        var request = new EntrySaveRequest(
            null,
            "Seguro-desemprego",
            EntryType.Income,
            EntryStatus.Completed,
            251_865,
            null,
            new DateOnly(2026, 9, 15),
            new DateOnly(2026, 9, 15),
            new DateOnly(2026, 10, 23),
            Guid.NewGuid(),
            null,
            null,
            RecurrenceFrequency.None,
            null);

        var result = await service.SaveAsync(request);

        Assert.Equal(new DateOnly(2026, 10, 1), Assert.Single(result).BudgetDestinationMonth);
    }

    [Fact]
    public async Task RejectsBudgetDestinationForExpense()
    {
        var service = new FinancialEntryService(new InMemoryFinancialStore());
        var request = new EntrySaveRequest(
            null,
            "Conta de energia",
            EntryType.Expense,
            EntryStatus.Planned,
            35_000,
            null,
            new DateOnly(2026, 9, 10),
            null,
            new DateOnly(2026, 10, 1),
            Guid.NewGuid(),
            null,
            null,
            RecurrenceFrequency.None,
            null);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.SaveAsync(request));

        Assert.Contains("Somente receitas", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task DeletesEveryEntryInARecurrence()
    {
        var store = new InMemoryFinancialStore();
        var service = new FinancialEntryService(store);
        var request = new EntrySaveRequest(
            null,
            "Internet",
            EntryType.Expense,
            EntryStatus.Planned,
            12_000,
            null,
            new DateOnly(2026, 9, 10),
            null,
            null,
            Guid.NewGuid(),
            null,
            null,
            RecurrenceFrequency.Monthly,
            new DateOnly(2026, 11, 10));

        var created = await service.SaveAsync(request);
        var recurrenceGroupId = Assert.Single(created.Select(entry => entry.RecurrenceGroupId).Distinct());

        await service.DeleteRecurrenceAsync(recurrenceGroupId!.Value);

        Assert.Empty(store.Entries);
    }

    [Fact]
    public async Task RecurringIncomeMovesDestinationCompetenceWithEachOccurrence()
    {
        var service = new FinancialEntryService(new InMemoryFinancialStore());
        var request = new EntrySaveRequest(
            null,
            "Recebimento mensal",
            EntryType.Income,
            EntryStatus.Planned,
            250_000,
            null,
            new DateOnly(2026, 10, 5),
            null,
            new DateOnly(2026, 11, 1),
            Guid.NewGuid(),
            null,
            null,
            RecurrenceFrequency.Monthly,
            new DateOnly(2026, 12, 5));

        var result = await service.SaveAsync(request);

        Assert.Equal(
            [new DateOnly(2026, 11, 1), new DateOnly(2026, 12, 1), new DateOnly(2027, 1, 1)],
            result.Select(entry => entry.BudgetDestinationMonth));
    }

    private sealed class InMemoryFinancialStore : IFinancialStore
    {
        private readonly List<FinancialEntry> _entries = [];
        private FinancialPlan _plan = new();

        public IReadOnlyList<FinancialEntry> Entries => _entries;

        public Task<IReadOnlyList<FinancialEntry>> GetEntriesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<FinancialEntry>>(_entries.Where(entry => entry.ExpectedDate >= from && entry.ExpectedDate <= to).ToArray());

        public Task<FinancialEntry?> GetEntryAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_entries.FirstOrDefault(entry => entry.Id == id));

        public Task<IReadOnlyList<FinancialEntry>> GetEntriesAffectingBudgetMonthAsync(DateOnly monthStart, DateOnly monthEnd, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<FinancialEntry>>(_entries.Where(entry =>
                (entry.ExpectedDate >= monthStart && entry.ExpectedDate <= monthEnd) ||
                entry.BudgetDestinationMonth == monthStart).ToArray());

        public Task AddEntriesAsync(IEnumerable<FinancialEntry> entries, CancellationToken cancellationToken = default)
        {
            _entries.AddRange(entries);
            return Task.CompletedTask;
        }

        public Task UpdateEntryAsync(FinancialEntry entry, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task DeleteEntryAsync(Guid id, CancellationToken cancellationToken = default)
        {
            _entries.RemoveAll(entry => entry.Id == id);
            return Task.CompletedTask;
        }
        public Task DeleteRecurrenceAsync(Guid recurrenceGroupId, CancellationToken cancellationToken = default)
        {
            _entries.RemoveAll(entry => entry.RecurrenceGroupId == recurrenceGroupId);
            return Task.CompletedTask;
        }
        public Task<IReadOnlyList<Category>> GetCategoriesAsync(bool activeOnly = true, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<Category>>([]);
        public Task SaveCategoryAsync(Category category, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<IReadOnlyList<PaymentMethod>> GetPaymentMethodsAsync(bool activeOnly = true, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<PaymentMethod>>([]);
        public Task SavePaymentMethodAsync(PaymentMethod paymentMethod, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<FinancialPlan> GetFinancialPlanAsync(CancellationToken cancellationToken = default) => Task.FromResult(_plan);

        public Task SaveFinancialPlanAsync(FinancialPlan plan, CancellationToken cancellationToken = default)
        {
            _plan = plan;
            return Task.CompletedTask;
        }
    }
}
