using FinancialManager.Application.Abstractions;
using FinancialManager.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;

namespace FinancialManager.Infrastructure.Data;

public sealed class DatabaseInitializer(IDbContextFactory<FinancialManagerDbContext> contextFactory)
    : IDatabaseInitializer
{
    public string DatabasePath => AppPaths.DatabasePath;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(AppPaths.DataDirectory);
        Directory.CreateDirectory(AppPaths.BackupDirectory);
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        await context.Database.MigrateAsync(cancellationToken);
    }
}
