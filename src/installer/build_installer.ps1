$ErrorActionPreference = 'Stop'

$root = 'E:\2\work_v21\src'
$installer = Join-Path $root 'installer'
$assets = Join-Path $root 'Assets'
$buildDir = 'E:\2\build'
$releaseDir = 'E:\2\release'
New-Item -ItemType Directory -Path $buildDir -Force | Out-Null
New-Item -ItemType Directory -Path $releaseDir -Force | Out-Null

$iscc = 'C:\Program Files (x86)\Inno Setup 6\ISCC.exe'
$engine = Join-Path $buildDir 'SetupEngine.exe'
$iss = Join-Path $installer 'setup.iss'

& $iscc "/O$buildDir" '/FSetupEngine' $iss
if ($LASTEXITCODE -ne 0) {
    throw "Inno Setup failed with exit code $LASTEXITCODE"
}

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$fw = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
$wpf = Join-Path $fw 'WPF'
$out = Join-Path $releaseDir 'SeptemberCountdown_v2.5.5_Setup.exe'

$args = @(
    '/nologo',
    '/target:winexe',
    '/platform:anycpu',
    '/optimize+',
    '/debug-',
    '/codepage:65001',
    ('/win32icon:' + (Join-Path $assets 'app.ico')),
    ('/win32manifest:' + (Join-Path $root 'app.manifest')),
    ('/out:' + $out),
    ('/resource:' + $engine + ',SeptemberCountdown.SetupEngine.exe'),
    ('/resource:' + (Join-Path $assets 'app.ico') + ',SeptemberCountdown.Assets.app.ico'),
    ('/reference:' + (Join-Path $wpf 'PresentationFramework.dll')),
    ('/reference:' + (Join-Path $wpf 'PresentationCore.dll')),
    ('/reference:' + (Join-Path $wpf 'WindowsBase.dll')),
    ('/reference:' + (Join-Path $fw 'System.Xaml.dll')),
    ('/reference:' + (Join-Path $fw 'System.Core.dll')),
    (Join-Path $installer 'InstallerUI.cs'),
    (Join-Path $installer 'InstallerAssemblyInfo.cs')
)

& $csc $args
if ($LASTEXITCODE -ne 0) {
    throw "Installer compilation failed with exit code $LASTEXITCODE"
}

Write-Host "Built installer: $out"
Get-Item $out | Select-Object FullName, Length, LastWriteTime
