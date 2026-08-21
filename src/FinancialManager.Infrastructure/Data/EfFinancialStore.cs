using FinancialManager.Application.Abstractions;
using FinancialManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinancialManager.Infrastructure.Data;

public sealed class EfFinancialStore(IDbContextFactory<FinancialManagerDbContext> contextFactory)
    : IFinancialStore
{
    public async Task<IReadOnlyList<FinancialEntry>> GetEntriesAsync(
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.FinancialEntries
            .AsNoTracking()
            .Include(entry => entry.Category)
            .Include(entry => entry.PaymentMethod)
            .Where(entry => entry.ExpectedDate >= from && entry.ExpectedDate <= to)
            .OrderBy(entry => entry.ExpectedDate)
            .ThenBy(entry => entry.Description)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<FinancialEntry>> GetEntriesAffectingBudgetMonthAsync(
        DateOnly monthStart,
        DateOnly monthEnd,
        CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.FinancialEntries
            .AsNoTracking()
            .Include(entry => entry.Category)
            .Include(entry => entry.PaymentMethod)
            .Where(entry =>
                (entry.ExpectedDate >= monthStart && entry.ExpectedDate <= monthEnd) ||
                entry.BudgetDestinationMonth == monthStart)
            .OrderBy(entry => entry.ExpectedDate)
            .ThenBy(entry => entry.Description)
            .ToListAsync(cancellationToken);
    }

    public async Task<FinancialEntry?> GetEntryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.FinancialEntries.FirstOrDefaultAsync(entry => entry.Id == id, cancellationToken);
    }

    public async Task AddEntriesAsync(IEnumerable<FinancialEntry> entries, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        context.FinancialEntries.AddRange(entries);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateEntryAsync(FinancialEntry entry, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        context.FinancialEntries.Update(entry);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteEntryAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var entry = await context.FinancialEntries.FindAsync([id], cancellationToken);
        if (entry is null)
        {
            return;
        }

        context.FinancialEntries.Remove(entry);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteRecurrenceAsync(Guid recurrenceGroupId, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        await context.FinancialEntries
            .Where(entry => entry.RecurrenceGroupId == recurrenceGroupId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Category>> GetCategoriesAsync(
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var query = context.Categories.AsNoTracking();
        if (activeOnly)
        {
            query = query.Where(category => category.IsActive);
        }

        return await query.OrderBy(category => category.SortOrder).ThenBy(category => category.Name).ToListAsync(cancellationToken);
    }

    public async Task SaveCategoryAsync(Category category, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var exists = await context.Categories.AnyAsync(item => item.Id == category.Id, cancellationToken);
        if (exists)
        {
            context.Categories.Update(category);
        }
        else
        {
            context.Categories.Add(category);
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PaymentMethod>> GetPaymentMethodsAsync(
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var query = context.PaymentMethods.AsNoTracking();
        if (activeOnly)
        {
            query = query.Where(method => method.IsActive);
        }

        return await query.OrderBy(method => method.Name).ToListAsync(cancellationToken);
    }

    public async Task SavePaymentMethodAsync(PaymentMethod paymentMethod, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var exists = await context.PaymentMethods.AnyAsync(item => item.Id == paymentMethod.Id, cancellationToken);
        if (exists)
        {
            context.PaymentMethods.Update(paymentMethod);
        }
        else
        {
            context.PaymentMethods.Add(paymentMethod);
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<FinancialPlan> GetFinancialPlanAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        return await context.FinancialPlans
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == FinancialPlan.DefaultId, cancellationToken)
            ?? new FinancialPlan();
    }

    public async Task SaveFinancialPlanAsync(FinancialPlan plan, CancellationToken cancellationToken = default)
    {
        plan.Id = FinancialPlan.DefaultId;
        plan.UpdatedAtUtc = DateTime.UtcNow;

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        var exists = await context.FinancialPlans.AnyAsync(item => item.Id == plan.Id, cancellationToken);
        if (exists)
        {
            context.FinancialPlans.Update(plan);
        }
        else
        {
            context.FinancialPlans.Add(plan);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
