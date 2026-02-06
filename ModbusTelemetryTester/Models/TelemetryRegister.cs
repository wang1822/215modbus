namespace ModbusTelemetryTester.Models;

public sealed class TelemetryRegister
{
    public string Group { get; init; } = string.Empty;
    public int StartAddress { get; init; }
    public int RegisterCount { get; init; }
    public string Name { get; init; } = string.Empty;
    public string DisplayName { get; init; } = string.Empty;
    public string Access { get; init; } = string.Empty;
    public string Unit { get; init; } = string.Empty;
    public string DataType { get; init; } = string.Empty;
    public string RegisterDataType { get; init; } = string.Empty;
    public double Scale { get; init; } = 1.0;
    public double Offset { get; init; }
    public string Range { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
}
