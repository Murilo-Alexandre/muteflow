# Reinstala e roda a validação ao vivo completa com a área de trabalho à mostra (Win+D antes e depois).
$ErrorActionPreference = 'Continue'
$t = $PSScriptRoot
$out = Join-Path $t 'out'
Remove-Item (Join-Path $out 'live.txt'), (Join-Path $out 'live') -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item (Join-Path $out 'live.done') -ErrorAction SilentlyContinue
if (-not $env:MF_SKIPINSTALL) { & powershell -NoProfile -ExecutionPolicy Bypass -File (Join-Path (Split-Path $t) 'install.ps1') | Out-Null; Start-Sleep 4 }
Add-Type -AssemblyName System.Windows.Forms
Add-Type 'using System.Runtime.InteropServices; public static class K { [DllImport("user32.dll")] public static extern void keybd_event(byte v, byte s, uint f, System.UIntPtr e); }'
function WinD { [K]::keybd_event(0x5B,0,0,[UIntPtr]::Zero); [K]::keybd_event(0x44,0,0,[UIntPtr]::Zero); [K]::keybd_event(0x44,0,2,[UIntPtr]::Zero); [K]::keybd_event(0x5B,0,2,[UIntPtr]::Zero) }
$live = Join-Path $t 'live.ps1'
function Step($s, $extra) { & powershell -NoProfile -ExecutionPolicy Bypass -File $live -Step $s @extra }
$shell = New-Object -ComObject Shell.Application
$shell.MinimizeAll(); Start-Sleep -Milliseconds 1500
Step 'info' @()
Step 'shot' @()
foreach ($s in ($env:MF_STEPS -split ',')) { if ($s) { Step $s @() } }
$shell.UndoMinimizeALL()
'ok' | Out-File (Join-Path $out 'live.done')
