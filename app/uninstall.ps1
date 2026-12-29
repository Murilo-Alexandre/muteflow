# Removes Vitra's app. Before that, it turns the audio outputs back on, so that none is left silent.
# With -KeepSettings, profiles and options stay. The mods are removed in Windhawk.
param([switch]$KeepSettings)
$ErrorActionPreference = 'SilentlyContinue'
$dest = Join-Path $env:LOCALAPPDATA 'Programs\Vitra'
Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" |
    Where-Object { $_.CommandLine -like "*$dest\Vitra.ps1*" } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }
Start-Sleep -Milliseconds 400
$ps1 = Join-Path $dest 'Vitra.ps1'
if (Test-Path $ps1) {
    & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File $ps1 --set on
    # The cursors that Windows had before.
    & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File $ps1 --cursors-off
    Remove-ItemProperty 'HKCU:\Software\Vitra\Cursors' -Name enabled
}

# What it added to Windows Terminal, if it did.
Remove-Item (Join-Path $env:LOCALAPPDATA 'Microsoft\Windows Terminal\Fragments\Vitra') -Recurse -Force
Remove-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'Vitra'
Remove-Item 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\Vitra' -Recurse -Force
Remove-Item (Join-Path ([Environment]::GetFolderPath('Programs')) 'Vitra.lnk') -Force
if (-not $KeepSettings) {
    Remove-Item 'HKCU:\Software\Vitra' -Recurse -Force
    Remove-Item (Join-Path $env:LOCALAPPDATA 'Vitra') -Recurse -Force
    Remove-Item (Join-Path $env:LOCALAPPDATA 'MuteFlow') -Recurse -Force
}
Set-Location $env:TEMP
Remove-Item $dest -Recurse -Force
