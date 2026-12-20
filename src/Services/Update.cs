using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Web.Script.Serialization;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Diagnostics;

[assembly:System.Reflection.AssemblyCompany("zoomka")]
[assembly:System.Reflection.AssemblyTitle("Pulse")]
[assembly:System.Reflection.AssemblyProduct("Pulse")]
[assembly:System.Reflection.AssemblyDescription("BatteryWidget")]
[assembly:System.Reflection.AssemblyFileVersion("0.7.0.9")]
[assembly:System.Reflection.AssemblyInformationalVersion("0.7.0-beta.9")]
partial class Pulse {
 const string Current="v0.7.0-beta.9";
 const string Repo="zoomprog/BatteryWidget";
 Rectangle updateButton {get{return available?new Rectangle(178,6,98,28):Rectangle.Empty;}}
 string updateText="Обновить";
 bool checking, hourly=true, available;
 string notified="";
 readonly Timer updateTimer=new Timer{Interval=3600000};
 void SetupUpdates(ContextMenuStrip menu){
  var option=new ToolStripMenuItem("Проверять обновления раз в час"){Checked=hourly,CheckOnClick=true};
  option.Click+=(s,e)=>{
   hourly=option.Checked;Save();updateTimer.Enabled=hourly;
   if(hourly)CheckUpdate(true);
  };
  menu.Items.Insert(3,option);
  var check=new ToolStripMenuItem("Проверить обновления Pulse…");
  check.Click+=(s,e)=>{if(!Visible)Toggle();CheckUpdate();};
  menu.Opening+=(s,e)=>check.Enabled=!checking;
  menu.Items.Insert(3,check);
  updateTimer.Tick+=(s,e)=>CheckUpdate(true);
  Shown+=(s,e)=>{if(hourly){updateTimer.Start();CheckUpdate(true);}};
  tray.BalloonTipClicked+=(s,e)=>{if(!Visible)Toggle();if(updateBalloon)CheckUpdate();else Activate();};
  FormClosed+=(s,e)=>updateTimer.Dispose();
 }
 void PaintUpdate(Graphics g){
  if(!available)return;
  using(var path=new GraphicsPath()){
   path.AddArc(178,6,28,28,90,180);path.AddArc(248,6,28,28,270,180);path.CloseFigure();
   using(var b=new SolidBrush(Color.FromArgb(40,84,66)))g.FillPath(b,path);
  }
  using(var p=new Pen(mint,1.6f)){
   p.StartCap=p.EndCap=LineCap.Round;
   g.DrawLine(p,194,14,194,22);g.DrawLines(p,new[]{new Point(190,19),new Point(194,23),new Point(198,19)});
   g.DrawLine(p,189,26,199,26);
  }
  using(var dot=new SolidBrush(Color.Gold))g.FillEllipse(dot,266,5,8,8);
  LabelAt(g,L(updateText),205,12,12,mint,true);
 }
 public class Asset {public string name{get;set;} public long size{get;set;} public string digest{get;set;}}
 public class Release {public string tag_name{get;set;} public Asset[] assets{get;set;}}
 static Version Order(string tag){
  var m=Regex.Match(tag??"", @"\Av(\d+)\.(\d+)\.(\d+)(?:-beta\.(\d+))?\z");
  if(!m.Success)throw new InvalidDataException(L("Неизвестный формат версии."));
  return new Version(int.Parse(m.Groups[1].Value),int.Parse(m.Groups[2].Value),int.Parse(m.Groups[3].Value),m.Groups[4].Success?int.Parse(m.Groups[4].Value):int.MaxValue);
 }
 static HttpClient Client(){
  ServicePointManager.SecurityProtocol|=SecurityProtocolType.Tls12;
  var client=new HttpClient{Timeout=TimeSpan.FromSeconds(30),MaxResponseContentBufferSize=32*1024*1024};
  client.DefaultRequestHeaders.UserAgent.ParseAdd("Pulse/"+Current);
  return client;
 }
 static async Task<Release> Latest(HttpClient c){
  string json=await c.GetStringAsync("https://api.github.com/repos/"+Repo+"/releases/latest?check="+DateTime.UtcNow.Ticks);
  return new JavaScriptSerializer().Deserialize<Release>(json);
 }
 static async Task<byte[]> Fetch(HttpClient c,Release release,string package){
  Order(release.tag_name);
  var asset=Array.Find(release.assets,a=>a.name==package);
  if(asset==null||asset.size<1||asset.size>c.MaxResponseContentBufferSize||string.IsNullOrEmpty(asset.digest))
   throw new InvalidDataException(L("В релизе нет проверяемой сборки Pulse."));
  var bytes=await c.GetByteArrayAsync("https://github.com/"+Repo+"/releases/download/"+release.tag_name+"/"+package);
  using(var hash=SHA256.Create()){
   string digest="sha256:"+BitConverter.ToString(hash.ComputeHash(bytes)).Replace("-","");
   if(bytes.Length!=asset.size||!digest.Equals(asset.digest,StringComparison.OrdinalIgnoreCase))
    throw new InvalidDataException(L("Контрольная сумма файла не совпала."));
  }
  return bytes;
 }
 // Only the updater's GUID-named artifacts are eligible. Never traverse folders.
 static void CleanUpdates(string folder,bool legacyTemp){
  try{
   if((File.GetAttributes(folder)&FileAttributes.ReparsePoint)!=0)return;
   foreach(string path in Directory.EnumerateFiles(folder,"Pulse*")){
    string name=Path.GetFileName(path);
    bool setup=Regex.IsMatch(name,@"\APulseSetup-[a-f0-9]{32}\.exe\z");
    bool pending=Regex.IsMatch(name,@"\APulse\.exe\.[a-f0-9]{32}\.(bak|tmp)\z");
    if(!setup&&(legacyTemp||!pending))continue;
    try{
     if((File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)continue;
     if(legacyTemp){
      var info=FileVersionInfo.GetVersionInfo(path);
      if((info.CompanyName??"").Trim()!="zoomka"||(info.ProductName??"").Trim()!="Pulse"||
         (info.FileDescription??"").Trim()!="Pulse Setup")continue;
     }
     File.Delete(path);
    }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.ComponentModel.Win32Exception){}
   }
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 static void CleanInstalledUpdates(){
  if(!File.Exists(Path.Combine(Application.StartupPath,"Pulse.installed")))return;
  CleanUpdates(Application.StartupPath,false);
  CleanUpdates(Path.GetTempPath(),true);
 }
 static void Install(byte[] bytes){
  string exe=Application.ExecutablePath;
  string token=Guid.NewGuid().ToString("N");
  string tmp=exe+"."+token+".tmp", backup=exe+"."+token+".bak";
  try{
   using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None))f.Write(bytes,0,bytes.Length);
   File.Move(exe,backup);
   try{
    File.Move(tmp,exe);
    using(var child=Process.Start(new ProcessStartInfo(exe,"--updated "+token){UseShellExecute=false,WorkingDirectory=Application.StartupPath})){
     if(child==null||child.WaitForExit(350))throw new IOException(L("Новая версия не запустилась."));
    }
   }catch{
    if(File.Exists(exe))File.Move(exe,tmp);
    File.Move(backup,exe);
    throw;
   }
  }finally{try{File.Delete(tmp);}catch(IOException){}}
 }
 async void CheckUpdate(bool silent=false){
  if(checking)return;
  checking=true;if(!silent){updateText="Проверка";Invalidate();}
  try{
   using(var c=Client()){
    var release=await Latest(c);
    if(IsDisposed)return;
    available=Order(release.tag_name)>Order(Current);Invalidate();
    if(silent){
     if(hourly&&available&&notified!=release.tag_name){
      notified=release.tag_name;Save();
      updateBalloon=true;
      tray.ShowBalloonTip(10000,L("Доступна новая версия Pulse"),notified+L(" · Нажмите, чтобы проверить и установить обновление."),ToolTipIcon.Info);
     }
     return;
    }
    if(!available){
     MessageBox.Show(this,L("Установлена актуальная версия Pulse ")+Current+".","Pulse",MessageBoxButtons.OK,MessageBoxIcon.Information);
     return;
    }
    bool installed=File.Exists(Path.Combine(Application.StartupPath,"Pulse.installed"));
    string package=installed?"PulseSetup.exe":"Pulse.exe";
    if(MessageBox.Show(this,"Pulse "+Current+" → "+release.tag_name+L("\n\nСкачать ")+package+L(" с GitHub и обновить виджет? Настройки сохранятся."),L("Обновление Pulse"),MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
    updateText="Загрузка";Invalidate();
    var bytes=await Fetch(c,release,package);
    if(IsDisposed)return;
    if(installed){
     string setup=Path.Combine(Application.StartupPath,"PulseSetup-"+Guid.NewGuid().ToString("N")+".exe");
     using(var f=new FileStream(setup,FileMode.CreateNew,FileAccess.Write,FileShare.None))f.Write(bytes,0,bytes.Length);
     try{
      using(var proc=Process.Start(new ProcessStartInfo(setup,"/SILENT /NORESTART /RESTARTPULSE=1"){UseShellExecute=false,WorkingDirectory=Application.StartupPath})){
       if(proc==null)throw new IOException(L("Не удалось запустить установщик."));
      }
     }catch{File.Delete(setup);throw;}
    }else Install(bytes);
    Close();
   }
  }catch(Exception ex){
   if(!silent&&!IsDisposed)MessageBox.Show(this,L("Не удалось обновить Pulse.\n")+ex.GetBaseException().Message+L("\n\nПроверьте интернет и права записи в папку приложения."),"Pulse",MessageBoxButtons.OK,MessageBoxIcon.Warning);
  }finally{checking=false;updateText="Обновить";if(!IsDisposed)Invalidate();}
 }
}
