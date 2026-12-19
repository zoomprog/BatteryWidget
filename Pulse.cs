using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Threading.Tasks;

class Pulse:Form {
 readonly Timer timer=new Timer();
 readonly string file=Path.Combine(Application.StartupPath,"position.txt");
 System.Collections.Generic.List<Peripheral> rows=new System.Collections.Generic.List<Peripheral>();
 int first,visible=2;
 readonly Timer changes=new Timer(){Interval=1500};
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
  int h=42+78*visible;
  Height=h;
  if(Bottom>area.Bottom)Top=Math.Max(area.Top,area.Bottom-h-12);
  using(var path=new GraphicsPath()){
   path.AddArc(0,0,36,36,180,90);path.AddArc(306,0,36,36,270,90);
   path.AddArc(306,h-36,36,36,0,90);path.AddArc(0,h-36,36,36,90,90);
   path.CloseFigure();Region=new Region(path);
  }
  Invalidate();
 }
 bool busy;
 Point offset;
 bool moving;
 [STAThread] static void Main(){
  Application.EnableVisualStyles();
  using(var mutex=new System.Threading.Mutex(false,@"Local\PeripheralPulseWidget")){
   if(mutex.WaitOne(0,true))Application.Run(new Pulse());
  }
 }
 Pulse(){
  Text="Pulse";FormBorderStyle=FormBorderStyle.None;DoubleBuffered=true;
  ClientSize=new Size(342,198);BackColor=Color.FromArgb(21,24,34);
  StartPosition=FormStartPosition.Manual;
  Rectangle a=Screen.PrimaryScreen.WorkingArea;
  Location=new Point(a.Right-Width-24,a.Bottom-Height-24);
  try{
   var s=File.ReadAllLines(file);
   Point pt=new Point(int.Parse(s[0]),int.Parse(s[1]));
   if(Screen.FromPoint(pt).WorkingArea.Contains(new Rectangle(pt,Size)))Location=pt;
   TopMost=bool.Parse(s[2]);
  }catch{}
  rows.Add(new Peripheral("PRO X 2","Поиск…"));
  rows.Add(new Peripheral("Razer","Поиск…"));
  Fit();
  MouseWheel+=(s,e)=>{first-=Math.Sign(e.Delta);Fit();};
  changes.Tick+=(s,e)=>{if(!busy){changes.Stop();Poll();}};
  var menu=new ContextMenuStrip();
  menu.Items.Add("Обновить",null,(s,e)=>Poll());
  var pin=new ToolStripMenuItem("Поверх окон"){Checked=TopMost,CheckOnClick=true};
  pin.Click+=(s,e)=>{TopMost=pin.Checked;Save();};menu.Items.Add(pin);
  menu.Items.Add("Закрыть",null,(s,e)=>Close());ContextMenuStrip=menu;
  MouseDown+=(s,e)=>{moving=e.Button==MouseButtons.Left;offset=e.Location;};
  MouseMove+=(s,e)=>{if(moving)Location=new Point(Cursor.Position.X-offset.X,Cursor.Position.Y-offset.Y);};
  MouseUp+=(s,e)=>{if(moving)Save();moving=false;};
  DoubleClick+=(s,e)=>Poll();
  timer.Interval=(int)TimeSpan.FromMinutes(30).TotalMilliseconds;timer.Tick+=(s,e)=>Poll();Shown+=(s,e)=>{Poll();timer.Start();};
  FormClosed+=(s,e)=>{timer.Dispose();changes.Dispose();};
 }
 void Save(){try{File.WriteAllLines(file,new[]{Left.ToString(),Top.ToString(),TopMost.ToString()});}catch(IOException){}catch(UnauthorizedAccessException){}}
 async void Poll(){
  if(busy)return;busy=true;
    try{
   var result=await Task.Run(()=>{
    var d=new Devices();
    var list=Peripheral.Scan();
    for(int i=1;i>=0;i--){
     string status=d.level[i]<0?"Нет связи":d.charging[i]?"Заряжается":i==0?"Logitech":"Razer";
     list.Insert(0,new Peripheral(i==0?"PRO X 2":d.mouse,status,d.level[i],false));
    }
    return list;
   });
   if(IsDisposed)return;
   rows=result;updated=DateTime.Now.ToString("HH:mm");Fit();
  }finally{busy=false;}
 }
 void LabelAt(Graphics g,string t,int x,int y,int size,Color c,bool bold=false){
  using(var f=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
  using(var b=new SolidBrush(c))g.DrawString(t,f,b,x,y,StringFormat.GenericTypographic);
 }
 protected override void OnPaint(PaintEventArgs e){
  var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
  g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
  Color muted=Color.FromArgb(158,169,193), track=Color.FromArgb(47,53,70);
  LabelAt(g,"P U L S E",22,13,12,muted,true);
  LabelAt(g,updated,283,12,13,muted);
  if(rows.Count>visible)LabelAt(g,"↕  "+(first+1)+"–"+(first+visible)+" / "+rows.Count,135,12,13,muted);
  for(int j=0;j<visible;j++){
   int i=first+j;
   Peripheral row=rows[i];
   int y=75+j*78,v=row.Percent;
   if(j>0)using(var line=new Pen(track))g.DrawLine(line,85,y-39,319,y-39);
   Color c=v<0?muted:v<=15?Color.Salmon:i==0?Color.FromArgb(102,207,255):i==1?Color.FromArgb(97,232,174):Color.FromArgb(192,163,255);
   using(var pen=new Pen(track,4)){
    g.DrawEllipse(pen,21,y-25,50,50);
    pen.Color=c;pen.StartCap=pen.EndCap=LineCap.Round;
    if(v>0)g.DrawArc(pen,21,y-25,50,50,-90,v*3.6f);
    pen.Width=2;
    if(i==0){
     g.DrawArc(pen,35,y-11,22,22,180,180);
     foreach(int x in new[]{35,52})g.DrawRectangle(pen,x,y,5,9);
    }else if(i==1){
     g.DrawArc(pen,38,y-12,16,16,180,180);g.DrawArc(pen,38,y-4,16,16,0,180);
     foreach(int x in new[]{38,54})g.DrawLine(pen,x,y-4,x,y+4);
     g.DrawLine(pen,46,y-6,46,y-2);
    }else if(row.Pad){
     g.DrawPolygon(pen,new Point[]{new Point(36,y-7),new Point(56,y-7),new Point(60,y+9),new Point(55,y+9),new Point(51,y+4),new Point(41,y+4),new Point(37,y+9),new Point(32,y+9)});
     g.DrawLine(pen,38,y-1,44,y-1);g.DrawLine(pen,41,y-4,41,y+2);
     g.DrawEllipse(pen,50,y,1,1);g.DrawEllipse(pen,53,y-3,1,1);
    }else{
     g.DrawRectangle(pen,36,y-6,19,12);g.DrawLine(pen,58,y-2,58,y+2);
    }
   }
   using(var f=new Font("Segoe UI",15,FontStyle.Bold,GraphicsUnit.Pixel))
    TextRenderer.DrawText(g,row.Name,f,new Rectangle(85,y-23,156,23),Color.White,TextFormatFlags.EndEllipsis|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix);
   LabelAt(g,row.Status,88,y+3,13,muted);
   string n=v<0?"—":v.ToString();
   using(var font=new Font("Segoe UI",30,FontStyle.Bold,GraphicsUnit.Pixel))
   using(var brush=new SolidBrush(c))
   using(var fmt=new StringFormat(StringFormat.GenericTypographic){Alignment=StringAlignment.Far})
    g.DrawString(n,font,brush,300,y-21,fmt);
   if(v>=0)LabelAt(g,"%",303,y-9,17,c,true);
  }
 }
}
