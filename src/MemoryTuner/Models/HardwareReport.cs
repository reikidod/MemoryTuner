namespace MemoryTuner.Models;

public sealed class HardwareReport
{
    public DateTime ScanTimeUtc { get; set; } = DateTime.UtcNow;
    public string ComputerName { get; set; } = Environment.MachineName;
    public CpuInfo? Cpu { get; set; }
    public BoardInfo? Motherboard { get; set; }
    public BiosInfo? Bios { get; set; }
    public List<GpuInfo> Gpus { get; set; } = [];
    public List<MemoryModuleInfo> MemoryModules { get; set; } = [];
    public List<string> Warnings { get; set; } = [];\n    public SpdReport? ImportedSpdReport { get; set; }
}
public sealed class CpuInfo
{
    public string Name { get; set; } = "Unknown"; public string Manufacturer { get; set; } = "Unknown";
    public int? Cores { get; set; } public int? LogicalProcessors { get; set; } public uint? MaxClockMHz { get; set; }
}
public sealed class BoardInfo { public string Manufacturer { get; set; } = "Unknown"; public string Product { get; set; } = "Unknown"; public string Version { get; set; } = "Unknown"; }
public sealed class BiosInfo { public string Manufacturer { get; set; } = "Unknown"; public string Version { get; set; } = "Unknown"; public string ReleaseDate { get; set; } = "Unknown"; }
public sealed class GpuInfo { public string Name { get; set; } = "Unknown"; public string DriverVersion { get; set; } = "Unknown"; public string VideoProcessor { get; set; } = "Unknown"; public ulong? AdapterRamBytes { get; set; } }

public sealed class MemoryModuleInfo
{
    // SMBIOS/WMI identifiers; not guaranteed physical DIMM slot names.
    public string DeviceLocator { get; set; } = "Unknown";
    public string BankLabel { get; set; } = "Unknown";
    public string DeviceId { get; set; } = "Unknown";
    public string Tag { get; set; } = "Unknown";
    public string Manufacturer { get; set; } = "Unknown";
    public string PartNumber { get; set; } = "Unknown";
    public ulong? CapacityBytes { get; set; }

    // WMI/SMBIOS values only; not live memory-controller measurements or direct SPD reads.
    public uint? ConfiguredClockMHz { get; set; }
    public uint? SmbiosReportedSpeedMHz { get; set; }
    public string SmbiosMemoryType { get; set; } = "Unknown";
    public string MemoryType { get; set; } = "Unknown";
    public string DramIc { get; set; } = "Not identified — SPD report required";
    public string Rank { get; set; } = "Not reliably exposed by WMI";
}
