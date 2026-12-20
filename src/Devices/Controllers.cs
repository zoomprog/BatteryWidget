using System;
using System.Collections.Generic;
using Windows.Gaming.Input;
using Windows.System.Power;

public partial class Peripheral {
 internal static int Capacity(int? left,int? full){
  if(!left.HasValue||!full.HasValue||full<=0||left<0||left>full)return -1;
  return (int)Math.Round(100.0*left.Value/full.Value);
 }
 static void ControllerReports(List<Peripheral> items){
  // Windows.Gaming.Input and XInput do not expose a common slot ID.
  // Never assign one controller's percentage to another by position.
  var reports=new List<Peripheral>();
  foreach(var pad in RawGameController.RawGameControllers){
   try{
    var report=pad.TryGetBatteryReport();
    if(report==null||report.Status==BatteryStatus.NotPresent)continue;
    int level=Capacity(report.RemainingCapacityInMilliwattHours,report.FullChargeCapacityInMilliwattHours);
    if(level<0)continue;
    string name=pad.DisplayName;
    if(string.IsNullOrWhiteSpace(name))name="Gamepad";
    var known=items.Find(x=>string.Equals(x.Name,name,StringComparison.OrdinalIgnoreCase));
    string status=report.Status==BatteryStatus.Charging?"Заряжается":"Windows";
    if(known!=null){
     if(known.Percent<0){known.Percent=level;known.Status=status;known.DeviceKind=2;}
     continue;
    }
    var row=new Peripheral(name,status,level);
    if(!string.IsNullOrEmpty(pad.NonRoamableId))
     row.Id="pad:"+Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(pad.NonRoamableId));
    reports.Add(row);
   }catch(Exception e){Console.WriteLine(e.Message);}
  }
  if(reports.Count==0)return;
  var generic=items.FindAll(x=>x.Pad&&x.Name.StartsWith("Геймпад ",StringComparison.Ordinal));
  if(generic.Count==reports.Count)foreach(var row in generic)items.Remove(row);
  items.AddRange(reports);
 }
}
