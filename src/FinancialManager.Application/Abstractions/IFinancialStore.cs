using FinancialManager.Domain.Entities;

namespace FinancialManager.Application.Abstractions;

public interface IFinancialStore
{
    Task<IReadOnlyList<FinancialEntry>> GetEntriesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FinancialEntry>> GetEntriesAffectingBudgetMonthAsync(DateOnly monthStart, DateOnly monthEnd, CancellationToken cancellationToken = default);
    Task<FinancialEntry?> GetEntryAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddEntriesAsync(IEnumerable<FinancialEntry> entries, CancellationToken cancellationToken = default);
    Task UpdateEntryAsync(FinancialEntry entry, CancellationToken cancellationToken = default);
    Task DeleteEntryAsync(Guid id, CancellationToken cancellationToken = default);
    Task DeleteRecurrenceAsync(Guid recurrenceGroupId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Category>> GetCategoriesAsync(bool activeOnly = true, CancellationToken cancellationToken = default);
    Task SaveCategoryAsync(Category category, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PaymentMethod>> GetPaymentMethodsAsync(bool activeOnly = true, CancellationToken cancellationToken = default);
    Task SavePaymentMethodAsync(PaymentMethod paymentMethod, CancellationToken cancellationToken = default);

    Task<FinancialPlan> GetFinancialPlanAsync(CancellationToken cancellationToken = default);
    Task SaveFinancialPlanAsync(FinancialPlan plan, CancellationToken cancellationToken = default);
}
