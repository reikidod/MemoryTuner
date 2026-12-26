using System.Management;
using MemoryTuner.Models;
namespace MemoryTuner.Services;
/// <summary>Read-only Windows WMI inventory. Never writes BIOS, SPD, SMBus or device settings.</summary>
public sealed class HardwareScanner
{
 public Task<HardwareReport> ScanAsync(CancellationToken ct=default) => Task.Run(()=>Scan(ct),ct);
 private static HardwareReport Scan(CancellationToken ct)
 {
  var r=new HardwareReport();
  Try(r,"CPU",()=>r.Cpu=One("Win32_Processor",o=>new CpuInfo { Name=S(o,"Name"),Manufacturer=S(o,"Manufacturer"),Cores=I(o,"NumberOfCores"),LogicalProcessors=I(o,"NumberOfLogicalProcessors"),MaxClockMHz=U(o,"MaxClockSpeed") }),ct);
  Try(r,"Motherboard",()=>r.Motherboard=One("Win32_BaseBoard",o=>new BoardInfo { Manufacturer=S(o,"Manufacturer"),Product=S(o,"Product"),Version=S(o,"Version") }),ct);
  Try(r,"BIOS",()=>r.Bios=One("Win32_BIOS",o=>new BiosInfo { Manufacturer=S(o,"Manufacturer"),Version=S(o,"SMBIOSBIOSVersion"),ReleaseDate=Date(S(o,"ReleaseDate")) }),ct);
  Try(r,"GPU",()=>r.Gpus=Many("Win32_VideoController",o=>new GpuInfo { Name=S(o,"Name"),DriverVersion=S(o,"DriverVersion"),VideoProcessor=S(o,"VideoProcessor"),AdapterRamBytes=UL(o,"AdapterRAM") }).Where(x=>x.Name!="Unknown").ToList(),ct);
  Try(r,"RAM",()=>r.MemoryModules=Many("Win32_PhysicalMemory",o=>{var code=S(o,"SMBIOSMemoryType");return new MemoryModuleInfo { DeviceLocator=S(o,"DeviceLocator"),Manufacturer=S(o,"Manufacturer"),PartNumber=S(o,"PartNumber").Replace("\0","").Trim(),CapacityBytes=UL(o,"Capacity"),ConfiguredClockMHz=U(o,"ConfiguredClockSpeed"),RatedSpeedMHz=U(o,"Speed"),SmbiosMemoryType=code,MemoryType=Decode(code) };}),ct);
  return r;
 }
 private static void Try(HardwareReport r,string name,Action a,CancellationToken ct){try{ct.ThrowIfCancellationRequested();a();}catch(Exception e){r.Warnings.Add(name+": "+e.Message);}}
 private static T? One<T>(string c,Func<ManagementObject,T> f) where T:class=>Many(c,f).FirstOrDefault();
 private static List<T> Many<T>(string c,Func<ManagementObject,T> f)
 {
  var list=new List<T>();using var s=new ManagementObjectSearcher(new ManagementScope(@"\\.\root\cimv2"),new ObjectQuery("SELECT * FROM "+c));using var rows=s.Get();
  foreach(ManagementObject row in rows){using(row)list.Add(f(row));}return list;
 }
 private static string S(ManagementBaseObject o,string k)=>Convert.ToString(o[k])?.Trim() is {Length:>0} v?v:"Unknown";
 private static int? I(ManagementBaseObject o,string k)=>int.TryParse(Convert.ToString(o[k]),out var v)?v:null;
 private static uint? U(ManagementBaseObject o,string k)=>uint.TryParse(Convert.ToString(o[k]),out var v)?v:null;
 private static ulong? UL(ManagementBaseObject o,string k)=>ulong.TryParse(Convert.ToString(o[k]),out var v)?v:null;
 private static string Date(string v){try{return ManagementDateTimeConverter.ToDateTime(v).ToString("yyyy-MM-dd");}catch{return v;}}
 private static string Decode(string v)=>v switch{"20"=>"DDR","21"=>"DDR2","24"=>"DDR3","26"=>"DDR4","34"=>"DDR5","Unknown"=>"Unknown",_=>$"SMBIOS code {v}"};
}