namespace ModbusTelemetryTester.Models;

public sealed class TelemetryValue
{
    public TelemetryValue(TelemetryRegister register)
    {
        Register = register;
    }

    public TelemetryRegister Register { get; }
    public double? Value { get; set; }
    public string? RawValue { get; set; }

    public string DisplayValue
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(RawValue))
            {
                return RawValue;
            }

            return Value?.ToString("0.###") ?? "-";
        }
    }
}
