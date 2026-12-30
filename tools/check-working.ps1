# What Vitra does, seen and used in this Windows: the mouse goes over the dock, opens the island, windows open and close,
# and what is on the screen is measured. In Windhawk's list, or loaded, isn't enough. It uses the mouse for two minutes.
# -Shots <folder>: a picture of each step. -Quick: only that everything is there, for after a restart. -Edge: only the island's edge.
param([string]$Shots = "$env:TEMP\vitra-shots", [switch]$Quick, [switch]$Edge)
$ErrorActionPreference = 'Stop'; $script:bad = 0
function Check($what, $ok, $more) { if ($ok) { "  ok    $what" } else { $script:bad++; "  FAIL  $what   $more" } }
Add-Type -ReferencedAssemblies System.Drawing, System.Windows.Forms @'
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Imaging; using System.IO; using System.Text; using System.Threading; using System.Runtime.InteropServices; using System.Windows.Forms;
public static class V {
  delegate bool E(IntPtr h, IntPtr l); public struct R { public int L, T, Rr, B; public int W { get { return Rr - L; } } public int H { get { return B - T; } } }
  [DllImport("user32.dll")] static extern bool EnumWindows(E e, IntPtr l); [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h); [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out R r);
  [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n); [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
  [DllImport("user32.dll")] static extern void keybd_event(byte k, byte s, uint f, IntPtr e); [DllImport("user32.dll")] static extern void mouse_event(uint f, int x, int y, uint d, IntPtr e); [DllImport("user32.dll")] static extern bool SetProcessDpiAwarenessContext(IntPtr c);
  [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int H, uint f); [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h); [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l); [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
  [DllImport("user32.dll")] static extern IntPtr LoadCursor(IntPtr i, IntPtr n); [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr LoadCursorFromFile(string f); [DllImport("user32.dll")] static extern bool DrawIconEx(IntPtr dc, int x, int y, IntPtr i, int w, int h, uint s, IntPtr b, uint f);
  [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p); public static uint Of(IntPtr h) { uint p; GetWindowThreadProcessId(h, out p); return p; }
  public static void Aware() { SetProcessDpiAwarenessContext(new IntPtr(-4)); }
  public static R Rect(IntPtr h) { R r; GetWindowRect(h, out r); return r; }
  public static List<IntPtr> Find(string cls, string title) { var o = new List<IntPtr>(); EnumWindows((h, l) => { if (IsWindowVisible(h)) { var a = new StringBuilder(200); GetClassName(h, a, 200); var b = new StringBuilder(200); GetWindowText(h, b, 200); if ((cls == "" || a.ToString() == cls) && (title == "" || b.ToString() == title) && Rect(h).W > 1) o.Add(h); } return true; }, IntPtr.Zero); return o; }
  public static void Keys(params byte[] k) { foreach (var x in k) keybd_event(x, 0, 0, IntPtr.Zero); Array.Reverse(k); foreach (var x in k) keybd_event(x, 0, 2, IntPtr.Zero); Thread.Sleep(300); }
  public static void To(int x, int y) { var v = SystemInformation.VirtualScreen; mouse_event(0xC001, (int)(((long)(x - v.X) * 65536 + v.Width / 2) / v.Width), (int)(((long)(y - v.Y) * 65536 + v.Height / 2) / v.Height), 0, IntPtr.Zero); Thread.Sleep(25); }
  public static void Slide(int x, int y, int x2, int y2) { for (int i = 1; i <= 20; i++) To(x + (x2 - x) * i / 20, y + (y2 - y) * i / 20); }
  public static void Click() { mouse_event(2, 0, 0, 0, IntPtr.Zero); Thread.Sleep(70); mouse_event(4, 0, 0, 0, IntPtr.Zero); Thread.Sleep(100); }
  public static Bitmap Grab(int x, int y, int w, int h) { var b = new Bitmap(w, h, PixelFormat.Format32bppArgb); using (var g = Graphics.FromImage(b)) g.CopyFromScreen(x, y, 0, 0, b.Size); return b; }
  static byte[] Bytes(Bitmap b) { var d = b.LockBits(new Rectangle(0, 0, b.Width, b.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb); var o = new byte[d.Stride * b.Height]; Marshal.Copy(d.Scan0, o, 0, o.Length); b.UnlockBits(d); return o; }
  /// Percent of the points that changed.
  public static double Diff(Bitmap a, Bitmap b) { var p = Bytes(a); var q = Bytes(b); int n = 0; for (int i = 0; i < p.Length; i += 4) if (Math.Abs(p[i] - q[i]) + Math.Abs(p[i + 1] - q[i + 1]) + Math.Abs(p[i + 2] - q[i + 2]) > 36) n++; return Math.Round(n * 400.0 / p.Length, 2); }
  public static double[] Mean(Bitmap a) { var p = Bytes(a); double r = 0, g = 0, b = 0; for (int i = 0; i < p.Length; i += 4) { b += p[i]; g += p[i + 1]; r += p[i + 2]; } double n = p.Length / 4; return new[] { r / n, g / n, b / n }; }
  /// Difference between the background (the commonest gray) and the farthest one that at least 0.15% of the points have: the text.
  public static int Contrast(Bitmap a) { var p = Bytes(a); var c = new int[256]; for (int i = 0; i < p.Length; i += 4) c[(p[i] + p[i + 1] * 2 + p[i + 2]) / 4]++; int bg = 0; for (int i = 0; i < 256; i++) if (c[i] > c[bg]) bg = i; int least = p.Length / 4 * 15 / 10000, lo = 0, hi = 255, n = 0; while ((n += c[lo]) < least) lo++; n = 0; while ((n += c[hi]) < least) hi--; return Math.Max(bg - lo, hi - bg); }
  /// Where something isn't black, in a picture with a black background: the island.
  public static R Lit(Bitmap a) { var p = Bytes(a); var o = new R { L = 99999, T = 99999, Rr = -1, B = -1 }; for (int y = 0; y < a.Height; y++) for (int x = 0; x < a.Width; x++) { int i = (y * a.Width + x) * 4; if (p[i] + p[i + 1] + p[i + 2] > 24) { o.L = Math.Min(o.L, x); o.T = Math.Min(o.T, y); o.Rr = Math.Max(o.Rr, x + 1); o.B = Math.Max(o.B, y + 1); } } return o; }
  /// The same without what is under it (a panel, a tip, the cursor's trail): from its top, as tall as its left end goes without a gap.
  public static R Body(Bitmap a) { var r = Lit(a); if (r.Rr - r.L < 40) return r; using (var top = a.Clone(new Rectangle(0, 0, a.Width, Math.Min(a.Height, r.T + 16)), a.PixelFormat)) { var t = Lit(top); r.L = t.L; r.Rr = t.Rr; }
    int w = Math.Min(30, a.Width - r.L); using (var e = a.Clone(new Rectangle(r.L, 0, w, a.Height), a.PixelFormat)) { var p = Bytes(e); int y = Lit(e).T; r.T = y; for (; y < a.Height; y++) { bool lit = false; for (int x = 0; x < w && !lit; x++) { int i = (y * w + x) * 4; lit = p[i] + p[i + 1] + p[i + 2] > 24; } if (!lit) break; } r.B = y; } return r; }
  static double At(byte[] p, int w, int h, double x, double y) { x -= .5; y -= .5; int a = (int)Math.Floor(x), b = (int)Math.Floor(y); double u = x - a, v = y - b, o = 0; for (int j = 0; j < 2; j++) for (int i = 0; i < 2; i++) { int cx = Math.Max(0, Math.Min(w - 1, a + i)), cy = Math.Max(0, Math.Min(h - 1, b + j)), k = (cy * w + cx) * 4; o += (i == 0 ? 1 - u : u) * (j == 0 ? 1 - v : v) * (p[k] + p[k + 1] + p[k + 2]) / 3.0; } return o; }
  /// The round end of a pill, from its top to its bottom: how much the line stands out from what is on each side of it, and how far from round it is.
  /// Over black, all the light across the line: a thin line that falls between two points has half of the brightness in each, and is as bright.
  /// { least, most, farthest from the circle }, and in `all` each point's.
  public static double[] End(Bitmap a, R r, bool right, double s, List<double> all) { var p = Bytes(a); double rad = r.H / 2.0, cy = r.T + rad, cx = right ? r.Rr - rad : r.L + rad, least = 999, most = 0, off = 0; for (int t = -84; t <= 84; t += 4) { double c = Math.Cos(t * Math.PI / 180) * (right ? 1 : -1), n = Math.Sin(t * Math.PI / 180), top = 0, at = 0, low = 999, light = 0, back = At(p, a.Width, a.Height, cx + c * (rad - 5 * s), cy + n * (rad - 5 * s)); for (double d = -2.5 * s; d <= 1.5; d += .25) { double z = At(p, a.Width, a.Height, cx + c * (rad + d), cy + n * (rad + d)); light += (d < -.5 * s ? z - back : z) * .25; if (z > top) { top = z; at = d; } low = Math.Min(low, z); } double ins = At(p, a.Width, a.Height, cx + c * (rad - 5 * s), cy + n * (rad - 5 * s)), o = At(p, a.Width, a.Height, cx + c * (rad + 3 * s), cy + n * (rad + 3 * s)); double stands = Math.Max(top - Math.Max(ins, o), Math.Min(ins, o) - low); stands = Math.Max(stands, Math.Abs(ins - o)); if (o < 6) { stands = light; off = Math.Max(off, Math.Abs(at + .5 * s)); } all.Add(stands); least = Math.Min(least, stands); most = Math.Max(most, stands); } return new[] { Math.Round(least, 1), Math.Round(most, 1), Math.Round(off, 2) }; }
  /// Its left and right sides and its bottom, while it changes size: the least that the line stands out there. At heights where the island
  /// has no icon or text (which for a moment go past the edge as it grows): the first thing found there from outside is the line.
  public static double Sides(Bitmap a, R r) { var p = Bytes(a); double least = 999; foreach (double y in new[] { r.T + r.H * .13, r.B - r.H * .13 }) foreach (bool right in new[] { false, true }) { int e = -1; for (int i = 0; i < a.Width / 2 && e < 0; i++) { int x = right ? r.Rr + 2 - i : r.L - 2 + i; if (At(p, a.Width, a.Height, x + .5, y) > 8) e = x; } if (e < 0) return 0; double top = 0, low = 999; for (double d = 0; d < 3; d += .25) top = Math.Max(top, At(p, a.Width, a.Height, e + .5 + (right ? -d : d), y)); for (double d = 3; d < 8; d += .5) low = Math.Min(low, At(p, a.Width, a.Height, e + .5 + (right ? -d : d), y)); least = Math.Min(least, top - low); }
    // (Below, in three places, and the middle one counts: the ring of a click may be over one of them.)
    var under = new double[3]; for (int k = 0; k < 3; k++) { double q = 0, x = r.L + r.W * (.3 + .2 * k); for (double d = 0; d < 3; d += .25) q = Math.Max(q, At(p, a.Width, a.Height, x, r.B - d)); under[k] = q - At(p, a.Width, a.Height, x, r.B - 6); }
    Array.Sort(under); return Math.Round(Math.Min(least, under[1]), 1); }
  public static void Save(string f) { var b = SystemInformation.VirtualScreen; using (var i = Grab(b.X, b.Y, b.Width, b.Height)) i.Save(f); }
  /// How different two cursors are (0 to 100), whatever their sizes: each one cut to what it draws.
  public static double Unlike(Bitmap a, Bitmap b) { return Diff(Cut(a), Cut(b)); }
  static Bitmap Cut(Bitmap a) { var p = Bytes(a); int l = 999, t = 999, r = 0, m = 0; for (int y = 0; y < a.Height; y++) for (int x = 0; x < a.Width; x++) { int i = (y * a.Width + x) * 4; if (Math.Abs(p[i] - 128) + Math.Abs(p[i + 1] - 128) + Math.Abs(p[i + 2] - 128) > 60) { l = Math.Min(l, x); t = Math.Min(t, y); r = Math.Max(r, x + 1); m = Math.Max(m, y + 1); } } var o = new Bitmap(24, 24, PixelFormat.Format32bppArgb); if (r > l) using (var g = Graphics.FromImage(o)) { g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear; g.DrawImage(a, new Rectangle(0, 0, 24, 24), new Rectangle(l, t, r - l, m - t), GraphicsUnit.Pixel); } return o; }
  public static Bitmap Arrow(string file) { var b = new Bitmap(48, 48, PixelFormat.Format32bppArgb); using (var g = Graphics.FromImage(b)) { g.Clear(Color.Gray); var dc = g.GetHdc(); DrawIconEx(dc, 0, 0, string.IsNullOrEmpty(file) ? LoadCursor(IntPtr.Zero, new IntPtr(32512)) : LoadCursorFromFile(file), 0, 0, 0, IntPtr.Zero, 3); g.ReleaseHdc(dc); } return b; }
}
'@
[V]::Aware(); New-Item -ItemType Directory -Force $Shots | Out-Null
$scr = [Windows.Forms.Screen]::PrimaryScreen.Bounds; $mid = $scr.X + $scr.Width / 2; $k = 0
function Shot($n) { $script:k++; [V]::Save("$Shots\$('{0:00}' -f $script:k)-$n.png") }
function Wait($s, [scriptblock]$what) { for ($i = 0; $i -lt $s * 4; $i++) { if (& $what) { return $true }; Start-Sleep -Milliseconds 250 }; $false }
function Modules { @(Get-Process explorer -ErrorAction SilentlyContinue | ForEach-Object { $_.Modules } | ForEach-Object ModuleName) }

# The island's edge: a continuous line, the same on both round ends, over any color; also while it opens.
function Edge {
    $f = New-Object Windows.Forms.Form; $f.FormBorderStyle = 'None'; $f.StartPosition = 'Manual'; $f.ShowInTaskbar = $false; $f.BackColor = 'Black'
    # (Not the whole width: under a big window the island may hide.)
    $w = [int][Math]::Min(1100, $scr.Width * .75); $x = [int]($mid - $w / 2); $y = $scr.Y; $f.Bounds = New-Object Drawing.Rectangle $x, $y, $w, 300; $f.Show(); $f.TopMost = $true; $f.TopMost = $false; $s = [V]::Grab(1, 1, 1, 1).HorizontalResolution / 96
    [V]::To($mid, 280); [Windows.Forms.Application]::DoEvents(); Start-Sleep 2; $r = [V]::Lit([V]::Grab($x, $y, $w, 100)); $ix = [int]($x + ($r.L + $r.Rr) / 2) # (wherever somebody dragged it to)
    [V]::Slide($ix, 200, $ix, 1); Start-Sleep 1; [V]::To($ix, 14) # (it stays open while the mouse is there)
    $see = { $f.BackColor = $args[0]; $f.Refresh(); [Windows.Forms.Application]::DoEvents(); Start-Sleep -Milliseconds 900; ,[V]::Grab($x, $y, $w, 100) }
    Start-Sleep 2; $a = & $see 'Black'; $r = [V]::Body($a)
    "  info  island $($r.L),$($r.T) $($r.W)x$($r.H), scale $s"
    foreach ($c in 'Black', 'MidnightBlue', 'White', 'Orange', 'Gray') {
        $a = & $see $c; $l = New-Object 'Collections.Generic.List[double]'; $q = New-Object 'Collections.Generic.List[double]'
        $left = [V]::End($a, $r, $false, $s, $l); $right = [V]::End($a, $r, $true, $s, $q); $apart = 0; for ($i = 0; $i -lt $l.Count; $i++) { $apart += [Math]::Abs($l[$i] - $q[$i]) / $l.Count } # (on average: a single point depends on how the line falls between two of the screen's)
        $m = "left $($left[0])-$($left[1]), right $($right[0])-$($right[1]), $([Math]::Round($apart, 1)) apart, $([Math]::Max($left[2], $right[2])) px from round"
        Check "the island's edge over ${c}: whole, and the same on both ends" ([Math]::Min($left[0], $right[0]) -ge 14 -and $apart -le 14) $m; "        $m"
        if ($c -eq 'Black') { Check 'and its ends are round' ([Math]::Max($left[2], $right[2]) -le 1.2) $m; Check 'the line is even' ([Math]::Min($left[0], $right[0]) -ge .5 * [Math]::Max($left[1], $right[1])) $m }
        $k0 = New-Object Drawing.Rectangle ([Math]::Max(0, $r.L - 8)), 0, 60, ([Math]::Min(100, $r.B + 8)); $k1 = New-Object Drawing.Rectangle ($r.Rr - 52), 0, 60, $k0.Height
        $both = New-Object Drawing.Bitmap 976, ($k0.Height * 8); $g = [Drawing.Graphics]::FromImage($both); $g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'
        $g.DrawImage($a, (New-Object Drawing.Rectangle 0, 0, 480, $both.Height), $k0, 'Pixel'); $g.DrawImage($a, (New-Object Drawing.Rectangle 496, 0, 480, $both.Height), $k1, 'Pixel'); $g.Dispose(); $both.Save("$Shots\edge-$c.png")
    }
    # While it opens and closes.
    $f.BackColor = 'Black'; $f.Refresh(); [V]::To($mid, 280); Start-Sleep 2; $frames = @(); [V]::Slide($ix, 200, $ix, 1); for ($i = 0; $i -lt 22; $i++) { $frames += [V]::Grab($x, $y, $w, 300); Start-Sleep -Milliseconds 12 }; $btn = @(-99, -60, -130, 60)
    foreach ($dx in $btn) { [V]::Slide($ix, 20, $ix + $dx, 21); [V]::Click(); for ($i = 0; $i -lt 22; $i++) { $frames += [V]::Grab($x, $y, $w, 300); Start-Sleep -Milliseconds 12 }; if ([V]::Find('VitraIslandPanel', '').Count) { break } }
    [V]::Keys(27); [V]::To($mid, $scr.Bottom - 200); for ($i = 0; $i -lt 22; $i++) { $frames += [V]::Grab($x, $y, $w, 300); Start-Sleep -Milliseconds 12 }
    # (A panel opens right against it, with no gap: it is never taller than when it is open.)
    # (The glass and what is on it are two windows: a picture may be taken between one and the other. One or two of them, and never more.)
    $least = 999; $n = 0; $few = 0; $worst = $null; foreach ($b in $frames) { $q = [V]::Body($b); if ($q.H -gt $r.H) { $q.B = $q.T + $r.H }; if ($q.W -gt 80 -and $q.H -gt 20) { $n++; $v = [V]::Sides($b, $q); if ($v -lt 8) { $few++ }; if ($v -lt $least) { $least = $v; $worst = $b } } }
    if ($worst) { $worst.Save("$Shots\edge-worst-moving.png") }; Check 'and it stays there while the island opens and closes' ($n -gt 10 -and $few -le 2) "$few of $n pictures without it, $least at least"; "        $least at least, in $n pictures ($few under 8)"
    $f.Close()
}
if ($Edge) { Edge; "$script:bad failure(s)"; exit $script:bad }
$names = 'dock', 'island', 'animations', 'glass'
$all = Wait 90 { $m = Modules; -not ($names | Where-Object { -not ($m -like "local@vitra-${_}_*") }) }
Check 'Explorer has the four mods' $all "it has: $((Modules) -match 'vitra|windhawk')"
Check 'the island is there' (Wait 30 { [V]::Find('VitraIslandIsland', '').Count -gt 0 })
Check 'the widget is there' (Wait 40 { [V]::Find('', 'MuteFlow').Count -gt 0 })
Check 'the app is running' ([bool](Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" | Where-Object { $_.CommandLine -like '*\Vitra\Vitra.ps1*' }))
$arrow = { [Environment]::ExpandEnvironmentVariables((Get-ItemProperty 'HKCU:\Control Panel\Cursors').Arrow) }
# (What is drawn now is Vitra's file, and not Windows' arrow. The sizes may not be the same: this program and the cursor each have theirs.)
$unlike = { $f = & $arrow; if (Test-Path $f) { $now = [V]::Arrow($null); [V]::Unlike($now, [V]::Arrow($f)); [V]::Unlike($now, [V]::Arrow("$env:WINDIR\Cursors\aero_arrow.cur")) } else { 100; 0 } }
$ok = Wait 20 { $u = & $unlike; (& $arrow) -like '*\Vitra\Cursors\*' -and $u[1] -gt 15 -and $u[0] -lt $u[1] / 2 }; $u = & $unlike
$both = New-Object Drawing.Bitmap 144, 48; $g = [Drawing.Graphics]::FromImage($both); $n = 0; foreach ($c in $null, (& $arrow), "$env:WINDIR\Cursors\aero_arrow.cur") { $g.DrawImage([V]::Arrow($c), $n, 0, 48, 48); $n += 48 }; $g.Dispose(); $both.Save("$Shots\cursor.png")
Check 'the arrow is Vitra''s' $ok "$(& $arrow)"; "        $($u[0])% unlike Vitra's, $($u[1])% unlike Windows'"
Check 'Windhawk''s window isn''t open' (-not (Get-Process | Where-Object { $_.Path -like "*\Windhawk\UI\*" }))
if (-not ($had = Get-ItemProperty HKLM:\SOFTWARE\Vitra).NotLoaded) { "  ok    nothing reported as missing" } else { Check 'nothing reported as missing' $false "$($had.NotLoaded)" }
if ($Quick) { [V]::To($mid, $scr.Height / 2); Start-Sleep 2; Shot 'after-restart' }
else {
[V]::To($mid, $scr.Height / 2); [V]::Keys(0x5B, 0x4D); Start-Sleep 4; Shot 'desktop'

# The dock: hidden, it comes when the mouse touches the edge, with a wave where the mouse is.
$dock = { [V]::Grab($mid - 260, $scr.Bottom - 80, 520, 76) }
$a = & $dock; Start-Sleep 1; $still = [V]::Diff($a, (& $dock)); [V]::Slide($mid - 60, $scr.Bottom - 200, $mid - 20, $scr.Bottom - 1); Start-Sleep -Milliseconds 900; [V]::Slide($mid - 20, $scr.Bottom - 1, $mid - 20, $scr.Bottom - 24); [V]::Slide($mid - 20, $scr.Bottom - 24, $mid, $scr.Bottom - 24); Start-Sleep -Milliseconds 900
$wave = [V]::Diff($a, (& $dock)); Check 'the dock rises under the mouse' ($wave -gt 8 -and $wave -gt $still * 2) "$wave% changed, $still% by itself"; Shot 'dock'
# (The clock is in the row: without it the dock is shorter.)
$own = 'HKCU:\Software\Vitra\Dock'; $had = (Get-ItemProperty $own).'elements.clock'; Set-ItemProperty $own 'elements.clock' '0'; Start-Sleep 3; $no = & $dock; Set-ItemProperty $own 'elements.clock' '1'; Start-Sleep 3; $clock = [V]::Diff($no, (& $dock)); Shot 'dock-clock'
Check 'the clock comes to the dock' ($clock -gt 8) "$clock% changed"; if ($null -eq $had) { Remove-ItemProperty $own 'elements.clock' } else { Set-ItemProperty $own 'elements.clock' $had }
$corner = [V]::Mean([V]::Grab($scr.X + 2, $scr.Bottom - 40, 40, 36)); $b1 = [V]::Grab($scr.X, $scr.Bottom - 80, 200, 76); [V]::To($mid, $scr.Height / 2)
# (Who already had Windhawk keeps its little window of tasks: it asks for attention, and Windows keeps a hidden taskbar open until it closes.)
$back = Wait 5 { [V]::Diff($a, (& $dock)) -lt $wave / 2 }
if (-not $back -and (Get-ItemProperty HKLM:\SOFTWARE\Windhawk\Settings -ErrorAction SilentlyContinue).ModTasksDialogDelay -ne 600000) { '  info  still there after 5 s, with the Windhawk of who uses this computer: waiting for its window of tasks'; $t = Get-Date; $null = Wait 420 { -not [V]::Find('', 'Mod tasks in progress - Windhawk').Count }; "  info  it closed after $([int]((Get-Date) - $t).TotalSeconds) s"; $back = Wait 20 { [V]::Diff($a, (& $dock)) -lt $wave / 2 } }
Check 'and goes back' $back

# The island: opens with the mouse, and its button opens the control center.
$top = { [V]::Grab($mid - 200, $scr.Y, 400, 44) }; $a = & $top; [V]::Slide($mid, 200, $mid, 4); Start-Sleep 2; $open = [V]::Diff($a, (& $top)); Check 'the island opens with the mouse' ($open -gt 25) "$open%"; Shot 'island'
$panel = $false
foreach ($dx in -99, -60, -130, 60) { [V]::Slide($mid, 20, $mid + $dx, 21); [V]::Click(); if (Wait 3 { [V]::Find('VitraIslandPanel', '').Count -gt 0 }) { $panel = $true; break } }
Start-Sleep 1; Check 'the control center opens' $panel; Shot 'control-center'; [V]::Keys(27); [V]::To($mid, $scr.Height * .8); [V]::Click(); Start-Sleep 2; Edge

# The windows: glass, animations, and texts that can be read, with light apps, dark ones, and a dark taskbar with light apps.
$theme = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize'; $was = Get-ItemProperty $theme
$form = New-Object Windows.Forms.Form; $form.FormBorderStyle = 'None'; $form.StartPosition = 'Manual'; $form.Bounds = New-Object Drawing.Rectangle ($mid - 420), 90, 840, ($scr.Height - 260); $form.ShowInTaskbar = $false; $form.BackColor = 'Red'; $form.Show(); [Windows.Forms.Application]::DoEvents()
foreach ($mode in @(@('light', 1, 1), @('mixed', 1, 0), @('dark', 0, 0))) {
    Set-ItemProperty $theme AppsUseLightTheme $mode[1] -Type DWord; Set-ItemProperty $theme SystemUsesLightTheme $mode[2] -Type DWord; Start-Sleep 2
    # (The first time that a program opens, Windhawk may still be getting to know Windows' files for it: its little window says so. Not counted.)
    $t = Get-Date; $p = Start-Process winver.exe -PassThru
    $up = Wait 240 { @([V]::Find('#32770', '') | Where-Object { [V]::Of($_) -eq $p.Id }).Count -gt 0 -and -not [V]::Find('', 'Mod tasks in progress - Windhawk').Count }
    "  info  $($mode[0]): the first opening took $([int]((Get-Date) - $t).TotalSeconds) s"; if (-not $up) { Check "$($mode[0]): a window opens" $false; Shot 'no-window' }; Stop-Process $p -ErrorAction SilentlyContinue; Start-Sleep 2
    # (While Windhawk gets to know Windows' files, a program opens before its mods are in it, and its window of tasks may not say so: opened again, for up to two minutes. How long it took is told.)
    $end = $t.AddSeconds(120); $turn = 0
    while ($true) {
        $turn++; $p = Start-Process winver.exe -PassThru; $ghost = $false; $h = [IntPtr]::Zero
        for ($i = 0; $i -lt 200; $i++) {
            foreach ($x in [V]::Find('#32770', '')) { if ([V]::Of($x) -eq $p.Id) { $h = $x } }
            if (-not $ghost -and [V]::Find('Static', '').Count) { $ghost = $true; Shot "animation" }
            if ($h -ne 0 -and $i -gt 60) { break }; Start-Sleep -Milliseconds 15
        }
        if ($h -eq 0) { break }
        [V]::SetWindowPos($h, 0, $mid - 220, 150, 0, 0, 5) | Out-Null; [V]::SetForegroundWindow($h) | Out-Null; Start-Sleep 1; $r = [V]::Rect($h)
        $bar = { $form.BackColor = $args[0]; $form.Refresh(); [Windows.Forms.Application]::DoEvents(); Start-Sleep -Milliseconds 900; ,[V]::Mean([V]::Grab($r.L + $r.W / 2, $r.T + 6, 60, 14)) }
        $red = & $bar 'Red'; $blue = & $bar 'Blue'; $see = [Math]::Max([Math]::Abs($red[0] - $blue[0]), [Math]::Abs($red[2] - $blue[2]))
        if ($ghost -and $see -gt 8 -or (Get-Date) -gt $end) { break }
        [V]::PostMessage($h, 16, 0, 0) | Out-Null; Start-Sleep 6
    }
    if ($h -eq 0) { Check "$($mode[0]): a window opens" $false; continue }
    "  info  $($mode[0]): animation $ghost and glass $($see -gt 8) at opening $turn, after $([int]((Get-Date) - $t).TotalSeconds) s"
    if ($mode[0] -eq 'light') { Check 'the windows'' own animation runs' $ghost }
    Check "$($mode[0]): what is behind shows through the glass" ($see -gt 8) "$see (red $red, blue $blue)"
    $form.BackColor = 'Gray'; $form.Refresh(); [Windows.Forms.Application]::DoEvents(); Start-Sleep -Milliseconds 800
    $text = [V]::Contrast([V]::Grab($r.L + 60, $r.T + 140, $r.W - 90, $r.H - 210)); Check "$($mode[0]): the text can be read" ($text -gt 90) "$text of 255"; Shot "window-$($mode[0])"
    [V]::PostMessage($h, 16, 0, 0) | Out-Null; Start-Sleep 1
}
foreach ($n in 'AppsUseLightTheme', 'SystemUsesLightTheme') { if ($null -ne $was.$n) { Set-ItemProperty $theme $n $was.$n } else { Remove-ItemProperty $theme $n } }
$form.Close(); Start-Sleep 2

# MuteFlow: a click on the widget turns the sound output off, and another one turns it on.
$say = { & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File "$env:ProgramFiles\Vitra\Vitra.ps1" --diag "$env:TEMP\diag.txt"; Get-Content "$env:TEMP\diag.txt" | Where-Object { $_ -like 'widget*' } }
$w = [V]::Rect([V]::Find('', 'MuteFlow')[0]); $first = & $say; "  info  $first"
if ("$first" -match '= (Active|Muted|Mixed)' -and (Get-CimInstance Win32_SoundDevice)) {
    [V]::Slide($w.L - 40, $w.T, $w.L + $w.W / 2, $w.T + $w.H / 3); [V]::Click(); Start-Sleep 3; $second = & $say; Shot 'muted'; Check 'the widget turns the sound off' ("$second" -ne "$first") "$second"
    [V]::To($w.L - 90, $w.T); Start-Sleep 1; [V]::Slide($w.L - 40, $w.T, $w.L + $w.W / 2, $w.T + $w.H / 3); [V]::Click(); Start-Sleep 3; Check 'and on again' ("$(& $say)" -eq "$first")
} else { '  info  no sound output here: MuteFlow isn''t clicked' }

# The center, as somebody would open it.
Start-Process "$env:ProgramData\Microsoft\Windows\Start Menu\Programs\Vitra.lnk"
$ok = Wait 40 { @([V]::Find('', 'Vitra') | Where-Object { [V]::Rect($_).W -gt 600 }).Count -gt 0 }; Check 'the center opens' $ok; Start-Sleep 3; Shot 'center'
if ($ok) { $c = [V]::Rect((@([V]::Find('', 'Vitra') | Where-Object { [V]::Rect($_).W -gt 600 }))[0]); Check 'whole on the screen' ($c.L -ge $scr.X -and $c.T -ge $scr.Y -and $c.Rr -le $scr.Right -and $c.B -le $scr.Bottom) "$($c.L),$($c.T) $($c.W)x$($c.H)" }
}

# The Snipping Tool, with what Vitra adds to it. (Told and not judged: which Snipping Tool each Windows has, and whether it already records, isn't up to Vitra.)
$tool = Get-AppxPackage Microsoft.ScreenSketch -ErrorAction SilentlyContinue
if ($tool) {
    try {
        Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes; $ae = [Windows.Automation.AutomationElement]
        [V]::Keys(0x5B, 0x4D); Start-Sleep 2; Start-Process 'ms-screenclip:?type=recording'; Start-Sleep 8
        $mine = Wait 20 { foreach ($q in @(Get-Process SnippingTool -ErrorAction SilentlyContinue)) { foreach ($w in $ae::RootElement.FindAll('Children', (New-Object Windows.Automation.PropertyCondition($ae::ProcessIdProperty, $q.Id)))) { if ($w.FindFirst('Descendants', (New-Object Windows.Automation.PropertyCondition($ae::AutomationIdProperty, 'VitraMarkup')))) { return $true } } }; $false }
        $in = [bool](Get-Process SnippingTool -ErrorAction SilentlyContinue | ForEach-Object { $_.Modules } | Where-Object { $_.ModuleName -like '*vitra-capture*' })
        "  info  Snipping Tool $($tool.Version): Vitra is in it $in, markup button for videos $mine"; Shot 'capture'; [V]::Keys(27); Start-Sleep 1; [V]::Keys(27); Start-Sleep 1; Get-Process SnippingTool -ErrorAction SilentlyContinue | Stop-Process -Force; Start-Sleep 1
    } catch { "  info  Snipping Tool $($tool.Version): $_" }
}
"$script:bad failure(s)"; exit $script:bad
