namespace FinancialManager.Desktop.Models;

public sealed record MonthOption(DateOnly Value, string Text)
{
    public override string ToString() => Text;
}
