using System.Buffers.Binary;
using ModbusTelemetryTester.Models;

namespace ModbusTelemetryTester.Services;

public static class ModbusRegisterParser
{
    public static TelemetryValue ParseValue(TelemetryRegister register, IReadOnlyList<ushort> registers)
    {
        var value = new TelemetryValue(register);
        if (registers.Count == 0)
        {
            value.RawValue = "无数据";
            return value;
        }

        var raw = GetRawValue(register, registers);
        if (raw is null)
        {
            value.RawValue = "格式不支持";
            return value;
        }

        value.Value = raw.Value * register.Scale + register.Offset;
        return value;
    }

    private static double? GetRawValue(TelemetryRegister register, IReadOnlyList<ushort> registers)
    {
        var dataType = register.RegisterDataType.Trim().ToLowerInvariant();
        return dataType switch
        {
            "uint16" or "uint16_t" or "uint16_t;" => registers[0],
            "int16" or "int16_t" => (short)registers[0],
            "uint8" or "uint8_t" => (byte)(registers[0] & 0xFF),
            "int32" or "int32_t" => (int)ToUInt32(registers),
            "uint32" or "uint32_t" => ToUInt32(registers),
            "float32" => ToFloat32(registers),
            "uint64" or "uint64_t" => ToUInt64(registers),
            "float64" => ToFloat64(registers),
            _ => null
        };
    }

    private static uint ToUInt32(IReadOnlyList<ushort> registers)
    {
        if (registers.Count < 2)
        {
            return 0;
        }

        return ((uint)registers[0] << 16) | registers[1];
    }

    private static ulong ToUInt64(IReadOnlyList<ushort> registers)
    {
        if (registers.Count < 4)
        {
            return 0;
        }

        return ((ulong)registers[0] << 48)
            | ((ulong)registers[1] << 32)
            | ((ulong)registers[2] << 16)
            | registers[3];
    }

    private static float ToFloat32(IReadOnlyList<ushort> registers)
    {
        var value = ToUInt32(registers);
        Span<byte> buffer = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(buffer, value);
        return BitConverter.ToSingle(buffer);
    }

    private static double ToFloat64(IReadOnlyList<ushort> registers)
    {
        var value = ToUInt64(registers);
        Span<byte> buffer = stackalloc byte[8];
        BinaryPrimitives.WriteUInt64BigEndian(buffer, value);
        return BitConverter.ToDouble(buffer);
    }
}
