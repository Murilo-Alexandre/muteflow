# Starts Vitra's app: loads Vitra.dll in memory and calls its entry point. With Smart App Control
# on, Windows would refuse an unsigned .exe. Installed, each version has its folder and
# current.txt says which one is in use; elsewhere, the files are next to this one.
$ErrorActionPreference = 'Stop'
$env:VITRA_HOME = $PSScriptRoot; $env:VITRA_ROOT = $null
$current = Join-Path $PSScriptRoot 'current.txt'
if (Test-Path $current) { $env:VITRA_ROOT = $PSScriptRoot; $env:VITRA_HOME = Join-Path $PSScriptRoot "versions\$([System.IO.File]::ReadAllText($current).Trim())" }
$asm = [System.Reflection.Assembly]::Load([System.IO.File]::ReadAllBytes((Join-Path $env:VITRA_HOME 'Vitra.dll')))
$main = $asm.GetType('MuteFlow.Program').GetMethod('Main', [System.Reflection.BindingFlags]'Static,Public,NonPublic')
exit $main.Invoke($null, @(, [string[]]$args))
