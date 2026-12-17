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
SilentInstall=silent
DisableWelcomePage=yes
DisableFinishedPage=yes
SetupIconFile=..\src\Notchify\Assets\NotchX.ico
UninstallDisplayIcon={app}\{#AppExeName}
OutputDir=installer-out
OutputBaseFilename=NotchX-Setup
Compression=lzma2
SolidCompression=yes
CloseApplications=yes
RestartApplications=no

[Files]
Source: "..\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\NotchX"; Filename: "{app}\{#AppExeName}"

[Run]
Filename: "{app}\\{#AppExeName}"; Flags: nowait
