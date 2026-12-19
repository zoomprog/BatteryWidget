@echo off
cd /d "%~dp0"
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.Net.Http.dll /r:System.Web.Extensions.dll /target:winexe /optimize+ /win32icon:Pulse.ico /out:Pulse.exe Pulse.cs Devices.cs Peripheral.cs Tray.cs Badges.cs Update.cs
