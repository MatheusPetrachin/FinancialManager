using FinancialManager.Application.Models;

namespace FinancialManager.Application.Abstractions;

public interface ILocalSettingsStore
{
    string SettingsPath { get; }
    Task<LocalSettings> LoadAsync(CancellationToken cancellationToken = default);
    Task SaveAsync(LocalSettings settings, CancellationToken cancellationToken = default);
}
