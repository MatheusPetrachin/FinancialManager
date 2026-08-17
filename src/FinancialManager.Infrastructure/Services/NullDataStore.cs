using Google.Apis.Util.Store;

namespace FinancialManager.Infrastructure.Services;

internal sealed class NullDataStore : IDataStore
{
    public Task StoreAsync<T>(string key, T value) => Task.CompletedTask;
    public Task DeleteAsync<T>(string key) => Task.CompletedTask;
    public Task<T?> GetAsync<T>(string key) => Task.FromResult(default(T));
    public Task ClearAsync() => Task.CompletedTask;
}
