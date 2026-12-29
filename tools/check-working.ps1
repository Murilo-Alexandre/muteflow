# What Vitra does, seen and used in this Windows: the mouse goes over the dock, opens the island, windows open and close,
# and what is on the screen is measured. In Windhawk's list, or loaded, isn't enough. It uses the mouse for two minutes.
# -Shots <folder>: a picture of each step. -Quick: only that everything is there, for after a restart.
param([string]$Shots = "$env:TEMP\vitra-shots", [switch]$Quick)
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
  public static void Save(string f) { var b = SystemInformation.VirtualScreen; using (var i = Grab(b.X, b.Y, b.Width, b.Height)) i.Save(f); }
  public static Bitmap Arrow(string file) { var b = new Bitmap(48, 48, PixelFormat.Format32bppArgb); using (var g = Graphics.FromImage(b)) { g.Clear(Color.Gray); var dc = g.GetHdc(); DrawIconEx(dc, 0, 0, file == null ? LoadCursor(IntPtr.Zero, new IntPtr(32512)) : LoadCursorFromFile(file), 0, 0, 0, IntPtr.Zero, 3); g.ReleaseHdc(dc); } return b; }
}
'@
[V]::Aware(); New-Item -ItemType Directory -Force $Shots | Out-Null
$scr = [Windows.Forms.Screen]::PrimaryScreen.Bounds; $mid = $scr.X + $scr.Width / 2; $k = 0
function Shot($n) { $script:k++; [V]::Save("$Shots\$('{0:00}' -f $script:k)-$n.png") }
function Wait($s, [scriptblock]$what) { for ($i = 0; $i -lt $s * 4; $i++) { if (& $what) { return $true }; Start-Sleep -Milliseconds 250 }; $false }
function Modules { @(Get-Process explorer -ErrorAction SilentlyContinue | ForEach-Object { $_.Modules } | ForEach-Object ModuleName) }
$names = 'dock', 'island', 'animations', 'glass'
$all = Wait 90 { $m = Modules; -not ($names | Where-Object { -not ($m -like "local@vitra-${_}_*") }) }
Check 'Explorer has the four mods' $all "it has: $((Modules) -match 'vitra|windhawk')"
Check 'the island is there' (Wait 30 { [V]::Find('VitraIslandIsland', '').Count -gt 0 })
Check 'the widget is there' (Wait 40 { [V]::Find('', 'MuteFlow').Count -gt 0 })
Check 'the app is running' ([bool](Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" | Where-Object { $_.CommandLine -like '*\Vitra\Vitra.ps1*' }))
$arrow = { [Environment]::ExpandEnvironmentVariables((Get-ItemProperty 'HKCU:\Control Panel\Cursors').Arrow) }
Check 'the arrow is Vitra''s' (Wait 20 { $f = & $arrow; $f -like '*\Vitra\Cursors\*' -and (Test-Path $f) -and [V]::Diff([V]::Arrow($null), [V]::Arrow($f)) -lt 2 -and [V]::Diff([V]::Arrow($null), [V]::Arrow("$env:WINDIR\Cursors\aero_arrow.cur")) -gt 2 }) "$(& $arrow)"
Check 'Windhawk''s window isn''t open' (-not (Get-Process | Where-Object { $_.Path -like "*\Windhawk\UI\*" }))
if (-not ($had = Get-ItemProperty HKLM:\SOFTWARE\Vitra).NotLoaded) { "  ok    nothing reported as missing" } else { Check 'nothing reported as missing' $false "$($had.NotLoaded)" }
if ($Quick) { [V]::To($mid, $scr.Height / 2); Start-Sleep 2; Shot 'after-restart' }
else {
[V]::To($mid, $scr.Height / 2); [V]::Keys(0x5B, 0x4D); Start-Sleep 4; Shot 'desktop'

# The dock: a wave where the mouse is.
$dock = { [V]::Grab($mid - 260, $scr.Bottom - 80, 520, 76) }
$a = & $dock; Start-Sleep 1; $still = [V]::Diff($a, (& $dock)); [V]::Slide($mid - 60, $scr.Bottom - 200, $mid - 20, $scr.Bottom - 24); [V]::Slide($mid - 20, $scr.Bottom - 24, $mid, $scr.Bottom - 24); Start-Sleep -Milliseconds 900
$wave = [V]::Diff($a, (& $dock)); Check 'the dock rises under the mouse' ($wave -gt 8 -and $wave -gt $still * 2) "$wave% changed, $still% by itself"; Shot 'dock'
$corner = [V]::Mean([V]::Grab($scr.X + 2, $scr.Bottom - 40, 40, 36)); $b1 = [V]::Grab($scr.X, $scr.Bottom - 80, 200, 76); [V]::To($mid, $scr.Height / 2); Start-Sleep 1
Check 'and goes back' ([V]::Diff($a, (& $dock)) -lt $wave / 2)

# The island: opens with the mouse, and its button opens the control center.
$top = { [V]::Grab($mid - 200, $scr.Y, 400, 44) }; $a = & $top; [V]::Slide($mid, 200, $mid, 4); Start-Sleep 2; $open = [V]::Diff($a, (& $top)); Check 'the island opens with the mouse' ($open -gt 25) "$open%"; Shot 'island'
$r = [V]::Rect([V]::Find('VitraIslandIsland', '')[0]); $panel = $false
foreach ($dx in -99, -60, -130, 60) { [V]::Slide($mid, 20, $mid + $dx, 21); [V]::Click(); if (Wait 3 { [V]::Find('VitraIslandPanel', '').Count -gt 0 }) { $panel = $true; break } }
Start-Sleep 1; Check 'the control center opens' $panel; Shot 'control-center'; [V]::Keys(27); [V]::To($mid, $scr.Height * .8); [V]::Click(); Start-Sleep 2

# The windows: glass, animations, and texts that can be read, with light apps, dark ones, and a dark taskbar with light apps.
$theme = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize'; $was = Get-ItemProperty $theme
$form = New-Object Windows.Forms.Form; $form.FormBorderStyle = 'None'; $form.StartPosition = 'Manual'; $form.Bounds = New-Object Drawing.Rectangle ($mid - 420), 90, 840, ($scr.Height - 260); $form.ShowInTaskbar = $false; $form.BackColor = 'Red'; $form.Show(); [Windows.Forms.Application]::DoEvents()
foreach ($mode in @(@('light', 1, 1), @('mixed', 1, 0), @('dark', 0, 0))) {
    Set-ItemProperty $theme AppsUseLightTheme $mode[1] -Type DWord; Set-ItemProperty $theme SystemUsesLightTheme $mode[2] -Type DWord; Start-Sleep 2
    $before = @([V]::Find('', '')); $p = Start-Process winver.exe -PassThru; $ghost = $false; $h = [IntPtr]::Zero
    for ($i = 0; $i -lt 200; $i++) {
        foreach ($x in [V]::Find('#32770', '')) { if ($before -notcontains $x) { $h = $x } }
        if (-not $ghost -and [V]::Find('Static', '').Count) { $ghost = $true; Shot "animation" }
        if ($h -ne 0 -and $i -gt 60) { break }; Start-Sleep -Milliseconds 15
    }
    if ($h -eq 0) { Check "$($mode[0]): a window opens" $false; continue }
    if ($mode[0] -eq 'light') { Check 'the windows'' own animation runs' $ghost }
    [V]::SetWindowPos($h, 0, $mid - 220, 150, 0, 0, 5) | Out-Null; [V]::SetForegroundWindow($h) | Out-Null; Start-Sleep 1; $r = [V]::Rect($h)
    $bar = { $form.BackColor = $args[0]; $form.Refresh(); [Windows.Forms.Application]::DoEvents(); Start-Sleep -Milliseconds 900; ,[V]::Mean([V]::Grab($r.L + $r.W / 2, $r.T + 6, 60, 14)) }
    $red = & $bar 'Red'; $blue = & $bar 'Blue'; $see = [Math]::Max([Math]::Abs($red[0] - $blue[0]), [Math]::Abs($red[2] - $blue[2]))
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
"$script:bad failure(s)"; exit $script:bad
