using System.Windows;
using Microsoft.Win32;
using MemoryTuner.Models;
using MemoryTuner.Services;

namespace MemoryTuner;

public partial class MainWindow : Window
{
    private readonly HardwareScanner scanner = new();
    private readonly SpdReportImporter spdImporter = new();
    private HardwareReport? report;
    private SpdReport? spdReport;
    public MainWindow() => InitializeComponent();

    private async void Scan_Click(object sender, RoutedEventArgs e)
    {
        ScanButton.IsEnabled = false; ExportButton.IsEnabled = false; StatusText.Text = "Сканирование оборудования…"; WarningText.Text = "";
        try
        {
            report = await scanner.ScanAsync();
            CpuText.Text = report.Cpu?.Name ?? "Не определён";
            CpuSub.Text = $"{report.Cpu?.Cores?.ToString() ?? "?"} ядер / {report.Cpu?.LogicalProcessors?.ToString() ?? "?"} потоков • Max {report.Cpu?.MaxClockMHz?.ToString() ?? "?"} MHz";
            BoardText.Text = $"{report.Motherboard?.Manufacturer} {report.Motherboard?.Product}";
            BiosSub.Text = $"BIOS {report.Bios?.Version} • {report.Bios?.ReleaseDate}";
            GpuText.Text = report.Gpus.Count == 0 ? "Не обнаружена" : string.Join(Environment.NewLine, report.Gpus.Select(x => x.Name));
            GpuSub.Text = string.Join(" | ", report.Gpus.Select(x => x.DriverVersion));
            var bytes = report.MemoryModules.Where(x => x.CapacityBytes.HasValue).Sum(x => (double)x.CapacityBytes!.Value);
            RamText.Text = $"{report.MemoryModules.Count} записей WMI • {bytes / 1073741824d:0.#} ГБ";
            RamSub.Text = string.Join(Environment.NewLine, report.MemoryModules.Select(x => $"{x.DeviceLocator} / {x.BankLabel}: {x.Manufacturer} {x.PartNumber}"));
            var dup = report.MemoryModules.Where(x => x.DeviceLocator != "Unknown").GroupBy(x => x.DeviceLocator, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
            RamGrid.ItemsSource = report.MemoryModules.Select((x, i) => new RamRow { Slot = dup.Contains(x.DeviceLocator) ? $"{x.DeviceLocator} · запись {i + 1}" : x.DeviceLocator, Bank = x.BankLabel, Part = $"{x.Manufacturer} {x.PartNumber}", Capacity = x.CapacityBytes.HasValue ? (x.CapacityBytes.Value / 1073741824d).ToString("0.#") : "?", ConfiguredClock = x.ConfiguredClockMHz?.ToString() ?? "?", SmbiosSpeed = x.SmbiosReportedSpeedMHz?.ToString() ?? "?" }).ToList();
            StatusText.Text = "Сканирование завершено"; TimeText.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            WarningText.Text = report.Warnings.Count == 0 ? "WMI опрос завершён. SPD импортируется отдельно." : string.Join(" • ", report.Warnings);
            ExportButton.IsEnabled = true;
        }
        catch (Exception ex) { StatusText.Text = "Ошибка сканирования"; WarningText.Text = ex.Message; }
        finally { ScanButton.IsEnabled = true; }
    }

    private async void ImportSpd_Click(object sender, RoutedEventArgs e)
    {
        var d = new OpenFileDialog { Title = "Выберите экспорт Thaiphoon Burner", Filter = "SPD reports (*.html;*.htm;*.txt;*.log)|*.html;*.htm;*.txt;*.log|All files (*.*)|*.*" };
        if (d.ShowDialog() != true) return;
        ImportSpdButton.IsEnabled = false; StatusText.Text = "Импорт SPD-отчёта…";
        try
        {
            spdReport = await spdImporter.ImportAsync(d.FileName);
            if (report is not null) report.ImportedSpdReport = spdReport;
            SpdSourceText.Text = $"Источник: {spdReport.SourceFile} • {spdReport.ImportedAtUtc.ToLocalTime():yyyy-MM-dd HH:mm:ss}";
            SpdConfidenceText.Text = $"Достоверность извлечения: {spdReport.Confidence}";
            var details = new List<string>
            {
                $"Производитель модуля: {spdReport.ModuleManufacturer}", $"Part Number: {spdReport.ModulePartNumber}",
                $"Ёмкость: {spdReport.ModuleCapacity}", $"Тип модуля: {spdReport.ModuleType}", $"Версия SPD: {spdReport.SpdRevision}",
                $"Производитель DRAM: {spdReport.DramManufacturer}", $"Ревизия / die: {spdReport.DramDieRevision}",
                $"Плотность DRAM: {spdReport.DramDensity}", $"Организация: {spdReport.ModuleOrganization}",
                $"Количество Rank: {spdReport.RankCount}", $"XMP: {spdReport.XmpProfile} • {spdReport.XmpFrequency} • {spdReport.XmpTimings} • {spdReport.XmpVoltage}",
                "", "Предупреждения:"
            };
            details.AddRange(spdReport.Warnings.Select(x => "• " + x));
            SpdDetailsText.Text = string.Join(Environment.NewLine, details);
            StatusText.Text = "SPD-отчёт импортирован"; WarningText.Text = "Импорт офлайн. Значения требуют сверки с исходным отчётом.";
        }
        catch (Exception ex) { StatusText.Text = "Ошибка импорта SPD"; WarningText.Text = ex.Message; }
        finally { ImportSpdButton.IsEnabled = true; }
    }

    private async void Export_Click(object sender, RoutedEventArgs e)
    {
        if (report is null) return;
        var d = new SaveFileDialog { Filter = "JSON (*.json)|*.json", FileName = $"MemoryTuner-{DateTime.Now:yyyyMMdd-HHmmss}.json" };
        if (d.ShowDialog() != true) return;
        try { await ReportExporter.ExportAsync(report, d.FileName); StatusText.Text = "JSON сохранён"; }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Экспорт", MessageBoxButton.OK, MessageBoxImage.Error); }
    }

    private sealed class RamRow
    {
        public string Slot { get; set; } = ""; public string Bank { get; set; } = ""; public string Part { get; set; } = "";
        public string Capacity { get; set; } = ""; public string ConfiguredClock { get; set; } = ""; public string SmbiosSpeed { get; set; } = "";
    }
}
