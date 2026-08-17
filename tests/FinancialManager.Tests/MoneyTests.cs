using FinancialManager.Domain.ValueObjects;

namespace FinancialManager.Tests;

public sealed class MoneyTests
{
    [Theory]
    [InlineData("1.172,05", 117205)]
    [InlineData("R$ 4.494,27", 449427)]
    [InlineData("30,00", 3000)]
    public void ParsesBrazilianCurrencyWithoutLosingCents(string input, long expectedCents)
    {
        var parsed = Money.TryParse(input, out var money);

        Assert.True(parsed);
        Assert.Equal(expectedCents, money.Cents);
    }

    [Fact]
    public void RoundsHalfAwayFromZeroWhenConvertingToCents()
    {
        var money = Money.FromDecimal(10.125m);

        Assert.Equal(1013, money.Cents);
    }
}
