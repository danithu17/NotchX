#define AppName "NotchX"
#define AppVersion "0.4.0"
#define AppPublisher "danithu17"
#define AppExeName "NotchX.exe"

[Setup]
AppId={{7C2A1F09-4E44-4B72-A90A-6E1DA44F91C3}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={localappdata}\Programs\NotchX
DefaultGroupName=NotchX
DisableProgramGroupPage=yes
DisableDirPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64
WizardStyle=modern
SetupIconFile=..\src\Notchify\Assets\NotchX.ico
UninstallDisplayIcon={app}\{#AppExeName}
OutputDir=installer-out
OutputBaseFilename=NotchX-Setup
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "..\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\NotchX"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\NotchX"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "Launch NotchX"; Flags: postinstall nowait skipifsilent
