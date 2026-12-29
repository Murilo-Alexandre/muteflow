# Checks the cursors' files and hotspots without changing Windows: every state of every collection
# must load at every size, and its hotspot must be on the drawing. Run it after build.ps1.
# -Part 0 -Of 4 checks a quarter of the collections, so that four can run at once.
param([int[]]$Sizes = (32, 40, 64), [int]$Part = 0, [int]$Of = 1)
$ErrorActionPreference = 'Stop'
$env:VITRA_HOME = Join-Path $PSScriptRoot '..\bin'
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Join-Path $env:VITRA_HOME 'Vitra.dll')))
$fx = [Runtime.InteropServices.RuntimeEnvironment]::GetRuntimeDirectory()
Add-Type -ReferencedAssemblies (Join-Path $env:VITRA_HOME 'Vitra.dll'), "$fx\WPF\PresentationCore.dll", "$fx\WPF\WindowsBase.dll", 'System.Core' -TypeDefinition @'
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Runtime.InteropServices; using Vitra.Pointers;
public static class CursorTest {
  [StructLayout(LayoutKind.Sequential)] struct II { public bool Icon; public int X, Y; public IntPtr Mask, Color; }
  [StructLayout(LayoutKind.Sequential)] struct BM { public int T, W, H, WB; public short P, B; public IntPtr Bits; }
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] static extern IntPtr LoadImage(IntPtr i, string n, uint t, int x, int y, uint f);
  [DllImport("user32.dll")] static extern bool GetIconInfo(IntPtr h, out II i);
  [DllImport("user32.dll")] static extern bool DestroyCursor(IntPtr h);
  [DllImport("gdi32.dll")] static extern int GetObject(IntPtr h, int n, ref BM b);
  [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr h);
  // From the file itself: with a pointer size set, Windows tells programs a scaled picture and hotspot.
  static int Hot(string file, int s) {
    var b = File.ReadAllBytes(file); int at = 0;
    if (file.EndsWith(".ani")) { while (at < b.Length - 4 && System.Text.Encoding.ASCII.GetString(b, at, 4) != "icon") at++; at += 8; }
    for (int n = b[at + 4], i = 0; i < n; i++) { int e = at + 6 + 16 * i, w = b[e] == 0 ? 256 : b[e]; if (w == s) return BitConverter.ToInt16(b, e + 6) * s + BitConverter.ToInt16(b, e + 4); }
    return -1;
  }
  // Below 32 the picture stays at 32 and the drawing shrinks around the point it aims with.
  public static string Small(int part, int of) {
    int bad = 0, n = 0; var o = new System.Text.StringBuilder();
    foreach (var f in Collection.All.Where((x, i) => i % of == part)) foreach (int size in new[] { 14, 18, 24 }) {
      var look = new Look { Family = f, Small = size / 32.0 };
      foreach (Role r in Enum.GetValues(typeof(Role))) {
        var p = Files.Draw(look, r, 32, 0); Files.Aim(look, r, p); n++; int x0 = 99, y0 = 99, x1 = -1, y1 = -1;
        for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) if (p.Bgra[(y * 32 + x) * 4 + 3] > 40) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
        if (x1 < 0 || x1 - x0 > Math.Max(size, 16) || y1 - y0 > Math.Max(size, 16)) { bad++; o.AppendLine("too big or empty: " + f.Key + " " + r + " " + size); }
        var aim = f.Aim(r); if ((aim.X != 32 || aim.Y != 32) && p.Bgra[(p.HotY * 32 + p.HotX) * 4 + 3] < 100) { bad++; o.AppendLine("small hotspot off the drawing: " + f.Key + " " + r + " " + size); }
      }
    }
    return o + "" + n + " small cursors; failures: " + bad;
  }
  public static string Run(string dir, int size, int part, int of) {
    int bad = 0, files = 0, loads = 0; long bytes = 0; var o = new System.Text.StringBuilder(); var w = System.Diagnostics.Stopwatch.StartNew();
    int[] still = { size, size*5/4, size*3/2, size*2, Math.Min(256,size*3) }, moving = { size, size*3/2, size*2 };
    foreach (var f in Collection.All.Where((x, n) => n % of == part)) {
      string d = Path.Combine(dir, f.Key); Directory.CreateDirectory(d); var look = new Look { Family = f };
      foreach (Role r in Enum.GetValues(typeof(Role))) {
        string p = Files.Write(d, look, r, still, moving); files++; bytes += new FileInfo(p).Length;
        foreach (int s in p.EndsWith(".ani") ? moving : still) {
          IntPtr h = LoadImage(IntPtr.Zero, p, 2, s, s, 0x10); loads++;
          II i; if (h == IntPtr.Zero || !GetIconInfo(h, out i)) { bad++; o.AppendLine("doesn't load: " + f.Key + " " + r + " " + s); continue; }
          var b = new BM(); GetObject(i.Color, Marshal.SizeOf(b), ref b);
          var pic = Files.Draw(look, r, s, 0);
          if (b.W != s) { bad++; o.AppendLine("size: " + f.Key + " " + r + " " + s + " -> " + b.W); }
          var aim = f.Aim(r); bool tip = aim.X != 32 || aim.Y != 32;
          var hot = Hot(p, s); if (hot < 0 || tip && pic.Bgra[hot * 4 + 3] < 150) { bad++; o.AppendLine("hotspot off the drawing: " + f.Key + " " + r + " " + s); }
          double far = Math.Max(Math.Abs(i.X - aim.X * s / 64), Math.Abs(i.Y - aim.Y * s / 64)) * 64 / s;
          if (far > (f.Key == "pixel" || f is Dotted ? 9 : 4.6)) { bad++; o.AppendLine("hotspot far from its place: " + f.Key + " " + r + " " + s + " at " + i.X + "," + i.Y + " (" + far.ToString("0.0") + ")"); }
          DeleteObject(i.Color); DeleteObject(i.Mask); DestroyCursor(h);
        }
      }
    }
    o.AppendLine(files + " files, " + loads + " pictures loaded, " + bytes / 1048576 + " MB, " + w.ElapsedMilliseconds + " ms; failures: " + bad);
    return o.ToString();
  }
}
'@
if ($Sizes -contains 32) { [CursorTest]::Small($Part, $Of) }
$dir = Join-Path $env:TEMP "vitra-cursor-test-$PID"
foreach ($s in $Sizes) { "== $s px"; [CursorTest]::Run((Join-Path $dir $s), $s, $Part, $Of) }
Remove-Item $dir -Recurse -Force
