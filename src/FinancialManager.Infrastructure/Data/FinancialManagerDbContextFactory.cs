using FinancialManager.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FinancialManager.Infrastructure.Data;

public sealed class FinancialManagerDbContextFactory : IDesignTimeDbContextFactory<FinancialManagerDbContext>
{
    public FinancialManagerDbContext CreateDbContext(string[] args)
    {
        Directory.CreateDirectory(AppPaths.DataDirectory);
        var options = new DbContextOptionsBuilder<FinancialManagerDbContext>()
            .UseSqlite($"Data Source={AppPaths.DatabasePath};Foreign Keys=True")
            .Options;

        return new FinancialManagerDbContext(options);
    }
}
