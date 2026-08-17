using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using FinancialManager.Application.Abstractions;
using FinancialManager.Application.Models;
using FinancialManager.Application.Services;
using FinancialManager.Desktop.Dialogs;
using FinancialManager.Desktop.Models;
using FinancialManager.Domain.Entities;
using FinancialManager.Domain.Enums;
using FinancialManager.Domain.ValueObjects;
using FinancialManager.Infrastructure.Settings;
using Microsoft.Win32;

namespace FinancialManager.Desktop;

public partial class MainWindow : Window
{
    private static readonly CultureInfo BrazilianCulture = CultureInfo.GetCultureInfo("pt-BR");
    private readonly DashboardService _dashboardService;
    private readonly FinancialEntryService _entryService;
    private readonly IFinancialStore _store;
    private readonly IBackupService _backupService;
    private readonly IDatabaseInitializer _databaseInitializer;
    private readonly ILocalSettingsStore _settingsStore;
    private DateOnly _dashboardMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private IReadOnlyList<EntryListItem> _allEntryItems = [];
    private LocalSettings _settings = new();

    public MainWindow(
        DashboardService dashboardService,
        FinancialEntryService entryService,
        IFinancialStore store,
        IBackupService backupService,
        IDatabaseInitializer databaseInitializer,
        ILocalSettingsStore settingsStore)
    {
        InitializeComponent();
        _dashboardService = dashboardService;
        _entryService = entryService;
        _store = store;
        _backupService = backupService;
        _databaseInitializer = databaseInitializer;
        _settingsStore = settingsStore;

        var start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        EntriesFromDatePicker.SelectedDate = start;
        EntriesToDatePicker.SelectedDate = start.AddMonths(1).AddDays(-1);
        CategoryTypeCombo.ItemsSource = Enum.GetValues<EntryType>().Select(value => new EnumOption<EntryType>(value, DisplayText.For(value)));
        CategoryTypeCombo.SelectedIndex = 1;
        PaymentTypeCombo.ItemsSource = Enum.GetValues<PaymentMethodType>().Select(value => new EnumOption<PaymentMethodType>(value, DisplayText.For(value)));
        PaymentTypeCombo.SelectedIndex = 0;
        Loaded += MainWindow_Loaded;
        ShowPage(DashboardPanel, DashboardNavButton);
    }

    public void SetIdentity(GoogleIdentity identity)
    {
        SignedUserNameText.Text = string.IsNullOrWhiteSpace(identity.Name) ? "Conta Google" : identity.Name;
        SignedUserEmailText.Text = identity.Email;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await RunUiActionAsync(async () =>
        {
            _settings = await _settingsStore.LoadAsync();
            await RefreshDashboardAsync();
            await RefreshEntriesAsync();
            await RefreshCatalogsAsync();
            RefreshSettings();
        }, "Dados carregados");
    }

    private void DashboardNav_Click(object sender, RoutedEventArgs e) => ShowPage(DashboardPanel, DashboardNavButton);
    private void EntriesNav_Click(object sender, RoutedEventArgs e) => ShowPage(EntriesPanel, EntriesNavButton);
    private void CatalogNav_Click(object sender, RoutedEventArgs e) => ShowPage(CatalogPanel, CatalogNavButton);
    private void SettingsNav_Click(object sender, RoutedEventArgs e) => ShowPage(SettingsPanel, SettingsNavButton);

    private void ShowPage(Grid page, Button selectedButton)
    {
        foreach (var panel in new[] { DashboardPanel, EntriesPanel, CatalogPanel, SettingsPanel })
        {
            panel.Visibility = panel == page ? Visibility.Visible : Visibility.Collapsed;
        }

        foreach (var button in new[] { DashboardNavButton, EntriesNavButton, CatalogNavButton, SettingsNavButton })
        {
            button.Background = button == selectedButton
                ? (Brush)FindResource("SidebarSelectedBrush")
                : Brushes.Transparent;
            button.Foreground = button == selectedButton ? Brushes.White : new SolidColorBrush(Color.FromRgb(199, 205, 216));
        }
    }

    private async void PreviousMonth_Click(object sender, RoutedEventArgs e)
    {
        _dashboardMonth = _dashboardMonth.AddMonths(-1);
        await RunUiActionAsync(RefreshDashboardAsync);
    }

    private async void NextMonth_Click(object sender, RoutedEventArgs e)
    {
        _dashboardMonth = _dashboardMonth.AddMonths(1);
        await RunUiActionAsync(RefreshDashboardAsync);
    }

    private async Task RefreshDashboardAsync()
    {
        var from = _dashboardMonth;
        var to = _dashboardMonth.AddMonths(1).AddDays(-1);
        var summary = await _dashboardService.GetAsync(from, to, DateOnly.FromDateTime(DateTime.Today));

        var period = _dashboardMonth.ToDateTime(TimeOnly.MinValue).ToString("MMMM 'de' yyyy", BrazilianCulture);
        DashboardPeriodText.Text = char.ToUpper(period[0], BrazilianCulture) + period[1..];
        IncomeValueText.Text = Currency(summary.IncomeCents);
        ExpenseValueText.Text = Currency(summary.ExpenseCents);
        InvestmentValueText.Text = Currency(summary.InvestmentCents);
        BalanceValueText.Text = Currency(summary.CashBalanceCents);
        BalanceValueText.Foreground = summary.CashBalanceCents switch
        {
            > 0 => (Brush)FindResource("SuccessBrush"),
            < 0 => (Brush)FindResource("DangerBrush"),
            _ => (Brush)FindResource("InfoBrush")
        };
        BalanceStatusText.Text = summary.CashBalanceCents switch
        {
            > 0 => "Positivo no mês",
            < 0 => "Negativo no mês",
            _ => "Equilibrado no mês"
        };
        BalanceStatusText.Foreground = summary.CashBalanceCents switch
        {
            > 0 => (Brush)FindResource("SuccessBrush"),
            < 0 => (Brush)FindResource("DangerBrush"),
            _ => (Brush)FindResource("InfoBrush")
        };
        OperatingResultText.Text = $"Antes de investir: {Currency(summary.OperatingResultCents)}";
        CashFlowChart.SetData(summary.DailyPoints);
        UpcomingGrid.ItemsSource = summary.UpcomingEntries.Select(entry => new EntryListItem(entry)).ToArray();
    }

    private async void ApplyEntryFilter_Click(object sender, RoutedEventArgs e) => await RunUiActionAsync(RefreshEntriesAsync);

    private async Task RefreshEntriesAsync()
    {
        if (EntriesFromDatePicker.SelectedDate is null || EntriesToDatePicker.SelectedDate is null)
        {
            throw new InvalidOperationException("Informe o período dos lançamentos.");
        }

        var from = DateOnly.FromDateTime(EntriesFromDatePicker.SelectedDate.Value);
        var to = DateOnly.FromDateTime(EntriesToDatePicker.SelectedDate.Value);
        var entries = await _entryService.ListAsync(from, to);
        _allEntryItems = entries.Select(entry => new EntryListItem(entry)).ToArray();
        ApplyEntrySearch();
        EditEntryButton.IsEnabled = false;
        DeleteEntryButton.IsEnabled = false;
    }

    private void EntrySearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyEntrySearch();

    private void EntriesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var hasSelection = EntriesGrid.SelectedItem is EntryListItem;
        EditEntryButton.IsEnabled = hasSelection;
        DeleteEntryButton.IsEnabled = hasSelection;
    }

    private void ApplyEntrySearch()
    {
        var query = EntrySearchBox.Text?.Trim();
        EntriesGrid.ItemsSource = string.IsNullOrWhiteSpace(query)
            ? _allEntryItems
            : _allEntryItems.Where(item => item.SearchText.Contains(query, StringComparison.CurrentCultureIgnoreCase)).ToArray();
    }

    private async void NewEntry_Click(object sender, RoutedEventArgs e)
    {
        await OpenEntryDialogAsync(null);
    }

    private async void MainWindow_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.N || !Keyboard.Modifiers.HasFlag(ModifierKeys.Control))
        {
            return;
        }

        e.Handled = true;
        await OpenEntryDialogAsync(null);
    }

    private async void EditEntry_Click(object sender, RoutedEventArgs e)
    {
        if (EntriesGrid.SelectedItem is not EntryListItem selected)
        {
            ShowInfo("Selecione um lançamento para editar.");
            return;
        }

        await OpenEntryDialogAsync(selected.Entry);
    }

    private async void EntriesGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (EntriesGrid.SelectedItem is EntryListItem selected)
        {
            await OpenEntryDialogAsync(selected.Entry);
        }
    }

    private async Task OpenEntryDialogAsync(FinancialEntry? entry)
    {
        await RunUiActionAsync(async () =>
        {
            var categories = await _store.GetCategoriesAsync();
            var methods = await _store.GetPaymentMethodsAsync();
            var dialog = new EntryDialog(categories, methods, entry) { Owner = this };
            if (dialog.ShowDialog() != true || dialog.Request is null)
            {
                return;
            }

            await _entryService.SaveAsync(dialog.Request);
            await RefreshEntriesAsync();
            await RefreshDashboardAsync();
        }, entry is null ? "Lançamento criado" : "Lançamento atualizado");
    }

    private async void DeleteEntry_Click(object sender, RoutedEventArgs e)
    {
        if (EntriesGrid.SelectedItem is not EntryListItem selected)
        {
            ShowInfo("Selecione um lançamento para excluir.");
            return;
        }

        var confirmation = MessageBox.Show(
            $"Excluir o lançamento \"{selected.Description}\"?",
            "Confirmar exclusão",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (confirmation != MessageBoxResult.Yes)
        {
            return;
        }

        await RunUiActionAsync(async () =>
        {
            await _entryService.DeleteAsync(selected.Entry.Id);
            await RefreshEntriesAsync();
            await RefreshDashboardAsync();
        }, "Lançamento excluído");
    }

    private async Task RefreshCatalogsAsync()
    {
        var categories = await _store.GetCategoriesAsync(false);
        CategoriesGrid.ItemsSource = categories.Select(category => new CategoryListItem(category)).ToArray();
        var methods = await _store.GetPaymentMethodsAsync(false);
        PaymentMethodsGrid.ItemsSource = methods.Select(method => new PaymentMethodListItem(method)).ToArray();
    }

    private async void AddCategory_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CategoryNameBox.Text) || CategoryTypeCombo.SelectedItem is not EnumOption<EntryType> type)
        {
            ShowInfo("Informe o nome e o tipo da categoria.");
            return;
        }

        await RunUiActionAsync(async () =>
        {
            await _store.SaveCategoryAsync(new Category
            {
                Name = CategoryNameBox.Text.Trim(),
                Type = type.Value,
                Color = type.Value switch
                {
                    EntryType.Income => "#16A34A",
                    EntryType.Expense => "#DC2626",
                    EntryType.Investment => "#2563EB",
                    _ => "#64748B"
                },
                SortOrder = 1000
            });
            CategoryNameBox.Clear();
            await RefreshCatalogsAsync();
        }, "Categoria adicionada");
    }

    private async void ToggleCategory_Click(object sender, RoutedEventArgs e)
    {
        if (CategoriesGrid.SelectedItem is not CategoryListItem selected)
        {
            ShowInfo("Selecione uma categoria.");
            return;
        }

        await RunUiActionAsync(async () =>
        {
            selected.Category.IsActive = !selected.Category.IsActive;
            await _store.SaveCategoryAsync(selected.Category);
            await RefreshCatalogsAsync();
        }, "Categoria atualizada");
    }

    private async void AddPaymentMethod_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(PaymentNameBox.Text) || PaymentTypeCombo.SelectedItem is not EnumOption<PaymentMethodType> type)
        {
            ShowInfo("Informe o nome e o tipo da forma de pagamento.");
            return;
        }

        await RunUiActionAsync(async () =>
        {
            await _store.SavePaymentMethodAsync(new PaymentMethod
            {
                Name = PaymentNameBox.Text.Trim(),
                Type = type.Value
            });
            PaymentNameBox.Clear();
            await RefreshCatalogsAsync();
        }, "Forma de pagamento adicionada");
    }

    private async void TogglePaymentMethod_Click(object sender, RoutedEventArgs e)
    {
        if (PaymentMethodsGrid.SelectedItem is not PaymentMethodListItem selected)
        {
            ShowInfo("Selecione uma forma de pagamento.");
            return;
        }

        await RunUiActionAsync(async () =>
        {
            selected.PaymentMethod.IsActive = !selected.PaymentMethod.IsActive;
            await _store.SavePaymentMethodAsync(selected.PaymentMethod);
            await RefreshCatalogsAsync();
        }, "Forma de pagamento atualizada");
    }

    private async void CreateBackup_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Escolha a pasta para o backup",
            InitialDirectory = AppPaths.BackupDirectory,
            Multiselect = false
        };
        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        await RunUiActionAsync(async () =>
        {
            var backupPath = await _backupService.CreateBackupAsync(dialog.FolderName);
            BackupStatusText.Text = $"Backup criado: {Path.GetFileName(backupPath)}";
        }, "Backup concluído");
    }

    private void OpenDataFolder_Click(object sender, RoutedEventArgs e)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_databaseInitializer.DatabasePath)!);
        Process.Start(new ProcessStartInfo
        {
            FileName = Path.GetDirectoryName(_databaseInitializer.DatabasePath)!,
            UseShellExecute = true
        });
    }

    private void RefreshSettings()
    {
        SettingsEmailText.Text = _settings.AuthorizedEmail;
        DatabasePathText.Text = _databaseInitializer.DatabasePath;
    }

    private async Task RunUiActionAsync(Func<Task> action, string successMessage = "Pronto")
    {
        IsEnabled = false;
        StatusBarText.Text = "Processando...";
        try
        {
            await action();
            StatusBarText.Text = successMessage;
        }
        catch (Exception exception)
        {
            StatusBarText.Text = "Ocorreu um erro";
            MessageBox.Show(exception.Message, "FinancialManager", MessageBoxButton.OK, MessageBoxImage.Error);
        }
        finally
        {
            IsEnabled = true;
        }
    }

    private static string Currency(long cents) => new Money(cents).ToCurrency();

    private void ShowInfo(string message) =>
        MessageBox.Show(message, "FinancialManager", MessageBoxButton.OK, MessageBoxImage.Information);
}
