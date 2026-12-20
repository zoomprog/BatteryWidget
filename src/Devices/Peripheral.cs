using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Collections.Generic;
using System.Runtime.InteropServices;

public partial class Peripheral {
 public string Name, Status, Id, Receiver;
 public int DeviceKind=-1;
 public int Percent;
 public bool Pad;
 public Peripheral(string name,string status,int percent=-1,bool pad=true){
  Name=name;Status=status;Percent=percent;Pad=pad;
 }
 // Flydigi Space Station, read-only connected devices request.
 static int Varint(BinaryReader r){
  int n=0;
  for(int shift=0;shift<35;shift+=7){
   int b=r.ReadByte(); n|=(b&127)<<shift;
   if(b<128)return n;
  }
  throw new InvalidDataException();
 }
 static IEnumerable<KeyValuePair<int,object>> Fields(byte[] bytes){
  using(var r=new BinaryReader(new MemoryStream(bytes))){
   while(r.BaseStream.Position<bytes.Length){
    int tag=Varint(r);object v;
    switch(tag&7){
     case 0:v=Varint(r);break;
     case 2:int n=Varint(r);if(n<0||n>bytes.Length-r.BaseStream.Position)throw new InvalidDataException();
      v=r.ReadBytes(n);break;
     case 1:r.ReadUInt64();continue;
     case 5:r.ReadUInt32();continue;
     default:throw new InvalidDataException();
    }
    yield return new KeyValuePair<int,object>(tag>>3,v);
   }
  }
 }
 static byte[] Read(NamedPipeClientStream pipe,int length){
  byte[] bytes=new byte[length];
  for(int pos=0;pos<length;){
   var task=pipe.ReadAsync(bytes,pos,length-pos);
   if(!task.Wait(500)||task.Result==0)throw new IOException();
   pos+=task.Result;
  }
  return bytes;
 }
 static void Flydigi(List<Peripheral> items){
  using(var pipe=new NamedPipeClientStream(".","fcs.sock",PipeDirection.InOut,PipeOptions.Asynchronous,System.Security.Principal.TokenImpersonationLevel.Identification)){
   pipe.Connect(180);
   const string header="FDG_PROTOCOL\n";
   byte[] request=Encoding.ASCII.GetBytes(header);
   int pos=request.Length;Array.Resize(ref request,pos+9);
   new byte[]{5,0,0,0,8,129,32,26,0}.CopyTo(request,pos);
   if(!pipe.WriteAsync(request,0,request.Length).Wait(500))return;
   for(int i=0;i<5;i++){
    if(Encoding.ASCII.GetString(Read(pipe,pos))!=header)return;
    int len=BitConverter.ToInt32(Read(pipe,4),0);
    if(len<0||len>65536)return;
    foreach(var field in Fields(Read(pipe,len))){
     if(field.Key!=5||!(field.Value is byte[]))continue;
     foreach(var entry in Fields((byte[])field.Value)){
      if(entry.Key!=1||!(entry.Value is byte[]))continue;
      int level=-1;bool connected=false;string name="Flydigi";
      foreach(var value in Fields((byte[])entry.Value)){
       if(value.Key==1)name=Encoding.UTF8.GetString((byte[])value.Value).Trim();
       if(value.Key==8)connected=(int)value.Value==1;
       if(value.Key==9)level=(int)value.Value;
      }
      Console.WriteLine("{0} connected={1} level={2}",name,connected,level);
      if(!connected)continue;
      if(name.StartsWith("Controller (")&&name.EndsWith(")"))name=name.Substring(12,name.Length-13);
      string status=level==6?"Заряжается":level==0?"Критический":level>0&&level<=5?"Уровень "+level+" из 5":"Нет данных";
      items.Add(new Peripheral(name,status,level>0&&level<=5?level*20:-1));
     }
     return;
    }
   }
  }
 }
 [DllImport("xinput1_4.dll")] static extern int XInputGetBatteryInformation(int i,byte type,out ushort battery);
 public static List<Peripheral> Scan(){
  var items=new List<Peripheral>();
  try{Flydigi(items);}catch(Exception e){Console.WriteLine(e.Message);}
  int fly=items.Count;
  try{
   for(int i=0;i<4;i++){
    ushort b;if(XInputGetBatteryInformation(i,0,out b)!=0||b==0)continue;
    int type=b&255,level=b>>8;
    if(type==1&&fly>0){fly--;continue;}
    string status=type==1||type==255||level>3?"Заряд недоступен":new[]{"Разряжен","Низкий","Средний","Полный"}[level];
    items.Add(new Peripheral("Геймпад "+(i+1),status));
   }
  }catch(DllNotFoundException){}
  var addresses=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
  WindowsDevices(items,addresses);
  try{BluetoothDevices(items,addresses).GetAwaiter().GetResult();}catch(Exception e){Console.WriteLine(e.Message);}
  try{ControllerReports(items);}catch(Exception e){Console.WriteLine(e.Message);}
  return items;
 }
 [StructLayout(LayoutKind.Sequential)] struct Key {public Guid id;public int index;}
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)] static extern int CM_Get_Device_ID_ListW(string filter,[Out] char[] ids,int size,int flags);
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)] static extern int CM_Locate_DevNodeW(out int dev,string id,int flags);
 [DllImport("cfgmgr32.dll")] static extern int CM_Get_DevNode_PropertyW(int dev,ref Key key,out int type,[Out]byte[] bytes,ref int size,int flags);
 static byte[] Prop(int dev,string guid,int index){
  Key k=new Key{id=new Guid(guid),index=index};int type,size=1024;
  byte[] bytes=new byte[size];
  if(CM_Get_DevNode_PropertyW(dev,ref k,out type,bytes,ref size,0)!=0)return null;
  Array.Resize(ref bytes,size);return bytes;
 }
 public static string UsbContainer(string path){
  string[] parts=path.Split('#');
  string id="HID\\"+parts[1]+"\\"+parts[2];
  int dev;
  if(CM_Locate_DevNodeW(out dev,id,0)==0){
   var bytes=Prop(dev,"8c7ed206-3f8a-4827-b3ab-ae9e1faefc6c",2);
   if(bytes!=null&&bytes.Length==16&&new Guid(bytes)!=Guid.Empty)return "win:"+Convert.ToBase64String(bytes);
  }
  return "hid:"+Convert.ToBase64String(Encoding.UTF8.GetBytes(id));
 }
 static void WindowsDevices(List<Peripheral> items,Dictionary<string,string> addresses){
  char[] ids=new char[262144];
  if(CM_Get_Device_ID_ListW(null,ids,ids.Length,256)!=0)return;
  var seen=new HashSet<string>();
  foreach(string id in new string(ids).TrimEnd('\0').Split('\0')){
   int dev;if(CM_Locate_DevNodeW(out dev,id,0)!=0)continue;
   if(id.StartsWith("BTH",StringComparison.OrdinalIgnoreCase)){
    var m=System.Text.RegularExpressions.Regex.Match(id,@"(?i)\\DEV_([0-9a-f]{12})(?:\\|$)");
    var group=Prop(dev,"8c7ed206-3f8a-4827-b3ab-ae9e1faefc6c",2);
    if(m.Success&&group!=null)addresses[m.Groups[1].Value]="win:"+Convert.ToBase64String(group);
   }
   var b=Prop(dev,"104ea319-6ee2-4701-bd47-8ddbf425bbe5",2);
   if(b==null||b.Length!=1||b[0]>100)continue;
   var connected=Prop(dev,"83da6326-97a6-4088-9453-a1923f573b29",15);
   if(connected!=null&&connected.Length==1&&connected[0]==0)continue;
   const string device="a45c254e-df1c-4efd-8020-67d146a850e0";
   var name=Prop(dev,device,14)??Prop(dev,device,2);
   var container=Prop(dev,"8c7ed206-3f8a-4827-b3ab-ae9e1faefc6c",2);
   string key=container==null?id:Convert.ToBase64String(container);if(!seen.Add(key))continue;
   items.Add(new Peripheral(name==null?"Устройство":Encoding.Unicode.GetString(name).TrimEnd('\0'),"Windows",b[0],false){Id="win:"+key});
  }
 }
}
