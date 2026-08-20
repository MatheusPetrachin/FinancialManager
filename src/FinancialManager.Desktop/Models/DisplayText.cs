using FinancialManager.Domain.Enums;

namespace FinancialManager.Desktop.Models;

public static class DisplayText
{
    public static string For(AppMode value) => value switch
    {
        AppMode.Transition => "Transição",
        AppMode.Normal => "Normal",
        _ => value.ToString()
    };

    public static string For(EntryType value) => value switch
    {
        EntryType.Income => "Receita",
        EntryType.Expense => "Despesa",
        EntryType.Investment => "Investimento",
        _ => value.ToString()
    };

    public static string For(EntryStatus value) => value switch
    {
        EntryStatus.Planned => "Pendente",
        EntryStatus.Completed => "Realizado",
        EntryStatus.Cancelled => "Cancelado",
        _ => value.ToString()
    };

    public static string For(PaymentMethodType value) => value switch
    {
        PaymentMethodType.CheckingAccount => "Conta corrente",
        PaymentMethodType.CreditCard => "Cartão de crédito",
        PaymentMethodType.DebitCard => "Cartão de débito",
        PaymentMethodType.Pix => "Pix",
        PaymentMethodType.Cash => "Dinheiro",
        PaymentMethodType.Other => "Outro",
        _ => value.ToString()
    };

    public static string For(RecurrenceFrequency value) => value switch
    {
        RecurrenceFrequency.None => "Não repetir",
        RecurrenceFrequency.Weekly => "Semanalmente",
        RecurrenceFrequency.Monthly => "Mensalmente",
        RecurrenceFrequency.Yearly => "Anualmente",
        _ => value.ToString()
    };
}
