using System.Windows;
using FinancialManager.Application.Abstractions;
using FinancialManager.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FinancialManager.Desktop;

public partial class App : System.Windows.Application
{
    private ServiceProvider? _serviceProvider;

    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        try
        {
            var services = new ServiceCollection();
            services.AddLogging(builder => builder.AddDebug());
            services.AddFinancialManager();
            services.AddSingleton<MainWindow>();
            _serviceProvider = services.BuildServiceProvider();

            var initializer = _serviceProvider.GetRequiredService<IDatabaseInitializer>();
            await initializer.InitializeAsync();

            var settingsStore = _serviceProvider.GetRequiredService<ILocalSettingsStore>();
            var settings = await settingsStore.LoadAsync();
#if DEBUG
            if (e.Args.Contains("--preview", StringComparer.OrdinalIgnoreCase))
            {
                ShowMainWindow(new("preview", settings.AuthorizedEmail, "Visualização local", null));
                return;
            }
#endif
            var loginService = _serviceProvider.GetRequiredService<IGoogleLoginService>();
            var loginWindow = new LoginWindow(loginService, settings);

            if (loginWindow.ShowDialog() != true || loginWindow.Identity is null)
            {
                Shutdown();
                return;
            }

            ShowMainWindow(loginWindow.Identity);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Não foi possível iniciar o FinancialManager.\n\n{exception.Message}",
                "Erro ao iniciar",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(-1);
        }
    }

    private void ShowMainWindow(FinancialManager.Application.Models.GoogleIdentity identity)
    {
        var mainWindow = _serviceProvider!.GetRequiredService<MainWindow>();
        mainWindow.SetIdentity(identity);
        MainWindow = mainWindow;
        ShutdownMode = ShutdownMode.OnMainWindowClose;
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}
