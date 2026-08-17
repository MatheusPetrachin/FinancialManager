using FinancialManager.Domain.Entities;
using FinancialManager.Domain.Enums;

namespace FinancialManager.Infrastructure.Data;

internal static class SeedData
{
    public static Category[] Categories =>
    [
        Category("a1000000-0000-0000-0000-000000000001", "Salário", EntryType.Income, "#16A34A", 1),
        Category("a1000000-0000-0000-0000-000000000002", "Outras receitas", EntryType.Income, "#22C55E", 2),
        Category("a2000000-0000-0000-0000-000000000001", "Moradia", EntryType.Expense, "#DC2626", 10),
        Category("a2000000-0000-0000-0000-000000000002", "Contas da casa", EntryType.Expense, "#EA580C", 20),
        Category("a2000000-0000-0000-0000-000000000003", "Mercado e padaria", EntryType.Expense, "#D97706", 30),
        Category("a2000000-0000-0000-0000-000000000004", "Transporte", EntryType.Expense, "#CA8A04", 40),
        Category("a2000000-0000-0000-0000-000000000005", "Assinaturas", EntryType.Expense, "#9333EA", 50),
        Category("a2000000-0000-0000-0000-000000000006", "Educação", EntryType.Expense, "#7C3AED", 60),
        Category("a2000000-0000-0000-0000-000000000007", "Lazer", EntryType.Expense, "#DB2777", 70),
        Category("a2000000-0000-0000-0000-000000000008", "Saúde", EntryType.Expense, "#E11D48", 80),
        Category("a2000000-0000-0000-0000-000000000009", "Outros gastos", EntryType.Expense, "#64748B", 90),
        Category("a3000000-0000-0000-0000-000000000001", "Investimentos", EntryType.Investment, "#2563EB", 100)
    ];

    public static PaymentMethod[] PaymentMethods =>
    [
        PaymentMethod("b1000000-0000-0000-0000-000000000001", "Conta corrente", PaymentMethodType.CheckingAccount),
        PaymentMethod("b1000000-0000-0000-0000-000000000002", "Cartão de crédito", PaymentMethodType.CreditCard),
        PaymentMethod("b1000000-0000-0000-0000-000000000003", "Pix", PaymentMethodType.Pix),
        PaymentMethod("b1000000-0000-0000-0000-000000000004", "Dinheiro", PaymentMethodType.Cash)
    ];

    private static Category Category(string id, string name, EntryType type, string color, int sortOrder) =>
        new()
        {
            Id = Guid.Parse(id),
            Name = name,
            Type = type,
            Color = color,
            IsActive = true,
            SortOrder = sortOrder
        };

    private static PaymentMethod PaymentMethod(string id, string name, PaymentMethodType type) =>
        new()
        {
            Id = Guid.Parse(id),
            Name = name,
            Type = type,
            IsActive = true
        };
}
