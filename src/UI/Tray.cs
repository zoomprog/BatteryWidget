using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class Pulse {
 // WinForms creates hidden owner windows for ShowInTaskbar=false.
 // Supply both icon sizes to these owners and the tray message window too.
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern bool EnumThreadWindows(uint id,WindowCallback callback,IntPtr data);
 delegate bool WindowCallback(IntPtr hwnd,IntPtr data);
 [System.Runtime.InteropServices.DllImport("kernel32.dll")]
 static extern uint GetCurrentThreadId();
 [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode)]
 static extern int GetClassName(IntPtr hwnd,System.Text.StringBuilder name,int length);
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern IntPtr SendMessage(IntPtr hwnd,int message,IntPtr size,IntPtr value);
 static Icon smallIcon,largeIcon;
 static void SetWindowIcons(){
  if(smallIcon==null){
   smallIcon=new Icon(Icon.ExtractAssociatedIcon(Application.ExecutablePath),SystemInformation.SmallIconSize);
   largeIcon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  }
  var name=new System.Text.StringBuilder(256);
  EnumThreadWindows(GetCurrentThreadId(),(hwnd,data)=>{
   if(GetClassName(hwnd,name,name.Capacity)>0&&name.ToString().StartsWith("WindowsForms10.Window.",StringComparison.Ordinal)){
    SendMessage(hwnd,0x80,IntPtr.Zero,smallIcon.Handle);
    SendMessage(hwnd,0x80,new IntPtr(1),largeIcon.Handle);
   }
   return true;
  },IntPtr.Zero);
 }
 readonly NotifyIcon tray=new NotifyIcon();
 readonly ToolTip hint=new ToolTip();
 readonly Rectangle eye=new Rectangle(281,5,34,30);
 readonly ToolStripMenuItem compact=new ToolStripMenuItem("Мини-панель");
 Strip strip;
 bool showStrip;
 static Color mint=Color.FromArgb(97,232,174),muted=Color.FromArgb(158,169,193);
 static Color Tint(int i,int v){
  return v<0?muted:v<=15?Color.Salmon:i==0?Color.FromArgb(102,207,255):i==1?mint:Color.FromArgb(192,163,255);
 }
 void Toggle(){
  if(showStrip){Eye();return;}
  if(Visible)Hide();else{Show();Activate();BringToFront();}
 }
 void Eye(){
  showStrip=!showStrip;
  if(showStrip){
   Hide();
  }else{
   strip.Hide();
   Show();Activate();BringToFront();
  }
  Save();Sync();Invalidate();
 }
 void EyeArt(Graphics g){DrawEye(g,298,20,showStrip,mint);}
 void Setup(ContextMenuStrip menu){
  ShowInTaskbar=false;
  Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  tray.Icon=Icon;tray.Text="Pulse";tray.ContextMenuStrip=menu;
  tray.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)Toggle();};
  tray.Visible=true;
  strip=new Strip(this){ContextMenuStrip=menu};
  compact.Click+=(s,e)=>Eye();
  var toggle=new ToolStripMenuItem();
  toggle.Click+=(s,e)=>Toggle();
  menu.Opening+=(s,e)=>toggle.Text=Visible?L("Свернуть в трей"):L("Открыть Pulse");
  menu.Items.Insert(0,toggle);menu.Items.Insert(1,compact);
  menu.Items.Insert(2,new ToolStripMenuItem("Настройки мини-панели…",null,(s,e)=>ShowPanelOptions()));menu.Items.Insert(3,new ToolStripSeparator());
  menu.Items.Insert(menu.Items.Count-1,new ToolStripSeparator());
  MouseMove+=(s,e)=>{
   int i=RowAt(e.Location);bool over=updateButton.Contains(e.Location)||i>=0||eye.Contains(e.Location);
   Cursor=over?Cursors.Hand:Cursors.Default;
   string text=updateButton.Contains(e.Location)?L("Проверить обновления Pulse · ")+Current:i>=0?(hidden.Contains(KeyAt(i))?L("Показать в трее"):L("Скрыть из трея")):over?(showStrip?L("Скрыть мини-панель"):L("Показать мини-панель")):"";
   if(hint.GetToolTip(this)!=text)hint.SetToolTip(this,text);
  };
  MouseClick+=(s,e)=>{if(e.Button!=MouseButtons.Left)return;int i=RowAt(e.Location);if(updateButton.Contains(e.Location))CheckUpdate();else if(i>=0)SwitchRow(i);else if(eye.Contains(e.Location))Eye();};
  Shown+=(s,e)=>{if(showStrip)Hide();Sync();};
  FormClosed+=(s,e)=>{foreach(string id in new System.Collections.Generic.List<string>(badges.Keys))Drop(id);tray.Visible=false;tray.Dispose();if(preferences!=null)preferences.Dispose();strip.Dispose();hint.Dispose();menu.Dispose();};
 }
 void Sync(){
  UpdateBadges();compact.Checked=showStrip;
  string text="Pulse";
  foreach(var row in rows)text+="\n"+L(row.Name)+"  "+(row.Percent<0?L(row.Status):row.Percent+"%");
  tray.Text=text.Length>63?text.Substring(0,62)+"…":text;
  if(showStrip)strip.RefreshLayout();else strip.Hide();
  SetWindowIcons();
 }
 partial class Strip:Form {
  readonly Pulse main;
  protected override bool ShowWithoutActivation{get{return true;}}
  public Strip(Pulse owner){
   main=owner;Icon=owner.Icon;DoubleBuffered=true;FormBorderStyle=FormBorderStyle.None;
   ShowInTaskbar=false;TopMost=true;BackColor=owner.BackColor;StartPosition=FormStartPosition.Manual;
   Cursor=Cursors.Hand;
   MouseEnter+=(s,e)=>Expand(true);
   MouseLeave+=(s,e)=>Expand(false);
   VisibleChanged+=(s,e)=>{if(!Visible)expanded=false;};
   MouseClick+=(s,e)=>{
    if(e.Button!=MouseButtons.Left)return;
    if(GearHit(e.Location))main.ShowPanelOptions();else main.Eye();
   };
   FormClosing+=(s,e)=>{if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;main.Eye();}};
  }
  bool expanded;
  bool RightCorner{get{return main.corner%2!=0;}}
  int ToolsLeft{get{return RightCorner?0:Width-78;}}
  bool GearHit(Point p){return expanded&&p.Y<40&&p.X>=ToolsLeft+2&&p.X<ToolsLeft+39;}
  public void Expand(bool value){
   if(expanded==value||!Visible)return;
   expanded=value;
   RefreshLayout(false);
  }
  int columns;
  public void RefreshLayout(bool checkPointer=true){
   var area=Screen.PrimaryScreen.WorkingArea;
   columns=Math.Max(1,Math.Min(main.rows.Count,(area.Width-112)/91));
   int h=40*Math.Max(1,(main.rows.Count+columns-1)/columns);
   Bounds=Placement(area,(expanded?88:20)+(main.rows.Count==0?130:columns*91),h,main.corner);
   if(checkPointer&&expanded&&!Bounds.Contains(Cursor.Position)){
    expanded=false;
    Bounds=Placement(area,20+(main.rows.Count==0?130:columns*91),h,main.corner);
   }
   BackColor=main.Pick("@background",main.BackColor);

   using(var p=new GraphicsPath()){
    p.AddArc(0,0,28,28,180,90);p.AddArc(Width-28,0,28,28,270,90);
    p.AddArc(Width-28,h-28,28,28,0,90);p.AddArc(0,h-28,28,28,90,90);
    p.CloseFigure();Region=new Region(p);
   }
   if(!Visible)Show();
   RenderStrip();
  }
 }
}
