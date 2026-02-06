namespace ModbusTelemetryTester.Services;

public sealed class DummyModbusClient : IModbusClient
{
    private readonly Random _random = new();

    public Task<ushort[]> ReadHoldingRegistersAsync(string host, int port, byte slaveId, int startAddress, int count, CancellationToken cancellationToken)
    {
        var data = new ushort[count];
        for (var i = 0; i < count; i++)
        {
            data[i] = (ushort)_random.Next(0, ushort.MaxValue);
        }

        return Task.FromResult(data);
    }
}
