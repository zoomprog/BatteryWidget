#define Version "0.6.0-beta.1"
[Setup]
AppId=zoomka.BatteryWidget.Pulse
AppName=Pulse
AppPublisher=zoomka
AppPublisherURL=https://github.com/zoomprog/BatteryWidget
AppVersion={#Version}
AppVerName=Pulse {#Version}
VersionInfoVersion=0.6.0.1
VersionInfoCompany=zoomka
DefaultDirName={localappdata}\Pulse
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
SetupIconFile=Pulse.ico
UninstallDisplayName=Pulse
UninstallDisplayIcon={app}\Pulse.exe
WizardStyle=modern
OutputDir=dist\release
OutputBaseFilename=PulseSetup
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
MinVersion=10.0

[Languages]
Name: "ru"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked

[Files]
Source: "dist\release\Pulse.exe"; DestDir: "{app}"
Source: "installer\Pulse.installed"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{userprograms}\Pulse"; Filename: "{app}\Pulse.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\Pulse"; Filename: "{app}\Pulse.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\Pulse.exe"; Description: "{cm:LaunchProgram,Pulse}"; Flags: nowait postinstall skipifsilent
Filename: "{app}\Pulse.exe"; Flags: nowait skipifnotsilent; Check: RestartPulse

[UninstallRun]
Filename: "{app}\Pulse.exe"; Parameters: "--close-for-setup"; Flags: runhidden waituntilterminated skipifdoesntexist; RunOnceId: "ClosePulse"

[UninstallDelete]
Type: files; Name: "{app}\position.txt"
Type: files; Name: "{app}\Icons\Pulse-052.ico"
Type: dirifempty; Name: "{app}\Icons"

[Code]
function RestartPulse: Boolean;
begin
  Result := ExpandConstant('{param:RESTARTPULSE|0}') = '1';
end;

procedure CurUninstallStepChanged(Step: TUninstallStep);
var
  Shell, Link: Variant;
  Shortcut: String;
begin
  if Step <> usUninstall then exit;
  Shortcut := ExpandConstant('{userstartup}\Pulse.lnk');
  if not FileExists(Shortcut) then exit;
  try
    Shell := CreateOleObject('WScript.Shell');
    Link := Shell.CreateShortcut(Shortcut);
    if (CompareText(Link.TargetPath, ExpandConstant('{app}\Pulse.exe')) = 0)
       and (Link.Description = 'Pulse · BatteryWidget') then
      DeleteFile(Shortcut);
  except
    Log(GetExceptionMessage);
  end;
end;
