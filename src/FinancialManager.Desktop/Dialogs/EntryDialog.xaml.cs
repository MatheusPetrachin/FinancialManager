using System.Windows;
using System.Windows.Controls;
using FinancialManager.Application.Models;
using FinancialManager.Desktop.Models;
using FinancialManager.Domain.Entities;
using FinancialManager.Domain.Enums;
using FinancialManager.Domain.ValueObjects;

namespace FinancialManager.Desktop.Dialogs;

public partial class EntryDialog : Window
{
    private readonly IReadOnlyList<Category> _categories;
    private readonly FinancialEntry? _existing;

    public EntryDialog(
        IReadOnlyList<Category> categories,
        IReadOnlyList<PaymentMethod> paymentMethods,
        FinancialEntry? existing = null)
    {
        InitializeComponent();
        _categories = categories;
        _existing = existing;

        TypeCombo.ItemsSource = Enum.GetValues<EntryType>().Select(value => new EnumOption<EntryType>(value, DisplayText.For(value)));
        StatusCombo.ItemsSource = Enum.GetValues<EntryStatus>().Select(value => new EnumOption<EntryStatus>(value, DisplayText.For(value)));
        RecurrenceCombo.ItemsSource = Enum.GetValues<RecurrenceFrequency>().Select(value => new EnumOption<RecurrenceFrequency>(value, DisplayText.For(value)));
        PaymentMethodCombo.ItemsSource = paymentMethods;

        TypeCombo.SelectedIndex = 1;
        StatusCombo.SelectedIndex = 0;
        RecurrenceCombo.SelectedIndex = 0;
        ExpectedDatePicker.SelectedDate = DateTime.Today;
        ActualDatePicker.SelectedDate = DateTime.Today;
        RepeatUntilPicker.SelectedDate = DateTime.Today.AddMonths(11);
        BudgetDestinationDatePicker.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1);

        if (existing is not null)
        {
            LoadExisting(existing, paymentMethods);
        }
    }

    public EntrySaveRequest? Request { get; private set; }

    private void LoadExisting(FinancialEntry entry, IReadOnlyList<PaymentMethod> paymentMethods)
    {
        DialogTitle.Text = "Editar lançamento";
        DescriptionBox.Text = entry.Description;
        SelectEnum(TypeCombo, entry.Type);
        SelectEnum(StatusCombo, entry.Status);
        ExpectedAmountBox.Text = new Money(entry.ExpectedAmountCents).Amount.ToString("N2");
        ActualAmountBox.Text = entry.ActualAmountCents is null ? string.Empty : new Money(entry.ActualAmountCents.Value).Amount.ToString("N2");
        ExpectedDatePicker.SelectedDate = entry.ExpectedDate.ToDateTime(TimeOnly.MinValue);
        ActualDatePicker.SelectedDate = entry.ActualDate?.ToDateTime(TimeOnly.MinValue);
        AllocateToMonthCheckBox.IsChecked = entry.BudgetDestinationMonth is not null;
        BudgetDestinationDatePicker.SelectedDate = entry.BudgetDestinationMonth?.ToDateTime(TimeOnly.MinValue);
        NotesBox.Text = entry.Notes;
        PaymentMethodCombo.SelectedItem = paymentMethods.FirstOrDefault(method => method.Id == entry.PaymentMethodId);
        RecurrencePanel.Visibility = Visibility.Collapsed;
        RefreshCategories(entry.CategoryId);
    }

    private void EntryDialog_Loaded(object sender, RoutedEventArgs e)
    {
        DescriptionBox.Focus();
        DescriptionBox.SelectAll();
    }

    private void TypeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        RefreshCategories(_existing?.CategoryId);
        var isIncome = TypeCombo.SelectedItem is EnumOption<EntryType> option && option.Value == EntryType.Income;
        BudgetDestinationPanel.Visibility = isIncome ? Visibility.Visible : Visibility.Collapsed;
        if (!isIncome)
        {
            AllocateToMonthCheckBox.IsChecked = false;
        }
    }

    private void RefreshCategories(Guid? selectedId)
    {
        if (TypeCombo.SelectedItem is not EnumOption<EntryType> selectedType)
        {
            return;
        }

        var options = _categories.Where(category => category.Type == selectedType.Value).ToArray();
        CategoryCombo.ItemsSource = options;
        CategoryCombo.SelectedItem = options.FirstOrDefault(category => category.Id == selectedId) ?? options.FirstOrDefault();
    }

    private void StatusCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var completed = StatusCombo.SelectedItem is EnumOption<EntryStatus> option && option.Value == EntryStatus.Completed;
        ActualPanel.Visibility = completed ? Visibility.Visible : Visibility.Collapsed;
        if (completed && ActualDatePicker.SelectedDate is null)
        {
            ActualDatePicker.SelectedDate = DateTime.Today;
        }
    }

    private void RecurrenceCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        RepeatUntilPanel.IsEnabled = RecurrenceCombo.SelectedItem is EnumOption<RecurrenceFrequency> option &&
                                    option.Value != RecurrenceFrequency.None;
    }

    private void AllocateToMonthCheckBox_Changed(object sender, RoutedEventArgs e)
    {
        var allocate = AllocateToMonthCheckBox.IsChecked == true;
        BudgetDestinationPickerPanel.IsEnabled = allocate;
        RecurrencePanel.IsEnabled = !allocate;

        if (allocate && RecurrenceCombo.Items.Count > 0)
        {
            SelectEnum(RecurrenceCombo, RecurrenceFrequency.None);
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        ValidationText.Text = string.Empty;
        if (string.IsNullOrWhiteSpace(DescriptionBox.Text))
        {
            ValidationText.Text = "Informe uma descrição.";
            DescriptionBox.Focus();
            return;
        }

        if (!Money.TryParse(ExpectedAmountBox.Text, out var expectedAmount))
        {
            ValidationText.Text = "Informe um valor previsto válido.";
            return;
        }

        long? actualAmountCents = null;
        if (!string.IsNullOrWhiteSpace(ActualAmountBox.Text))
        {
            if (!Money.TryParse(ActualAmountBox.Text, out var actualAmount))
            {
                ValidationText.Text = "Informe um valor efetivo válido.";
                return;
            }

            actualAmountCents = actualAmount.Cents;
        }

        if (TypeCombo.SelectedItem is not EnumOption<EntryType> type ||
            StatusCombo.SelectedItem is not EnumOption<EntryStatus> status ||
            RecurrenceCombo.SelectedItem is not EnumOption<RecurrenceFrequency> recurrence ||
            CategoryCombo.SelectedItem is not Category category ||
            ExpectedDatePicker.SelectedDate is null)
        {
            ValidationText.Text = "Preencha os campos obrigatórios.";
            return;
        }

        var isCompleted = status.Value == EntryStatus.Completed;
        DateOnly? budgetDestinationMonth = null;
        if (type.Value == EntryType.Income && AllocateToMonthCheckBox.IsChecked == true)
        {
            if (BudgetDestinationDatePicker.SelectedDate is null)
            {
                ValidationText.Text = "Informe o mês de destino da receita.";
                return;
            }

            budgetDestinationMonth = DateOnly.FromDateTime(BudgetDestinationDatePicker.SelectedDate.Value);
        }

        Request = new EntrySaveRequest(
            _existing?.Id,
            DescriptionBox.Text,
            type.Value,
            status.Value,
            expectedAmount.Cents,
            isCompleted ? actualAmountCents : null,
            DateOnly.FromDateTime(ExpectedDatePicker.SelectedDate.Value),
            !isCompleted || ActualDatePicker.SelectedDate is null
                ? null
                : DateOnly.FromDateTime(ActualDatePicker.SelectedDate.Value),
            budgetDestinationMonth,
            category.Id,
            (PaymentMethodCombo.SelectedItem as PaymentMethod)?.Id,
            NotesBox.Text,
            _existing is null ? recurrence.Value : RecurrenceFrequency.None,
            RepeatUntilPicker.SelectedDate is null ? null : DateOnly.FromDateTime(RepeatUntilPicker.SelectedDate.Value));

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;

    private static void SelectEnum<T>(ComboBox comboBox, T value)
        where T : struct, Enum
    {
        comboBox.SelectedItem = comboBox.Items.Cast<EnumOption<T>>().First(option => EqualityComparer<T>.Default.Equals(option.Value, value));
    }
}
