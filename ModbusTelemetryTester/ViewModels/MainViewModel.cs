using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;
using ModbusTelemetryTester.Models;
using ModbusTelemetryTester.Services;

namespace ModbusTelemetryTester.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly IModbusClient _client = new DummyModbusClient();
    private string _host = "127.0.0.1";
    private int _port = 502;
    private byte _slaveId = 1;
    private int _startAddress;
    private int _registerCount = 120;
    private string _filterText = string.Empty;
    private string _statusMessage = "未连接";

    public MainViewModel()
    {
        ConnectCommand = new RelayCommand(Connect);
        ReadCommand = new RelayCommand(async () => await ReadTelemetryAsync());
        SimulateCommand = new RelayCommand(async () => await SimulateTelemetryAsync());

        Values = new ObservableCollection<TelemetryValue>();
        FilteredValues = CollectionViewSource.GetDefaultView(Values);
        FilteredValues.Filter = FilterValues;

        LoadRegisterMap();
    }

    public string Host
    {
        get => _host;
        set => SetProperty(ref _host, value);
    }

    public int Port
    {
        get => _port;
        set => SetProperty(ref _port, value);
    }

    public byte SlaveId
    {
        get => _slaveId;
        set => SetProperty(ref _slaveId, value);
    }

    public int StartAddress
    {
        get => _startAddress;
        set => SetProperty(ref _startAddress, value);
    }

    public int RegisterCount
    {
        get => _registerCount;
        set => SetProperty(ref _registerCount, value);
    }

    public string FilterText
    {
        get => _filterText;
        set
        {
            SetProperty(ref _filterText, value);
            FilteredValues.Refresh();
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public ObservableCollection<TelemetryValue> Values { get; }

    public ICollectionView FilteredValues { get; }

    public RelayCommand ConnectCommand { get; }
    public RelayCommand ReadCommand { get; }
    public RelayCommand SimulateCommand { get; }

    private void Connect()
    {
        StatusMessage = "已准备连接（当前示例使用模拟客户端）";
    }

    private async Task ReadTelemetryAsync()
    {
        StatusMessage = "读取中...";
        var registers = await _client.ReadHoldingRegistersAsync(Host, Port, SlaveId, StartAddress, RegisterCount, CancellationToken.None);
        UpdateValues(registers);
        StatusMessage = $"读取完成：{registers.Length} 个寄存器";
    }

    private async Task SimulateTelemetryAsync()
    {
        StatusMessage = "模拟读取中...";
        var registers = await _client.ReadHoldingRegistersAsync(Host, Port, SlaveId, StartAddress, RegisterCount, CancellationToken.None);
        UpdateValues(registers);
        StatusMessage = "模拟读取完成";
    }

    private void UpdateValues(IReadOnlyList<ushort> registers)
    {
        foreach (var telemetryValue in Values)
        {
            var register = telemetryValue.Register;
            var offset = register.StartAddress - StartAddress;
            if (offset < 0 || offset + register.RegisterCount > registers.Count)
            {
                telemetryValue.RawValue = "超出读取范围";
                telemetryValue.Value = null;
                continue;
            }

            var slice = registers.Skip(offset).Take(register.RegisterCount).ToArray();
            var parsed = ModbusRegisterParser.ParseValue(register, slice);
            telemetryValue.Value = parsed.Value;
            telemetryValue.RawValue = parsed.RawValue;
        }

        FilteredValues.Refresh();
    }

    private bool FilterValues(object obj)
    {
        if (obj is not TelemetryValue value)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(FilterText))
        {
            return true;
        }

        var text = FilterText.Trim();
        return value.Register.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
            || value.Register.DisplayName.Contains(text, StringComparison.OrdinalIgnoreCase)
            || value.Register.Group.Contains(text, StringComparison.OrdinalIgnoreCase);
    }

    private void LoadRegisterMap()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data", "telemetry-map.csv");
        var registers = TelemetryMapLoader.LoadFromCsv(path);
        Values.Clear();
        foreach (var register in registers)
        {
            Values.Add(new TelemetryValue(register));
        }

        StatusMessage = $"已加载映射：{registers.Count} 条";
    }
}
