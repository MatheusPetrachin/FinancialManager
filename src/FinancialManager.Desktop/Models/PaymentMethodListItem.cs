using FinancialManager.Domain.Entities;

namespace FinancialManager.Desktop.Models;

public sealed class PaymentMethodListItem
{
    public PaymentMethodListItem(PaymentMethod paymentMethod)
    {
        PaymentMethod = paymentMethod;
    }

    public PaymentMethod PaymentMethod { get; }
    public string Name => PaymentMethod.Name;
    public string TypeText => DisplayText.For(PaymentMethod.Type);
    public string StateText => PaymentMethod.IsActive ? "Ativa" : "Arquivada";
}
