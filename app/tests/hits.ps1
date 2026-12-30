# Every clickable thing of every page answers to the mouse in all of its area, without holes. It doesn't move the mouse nor show anything.
param([string]$Dll = "$PSScriptRoot\..\bin\Vitra.dll")
if ([Threading.Thread]::CurrentThread.ApartmentState -ne 'STA') { powershell -NoProfile -STA -ExecutionPolicy Bypass -File $PSCommandPath -Dll $Dll; exit $LASTEXITCODE }
$Dll = (Resolve-Path $Dll).Path; $env:VITRA_HOME = Split-Path $Dll; Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase
$a = [Reflection.Assembly]::LoadFrom($Dll); $flags = [Reflection.BindingFlags]'NonPublic,Static,Public,Instance'
$app = New-Object Windows.Application; $app.ShutdownMode = 'OnExplicitShutdown'; $a.GetType('MuteFlow.Theme').GetMethod('Install', $flags).Invoke($null, @($app.PSObject.BaseObject)) | Out-Null
$w = New-Object Vitra.CentralWindow (New-Object MuteFlow.AppHost $app, (New-Object MuteFlow.Config), (New-Object MuteFlow.AudioHub))
Add-Type -ReferencedAssemblies PresentationFramework, PresentationCore, WindowsBase, System.Xaml @'
using System; using System.Collections.Generic; using System.Linq; using System.Windows; using System.Windows.Controls; using System.Windows.Media;
public static class Hits {
  public static int Seen;
  static IEnumerable<DependencyObject> All(DependencyObject d) { for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++) { var c = VisualTreeHelper.GetChild(d, i); yield return c; foreach (var x in All(c)) yield return x; } }
  static bool In(DependencyObject x, DependencyObject e) { for (; x != null; x = x is Visual ? VisualTreeHelper.GetParent(x) : LogicalTreeHelper.GetParent(x)) if (x == e) return true; return false; }
  public static string[] Look(Window w) { var say = new List<string>(); w.UpdateLayout();
    foreach (var e in All(w).OfType<FrameworkElement>().Where(e => e.IsVisible && e.IsHitTestVisible && e.IsEnabled && e.Cursor == System.Windows.Input.Cursors.Hand && e.ActualWidth > 8 && e.ActualHeight > 8)) {
      int miss = 0, all = 0; string who = ""; bool cut = false; Seen++;
      for (int i = 1; i < 10; i++) for (int k = 1; k < 6; k++) { var p = e.TranslatePoint(new Point(e.ActualWidth * i / 10, e.ActualHeight * k / 6), w);
        for (DependencyObject u = VisualTreeHelper.GetParent(e); u is Visual && u != w; u = VisualTreeHelper.GetParent(u)) { var s = u as ScrollViewer; if (s == null) continue; var q = w.TranslatePoint(p, s); if (q.X < 0 || q.Y < 0 || q.X > s.ViewportWidth || q.Y > s.ViewportHeight) cut = true; }
        all++; var h = w.InputHitTest(p) as DependencyObject; if (In(h, e)) continue; miss++; if (miss == 1) who = (h == null ? "nothing" : h.GetType().Name) + " at " + i + "," + k; }
      if (miss > 0 && !cut) say.Add(e.GetType().Name + " " + (int)e.ActualWidth + "x" + (int)e.ActualHeight + " \"" + string.Join(" ", All(e).OfType<TextBlock>().Select(t => t.Text)) + "\" tip \"" + e.ToolTip + "\": " + miss + " of " + all + " dead, " + who);
    } return say.ToArray(); } }
'@
$w.WindowStartupLocation = 'Manual'; $w.Left = -9000; $w.Top = -9000; $w.Width = 1100; $w.Height = 2600; $w.ShowInTaskbar = $false; $w.ShowActivated = $false; $w.Show()
"width $($w.MinWidth) at least"; $go = $w.GetType().GetMethod('Go', $flags, $null, [type[]]@([string]), $null); $bad = 0
function Rest { $f = New-Object Windows.Threading.DispatcherFrame; $w.Dispatcher.BeginInvoke([Windows.Threading.DispatcherPriority]::ApplicationIdle, [Action]{ $f.Continue = $false }) | Out-Null; [Windows.Threading.Dispatcher]::PushFrame($f) }
foreach ($size in 760, 933, 1100, 1500) { $w.Width = $size; Rest
foreach ($page in 'home', 'profiles', 'Dock', 'Island', 'Start', 'Center', 'Animations', 'Glass', 'Capture', 'Cursors', 'widgets', 'windows', 'updates', 'about') {
    $go.Invoke($w, @($page)) | Out-Null; Rest; Start-Sleep -Milliseconds 200; Rest; $r = [Hits]::Look($w); $bad += $r.Count
    "$(if ($r.Count) { 'FAIL' } else { 'ok  ' }) $page at $size"; $r | Select-Object -First 8 | ForEach-Object { "     $_" }
}
}
"$([Hits]::Seen) looked at, $bad failure(s)"; exit [int]($bad -gt 0)
