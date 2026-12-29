# A widget pinned above everything and back to the desktop; Notepad's pin is tried by hand.
param([string]$Dll = "$PSScriptRoot\..\bin\Vitra.dll")
$a = [Reflection.Assembly]::LoadFrom((Resolve-Path $Dll)); Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase
$script:bad = 0
function Check($what, $ok) { if ($ok) { "ok   $what" } else { $script:bad++; "FAIL $what" } }
$app = New-Object Windows.Application; $app.ShutdownMode = "OnExplicitShutdown"
$cfg = New-Object MuteFlow.Config; $w = New-Object MuteFlow.WidgetConfig; $w.Id = 'wtest'; $w.Name = 'Test'; $w.HasPosition = $true; $w.X = 300; $w.Y = 300
$hub = New-Object MuteFlow.AudioHub
$apphost = New-Object MuteFlow.AppHost $app, $cfg, $hub
function Pump($ms) { $f = New-Object Windows.Threading.DispatcherFrame; $t = New-Object Windows.Threading.DispatcherTimer; $t.Interval = [TimeSpan]::FromMilliseconds($ms); $t.add_Tick({ $f.Continue = $false }.GetNewClosure()); $t.Start(); [Windows.Threading.Dispatcher]::PushFrame($f); $t.Stop() }
function Top { ([MuteFlow.Interop.Native]::GetWindowLongPtr($win.Handle, -20).ToInt64() -band 8) -ne 0 }
[Vitra.Store]::SetApp('audio.top.wtest', '0')
$win = New-Object MuteFlow.WidgetWindow $apphost, $w; $win.Show(); Pump 700
Check 'on the desktop at first' (-not (Top))
$win.Pinned = $true; Pump 200
Check 'pinned: above everything' (Top)
$win.UpdateDeskMode([MuteFlow.Interop.Native]::GetForegroundWindow()); Pump 200
Check 'another window in front: still above' (Top)
$win.Close()
$win = New-Object MuteFlow.WidgetWindow $apphost, $w; $win.Show(); Pump 700
Check 'opened again: still pinned' ($win.Pinned -and (Top))
$win.Pinned = $false; Pump 200
Check 'unpinned: back to the desktop' (-not (Top))
$win.Close(); $hub.Dispose(); [Vitra.Store]::SetApp('audio.top.wtest', $null)
"$script:bad failure(s)"
