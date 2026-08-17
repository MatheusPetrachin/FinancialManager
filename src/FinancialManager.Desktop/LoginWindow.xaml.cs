using System.Windows;
using FinancialManager.Application.Abstractions;
using FinancialManager.Application.Models;

namespace FinancialManager.Desktop;

public partial class LoginWindow : Window
{
    private readonly IGoogleLoginService _loginService;
    private readonly LocalSettings _settings;

    public LoginWindow(IGoogleLoginService loginService, LocalSettings settings)
    {
        InitializeComponent();
        _loginService = loginService;
        _settings = settings;

        AuthorizedEmailText.Text = string.IsNullOrWhiteSpace(settings.AuthorizedEmail)
            ? "Conta não configurada"
            : settings.AuthorizedEmail;
    }

    public GoogleIdentity? Identity { get; private set; }

    private async void Login_Click(object sender, RoutedEventArgs e)
    {
        SetBusy(true);
        ErrorText.Text = string.Empty;

        try
        {
            Identity = await _loginService.LoginAsync(_settings.GoogleCredentialPath, _settings.AuthorizedEmail);
            DialogResult = true;
        }
        catch (Exception exception)
        {
            ErrorText.Text = exception.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool isBusy)
    {
        LoginButton.IsEnabled = !isBusy;
        LoginProgress.Visibility = isBusy ? Visibility.Visible : Visibility.Collapsed;
    }
}
