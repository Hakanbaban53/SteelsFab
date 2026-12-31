#ifndef PayloadDir
  #error Pass the self-contained publish directory with /DPayloadDir.
#endif
#ifndef PackageArch
  #define PackageArch "win-x64"
#endif

#define DesktopExe "SteelsFab.exe"
#define SimulatorExe "Simulator\SteelsFabSimulator.exe"
#define AppExe PayloadDir + "\" + DesktopExe
#define ProductName GetStringFileInfo(AppExe, "ProductName")
#define ProductVersion GetStringFileInfo(AppExe, "ProductVersion")
#define ProductPublisher GetStringFileInfo(AppExe, "CompanyName")
#define AppCapabilities "Software\SteelsFab\Desktop\Capabilities"
#define DxfProgId "SteelsFab.Desktop.DXF"
#define CcaProgId "SteelsFab.Desktop.CCA"
#define NestProgId "SteelsFab.Desktop.NEST"
#define EssiProgId "SteelsFab.Desktop.ESSI"

[Setup]
AppId={{F08E0EBD-E476-41F6-83A8-4C4D0E6134FE}
AppName={#ProductName}
AppVersion={#ProductVersion}
AppPublisher={#ProductPublisher}
DefaultDirName={localappdata}\Programs\SteelsFab
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
DisableProgramGroupPage=yes
ChangesAssociations=yes
UninstallDisplayIcon={app}\{#DesktopExe}
SetupIconFile=..\Assets\Icons\Product\app.ico
VersionInfoVersion={#GetFileVersion(AppExe)}
VersionInfoProductName={#ProductName}
VersionInfoProductTextVersion={#ProductVersion}
VersionInfoCompany={#ProductPublisher}
OutputBaseFilename=SteelsFab-Setup-{#ProductVersion}-{#PackageArch}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#PayloadDir}\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Registry]
Root: HKCU; Subkey: "Software\RegisteredApplications"; ValueType: string; ValueName: "SteelsFab.Desktop"; ValueData: "{#AppCapabilities}"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "{#AppCapabilities}"; ValueType: string; ValueName: "ApplicationName"; ValueData: "{#ProductName}"; Flags: uninsdeletekey
Root: HKCU; Subkey: "{#AppCapabilities}"; ValueType: string; ValueName: "ApplicationDescription"; ValueData: "{cm:FileAssociationDescription}"
Root: HKCU; Subkey: "{#AppCapabilities}\FileAssociations"; ValueType: string; ValueName: ".dxf"; ValueData: "{#DxfProgId}"
Root: HKCU; Subkey: "{#AppCapabilities}\FileAssociations"; ValueType: string; ValueName: ".cca"; ValueData: "{#CcaProgId}"
Root: HKCU; Subkey: "{#AppCapabilities}\FileAssociations"; ValueType: string; ValueName: ".nest"; ValueData: "{#NestProgId}"
Root: HKCU; Subkey: "{#AppCapabilities}\FileAssociations"; ValueType: string; ValueName: ".mpg"; ValueData: "{#EssiProgId}"
Root: HKCU; Subkey: "{#AppCapabilities}\FileAssociations"; ValueType: string; ValueName: ".essi"; ValueData: "{#EssiProgId}"

Root: HKCU; Subkey: "Software\Classes\.dxf\OpenWithProgids"; ValueType: string; ValueName: "{#DxfProgId}"; ValueData: ""; Flags: uninsdeletevalue uninsdeletekeyifempty
Root: HKCU; Subkey: "Software\Classes\.cca\OpenWithProgids"; ValueType: string; ValueName: "{#CcaProgId}"; ValueData: ""; Flags: uninsdeletevalue uninsdeletekeyifempty
Root: HKCU; Subkey: "Software\Classes\.nest\OpenWithProgids"; ValueType: string; ValueName: "{#NestProgId}"; ValueData: ""; Flags: uninsdeletevalue uninsdeletekeyifempty
Root: HKCU; Subkey: "Software\Classes\.mpg\OpenWithProgids"; ValueType: string; ValueName: "{#EssiProgId}"; ValueData: ""; Flags: uninsdeletevalue uninsdeletekeyifempty
Root: HKCU; Subkey: "Software\Classes\.essi\OpenWithProgids"; ValueType: string; ValueName: "{#EssiProgId}"; ValueData: ""; Flags: uninsdeletevalue uninsdeletekeyifempty

Root: HKCU; Subkey: "Software\Classes\{#DxfProgId}"; ValueType: string; ValueData: "{#ProductName} DXF"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\{#DxfProgId}\DefaultIcon"; ValueType: string; ValueData: """{app}\{#DesktopExe}"",0"
Root: HKCU; Subkey: "Software\Classes\{#DxfProgId}\shell\open\command"; ValueType: string; ValueData: """{app}\{#DesktopExe}"" ""%1"""
Root: HKCU; Subkey: "Software\Classes\{#CcaProgId}"; ValueType: string; ValueData: "{#ProductName} CCA"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\{#CcaProgId}\DefaultIcon"; ValueType: string; ValueData: """{app}\{#DesktopExe}"",0"
Root: HKCU; Subkey: "Software\Classes\{#CcaProgId}\shell\open\command"; ValueType: string; ValueData: """{app}\{#DesktopExe}"" ""%1"""
Root: HKCU; Subkey: "Software\Classes\{#NestProgId}"; ValueType: string; ValueData: "{#ProductName} NEST"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\{#NestProgId}\DefaultIcon"; ValueType: string; ValueData: """{app}\Images\nest-document.ico"",0"
Root: HKCU; Subkey: "Software\Classes\{#NestProgId}\shell\open\command"; ValueType: string; ValueData: """{app}\{#DesktopExe}"" ""%1"""
Root: HKCU; Subkey: "Software\Classes\{#EssiProgId}"; ValueType: string; ValueData: "{#ProductName} ESSI"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\{#EssiProgId}\DefaultIcon"; ValueType: string; ValueData: """{app}\{#DesktopExe}"",0"
Root: HKCU; Subkey: "Software\Classes\{#EssiProgId}\shell\open\command"; ValueType: string; ValueData: """{app}\{#SimulatorExe}"" ""%1"""

[Icons]
Name: "{userprograms}\SteelsFab\{#ProductName}"; Filename: "{app}\{#DesktopExe}"; WorkingDir: "{app}"
Name: "{userprograms}\SteelsFab\{#ProductName} Simulator"; Filename: "{app}\{#SimulatorExe}"; WorkingDir: "{app}\Simulator"; IconFilename: "{app}\{#DesktopExe}"
Name: "{userdesktop}\SteelsFab"; Filename: "{app}\{#DesktopExe}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#DesktopExe}"; WorkingDir: "{app}"; Description: "{cm:LaunchProgram,{#ProductName}}"; Flags: nowait postinstall skipifsilent
Filename: "{app}\{#DesktopExe}"; WorkingDir: "{app}"; Flags: nowait skipifnotsilent; Check: RelaunchRequested

[Code]
// The application passes /RELAUNCH=1 when it updates itself; other silent installations do not open it.
function RelaunchRequested: Boolean;
begin
  Result := ExpandConstant('{param:RELAUNCH|0}') = '1';
end;

[CustomMessages]
english.FileAssociationDescription=Opens CAD drawings and CAM nesting files and simulates ESSI cutting programs.
turkish.FileAssociationDescription=CAD çizimlerini ve CAM yerleşimlerini açar, ESSI kesim programlarını simüle eder.
