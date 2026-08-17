namespace FinancialManager.Infrastructure.Settings;

public static class AppPaths
{
    public static string RootDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "FinancialManager");

    public static string DataDirectory { get; } = Path.Combine(RootDirectory, "Data");
    public static string BackupDirectory { get; } = Path.Combine(RootDirectory, "Backups");
    public static string ConfigDirectory { get; } = Path.Combine(RootDirectory, "Config");
    public static string DatabasePath { get; } = Path.Combine(DataDirectory, "financial-manager.db");
    public static string SettingsPath { get; } = Path.Combine(RootDirectory, "appsettings.json");
    public static string LegacySettingsPath { get; } = Path.Combine(RootDirectory, "settings.json");
    public static string GoogleCredentialPath { get; } = Path.Combine(ConfigDirectory, "google-oauth-client.json");
}
