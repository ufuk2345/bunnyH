#define AppVersion "1.6.2"
[Setup]
AppId={{1F1F9296-338E-4E47-8B06-E736EF62B473}
AppName=bunnyH
AppVersion={#AppVersion}
AppVerName=bunnyH {#AppVersion}
DefaultDirName={localappdata}\Programs\bunnyH
DefaultGroupName=bunnyH
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=Release
OutputBaseFilename=bunnyH-Setup-{#AppVersion}-x64
Compression=lzma2/normal
SolidCompression=yes
WizardStyle=modern
SetupIconFile=Desktop\bunnyH.ico
UninstallDisplayIcon={app}\bunnyH.exe
Uninstallable=not VerifyFiles
VersionInfoVersion={#AppVersion}.0
VersionInfoDescription=bunnyH Kurulum
SetupLogging=yes
[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
[Tasks]
Name: "desktopicon"; Description: "Masaüstü kısayolu oluştur"; GroupDescription: "Kısayollar"
[Files]
Source: "Desktop\bunnyH.ico"; DestDir: "{app}"; DestName: "logo-{#AppVersion}.ico"; Flags: ignoreversion
Source: "build\app\*"; DestDir: "{app}"; Excludes: "*.pdb,*.png,check.txt,perf.txt"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{userprograms}\bunnyH"; Filename: "{app}\bunnyH.exe"; WorkingDir: "{app}"; IconFilename: "{app}\logo-{#AppVersion}.ico"; AppUserModelID: bunnyH.Desktop.v16; Check: not VerifyFiles
Name: "{userdesktop}\bunnyH"; Filename: "{app}\bunnyH.exe"; WorkingDir: "{app}"; IconFilename: "{app}\logo-{#AppVersion}.ico"; Tasks: desktopicon; AppUserModelID: bunnyH.Desktop.v16; Check: not VerifyFiles
Name: "{app}\TestShortcut"; Filename: "{app}\bunnyH.exe"; WorkingDir: "{app}"; IconFilename: "{app}\logo-{#AppVersion}.ico"; Check: VerifyFiles
[Run]
Filename: "{app}\bunnyH.exe"; Description: "bunnyH oyununu başlat"; WorkingDir: "{app}"; Flags: nowait postinstall skipifsilent
[Code]
function VerifyFiles: Boolean;
begin
  Result := ExpandConstant('{param:VERIFYFILES|0}') = '1';
end;
