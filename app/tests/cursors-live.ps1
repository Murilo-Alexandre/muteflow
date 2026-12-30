# Applies some collections in Windows, looks at what Windows then uses, and puts everything back.
# It needs the real registry and, for the clicks' part, an unlocked session. The app must not be running with its cursors on.
param([string[]]$Families = ('liquid', 'gauntlet', 'pixel'), [int]$Size = 40)
$ErrorActionPreference = 'Stop'
$env:VITRA_HOME = Join-Path $PSScriptRoot '..\bin'
$dll = Join-Path $env:VITRA_HOME 'Vitra.dll'
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes($dll)); Add-Type -AssemblyName WindowsBase, PresentationCore, PresentationFramework
Add-Type @'
using System; using System.Runtime.InteropServices;
public static class CL {
  [StructLayout(LayoutKind.Sequential)] struct II { public bool Icon; public int X, Y; public IntPtr Mask, Color; }
  [StructLayout(LayoutKind.Sequential)] struct BM { public int T, W, H, WB; public short P, B; public IntPtr Bits; }
  [DllImport("user32.dll")] public static extern IntPtr LoadCursor(IntPtr i, IntPtr n);
  [DllImport("user32.dll")] static extern bool GetIconInfo(IntPtr h, out II i);
  [DllImport("gdi32.dll")] static extern int GetObject(IntPtr h, int n, ref BM b);
  [DllImport("gdi32.dll")] static extern int GetBitmapBits(IntPtr h, int n, byte[] b);
  [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr h);
  [DllImport("user32.dll")] public static extern void mouse_event(int f, int x, int y, int d, IntPtr e);
  [DllImport("user32.dll")] static extern bool SystemParametersInfo(int a, int n, ref int v, int f);
  // The size in use. LoadCursor always gives a 32 px picture, whatever the size on the screen.
  public static int Size() { int v = 0; SystemParametersInfo(0x2028, 0, ref v, 0); return v; }
  // The picture that Windows has now for one of its cursors: size, hotspot and a sum of its pixels.
  public static string Now(int id) {
    II i; if (!GetIconInfo(LoadCursor(IntPtr.Zero, (IntPtr)id), out i)) return "none";
    var b = new BM(); IntPtr h = i.Color == IntPtr.Zero ? i.Mask : i.Color; GetObject(h, Marshal.SizeOf(b), ref b);
    var d = new byte[b.WB * b.H]; GetBitmapBits(h, d.Length, d); uint s = 17; foreach (byte x in d) s = s * 31 + x;
    DeleteObject(i.Color); DeleteObject(i.Mask); return b.W + "x" + b.H + " @" + i.X + "," + i.Y + " #" + s.ToString("x8");
  }
}
'@
$bad = 0
function Check($what, $ok) { if (-not $ok) { $script:bad++ }; '{0} {1}' -f $(if ($ok) { 'ok  ' } else { 'FAIL' }), $what }
function Pump($ms) { $f = New-Object Windows.Threading.DispatcherFrame; $t = New-Object Windows.Threading.DispatcherTimer; $t.Interval = [TimeSpan]::FromMilliseconds($ms); $t.add_Tick({ $t.Stop(); $f.Continue = $false }.GetNewClosure()); $t.Start(); [Windows.Threading.Dispatcher]::PushFrame($f) }
function Scheme { $k = Get-Item 'HKCU:\Control Panel\Cursors'; ($k.GetValueNames() | sort | % { "$_=" + $k.GetValue($_, '', 'DoNotExpandEnvironmentNames') + '/' + $k.GetValueKind($_) }) -join "`n" }
function Pictures { (32512, 32649, 32513, 32646 | % { [CL]::Now($_) }) -join ' | ' }
if ((Get-ItemProperty 'HKCU:\Software\Vitra\Cursors' -EA 0).enabled -eq '1') { 'The cursors are on in the app: turn them off first.'; exit 2 }
$S = $asm.GetType('Vitra.Store'); $S::Load(); $m = $S::Get('Cursors'); $E = $asm.GetType('Vitra.Pointers.Engine')
$before = Scheme; $was = Pictures; $kept = $S::Capture('before'); "before: $was"
$en = [Activator]::CreateInstance($E, @($m))
try {
    $m.Set('cursors.size', "$Size")
    foreach ($f in $Families) {
        $m.Set('cursors.family', $f); $m.Enabled = $true
        $sw = [Diagnostics.Stopwatch]::StartNew(); $script:done = $false; $h = [Action] { $script:done = $true }; $en.add_Applied($h)
        while (-not $script:done -and $sw.ElapsedMilliseconds -lt 20000) { Pump 50 }; $en.remove_Applied($h)
        $now = Pictures; '{0}: {1} ms  {2}' -f $f, $sw.ElapsedMilliseconds, $now
        Check "$f applied without a problem $($en.Problem)" ($script:done -and -not $en.Problem)
        Check "$f is what Windows uses, at $Size px" ($now -ne $was -and [CL]::Size() -eq [Math]::Max(32, $Size))
        if (-not (Get-Process LogonUI -EA 0)) {
            $rest = [CL]::Now(32512); $n = $en.Effects.Frames; $seen = @{}; $en.Effects.Show($false)
            $c = [Diagnostics.Stopwatch]::StartNew(); while ($c.ElapsedMilliseconds -lt 320) { $seen[[CL]::Now(32512)] = 1; Start-Sleep -Milliseconds 8 }
            Start-Sleep -Milliseconds 900; Check "$f effect drawn ($($en.Effects.Frames - $n) frames)" ($en.Effects.Frames - $n -gt 5)
            $n = $en.Effects.Frames; for ($i = 0; $i -lt 40; $i++) { [CL]::mouse_event(1, $(if ($i -lt 20) { 14 } else { -14 }), $(if ($i % 20 -lt 10) { 8 } else { -8 }), 0, [IntPtr]::Zero); Pump 15 }
            Check "$f trail drawn ($($en.Effects.Frames - $n) frames)" ($en.Effects.Frames - $n -gt 5); Start-Sleep -Milliseconds 900
            "     pictures seen during the click: $($seen.Count)"; Check "$f back at rest after the click" ([CL]::Now(32512) -eq $rest)
        } else { '     locked: click not tested' }
    }
    $me = [Diagnostics.Process]::GetCurrentProcess(); $me.Refresh(); $c0 = $me.TotalProcessorTime; Pump 3000; $me.Refresh(); $cpu = [Math]::Round(($me.TotalProcessorTime - $c0).TotalMilliseconds / 30, 1); Check "at rest it uses $cpu% of one core, $([int]($me.PrivateMemorySize64 / 1MB)) MB" ($cpu -lt 5)
    $S::Load(); Check 'the collection and the size are still there after reading the settings again' ($S::Get('Cursors').Get('cursors.family') -eq $Families[-1] -and $S::Get('Cursors').Get('cursors.size') -eq "$Size")
    $m.Set('roles.IBeam', 'windows'); $m.Set('roles.Hand', 'cat'); $script:done = $false; $en.add_Applied([Action] { $script:done = $true }); $sw.Restart(); while (-not $script:done -and $sw.ElapsedMilliseconds -lt 20000) { Pump 50 }
    $k = Get-ItemProperty 'HKCU:\Control Panel\Cursors'; Check 'mixing: hand from another collection' ($k.Hand -like '*\cat-*'); Check "mixing: text from Windows ($($k.IBeam))" ($k.IBeam -notlike '*Vitra*')
} finally {
    $m.Enabled = $false; Pump 900; $en.Dispose()
    $S::Apply($kept, $null); $m.Enabled = $false
}
Check 'Windows cursors back: registry' ((Scheme) -eq $before); $after = Pictures; "after:  $after"; Check 'Windows cursors back: pictures' ($after -eq $was)
"$bad failure(s)"
