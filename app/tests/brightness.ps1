# Reads each monitor's brightness, changes it by 5 for a moment and puts it back.
$env:VITRA_HOME = Join-Path (Split-Path $PSScriptRoot) 'bin'
[void][Reflection.Assembly]::LoadWithPartialName('PresentationFramework')
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes("$env:VITRA_HOME\Vitra.dll"))
$s = [Activator]::CreateInstance($asm.GetType('Vitra.BrightnessService'))
function Read-Screens { $s.Refresh(); Start-Sleep -Milliseconds 2500; $s.Screens }
$a = @(Read-Screens); $was = @($a | % Percent)
$a | % { "$($_.Name): $($_.Percent)%" }
if (-not $a) { 'no monitor answers'; exit 1 }
foreach ($x in $a) { $s.Set($x, $(if ($x.Percent -gt 50) { $x.Percent - 5 } else { $x.Percent + 5 })) }
Start-Sleep -Milliseconds 1500
$b = @(Read-Screens); $b | % { "changed -> $($_.Name): $($_.Percent)%" }
for ($i = 0; $i -lt $b.Count; $i++) { $s.Set($b[$i], $was[$i]) }
Start-Sleep -Milliseconds 1500
Read-Screens | % { "back -> $($_.Name): $($_.Percent)%" }
$s.Dispose()
