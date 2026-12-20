using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

partial class Pulse {
 int corner=2, transparency,numberFade,iconFade;
 readonly Dictionary<string,Color> palette=new Dictionary<string,Color>();
 Form preferences;
 Color Pick(string key,Color fallback){
  Color c;
  return palette.TryGetValue(key,out c)?c:fallback;
 }
 Color StripColor(int i){
  int value=rows[i].Percent;
  return value<=15?Tint(Kind(i,rows[i]),value):Pick(KeyAt(i),Tint(Kind(i,rows[i]),100));
 }
 void ReadStyle(string line){
  string[] p=line.Split('|');
  int n;
  if((p.Length==3||p.Length==5)&&p[0]=="!panel"){
   if(int.TryParse(p[1],out n)&&n>=0&&n<=3)corner=n;
   if(int.TryParse(p[2],out n)&&n>=0&&n<=100)transparency=n;
   if(p.Length==3)numberFade=iconFade=transparency;
   else{
    if(int.TryParse(p[3],out n)&&n>=0&&n<=100)numberFade=n;
    if(int.TryParse(p[4],out n)&&n>=0&&n<=100)iconFade=n;
   }
  }else if(p.Length==3&&p[0]=="!color"&&p[2].Length==6&&
   int.TryParse(p[2],NumberStyles.HexNumber,CultureInfo.InvariantCulture,out n)){
   palette[p[1]]=Color.FromArgb(255,Color.FromArgb(n));
  }
 }
 void WriteStyle(List<string> lines){
  lines.Add("!panel|"+corner+"|"+transparency+"|"+numberFade+"|"+iconFade);
  foreach(var pair in palette)lines.Add("!color|"+pair.Key+"|"+(pair.Value.ToArgb()&0xffffff).ToString("X6"));
 }
 static Rectangle Placement(Rectangle area,int w,int h,int index){
  return new Rectangle(index%2==0?area.Left+12:area.Right-12-w,index<2?area.Top+8:area.Bottom-h-8,w,h);
 }
 static void Gear(Graphics g,int x,int y,Color color){
  using(var pen=new Pen(color,1.7f)){
   pen.LineJoin=LineJoin.Round;
   var teeth=new PointF[32];
   for(int i=0;i<32;i++){
    double a=(i-.5)*Math.PI/16;
    float r=i%4<2?9.2f:7f;
    teeth[i]=new PointF(x+r*(float)Math.Cos(a),y+r*(float)Math.Sin(a));
   }
   g.DrawPolygon(pen,teeth);g.DrawEllipse(pen,x-3,y-3,6,6);
  }
 }
 void ShowPanelOptions(){
  if(preferences!=null&&!preferences.IsDisposed){preferences.Activate();return;}
  preferences=new PanelOptions(this);
  preferences.Show();
 }
 static GraphicsPath Round(float x,float y,float w,float h,float r){
  var p=new GraphicsPath();float d=r*2;
  p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
  p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);
  p.CloseFigure();return p;
 }
 class PanelOptions:Form {
  readonly Pulse main;
  readonly Color tile=Color.FromArgb(32,37,51),ink=Color.FromArgb(9,31,31);
  readonly string[] labels={"Сверху слева","Сверху справа","Снизу слева","Снизу справа"};
  readonly string[] fades={"Фон","Цифры","Иконки"};
  readonly int lower;
  Point grab;bool drag;
  static void Fill(Graphics g,Color c,float x,float y,float w,float h,float r){
   using(var b=new SolidBrush(c))using(var p=Round(x,y,w,h,r))g.FillPath(b,p);
  }
  static void Caption(Graphics g,string s,Color c,int x,int y,int w,int size,bool right=false,bool center=false){
   using(var f=new Font("Segoe UI",size,FontStyle.Bold,GraphicsUnit.Pixel))
    TextRenderer.DrawText(g,L(s),f,new Rectangle(x,y-12,w,24),c,TextFormatFlags.NoPadding|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis|(center?TextFormatFlags.HorizontalCenter:right?TextFormatFlags.Right:TextFormatFlags.Left));
  }
  class Tile:Button {
   public Action<Graphics,bool> draw;
   bool hover;
   public Tile(){FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;DoubleBuffered=true;}
   protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}
   protected override void OnMouseLeave(EventArgs e){hover=false;Invalidate();base.OnMouseLeave(e);}
   protected override void OnPaint(PaintEventArgs e){
    var g=e.Graphics;g.Clear(Parent.BackColor);g.SmoothingMode=SmoothingMode.AntiAlias;
    draw(g,hover);
    if(Focused&&ShowFocusCues)using(var pen=new Pen(mint))using(var p=Round(1,1,Width-3,Height-3,10))g.DrawPath(pen,p);
   }
  }
  Button Add(Control host,string name,int x,int y,int w,int h,Action<Graphics,bool> paint,Action click){
   var b=new Tile{Text=L(name),Tag=name,AccessibleName=L(name),Bounds=new Rectangle(x,y,w,h),draw=paint};
   b.Click+=(s,e)=>click();host.Controls.Add(b);return b;
  }
  class Slide:Control {
   public Func<int> read;public Action<int> write;
   public Slide(){DoubleBuffered=true;Cursor=Cursors.Hand;TabStop=true;AccessibleRole=AccessibleRole.Slider;}
   void Seek(int x){write(Math.Max(0,Math.Min(100,(int)Math.Round((x-10)*100.0/(Width-20)))));}
   protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);if(e.Button==MouseButtons.Left){Focus();Capture=true;Seek(e.X);}}
   protected override void OnMouseMove(MouseEventArgs e){if(Capture&&e.Button==MouseButtons.Left)Seek(e.X);}
   protected override void OnMouseUp(MouseEventArgs e){Capture=false;base.OnMouseUp(e);}
   protected override bool IsInputKey(Keys k){return k==Keys.Left||k==Keys.Right||base.IsInputKey(k);}
   protected override void OnKeyDown(KeyEventArgs e){
    if(e.KeyCode==Keys.Left||e.KeyCode==Keys.Right)write(Math.Max(0,Math.Min(100,read()+(e.KeyCode==Keys.Left?-1:1))));
   }
   protected override void OnPaint(PaintEventArgs e){
    var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
    float x=10+(Width-20)*read()/100f;
    Fill(g,Color.FromArgb(58,66,85),10,14,Width-20,4,2);
    if(x>=14)Fill(g,mint,10,14,x-10,4,2);
    using(var b=new SolidBrush(Color.FromArgb(Focused?68:32,mint)))g.FillEllipse(b,x-10,6,20,20);
    using(var b=new SolidBrush(mint))g.FillEllipse(b,x-6,10,12,12);
   }
  }
  void Apply(){
   if(main.showStrip)main.strip.RefreshLayout();
   main.Save();Invalidate(true);
  }
  int Fade(int i){return i==0?main.transparency:i==1?main.numberFade:main.iconFade;}
  Picker picker;
  class Picker:Panel {
   public Color Selected;
   readonly TextBox hex;
   public readonly Button accept;
   public readonly Button cancel;
   readonly PanelOptions owner;readonly string title;
   float hue,sat,val;
   bool editing;
   int mode;
   static Color Hue(float h){
    int i=(int)h%6,a=(int)((h-(int)h)*255),b=255-a;
    return i==0?Color.FromArgb(255,a,0):i==1?Color.FromArgb(b,255,0):i==2?Color.FromArgb(0,255,a):i==3?Color.FromArgb(0,b,255):i==4?Color.FromArgb(a,0,255):Color.FromArgb(255,0,b);
   }
   void SetColor(Color c){
    int max=Math.Max(c.R,Math.Max(c.G,c.B)),min=Math.Min(c.R,Math.Min(c.G,c.B));
    if(max!=min)hue=c.GetHue()/60;
    sat=max==0?0:1-min/(float)max;val=max/255f;
    UpdateColor(c);
   }
   void UpdateColor(Color c){
    Selected=c;accept.Enabled=true;hex.ForeColor=Color.White;
    if(!editing)hex.Text=(c.ToArgb()&0xffffff).ToString("X6");
    Invalidate(true);
   }
   void Seek(Point p){
    if(mode==1){
     sat=Math.Max(0,Math.Min(1,(p.X-22)/337f));
     val=1-Math.Max(0,Math.Min(1,(p.Y-64)/159f));
    }else hue=6*Math.Max(0,Math.Min(1,(p.X-22)/337f));
    Color c=Hue(hue);
    Func<int,int> channel=n=>(int)Math.Round(val*(255+(n-255)*sat));
    UpdateColor(Color.FromArgb(channel(c.R),channel(c.G),channel(c.B)));
   }
   public Picker(PanelOptions host,string name,Color initial){
    owner=host;title=name;Text=L("Pulse · Цвет");BackColor=host.BackColor;
    DoubleBuffered=true;
    Bounds=new Rectangle(1,59,380,host.Height-60);
    hex=new TextBox{BorderStyle=BorderStyle.None,BackColor=host.tile,CharacterCasing=CharacterCasing.Upper,MaxLength=7,AccessibleName="HEX",Font=new Font("Consolas",12),Location=new Point(262,336),Width=88};
    Controls.Add(hex);
    int[] presets={0x151822,0x394358,0xffffff,0x66cfff,0x60e5b3,0xffd166,0xff727f,0xbb92ff};
    for(int i=0;i<presets.Length;i++){
     var c=Color.FromArgb(-16777216|presets[i]);
     host.Add(this,"#"+presets[i].ToString("X6"),22+i*43,275,37,36,(g,h)=>{
      Fill(g,c,3,3,30,30,15);
      using(var pen=new Pen(h?mint:Color.FromArgb(90,Color.White),h?2:1))g.DrawEllipse(pen,2,2,32,32);
     },()=>SetColor(c));
    }
    cancel=host.Add(this,"Отмена",22,Height-64,143,43,(g,h)=>{
     Fill(g,host.tile,0,0,143,43,13);Caption(g,"Отмена",h?Color.White:muted,0,21,143,14,false,true);
    },()=>host.EndPick(false));
    accept=host.Add(this,"Применить",177,Height-64,183,43,(g,h)=>{
     Fill(g,!accept.Enabled?muted:h?Color.Aquamarine:mint,0,0,183,43,13);Caption(g,"Применить",host.ink,0,21,183,14,false,true);
    },()=>host.EndPick(true));
    SetColor(initial);
    hex.TextChanged+=(s,e)=>{
     string t=hex.Text;if(t.StartsWith("#"))t=t.Substring(1);
     int rgb;
     if(t.Length!=6||!int.TryParse(t,NumberStyles.AllowHexSpecifier,CultureInfo.InvariantCulture,out rgb)){
      hex.ForeColor=Color.LightCoral;accept.Enabled=false;return;
     }
     editing=true;SetColor(Color.FromArgb(-16777216|rgb));editing=false;
    };
    MouseDown+=(s,e)=>{
     if(e.Button!=MouseButtons.Left||e.X<19||e.X>363)return;
     mode=e.Y>=64&&e.Y<224?1:e.Y>=235&&e.Y<=263?2:0;
     if(mode!=0){Capture=true;Seek(e.Location);}
    };
    MouseMove+=(s,e)=>{if(mode!=0&&Capture&&e.Button==MouseButtons.Left)Seek(e.Location);};
    MouseUp+=(s,e)=>{mode=0;Capture=false;};
   }
   protected override void OnPaint(PaintEventArgs e){
    var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
    Caption(g,"Цвет",Color.White,22,30,90,16);Caption(g,title,muted,124,30,235,14,true);
    using(var path=Round(22,64,338,160,12))
    using(var x=new LinearGradientBrush(new Point(22,64),new Point(360,64),Color.White,Hue(hue)))
    using(var y=new LinearGradientBrush(new Point(22,64),new Point(22,224),Color.FromArgb(0,Color.Black),Color.Black)){
     g.FillPath(x,path);g.FillPath(y,path);
    }
    using(var b=new LinearGradientBrush(new Point(22,0),new Point(360,0),Color.Red,Color.Red)){
     b.InterpolationColors=new ColorBlend{Colors=new[]{Color.Red,Color.Yellow,Color.Lime,Color.Cyan,Color.Blue,Color.Magenta,Color.Red},Positions=new[]{0f,1f/6,2f/6,.5f,4f/6,5f/6,1f}};
     using(var path=Round(22,242,338,14,7))g.FillPath(b,path);
    }
    Action<float,float> mark=(x,y)=>{
     using(var p=new Pen(Color.FromArgb(140,Color.Black),4))g.DrawEllipse(p,x-7,y-7,14,14);
     using(var p=new Pen(Color.White,2))g.DrawEllipse(p,x-7,y-7,14,14);
    };
    mark(22+337*sat,64+159*(1-val));mark(22+337*hue/6,249);
    Fill(g,Selected,22,325,143,42,12);
    Fill(g,owner.tile,177,325,183,42,12);Caption(g,"HEX",muted,192,346,45,13);
    Caption(g,"#",muted,245,346,15,15);
   }
  }
  void ColorRow(Control host,string key,string text,Color fallback,int i,Peripheral row){
   int w=host.Width-(main.rows.Count>=4?20:0);
   Add(host,text,0,44*i,w,44,(g,h)=>{
    var c=main.Pick(key,fallback);
    if(h)Fill(g,tile,0,1,w,42,10);
    if(i>0){
     var state=g.Save();g.TranslateTransform(18,22);g.ScaleTransform(.77f,.77f);g.TranslateTransform(-46,0);
     using(var pen=new Pen(Tint(Kind(i-1,row),100),2.3f))Glyph(g,pen,i-1,0,row);g.Restore(state);
    }else{
     using(var p=new Pen(muted,1.7f))using(var r=Round(8,15,20,14,4)){g.DrawPath(p,r);g.DrawLine(p,12,20,16,20);}
    }
    Caption(g,text,Color.WhiteSmoke,40,22,w-161,14);
    Caption(g,"#"+(c.ToArgb()&0xffffff).ToString("X6"),muted,w-117,22,72,12,true);
    Fill(g,c,w-34,12,28,20,7);
    using(var p=new Pen(Color.FromArgb(94,Color.White)))using(var r=Round(w-34,12,28,20,7))g.DrawPath(p,r);
   },()=>{
    pickKey=key;
    picker=new Picker(this,text,main.Pick(key,fallback));
    normalButton=AcceptButton;
    foreach(Control c in Controls)if(c.Top>=59)c.Hide();
    Controls.Add(picker);
    picker.BringToFront();
    AcceptButton=picker.accept;CancelButton=picker.cancel;
    picker.SelectNextControl(null,true,true,true,true);
    Invalidate();
   });
  }
  string pickKey;
  IButtonControl normalButton;
  void EndPick(bool save){
   if(save)main.palette[pickKey]=picker.Selected;
   AcceptButton=CancelButton=normalButton;
   picker.Dispose();picker=null;
   foreach(Control c in Controls)c.Show();
   if(save)Apply();else Invalidate(true);
  }
  void TranslateControls(Control parent){
   foreach(Control c in parent.Controls){
    string key=c.Tag as string;
    if(key!=null){
     c.AccessibleName=L(key);
     if(c is Tile)c.Text=L(key);
     if(Array.IndexOf(labels,key)>=0)main.hint.SetToolTip(c,L(key));
    }
    TranslateControls(c);
   }
  }
  public void RefreshLanguage(){
   Text=L("Pulse · Мини-панель");
   TranslateControls(this);Invalidate(true);
  }
  public PanelOptions(Pulse owner){
   main=owner;Icon=owner.Icon;Text=L("Pulse · Мини-панель");
   FormBorderStyle=FormBorderStyle.None;DoubleBuffered=true;StartPosition=FormStartPosition.Manual;
   ShowInTaskbar=false;TopMost=true;BackColor=owner.BackColor;KeyPreview=true;
   int count=owner.rows.Count+1,rowsHeight=Math.Min(4,count)*44;
   lower=210+rowsHeight;ClientSize=new Size(382,lower+236);
   using(var path=Round(0,0,Width,Height,20))Region=new Region(path);
   var area=Screen.PrimaryScreen.WorkingArea;
   Location=new Point(area.Left+(area.Width-Width)/2,area.Top+(area.Height-Height)/2);
   MouseDown+=(s,e)=>{drag=e.Button==MouseButtons.Left&&e.Y<62;grab=e.Location;};
   MouseUp+=(s,e)=>drag=false;
   MouseMove+=(s,e)=>{if(drag)Location=new Point(Cursor.Position.X-grab.X,Cursor.Position.Y-grab.Y);};
   for(int lang=0;lang<2;lang++){
    bool en=lang==1;
    Add(this,en?"English":"Русский",250+lang*37,15,37,30,(g,h)=>{
     bool active=english==en;
     Fill(g,active?Color.FromArgb(25,60,55):h?Color.FromArgb(44,51,67):tile,1,1,35,28,9);
     Caption(g,en?"EN":"RU",active?mint:h?Color.White:muted,9,15,27,12);
    },()=>main.SetEnglish(en));
   }
   Add(this,"Закрыть",328,12,36,36,(g,h)=>{
    if(h)Fill(g,tile,1,1,34,34,12);
    using(var p=new Pen(h?Color.White:muted,1.7f)){g.DrawLine(p,12,12,24,24);g.DrawLine(p,12,24,24,12);}
   },Close);
   for(int i=0;i<4;i++){
    int n=i;
    var b=Add(this,labels[n],22+n*87,102,77,52,(g,h)=>{
     bool on=main.corner==n;
     Fill(g,on?Color.FromArgb(25,60,55):h?Color.FromArgb(44,51,67):tile,0,0,77,52,12);
     if(on)using(var p=new Pen(mint,1.3f))using(var r=Round(1,1,75,50,11))g.DrawPath(p,r);
     var c=on?mint:h?Color.White:muted;
     using(var p=new Pen(c,1.5f))using(var r=Round(19,13,39,26,4))g.DrawPath(p,r);
     Fill(g,c,n%2==0?23:40,n<2?17:30,14,5,2);
    },()=>{main.corner=n;Apply();});
    main.hint.SetToolTip(b,L(labels[n]));
   }
   var list=new Panel{Bounds=new Rectangle(22,199,338,rowsHeight),AutoScroll=true};
   Controls.Add(list);
   ColorRow(list,"@background","Фон",main.BackColor,0,null);
   for(int i=0;i<owner.rows.Count;i++)ColorRow(list,owner.KeyAt(i),owner.rows[i].Name,Tint(Kind(i,owner.rows[i]),100),i+1,owner.rows[i]);
   for(int i=0;i<3;i++){
    int n=i;
    Controls.Add(new Slide{Tag=fades[n],AccessibleName=L(fades[n]),Bounds=new Rectangle(105,lower+34+i*40,207,32),read=()=>Fade(n),
     write=v=>{if(n==0)main.transparency=v;else if(n==1)main.numberFade=v;else main.iconFade=v;Apply();}});
   }
   Add(this,"Сбросить",22,lower+171,143,43,(g,h)=>{
    Fill(g,h?Color.FromArgb(44,51,67):tile,0,0,143,43,13);Caption(g,"Сбросить",h?Color.White:muted,0,21,143,14,false,true);
   },()=>{main.palette.Clear();main.corner=2;main.transparency=main.numberFade=main.iconFade=0;Apply();});
   var done=Add(this,"Готово",177,lower+171,183,43,(g,h)=>{
    Fill(g,h?Color.FromArgb(131,248,200):mint,0,0,183,43,13);Caption(g,"Готово",ink,0,21,183,15,false,true);
   },Close);
   AcceptButton=done;CancelButton=done;
  }
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
   using(var p=new Pen(Color.FromArgb(53,61,79)))using(var r=Round(.5f,.5f,Width-1,Height-1,20))g.DrawPath(p,r);
   g.DrawIcon(Icon,new Rectangle(23,18,24,24));
   Caption(g,"P U L S E",Color.White,57,30,80,13);
   Caption(g,"Мини-панель",muted,139,30,109,14);
   using(var line=new Pen(Color.FromArgb(47,53,70)))g.DrawLine(line,22,58,360,58);
   if(picker!=null)return;
   Caption(g,"Положение",Color.White,23,80,180,16);
   Caption(g,labels[main.corner],mint,182,80,177,13,true);
   Caption(g,"Цвета",Color.White,23,182,180,16);
   Caption(g,"Прозрачность",Color.White,23,lower+14,280,16);
   for(int i=0;i<3;i++){
    Caption(g,fades[i],muted,23,lower+50+i*40,85,english?13:14);
    Caption(g,Fade(i)+"%",mint,312,lower+50+i*40,47,14,true);
   }
  }
 }
}
