using FinancialManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinancialManager.Infrastructure.Data;

public sealed class FinancialManagerDbContext(DbContextOptions<FinancialManagerDbContext> options)
    : DbContext(options)
{
    public DbSet<FinancialEntry> FinancialEntries => Set<FinancialEntry>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<FinancialPlan> FinancialPlans => Set<FinancialPlan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FinancialEntry>(entity =>
        {
            entity.ToTable("financial_entries");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Description).HasMaxLength(160).IsRequired();
            entity.Property(item => item.Type).HasConversion<string>().HasMaxLength(20);
            entity.Property(item => item.Status).HasConversion<string>().HasMaxLength(20);
            entity.Property(item => item.Notes).HasMaxLength(1000);
            entity.Ignore(item => item.EffectiveAmountCents);
            entity.Ignore(item => item.SignedAmountCents);
            entity.HasIndex(item => item.ExpectedDate);
            entity.HasIndex(item => item.BudgetDestinationMonth);
            entity.HasIndex(item => new { item.Status, item.ExpectedDate });
            entity.HasIndex(item => item.RecurrenceGroupId);
            entity.HasOne(item => item.Category)
                .WithMany(category => category.Entries)
                .HasForeignKey(item => item.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(item => item.PaymentMethod)
                .WithMany(method => method.Entries)
                .HasForeignKey(item => item.PaymentMethodId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(80).IsRequired();
            entity.Property(item => item.Type).HasConversion<string>().HasMaxLength(20);
            entity.Property(item => item.Color).HasMaxLength(9);
            entity.HasIndex(item => new { item.Name, item.Type }).IsUnique();
            entity.HasData(SeedData.Categories);
        });

        modelBuilder.Entity<PaymentMethod>(entity =>
        {
            entity.ToTable("payment_methods");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(80).IsRequired();
            entity.Property(item => item.Type).HasConversion<string>().HasMaxLength(30);
            entity.HasIndex(item => item.Name).IsUnique();
            entity.HasData(SeedData.PaymentMethods);
        });

        modelBuilder.Entity<FinancialPlan>(entity =>
        {
            entity.ToTable("financial_plans");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Mode).HasConversion<string>().HasMaxLength(20);
            entity.HasData(new FinancialPlan
            {
                Id = FinancialPlan.DefaultId,
                Mode = FinancialManager.Domain.Enums.AppMode.Transition,
                MonthlyBudgetCents = 250_000,
                ReserveBalanceCents = 0,
                UpdatedAtUtc = new DateTime(2026, 8, 20, 0, 0, 0, DateTimeKind.Utc)
            });
        });
    }
}
