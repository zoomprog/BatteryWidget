using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

partial class Pulse {
 const string ShortcutDescription="Pulse · BatteryWidget";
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
  string folder=Environment.GetFolderPath(Environment.SpecialFolder.Startup,Environment.SpecialFolderOption.DoNotVerify);
  string path=Path.Combine(folder,"Pulse.lnk");
  var item=new ToolStripMenuItem();
  bool add=false;
  menu.Opening+=(s,e)=>{
   add=!File.Exists(path);
   item.Text=add?L("Запускать при входе в Windows"):L("Убрать из автозагрузки Windows");
  };
  item.Click+=(s,e)=>{
   try{
    ChangeStartup(folder,Application.ExecutablePath,add);
    if(add)MessageBox.Show(this,L("Pulse добавлен в автозагрузку. Включать и отключать запуск можно в Диспетчере задач → Автозагрузка приложений."),"Pulse",MessageBoxButtons.OK,MessageBoxIcon.Information);
   }catch(Exception ex){
    MessageBox.Show(this,L("Не удалось изменить автозагрузку.\n")+ex.Message,"Pulse",MessageBoxButtons.OK,MessageBoxIcon.Warning);
   }
  };
  menu.Items.Insert(menu.Items.Count-2,item);
 }
}
