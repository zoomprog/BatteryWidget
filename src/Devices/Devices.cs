using System.Linq;
using System;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

partial class Devices {
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)] static extern int CM_Get_Device_Interface_ListW(ref Guid g,string id,[Out] char[] list,int len,int flags);
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern SafeFileHandle CreateFile(string path,uint access,int share,IntPtr sec,int mode,int flags,IntPtr template);
 [DllImport("hid.dll")] static extern bool HidD_GetPreparsedData(SafeFileHandle h,out IntPtr p);
 [DllImport("hid.dll")] static extern bool HidD_FreePreparsedData(IntPtr p);
 [DllImport("hid.dll")] static extern int HidP_GetCaps(IntPtr p,[Out] ushort[] caps);
 [DllImport("hid.dll")] static extern bool HidD_SetFeature(SafeFileHandle h,byte[] b,int n);
 [DllImport("hid.dll")] static extern bool HidD_GetFeature(SafeFileHandle h,[In,Out] byte[] b,int n);
 static int Query(SafeFileHandle h,byte cmd,byte tid){
  byte[] b=new byte[91];
  b[2]=tid;b[6]=2;b[7]=7;b[8]=cmd;b[89]=(byte)(2^7^cmd);
  if(!HidD_SetFeature(h,b,91))return -1;
  for(int i=0;i<9;i++){
   Thread.Sleep(i<4?25:60);
   if(!HidD_GetFeature(h,b,91))return -1;
   byte crc=0;for(int j=3;j<=88;j++)crc^=b[j];
   if(b[1]==2 && b[7]==7 && b[8]==cmd && crc==b[89])return b[10];
  }
  return -1;
 }
 static readonly System.Collections.Generic.Dictionary<string,string> Rog=new System.Collections.Generic.Dictionary<string,string>{
  {"1960","ROG Keris Wireless"},{"1a68","ROG Keris AimPoint"},{"197f","ROG Gladius III"},
  {"1a72","ROG Gladius III AimPoint"},{"18e5","ROG Chakram"},{"1a1a","ROG Chakram X"},
  {"1979","ROG Spatha X"},{"1a94","ROG Harpe Ace Aim Lab"}
 };
 internal static int AsusLevel(string pid,byte[] reply,int count){
  if(count<11||reply.Length<count||reply[0]!=0||reply[1]!=0x12||reply[2]!=7)return -1;
  int level=reply[5];
  if(pid=="1960"||pid=="18e5")level*=25;
  return level>100||(level==0&&reply[10]==0)?-1:level;
 }
 static int ReadReceiver(SafeFileHandle h,ushort[] caps,string pid,bool asus,out bool charging){
  charging=false;
  using(var f=new FileStream(h,FileAccess.ReadWrite,128,true)){
   byte[] q=new byte[caps[3]],r=new byte[caps[2]];
   if(asus){q[1]=0x12;q[2]=7;}
   else new byte[]{81,8,0,3,26,0,3,0,4,10}.CopyTo(q,0);
   if(!f.WriteAsync(q,0,q.Length).Wait(500))return -1;
   for(int i=0;i<8;i++){
    var t=f.ReadAsync(r,0,r.Length);if(!t.Wait(500))break;
    if(asus){
     int v=AsusLevel(pid,r,t.Result);
     if(v>=0){charging=r[10]!=0;return v;}
    }else if(t.Result>=13&&r[0]==81&&r[1]==11&&r[8]==4&&r[10]<=100){
     charging=r[12]==2;return r[10];
    }
   }
  }
  return -1;
 }
 static Peripheral Read(string path,string vid,string pid){
  bool logi=vid=="046d"&&pid=="0af7";
  bool vip=pid=="00e6"||pid=="00e5";
  bool razer=vid=="1532"&&(vip||pid=="00bf"||pid=="00be");
  bool asus=vid=="0b05"&&Rog.ContainsKey(pid);
  Model model;Models.TryGetValue(vid+pid,out model);
  using(var h=CreateFile(path,logi||razer||asus||model!=null?0xc0000000u:0u,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero)){
   IntPtr p;if(h.IsInvalid||!HidD_GetPreparsedData(h,out p))return null;
   try{
    ushort[] c=new ushort[32];if(HidP_GetCaps(p,c)!=0x110000)return null;
    if(model!=null&&model.Mode!=Protocol.HidPlus&&Matches(model,c,path)){
     // Prefer a vendor response, never replace a Windows row with a guessed level.
     return VendorRead(model,h,c,pid);
    }
    bool charging=false;
    int v=-1;
    if(razer&&c[4]==91){
     byte tid=0x1f;
     int raw=Query(h,128,tid);
     if(raw<0&&!vip){tid=0x3f;raw=Query(h,128,tid);}
     if(raw>=0){v=(raw*100+127)/255;charging=Query(h,132,tid)==1;}
    }else if((logi&&c[1]==0xffa0&&c[3]>=64&&c[2]>=13)||
             (asus&&c[1]==0xff01&&c[2]==65&&c[3]==65)){
     v=ReadReceiver(h,c,pid,asus,out charging);
    }
    if(v<0)return StandardBattery(h,p,c,vid,pid);
    string name=logi?"PRO X 2":asus?Rog[pid]:vip?"Viper V4 Pro":"DeathAdder V4 Pro";
    return new Peripheral(name,charging?"Заряжается":logi?"Logitech":asus?"ASUS":"Razer",v,false){
     DeviceKind=logi?0:1,Id=logi?"headset":asus?null:"mouse"};
   }finally{HidD_FreePreparsedData(p);}
  }
 }
 public static void Collect(System.Collections.Generic.List<Peripheral> items,Action<string,string> retry=null){
  Guid g=new Guid("4d1e55b2-f16f-11cf-88cb-001111000030");
  char[] list=new char[65536];
  if(CM_Get_Device_Interface_ListW(ref g,null,list,list.Length,0)!=0)return;
  var found=new System.Collections.Generic.List<Peripheral>();
  var seen=new System.Collections.Generic.HashSet<string>();
  var pending=new System.Collections.Generic.Dictionary<string,string>();
  foreach(string path in new string(list).ToLowerInvariant().Split('\0')){
   var m=System.Text.RegularExpressions.Regex.Match(path,@"#vid_([0-9a-f]{4})&pid_([0-9a-f]{4})");
   if(!m.Success)continue;
   try{
    string key=Peripheral.UsbContainer(path);
    if(seen.Contains(key))continue;
    string vid=m.Groups[1].Value,pid=m.Groups[2].Value;
    Model model;
    if(vid=="1532"&&(pid=="00e6"||pid=="00e5"||pid=="00bf"||pid=="00be"||
       (Models.TryGetValue(vid+pid,out model)&&model.Kind==1)))pending[key]=pid;
    if(Models.TryGetValue(vid+pid,out model)&&model.Mode==Protocol.HidPlus){
     var paired=Paired(path,key,model);
     if(paired.Count>0){
      seen.Add(key);items.RemoveAll(x=>x.Id==key);found.AddRange(paired);continue;
     }
    }
    var row=Read(path,vid,pid);
    if(row==null)continue;
    if(vid=="1532")row.Receiver=key;
    seen.Add(key);
    items.RemoveAll(x=>x.Id==key);
    if(row.Id==null||found.Exists(x=>x.Id==row.Id))row.Id=key;
    found.Add(row);
   }catch(Exception e){Console.WriteLine(e.Message);}
  }
  foreach(var pair in pending){
   if(seen.Contains(pair.Key)||items.Exists(x=>x.Id==pair.Key&&x.Percent>=0))continue;
   if(retry!=null)retry(pair.Key,pair.Value);
  }
  items.InsertRange(0,found.OrderBy(x=>x.DeviceKind==0?0:1));
 }
 public static Peripheral RetryMouse(string key,string pid){
  Guid g=new Guid("4d1e55b2-f16f-11cf-88cb-001111000030");
  char[] list=new char[65536];
  if(CM_Get_Device_Interface_ListW(ref g,null,list,list.Length,0)!=0)return null;
  foreach(string path in new string(list).ToLowerInvariant().Split('\0')){
   if(!path.Contains("#vid_1532&pid_"+pid))continue;
   try{
    if(Peripheral.UsbContainer(path)!=key)continue;
    var row=Read(path,"1532",pid);
    if(row!=null){row.Receiver=key;return row;}
   }catch(Exception e){Console.WriteLine(e.Message);}
  }
  return null;
 }
}
