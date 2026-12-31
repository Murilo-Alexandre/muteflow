# The installer from end to end: clean, over an older version, updating, refusing, going back and leaving.
# ONLY FOR A DISPOSABLE WINDOWS (GitHub Actions, a virtual machine): it installs and removes Vitra and Windhawk.
# Each in a Windows of its own: -Which clean, -Which over, and over other versions of Windhawk, -Which old and -Which beta. The mods must be built. Packages are made here with a key of its own, never with the real one.
param([switch]$Disposable, [ValidateSet('clean', 'over', 'old', 'beta')][string]$Which = 'clean')
$ErrorActionPreference = 'Stop'
if (-not $Disposable -or -not ($env:CI -or (Get-CimInstance Win32_ComputerSystem).Model -match 'Virtual')) { throw 'Only in a disposable Windows, with -Disposable.' }
$repo = Split-Path $PSScriptRoot; $t = "$repo\build\setup-test"; New-Item -ItemType Directory -Force $t | Out-Null
$root = "$env:ProgramFiles\Vitra"; $wh = 'HKLM:\SOFTWARE\Windhawk\Engine\Mods'; $ids = 'dock', 'island', 'animations', 'glass', 'start', 'center', 'capture' | ForEach-Object { "local@vitra-$_" }
$run = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'; $files = "$env:ProgramData\Windhawk\Engine\Mods"
$script:bad = 0
function Check($what, $ok) { if ($ok) { "  ok    $what" } else { $script:bad++; "  FAIL  $what"; Logs } }
function Part($name) { "`n== $name  ($((Get-Date).ToString('HH:mm:ss')))" }
function Val($path, $name) { (Get-ItemProperty $path -ErrorAction SilentlyContinue).$name }
function Setup([string]$exe, [string[]]$with) { $p = Start-Process $exe $with -PassThru; if (-not $p.WaitForExit(600000)) { throw 'The installer took too long' }; $p.ExitCode }
function App([string[]]$with) { $p = Start-Process powershell.exe (@('-NoProfile', '-STA', '-ExecutionPolicy', 'Bypass', '-File', "`"$root\Vitra.ps1`"") + $with) -PassThru -WindowStyle Hidden; if (-not $p.WaitForExit(600000)) { throw 'Too long' }; $p.ExitCode }
function Version { Val 'HKLM:\SOFTWARE\Vitra' 'Version' }
function Dll($id) { Val "$wh\$id" 'LibraryFileName' }
function Logs { foreach ($f in "$root\data\setup.log", "$env:LOCALAPPDATA\MuteFlow\MuteFlow.log") { if (Test-Path $f) { "--- $f"; Get-Content $f -Tail 25 } } }
function Feed($v) { New-Item 'HKLM:\SOFTWARE\Vitra' -Force:$false -ErrorAction SilentlyContinue | Out-Null; Set-ItemProperty 'HKLM:\SOFTWARE\Vitra' TestFeed "file:///$($v.Replace('\', '/'))/" }
function Whole($v) {
    Check "version $v in use" ((Version) -eq $v -and (Get-Content "$root\current.txt") -like "$v-*" -and @(Get-ChildItem "$root\versions").Count -le 2) # (the one from before stays until the next)
    Check 'every mod is in Windhawk, with their files' (-not ($ids | Where-Object { -not (Dll $_) -or -not (Test-Path "$files\64\$(Dll $_)") }))
    Check 'nothing left half done' (-not (Test-Path "$root\data\journal.json") -and -not (Test-Path "$root\data\work"))
}
function Working($name) {
    # Listed in Windhawk isn't enough: in Explorer, and on the screen.
    for ($i = 0; $i -lt 60; $i++) {
        $have = @(Get-Process explorer -ErrorAction SilentlyContinue | ForEach-Object { $_.Modules } | ForEach-Object ModuleName | Sort-Object -Unique)
        $lack = @($ids | Where-Object { $id = $_; $id -notmatch '-(start|center|capture)$' -and (Val "$wh\$id" 'Disabled') -eq 0 -and -not ($have -like "$id*") })
        if (-not $lack -and [Screen]::Islands() -gt 0) { break }; Start-Sleep 1
    }
    Check "the mods that are on are in Explorer $lack" (-not $lack -and $have -like 'windhawk.dll')
    Check 'they need nothing that a clean Windows lacks' (-not (Get-ChildItem $files -Recurse -Filter *.whl -ErrorAction SilentlyContinue) -or $Which -ne 'clean')
    Check 'the island is on the screen' ([Screen]::Islands() -gt 0)
    if ($name) { [Screen]::Shot("$t\shots\$Which-$name") }
}
Add-Type -ReferencedAssemblies System.Drawing, System.Windows.Forms @'
using System; using System.Drawing; using System.IO; using System.Text; using System.Threading; using System.Runtime.InteropServices; using System.Windows.Forms;
public static class Screen {
  delegate bool E(IntPtr h, IntPtr l); [StructLayout(LayoutKind.Sequential)] struct R { public int L, T, Rr, B; }
  [DllImport("user32.dll")] static extern bool EnumWindows(E e, IntPtr l); [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h); [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out R r);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n); [DllImport("user32.dll")] static extern void keybd_event(byte k, byte s, uint f, IntPtr e);
  [DllImport("user32.dll")] static extern void mouse_event(uint f, int x, int y, uint d, IntPtr e);
  public static int Islands() { int n = 0; EnumWindows((h, l) => { var s = new StringBuilder(99); GetClassName(h, s, 99); R r; if (s.ToString() == "VitraIslandIsland" && IsWindowVisible(h) && GetWindowRect(h, out r) && r.Rr > r.L) n++; return true; }, IntPtr.Zero); return n; }
  static void Save(string f) { var b = SystemInformation.VirtualScreen; using (var i = new Bitmap(b.Width, b.Height)) { using (var g = Graphics.FromImage(i)) g.CopyFromScreen(b.Location, Point.Empty, b.Size); i.Save(f); } }
  // The desktop alone; then with the mouse on the island, and on the dock.
  public static void Shot(string name) {
    Directory.CreateDirectory(Path.GetDirectoryName(name)); foreach (var up in new uint[] { 0, 2 }) { keybd_event(0x5B, 0, up, IntPtr.Zero); keybd_event(0x4D, 0, up, IntPtr.Zero); }
    Thread.Sleep(2500); Save(name + "-1.png");
    for (int y = 3000; y >= 0; y -= 300) { mouse_event(0x8001, 32768, y, 0, IntPtr.Zero); Thread.Sleep(40); } Thread.Sleep(1500); Save(name + "-2-island.png");
    foreach (int y in new[] { 60000, 62000, 64000, 65535, 65535, 64500, 64000 }) { mouse_event(0x8001, 32000, y, 0, IntPtr.Zero); Thread.Sleep(y == 65535 ? 500 : 40); } Thread.Sleep(900); Save(name + "-3-dock.png");
  }
}
'@
trap { "`nSTOPPED: $_"; $_.ScriptStackTrace; Logs; exit 1 }

Part 'Packages'
& "$PSScriptRoot\new-key.ps1" -Private "$t\private.xml" -Public "$t\public.xml"
$env:VITRA_SIGNING_KEY = [IO.File]::ReadAllText("$t\private.xml")
foreach ($v in @(if ($Which -ne 'over') { '9.0.0' } else { '9.0.0', '9.0.1', '9.0.2', '9.0.3' })) { & "$PSScriptRoot\package.ps1" -Test -PublicKey "$t\public.xml" -Version $v -Out "$t\$v" -Broken:($v -eq '9.0.2') | Select-Object -Last 5 }

if ($Which -in 'old', 'beta') {
Part "Over another Windhawk: $Which"
$tag = @{ old = 'v1.6.1'; beta = '2.0.0-beta.1' }[$Which]
Invoke-WebRequest "https://github.com/ramensoftware/windhawk/releases/download/$tag/windhawk_setup.exe" -OutFile "$t\windhawk_setup.exe" -UseBasicParsing
Start-Process "$t\windhawk_setup.exe" '/S', '/STANDARD' -Wait; Start-Sleep 5
"  info  Windhawk $((Get-Item "$env:ProgramFiles\Windhawk\windhawk.exe").VersionInfo.FileVersion)"
Check 'the installer ends well' ((Setup "$t\9.0.0\Vitra-Setup.exe" '/S') -eq 0)
"  info  then $((Get-Item "$env:ProgramFiles\Windhawk\windhawk.exe").VersionInfo.FileVersion)"
Whole '9.0.0'; Working 'installed'
Check 'the uninstaller ends well' ((App '--uninstall', '--quiet') -eq 0)
}
elseif ($Which -eq 'clean') {
Part 'A clean Windows, without Windhawk'
Check 'Windhawk is not here' (-not (Test-Path "$env:ProgramFiles\Windhawk\windhawk.exe"))
# Windows' own options that the look needs, as they are before it. (Another way than the look's, for some of them: it has to change them.)
$adv = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced'; $colors = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize'
Set-ItemProperty $adv TaskbarGlomLevel 2 -Type DWord; Set-ItemProperty $colors EnableTransparency 0 -Type DWord
$native = @(@($adv, 'ShowTaskViewButton', 0), @('HKCU:\Software\Microsoft\Windows\CurrentVersion\Search', 'SearchboxTaskbarMode', 1), @($adv, 'MMTaskbarEnabled', 1), @($adv, 'TaskbarGlomLevel', 0), @($colors, 'AppsUseLightTheme', 0), @($colors, 'SystemUsesLightTheme', 0), @($colors, 'EnableTransparency', 1))
$first = $native | ForEach-Object { "$($_[1])=$(Val $_[0] $_[1])" }; $guarded = "$(Val $adv 'TaskbarDa')"
Check 'the installer ends well' ((Setup "$t\9.0.0\Vitra-Setup.exe" '/S') -eq 0)
Whole '9.0.0'
Check 'Windhawk was installed and is running' ((Get-Service Windhawk).Status -eq 'Running')
Check 'every mod is on' (-not ($ids | Where-Object { (Val "$wh\$_" 'Disabled') -ne 0 }))
Check 'starts with Windows' ((Val $run 'Vitra') -like "*$root\Vitra.vbs*--startup")
Check 'in the Start menu and in the list of apps' ((Test-Path "$env:ProgramData\Microsoft\Windows\Start Menu\Programs\Vitra.lnk") -and (Val 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Vitra' 'DisplayVersion') -eq '9.0.0')
Check 'the two tasks are there' (@(Get-ScheduledTask -TaskPath '\Vitra\').Count -eq 2)
$acl = (Get-Acl $root).Access | Where-Object { $_.IdentityReference -match 'Users$|Usu.rios$' -and $_.FileSystemRights -match 'Write|Modify|FullControl' }
Check 'only an administrator writes in its folder' (-not $acl)
Start-Sleep 5
Check 'the app is open' ([bool](Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" | Where-Object { $_.CommandLine -like '*\Vitra\Vitra.ps1*' }))
Working 'installed'
# What is in use: what the app keeps for the person or, without it, the module's own.
function Used($m, $n) { $v = Val "HKCU:\Software\Vitra\$m" $n; if ($null -eq $v) { $v = Val "$wh\local@vitra-$($m.ToLower())\Settings" $n }; "$v" }
$look = @(@('Dock', 'behavior.hiding', 'auto'), @('Dock', 'monitors.show', 'all'), @('Dock', 'line.length', '30'), @('Dock', 'elements.search', 'icon'), @('Dock', 'elements.clock', '1'), @('Start', 'menu.theme', 'LiquidGlass'), @('Center', 'panels.theme', 'FrostyGlass'), @('Cursors', 'cursors.family', 'ink-pebble')) | Where-Object { (Used $_[0] $_[1]) -ne $_[2] } | ForEach-Object { "$($_[0])/$($_[1])=$(Used $_[0] $_[1])" }
Check "who installs for the first time has the whole Vitra Default $look" (-not $look)
$odd = $native | Where-Object { (Val $_[0] $_[1]) -ne $_[2] } | ForEach-Object { "$($_[1])=$(Val $_[0] $_[1])" }; Check "and Windows' own options are as it needs $odd" (-not $odd)
Check 'what Windows keeps for itself was not touched' ("$(Val $adv 'TaskbarDa')" -eq $guarded)
# Changed by the person later, in Windows: it stays, also when the app starts again.
Set-ItemProperty $adv ShowTaskViewButton 1 -Type DWord; Start-Sleep 5; Check 'turned on in Windows, Vitra follows' ((Used 'Dock' 'elements.taskView') -eq 'show')
Stop-Process -Name explorer -Force; Start-Sleep 12; if (-not (Get-Process explorer -ErrorAction SilentlyContinue)) { Start-Process explorer; Start-Sleep 8 }
Check 'and it stays so when it all starts again' ((Val $adv 'ShowTaskViewButton') -eq 1); Set-ItemProperty $adv ShowTaskViewButton 0 -Type DWord; Start-Sleep 3
# As if Vitra had taken the dock to the left and hidden the corner button, and the person had since put the button back.
foreach ($x in @(@('TaskbarLocation', 3, 0, 0), @('TaskbarSd', 1, 0, 1))) { $k = "HKCU:\Software\Vitra\Windows\$($x[0])"; New-Item $k -Force | Out-Null; Set-ItemProperty $k Key $adv.Substring(6); Set-ItemProperty $k Was $x[1] -Type DWord; Set-ItemProperty $k Now $x[2] -Type DWord; Set-ItemProperty $adv $x[0] $x[3] -Type DWord }
Check 'the engine is out of sight' ((Val 'HKLM:\SOFTWARE\Windhawk\Settings' 'HideTrayIcon') -eq 1 -and (Val 'HKLM:\SOFTWARE\Windhawk\Settings' 'ModTasksDialogDelay') -eq 600000)

Part 'Leaving, with nothing left'
Check 'the uninstaller ends well' ((App '--uninstall', '--quiet') -eq 0)
Check 'its folders are gone' (-not (Test-Path $root) -and -not (Test-Path "$env:ProgramData\Vitra"))
Check 'its keys are gone' (-not (Test-Path 'HKLM:\SOFTWARE\Vitra') -and -not (Test-Path 'HKCU:\Software\Vitra') -and -not (Val $run 'Vitra') -and -not (Test-Path 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Vitra'))
Check 'its mods are gone' (-not (Test-Path $wh) -or -not (Get-ChildItem $wh | Where-Object PSChildName -like '*vitra*'))
Check 'its tasks are gone' (-not (Get-ScheduledTask -TaskPath '\Vitra\' -ErrorAction SilentlyContinue))
Check 'Windhawk, that it had installed, is gone' (-not (Test-Path "$env:ProgramFiles\Windhawk\windhawk.exe"))
Check 'and so are its keys and its data' (-not (Test-Path 'HKLM:\SOFTWARE\Windhawk') -and -not (Get-ChildItem "$env:ProgramData\Windhawk" -Recurse -File -ErrorAction SilentlyContinue | Where-Object Extension -ne '.dll'))
Check 'Windows has its own taskbar options back, and keeps the ones the person changed' ((Val $adv 'TaskbarLocation') -eq 3 -and (Val $adv 'TaskbarSd') -eq 1)
$last = $native | ForEach-Object { "$($_[1])=$(Val $_[0] $_[1])" }; $odd = Compare-Object $first $last | ForEach-Object { "$($_.InputObject)$($_.SideIndicator)" }; Check "and the ones that the look had changed are as before it $odd" (-not $odd)

}
else {
Part 'Over Vitra 3.0.1, with a Windhawk and mods of the user'
$h = Get-Content "$PSScriptRoot\windhawk.json" -Raw | ConvertFrom-Json
Invoke-WebRequest $h.url -OutFile "$t\windhawk_setup.exe" -UseBasicParsing
if ((Get-FileHash "$t\windhawk_setup.exe").Hash -ne $h.sha256) { throw 'windhawk_setup.exe' }
Start-Process "$t\windhawk_setup.exe" '/S', '/STANDARD' -Wait
foreach ($m in 'mac-island-dock', 'somebody-elses-mod') { New-Item "$wh\$m\Settings" -Force | Out-Null; Set-ItemProperty "$wh\$m" Disabled 0 -Type DWord; Set-ItemProperty "$wh\$m" Version '1.0'; Set-ItemProperty "$wh\$m\Settings" mine 'yes' }
Invoke-WebRequest 'https://github.com/Murilo-Alexandre/vitra/releases/download/v3.0.1/Vitra-3.0.1.zip' -OutFile "$t\old.zip" -UseBasicParsing
if (-not (Test-Path $run)) { New-Item $run -Force | Out-Null } # every used Windows has it
Expand-Archive "$t\old.zip" "$t\old" -Force
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$t\old\Vitra-3.0.1\install.ps1" -NoStart
Check '3.0.1 is in the user''s folder' (Test-Path "$env:LOCALAPPDATA\Programs\Vitra\Vitra.dll")
Remove-ItemProperty $run Vitra   # this user had turned that off
New-Item 'HKCU:\Software\Vitra\Dock' -Force | Out-Null; Set-ItemProperty 'HKCU:\Software\Vitra\Dock' 'icons.size' '37'
New-Item 'HKCU:\Software\Vitra\App' -Force | Out-Null; Set-ItemProperty 'HKCU:\Software\Vitra\App' 'language' 'en'
foreach ($f in 'Vitra\Profiles\mine.vitra', 'Vitra\Cursors\mine\arrow.png', 'MuteFlow\mine.txt') { New-Item (Join-Path $env:LOCALAPPDATA $f) -Force -ItemType File -Value 'mine' | Out-Null }
function Mine($when) {
    $kept = -not ('Vitra\Profiles\mine.vitra', 'Vitra\Cursors\mine\arrow.png', 'MuteFlow\mine.txt' | Where-Object { (Get-Content (Join-Path $env:LOCALAPPDATA $_) -ErrorAction SilentlyContinue) -ne 'mine' })
    Check "$when`: options, profiles and imported cursors are the same" ($kept -and (Val 'HKCU:\Software\Vitra\Dock' 'icons.size') -eq '37' -and (Val 'HKCU:\Software\Vitra\App' 'language') -eq 'en')
}
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$t\9.0.0\install.ps1" -Quiet -From "file:///$($t.Replace('\', '/'))/9.0.0/"
Check 'install.ps1 ends well' ($LASTEXITCODE -eq 0)
Whole '9.0.0'; Working 'installed'; Mine 'installed over 3.0.1'
Check 'the icon of the user''s Windhawk is left alone' ((Val 'HKLM:\SOFTWARE\Windhawk\Settings' 'HideTrayIcon') -ne 1)
Check 'what the user never touched looks as before' ((Val 'HKCU:\Software\Vitra\Cursors' 'enabled') -eq '0' -and (Val 'HKCU:\Software\Vitra\Island' 'islandAllMonitors') -eq '0')
Check 'and nothing of the new look is imposed' ((Val 'HKCU:\Software\Vitra\Dock' 'line.length') -ne '30' -and (Val 'HKCU:\Software\Vitra\Dock' 'elements.search') -ne 'icon' -and (Val 'HKCU:\Software\Vitra\Start' 'menu.theme') -ne 'LiquidGlass')
Check 'the copy in the user''s folder is gone' (-not (Test-Path "$env:LOCALAPPDATA\Programs\Vitra"))
Check 'still doesn''t start with Windows' (-not (Val $run 'Vitra'))
Check 'the mod that does the same is paused' ((Val "$wh\mac-island-dock" 'Disabled') -eq 1)
Check 'the user''s other mod wasn''t touched' ((Val "$wh\somebody-elses-mod" 'Disabled') -eq 0 -and (Val "$wh\somebody-elses-mod\Settings" 'mine') -eq 'yes')

Part 'An update, as the scheduled task does it'
Set-ItemProperty "$wh\local@vitra-glass" Disabled 1 -Type DWord; Set-ItemProperty "$wh\local@vitra-dock\Settings" 'icons.size' 41 -Type DWord
$before = Dll 'local@vitra-island'
Feed "$t\9.0.1"
Set-ItemProperty 'HKCU:\Software\Vitra\App' 'updates.auto' '0'
Check 'turned off, it does nothing' ((App '--check-updates', '--now') -eq 0 -and (Version) -eq '9.0.0' -and -not (Get-ChildItem "$env:ProgramData\Vitra\inbox"))
Set-ItemProperty 'HKCU:\Software\Vitra\App' 'updates.auto' '1'
Check 'turned on, it updates' ((App '--check-updates', '--now') -eq 0)
Whole '9.0.1'; Mine 'updated'
Check 'the changed mods were replaced' ((Dll 'local@vitra-island') -ne $before)
Check 'a mod turned off in Windhawk stays off' ((Val "$wh\local@vitra-glass" 'Disabled') -eq 1 -and (Val "$wh\local@vitra-dock" 'Disabled') -eq 0)
Check 'an option set in Windhawk stays' ((Val "$wh\local@vitra-dock\Settings" 'icons.size') -eq 41)
Check 'the mailbox is empty' (-not (Get-ChildItem "$env:ProgramData\Vitra\inbox"))
$dll = Dll 'local@vitra-island'
Check 'up to date: nothing to do' ((App '--check-updates', '--now') -eq 0 -and (Dll 'local@vitra-island') -eq $dll)

Part 'What must be refused'
function Deliver($from) { Copy-Item "$from\*" "$env:ProgramData\Vitra\inbox" -Include '*.zip', '*.json', '*.sig' -Force; Start-ScheduledTask -TaskPath '\Vitra\' -TaskName Update; Start-Sleep 2; while ((Get-ScheduledTask -TaskPath '\Vitra\' -TaskName Update).State -eq 'Running') { Start-Sleep 1 }; Remove-Item "$env:ProgramData\Vitra\inbox\*" }
function Same($what) { Check $what ((Version) -eq '9.0.1' -and (Dll 'local@vitra-island') -eq $dll -and -not (Test-Path "$root\data\journal.json")) }
Copy-Item "$t\9.0.3" "$t\zip" -Recurse; $z = "$t\zip\Vitra-9.0.3.zip"; $b = [IO.File]::ReadAllBytes($z); $b[5000] = $b[5000] -bxor 1; [IO.File]::WriteAllBytes($z, $b)
Deliver "$t\zip"; Same 'a package changed by one bit'
Copy-Item "$t\9.0.1" "$t\json" -Recurse; $j = "$t\json\vitra-update.json"; [IO.File]::WriteAllText($j, [IO.File]::ReadAllText($j).Replace('9.0.1"', '9.0.9"'))
Deliver "$t\json"; Same 'a description that isn''t the signed one'
Deliver "$t\9.0.0"; Same 'an older version'

Part 'A version that doesn''t work goes back'
Feed "$t\9.0.2"
Check 'it says that it failed' ((App '--check-updates', '--now') -eq 1)
Whole '9.0.1'; Mine 'after going back'
Check 'it is remembered, and not tried again by itself' ((Val 'HKLM:\SOFTWARE\Vitra' 'FailedVersion') -eq '9.0.2' -and (App '--check-updates', '--now') -eq 0 -and (Version) -eq '9.0.1')

Part 'An update cut in the middle goes back'
$dll = Dll 'local@vitra-island'
Copy-Item "$t\9.0.3\*" "$env:ProgramData\Vitra\inbox" -Include '*.zip', '*.json', '*.sig'
Start-ScheduledTask -TaskPath '\Vitra\' -TaskName Update
for ($i = 0; $i -lt 1200 -and (Dll 'local@vitra-island') -eq $dll; $i++) { Start-Sleep -Milliseconds 100 }
Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" | Where-Object { $_.CommandLine -like '*--setup*' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
Check 'it was cut with the mods already replaced' ((Dll 'local@vitra-island') -ne $dll -and (Test-Path "$root\data\journal.json"))
Remove-Item "$env:ProgramData\Vitra\inbox\*"; Start-Sleep 2
App '--check-updates', '--now' | Out-Null
for ($i = 0; $i -lt 60 -and (Test-Path "$root\data\journal.json"); $i++) { Start-Sleep 1 }; Start-Sleep 2
Whole '9.0.1'; Check 'the mods are the ones from before' ((Dll 'local@vitra-island') -eq $dll -and (Val "$wh\local@vitra-glass" 'Disabled') -eq 1)
Feed "$t\9.0.3"
Check 'and then it updates' ((App '--check-updates', '--now') -eq 0); Whole '9.0.3'; Working 'updated'; Mine 'updated again'
Check 'the older installer is refused' ((Setup "$t\9.0.0\Vitra-Setup.exe" '/S') -ne 0 -and (Version) -eq '9.0.3')
Check 'the same version repairs' ((Setup "$t\9.0.3\Vitra-Setup.exe" '/S') -eq 0); Whole '9.0.3'

Part 'A folder closed meanwhile is not a failure'
$had = @(Get-Process explorer -ErrorAction SilentlyContinue | ForEach-Object Id)
Start-Process explorer.exe '/separate,C:\Windows'
for ($i = 0; $i -lt 50 -and -not ($folder = Get-Process explorer -ErrorAction SilentlyContinue | Where-Object Id -notin $had | Select-Object -First 1); $i++) { Start-Sleep -Milliseconds 200 }
"  explorers before: $($had.Count), the folder's: $($folder.Id)"
if ($folder) {
    Start-Sleep 3
    $dll = Dll 'local@vitra-island'; $log = "$root\data\setup.log"; $from = (Get-Content $log).Count
    $p = Start-Process "$t\9.0.3\Vitra-Setup.exe" '/S' -PassThru; $null = $p.Handle
    for ($i = 0; $i -lt 600 -and -not (Get-Content $log | Select-Object -Skip $from | Select-String '85%'); $i++) { Start-Sleep -Milliseconds 100 }
    Start-Sleep 2; Stop-Process -Id $folder.Id -Force -ErrorAction SilentlyContinue
    if (-not $p.WaitForExit(600000)) { throw 'The installer took too long' }
    Check 'it is installed all the same' ($p.ExitCode -eq 0); Whole '9.0.3'
}

Part 'Leaving, keeping the settings'
Check 'the uninstaller ends well' ((App '--uninstall', '--quiet', '--keep') -eq 0)
Check 'its folder and its mods are gone' (-not (Test-Path $root) -and -not (Get-ChildItem $wh | Where-Object PSChildName -like '*vitra*'))
Mine 'uninstalled'
Check 'the paused mod is on again' ((Val "$wh\mac-island-dock" 'Disabled') -eq 0)
Check 'the user''s Windhawk and other mod stay' ((Test-Path "$env:ProgramFiles\Windhawk\windhawk.exe") -and (Val "$wh\somebody-elses-mod" 'Disabled') -eq 0)
Check 'installed again' ((Setup "$t\9.0.3\Vitra-Setup.exe" '/S') -eq 0); Whole '9.0.3'; Mine 'installed again'
Check 'the options set in Windhawk came back' ((Val "$wh\local@vitra-dock\Settings" 'icons.size') -eq 41)
Check 'the last uninstallation' ((App '--uninstall', '--quiet') -eq 0 -and -not (Test-Path 'HKCU:\Software\Vitra') -and -not (Test-Path 'HKLM:\SOFTWARE\Vitra'))
}
Remove-Item "$t\private.xml"
if ($script:bad) { Logs }
"`n$($script:bad) failure(s)"
exit [int]($script:bad -gt 0)
