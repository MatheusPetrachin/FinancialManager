namespace FinancialManager.Application.Abstractions;

public interface IBackupService
{
    Task<string> CreateBackupAsync(string destinationDirectory, CancellationToken cancellationToken = default);
}
