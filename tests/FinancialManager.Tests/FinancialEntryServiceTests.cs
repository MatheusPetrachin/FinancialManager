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
            Guid.NewGuid(),
            null,
            null,
            RecurrenceFrequency.None,
            null);

        var exception = await Assert.ThrowsAsync<ArgumentException>(() => service.SaveAsync(request));

        Assert.Contains("data efetiva", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    private sealed class InMemoryFinancialStore : IFinancialStore
    {
        private readonly List<FinancialEntry> _entries = [];

        public Task<IReadOnlyList<FinancialEntry>> GetEntriesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<FinancialEntry>>(_entries.Where(entry => entry.ExpectedDate >= from && entry.ExpectedDate <= to).ToArray());

        public Task<FinancialEntry?> GetEntryAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_entries.FirstOrDefault(entry => entry.Id == id));

        public Task AddEntriesAsync(IEnumerable<FinancialEntry> entries, CancellationToken cancellationToken = default)
        {
            _entries.AddRange(entries);
            return Task.CompletedTask;
        }

        public Task UpdateEntryAsync(FinancialEntry entry, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task DeleteEntryAsync(Guid id, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<IReadOnlyList<Category>> GetCategoriesAsync(bool activeOnly = true, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<Category>>([]);
        public Task SaveCategoryAsync(Category category, CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task<IReadOnlyList<PaymentMethod>> GetPaymentMethodsAsync(bool activeOnly = true, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<PaymentMethod>>([]);
        public Task SavePaymentMethodAsync(PaymentMethod paymentMethod, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
