#define AppName "九月倒计时"
#define AppVersion "2.0.0"
#define AppExeName "九月倒计时.exe"
#define AppPublisher "九月"
#define AppUrl "https://github.com/wyft2/SeptemberCountdown"

[Setup]
AppId={{7F3D2A64-6C95-4E2B-9D71-5B8A6E2F4C10}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL={#AppUrl}
AppSupportURL={#AppUrl}
AppUpdatesURL={#AppUrl}/releases
DefaultDirName={localappdata}\Programs\SeptemberCountdown
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=E:\2\release
OutputBaseFilename=SeptemberCountdown_v2.0.0_Setup
SetupIconFile=E:\2\SeptemberCountdown\Assets\app.ico
UninstallDisplayIcon={app}\{#AppExeName}
UninstallDisplayName={#AppName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
SetupLogging=yes
CloseApplications=yes
RestartApplications=no
UsePreviousAppDir=yes
UsePreviousTasks=yes
VersionInfoVersion=2.0.0.0
VersionInfoCompany={#AppPublisher}
VersionInfoDescription={#AppName} 安装程序
VersionInfoProductName={#AppName}
VersionInfoProductVersion=2.0.0
AllowNoIcons=yes

[Languages]
Name: "chinesesimplified"; MessagesFile: "E:\2\installer\ChineseSimplified.isl"

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加任务："; Flags: checkedonce

[Files]
Source: "E:\2\SeptemberCountdown\dist\九月倒计时\{#AppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "E:\2\SeptemberCountdown\README.txt"; DestDir: "{app}"; DestName: "使用说明.txt"; Flags: ignoreversion
Source: "E:\2\SeptemberCountdown\dist\九月倒计时\version.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "E:\2\SeptemberCountdown\Assets\app.ico"; DestDir: "{app}"; DestName: "应用图标.ico"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"
Name: "{group}\使用说明"; Filename: "{app}\使用说明.txt"
Name: "{group}\卸载 {#AppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "启动 {#AppName}"; Flags: nowait postinstall skipifsilent
