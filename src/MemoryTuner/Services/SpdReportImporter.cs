using System.IO;\nusing System.Net;
using System.Text;
using System.Text.RegularExpressions;
using MemoryTuner.Models;

namespace MemoryTuner.Services;

/// <summary>Offline parser for user-exported Thaiphoon Burner HTML/text reports. No SPD bus access.</summary>
public sealed class SpdReportImporter
{
    private static readonly Regex Tags = new("<[^>]+>", RegexOptions.Compiled);
    private static readonly Regex MultiSpace = new(@"[ \t]+", RegexOptions.Compiled);

    public async Task<SpdReport> ImportAsync(string path, CancellationToken cancellationToken = default)
    {
        var ext = Path.GetExtension(path).ToLowerInvariant();
        if (!new[] { ".html", ".htm", ".txt", ".log" }.Contains(ext, StringComparer.OrdinalIgnoreCase))
            throw new InvalidDataException("Поддерживаются .html, .htm, .txt и .log. Бинарные SPD-дампы пока не поддерживаются.");
        var raw = await File.ReadAllTextAsync(path, Encoding.UTF8, cancellationToken);
        if (string.IsNullOrWhiteSpace(raw)) throw new InvalidDataException("Файл пуст.");

        var decoded = WebUtility.HtmlDecode(raw);
        decoded = Regex.Replace(decoded, @"</(tr|p|div|li|h[1-6])\s*>", Environment.NewLine, RegexOptions.IgnoreCase);
        decoded = Regex.Replace(decoded, @"</(td|th)\s*>", " | ", RegexOptions.IgnoreCase);
        decoded = Tags.Replace(decoded, " ");
        var lines = decoded.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(x => MultiSpace.Replace(x, " ").Trim()).Where(x => x.Length > 0).ToArray();

        var r = new SpdReport { SourceFile = Path.GetFileName(path) };
        r.ModuleManufacturer = Find(lines, "Module Manufacturer", "Module Vendor");
        r.ModulePartNumber = Find(lines, "Part Number", "Module Part Number", "DRAM Module Part Number");
        r.ModuleCapacity = Find(lines, "Module Size", "Module Capacity", "Capacity");
        r.ModuleType = Find(lines, "Module Type", "Memory Type", "DRAM Type");
        r.SpdRevision = Find(lines, "SPD Revision", "EEPROM Revision");
        r.DramManufacturer = Find(lines, "DRAM Manufacturer", "SDRAM Manufacturer", "DRAM IC Manufacturer");
        r.DramDieRevision = Find(lines, "DRAM Stepping", "Die Revision", "DRAM Die");
        r.DramDensity = Find(lines, "SDRAM Density", "DRAM Density", "Die Density");
        r.ModuleOrganization = Find(lines, "Module Organization", "SDRAM Device Organization", "Device Organization");
        r.RankCount = Find(lines, "Number of Ranks", "Ranks", "Rank Count");
        r.XmpProfile = Find(lines, "XMP Profile", "Extreme Memory Profile");
        r.XmpFrequency = Find(lines, "XMP Frequency", "XMP Data Rate");
        r.XmpTimings = Find(lines, "XMP Timings", "XMP Primary Timings");
        r.XmpVoltage = Find(lines, "XMP Voltage", "DRAM Voltage");

        var count = new[] { r.ModuleManufacturer, r.ModulePartNumber, r.DramManufacturer, r.DramDieRevision, r.ModuleOrganization, r.RankCount }.Count(x => x != "Not found");
        if (count == 0) r.Warnings.Add("Не найдены распознаваемые подписанные поля. Формат отчёта может отличаться.");
        if (r.DramManufacturer == "Not found") r.Warnings.Add("Производитель DRAM не указан явно — он не угадывается по бренду модуля.");
        if (r.RankCount == "Not found") r.Warnings.Add("Количество Rank не найдено.");
        if (r.ModulePartNumber == "Not found") r.Warnings.Add("Part Number модуля не найден.");
        r.Confidence = count >= 4 ? "Средняя — найдено несколько подписанных полей; сверьте с оригиналом" : count >= 1 ? "Низкая — извлечена часть данных; требуется ручная сверка" : "Не подтверждена — распознанных полей нет";
        return r;
    }

    private static string Find(string[] lines, params string[] labels)
    {
        foreach (var line in lines)
        foreach (var label in labels)
        {
            var m = Regex.Match(line, $@"(?<![\w]){Regex.Escape(label)}(?![\w])\s*[:=|]?\s*(?<value>[^|]+)?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (!m.Success) continue;
            var value = m.Groups["value"].Value.Trim(' ', '-', '—', '|', ';', ':', '=');
            if (value.Length > 0 && !labels.Any(x => value.Equals(x, StringComparison.OrdinalIgnoreCase)))
                return value.Length > 100 ? value[..100] : value;
        }
        return "Not found";
    }
}
