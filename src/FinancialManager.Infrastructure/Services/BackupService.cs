using FinancialManager.Application.Abstractions;
using FinancialManager.Infrastructure.Settings;
using Microsoft.Data.Sqlite;

namespace FinancialManager.Infrastructure.Services;

public sealed class BackupService : IBackupService
{
    public Task<string> CreateBackupAsync(string destinationDirectory, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(destinationDirectory))
        {
            throw new ArgumentException("Informe a pasta de destino.", nameof(destinationDirectory));
        }

        Directory.CreateDirectory(destinationDirectory);
        var destinationPath = Path.Combine(
            destinationDirectory,
            $"financial-manager-{DateTime.Now:yyyyMMdd-HHmmss}.db");

        cancellationToken.ThrowIfCancellationRequested();
        using var source = new SqliteConnection($"Data Source={AppPaths.DatabasePath};Mode=ReadWrite");
        using var destination = new SqliteConnection($"Data Source={destinationPath}");
        source.Open();
        destination.Open();
        source.BackupDatabase(destination);
        return Task.FromResult(destinationPath);
    }
}
