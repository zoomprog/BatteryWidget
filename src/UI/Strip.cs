using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class Pulse {
 partial class Strip {
  // A layered window keeps text and icons independent of the background alpha.
  protected override CreateParams CreateParams{
   get{var p=base.CreateParams;p.ExStyle|=0x80000;return p;}
  }
  [StructLayout(LayoutKind.Sequential,Pack=1)]
  struct Blend {public byte Operation,Flags,Alpha,Format;}
  [DllImport("user32.dll",SetLastError=true)]
  static extern bool UpdateLayeredWindow(IntPtr hwnd,IntPtr dst,ref Point location,ref Size size,IntPtr src,ref Point origin,int key,ref Blend blend,int flags);
  [DllImport("gdi32.dll")]static extern IntPtr CreateCompatibleDC(IntPtr dc);
  [DllImport("gdi32.dll")]static extern IntPtr SelectObject(IntPtr dc,IntPtr bmp);
  [DllImport("gdi32.dll")]static extern bool DeleteObject(IntPtr obj);
  [DllImport("gdi32.dll")]static extern bool DeleteDC(IntPtr dc);
  static int Alpha(int amount){return (int)Math.Round(255*(100-amount)/100.0);}
  public Bitmap Surface(){
   var image=new Bitmap(Width,Height,PixelFormat.Format32bppPArgb);
   using(var g=Graphics.FromImage(image)){
    g.SmoothingMode=SmoothingMode.AntiAlias;
    g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
    // Alpha 1 keeps empty areas clickable when the background is transparent.
    using(var shape=Round(0,0,Width,Height,14))
    using(var brush=new SolidBrush(Color.FromArgb(Math.Max(1,Alpha(main.transparency)),BackColor)))g.FillPath(brush,shape);
    if(expanded){
    bool light=BackColor.GetBrightness()>.57f;
    if(main.transparency>40){
     using(var p=Round(ToolsLeft+5,5,68,30,12))
     using(var b=new SolidBrush(Color.FromArgb(180,18,23,34)))g.FillPath(b,p);
     light=false;
    }
    Gear(g,ToolsLeft+21,20,light?Color.FromArgb(20,36,47):Color.WhiteSmoke);
    DrawEye(g,ToolsLeft+56,20,true,light?Color.FromArgb(0,88,68):mint);
    }
    using(var divider=new Pen(Color.FromArgb(Alpha(main.transparency),51,58,74))){
     int edge=RightCorner?78:Width-78;if(expanded)g.DrawLine(divider,edge,11,edge,29);
     if(main.rows.Count==0)main.LabelAt(g,main.updated=="--:--"?L("Поиск…"):L("Нет данных"),15+(expanded&&RightCorner?68:0),10,14,muted,true);
     for(int i=0;i<main.rows.Count;i++){
      var row=main.rows[i];int v=row.Percent;
      int x=10+(expanded&&RightCorner?68:0)+i%columns*91,y=20+i/columns*40;
      var c=main.StripColor(i);
      if(i%columns!=0)g.DrawLine(divider,x,y-9,x,y+9);
      var state=g.Save();
      g.TranslateTransform(x+19,y);g.ScaleTransform(.74f,.74f);g.TranslateTransform(-46,0);
      using(var pen=new Pen(Color.FromArgb(Alpha(main.iconFade),c),2.4f))Glyph(g,pen,i,0,row);
      g.Restore(state);
      main.LabelAt(g,v>=0?v+"%":row.Status=="Заряжается"?"⚡":"—",x+36,y-11,16,Color.FromArgb(Alpha(main.numberFade),c),true);
     }
    }
   }
   return image;
  }
  void RenderStrip(){
   using(var image=Surface()){
    IntPtr dc=CreateCompatibleDC(IntPtr.Zero);
    IntPtr bmp=image.GetHbitmap(Color.FromArgb(0));
    IntPtr old=SelectObject(dc,bmp);
    try{
     var pos=Location;var size=Size;var origin=Point.Empty;
     var blend=new Blend{Alpha=255,Format=1};
     if(!UpdateLayeredWindow(Handle,IntPtr.Zero,ref pos,ref size,dc,ref origin,0,ref blend,2))
      throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
    }finally{SelectObject(dc,old);DeleteObject(bmp);DeleteDC(dc);}
   }
  }
 }
}
