using System;
using System.IO;
using System.Collections.Generic;
using Microsoft.Win32.SafeHandles;

partial class Devices {
 // HID++ 2.0 long messages. Feature indexes are resolved separately for each paired device.
 internal static Peripheral LogiSlot(byte slot,Func<byte[],Func<byte[],bool>,byte[]> query){
  Func<byte,byte,byte,byte,byte[]> get=(feature,fn,a,b)=>{
   byte op=(byte)((fn<<4)|0x0d);
   var reply=query(new byte[]{17,slot,feature,op,a,b},
    r=>r.Length>=20&&(Starts(r,17,slot,feature,op)||Starts(r,17,slot,255,feature,op)));
   return reply==null||reply[2]==255?null:reply;
  };
  Func<int,byte> featureId=id=>{
   var r=get(0,0,(byte)(id>>8),(byte)id);
   return r==null?(byte)0:r[4];
  };
  byte battery=featureId(0x1004);
  bool unified=battery!=0;
  if(!unified)battery=featureId(0x1000);
  if(battery==0)return null;
  if(unified){
   var info=get(battery,0,0,0);
   if(info==null||(info[5]&2)==0)return null;
  }
  var status=get(battery,(byte)(unified?1:0),0,0);
  if(status==null||status[4]>100||status[6]>(unified?3:4))return null;
  bool charging=status[6]==1||status[6]==2||status[6]==4;
  if(!unified&&charging&&status[4]==0)return null;
  string name="Logitech #"+slot;
  int kind=-1;
  try{
   byte device=featureId(5);
   if(device!=0){
    var type=get(device,2,0,0);
    if(type!=null)kind=type[4]==0?3:type[4]==3||type[4]==5?1:type[4]==7?2:type[4]==8?0:-1;
    var len=get(device,0,0,0);
    if(len!=null&&len[4]>0&&len[4]<=96){
     byte[] bytes=new byte[len[4]];
     for(int off=0;off<bytes.Length;off+=16){
      var chunk=get(device,1,(byte)off,0);
      if(chunk==null)break;
      Array.Copy(chunk,4,bytes,off,Math.Min(16,bytes.Length-off));
      if(off+16>=bytes.Length){
       string label=System.Text.Encoding.UTF8.GetString(bytes).TrimEnd('\0').Trim();
       if(label.Length>0)name=label;
      }
     }
    }
   }
  }catch(TimeoutException){}
  return new Peripheral(name,charging?"Заряжается":"Logitech",status[4],false){DeviceKind=kind};
 }
 static List<Peripheral> Paired(string path,string key,Model m){
  var result=new List<Peripheral>();
  // A timed-out Windows read is cancelled. Use a fresh handle for the next slot.
  for(byte slot=1;slot<=(m.Name=="Unifying"?6:2);slot++){
   try{
    using(var h=CreateFile(path,0xc0000000,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero)){
     IntPtr p;if(h.IsInvalid||!HidD_GetPreparsedData(h,out p))break;
     ushort[] caps=new ushort[32];
     try{if(HidP_GetCaps(p,caps)!=0x110000||!Matches(m,caps,path))break;}
     finally{HidD_FreePreparsedData(p);}
     using(var f=new FileStream(h,FileAccess.ReadWrite,128,true)){
      var row=LogiSlot(slot,(q,accept)=>Exchange(f,caps,q,accept));
      if(row!=null){row.Id=key+"."+slot;result.Add(row);}
     }
    }
   }catch(TimeoutException){}catch(IOException){}
  }
  return result;
 }
}
