using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class Pulse {
 const string ShortcutDescription="Pulse · BatteryWidget";
 static void SetStartup(string folder,string exe,bool? requested,Func<bool> disabled=null){
  if(string.IsNullOrEmpty(folder))throw new IOException(L("Папка автозагрузки недоступна."));
  string dir=Path.GetDirectoryName(exe);
  string path=Path.Combine(folder,"Pulse.lnk");
  string marker=Path.Combine(dir,"Pulse.startup");
  bool installed=File.Exists(Path.Combine(dir,"Pulse.installed"));
  if(!requested.HasValue){
   if(!installed)return;
   // Adopt existing shortcuts from versions that had no preference file.
   if(File.Exists(path)){
    if(!File.Exists(marker)){
     ChangeStartup(folder,exe,true);
     File.WriteAllText(marker,"enabled");
    }
    return;
   }
   if(!File.Exists(marker)||File.ReadAllText(marker)!="enabled")return;
   // Never override Task Manager's disabled state.
   if((disabled??StartupDisabled)())return;
   requested=true;
  }
  ChangeStartup(folder,exe,requested.Value);
  if(installed){
   if(requested.Value)File.WriteAllText(marker,"enabled");
   else File.Delete(marker);
  }
 }
 static bool StartupDisabled(){
   var state=Microsoft.Win32.Registry.GetValue(
    @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\StartupFolder",
    "Pulse.lnk",null) as byte[];
   return state!=null&&state.Length>0&&(state[0]&1)!=0;
 }
 static string StartupFolder(){
  return Environment.GetFolderPath(Environment.SpecialFolder.Startup,Environment.SpecialFolderOption.DoNotVerify);
 }
 static void ChangeStartup(string folder,string exe,bool add){
  if(string.IsNullOrEmpty(folder))throw new IOException(L("Папка автозагрузки недоступна."));
  string path=Path.Combine(folder,"Pulse.lnk");
  if(add)Directory.CreateDirectory(folder);
  dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true));
  try{
   dynamic link=shell.CreateShortcut(path);
   try{
    if(File.Exists(path)){
     if((string)link.Description!=ShortcutDescription||
        !string.Equals((string)link.TargetPath,exe,StringComparison.OrdinalIgnoreCase))
      throw new IOException(L("В автозагрузке уже есть другой ярлык Pulse. Проверьте его в папке автозагрузки."));
     if(!add)File.Delete(path);
     return;
    }
    if(!add)return;
    link.TargetPath=exe;
    link.WorkingDirectory=Path.GetDirectoryName(exe);
    link.Description=ShortcutDescription;
    link.IconLocation=exe+",0";
    link.Save();
    if(!File.Exists(path))throw new IOException(L("Не удалось сохранить ярлык Pulse."));
   }finally{Marshal.FinalReleaseComObject(link);}
  }finally{Marshal.FinalReleaseComObject(shell);}
 }
 void SetupStartup(ContextMenuStrip menu){
  string folder=StartupFolder();
  string path=Path.Combine(folder,"Pulse.lnk");
  var item=new ToolStripMenuItem();
  bool add=false;
  menu.Opening+=(s,e)=>{
   add=!File.Exists(path);
   item.Text=add?L("Запускать при входе в Windows"):L("Убрать из автозагрузки Windows");
  };
  item.Click+=(s,e)=>{
   try{
    SetStartup(folder,Application.ExecutablePath,add);
    if(add)MessageBox.Show(this,L("Pulse добавлен в автозагрузку. Включать и отключать запуск можно в Диспетчере задач → Автозагрузка приложений."),"Pulse",MessageBoxButtons.OK,MessageBoxIcon.Information);
   }catch(Exception ex){
    MessageBox.Show(this,L("Не удалось изменить автозагрузку.\n")+ex.Message,"Pulse",MessageBoxButtons.OK,MessageBoxIcon.Warning);
   }
  };
  menu.Items.Insert(menu.Items.Count-2,item);
 }
}
