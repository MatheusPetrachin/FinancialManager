using FinancialManager.Application.Abstractions;
using FinancialManager.Application.Services;
using FinancialManager.Infrastructure.Data;
using FinancialManager.Infrastructure.Services;
using FinancialManager.Infrastructure.Settings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddFinancialManager(this IServiceCollection services)
    {
        Directory.CreateDirectory(AppPaths.DataDirectory);
        var connectionString = $"Data Source={AppPaths.DatabasePath};Foreign Keys=True;Pooling=True";

        services.AddDbContextFactory<FinancialManagerDbContext>(options => options.UseSqlite(connectionString));
        services.AddSingleton<IFinancialStore, EfFinancialStore>();
        services.AddSingleton<IDatabaseInitializer, DatabaseInitializer>();
        services.AddSingleton<IBackupService, BackupService>();
        services.AddSingleton<ILocalSettingsStore, LocalSettingsStore>();
        services.AddSingleton<IGoogleLoginService, GoogleLoginService>();
        services.AddSingleton<FinancialEntryService>();
        services.AddSingleton<DashboardService>();
        services.AddSingleton<FinancialPlanningService>();
        return services;
    }
}
