using System.Globalization;

namespace FinancialManager.Domain.ValueObjects;

public readonly record struct Money(long Cents)
{
    private static readonly CultureInfo BrazilianCulture = CultureInfo.GetCultureInfo("pt-BR");

    public decimal Amount => Cents / 100m;

    public static Money FromDecimal(decimal amount) =>
        new(checked((long)decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero)));

    public static bool TryParse(string? value, out Money money)
    {
        money = default;
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var normalized = value.Trim().Replace("R$", string.Empty, StringComparison.OrdinalIgnoreCase).Trim();
        if (!decimal.TryParse(normalized, NumberStyles.Number, BrazilianCulture, out var amount) &&
            !decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
        {
            return false;
        }

        money = FromDecimal(amount);
        return true;
    }

    public string ToCurrency() => Amount.ToString("C", BrazilianCulture);

    public override string ToString() => ToCurrency();
}
