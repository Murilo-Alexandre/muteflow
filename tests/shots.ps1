# Compila e gera as renderizações de validação visual em tests\out\shots:
# widgets sobre papéis de parede do Windows, os quatro estilos, quadros das animações, painel e personalização.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$out  = Join-Path $PSScriptRoot 'out'
New-Item -ItemType Directory -Force $out | Out-Null
& (Join-Path $root 'build.ps1')
$exe = Join-Path $root 'bin\MuteFlow.exe'
Start-Process $exe -ArgumentList '--diag', "`"$out\diag.txt`"" -Wait
Start-Process $exe -ArgumentList '--shots', "`"$out\shots`"" -Wait
Write-Host "Renderizações em $out\shots"
