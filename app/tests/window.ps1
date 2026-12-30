# The center's window with a real mouse: dragged maximized, double clicked, snapped, resized, and between monitors.
# It moves the mouse for a minute. -Shots <folder>: pictures of each step.
param([string]$Dll = "$PSScriptRoot\..\bin\Vitra.dll", [string]$Shots, [switch]$Window)
$Dll = (Resolve-Path $Dll).Path
if ($Window) {
    [AppContext]::SetSwitch('Switch.System.Windows.DoNotScaleForDpiChanges', $false) # as Program.Main does
    $env:VITRA_HOME = Split-Path $Dll; Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase
    [Reflection.Assembly]::LoadFrom($Dll) | Out-Null
    $app = New-Object Windows.Application; $app.ShutdownMode = 'OnMainWindowClose'
    $flags = [Reflection.BindingFlags]'NonPublic,Static,Public'; [Reflection.Assembly]::LoadFrom($Dll).GetType('MuteFlow.Theme').GetMethod('Install', $flags).Invoke($null, @($app.PSObject.BaseObject)) | Out-Null
    $c = New-Object Vitra.CentralWindow (New-Object MuteFlow.AppHost $app, (New-Object MuteFlow.Config), (New-Object MuteFlow.AudioHub)); $c.Title = 'Vitra window test'
    $app.MainWindow = $c; [Reflection.Assembly]::LoadFrom($Dll).GetType('Vitra.TitleBar').GetMethod('ShowSharp', $flags).Invoke($null, @($c.PSObject.BaseObject)) | Out-Null; $app.Run() | Out-Null; exit
}
Add-Type -ReferencedAssemblies System.Drawing, System.Windows.Forms @'
using System; using System.Drawing; using System.Runtime.InteropServices; using System.Threading; using System.Windows.Forms;
public static class W {
  public struct R { public int L, T, Rr, B; public int W { get { return Rr - L; } } public int H { get { return B - T; } } public override string ToString() { return L + "," + T + " " + W + "x" + H; } }
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string c, string t);
  [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out R r); [DllImport("user32.dll")] public static extern bool IsZoomed(IntPtr h); [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l); [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr c);
  [DllImport("user32.dll")] static extern void mouse_event(uint f, int x, int y, uint d, IntPtr e); [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l); [DllImport("user32.dll")] public static extern int GetDpiForWindow(IntPtr h);
  [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int H, uint f); [DllImport("user32.dll")] static extern void keybd_event(byte k, byte s, uint f, IntPtr e);
  [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(Point p, uint f); [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr m, int t, out uint x, out uint y);
  public static double Scale(int x, int y) { uint a, b; GetDpiForMonitor(MonitorFromPoint(new Point(x, y), 2), 0, out a, out b); return a / 96.0; }
  /// The bottom right has the page's background, and not a hole: near the corner it is as in the middle of the edge.
  public static bool Inside(IntPtr h, double s) { var r = Rect(h); using (var b = new Bitmap(1, 60)) using (var g = Graphics.FromImage(b)) { g.CopyFromScreen(r.L + (int)(150 * s), r.B - 70, 0, 0, b.Size); double a = b.GetPixel(0, 30).B - b.GetPixel(0, 30).R; g.CopyFromScreen(r.Rr - (int)(20 * s), r.B - 70, 0, 0, b.Size); return Math.Abs(b.GetPixel(0, 30).B - b.GetPixel(0, 30).R - a) < 14; } }
  public static void Aware() { SetProcessDpiAwarenessContext(new IntPtr(-4)); }
  public static R Rect(IntPtr h) { R r; GetWindowRect(h, out r); return r; }
  public static int Hit(IntPtr h, int x, int y) { return SendMessage(h, 0x84, IntPtr.Zero, new IntPtr((y << 16) | (x & 0xFFFF))).ToInt32(); }
  public static void To(int x, int y) { var v = SystemInformation.VirtualScreen; mouse_event(0xC001, (int)(((long)(x - v.X) * 65536 + v.Width / 2) / v.Width), (int)(((long)(y - v.Y) * 65536 + v.Height / 2) / v.Height), 0, IntPtr.Zero); Thread.Sleep(12); }
  // Only on the window of this test: never on somebody's.
  public static IntPtr Mine; [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point p); [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h, uint f);
  public static bool Obeys() { var c = Cursor.Position; To(c.X + 9, c.Y + 7); return Math.Abs(Cursor.Position.X - c.X - 9) < 2; }
  public static void Down() { if (GetAncestor(WindowFromPoint(Cursor.Position), 2) != Mine) throw new Exception("Another window is there: " + Cursor.Position); mouse_event(2, 0, 0, 0, IntPtr.Zero); Thread.Sleep(60); } public static void Up() { mouse_event(4, 0, 0, 0, IntPtr.Zero); Thread.Sleep(60); }
  public static void Slide(int x, int y, int x2, int y2) { for (int i = 1; i <= 25; i++) To(x + (x2 - x) * i / 25, y + (y2 - y) * i / 25); }
  public static void Drag(int x, int y, int x2, int y2, int hold) { To(x, y); Thread.Sleep(150); Down(); Slide(x, y, x2, y2); Thread.Sleep(hold); Up(); Thread.Sleep(900); }
  public static void Twice(int x, int y) { To(x, y); Thread.Sleep(700); Down(); Up(); Down(); Up(); Thread.Sleep(1100); }
  public static void Place(IntPtr h, int x, int y, int w, int H) { SetWindowPos(h, new IntPtr(-1), x, y, w, H, 0); Thread.Sleep(500); }
  public static void Escape() { keybd_event(27, 0, 0, IntPtr.Zero); keybd_event(27, 0, 2, IntPtr.Zero); Thread.Sleep(500); }
  public static void Shot(string f) { var b = SystemInformation.VirtualScreen; using (var i = new Bitmap(b.Width, b.Height)) { using (var g = Graphics.FromImage(i)) g.CopyFromScreen(b.Location, Point.Empty, b.Size); i.Save(f); } }
}
'@
[W]::Aware(); $script:bad = 0; $ErrorActionPreference = 'Stop'
if (-not [W]::Obeys()) { 'The mouse does not obey this session.'; exit 99 }
function Check($what, $ok, $more) { if ($ok) { "ok   $what" } else { $script:bad++; "FAIL $what   $more" } }
function Shot($n) { if ($Shots) { New-Item -ItemType Directory -Force $Shots | Out-Null; [W]::Shot("$Shots\window-$n.png") } }
$child = Start-Process powershell.exe '-NoProfile', '-STA', '-ExecutionPolicy', 'Bypass', '-File', "`"$PSCommandPath`"", '-Window', '-Dll', "`"$Dll`"" -PassThru -WindowStyle Hidden
try {
    for ($i = 0; $i -lt 150 -and ($h = [W]::FindWindow([NullString]::Value, 'Vitra window test')) -eq 0; $i++) { Start-Sleep -Milliseconds 200 }
    if ($h -eq 0) { throw 'The window did not open' }; Start-Sleep 3; [W]::Mine = $h
    $m = [Windows.Forms.Screen]::PrimaryScreen; $a = $m.WorkingArea; $s = [W]::GetDpiForWindow($h) / 96; $w = [int][Math]::Min(900 * $s, $a.Width - 60); $t = [int][Math]::Min(560 * $s, $a.Height - 60)
    $x0 = $a.X + 30; $y0 = $a.Y + 40; [W]::Place($h, $x0, $y0, $w, $t); [W]::SetForegroundWindow($h) | Out-Null; $r = [W]::Rect($h)
    $bar = [int](22 * $s); $max = [int]($r.Rr - (46 + 6 + 20) * $s)
    "scale $s, screens $([Windows.Forms.Screen]::AllScreens.Count), window $r"
    Check 'the parts: title, maximize, edges and corners' ([W]::Hit($h, $r.L + $w / 2, $r.T + $bar) -eq 2 -and [W]::Hit($h, $max, $r.T + $bar) -eq 9 -and [W]::Hit($h, $r.L + 1, $r.T + $t / 2) -eq 10 -and [W]::Hit($h, $r.Rr - 2, $r.T + $t / 2) -eq 11 -and [W]::Hit($h, $r.L + $w / 2, $r.T + 1) -eq 12 -and [W]::Hit($h, $r.Rr - 2, $r.B - 2) -eq 17) `
        "$([W]::Hit($h, $r.L + $w / 2, $r.T + $bar)) $([W]::Hit($h, $max, $r.T + $bar)) $([W]::Hit($h, $r.L + 1, $r.T + $t / 2)) $([W]::Hit($h, $r.Rr - 2, $r.T + $t / 2)) $([W]::Hit($h, $r.L + $w / 2, $r.T + 1)) $([W]::Hit($h, $r.Rr - 2, $r.B - 2))"
    [W]::Twice($r.L + $w / 2, $r.T + $bar); Check 'double click: maximized' ([W]::IsZoomed($h)); Shot 1-maximized
    $z = [W]::Rect($h); [W]::Twice($z.L + $z.W / 2, $z.T + $bar + 8); $n = [W]::Rect($h); Check 'double click: back to the same place' (-not [W]::IsZoomed($h) -and "$n" -eq "$r") "$n, was $r"
    [W]::Twice($r.L + $w / 2, $r.T + $bar); $z = [W]::Rect($h)
    # Pressed at 40% of the maximized title: it has to come down to its size, with the mouse still on the title.
    $px = $z.L + [int]($z.W * .4); $py = $a.Y + $bar; $qx = $px + 60; $qy = $py + 150
    [W]::To($px, $py); Start-Sleep -Milliseconds 200; [W]::Down(); [W]::Slide($px, $py, $px + 6, $py + 6); [W]::Slide($px + 6, $py + 6, $qx, $qy); Start-Sleep -Milliseconds 400
    $n = [W]::Rect($h); $on = ($qx - $n.L) / $n.W
    Check 'dragged while maximized: comes down to the size that it had' (-not [W]::IsZoomed($h) -and [Math]::Abs($n.W - $r.W) -le 2 -and [Math]::Abs($n.H - $r.H) -le 2) "$n, was $r"
    Check 'and the mouse stays on the title, in proportion' ($on -gt .2 -and $on -lt .7 -and $qy - $n.T -gt 0 -and $qy - $n.T -lt 45 * $s) "at $on, $($qy - $n.T) px down"; Shot 2-dragging
    [W]::Slide($qx, $qy, $qx + 50, $qy + 30); Start-Sleep -Milliseconds 200; $k = [W]::Rect($h); Check 'it follows the mouse without a jump' ([Math]::Abs($k.L - $n.L - 50) -le 2 -and [Math]::Abs($k.T - $n.T - 30) -le 2) "$n -> $k"; [W]::Up(); Start-Sleep -Milliseconds 600
    $n = [W]::Rect($h); [W]::Drag($n.L + $n.W / 2, $n.T + $bar, $n.L + $n.W / 2, $a.Y, 500); Check 'dragged to the top: maximized' ([W]::IsZoomed($h))
    # (By the first quarter of its title: the island may be over the middle.)
    [W]::Drag($a.X + $a.Width / 4, $a.Y + $bar, $a.X + $a.Width / 2, $a.Y + 200, 100)
    $edge = [Windows.Forms.SystemInformation]::VirtualScreen.X; $n = [W]::Rect($h)
    $side = [Windows.Forms.Screen]::AllScreens | Where-Object { $_.Bounds.X -eq $edge } | Select-Object -First 1; [W]::Drag($n.L + $n.W / 2, $n.T + $bar, $edge, $side.WorkingArea.Y + $side.WorkingArea.Height / 2, 700); [W]::Escape(); $n = [W]::Rect($h)
    Check 'dragged to the side: half of the screen' ([Math]::Abs($n.W - $side.WorkingArea.Width / 2) -lt 40 * $s -or [Math]::Abs($n.W - 820 * [W]::Scale($edge, 100)) -lt 4) "$n"; Shot 3-snapped
    [W]::Drag($n.L + $n.W / 2, $side.WorkingArea.Y + [int](22 * [W]::Scale($edge, 100)), $a.X + $a.Width / 2, $a.Y + 200, 300); $n = [W]::Rect($h); Check 'dragged out of the side: its size again' ([Math]::Abs($n.W - $w) -le 4 -and [Math]::Abs($n.H - $t) -le 4) "$n, was ${w}x$t"
    1..2 | ForEach-Object { [W]::Place($h, $x0, $y0, $w, $t) }; $n = [W]::Rect($h); $y =  $n.T + [int]($n.H / 2)
    [W]::Drag($n.Rr - 3, $y, $n.Rr - 43, $y, 50); $k = [W]::Rect($h); Check 'resized by the edge' ([Math]::Abs($k.L - $n.L) -le 1 -and [Math]::Abs($n.W - $k.W - 40) -le 3) "$n -> $k"
    $n = $k; [W]::Drag($n.Rr - 3, $n.B - 3, $n.Rr + 27, $n.B + 17, 50); $k = [W]::Rect($h); Check 'resized by the corner' ([Math]::Abs($k.W - $n.W - 30) -le 3 -and [Math]::Abs($k.H - $n.H - 20) -le 3) "$n -> $k"
    $n = $k; $mx = [int]($n.Rr - 72 * $s); [W]::To($mx - 60, $n.T + $bar); [W]::Slide($mx - 60, $n.T + $bar, $mx, $n.T + $bar); Start-Sleep -Milliseconds 1500; Shot 4-layouts; [W]::To($mx + 1, $n.T + $bar); [W]::Down(); [W]::Up(); Start-Sleep 1
    Check 'the button maximizes' ([W]::IsZoomed($h)); $z = [W]::Rect($h); $mx = [int]($z.Rr - (72 + 7) * $s); [W]::To($mx, $a.Y + $bar); Start-Sleep -Milliseconds 300; [W]::Down(); [W]::Up(); Start-Sleep 1; Check 'and restores' (-not [W]::IsZoomed($h))
    foreach ($o in [Windows.Forms.Screen]::AllScreens | Where-Object { -not $_.Primary }) {
        1..2 | ForEach-Object { [W]::Place($h, $x0, $y0, $w, $t) }; $r = [W]::Rect($h); [W]::Twice($r.L + $w / 2, $r.T + $bar)
        $tx = $o.WorkingArea.X + [int]($o.WorkingArea.Width / 2); $ty = $o.WorkingArea.Y + 200
        [W]::Drag($a.X + $a.Width / 4, $a.Y + $bar, $tx, $ty, 300); $n = [W]::Rect($h); $s2 = [W]::Scale($tx, $ty)
        Check "maximized, dragged to the other monitor (scale $s2)" (-not [W]::IsZoomed($h) -and $n.L -lt $tx -and $n.Rr -gt $tx -and $ty - $n.T -gt 0 -and $ty - $n.T -lt 45 * [Math]::Max([double]$s, [double]$s2) -and [Math]::Abs($n.W / $s2 - $r.W / $s) -lt 6) "$n, was $r; $tx,$ty zoomed $([W]::IsZoomed($h))"; Check 'what is inside fills it' ([W]::Hit($h, [int]($n.Rr - 72 * $s2), [int]($n.T + 22 * $s2)) -eq 9 -and [W]::Inside($h, $s2)); Shot 5-other-monitor
        [W]::Twice($tx, $n.T + [int](22 * $s2)); $z = [W]::Rect($h); Check 'maximized there' ([W]::IsZoomed($h) -and [Math]::Abs($z.L - $o.WorkingArea.X) -lt 12 * $s2) "$z"
        [W]::Drag($tx, $o.WorkingArea.Y + [int](22 * $s2), $a.X + $a.Width / 2, $a.Y + 200, 300); $n = [W]::Rect($h); Check 'and dragged back' (-not [W]::IsZoomed($h) -and [Math]::Abs($n.W - $r.W) -le 4 -and [Math]::Abs($n.H - $r.H) -le 4) "$n, was $r"
    }
} finally { [W]::Up(); if ($h) { [W]::PostMessage($h, 16, 0, 0) | Out-Null }; if (-not $child.WaitForExit(5000)) { $child.Kill() } }
"$script:bad failure(s)"; exit $script:bad
