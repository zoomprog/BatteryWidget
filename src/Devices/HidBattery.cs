using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

partial class Devices {
 // HIDP_VALUE_CAPS, Windows hidpi.h.
 [StructLayout(LayoutKind.Explicit,Size=72)]
 struct ValueCaps {
  [FieldOffset(2)]public byte Report;
  [FieldOffset(6)]public ushort Link;
  [FieldOffset(40)]public int Min;
  [FieldOffset(44)]public int Max;
 }
 [DllImport("hid.dll")]static extern int HidP_GetSpecificValueCaps(int type,ushort page,ushort link,ushort usage,out ValueCaps value,ref ushort count,IntPtr data);
 [DllImport("hid.dll")]static extern int HidP_GetUsageValue(int type,ushort page,ushort link,ushort usage,out uint value,IntPtr data,byte[] report,int length);
 [DllImport("hid.dll")]static extern bool HidD_GetInputReport(SafeFileHandle h,[In,Out]byte[] b,int length);
 [DllImport("hid.dll")]static extern bool HidD_GetProductString(SafeFileHandle h,[Out]byte[] b,int length);
 internal static int ScaleBattery(uint value,int min,int max){
  if(min<0||max<=min||value<min||value>max)return -1;
  return (int)Math.Round((value-min)*100.0/(max-min));
 }
 static int ReadUsage(SafeFileHandle h,IntPtr data,int type,int length,ushort page,ushort usage){
  if(length<2)return -1;
  ushort n=1;ValueCaps cap;
  if(HidP_GetSpecificValueCaps(type,page,0,usage,out cap,ref n,data)!=0x110000||n!=1)return -1;
  byte[] report=new byte[length];report[0]=cap.Report;
  if(!(type==2?HidD_GetFeature(h,report,length):HidD_GetInputReport(h,report,length)))return -1;
  uint value;
  if(HidP_GetUsageValue(type,page,cap.Link,usage,out value,data,report,length)!=0x110000)return -1;
  return ScaleBattery(value,cap.Min,cap.Max);
 }
 static Peripheral StandardBattery(SafeFileHandle h,IntPtr data,ushort[] caps,string vid,string pid){
  // Read only explicitly declared Battery Strength or Relative State of Charge fields.
  foreach(int type in new[]{2,0}){
   int length=caps[type==2?4:2];
   int v=ReadUsage(h,data,type,length,6,0x20);
   if(v<0)v=ReadUsage(h,data,type,length,0x85,0x66);
   if(v<0)continue;
   byte[] buffer=new byte[512];
   string name=HidD_GetProductString(h,buffer,buffer.Length)?System.Text.Encoding.Unicode.GetString(buffer).TrimEnd('\0').Trim():"";
   if(name.Length==0)name="USB "+vid+":"+pid;
   return new Peripheral(name,"USB HID",v,false){
    DeviceKind=caps[1]!=1?-1:caps[0]==2?1:caps[0]==6?3:caps[0]==5?2:-1};
  }
  return null;
 }
}
