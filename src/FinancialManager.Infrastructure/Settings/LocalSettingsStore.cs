using System.Text.Json;
using FinancialManager.Application.Abstractions;
using FinancialManager.Application.Models;

namespace FinancialManager.Infrastructure.Settings;

public sealed class LocalSettingsStore : ILocalSettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    public string SettingsPath => AppPaths.SettingsPath;

    public async Task<LocalSettings> LoadAsync(CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(AppPaths.RootDirectory);

        var sourcePath = ResolveSettingsSource();
        var settings = sourcePath is null
            ? new LocalSettings()
            : await ReadAsync(sourcePath, cancellationToken);

        var changed = sourcePath is not null && !Path.GetFullPath(sourcePath).Equals(
            Path.GetFullPath(SettingsPath),
            StringComparison.OrdinalIgnoreCase);

        changed |= ImportGoogleCredential(settings);

        if (changed)
        {
            await SaveAsync(settings, cancellationToken);
        }

        return settings;
    }

    public async Task SaveAsync(LocalSettings settings, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(AppPaths.RootDirectory);
        var temporaryPath = SettingsPath + ".tmp";
        await using (var stream = File.Create(temporaryPath))
        {
            await JsonSerializer.SerializeAsync(stream, settings, JsonOptions, cancellationToken);
        }

        File.Move(temporaryPath, SettingsPath, true);
    }

    private static string? ResolveSettingsSource()
    {
        if (File.Exists(AppPaths.SettingsPath))
        {
            return AppPaths.SettingsPath;
        }

        if (File.Exists(AppPaths.LegacySettingsPath))
        {
            return AppPaths.LegacySettingsPath;
        }

        var bootstrapPath = Path.Combine(AppContext.BaseDirectory, "local.settings.json");
        return File.Exists(bootstrapPath) ? bootstrapPath : null;
    }

    private static async Task<LocalSettings> ReadAsync(string path, CancellationToken cancellationToken)
    {
        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<LocalSettings>(stream, JsonOptions, cancellationToken)
            ?? new LocalSettings();
    }

    private static bool ImportGoogleCredential(LocalSettings settings)
    {
        if (IsDesktopGoogleCredential(AppPaths.GoogleCredentialPath))
        {
            return UpdateCredentialPath(settings, AppPaths.GoogleCredentialPath);
        }

        var candidate = FindCredentialCandidate(settings.GoogleCredentialPath);
        if (candidate is null)
        {
            return false;
        }

        Directory.CreateDirectory(AppPaths.ConfigDirectory);
        File.Copy(candidate, AppPaths.GoogleCredentialPath, false);
        return UpdateCredentialPath(settings, AppPaths.GoogleCredentialPath);
    }

    private static string? FindCredentialCandidate(string configuredPath)
    {
        if (IsDesktopGoogleCredential(configuredPath))
        {
            return configuredPath;
        }

        var packagedPath = Path.Combine(AppContext.BaseDirectory, "google-oauth-client.json");
        if (IsDesktopGoogleCredential(packagedPath))
        {
            return packagedPath;
        }

        var downloadsDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads");

        if (!Directory.Exists(downloadsDirectory))
        {
            return null;
        }

        var candidates = Directory
            .EnumerateFiles(downloadsDirectory, "client_secret*.json", SearchOption.TopDirectoryOnly)
            .Where(IsDesktopGoogleCredential)
            .Take(2)
            .ToArray();

        return candidates.Length == 1 ? candidates[0] : null;
    }

    private static bool IsDesktopGoogleCredential(string? path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            return false;
        }

        try
        {
            using var stream = File.OpenRead(path);
            using var document = JsonDocument.Parse(stream);
            return document.RootElement.TryGetProperty("installed", out var installed)
                && installed.TryGetProperty("client_id", out var clientId)
                && !string.IsNullOrWhiteSpace(clientId.GetString());
        }
        catch (JsonException)
        {
            return false;
        }
        catch (IOException)
        {
            return false;
        }
    }

    private static bool UpdateCredentialPath(LocalSettings settings, string path)
    {
        if (string.Equals(settings.GoogleCredentialPath, path, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        settings.GoogleCredentialPath = path;
        return true;
    }
}
