using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Threading.Tasks;

partial class Pulse:Form {
 readonly Timer timer=new Timer();
 readonly string file=Path.Combine(Application.StartupPath,"position.txt");
 System.Collections.Generic.List<Peripheral> rows=new System.Collections.Generic.List<Peripheral>();
 int first,visible=2;
 readonly Timer changes=new Timer(){Interval=1500};
 readonly Timer recovery=new Timer(){Interval=3000};
 readonly System.Collections.Generic.Dictionary<string,string> missingMice=new System.Collections.Generic.Dictionary<string,string>();
 Point lastPointer;
 bool firstRetry;
 string updated="--:--";
 protected override void WndProc(ref Message m){
  base.WndProc(ref m);
  if(m.Msg==0x219 && m.WParam.ToInt32()==7 && changes!=null&&!IsDisposed){
   changes.Stop();changes.Start();
  }
 }
 void Fit(){
  Rectangle area=Screen.FromControl(this).WorkingArea;
  visible=Math.Min(rows.Count,Math.Max(1,(area.Height-42)/78));
  first=Math.Max(0,Math.Min(first,rows.Count-visible));
  int h=42+78*Math.Max(1,visible);
  Height=h;
  if(Bottom>area.Bottom)Top=Math.Max(area.Top,area.Bottom-h-12);
  using(var path=new GraphicsPath()){
   path.AddArc(0,0,36,36,180,90);path.AddArc(346,0,36,36,270,90);
   path.AddArc(346,h-36,36,36,0,90);path.AddArc(0,h-36,36,36,90,90);
   path.CloseFigure();Region=new Region(path);
  }
  Invalidate();
 }
 bool busy;
 Point offset;
 bool moving;
 static string ExitEventName(){
  using(var sha=System.Security.Cryptography.SHA256.Create()){
   return @"Local\Pulse.Exit."+BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(Application.ExecutablePath.ToUpperInvariant())));
  }
 }
 [STAThread] static void Main(string[] args){
  if(args.Length==1&&(args[0]=="--startup-on"||args[0]=="--startup-off"||args[0]=="--startup-sync")){
   try{
    bool? choice=args[0]=="--startup-sync"?(bool?)null:args[0]=="--startup-on";
    SetStartup(StartupFolder(),Application.ExecutablePath,choice);
   }catch(Exception){Environment.ExitCode=1;}
   return;
  }
  if(args.Length==1&&args[0]=="--close-for-setup"){
   System.Threading.EventWaitHandle signal;
   if(System.Threading.EventWaitHandle.TryOpenExisting(ExitEventName(),out signal)){
    using(signal)signal.Set();
    using(var gate=new System.Threading.Mutex(false,@"Local\PeripheralPulseWidget")){
     try{if(gate.WaitOne(5000))gate.ReleaseMutex();}catch(System.Threading.AbandonedMutexException){}
    }
   }
   CleanInstalledUpdates();
   return;
  }
  Application.EnableVisualStyles();
  using(var mutex=new System.Threading.Mutex(false,@"Local\PeripheralPulseWidget")){
   bool restart=args.Length==2&&args[0]=="--updated"&&System.Text.RegularExpressions.Regex.IsMatch(args[1],@"\A[a-f0-9]{32}\z");
   try{if(!mutex.WaitOne(restart?12000:0))return;}catch(System.Threading.AbandonedMutexException){}
   try{
    try{SetStartup(StartupFolder(),Application.ExecutablePath,null);}
    catch(Exception ex){System.Diagnostics.Trace.WriteLine(ex);}
    var app=new Pulse();
    app.Shown+=async (s,e)=>{
     await Task.Delay(5000);
     if(!app.IsDisposed&&!app.checking)await Task.Run((Action)CleanInstalledUpdates);
    };
    if(restart)app.Shown+=(s,e)=>{
     try{File.Delete(Application.ExecutablePath+"."+args[1]+".bak");}catch(IOException){}catch(UnauthorizedAccessException){}
    };
    using(var signal=new System.Threading.EventWaitHandle(false,System.Threading.EventResetMode.AutoReset,ExitEventName()))
    using(var watcher=new Timer{Interval=300}){
     watcher.Tick+=(s,e)=>{if(signal.WaitOne(0))app.Close();};
     watcher.Start();
     Application.Run(app);
    }
   }finally{mutex.ReleaseMutex();}
  }
 }
 Pulse(){
  Text="Pulse";FormBorderStyle=FormBorderStyle.None;DoubleBuffered=true;
  ClientSize=new Size(382,198);BackColor=Color.FromArgb(21,24,34);
  StartPosition=FormStartPosition.Manual;
  Rectangle a=Screen.PrimaryScreen.WorkingArea;
  Location=new Point(a.Right-Width-24,a.Bottom-Height-24);
  english=false;
  try{
   var s=File.ReadAllLines(file);
   Point pt=new Point(int.Parse(s[0]),int.Parse(s[1]));
   if(Screen.FromPoint(pt).WorkingArea.Contains(new Rectangle(pt,Size)))Location=pt;
   TopMost=bool.Parse(s[2]);if(s.Length>3)showStrip=bool.Parse(s[3]);for(int i=4;i<s.Length;i++){if(s[i]=="!lang|en")english=true;else if(s[i]=="!manual")hourly=false;else if(s[i].StartsWith("!seen:"))notified=s[i].Substring(6);else if(s[i].StartsWith("!low:"))warned.Add(s[i].Substring(5));else if(s[i].StartsWith("!panel|")||s[i].StartsWith("!color|"))ReadStyle(s[i]);else hidden.Add(s[i]);}
  }catch{}
  Fit();
  MouseWheel+=(s,e)=>{first-=Math.Sign(e.Delta);Fit();};
  changes.Tick+=(s,e)=>{if(!busy){changes.Stop();Poll();}};
  var menu=new ContextMenuStrip();
  menu.Items.Add("Обновить заряд",null,(s,e)=>Poll());
  var pin=new ToolStripMenuItem("Поверх окон"){Checked=TopMost,CheckOnClick=true};
  pin.Click+=(s,e)=>{TopMost=pin.Checked;Save();};menu.Items.Add(pin);
  menu.Items.Add("Закрыть",null,(s,e)=>Close());ContextMenuStrip=menu;Setup(menu);SetupUpdates(menu);SetupStartup(menu);SetupLanguage(menu);
  MouseDown+=(s,e)=>{moving=e.Button==MouseButtons.Left&&!updateButton.Contains(e.Location)&&!eye.Contains(e.Location)&&RowAt(e.Location)<0;offset=e.Location;};
  MouseMove+=(s,e)=>{if(moving)Location=new Point(Cursor.Position.X-offset.X,Cursor.Position.Y-offset.Y);};
  MouseUp+=(s,e)=>{if(moving)Save();moving=false;};
  MouseDoubleClick+=(s,e)=>{if(!updateButton.Contains(e.Location)&&!eye.Contains(e.Location)&&RowAt(e.Location)<0)Poll();};
  timer.Interval=(int)TimeSpan.FromMinutes(30).TotalMilliseconds;timer.Tick+=(s,e)=>Poll();Shown+=(s,e)=>{Poll();timer.Start();};
  recovery.Tick+=(s,e)=>RetryMice();
  FormClosed+=(s,e)=>{timer.Dispose();changes.Dispose();recovery.Dispose();};
 }
 void Save(){try{var settings=new System.Collections.Generic.List<string>{Left.ToString(),Top.ToString(),TopMost.ToString(),showStrip.ToString()};WriteStyle(settings);if(english)settings.Add("!lang|en");settings.AddRange(hidden);foreach(string key in warned)settings.Add("!low:"+key);if(!hourly)settings.Add("!manual");if(notified!="")settings.Add("!seen:"+notified);File.WriteAllLines(file,settings);}catch(IOException){}catch(UnauthorizedAccessException){}}
 const int LowThreshold=20;
 readonly System.Collections.Generic.HashSet<string> warned=new System.Collections.Generic.HashSet<string>();
 bool updateBalloon;
 static bool ShouldNotify(Peripheral row,string key,System.Collections.Generic.HashSet<string> sent){
  if(row.Percent>LowThreshold&&row.Percent<=100){
   sent.Remove(key);
   return false;
  }
  if(row.Status=="Заряжается")return false;
  if(row.Percent<0&&row.Status!="Критический")return false;
  return row.Percent<=LowThreshold&&sent.Add(key);
 }
 void CheckLowBattery(){
  var messages=new System.Collections.Generic.List<string>();
  int previous=warned.Count;
  for(int i=0;i<rows.Count;i++){
   var row=rows[i];
   if(!ShouldNotify(row,KeyAt(i),warned))continue;
   string level=row.Percent<0?L("критический заряд"):row.Percent+"%";
   string name=row.Name.Length>36?row.Name.Substring(0,35)+"…":row.Name;
   messages.Add(L(name)+" — "+level);
  }
  if(messages.Count>0){
   string body=string.Join("\n",messages.GetRange(0,Math.Min(messages.Count,3)));
   if(messages.Count>3)body+=L("\nЕщё устройств: ")+(messages.Count-3);
   updateBalloon=false;
   tray.ShowBalloonTip(10000,L("Pulse · Низкий заряд"),body,ToolTipIcon.Warning);
  }
  if(previous!=warned.Count||messages.Count>0)Save();
 }
 void RestoreMouse(Peripheral row){
  int index=rows.FindIndex(x=>x.Receiver==row.Receiver||x.Id==row.Receiver);
  if(index>=0){
   row.Id=rows[index].Id;
   rows[index]=row;
  }else{
   if(row.Id==null||rows.Exists(x=>x.Id==row.Id))row.Id=row.Receiver;
   rows.Insert(rows.FindLastIndex(x=>x.DeviceKind==0)+1,row);
  }
  missingMice.Remove(row.Receiver);
 }
 async void RetryMice(){
  if(busy||missingMice.Count==0)return;
  if(!firstRetry&&Cursor.Position==lastPointer)return;
  firstRetry=false;lastPointer=Cursor.Position;
  busy=true;
  try{
   var requests=new System.Collections.Generic.Dictionary<string,string>(missingMice);
   foreach(var pair in requests){
    var row=await Task.Run(()=>Devices.RetryMouse(pair.Key,pair.Value));
    if(IsDisposed)return;
    if(row!=null)RestoreMouse(row);
   }
   if(missingMice.Count==0)recovery.Stop();
   else recovery.Interval=10000;
   if(missingMice.Count!=requests.Count){
    updated=DateTime.Now.ToString("HH:mm");Fit();Sync();CheckLowBattery();
   }
  }finally{busy=false;}
 }
 async void Poll(){
  if(busy)return;busy=true;
    try{
   var pending=new System.Collections.Generic.Dictionary<string,string>();
   var result=await Task.Run(()=>{
    var list=Peripheral.Scan();
    Devices.Collect(list,(key,pid)=>pending[key]=pid);
    return list;
   });
   if(IsDisposed)return;
   recovery.Stop();missingMice.Clear();
   foreach(var pair in pending){
    missingMice[pair.Key]=pair.Value;
    var known=rows.Find(x=>x.Receiver==pair.Key);
    if(known!=null&&!result.Exists(x=>x.Id==known.Id||x.Id==pair.Key))
     result.Insert(Math.Min(rows.IndexOf(known),result.Count),new Peripheral(known.Name,"Нет связи",-1,false){
      DeviceKind=1,Id=known.Id,Receiver=pair.Key});
   }
   if(missingMice.Count>0){
    lastPointer=Cursor.Position;firstRetry=true;recovery.Interval=3000;recovery.Start();
   }
   rows=result;updated=DateTime.Now.ToString("HH:mm");Fit();Sync();CheckLowBattery();
  }finally{busy=false;}
 }
 void LabelAt(Graphics g,string t,int x,int y,int size,Color c,bool bold=false){
  using(var f=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
  using(var b=new SolidBrush(c))g.DrawString(t,f,b,x,y,StringFormat.GenericTypographic);
 }
 static void Glyph(Graphics g,Pen pen,int i,int y,Peripheral row){
    int kind=Kind(i,row);pen.LineJoin=LineJoin.Round;pen.StartCap=pen.EndCap=LineCap.Round; if(kind==0){
     g.DrawArc(pen,35,y-11,22,22,180,180);
     foreach(int x in new[]{35,52})g.DrawRectangle(pen,x,y,5,9);
    }else if(kind==1){
     g.DrawArc(pen,38,y-12,16,16,180,180);g.DrawArc(pen,38,y-4,16,16,0,180);
     foreach(int x in new[]{38,54})g.DrawLine(pen,x,y-4,x,y+4);
     g.DrawLine(pen,46,y-6,46,y-2);
    }else if(kind==2){
     using(var path=new GraphicsPath()){
      path.AddBezier(32,y+6,33,y-4,33,y-10,41,y-8);
      path.AddLine(41,y-8,51,y-8);
      path.AddBezier(51,y-8,59,y-10,59,y-4,60,y+6);
      path.AddBezier(60,y+6,60,y+13,54,y+9,51,y+4);
      path.AddLine(51,y+4,41,y+4);
      path.AddBezier(41,y+4,38,y+9,32,y+13,32,y+6);
      g.DrawPath(pen,path);
     }
     g.DrawLine(pen,37,y-2,43,y-2);g.DrawLine(pen,40,y-5,40,y+1);
     g.DrawEllipse(pen,50,y-1,1,1);g.DrawEllipse(pen,53,y-4,1,1);
    }else if(kind==3){
     g.DrawRectangle(pen,32,y-9,28,18);
     for(int k=0;k<5;k++)for(int l=0;l<2;l++)g.DrawLine(pen,36+k*5,y-5+l*4,37+k*5,y-5+l*4);
     g.DrawLine(pen,40,y+4,52,y+4);
    }else{
     g.DrawRectangle(pen,36,y-6,19,12);g.DrawLine(pen,58,y-2,58,y+2);
    }
 }
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
  g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
  Color muted=Color.FromArgb(158,169,193), track=Color.FromArgb(47,53,70);
  g.DrawIcon(Icon,new Rectangle(17,10,20,20));EyeArt(g);PaintUpdate(g);LabelAt(g,"P U L S E",45,12,12,Color.White,true);
  LabelAt(g,updated,323,12,13,muted);
  if(rows.Count==0)LabelAt(g,updated=="--:--"?L("Поиск…"):english?"No battery data available":"Нет данных о заряде",24,68,15,muted,true);
  if(rows.Count>visible)LabelAt(g,"↕  "+(first+1)+"–"+(first+visible)+" / "+rows.Count,107,13,11,muted);
  for(int j=0;j<visible;j++){
   int i=first+j;
   Peripheral row=rows[i];
   int y=75+j*78,v=row.Percent;
   if(j>0)using(var line=new Pen(track))g.DrawLine(line,85,y-39,360,y-39);
   Color c=Tint(Kind(i,row),v);DrawEye(g,350,y,!hidden.Contains(KeyAt(i)),c);
   using(var pen=new Pen(track,4)){
    g.DrawEllipse(pen,21,y-25,50,50);
    pen.Color=c;pen.StartCap=pen.EndCap=LineCap.Round;
    if(v>0)g.DrawArc(pen,21,y-25,50,50,-90,v*3.6f);
    pen.Width=2;
    Glyph(g,pen,i,y,row);
   }
   using(var f=new Font("Segoe UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
    TextRenderer.DrawText(g,L(row.Name),f,new Rectangle(85,y-23,156,23),Color.White,TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix);
   LabelAt(g,L(row.Status),88,y+3,13,muted);
   string n=v<0?"—":v.ToString();
   using(var font=new Font("Segoe UI",30,FontStyle.Bold,GraphicsUnit.Pixel))
   using(var brush=new SolidBrush(c))
   using(var fmt=new StringFormat(StringFormat.GenericTypographic){Alignment=StringAlignment.Far})
    g.DrawString(n,font,brush,300,y-21,fmt);
   if(v>=0)LabelAt(g,"%",303,y-9,17,c,true);
  }
 }
}
