using FinancialManager.Application.Abstractions;
using FinancialManager.Application.Models;
using FinancialManager.Infrastructure.Settings;
using Google.Apis.Auth;
using Google.Apis.Auth.OAuth2;

namespace FinancialManager.Infrastructure.Services;

public sealed class GoogleLoginService : IGoogleLoginService
{
    private static readonly string[] Scopes = ["openid", "email", "profile"];

    public async Task<GoogleIdentity> LoginAsync(
        string credentialPath,
        string authorizedEmail,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(authorizedEmail))
        {
            throw new InvalidOperationException("Configure o e-mail autorizado antes de entrar.");
        }

        var resolvedCredentialPath = File.Exists(credentialPath)
            ? credentialPath
            : AppPaths.GoogleCredentialPath;

        if (!File.Exists(resolvedCredentialPath))
        {
            throw new FileNotFoundException(
                "O login do Google ainda não foi configurado. Baixe a credencial OAuth Desktop " +
                "na pasta Downloads e abra o FinancialManager novamente.",
                resolvedCredentialPath);
        }

        await using var stream = File.OpenRead(resolvedCredentialPath);
        var secrets = GoogleClientSecrets.FromStream(stream).Secrets;
        var credential = await GoogleWebAuthorizationBroker.AuthorizeAsync(
            secrets,
            Scopes,
            "financial-manager-local-user",
            cancellationToken,
            new NullDataStore());

        if (string.IsNullOrWhiteSpace(credential.Token.IdToken))
        {
            throw new InvalidOperationException("O Google não retornou uma identidade válida.");
        }

        var payload = await GoogleJsonWebSignature.ValidateAsync(
            credential.Token.IdToken,
            new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = [secrets.ClientId]
            });

        if (!string.Equals(payload.Email, authorizedEmail.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException($"A conta {payload.Email} não está autorizada neste aplicativo.");
        }

        return new GoogleIdentity(payload.Subject, payload.Email, payload.Name, payload.Picture);
    }
}
