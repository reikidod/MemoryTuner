using System.Management;
using MemoryTuner.Models;

namespace MemoryTuner.Services;

public sealed class HardwareScanner
{
    public Task<HardwareReport> ScanAsync(CancellationToken ct = default) => Task.Run(() => Scan(ct), ct);

    private static HardwareReport Scan(CancellationToken ct)
    {
        var report = new HardwareReport();
        Try(report, "CPU", () => report.Cpu = One("Win32_Processor", o => new CpuInfo
        {
            Name = S(o, "Name"), Manufacturer = S(o, "Manufacturer"),
            Cores = I(o, "NumberOfCores"), LogicalProcessors = I(o, "NumberOfLogicalProcessors"),
            MaxClockMHz = U(o, "MaxClockSpeed")
        }), ct);
        Try(report, "Motherboard", () => report.Motherboard = One("Win32_BaseBoard", o => new BoardInfo
        {
            Manufacturer = S(o, "Manufacturer"), Product = S(o, "Product"), Version = S(o, "Version")
        }), ct);
        Try(report, "BIOS", () => report.Bios = One("Win32_BIOS", o => new BiosInfo
        {
            Manufacturer = S(o, "Manufacturer"), Version = S(o, "SMBIOSBIOSVersion"),
            ReleaseDate = Date(S(o, "ReleaseDate"))
        }), ct);
        Try(report, "GPU", () => report.Gpus = Many("Win32_VideoController", o => new GpuInfo
        {
            Name = S(o, "Name"), DriverVersion = S(o, "DriverVersion"),
            VideoProcessor = S(o, "VideoProcessor"), AdapterRamBytes = UL(o, "AdapterRAM")
        }).Where(x => x.Name != "Unknown").ToList(), ct);
        Try(report, "RAM", () =>
        {
            report.MemoryModules = Many("Win32_PhysicalMemory", o => new MemoryModuleInfo
            {
                DeviceLocator = S(o, "DeviceLocator"), BankLabel = S(o, "BankLabel"),
                DeviceId = S(o, "DeviceID"), Tag = S(o, "Tag"),
                Manufacturer = S(o, "Manufacturer"),
                PartNumber = S(o, "PartNumber").Replace("\0", "").Trim(),
                CapacityBytes = UL(o, "Capacity"),
                ConfiguredClockMHz = U(o, "ConfiguredClockSpeed"),
                SmbiosReportedSpeedMHz = U(o, "Speed"),
                SmbiosMemoryType = S(o, "SMBIOSMemoryType"),
                MemoryType = Decode(S(o, "SMBIOSMemoryType"))
            });

            foreach (var group in report.MemoryModules
                         .Where(x => x.DeviceLocator != "Unknown")
                         .GroupBy(x => x.DeviceLocator, StringComparer.OrdinalIgnoreCase)
                         .Where(g => g.Count() > 1))
            {
                report.Warnings.Add($"RAM: SMBIOS/WMI повторяет DeviceLocator «{group.Key}» для {group.Count()} записей; физические слоты не подтверждены.");
            }
        }, ct);
        return report;
    }

    private static void Try(HardwareReport report, string name, Action action, CancellationToken ct)
    {
        try { ct.ThrowIfCancellationRequested(); action(); }
        catch (Exception ex) { report.Warnings.Add(name + ": " + ex.Message); }
    }

    private static T? One<T>(string className, Func<ManagementObject, T> map) where T : class => Many(className, map).FirstOrDefault();

    private static List<T> Many<T>(string className, Func<ManagementObject, T> map)
    {
        var list = new List<T>();
        using var searcher = new ManagementObjectSearcher(new ManagementScope(@"\\.\root\cimv2"), new ObjectQuery("SELECT * FROM " + className));
        using var rows = searcher.Get();
        foreach (ManagementObject row in rows) { using (row) list.Add(map(row)); }
        return list;
    }

    private static string S(ManagementBaseObject o, string key) =>
        Convert.ToString(o[key])?.Trim() is { Length: > 0 } value ? value : "Unknown";
    private static int? I(ManagementBaseObject o, string key) => int.TryParse(Convert.ToString(o[key]), out var value) ? value : null;
    private static uint? U(ManagementBaseObject o, string key) => uint.TryParse(Convert.ToString(o[key]), out var value) ? value : null;
    private static ulong? UL(ManagementBaseObject o, string key) => ulong.TryParse(Convert.ToString(o[key]), out var value) ? value : null;
    private static string Date(string value)
    {
        try { return ManagementDateTimeConverter.ToDateTime(value).ToString("yyyy-MM-dd"); }
        catch { return value; }
    }
    private static string Decode(string value) => value switch
    {
        "20" => "DDR", "21" => "DDR2", "24" => "DDR3", "26" => "DDR4", "34" => "DDR5",
        "Unknown" => "Unknown", _ => $"SMBIOS code {value}"
    };
}
