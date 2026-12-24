; Akıllı Klinik & Randevu / Reçete Asistanı - Inno Setup Kurulum Betiği

#define MyAppName "Akıllı Klinik Asistanı"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Akıllı Klinik"
#define MyAppExeName "AkilliKlinik.exe"

[Setup]
AppId={{8D4F6A2E-5C1B-4E9A-9F3D-2A7B1C8E4D60}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\AkilliKlinik
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
OutputDir=kurulum
OutputBaseFilename=AkilliKlinik_Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "Masaüstü kısayolu oluştur"; GroupDescription: "Ek kısayollar:"

[Files]
Source: "publish\*"; DestDir: "{app}"; Excludes: "appsettings.json"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{#MyAppName} uygulamasını başlat"; Flags: nowait postinstall skipifsilent

