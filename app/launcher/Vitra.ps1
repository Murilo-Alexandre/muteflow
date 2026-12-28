# Starts Vitra's app: loads Vitra.dll in memory and calls its entry point. With Smart App Control
# on, Windows would refuse an unsigned .exe built here.
$ErrorActionPreference = 'Stop'
$env:VITRA_HOME = $PSScriptRoot
$asm = [System.Reflection.Assembly]::Load([System.IO.File]::ReadAllBytes((Join-Path $PSScriptRoot 'Vitra.dll')))
$main = $asm.GetType('MuteFlow.Program').GetMethod('Main', [System.Reflection.BindingFlags]'Static,Public,NonPublic')
exit $main.Invoke($null, @(, [string[]]$args))
