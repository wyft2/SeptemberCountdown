#define AppName "九月倒计时"
#define AppVersion "2.6.6"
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
OutputBaseFilename=SeptemberCountdown_v2.6.6_Setup
SetupIconFile=E:\2\work_v21\src\Assets\app.ico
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
VersionInfoVersion=2.6.6.0
VersionInfoCompany={#AppPublisher}
VersionInfoDescription={#AppName} 安装程序
VersionInfoProductName={#AppName}
VersionInfoProductVersion=2.6.6
AllowNoIcons=yes

[Languages]
Name: "chinesesimplified"; MessagesFile: "E:\2\work_v21\src\installer\ChineseSimplified.isl"

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加任务："; Flags: checkedonce

[Files]
Source: "E:\2\work_v21\src\dist\九月倒计时\{#AppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "E:\2\work_v21\src\README.txt"; DestDir: "{app}"; DestName: "使用说明.txt"; Flags: ignoreversion
Source: "E:\2\work_v21\src\dist\九月倒计时\version.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "E:\2\work_v21\src\Assets\app.ico"; DestDir: "{app}"; DestName: "应用图标.ico"; Flags: ignoreversion
Source: "E:\2\work_v21\src\Assets\PinyonScript-Regular.ttf"; DestDir: "{localappdata}\Microsoft\Windows\Fonts"; DestName: "PinyonScript-Regular.ttf"; Flags: ignoreversion
Source: "E:\2\work_v21\src\dist\九月倒计时\RainyNightFuko\*"; DestDir: "{app}\RainyNightFuko"; Flags: ignoreversion recursesubdirs createallsubdirs skipifsourcedoesntexist

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"
Name: "{group}\使用说明"; Filename: "{app}\使用说明.txt"
Name: "{group}\卸载 {#AppName}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; WorkingDir: "{app}"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows NT\CurrentVersion\Fonts"; ValueType: string; ValueName: "Pinyon Script (TrueType)"; ValueData: "{localappdata}\Microsoft\Windows\Fonts\PinyonScript-Regular.ttf"; Flags: uninsdeletevalue

[Code]
const
  WM_FONTCHANGE = $001D;

function AddFontResourceEx(lpFilename: String; fl: Cardinal; pdv: Cardinal): Integer;
  external 'AddFontResourceExW@gdi32.dll stdcall';
function PostMessage(hWnd: Longint; msg: Longint; wParam: Longint; lParam: Longint): Boolean;
  external 'PostMessageW@user32.dll stdcall';

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    AddFontResourceEx(ExpandConstant('{localappdata}\Microsoft\Windows\Fonts\PinyonScript-Regular.ttf'), 0, 0);
    PostMessage(HWND_BROADCAST, WM_FONTCHANGE, 0, 0);
  end;
end;

[Run]
Filename: "{app}\{#AppExeName}"; Description: "启动 {#AppName}"; Flags: nowait postinstall skipifsilent
