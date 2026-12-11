# Remove o MuteFlow. Antes de sair, deixa os alto-falantes ativados para não "esquecê-los" desligados.
$ErrorActionPreference = 'SilentlyContinue'
$dest = Join-Path $env:LOCALAPPDATA 'Programs\MuteFlow'
$exe  = Join-Path $dest 'MuteFlow.exe'
Get-Process MuteFlow | Stop-Process -Force
Start-Sleep -Milliseconds 400
if (Test-Path $exe) { Start-Process $exe -ArgumentList '--set', 'on' -Wait }

Remove-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'MuteFlow'
Remove-Item 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\MuteFlow' -Recurse -Force
Remove-Item (Join-Path ([Environment]::GetFolderPath('Programs')) 'MuteFlow.lnk') -Force
Remove-Item (Join-Path $env:LOCALAPPDATA 'MuteFlow') -Recurse -Force
Set-Location $env:TEMP
Remove-Item $dest -Recurse -Force
