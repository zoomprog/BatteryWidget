using System.Collections.Generic;
using System.Windows.Forms;

partial class Pulse {
 // Translate only at display time. Device keys and battery logic use the original values.
 static bool english;
 static readonly Dictionary<string,string> translations=new Dictionary<string,string>{
  {"Мини-панель","Mini panel"},{"Настройки мини-панели…","Mini panel settings…"},
  {"Свернуть в трей","Minimize to tray"},{"Открыть Pulse","Open Pulse"},
  {"Обновить заряд","Refresh battery levels"},{"Поверх окон","Always on top"},{"Закрыть","Close"},
  {"Проверять обновления раз в час","Check for updates hourly"},{"Проверить обновления Pulse…","Check for Pulse updates…"},
  {"Запускать при входе в Windows","Start at sign-in"},{"Убрать из автозагрузки Windows","Remove from Windows startup"},
  {"Проверить обновления Pulse · ","Check for Pulse updates · "},{"Показать в трее","Show in tray"},{"Скрыть из трея","Hide from tray"},
  {"Скрыть мини-панель","Hide mini panel"},{"Показать мини-панель","Show mini panel"},
  {"Сверху слева","Top left"},{"Сверху справа","Top right"},{"Снизу слева","Bottom left"},{"Снизу справа","Bottom right"},
  {"Фон","Background"},{"Цифры","Numbers"},{"Иконки","Icons"},{"Цвет","Color"},{"Цвета","Colors"},{"Прозрачность","Transparency"},
  {"Положение","Position"},{"Сбросить","Reset"},{"Готово","Done"},{"Отмена","Cancel"},{"Применить","Apply"},
  {"Pulse · Мини-панель","Pulse · Mini panel"},{"Pulse · Цвет","Pulse · Color"},
  {"Поиск…","Searching…"},{"Нет связи","Disconnected"},{"Заряжается","Charging"},{"Критический","Critical"},
  {"Нет данных","No data"},{"Bluetooth · нет данных","Bluetooth · no data"},{"Заряд недоступен","Battery unavailable"},
  {"Разряжен","Empty"},{"Низкий","Low"},{"Средний","Medium"},{"Полный","Full"},{"Устройство","Device"},
  {"критический заряд","critical battery"},{"Pulse · Низкий заряд","Pulse · Low battery"},{"\nЕщё устройств: ","\nMore devices: "},
  {"Обновить","Update"},{"Проверка","Checking"},{"Загрузка","Loading"},
  {"Доступна новая версия Pulse","Pulse update available"},{" · Нажмите, чтобы проверить и установить обновление."," · Click to review and install the update."},
  {"Установлена актуальная версия Pulse ","You have the latest version of Pulse "},{"Обновление Pulse","Update Pulse"},
  {"\n\nСкачать ","\n\nDownload "},{" с GitHub и обновить виджет? Настройки сохранятся."," from GitHub and update Pulse? Your settings will be kept."},
  {"Не удалось обновить Pulse.\n","Could not update Pulse.\n"},{"\n\nПроверьте интернет и права записи в папку приложения.","\n\nCheck your connection and write access to the application folder."},
  {"Неизвестный формат версии.","Unknown version format."},{"В релизе нет проверяемой сборки Pulse.","No verifiable Pulse build in this release."},
  {"Контрольная сумма файла не совпала.","File checksum mismatch."},{"Новая версия не запустилась.","The new version failed to start."},
  {"Не удалось запустить установщик.","Could not start the installer."},
  {"Папка автозагрузки недоступна.","The Startup folder is unavailable."},
  {"В автозагрузке уже есть другой ярлык Pulse. Проверьте его в папке автозагрузки.","Another Pulse shortcut already exists. Check your Startup folder."},
  {"Не удалось сохранить ярлык Pulse.","Could not save the Pulse shortcut."},
  {"Не удалось изменить автозагрузку.\n","Could not change startup settings.\n"},
  {"Pulse добавлен в автозагрузку. Включать и отключать запуск можно в Диспетчере задач → Автозагрузка приложений.","Pulse will start at sign-in. You can change this in Task Manager → Startup apps."}
 };
 static string L(string value){
  if(!english||string.IsNullOrEmpty(value))return value;
  string result;
  if(translations.TryGetValue(value,out result))return result;
  if(value.StartsWith("Геймпад "))return "Gamepad "+value.Substring(8);
  if(value.StartsWith("Уровень ")&&value.EndsWith(" из 5"))return value.Replace("Уровень ","Level ").Replace(" из "," of ");
  return value;
 }
 void SetEnglish(bool value){
  english=value;
  Save();hint.RemoveAll();Sync();Invalidate();
  var options=preferences as PanelOptions;
  if(options!=null&&!options.IsDisposed)options.RefreshLanguage();
 }
 void SetupLanguage(ContextMenuStrip menu){
  var captions=new Dictionary<ToolStripItem,string>();
  foreach(ToolStripItem item in menu.Items)
   if(!string.IsNullOrEmpty(item.Text)&&translations.ContainsKey(item.Text))captions[item]=item.Text;
  var language=new ToolStripMenuItem("Язык / Language");
  var ru=new ToolStripMenuItem("Русский",null,(s,e)=>SetEnglish(false));
  var en=new ToolStripMenuItem("English",null,(s,e)=>SetEnglish(true));
  language.DropDownItems.AddRange(new ToolStripItem[]{ru,en});
  menu.Items.Insert(3,language);
  menu.Opening+=(s,e)=>{
   foreach(var entry in captions)entry.Key.Text=L(entry.Value);
   ru.Checked=!english;en.Checked=english;
  };
 }
}
