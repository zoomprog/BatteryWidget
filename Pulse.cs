using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Threading.Tasks;

class Pulse:Form {
 readonly Timer timer=new Timer();
 readonly string file=Path.Combine(Application.StartupPath,"position.txt");
 Devices data;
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
  using(var p=new GraphicsPath()){
   p.AddArc(0,0,36,36,180,90);p.AddArc(306,0,36,36,270,90);
   p.AddArc(306,162,36,36,0,90);p.AddArc(0,162,36,36,90,90);
   p.CloseFigure();Region=new Region(p);
  }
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
  FormClosed+=(s,e)=>timer.Dispose();
 }
 void Save(){try{File.WriteAllLines(file,new[]{Left.ToString(),Top.ToString(),TopMost.ToString()});}catch(IOException){}catch(UnauthorizedAccessException){}}
 async void Poll(){
  if(busy)return;busy=true;
  try{data=await Task.Run(()=>new Devices());Invalidate();}finally{busy=false;}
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
  LabelAt(g,DateTime.Now.ToString("HH:mm"),283,12,13,muted);
  using(var pen=new Pen(track))g.DrawLine(pen,85,114,319,114);
  for(int i=0;i<2;i++){
   int y=75+i*78,v=data==null?-1:data.level[i];
   Color c=v<0?muted:v<=15?Color.Salmon:i==0?Color.FromArgb(102,207,255):Color.FromArgb(97,232,174);
   using(var pen=new Pen(track,4)){
    g.DrawEllipse(pen,21,y-25,50,50);
    pen.Color=c;pen.StartCap=pen.EndCap=LineCap.Round;
    if(v>0)g.DrawArc(pen,21,y-25,50,50,-90,v*3.6f);
    pen.Width=2;
    if(i==0){
     g.DrawArc(pen,35,y-11,22,22,180,180);
     foreach(int x in new[]{35,52})g.DrawRectangle(pen,x,y,5,9);
    }else{
     g.DrawArc(pen,38,y-12,16,16,180,180);g.DrawArc(pen,38,y-4,16,16,0,180);
     foreach(int x in new[]{38,54})g.DrawLine(pen,x,y-4,x,y+4);
     g.DrawLine(pen,46,y-6,46,y-2);
    }
   }
   LabelAt(g,i==0?"PRO X 2":data==null?"Razer":data.mouse,87,y-22,16,Color.White,true);
   LabelAt(g,data==null?"Поиск…":v<0?"Нет связи":data.charging[i]?"Заряжается":i==0?"Logitech":"Razer",88,y+3,13,muted);
   string n=v<0?"—":v.ToString();
   using(var font=new Font("Segoe UI",30,FontStyle.Bold,GraphicsUnit.Pixel))
   using(var brush=new SolidBrush(c))
   using(var fmt=new StringFormat(StringFormat.GenericTypographic){Alignment=StringAlignment.Far})
    g.DrawString(n,font,brush,300,y-21,fmt);
   if(v>=0)LabelAt(g,"%",303,y-9,17,c,true);
  }
 }
}

