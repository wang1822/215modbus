using System.Globalization;
using ModbusTelemetryTester.Models;

namespace ModbusTelemetryTester.Services;

public static class TelemetryMapLoader
{
    public static IReadOnlyList<TelemetryRegister> LoadFromCsv(string path)
    {
        if (!File.Exists(path))
        {
            return Array.Empty<TelemetryRegister>();
        }

        var registers = new List<TelemetryRegister>();
        using var stream = File.OpenRead(path);
        using var reader = new StreamReader(stream);

        string? line;
        var isHeader = true;
        while ((line = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (isHeader)
            {
                isHeader = false;
                continue;
            }

            var fields = CsvLineParser.Split(line);
            if (fields.Count < 13)
            {
                continue;
            }

            registers.Add(new TelemetryRegister
            {
                Group = fields[0],
                StartAddress = ParseInt(fields[1]),
                RegisterCount = ParseInt(fields[2]),
                Name = fields[3],
                DisplayName = fields[4],
                Access = fields[5],
                Unit = fields[6],
                DataType = fields[7],
                RegisterDataType = fields[8],
                Scale = ParseDouble(fields[9], 1),
                Offset = ParseDouble(fields[10], 0),
                Range = fields[11],
                Description = fields[12]
            });
        }

        return registers;
    }

    private static int ParseInt(string? value)
        => int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : 0;

    private static double ParseDouble(string? value, double fallback)
        => double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ? result : fallback;

    private static class CsvLineParser
    {
        public static List<string> Split(string line)
        {
            var result = new List<string>();
            var current = new List<char>();
            var inQuotes = false;

            for (var i = 0; i < line.Length; i++)
            {
                var ch = line[i];
                if (ch == '"')
                {
                    inQuotes = !inQuotes;
                    continue;
                }

                if (ch == ',' && !inQuotes)
                {
                    result.Add(new string(current.ToArray()).Trim());
                    current.Clear();
                    continue;
                }

                current.Add(ch);
            }

            result.Add(new string(current.ToArray()).Trim());
            return result;
        }
    }
}
