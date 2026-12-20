using System;
using System.Collections.Generic;

partial class Devices {
 static int passed;
 static void Assert(bool valid,string label){
  if(!valid)throw new Exception(label);
  passed++;
 }
 static void Sample(string id,int value,params byte[] bytes){
  var m=Models[id];
  var result=Decode(m,bytes);
  Assert((result==null?-1:result.Percent)==value,id);
  for(int n=0;n<bytes.Length;n++){
   byte[] truncated=new byte[n];Array.Copy(bytes,truncated,n);
   var p=Decode(m,truncated);
   Assert(p==null||(p.Percent>=0&&p.Percent<=100),id+" truncated");
  }
 }
 static void Multi(string id,int expected,params byte[][] replies){
  int i=0;
  var result=MultiQuery(Models[id],(q,ok)=>{
   byte[] reply=replies[i++];
   return ok(reply)?reply:null;
  });
  Assert((result==null?-1:result.Percent)==expected,id);
 }
 public static void Test(){
  foreach(var pair in Models){
   Assert(pair.Key.Length==8&&pair.Value.Kind>=0,pair.Key);
   Assert(Decode(pair.Value,new byte[64])==null,pair.Key+" empty");
  }
  Sample("1d57fa62",80,3,133,64,1,8);
  Sample("1d57fa60",8,3,1,64,1,8);
  Sample("1d57fa60",-1,3,1,65,1,8);
  Sample("3554fb3e",95,8,4,0,0,0,2,95,0,16,34,0,0,0,0,0,0,182);
  Sample("373b104d",25,8,4,0,0,0,2,25,0,14,61,0,0,0,0,0,0,227);
  Sample("373b104d",-1,8,4,0,0,0,2,25,0,14,61,0,0,0,0,0,0,226);
  Sample("258a2022",77,0,161,0,2,2,0,131,1,77);
  Sample("36a7a887",-1,0,164,0,2,2,0,131,0,77);
  Sample("10381838",-1,0,64,255);
  Sample("10381838",65,0,64,14);
  Sample("103812b3",67,6,18,0,67);
  Sample("10381260",33,6,24,33);
  Sample("1038220e",75,0,176,0,3,0);
  Sample("10382202",-1,0,176,0,3,0);
  Sample("10382202",75,0,176,0,3,3);
  Sample("103822a1",89,0,176,0,89,3);
  Sample("10382232",32,0,176,1,0,32,1);
  Sample("1038230a",66,0,176,0,0,3,3,69,66);
  Sample("03f00f98",98,81,2,98,1,57);
  Sample("03f00f98",-1,255,1,69,71,81,2,0,0);
  Sample("373b12d6",60,85,101,60,3,0);
  Sample("38376045",44,85,101,44,2);
  Sample("1b1c1b45",50,0,14,80,0,0,3,1);
  Sample("17efa07d",55,39,1,0,0,0,0,0,55);
  Sample("054c0ebf",50,2,14,4,255,10,0,150,195,20,4,16,2,0,0,50,181);
  Sample("054c0ec2",45,0,18,4,0,0,0,0,0,0,0,0,0,0,0,45,0,66,0,0);
  Multi("1b1c1b62",83,new byte[]{0,9,2,0,62,3,0},new byte[]{0,9,2,0,2});
  Multi("1b1c1b62",-1,new byte[]{0,9,2,0,0,0,0});
  Multi("03f00696",55,new byte[]{6,255,187,2,0,0,0,55},new byte[]{6,255,187,3,1});
  Multi("03f002cc",75,new byte[]{12,2,3,1,0,2,2},new byte[]{12,2,3,1,0,6,75,0,0},new byte[]{12,2,3,1,0,72,1});
  Multi("03f002cc",-1,new byte[]{12,2,3,1,0,2,1});
  var device=LogiSlot(2,(q,accept)=>{
   byte[] reply=new byte[20];Array.Copy(q,reply,4);
   if(q[2]==0)reply[4]=(byte)(q[4]==16?7:0);
   else if(q[3]==13)reply[5]=2;
   else reply[4]=81;
   Assert(accept(reply),"HID++ response");
   reply[1]=1;Assert(!accept(reply),"wrong slot");reply[1]=2;
   return reply;
  });
  Assert(device.Percent==81,"Logitech");
  Assert(LogiSlot(1,(q,accept)=>null)==null,"no receiver response");
  Assert(Peripheral.Capacity(800,1000)==80&&Peripheral.Capacity(null,2)==-1&&Peripheral.Capacity(1,0)==-1,"controller capacity");
  Assert(AsusLevel("1960",new byte[]{0,18,7,0,0,3,0,0,0,0,0},11)==75,"Asus steps");
  Assert(AsusLevel("1a72",new byte[]{0,18,7,0,0,0,0,0,0,0,0},11)==-1,"Asus asleep");
  Assert(ScaleBattery(128,0,255)==50&&ScaleBattery(101,0,100)==-1,"HID");
  Console.WriteLine("{0} assertions passed, {1} USB IDs",passed,Models.Count);
 }
}
class ProtocolTests { static void Main(){Devices.Test();} }
