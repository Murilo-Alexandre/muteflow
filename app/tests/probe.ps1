# Roda uma instância de diagnóstico (fecha sozinha em 4 s) e copia o log.
$out = Join-Path $PSScriptRoot 'out'
& powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File (Join-Path (Split-Path $PSScriptRoot) 'bin\Vitra.ps1') --probe *>&1 | Out-File (Join-Path $out 'probe.txt') -Encoding utf8
Get-Content (Join-Path $env:LOCALAPPDATA 'MuteFlow\MuteFlow.log') -Tail 15 | Out-File (Join-Path $out 'probe.txt') -Append -Encoding utf8
'fim' | Out-File (Join-Path $out 'probe.txt') -Append
