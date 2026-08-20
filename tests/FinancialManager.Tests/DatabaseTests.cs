using FinancialManager.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace FinancialManager.Tests;

public sealed class DatabaseTests
{
    [Fact]
    public async Task MigrationCreatesDatabaseAndSeedsCatalogs()
    {
        var databasePath = Path.Combine(Path.GetTempPath(), $"financial-manager-test-{Guid.NewGuid():N}.db");
        try
        {
            var options = new DbContextOptionsBuilder<FinancialManagerDbContext>()
                .UseSqlite($"Data Source={databasePath}")
                .Options;

            await using (var context = new FinancialManagerDbContext(options))
            {
                await context.Database.MigrateAsync();

                Assert.True(await context.Categories.CountAsync() >= 10);
                Assert.True(await context.PaymentMethods.CountAsync() >= 4);
                Assert.Single(await context.FinancialPlans.ToListAsync());
            }
        }
        finally
        {
            if (File.Exists(databasePath))
            {
                SqliteConnection.ClearAllPools();
                File.Delete(databasePath);
            }
        }
    }
}
