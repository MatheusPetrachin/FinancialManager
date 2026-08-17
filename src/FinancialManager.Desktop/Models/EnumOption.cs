namespace FinancialManager.Desktop.Models;

public sealed record EnumOption<T>(T Value, string Label)
    where T : struct, Enum
{
    public override string ToString() => Label;
}
