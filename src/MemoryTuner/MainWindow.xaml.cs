using System.Windows;
using Microsoft.Win32;
using MemoryTuner.Models;
using MemoryTuner.Services;
namespace MemoryTuner;
public partial class MainWindow : Window
{
 private readonly HardwareScanner scanner=new();private HardwareReport? report;
 public MainWindow()=>InitializeComponent();
 private async void Scan_Click(object sender,RoutedEventArgs e)
 {
  ScanButton.IsEnabled=false;ExportButton.IsEnabled=false;StatusText.Text="Сканирование оборудования…";WarningText.Text="";
  try{
   report=await scanner.ScanAsync();
   CpuText.Text=report.Cpu?.Name??"Не определён";CpuSub.Text=$"{report.Cpu?.Cores?.ToString()??"?"} ядер / {report.Cpu?.LogicalProcessors?.ToString()??"?"} потоков • Max {report.Cpu?.MaxClockMHz?.ToString()??"?"} MHz";
   BoardText.Text=$"{report.Motherboard?.Manufacturer} {report.Motherboard?.Product}";BiosSub.Text=$"BIOS {report.Bios?.Version} • {report.Bios?.ReleaseDate}";
   GpuText.Text=report.Gpus.Count==0?"Не обнаружена":string.Join(Environment.NewLine,report.Gpus.Select(x=>x.Name));GpuSub.Text=string.Join(" | ",report.Gpus.Select(x=>x.DriverVersion));
   var total=report.MemoryModules.Where(x=>x.CapacityBytes.HasValue).Sum(x=>(double)x.CapacityBytes!.Value);RamText.Text=$"{report.MemoryModules.Count} модулей • {total/1073741824d:0.#} ГБ";
   RamSub.Text=string.Join(Environment.NewLine,report.MemoryModules.Select(x=>$"{x.DeviceLocator}: {x.Manufacturer} {x.PartNumber}"));
   RamGrid.ItemsSource=report.MemoryModules.Select(x=>new RamRow{Slot=x.DeviceLocator,Vendor=x.Manufacturer,Part=x.PartNumber,Capacity=x.CapacityBytes.HasValue?(x.CapacityBytes.Value/1073741824d).ToString("0.#"):"?",Clock=x.ConfiguredClockMHz?.ToString()??"?",Ic=x.DramIc}).ToList();
   StatusText.Text="Сканирование завершено";TimeText.Text=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");WarningText.Text=report.Warnings.Count==0?"WMI опрос завершён без ошибок.":string.Join(" • ",report.Warnings);ExportButton.IsEnabled=true;
  }catch(Exception ex){StatusText.Text="Ошибка";WarningText.Text=ex.Message;}finally{ScanButton.IsEnabled=true;}
 }
 private async void Export_Click(object sender,RoutedEventArgs e)
 {
  if(report is null)return;var d=new SaveFileDialog{Filter="JSON (*.json)|*.json",FileName=$"MemoryTuner-{DateTime.Now:yyyyMMdd-HHmmss}.json"};if(d.ShowDialog()!=true)return;
  try{await ReportExporter.ExportAsync(report,d.FileName);StatusText.Text="JSON сохранён";}catch(Exception ex){MessageBox.Show(ex.Message,"Экспорт",MessageBoxButton.OK,MessageBoxImage.Error);}
 }
 private sealed class RamRow{public string Slot{get;set;}="";public string Vendor{get;set;}="";public string Part{get;set;}="";public string Capacity{get;set;}="";public string Clock{get;set;}="";public string Ic{get;set;}="";}
}