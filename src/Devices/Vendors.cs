using System;
using System.IO;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

partial class Devices {
 internal enum Protocol { Shark, Lenovo, Inzone, Buds, Nova5, GameBuds, Razer, Core, Aerox, Arctis1, Arctis7, Plus, NovaSteps, Nova, Bragi, Nxp, Haste, Cloud2, Cloud3, X9, Neptune, Compx, HidPlus }
 internal sealed class Model {
  public string Brand,Name;
  public int Kind,Page;
  public Protocol Mode;
 }
 static readonly Dictionary<string,Model> Models=BuildModels();
 static Dictionary<string,Model> BuildModels(){
  var list=new Dictionary<string,Model>();
  Action<string,string,string,int,Protocol,int,string> add=(vid,pids,brand,kind,mode,page,name)=>{
   foreach(string pid in pids.Split(','))list.Add(vid+pid,new Model{Brand=brand,Name=name,Kind=kind,Mode=mode,Page=page});
  };
  add("1532","0062","Razer",1,Protocol.Razer,0x0,"Atheris");
  add("1532","006f","Razer",1,Protocol.Razer,0x0,"Lancehead");
  add("1532","0072","Razer",1,Protocol.Razer,0x0,"Mamba Wireless");
  add("1532","0077","Razer",1,Protocol.Razer,0x0,"Pro Click");
  add("1532","007d","Razer",1,Protocol.Razer,0x0,"DeathAdder V2 Pro");
  add("1532","0088","Razer",1,Protocol.Razer,0x0,"Basilisk Ultimate");
  add("1532","0090","Razer",1,Protocol.Razer,0x0,"Naga Pro");
  add("1532","0094","Razer",1,Protocol.Razer,0x0,"Orochi V2");
  add("1532","009a","Razer",1,Protocol.Razer,0x0,"Pro Click Mini");
  add("1532","009c","Razer",1,Protocol.Razer,0x0,"DeathAdder V2 X");
  add("1532","009f","Razer",1,Protocol.Razer,0x0,"Viper Mini SE");
  add("1532","00a6","Razer",1,Protocol.Razer,0x0,"Viper V2 Pro");
  add("1532","00a8","Razer",1,Protocol.Razer,0x0,"Naga V2 Pro");
  add("1532","00ab","Razer",1,Protocol.Razer,0x0,"Basilisk V3 Pro");
  add("1532","00b0","Razer",1,Protocol.Razer,0x0,"Cobra Pro");
  add("1532","00b3","Razer",1,Protocol.Razer,0x0,"HyperPolling");
  add("1532","00b4","Razer",1,Protocol.Razer,0x0,"Naga V2 HyperSpeed");
  add("1532","00b7,00c3","Razer",1,Protocol.Razer,0x0,"DeathAdder V3 Pro");
  add("1532","00b8","Razer",1,Protocol.Razer,0x0,"Viper V3 HyperSpeed");
  add("1532","00b9","Razer",1,Protocol.Razer,0x0,"Basilisk V3 X");
  add("1532","00c1","Razer",1,Protocol.Razer,0x0,"Viper V3 Pro");
  add("1532","00c5","Razer",1,Protocol.Razer,0x0,"DeathAdder V3 HyperSpeed");
  add("1532","00c8","Razer",1,Protocol.Razer,0x0,"Pro Click V2 Vertical");
  add("1532","00cd,00d7","Razer",1,Protocol.Razer,0x0,"Basilisk V3 Pro 35K");
  add("1532","00d1","Razer",1,Protocol.Razer,0x0,"Pro Click V2");
  add("1532","00d4","Razer",1,Protocol.Razer,0x0,"Basilisk Mobile");
  add("1532","00db","Razer",1,Protocol.Razer,0x0,"Cobra HyperSpeed");
  add("1532","00df","Razer",1,Protocol.Razer,0x0,"Viper V3 Pro SE");
  add("1532","00e0","Razer",1,Protocol.Razer,0x0,"Orochi V2 2026");
  add("1532","025c","Razer",3,Protocol.Razer,0x0,"BlackWidow V3 Pro");
  add("1532","0271","Razer",3,Protocol.Razer,0x0,"BlackWidow V3 Mini");
  add("1532","0290","Razer",3,Protocol.Razer,0x0,"DeathStalker V2 Pro");
  add("1532","0296","Razer",3,Protocol.Razer,0x0,"DeathStalker V2 Pro TKL");
  add("1532","02ba","Razer",3,Protocol.Razer,0x0,"BlackWidow V4 Mini");
  add("1532","02d5","Razer",3,Protocol.Razer,0x0,"BlackWidow V4 TKL");
  add("258a","2022","Glorious",1,Protocol.Core,0xff01,"Model O");
  add("258a","2023","Glorious",1,Protocol.Core,0xff01,"Model D");
  add("258a","2024","Glorious",1,Protocol.Core,0xff01,"Model O-");
  add("258a","2025","Glorious",1,Protocol.Core,0xff01,"Model D-");
  add("258a","2027","Glorious",1,Protocol.Core,0xff01,"Model O Pro");
  add("258a","2031","Glorious",1,Protocol.Core,0xff01,"Series One Pro");
  add("258a","2033","Glorious",1,Protocol.Core,0xff01,"Model O 2 Pro");
  add("258a","2034","Glorious",1,Protocol.Core,0xff01,"Model D 2 Pro");
  add("258a","2035","Glorious",1,Protocol.Core,0xff01,"Model O 2 Pro 4K/8K");
  add("258a","2036","Glorious",1,Protocol.Core,0xff01,"Model D 2 Pro 4K/8K");
  add("258a","2039","Glorious",1,Protocol.Core,0xff01,"Series 2 Pro");
  add("1038","1838,1878,1852,185c,1860,1858,1874","SteelSeries",1,Protocol.Aerox,0xffc0,"Aerox Wireless");
  add("1038","1840","SteelSeries",1,Protocol.Aerox,0xffc0,"Prime Wireless");
  add("1038","1848","SteelSeries",1,Protocol.Aerox,0xffc0,"Prime Mini");
  add("1038","12b3,12b6","SteelSeries",0,Protocol.Arctis1,0xff43,"Arctis 1");
  add("1038","12d7","SteelSeries",0,Protocol.Arctis1,0xff43,"Arctis 7X");
  add("1038","12d5","SteelSeries",0,Protocol.Arctis1,0xff43,"Arctis 7P");
  add("1038","1260,12ad","SteelSeries",0,Protocol.Arctis7,0xff43,"Arctis 7");
  add("1038","1252","SteelSeries",0,Protocol.Arctis7,0xff43,"Arctis Pro");
  add("1038","220e,2212,2216,2236","SteelSeries",0,Protocol.Plus,0xffc0,"Arctis 7+");
  add("1038","2202,223a,227a","SteelSeries",0,Protocol.NovaSteps,0xffc0,"Arctis Nova 7");
  add("1038","2206,22a4","SteelSeries",0,Protocol.NovaSteps,0xffc0,"Arctis Nova 7X");
  add("1038","220a","SteelSeries",0,Protocol.NovaSteps,0xffc0,"Arctis Nova 7P");
  add("1038","22a1,227e,22a9","SteelSeries",0,Protocol.Nova,0xffc0,"Arctis Nova 7");
  add("1038","2258,229e,22ad,22a5","SteelSeries",0,Protocol.Nova,0xffc0,"Arctis Nova 7X");
  add("1038","22a7,2298","SteelSeries",0,Protocol.Nova,0xffc0,"Arctis Nova 7P");
  add("1b1c","1b81","Corsair",1,Protocol.Bragi,0xff42,"Dark Core RGB Pro");
  add("1b1c","1b7f","Corsair",1,Protocol.Bragi,0xff42,"Dark Core RGB Pro SE");
  add("1b1c","1b66","Corsair",1,Protocol.Bragi,0xff42,"Ironclaw RGB Wireless");
  add("1b1c","1b65","Corsair",1,Protocol.Bragi,0xff42,"Harpoon RGB Wireless");
  add("1b1c","1b62","Corsair",3,Protocol.Bragi,0xff42,"K57 RGB Wireless");
  add("1b1c","1ba6","Corsair",4,Protocol.Bragi,0xff42,"Slipstream");
  add("1b1c","1b45,1b8c,1b50,1b8f","Corsair",3,Protocol.Nxp,0xffc2,"K63 Wireless");
  add("1b1c","1b64","Corsair",1,Protocol.Nxp,0xffc2,"Dark Core RGB");
  add("03f0","0f98","HyperX",1,Protocol.Haste,0x0,"Pulsefire Haste 2");
  add("03f0","0696,018b","HyperX",0,Protocol.Cloud2,0xff90,"Cloud II Wireless");
  add("03f0","02cc","HyperX",0,Protocol.Cloud3,0x1c0,"Cloud III S Wireless");
  add("3837","6045","MCHOSE",0,Protocol.X9,0xff90,"X9");
  add("291d","385d","MCHOSE",0,Protocol.X9,0xff90,"V9 Pro");
  add("373b","12d6","ATK",0,Protocol.Neptune,0xff90,"Neptune N9 V2 Ultra");
  add("3554","fb3e","VGN",1,Protocol.Compx,0xff02,"Y2 Ultra / MAD R");
  add("373b","104d","VXE",1,Protocol.Compx,0xff02,"MAD G");
  add("046d","c539,c53a,c53d,c53f,c541,c543,c545,c547,c54d","Logitech",4,Protocol.HidPlus,0xff00,"LIGHTSPEED");
  add("046d","c52b,c532,c534","Logitech",4,Protocol.HidPlus,0xff00,"Unifying");
  add("36a7","a887","WLMouse",1,Protocol.Core,0xffff,"Beast X");
  add("36a7","a868","WLMouse",1,Protocol.Core,0xffff,"Beast X Mini Pro");
  add("17ef","a07d","Lenovo",0,Protocol.Lenovo,0xff07,"Wireless VoIP");
  add("054c","0ebf","Sony",0,Protocol.Inzone,0xff04,"INZONE H5");
  add("054c","0ec2","Sony",0,Protocol.Buds,0,"INZONE Buds");
  add("1038","2232,2253","SteelSeries",0,Protocol.Nova5,0xffc0,"Arctis Nova 5 / 5X");
  add("1038","230a","SteelSeries",0,Protocol.GameBuds,0xffc0,"Arctis GameBuds");
  add("1d57","fa60","Attack Shark",1,Protocol.Shark,0,"Attack Shark Mouse");
  add("1d57","fa62","Attack Shark",1,Protocol.Shark,0,"Attack Shark X6");
  return list;
 }
 static bool Matches(Model m,ushort[] c,string path){
  if(m.Mode==Protocol.Razer)return c[4]==91;
  if(m.Mode==Protocol.Haste)return path.Contains("&mi_02")&&c[2]>=4&&c[3]==64;
  if(m.Mode==Protocol.Shark)return c[1]>=0xff00&&c[2]>=5&&c[2]<=512;
  if(m.Mode==Protocol.Buds)return c[1]>=0xff00&&c[2]>=19&&c[2]<=512;
  if(m.Mode==Protocol.Core&&m.Brand=="WLMouse")return c[1]==0xffff&&c[4]==65;
  if(m.Mode==Protocol.Core)return path.Contains("&mi_02")&&c[4]==65&&(c[1]==0xff01||c[1]==0xff00||c[1]==0xffff);
  if(m.Mode==Protocol.HidPlus)return (c[1]==0xff00||c[1]==0xff43)&&(c[0]&255)==2&&c[3]==20&&c[2]>=20;
  if(c[1]!=m.Page)return false;
  switch(m.Mode){
   case Protocol.Inzone:return c[0]==2&&c[3]==64;
   case Protocol.Lenovo:return c[0]==0x222&&c[4]>=61;
   case Protocol.Compx:return c[0]==2&&c[4]==17;
   case Protocol.Aerox:return path.Contains("&mi_03");
   case Protocol.Arctis1:case Protocol.Arctis7:return c[0]==0x202;
   case Protocol.Cloud2:return c[0]==0x303;
   case Protocol.Cloud3:case Protocol.X9:case Protocol.Neptune:
   case Protocol.Nova5:case Protocol.GameBuds:case Protocol.Plus:case Protocol.Nova:case Protocol.NovaSteps:return c[0]==1;
   default:return path.Contains("&mi_01");
  }
 }
 static bool Starts(byte[] r,params byte[] prefix){
  if(r==null||r.Length<prefix.Length)return false;
  for(int i=0;i<prefix.Length;i++)if(r[i]!=prefix[i])return false;
  return true;
 }
 // Only send battery/status queries to explicitly matched interfaces.
 [DllImport("kernel32.dll")]static extern bool CancelIoEx(SafeFileHandle h,IntPtr overlapped);
 static byte[] Exchange(FileStream f,ushort[] c,byte[] command,Func<byte[],bool> match){
  if(command.Length>c[3]||c[3]>512||c[2]<2||c[2]>512)return null;
  byte[] request=new byte[c[3]];
  command.CopyTo(request,0);
  if(!f.WriteAsync(request,0,request.Length).Wait(400)){
   CancelIoEx(f.SafeFileHandle,IntPtr.Zero);throw new TimeoutException();
  }
  return Receive(f,c,match);
 }
 static byte[] Receive(FileStream f,ushort[] c,Func<byte[],bool> match,int timeout=350){
  var clock=System.Diagnostics.Stopwatch.StartNew();
  for(int i=0;i<16&&clock.ElapsedMilliseconds<timeout;i++){
   byte[] reply=new byte[c[2]];
   var task=f.ReadAsync(reply,0,reply.Length);
   if(!task.Wait(Math.Max(1,timeout-(int)clock.ElapsedMilliseconds))){
    CancelIoEx(f.SafeFileHandle,IntPtr.Zero);throw new TimeoutException();
   }
   if(task.Result<2)return null;
   Array.Resize(ref reply,task.Result);
   if(match(reply))return reply;
  }
  return null;
 }
 static Peripheral Reading(Model m,int level,bool charging,bool approximate=false){
  if(level<0||level>100)return null;
  return new Peripheral(m.Name,charging?"Заряжается":m.Brand+(approximate?" · ≈":""),level,false){DeviceKind=m.Kind};
 }
 internal static Peripheral Decode(Model m,byte[] r){
  if(r==null||r.Length<3)return null;
  switch(m.Mode){
   case Protocol.Shark:
    if(r.Length<5||r[0]!=3||r[2]!=0x40||(r[3]!=1&&r[3]!=2&&r[3]!=3&&r[3]!=128))return null;
    bool coarse=r[1]==0x85&&r[4]>0&&r[4]<=10;
    return Reading(m,coarse?r[4]*10:r[4],r[3]!=1,coarse);
   case Protocol.Lenovo:
    if(r.Length>=8&&Starts(r,0x27,1,0))return Reading(m,r[7],false);
    break;
   case Protocol.Inzone:
    if(r.Length<16||r[0]!=2||r[1]<14||r[1]+1>=r.Length||r[2]!=4||r[3]!=255||
       r[5]!=0||r[6]!=0x96||r[7]!=0xc3||r[9]!=4||r[10]!=16||r[11]!=2||r[12]!=0)return null;
    int checksum=0;for(int i=5;i<=r[1];i++)checksum+=r[i];
    if((checksum&255)==r[r[1]+1])return Reading(m,r[14],r[13]!=0);
    break;
   case Protocol.Buds:
    if(r.Length>=19&&r[1]==0x12&&r[2]==4&&r[14]<=100&&r[16]<=100)
     return Reading(m,Math.Min(r[14],r[16]),false);
    break;
   case Protocol.Nova5:
    if(r.Length>=6&&Starts(r,0,0xb0)&&r[2]!=2&&r[5]<=1)return Reading(m,r[4],r[5]==1);
    break;
   case Protocol.GameBuds:
    if(r.Length>=8&&Starts(r,0,0xb0))
     return Reading(m,Math.Min(r[4]==3?(int)r[6]:255,r[5]==3?(int)r[7]:255),false);
    break;
   case Protocol.Core:
    if(r.Length>=9&&Starts(r,0,0xa1)&&r[6]==0x83&&r[7]<=1)return Reading(m,r[8],r[7]==1);
    break;
   case Protocol.Compx:
    if(r.Length!=17||!Starts(r,8,4,0,0,0,2)||r[7]>1)return null;
    int sum=0;foreach(byte b in r)sum+=b;
    if((sum&255)==0x55)return Reading(m,r[6],r[7]==1);
    break;
   case Protocol.Haste:
    if(Starts(r,0x51,2)&&r.Length>=5)return Reading(m,r[2],r[4]==0||(r[4]!=255&&(r[3]==1||r[3]==2)));
    break;
   case Protocol.Aerox:
    if(Starts(r,0,0x40)||Starts(r,0,0x52)||Starts(r,0,0x12))
     return Reading(m,((r[2]&127)-1)*5,(r[2]&128)!=0,true);
    break;
   case Protocol.Arctis1:
    if(Starts(r,6,0x12)&&r.Length>=4&&r[2]!=1&&r[2]!=255)return Reading(m,r[3],false);
    break;
   case Protocol.Arctis7:
    if(Starts(r,6,0x18))return Reading(m,r[2],false);
    break;
   case Protocol.Plus:case Protocol.Nova:case Protocol.NovaSteps:
    if(!Starts(r,0,0xb0)||r.Length<5)return null;
    if(m.Mode==Protocol.Plus){
     if(r[2]!=1)return Reading(m,r[3]*25,r[4]==1,true);
    }else if(r[4]>0&&r[4]<255){
     bool steps=m.Mode==Protocol.NovaSteps;
     return Reading(m,r[3]*(steps?25:1),r[4]==1||r[4]==2,steps);
    }
    break;
   case Protocol.X9:case Protocol.Neptune:
    if(Starts(r,0x55,0x65)&&r.Length>=4&&(r[3]==2||(m.Mode==Protocol.Neptune&&r[3]==3)))
     return Reading(m,r[2],r[3]==3);
    break;
   case Protocol.Nxp:
    if(Starts(r,0,14,80)&&r.Length>=7&&r[5]<=4&&r[6]>=1&&r[6]<=3)
     return Reading(m,new[]{0,15,30,50,100}[r[5]],r[6]==2,true);
    break;
  }
  return null;
 }
 static Peripheral FeatureBattery(Model m,SafeFileHandle h,ushort[] c){
  byte[] req=new byte[c[4]];
  if(m.Mode==Protocol.Core){req[3]=2;req[4]=2;req[6]=0x83;}
  else{req[0]=8;req[1]=4;req[16]=0x49;}
  if(!HidD_SetFeature(h,req,req.Length))return null;
  for(int i=0;i<3;i++){
   System.Threading.Thread.Sleep(60);
   byte[] r=new byte[req.Length];r[0]=req[0];
   if(!HidD_GetFeature(h,r,r.Length))return null;
   var result=Decode(m,r);if(result!=null)return result;
  }
  return null;
 }
 internal static Peripheral MultiQuery(Model m,Func<byte[],Func<byte[],bool>,byte[]> query){
  byte[] data,status;
  switch(m.Mode){
   case Protocol.Bragi:
    data=query(new byte[]{0,9,2,15},r=>Starts(r,0,9,2,0)&&r.Length>=7);
    if(data==null)return null;
    int tenths=data[4]+256*data[5]+65536*data[6];
    if(tenths<=0||tenths>1000)return null;
    status=query(new byte[]{0,9,2,16},r=>Starts(r,0,9,2,0)&&r.Length>=5);
    return status==null||status[4]<1||status[4]>3?null:Reading(m,(tenths+5)/10,status[4]==1);
   case Protocol.Cloud2:
    data=query(new byte[]{6,255,187,2},r=>Starts(r,6,255,187,2)&&r.Length>=8);
    if(data==null)return null;
    status=query(new byte[]{6,255,187,3},r=>Starts(r,6,255,187,3)&&r.Length>=5);
    return status==null||status[4]>1?null:Reading(m,data[7],status[4]==1);
   case Protocol.Cloud3:
    Func<byte,byte[]> cloud=op=>query(new byte[]{12,2,3,1,0,op},r=>r.Length>=7&&r[0]==12&&r[3]==1&&r[5]==op);
    var link=cloud(2);if(link==null||link[6]!=2)return null;
    data=cloud(6);if(data==null||data.Length<9)return null;
    status=cloud(0x48);
    return status==null||status[6]>1?null:Reading(m,data[6],status[6]==1);
   default:return null;
  }
 }
 static Peripheral VendorRead(Model m,SafeFileHandle h,ushort[] c,string pid){
  if(m.Mode==Protocol.Razer){
   byte id=(byte)(m.Kind==3?0x9f:pid=="0072"||pid=="007d"?0x3f:0x1f);
   int raw=Query(h,128,id);
   return raw<0?null:Reading(m,(raw*100+127)/255,Query(h,132,id)==1);
  }
  if(m.Mode==Protocol.Core||m.Mode==Protocol.Compx)return FeatureBattery(m,h,c);
  if(c[2]<2||c[2]>512)return null;
  using(var f=new FileStream(h,FileAccess.ReadWrite,128,true)){
   byte[] cmd;
   switch(m.Mode){
    case Protocol.Inzone:
     cmd=new byte[]{2,12,1,0,252,8,150,195,65,4,1,2,0,161};break;
    case Protocol.Shark:case Protocol.Lenovo:case Protocol.Buds:
     if(m.Mode==Protocol.Lenovo){
      byte[] report=new byte[c[4]];report[0]=0x24;report[1]=1;
      if(!HidD_SetFeature(h,report,report.Length))return null;
     }
     return Decode(m,Receive(f,c,r=>Decode(m,r)!=null,m.Mode==Protocol.Lenovo?350:1800));
    case Protocol.Aerox:cmd=new byte[]{0,0xd2};break;
    case Protocol.Arctis1:cmd=new byte[]{6,0x12};break;
    case Protocol.Arctis7:cmd=new byte[]{6,0x18};break;
    case Protocol.Nova5:case Protocol.GameBuds:case Protocol.Plus:case Protocol.Nova:case Protocol.NovaSteps:cmd=new byte[]{0,0xb0};break;
    case Protocol.Nxp:cmd=new byte[]{0,14,80};break;
    case Protocol.Haste:cmd=new byte[]{0x50,2};break;
    case Protocol.X9:case Protocol.Neptune:cmd=new byte[]{0x55,0x65,1};break;
    default:return MultiQuery(m,(q,accept)=>Exchange(f,c,q,accept));
   }
   return Decode(m,Exchange(f,c,cmd,r=>Decode(m,r)!=null));
  }
 }
}
