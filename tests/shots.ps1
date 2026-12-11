# Compila e gera as renderizações de validação visual (widgets sobre papéis de parede, estilos, animações, painel).
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$out  = Join-Path $PSScriptRoot 'out'
New-Item -ItemType Directory -Force $out | Out-Null
Remove-Item (Join-Path $out 'shots.done') -ErrorAction SilentlyContinue
try {
    & (Join-Path $root 'build.ps1') *>&1 | Out-File (Join-Path $out 'build.txt') -Encoding utf8
    $launch = Join-Path $root 'bin\MuteFlow.ps1'
    & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File $launch --diag "$out\diag.txt"
    & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File $launch --shots "$out\shots"
    "exit=$LASTEXITCODE" | Out-File (Join-Path $out 'shots.done') -Encoding utf8
} catch {
    "ERRO: $_" | Out-File (Join-Path $out 'shots.done') -Encoding utf8
}
