# Reinstala e grava o fim do log em tests\out\reinstall.txt
$out = Join-Path $PSScriptRoot 'out'
& powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path (Split-Path $PSScriptRoot) 'install.ps1') *>&1 | Out-File (Join-Path $out 'reinstall.txt') -Encoding utf8
Start-Sleep 5
Get-Content (Join-Path $env:LOCALAPPDATA 'MuteFlow\MuteFlow.log') -Tail 8 | Out-File (Join-Path $out 'reinstall.txt') -Append -Encoding utf8
Get-Content (Join-Path $env:LOCALAPPDATA 'MuteFlow\settings.ini') | Select-String '^(X|Y)=' | Out-File (Join-Path $out 'reinstall.txt') -Append -Encoding utf8
'fim' | Out-File (Join-Path $out 'reinstall.txt') -Append -Encoding utf8
