using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class Pulse {
 readonly HashSet<string> hidden=new HashSet<string>();
 readonly Dictionary<string,NotifyIcon> badges=new Dictionary<string,NotifyIcon>();
 string KeyAt(int i){
  if(i<2)return i==0?"headset":"mouse";
  if(rows[i].Id!=null)return rows[i].Id;
  int copy=0;
  for(int n=2;n<i;n++)if(rows[n].Name==rows[i].Name)copy++;
  return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(rows[i].Name))+"."+copy;
 }
 int RowAt(Point pt){
  if(pt.X<329||pt.X>371||pt.Y<55)return -1;
  int k=(pt.Y-55)/78;
  return k<visible&&pt.Y-55-k*78<40?first+k:-1;
 }
 void SwitchRow(int i){
  string id=KeyAt(i);
  if(!hidden.Add(id))hidden.Remove(id);
  Save();UpdateBadges();Invalidate();hint.Hide(this);
 }
 static void DrawEye(Graphics g,int x,int y,bool on,Color color){
  using(var p=new Pen(on?color:Color.FromArgb(119,130,155),1.8f)){
   p.StartCap=p.EndCap=LineCap.Round;
   g.DrawBezier(p,x-10,y,x-5,y-9,x+5,y-9,x+10,y);
   g.DrawBezier(p,x-10,y,x-5,y+9,x+5,y+9,x+10,y);
   g.DrawEllipse(p,x-3,y-3,6,6);
   if(!on)g.DrawLine(p,x-9,y-8,x+9,y+8);
  }
 }
 static int Kind(int i,Peripheral row){
  if(i<2)return i;
  string s=row.Name.ToLowerInvariant();
  if(row.Pad||s.Contains("gamepad")||s.Contains("геймпад")||s.Contains("xbox")||s.Contains("dualsense"))return 2;
  if(s.Contains("keyboard")||s.Contains("клавиат")||s.Contains("keychron"))return 3;
  if(s.Contains("mouse")||s.Contains("мыш"))return 1;
  if(s.Contains("head")||s.Contains("buds")||s.Contains("науш")||s.Contains("airpods"))return 0;
  return 4;
 }
 static readonly string[] symbols={
  "0011111100/0110000110/1100000011/1000000001/1110000111/1110000111/0110000110",
  "0110110/1110111/1110111/0000000/1111111/1111111/0111110",
  "001111111100/011111111110/111011110111/110001101011/111011111111/111100001111/111000000111",
  "1111111111111/1000000000001/1010101010101/1000000000001/1010111110101/1000000000001/1111111111111",
  "111111111100/100000000100/101111000111/101111000111/101111000111/100000000100/111111111100"
 };
 static readonly string[] digits={
  "6999996","2622227","E11788F","E11611E","999F111","F88E11E","688E996","F112244","6996996","6997116"
 };
 static Bitmap BadgeBitmap(int kind,int v,Color color){
  var b=new Bitmap(16,16);
  string[] art=symbols[kind].Split('/');
  for(int y=0;y<7;y++)for(int x=0;x<art[y].Length;x++)
   if(art[y][x]=='1')b.SetPixel((16-art[y].Length)/2+x,y,color);
  string s=v<0?"-":v.ToString();
  if(v>=0&&v<100)s+="%";
  for(int j=0;j<s.Length;j++){
   char ch=s[j];
   if(ch=='%'){
    int[] mask={25,26,2,4,8,11,19};
    for(int y=0;y<7;y++)for(int x=0;x<5;x++)
     if((mask[y]&(16>>x))!=0)b.SetPixel(1+(3-s.Length)*5/2+5*j+x,y+9,color);
    continue;
   }
   string bits=ch=='-'?"000F000":digits[ch-'0'];
   for(int y=0;y<7;y++)for(int x=0;x<4;x++)
    if((Convert.ToInt32(bits[y].ToString(),16)&(8>>x))!=0)
     b.SetPixel(1+(3-s.Length)*5/2+5*j+x,y+9,color);
  }
  return b;
 }
 [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
 static Icon BadgeIcon(int kind,int v,Color color){
  using(var b=BadgeBitmap(kind,v,color)){
   IntPtr h=b.GetHicon();
   try{using(var temp=Icon.FromHandle(h))return (Icon)temp.Clone();}
   finally{DestroyIcon(h);}
  }
 }
 void Drop(string id){
  var n=badges[id];var icon=n.Icon;n.Visible=false;n.Dispose();
  if(icon!=null)icon.Dispose();badges.Remove(id);
 }
 void UpdateBadges(){
  var unused=new HashSet<string>(badges.Keys);
  for(int i=0;i<rows.Count;i++){
   string id=KeyAt(i);var row=rows[i];
   if(hidden.Contains(id)||row.Status=="Поиск…")continue;
   unused.Remove(id);
   NotifyIcon n;
   if(!badges.TryGetValue(id,out n)){
    n=new NotifyIcon{ContextMenuStrip=ContextMenuStrip};
    n.MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left)Toggle();};
    badges.Add(id,n);
   }
   string text=L(row.Name)+" · "+(row.Percent<0?"":row.Percent+"% · ")+L(row.Status);
   n.Text=text.Length>63?text.Substring(0,62)+"…":text;
   var old=n.Icon;
   n.Icon=BadgeIcon(Kind(i,row),row.Percent,Tint(i,row.Percent));
   n.Visible=true;if(old!=null)old.Dispose();
  }
  foreach(string id in unused)Drop(id);
 }
}
