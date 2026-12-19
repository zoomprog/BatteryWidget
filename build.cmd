@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.Runtime.dll /r:System.Runtime.InteropServices.WindowsRuntime.dll /r:System.Runtime.WindowsRuntime.dll /r:"%WINDIR%\System32\WinMetadata\Windows.Devices.winmd" /r:"%WINDIR%\System32\WinMetadata\Windows.Foundation.winmd" /r:"%WINDIR%\System32\WinMetadata\Windows.Storage.winmd" /r:System.Net.Http.dll /r:System.Web.Extensions.dll /target:winexe /optimize+ /win32icon:Pulse.ico /out:Pulse.exe Pulse.cs Devices.cs Peripheral.cs Tray.cs Badges.cs Update.cs Bluetooth.cs Startup.cs
