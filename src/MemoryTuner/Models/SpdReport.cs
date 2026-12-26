namespace MemoryTuner.Models;

public sealed class SpdReport
{
    public DateTime ImportedAtUtc { get; set; } = DateTime.UtcNow;
    public string SourceFile { get; set; } = "";
    public string SourceFormat { get; set; } = "Thaiphoon Burner HTML/text report";
    public string ModuleManufacturer { get; set; } = "Not found";
    public string ModulePartNumber { get; set; } = "Not found";
    public string ModuleCapacity { get; set; } = "Not found";
    public string ModuleType { get; set; } = "Not found";
    public string SpdRevision { get; set; } = "Not found";
    public string DramManufacturer { get; set; } = "Not found";
    public string DramDieRevision { get; set; } = "Not found";
    public string DramDensity { get; set; } = "Not found";
    public string ModuleOrganization { get; set; } = "Not found";
    public string RankCount { get; set; } = "Not found";
    public string XmpProfile { get; set; } = "Not found";
    public string XmpFrequency { get; set; } = "Not found";
    public string XmpTimings { get; set; } = "Not found";
    public string XmpVoltage { get; set; } = "Not found";
    public string Confidence { get; set; } = "Low — imported text fields require review";
    public List<string> Warnings { get; set; } = [];
}
