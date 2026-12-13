[Setup]
AppId=Keyshift.Windows
AppName=Keyshift
AppVersion=2.0.0
AppPublisher=matt0day
AppPublisherURL=https://github.com/matt0day/Keyshift
AppSupportURL=https://github.com/matt0day/Keyshift/issues
AppUpdatesURL=https://github.com/matt0day/Keyshift/releases
DefaultDirName={localappdata}\Keyshift
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
MinVersion=10.0
OutputDir=bin
OutputBaseFilename=Keyshift-Setup
SetupIconFile=assets\Keyshift.ico
UninstallDisplayIcon={app}\Keyshift.exe
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
AppMutex=Local\Keyshift.PT.US
CloseApplications=no
[Files]
Source: "bin\Keyshift.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion
[Icons]
Name: "{autoprograms}\Keyshift"; Filename: "{app}\Keyshift.exe"
[Run]
Filename: "{app}\Keyshift.exe"; Description: "Open Keyshift"; Flags: postinstall nowait skipifsilent
[Code]
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Value: String;
  Key: String;
begin
  if CurUninstallStep = usUninstall then begin
    Key := 'Software\Microsoft\Windows\CurrentVersion\Run';
    if RegQueryStringValue(HKCU, Key, 'Keyshift', Value) then
      if CompareText(Value, '"' + ExpandConstant('{app}\Keyshift.exe') + '" --tray') = 0 then
        RegDeleteValue(HKCU, Key, 'Keyshift');
  end;
end;
