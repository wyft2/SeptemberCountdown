$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $root

$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$fw = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
$wpf = Join-Path $fw 'WPF'

$references = @(
    (Join-Path $wpf 'PresentationFramework.dll'),
    (Join-Path $wpf 'PresentationCore.dll'),
    (Join-Path $wpf 'WindowsBase.dll'),
    (Join-Path $fw 'System.Xaml.dll'),
    (Join-Path $fw 'System.Core.dll'),
    (Join-Path $fw 'System.Web.Extensions.dll'),
    (Join-Path $fw 'System.Windows.Forms.dll'),
    (Join-Path $fw 'System.Drawing.dll')
)

$outDir = Join-Path $root 'dist\九月倒计时'
New-Item -ItemType Directory -Path $outDir -Force | Out-Null
$exe = Join-Path $outDir '九月倒计时.exe'

$cscArgs = @(
    '/nologo',
    '/target:winexe',
    '/platform:anycpu',
    '/optimize+',
    '/debug-',
    '/codepage:65001',
    ('/win32icon:' + (Join-Path $root 'Assets\app.ico')),
    ('/win32manifest:' + (Join-Path $root 'app.manifest')),
    ('/out:' + $exe),
    ('/resource:' + (Join-Path $root 'Ui.xaml') + ',SeptemberCountdown.Ui.xaml'),
    ('/resource:' + (Join-Path $root 'Assets\noise.png') + ',SeptemberCountdown.Assets.noise.png'),
    ('/resource:' + (Join-Path $root 'Assets\app.ico') + ',SeptemberCountdown.Assets.app.ico'),
    ('/resource:' + (Join-Path $root 'Assets\PinyonScript-Regular.ttf') + ',SeptemberCountdown.Assets.PinyonScript-Regular.ttf'),
    ('/resource:' + (Join-Path $root 'Assets\Rogue\hero_ronin.png') + ',SeptemberCountdown.Assets.Rogue.hero_ronin.png'),
    ('/resource:' + (Join-Path $root 'Assets\Rogue\hero_ranger.png') + ',SeptemberCountdown.Assets.Rogue.hero_ranger.png'),
    ('/resource:' + (Join-Path $root 'Assets\Rogue\hero_netrunner.png') + ',SeptemberCountdown.Assets.Rogue.hero_netrunner.png'),
    ('/resource:' + (Join-Path $root 'Assets\Rogue\enemy_drone.png') + ',SeptemberCountdown.Assets.Rogue.enemy_drone.png'),
    ('/resource:' + (Join-Path $root 'Assets\Rogue\enemy_brute.png') + ',SeptemberCountdown.Assets.Rogue.enemy_brute.png'),
    ('/resource:' + (Join-Path $root 'Assets\Rogue\enemy_stalker.png') + ',SeptemberCountdown.Assets.Rogue.enemy_stalker.png'),
    ('/resource:' + (Join-Path $root 'Assets\Rogue\enemy_boss.png') + ',SeptemberCountdown.Assets.Rogue.enemy_boss.png'),
    ('/resource:' + (Join-Path $root 'Assets\Rogue\item_weapon.png') + ',SeptemberCountdown.Assets.Rogue.item_weapon.png'),
    ('/resource:' + (Join-Path $root 'Assets\Rogue\item_armor.png') + ',SeptemberCountdown.Assets.Rogue.item_armor.png'),
    ('/resource:' + (Join-Path $root 'Assets\Rogue\item_relic.png') + ',SeptemberCountdown.Assets.Rogue.item_relic.png')
)
foreach ($reference in $references) {
    $cscArgs += '/reference:' + $reference
}
$sources = @(
    (Join-Path $root 'Program.cs'),
    (Join-Path $root 'FontInstaller.cs'),
    (Join-Path $root 'MainWindow.cs'),
    (Join-Path $root 'AppSettings.cs'),
    (Join-Path $root 'UpdateService.cs'),
    (Join-Path $root 'Starfield.cs'),
    (Join-Path $root 'SettingsBackdrop.cs'),
    (Join-Path $root 'StardustLayer.cs'),
    (Join-Path $root 'CyberBackdrop.cs'),
    (Join-Path $root 'CyberWindow.cs'),
    (Join-Path $root 'RogueGameData.cs'),
    (Join-Path $root 'RogueArena.cs'),
    (Join-Path $root 'RogueGameWindow.cs'),
    (Join-Path $root 'RogueSprites.cs'),

    (Join-Path $root 'StartupLogo.cs'),
    (Join-Path $root 'GalaxyRing.cs'),
    (Join-Path $root 'StarWindow.cs'),
    (Join-Path $root 'SettingsWindow.cs'),
    (Join-Path $root 'UpdateDialog.cs'),
    (Join-Path $root 'StartupRegistration.cs'),
    (Join-Path $root 'NativeMethods.cs'),
    (Join-Path $root 'AssemblyInfo.cs')
)
$cscArgs += $sources

& $csc $cscArgs
if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE"
}

Copy-Item (Join-Path $root 'README.txt') $outDir -ErrorAction SilentlyContinue
Copy-Item (Join-Path $root 'version.json') $outDir -ErrorAction SilentlyContinue
Write-Host "Built: $exe"
Get-Item $exe | Select-Object FullName, Length, LastWriteTime
