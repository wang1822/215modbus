namespace ModbusTelemetryTester.Services;

public interface IModbusClient
{
    Task<ushort[]> ReadHoldingRegistersAsync(string host, int port, byte slaveId, int startAddress, int count, CancellationToken cancellationToken);
}
