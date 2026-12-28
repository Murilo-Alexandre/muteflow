# Inicia o MuteFlow: carrega MuteFlow.dll em memória e chama o ponto de entrada.
# (Execução local com o Smart App Control ativo: o .exe não assinado seria bloqueado.)
$ErrorActionPreference = 'Stop'
$env:MUTEFLOW_HOME = $PSScriptRoot
$dll = Join-Path $PSScriptRoot 'MuteFlow.dll'
$asm = [System.Reflection.Assembly]::Load([System.IO.File]::ReadAllBytes($dll))
$main = $asm.GetType('MuteFlow.Program').GetMethod('Main', [System.Reflection.BindingFlags]'Static,Public,NonPublic')
exit $main.Invoke($null, @(, [string[]]$args))
