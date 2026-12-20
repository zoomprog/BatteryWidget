#define Version "0.7.0-beta.9"
[Setup]
AppId=zoomka.BatteryWidget.Pulse
AppName=Pulse
AppPublisher=zoomka
AppPublisherURL=https://github.com/zoomprog/BatteryWidget
AppVersion={#Version}
AppVerName=Pulse {#Version}
VersionInfoVersion=0.7.0.9
VersionInfoCompany=zoomka
DefaultDirName={localappdata}\Pulse
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
SetupIconFile=..\assets\Pulse.ico
UninstallDisplayName=Pulse
UninstallDisplayIcon={app}\Pulse.exe
WizardStyle=modern
OutputDir=..\dist\release
OutputBaseFilename=PulseSetup
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
MinVersion=10.0

[Languages]
Name: "ru"; MessagesFile: "compiler:Languages\Russian.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
ru.StartPulse=Запускать Pulse при входе в Windows
en.StartPulse=Start Pulse when I sign in to Windows
ru.StartFailed=Не удалось изменить автозагрузку Pulse. Проверьте её через меню трея.
en.StartFailed=Could not change Pulse startup settings. Check the tray menu.

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked
Name: "startup"; Description: "{cm:StartPulse}"; Flags: unchecked

[Files]
Source: "..\dist\release\Pulse.exe"; DestDir: "{app}"
Source: "Pulse.installed"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{userprograms}\Pulse"; Filename: "{app}\Pulse.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\Pulse"; Filename: "{app}\Pulse.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\Pulse.exe"; Description: "{cm:LaunchProgram,Pulse}"; Flags: nowait postinstall skipifsilent
Filename: "{app}\Pulse.exe"; Flags: nowait skipifnotsilent; Check: RestartPulse

[UninstallRun]
Filename: "{app}\Pulse.exe"; Parameters: "--close-for-setup"; Flags: runhidden waituntilterminated skipifdoesntexist; RunOnceId: "ClosePulse"

[UninstallDelete]
Type: files; Name: "{app}\Pulse.startup"
Type: files; Name: "{app}\position.txt"
Type: files; Name: "{app}\Icons\Pulse-052.ico"
Type: dirifempty; Name: "{app}\Icons"
Type: dirifempty; Name: "{app}"

[Code]
var
  ExistingInstall, TasksReady: Boolean;

function AlreadyInstalled: Boolean;
begin
  Result := FileExists(ExpandConstant('{app}\Pulse.installed'));
end;

procedure CurPageChanged(Page: Integer);
begin
  if (Page <> wpSelectTasks) or TasksReady or WizardSilent then exit;
  TasksReady := True;
  if AlreadyInstalled and (FileExists(ExpandConstant('{app}\Pulse.startup')) or
     FileExists(ExpandConstant('{userstartup}\Pulse.lnk'))) then
    WizardSelectTasks('startup')
  else WizardSelectTasks('!startup');
end;

procedure CurStepChanged(Step: TSetupStep);
var
  Arg: String;
  Code: Integer;
begin
  if Step = ssInstall then ExistingInstall := AlreadyInstalled;
  if Step <> ssPostInstall then exit;
  Arg := '--startup-sync';
  if not (WizardSilent and ExistingInstall) then begin
    if WizardIsTaskSelected('startup') then Arg := '--startup-on'
    else if ExistingInstall then Arg := '--startup-off';
  end;
  if not Exec(ExpandConstant('{app}\Pulse.exe'), Arg, '', SW_HIDE, ewWaitUntilTerminated, Code)
     or (Code <> 0) then
    SuppressibleMsgBox(CustomMessage('StartFailed'), mbError, MB_OK, IDOK);
end;

function RestartPulse: Boolean;
begin
  Result := ExpandConstant('{param:RESTARTPULSE|0}') = '1';
end;

{ Also clean interrupted updates if the main EXE has already been removed. }
procedure ClearUpdateFiles;
var
  F: TFindRec;
  Token, Dir: String;
  I: Integer;
  Valid: Boolean;
begin
  Dir := AddBackslash(ExpandConstant('{app}'));
  if not FindFirst(Dir + 'Pulse*', F) then exit;
  try
    repeat
      if (F.Attributes and ($10 or $400)) = 0 then begin
        Token := '';
        if (Length(F.Name) = 47) and (Copy(F.Name, 1, 11) = 'PulseSetup-') and
           (Copy(F.Name, 44, 4) = '.exe') then
          Token := Copy(F.Name, 12, 32);
        if (Length(F.Name) = 46) and (Copy(F.Name, 1, 10) = 'Pulse.exe.') and
           ((Copy(F.Name, 43, 4) = '.bak') or (Copy(F.Name, 43, 4) = '.tmp')) then
          Token := Copy(F.Name, 11, 32);
        Valid := Length(Token) = 32;
        for I := 1 to Length(Token) do
          if Pos(Copy(Token,I,1), '0123456789abcdef') = 0 then Valid := False;
        if Valid then DeleteFile(Dir + F.Name);
      end;
    until not FindNext(F);
  finally
    FindClose(F);
  end;
end;

procedure CurUninstallStepChanged(Step: TUninstallStep);
var
  Shell, Link: Variant;
  Shortcut: String;
begin
  if Step <> usUninstall then exit;
  ClearUpdateFiles;
  Shortcut := ExpandConstant('{userstartup}\Pulse.lnk');
  if not FileExists(Shortcut) then exit;
  try
    Shell := CreateOleObject('WScript.Shell');
    Link := Shell.CreateShortcut(Shortcut);
    if (CompareText(Link.TargetPath, ExpandConstant('{app}\Pulse.exe')) = 0)
       and (Link.Description = 'Pulse · BatteryWidget') then begin
      if DeleteFile(Shortcut) then
        RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\StartupFolder', 'Pulse.lnk');
    end;
  except
    Log(GetExceptionMessage);
  end;
end;
