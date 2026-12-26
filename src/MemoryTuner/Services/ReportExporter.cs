using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using MemoryTuner.Models;
namespace MemoryTuner.Services;
public static class ReportExporter
{
 public static async Task ExportAsync(HardwareReport report,string path,CancellationToken ct=default)
 {
  var opt=new JsonSerializerOptions{WriteIndented=true,DefaultIgnoreCondition=JsonIgnoreCondition.WhenWritingNull};
  await using var stream=File.Create(path);await JsonSerializer.SerializeAsync(stream,report,opt,ct);
 }
}