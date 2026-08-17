namespace FinancialManager.Application.Models;

public sealed class LocalSettings
{
    public string AuthorizedEmail { get; set; } = string.Empty;
    public string GoogleCredentialPath { get; set; } = string.Empty;
}
