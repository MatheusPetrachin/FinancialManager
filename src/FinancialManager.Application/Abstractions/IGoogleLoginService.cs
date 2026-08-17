using FinancialManager.Application.Models;

namespace FinancialManager.Application.Abstractions;

public interface IGoogleLoginService
{
    Task<GoogleIdentity> LoginAsync(string credentialPath, string authorizedEmail, CancellationToken cancellationToken = default);
}
