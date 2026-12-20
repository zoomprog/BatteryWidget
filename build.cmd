@echo off
setlocal
cd /d "%~dp0"
set "PULSE_OUTPUT=Pulse.exe"
set "PULSE_TARGET=/target:winexe"
set "PULSE_TESTS="
if /i "%~1"=="test" (
  if not exist "dist" mkdir "dist"
  set "PULSE_OUTPUT=dist\ProtocolTests.exe"
  set "PULSE_TARGET=/target:exe /main:ProtocolTests"
  set "PULSE_TESTS=tests\ProtocolTests.cs"
)
if /i "%~1"=="setup" (
  if not exist "dist\release" mkdir "dist\release"
  set "PULSE_OUTPUT=dist\release\Pulse.exe"
)
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /r:System.Runtime.dll /r:System.Runtime.InteropServices.WindowsRuntime.dll /r:System.Runtime.WindowsRuntime.dll /r:"%WINDIR%\System32\WinMetadata\Windows.Devices.winmd" /r:"%WINDIR%\System32\WinMetadata\Windows.Foundation.winmd" /r:"%WINDIR%\System32\WinMetadata\Windows.Storage.winmd" /r:"%WINDIR%\System32\WinMetadata\Windows.Gaming.winmd" /r:"%WINDIR%\System32\WinMetadata\Windows.System.winmd" /r:System.Net.Http.dll /r:System.Web.Extensions.dll %PULSE_TARGET% /optimize+ /win32icon:assets\Pulse.ico /out:"%PULSE_OUTPUT%" src\UI\Pulse.cs src\Devices\Devices.cs src\Devices\HidBattery.cs src\Devices\Vendors.cs src\Devices\HidPlus.cs src\Devices\Peripheral.cs src\Devices\Controllers.cs src\UI\Tray.cs src\UI\Badges.cs src\Services\Update.cs src\Devices\Bluetooth.cs src\Services\Startup.cs src\Services\Language.cs src\UI\PanelOptions.cs src\UI\Strip.cs %PULSE_TESTS%
if errorlevel 1 exit /b 1
if /i "%~1"=="test" (
  "%PULSE_OUTPUT%"
  if errorlevel 1 exit /b 1
)
if /i not "%~1"=="setup" exit /b 0
if not defined ISCC set "ISCC=ISCC.exe"
"%ISCC%" installer\Pulse.iss
