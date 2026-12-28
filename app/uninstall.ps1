# Remove o MuteFlow. Antes de sair, deixa os alto-falantes ativados para não "esquecê-los" desligados.
$ErrorActionPreference = 'SilentlyContinue'
$dest = Join-Path $env:LOCALAPPDATA 'Programs\MuteFlow'
Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" |
    Where-Object { $_.CommandLine -like '*MuteFlow.ps1*' } |
    ForEach-Object { Stop-Process -Id $_.ProcessId -Force }
Start-Sleep -Milliseconds 400
$ps1 = Join-Path $dest 'MuteFlow.ps1'
if (Test-Path $ps1) { & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File $ps1 --set on }

Remove-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'MuteFlow'
Remove-Item 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\MuteFlow' -Recurse -Force
Remove-Item (Join-Path ([Environment]::GetFolderPath('Programs')) 'MuteFlow.lnk') -Force
Remove-Item (Join-Path $env:LOCALAPPDATA 'MuteFlow') -Recurse -Force
Set-Location $env:TEMP
Remove-Item $dest -Recurse -Force
