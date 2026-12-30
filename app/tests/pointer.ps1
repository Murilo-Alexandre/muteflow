# The pointer over the center's cards and buttons, on every monitor: while it stays inside one, it must remain "over" it, with the hand.
# It moves the mouse for about half a minute.
param([string]$Dll = "$PSScriptRoot\..\bin\Vitra.dll", [switch]$Window, [string]$Out)
$Dll = (Resolve-Path $Dll).Path
if ($Window) {
    [AppContext]::SetSwitch('Switch.System.Windows.DoNotScaleForDpiChanges', $false)
    $env:VITRA_HOME = Split-Path $Dll; Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase
    $a = [Reflection.Assembly]::LoadFrom($Dll); $flags = [Reflection.BindingFlags]'NonPublic,Static,Public,Instance'
    $app = New-Object Windows.Application; $app.ShutdownMode = 'OnMainWindowClose'; $a.GetType('MuteFlow.Theme').GetMethod('Install', $flags).Invoke($null, @($app.PSObject.BaseObject)) | Out-Null
    $c = New-Object Vitra.CentralWindow (New-Object MuteFlow.AppHost $app, (New-Object MuteFlow.Config), (New-Object MuteFlow.AudioHub)); $c.Title = 'Vitra pointer test'; $app.MainWindow = $c
    Add-Type -ReferencedAssemblies PresentationFramework, PresentationCore, WindowsBase, System.Xaml, System.Windows.Forms, System.Drawing @'
using System; using System.IO; using System.Collections.Generic; using System.Linq; using System.Runtime.InteropServices; using System.Threading; using System.Windows; using System.Windows.Controls; using System.Windows.Media; using System.Windows.Interop;
public static class Pt {
  [StructLayout(LayoutKind.Sequential)] struct P { public int X, Y; } [StructLayout(LayoutKind.Sequential)] struct CI { public int Size, Flags; public IntPtr Cursor; public P At; } [StructLayout(LayoutKind.Sequential)] struct R { public int L, T, Rr, B; } [StructLayout(LayoutKind.Sequential)] struct MI { public int Size; public R All, Work; public int F; }
  delegate bool Each(IntPtr m, IntPtr dc, IntPtr r, IntPtr l); [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr a, IntPtr b, Each c, IntPtr l); [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr m, ref MI i); [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
  [DllImport("user32.dll")] static extern bool GetCursorInfo(ref CI i); [DllImport("user32.dll")] static extern IntPtr LoadCursor(IntPtr h, IntPtr n); [DllImport("user32.dll")] static extern void mouse_event(uint f, int x, int y, uint d, IntPtr e); [DllImport("user32.dll")] static extern int GetSystemMetrics(int i); [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int H, uint f); [DllImport("user32.dll")] static extern int GetDpiForWindow(IntPtr h); [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(P p); [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, System.Text.StringBuilder s, int n);
  static string Of(IntPtr h) { var s = new System.Text.StringBuilder(80); GetClassName(h, s, 80); return s.ToString(); }
  static string Words(DependencyObject d) { return string.Join(" ", All(d).OfType<TextBlock>().Select(t => t.Text)); }
  static void To(double x, double y) { int vx = GetSystemMetrics(76), vy = GetSystemMetrics(77), w = GetSystemMetrics(78), h = GetSystemMetrics(79); mouse_event(0xC001, (int)((x - vx + .5) * 65536 / w), (int)((y - vy + .5) * 65536 / h), 0, IntPtr.Zero); }
  static IEnumerable<DependencyObject> All(DependencyObject d) { for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++) { var c = VisualTreeHelper.GetChild(d, i); yield return c; foreach (var x in All(c)) yield return x; } }
  public static void Run(Window w, string file, object skip) { // (the maximize button is Windows' own, for its layouts: there the arrow is right)
    new Thread(() => { var say = new List<string>(); try {
      SetThreadDpiAwarenessContext(new IntPtr(-4)); Thread.Sleep(2500); IntPtr h = IntPtr.Zero; w.Dispatcher.Invoke(new Action(() => h = new WindowInteropHelper(w).Handle));
      var hand = LoadCursor(IntPtr.Zero, (IntPtr)32649); var mons = new List<R>(); EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (m, a, b, l) => { var i = new MI { Size = Marshal.SizeOf(typeof(MI)) }; GetMonitorInfo(m, ref i); mons.Add(i.Work); return true; }, IntPtr.Zero);
      foreach (var m in mons) {
        SetWindowPos(h, new IntPtr(-1), m.L + 20, m.T + 60, Math.Min(1400, m.Rr - m.L - 60), Math.Min(900, m.B - m.T - 120), 0); Thread.Sleep(300); SetWindowPos(h, new IntPtr(-1), m.L + 20, m.T + 60, Math.Min(1400, m.Rr - m.L - 60), Math.Min(900, m.B - m.T - 120), 0); Thread.Sleep(900);
        var at = new List<Tuple<FrameworkElement, Rect>>();
        w.Dispatcher.Invoke(new Action(() => { var was = SetThreadDpiAwarenessContext(new IntPtr(-4)); foreach (var e in All(w).OfType<FrameworkElement>().Where(e => e.IsVisible && e.Cursor == System.Windows.Input.Cursors.Hand && e != skip && e.ActualWidth > 24 && e.ActualHeight > 18)) { var o = e.PointToScreen(new Point(0, 0)); var q = e.PointToScreen(new Point(e.ActualWidth, e.ActualHeight)); var r = new Rect(o, q);
          var mid = w.PointFromScreen(new Point(r.X + r.Width / 2, r.Y + r.Height / 2)); var hit = w.InputHitTest(mid) as DependencyObject; while (hit != null && hit != e) hit = VisualTreeHelper.GetParent(hit); if (hit == e && r.Left > m.L && r.Right < m.Rr && r.Bottom < m.B && !at.Any(z => z.Item2.IntersectsWith(r))) at.Add(Tuple.Create(e, r)); } SetThreadDpiAwarenessContext(was); }));
        int seen = 0, arrow = 0, off = 0, bad = 0; var pick = at.OrderByDescending(z => z.Item2.Width * z.Item2.Height).Take(5).Concat(at.OrderBy(z => z.Item2.Width * z.Item2.Height).Take(5)).Distinct().ToList();
        foreach (var z in pick) { var r = z.Item2; To(r.X + r.Width * .3, r.Y + r.Height * .5); Thread.Sleep(160); int b0 = arrow + off; var why = new List<string>();
          for (int i = 0; i < 40; i++) { double t = .3 + .4 * (1 - Math.Cos(i * .3)) / 2; To(r.X + r.Width * t, r.Y + r.Height * (.4 + .2 * t)); for (int k = 0; k < 3; k++) { Thread.Sleep(5); var c = new CI { Size = Marshal.SizeOf(typeof(CI)) }; GetCursorInfo(ref c); seen++; if (c.Cursor != hand) { arrow++; var under = WindowFromPoint(c.At); if (why.Count < 5) why.Add(i + ": " + c.At.X + "," + c.At.Y + " cursor " + c.Cursor + (under == h ? "" : " under " + Of(under))); } } if (i % 4 == 0) { bool over = false; w.Dispatcher.Invoke(new Action(() => over = z.Item1.IsMouseOver), System.Windows.Threading.DispatcherPriority.Background); if (!over) { off++; why.Add(i + ": not over; " + w.Dispatcher.Invoke(new Func<object>(() => { var o = System.Windows.Input.Mouse.DirectlyOver as FrameworkElement; var g = System.Windows.Input.Mouse.GetPosition(w); var c0 = new CI { Size = Marshal.SizeOf(typeof(CI)) }; GetCursorInfo(ref c0); var real = w.PointFromScreen(new Point(c0.At.X, c0.At.Y)); var q = z.Item1.PointToScreen(new Point(0, 0)); return "thinks " + (int)g.X + "," + (int)g.Y + " is " + (int)real.X + "," + (int)real.Y + " button now at " + q + " over " + (o == null ? "nothing" : o.GetType().Name + " " + (int)o.ActualWidth + "x" + (int)o.ActualHeight + " " + (o.TemplatedParent ?? o.Parent)); }))); } } }
          if (arrow + off > b0) { bad++; string t2 = null; w.Dispatcher.Invoke(new Action(() => t2 = Words(z.Item1))); say.Add("     " + r + " " + t2 + " | " + string.Join("; ", why)); } }
        say.Add((bad == 0 && pick.Count > 0 ? "ok   " : "FAIL ") + "monitor " + m.L + "," + m.T + " at " + (GetDpiForWindow(h) * 100 / 96) + "%: " + pick.Count + " buttons, " + bad + " lost the mouse; without the hand " + arrow + " of " + seen + " times, not over it " + off + " times");
      } } catch (Exception ex) { say.Add("FAIL " + ex); }
      File.WriteAllLines(file, say); w.Dispatcher.BeginInvoke(new Action(() => w.Close())); }) { IsBackground = true }.Start(); }
}
'@
    $c.Topmost = $true; $a.GetType('Vitra.TitleBar').GetMethod('ShowSharp', $flags).Invoke($null, @($c.PSObject.BaseObject)) | Out-Null
    $max = [Vitra.CentralWindow].GetField('maximize', $flags).GetValue($c); $c.GetType().GetMethod('Go', $flags, $null, [type[]]@([string]), $null).Invoke($c, @('Cursors')) | Out-Null; [Pt]::Run($c, $Out, $max); $app.Run() | Out-Null; exit
}
$f = Join-Path $env:TEMP "vitra-pointer-$PID.txt"
$p = Start-Process powershell.exe "-NoProfile -STA -ExecutionPolicy Bypass -File `"$PSCommandPath`" -Window -Dll `"$Dll`" -Out `"$f`"" -PassThru -WindowStyle Hidden
if (-not $p.WaitForExit(70000)) { Stop-Process -Id $p.Id -Force; 'FAIL it took too long' }
if (Test-Path $f) { $t = Get-Content $f; $t; Remove-Item $f; if ($t -match '^FAIL') { exit 1 } } else { 'FAIL no answer'; exit 1 }
