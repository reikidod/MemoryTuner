using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using MemoryTuner.Models;

namespace MemoryTuner.Services;

/// <summary>
/// Imports user-exported Thaiphoon Burner HTML/text reports. This does not access SPD hardware.
/// Values are extracted only when a labelled field is present in the report.
/// </summary>
public sealed class SpdReportImporter
{
    private static readonly Regex Tags = new("<[^>]+>", RegexOptions.Compiled);
    private static readonly Regex Spaces = new(@"[\\t\\r\\n ]+", RegexOptions.Compiled);
    private static readonly Regex[] Separators =
    [
        new(@"\\s*[:=]\\s*", RegexOptions.Compiled),
        new(@"\\s{2,}", RegexOptions.Compiled)
    ];

    public async Task<SpdReport> ImportAsync(string path, CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(path).ToLowerInvariant();
        if (extension is not (".html" or ".htm" or ".txt" or ".log"))
            throw new InvalidDataException("Поддерживаются отчёты .html, .htm, .txt и .log. Бинарные дампы SPD пока не поддерживаются.");

        var raw = await File.ReadAllTextAsync(path, Encoding.UTF8, cancellationToken);
        if (string.IsNullOrWhiteSpace(raw))
            throw new InvalidDataException("Файл пуст.");

        var text = Normalize(raw);
        var report = new SpdReport { SourceFile = Path.GetFileName(path) };
        report.ModuleManufacturer = Find(text, "Module Manufacturer", "Manufacturer", "Module Vendor");
        report.ModulePartNumber = Find(text, "Part Number", "Module Part Number", "DRAM Module Part Number");
        report.ModuleCapacity = Find(text, "Module Size", "Module Capacity", "Capacity");
        report.ModuleType = Find(text, "Module Type", "Memory Type", "DRAM Type");
        report.SpdRevision = Find(text, "SPD Revision", "EEPROM Revision");
        report.DramManufacturer = Find(text, "DRAM Manufacturer", "SDRAM Manufacturer", "DRAM IC Manufacturer", "Manufacturer ID");
        report.DramDieRevision = Find(text, "DRAM Stepping", "Die Revision", "DRAM Die", "Revision");
        report.DramDensity = Find(text, "SDRAM Density", "DRAM Density", "Die Density");
        report.ModuleOrganization = Find(text, "Module Organization", "SDRAM Device Organization", "Device Organization");
        report.RankCount = Find(text, "Number of Ranks", "Ranks", "Rank");
        report.XmpProfile = Find(text, "XMP Profile", "Extreme Memory Profile");
        report.XmpFrequency = Find(text, "XMP Frequency", "XMP Data Rate", "XMP-3200", "XMP-3600");
        report.XmpTimings = Find(text, "XMP Timings", "XMP Primary Timings", "CAS Latency");
        report.XmpVoltage = Find(text, "XMP Voltage", "DRAM Voltage", "Voltage");

        var found = new[]
        {
            report.ModuleManufacturer, report.ModulePartNumber, report.DramManufacturer,
            report.DramDieRevision, report.ModuleOrganization, report.RankCount
        }.Count(x => x != "Not found");

        if (found == 0)
            report.Warnings.Add("Не найдены распознаваемые подписанные поля SPD. Возможно, формат отчёта отличается от поддерживаемого.");
        if (report.DramManufacturer == "Not found")
            report.Warnings.Add("Производитель DRAM не указан явно; он не будет угадан по бренду модуля.");
        if (report.RankCount == "Not found")
            report.Warnings.Add("Количество Rank не найдено в отчёте.");
        if (report.ModulePartNumber == "Not found")
            report.Warnings.Add("Part Number модуля не найден.");

        report.Confidence = found >= 4 ? "Medium — several labelled SPD fields extracted; verify against original report"
            : found >= 1 ? "Low — partial extraction; verify manually"
            : "Unverified — no recognised labelled fields";
        return report;
    }

    private static string Normalize(string input)
    {
        var decoded = WebUtility.HtmlDecode(input);
        decoded = Tags.Replace(decoded, " ");
        decoded = decoded.Replace("&nbsp;", " ", StringComparison.OrdinalIgnoreCase);
        return Spaces.Replace(decoded, " ").Trim();
    }

    private static string Find(string text, params string[] labels)
    {
        foreach (var label in labels)
        {
            var escaped = Regex.Escape(label);
            var match = Regex.Match(text,
                $@"(?<![\\w]){escaped}(?![\\w])\\s*[:=]\\s*(?<value>.{{1,100}}?)(?=\\s{{2,}}|$)",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (match.Success)
            {
                var value = match.Groups["value"].Value.Trim(' ', '-', '—', '|', ';');
                if (!string.IsNullOrWhiteSpace(value)) return value;
            }
        }

        // Fallback for HTML reports rendered as table rows: label followed by a value.
        foreach (var label in labels)
        {
            var match = Regex.Match(text,
                $@"(?<![\\w]){Regex.Escape(label)}(?![\\w])\\s+(?<value>[A-Za-z0-9][A-Za-z0-9 ._+()/-]{{1,80}})",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (match.Success) return match.Groups["value"].Value.Trim();
        }
        return "Not found";
    }
}
