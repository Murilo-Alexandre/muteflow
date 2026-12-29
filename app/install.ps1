# Installs Vitra's app (the center and the widgets) for the current user, without an administrator.
#   app      -> %LOCALAPPDATA%\Programs\Vitra
#   settings -> %LOCALAPPDATA%\MuteFlow (widgets), %LOCALAPPDATA%\Vitra (profiles), HKCU\Software\Vitra (the mods)
# An installed MuteFlow is replaced, and its settings are kept. The mods are installed in Windhawk.
param([switch]$NoStart, [switch]$NoBuild)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
# A published copy comes built, without its code.
if (-not $NoBuild -and (Test-Path (Join-Path $root 'build.ps1'))) { & (Join-Path $root 'build.ps1') | Out-Null }

$dest  = Join-Path $env:LOCALAPPDATA 'Programs\Vitra'
$old   = Join-Path $env:LOCALAPPDATA 'Programs\MuteFlow'
$run   = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
$apps  = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall'
$progs = [Environment]::GetFolderPath('Programs')

# The copy that is open, of either name: not one that is running a command.
Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" |
    Where-Object { $_.CommandLine -like "*$dest\Vitra.ps1*" -or $_.CommandLine -like "*$old\MuteFlow.ps1*" } |
    Where-Object { ($_.CommandLine -replace '--startup|--music', '') -notlike '*--*' } |
    ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
Start-Sleep -Milliseconds 400

# Starting with Windows: as it was in MuteFlow, and on for a new installation.
$first = -not (Test-Path $dest)
$had   = Test-Path $old
$auto  = if (-not $first) { [bool](Get-ItemProperty $run -Name Vitra -ErrorAction SilentlyContinue) }
         elseif ($had) { [bool](Get-ItemProperty $run -Name MuteFlow -ErrorAction SilentlyContinue) } else { $true }

New-Item -ItemType Directory -Force $dest | Out-Null
Copy-Item (Join-Path $root 'bin\*') $dest -Recurse -Force
Copy-Item (Join-Path $root 'uninstall.ps1') $dest -Force
$vbs = Join-Path $dest 'Vitra.vbs'
if ($auto) { Set-ItemProperty $run -Name Vitra -Value "wscript.exe `"$vbs`" --startup" }

if ($had) {
    Remove-ItemProperty $run -Name MuteFlow -ErrorAction SilentlyContinue
    Remove-Item "$apps\MuteFlow" -Recurse -Force -ErrorAction SilentlyContinue
    Remove-Item (Join-Path $progs 'MuteFlow.lnk') -Force -ErrorAction SilentlyContinue
    foreach ($f in 'MuteFlow.dll', 'MuteFlow.ps1', 'MuteFlow.vbs', 'MuteFlow.ico', 'uninstall.ps1') { Remove-Item (Join-Path $old $f) -Force -ErrorAction SilentlyContinue }
    if (-not (Get-ChildItem $old -Force)) { Remove-Item $old }
}

$s = (New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path $progs 'Vitra.lnk'))
$s.TargetPath = Join-Path $env:WINDIR 'System32\wscript.exe'
$s.Arguments = "`"$vbs`""
$s.WorkingDirectory = $dest
$s.IconLocation = (Join-Path $dest 'Vitra.ico') + ',0'
$s.Description = 'Windows, reimagined.'
$s.Save()
# Its own name and icon on the taskbar, instead of PowerShell's.
& powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File (Join-Path $dest 'Vitra.ps1') --shortcut (Join-Path $progs 'Vitra.lnk') | Out-Null

$u = "$apps\Vitra"
New-Item $u -Force | Out-Null
$props = @{
    DisplayName = 'Vitra'; DisplayIcon = (Join-Path $dest 'Vitra.ico'); DisplayVersion = '3.0.0'; Publisher = 'Vitra'; InstallLocation = $dest
    UninstallString = "powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$dest\uninstall.ps1`""
}
foreach ($k in $props.Keys) { Set-ItemProperty $u -Name $k -Value $props[$k] }
foreach ($k in 'NoModify', 'NoRepair') { Set-ItemProperty $u -Name $k -Value 1 -Type DWord }
Set-ItemProperty $u -Name EstimatedSize -Type DWord -Value ([int]((Get-ChildItem $dest -Recurse -File | Measure-Object Length -Sum).Sum / 1KB) + 1)

if (-not $NoStart) { Start-Process (Join-Path $env:WINDIR 'System32\wscript.exe') -ArgumentList "`"$vbs`"$(if ($had) { ' --startup' })" }
Write-Host "Vitra -> $dest"
