using System;
using System.IO;
using System.Threading;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

class Devices {
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)] static extern int CM_Get_Device_Interface_ListW(ref Guid g,string id,[Out] char[] list,int len,int flags);
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern SafeFileHandle CreateFile(string path,uint access,int share,IntPtr sec,int mode,int flags,IntPtr template);
 [DllImport("hid.dll")] static extern bool HidD_GetPreparsedData(SafeFileHandle h,out IntPtr p);
 [DllImport("hid.dll")] static extern bool HidD_FreePreparsedData(IntPtr p);
 [DllImport("hid.dll")] static extern int HidP_GetCaps(IntPtr p,[Out] ushort[] caps);
 [DllImport("hid.dll")] static extern bool HidD_SetFeature(SafeFileHandle h,byte[] b,int n);
 [DllImport("hid.dll")] static extern bool HidD_GetFeature(SafeFileHandle h,[In,Out] byte[] b,int n);
 public int[] level={-1,-1};
 public bool[] charging=new bool[2];
 public string mouse="Razer V4 Pro";
 static int Query(SafeFileHandle h,byte cmd,byte tid){
  byte[] b=new byte[91];
  b[2]=tid;b[6]=2;b[7]=7;b[8]=cmd;b[89]=(byte)(2^7^cmd);
  if(!HidD_SetFeature(h,b,91))return -1;
  for(int i=0;i<4;i++){
   Thread.Sleep(25);
   if(!HidD_GetFeature(h,b,91))return -1;
   byte crc=0;for(int j=3;j<=88;j++)crc^=b[j];
   if(b[1]==2 && b[7]==7 && b[8]==cmd && crc==b[89])return b[10];
  }
  return -1;
 }
 public Devices(){
  Guid g=new Guid("4d1e55b2-f16f-11cf-88cb-001111000030");
  char[] list=new char[65536];
  if(CM_Get_Device_Interface_ListW(ref g,null,list,list.Length,0)!=0)return;
  foreach(string path in new string(list).ToLowerInvariant().Split('\0')){
   bool logi=path.Contains("vid_046d&pid_0af7");
   bool vip=path.Contains("vid_1532&pid_00e6")||path.Contains("vid_1532&pid_00e5");
   if(!logi&&!vip&&!path.Contains("vid_1532&pid_00bf")&&!path.Contains("vid_1532&pid_00be"))continue;
   if(!logi)mouse=vip?"Viper V4 Pro":"DeathAdder V4 Pro";
   if(level[logi?0:1]>=0)continue;
   try{
    using(var h=CreateFile(path,0xc0000000,3,IntPtr.Zero,3,0x40000000,IntPtr.Zero)){
     IntPtr p;if(h.IsInvalid||!HidD_GetPreparsedData(h,out p))continue;
     ushort[] c=new ushort[32];HidP_GetCaps(p,c);HidD_FreePreparsedData(p);
     Console.WriteLine("{0} {1:X} {2} {3} {4}",logi,c[1],c[2],c[3],c[4]);
     if(!logi && c[4]==91){
      byte tid=0x1f;
      int v=Query(h,128,tid);
      if(v<0&&!vip){tid=0x3f;v=Query(h,128,tid);}
      if(v>=0){level[1]=(v*100+127)/255;charging[1]=Query(h,132,tid)==1;}
     }
     if(logi && c[1]==0xffa0 && c[3]>=64){
      using(var f=new FileStream(h,FileAccess.ReadWrite,128,true)){
       byte[] q=new byte[c[3]],r=new byte[c[2]];
       new byte[]{81,8,0,3,26,0,3,0,4,10}.CopyTo(q,0);
       var w=f.WriteAsync(q,0,q.Length);if(!w.Wait(500))continue;
       for(int i=0;i<5;i++){
        var t=f.ReadAsync(r,0,r.Length);if(!t.Wait(500))break;
        if(t.Result>=13&&r[0]==81&&r[1]==11&&r[8]==4&&r[10]<=100){
         level[0]=r[10];charging[0]=r[12]==2;break;
        }
       }
      }
     }
    }
   }catch(Exception e){Console.WriteLine(e.Message);}
  }
 }
 public static void Probe(){var d=new Devices();Console.WriteLine("{0} {1} {2}",d.level[0],d.mouse,d.level[1]);}
}
