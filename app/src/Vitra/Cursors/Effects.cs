using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Vitra.Pointers
{
    /// <summary>What happens around the pointer. Colors: main, second and light of the collection.</summary>
    public sealed class EffectSettings
    {
        public string Left = "none", Right = "none", Trail = "none";
        public Color Main = Color.White, Second = Color.White, Glow = Color.White;
        public Color? ClickColor, TrailColor;
        public double Intensity = 1, Duration = 1, TrailLength = 1, TrailIntensity = 1, Size = 40;
        public bool PauseFullscreen = true, PauseBattery;
        public List<string> Except = new List<string>();
        public Reaction Reaction;
        public bool Any { get { return Left != "none" || Right != "none" || Trail != "none" || Reaction != null; } }
    }

    /// <summary>
    /// The pictures of the pointer taking a click. They are files, as only a cursor that comes from
    /// one gets its right size from Windows; one made in memory would be enlarged again.
    /// </summary>
    public sealed class Reaction
    {
        public sealed class Set { public Role Role; public string[] Left, Right; }
        public readonly List<Set> Sets = new List<Set>();
    }

    internal static class W
    {
        public delegate IntPtr Proc(IntPtr h, uint m, IntPtr w, IntPtr l);
        [StructLayout(LayoutKind.Sequential)] public struct Pt { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)] public struct Sz { public int W, H; }
        [StructLayout(LayoutKind.Sequential)] public struct Rc { public int L, T, R, B; }
        [StructLayout(LayoutKind.Sequential)] public struct Msg { public IntPtr H; public uint M; public IntPtr Wp, Lp; public uint Time; public Pt P; }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] public struct Class { public uint Size, Style; public Proc Proc; public int A, B; public IntPtr Inst, Icon, Cursor, Back; public string Menu, Name; public IntPtr Small; }
        [StructLayout(LayoutKind.Sequential)] public struct Device { public ushort Page, Usage; public uint Flags; public IntPtr H; }
        [StructLayout(LayoutKind.Sequential)] public struct CursorInfo { public int Size, Flags; public IntPtr Cursor; public Pt P; }
        [StructLayout(LayoutKind.Sequential)] public struct Mon { public int Size; public Rc All, Work; public uint Flags; }
        [StructLayout(LayoutKind.Sequential)] public struct Power { public byte Line, Flag, Percent, Saver; public int Life, Full; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)] public struct Blend { public byte Op, Flags, Alpha, Format; }
        [StructLayout(LayoutKind.Sequential)] public struct Header { public int Size, Width, Height; public short Planes, Bits; public int Compression, Image, X, Y, Used, Important; }

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] public static extern ushort RegisterClassEx(ref Class c);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] public static extern IntPtr CreateWindowEx(int ex, string c, string n, uint s, int x, int y, int w, int h, IntPtr p, IntPtr m, IntPtr i, IntPtr l);
        [DllImport("user32.dll")] public static extern bool DestroyWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern IntPtr DefWindowProc(IntPtr h, uint m, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] public static extern int GetMessage(out Msg m, IntPtr h, uint a, uint b);
        [DllImport("user32.dll")] public static extern bool PeekMessage(out Msg m, IntPtr h, uint a, uint b, uint r);
        [DllImport("user32.dll")] public static extern IntPtr DispatchMessage(ref Msg m);
        [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool RegisterRawInputDevices(Device[] d, int n, int size);
        [DllImport("user32.dll")] public static extern int GetRawInputData(IntPtr h, uint c, byte[] d, ref int size, int header);
        [DllImport("user32.dll")] public static extern bool GetCursorPos(out Pt p);
        [DllImport("user32.dll")] public static extern bool GetCursorInfo(ref CursorInfo c);
        [DllImport("user32.dll")] public static extern IntPtr LoadCursor(IntPtr i, IntPtr n);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr LoadCursorFromFile(string n);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool SetSystemCursor(IntPtr h, uint id);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool SystemParametersInfo(uint a, uint b, IntPtr c, uint d);
        [DllImport("user32.dll")] public static extern int GetSystemMetrics(int i);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out Rc r);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] public static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder s, int n);
        [DllImport("user32.dll")] public static extern int GetWindowThreadProcessId(IntPtr h, out int p);
        [DllImport("user32.dll")] public static extern IntPtr MonitorFromPoint(Pt p, uint f);
        [DllImport("user32.dll")] public static extern IntPtr MonitorFromWindow(IntPtr h, uint f);
        [DllImport("user32.dll")] public static extern bool GetMonitorInfo(IntPtr m, ref Mon i);
        public delegate bool Each(IntPtr m, IntPtr dc, IntPtr r, IntPtr l);
        [DllImport("user32.dll")] public static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr r, Each e, IntPtr l);
        [DllImport("shcore.dll")] public static extern int GetDpiForMonitor(IntPtr m, int t, out uint x, out uint y);
        [DllImport("user32.dll")] public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int c);
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr a, int x, int y, int w, int t, uint f);
        [DllImport("user32.dll", SetLastError = true)] public static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref Pt at, ref Sz size, IntPtr src, ref Pt from, uint key, ref Blend b, uint f);
        [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr h);
        [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr h);
        [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr h, IntPtr o);
        [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr o);
        [DllImport("gdi32.dll")] public static extern IntPtr CreateDIBSection(IntPtr dc, ref Header h, uint u, out IntPtr bits, IntPtr s, uint o);
        [DllImport("dwmapi.dll")] public static extern int DwmFlush();
        [DllImport("shell32.dll")] public static extern int SHQueryUserNotificationState(out int s);
        [DllImport("kernel32.dll")] public static extern bool GetSystemPowerStatus(out Power p);
        [DllImport("kernel32.dll")] public static extern IntPtr OpenProcess(uint a, bool i, int p);
        [DllImport("kernel32.dll")] public static extern bool CloseHandle(IntPtr h);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern bool QueryFullProcessImageName(IntPtr h, uint f, StringBuilder s, ref int n);

        public static double ScaleAt(Pt p) { uint x, y; return GetDpiForMonitor(MonitorFromPoint(p, 2), 0, out x, out y) == 0 ? x / 96.0 : 1; }
    }

    /// <summary>
    /// Draws around the pointer, in a window that takes no clicks and no focus. It only listens to
    /// the mouse (raw input, no hook: it can't delay or change a click), and sleeps while nothing moves.
    /// </summary>
    public sealed class Effects : IDisposable
    {
        public static readonly string[] Clicks = { "pow", "slash", "web", "ripple", "ring", "wave", "shock", "burst", "sparks", "blast", "shot", "zoom", "splash", "ink", "bubbles", "fire", "shards", "snow", "stars", "hearts", "paws", "confetti", "bits", "pixels", "coin", "glitch", "boo", "petals" };
        public static readonly string[] Trails = { "ribbon", "dots", "sparks", "stardust", "bubbles", "mist", "fire", "snow", "ink", "confetti", "bits", "pixels", "paws", "petals" };

        enum K { Dot, Glow, Ring, Streak, Star, Heart, Square, Flake, Paw, Shard, Bubble, Marks, Corners, Bar, Coin, Mist, Pow, Slash, Web, Petal }
        sealed class P
        {
            public K Kind; public double X, Y, Vx, Vy, G, Drag = 2, Age, Life, Size, Grow, Rot, Spin, Width = 2, Alpha = 1, Wait; public Color C;
        }

        readonly List<P> all = new List<P>();
        readonly List<double[]> path = new List<double[]>(); // x, y, when
        readonly Random rnd = new Random();
        readonly Thread thread;
        readonly ManualResetEvent ready = new ManualResetEvent(false);
        readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();
        volatile EffectSettings set = new EffectSettings();
        W.Proc proc;
        IntPtr window, dc, dib, old;
        Bitmap surface; Graphics g;
        int wide, high;
        bool shown, moved;
        W.Pt last;
        double scale = 1, now, before, askedAt = -9;
        bool paused;
        IntPtr namedFor; string name = "";
        // the reaction that is running
        Reaction.Set acting; bool actRight; double actFrom; int actFrame;
        public long Frames; // drawn so far, for the tests

        public Effects()
        {
            thread = new Thread(Run) { IsBackground = true, Name = "Cursor effects" };
            thread.Start();
            ready.WaitOne(3000);
        }

        public void Use(EffectSettings s)
        {
            set = s;
            if (window != IntPtr.Zero) W.PostMessage(window, 0x8001, IntPtr.Zero, IntPtr.Zero);
        }

        public void Dispose() { if (window != IntPtr.Zero) W.PostMessage(window, 0x8002, IntPtr.Zero, IntPtr.Zero); thread.Join(1500); }

        /// <summary>For the try area and the tests: as if the button had been pressed at a point.</summary>
        public void Show(bool right) { W.PostMessage(window, 0x8003, (IntPtr)(right ? 1 : 0), IntPtr.Zero); }

        void Run()
        {
            try
            {
                W.SetThreadDpiAwarenessContext((IntPtr)(-4));
                proc = Handle;
                var c = new W.Class { Size = (uint)Marshal.SizeOf(typeof(W.Class)), Proc = proc, Name = "VitraCursorEffects" + Environment.TickCount };
                W.RegisterClassEx(ref c);
                window = W.CreateWindowEx(0x08000000 | 0x00080000 | 0x20 | 0x80 | 8, c.Name, "Vitra cursor effects", 0x80000000, 0, 0, 1, 1, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                dc = W.CreateCompatibleDC(IntPtr.Zero);
                W.RegisterRawInputDevices(new[] { new W.Device { Page = 1, Usage = 2, Flags = 0x100, H = window } }, 1, Marshal.SizeOf(typeof(W.Device)));
                W.GetCursorPos(out last);
                ready.Set();
                W.Msg m;
                while (true)
                {
                    if (all.Count == 0 && path.Count == 0 && acting == null)
                    {
                        if (shown) { W.ShowWindow(window, 0); shown = false; }
                        if (W.GetMessage(out m, IntPtr.Zero, 0, 0) <= 0) break;
                        W.DispatchMessage(ref m); before = clock.Elapsed.TotalSeconds;
                    }
                    bool end = false;
                    while (W.PeekMessage(out m, IntPtr.Zero, 0, 0, 1)) { if (m.M == 0x12) { end = true; break; } W.DispatchMessage(ref m); }
                    if (end) break;
                    if (all.Count == 0 && path.Count == 0 && acting == null) { if (moved) Follow(); if (all.Count == 0 && path.Count == 0) continue; }
                    Step();
                    if (W.DwmFlush() != 0) Thread.Sleep(15);
                }
            }
            catch (Exception ex) { MuteFlow.Log.Error("Cursor effects", ex); }
            finally { ready.Set(); if (acting != null) Rest(); Free(); if (dc != IntPtr.Zero) W.DeleteDC(dc); if (window != IntPtr.Zero) W.DestroyWindow(window); window = IntPtr.Zero; }
        }

        readonly byte[] raw = new byte[64];
        [DllImport("user32.dll")] static extern void PostQuitMessage(int c);

        IntPtr Handle(IntPtr h, uint m, IntPtr w, IntPtr l)
        {
            if (m == 0xFF)
            {
                int size = raw.Length, header = 8 + 2 * IntPtr.Size;
                if (W.GetRawInputData(l, 0x10000003, raw, ref size, header) > 0)
                {
                    int b = raw[header + 4] | raw[header + 5] << 8;
                    if ((b & 5) != 0) Click(((b & 4) != 0) != (W.GetSystemMetrics(23) != 0));
                    else if (b == 0 && set.Trail != "none") moved = true;
                }
            }
            else if (m == 0x8001) { if (acting != null) { Rest(); acting = null; } all.Clear(); path.Clear(); askedAt = -9; namedFor = IntPtr.Zero; }
            else if (m == 0x8002) { PostQuitMessage(0); return IntPtr.Zero; }
            else if (m == 0x8003) Click(w != IntPtr.Zero);
            return W.DefWindowProc(h, m, w, l);
        }

        /// <summary>In full screen, in the apps left out or on battery, nothing is drawn.</summary>
        bool Paused()
        {
            double t = clock.Elapsed.TotalSeconds;
            if (t - askedAt < 0.5) return paused;
            askedAt = t; paused = false;
            var s = set;
            IntPtr f = W.GetForegroundWindow();
            if (s.PauseBattery) { W.Power p; if (W.GetSystemPowerStatus(out p) && p.Line == 0) return paused = true; }
            if (s.PauseFullscreen && Fullscreen(f)) return paused = true;
            if (s.Except.Count > 0 && f != IntPtr.Zero)
            {
                if (f != namedFor) { namedFor = f; name = NameOf(f); }
                if (s.Except.Contains(name)) return paused = true;
            }
            return false;
        }

        public static bool Fullscreen(IntPtr f)
        {
            int q;
            if (W.SHQueryUserNotificationState(out q) == 0 && (q == 3 || q == 4)) return true;
            if (f == IntPtr.Zero) return false;
            var c = new StringBuilder(64); W.GetClassName(f, c, 64);
            string n = c.ToString();
            if (n == "Progman" || n == "WorkerW" || n == "Shell_TrayWnd" || n == "Windows.UI.Core.CoreWindow" || n == "XamlExplorerHostIslandWindow") return false;
            W.Rc r; var i = new W.Mon { Size = Marshal.SizeOf(typeof(W.Mon)) };
            if (!W.GetWindowRect(f, out r) || !W.GetMonitorInfo(W.MonitorFromWindow(f, 2), ref i)) return false;
            // A maximized window with a hidden taskbar also covers the screen: it still has its frame.
            bool frame = (W.GetWindowLong(f, -16) & 0x00C40000) != 0;
            return !frame && r.L <= i.All.L && r.T <= i.All.T && r.R >= i.All.R && r.B >= i.All.B;
        }

        static string NameOf(IntPtr h)
        {
            int p; W.GetWindowThreadProcessId(h, out p);
            IntPtr o = W.OpenProcess(0x1000, false, p); if (o == IntPtr.Zero) return "";
            try { var s = new StringBuilder(520); int n = 520; return W.QueryFullProcessImageName(o, 0, s, ref n) ? System.IO.Path.GetFileName(s.ToString()).ToLowerInvariant() : ""; }
            finally { W.CloseHandle(o); }
        }

        // ------------------------------------------------------------------ the pointer's own reaction

        void React(bool right, W.Pt p)
        {
            var r = set.Reaction; if (r == null) return;
            var i = new W.CursorInfo { Size = Marshal.SizeOf(typeof(W.CursorInfo)) };
            if (!W.GetCursorInfo(ref i) || (i.Flags & 1) == 0) return;
            Reaction.Set best = r.Sets.FirstOrDefault(s => i.Cursor == W.LoadCursor(IntPtr.Zero, (IntPtr)(int)Ids.Of(s.Role)));
            if (acting != null && best != acting) { Rest(); acting = null; }
            if (best == null) return;
            acting = best; actRight = right; actFrom = clock.Elapsed.TotalSeconds; actFrame = -1;
        }

        void Act()
        {
            if (acting == null) return;
            var f = actRight ? acting.Right : acting.Left; int n = (int)((now - actFrom) / (0.34 * set.Duration) * f.Length);
            if (n >= f.Length) { Rest(); acting = null; return; }
            if (n == actFrame) return;
            actFrame = n; IntPtr h = W.LoadCursorFromFile(f[n]); if (h != IntPtr.Zero) W.SetSystemCursor(h, Ids.Of(acting.Role));
        }

        void Rest()
        {
            // The scheme again: the right picture for each monitor, and the animated ones moving.
            W.SystemParametersInfo(0x57, 0, IntPtr.Zero, 0);
        }

        // ------------------------------------------------------------------ what appears

        double R(double a, double b) { return a + rnd.NextDouble() * (b - a); }
        static Color Mix(Color a, Color b, double t) { t = Math.Max(0, Math.Min(1, t)); return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t)); }

        void Click(bool right)
        {
            if (Paused()) return;
            W.Pt p; W.GetCursorPos(out p); scale = W.ScaleAt(p);
            React(right, p);
            Spawn(right ? set.Right : set.Left, p.X, p.Y);
        }

        void Spawn(string e, double x, double y)
        {
            if (all.Count > 260) all.RemoveRange(0, all.Count - 260);
            var s = set; if (e == "none") return;
            double k = scale * (0.55 + 0.45 * s.Size / 40) * (0.6 + 0.4 * s.Intensity), much = s.Intensity;
            Color a = s.ClickColor ?? Bright(s.Main, s.Glow), b = s.ClickColor.HasValue ? Mix(s.ClickColor.Value, Color.White, 0.45) : s.Glow;
            Func<double, int> n = c => Math.Max(1, (int)Math.Round(c * much));
            Action<K, double, double, Color, double, double> ring = (kind, from, to, c, life, w) => all.Add(new P { Kind = kind, X = x, Y = y, Size = from * k, Grow = (to - from) * k, Life = life, C = c, Width = w * k });
            Action<K, int, double, double, double, double, double, Color> fly = (kind, count, v1, v2, size, grav, life, c) =>
            {
                double turn = R(0, 6.28);
                for (int i = 0; i < count; i++)
                {
                    double an = turn + i * 6.283 / count + R(-0.25, 0.25), v = R(v1, v2) * k;
                    all.Add(new P { Kind = kind, X = x, Y = y, Vx = Math.Cos(an) * v, Vy = Math.Sin(an) * v, G = grav * k, Life = life * R(0.7, 1.1), Size = size * k * R(0.7, 1.25), C = i % 3 == 0 ? b : c, Rot = R(0, 360), Spin = R(-360, 360), Width = 2 * k });
                }
            };
            switch (e)
            {
                case "pow": ring(K.Glow, 22, 34, b, 0.2, 0); all.Add(new P { Kind = K.Pow, X = x, Y = y, Size = 9 * k, Grow = 17 * k, Life = 0.42, C = b, Rot = R(-12, 12), Width = 2.4 * k }); fly(K.Streak, n(8), 170, 250, 7, 0, 0.32, a); break;
                case "slash": all.Add(new P { Kind = K.Slash, X = x, Y = y, Size = 20 * k, Grow = 12 * k, Life = 0.26, C = Color.White, Rot = 35, Width = 5 * k }); all.Add(new P { Kind = K.Slash, X = x, Y = y, Size = 17 * k, Grow = 18 * k, Life = 0.36, C = b, Rot = 35, Width = 3 * k, Wait = 0.03 }); fly(K.Streak, n(6), 90, 220, 5, 260, 0.4, b); break;
                case "web": all.Add(new P { Kind = K.Web, X = x, Y = y, Size = 5 * k, Grow = 25 * k, Life = 0.75, C = Color.White, Rot = R(0, 45), Width = 1.5 * k }); break;
                case "ripple": ring(K.Ring, 3, 26, a, 0.5, 2.4); break;
                case "ring": ring(K.Ring, 4, 20, a, 0.42, 3); all.Add(new P { Kind = K.Ring, X = x, Y = y, Size = 2 * k, Grow = 30 * k, Life = 0.55, C = b, Width = 1.6 * k, Wait = 0.09 }); break;
                case "wave": for (int i = 0; i < 3; i++) all.Add(new P { Kind = K.Ring, X = x, Y = y, Size = 3 * k, Grow = (24 + i * 9) * k, Life = 0.62, C = i == 1 ? b : a, Width = (3.4 - i) * k, Wait = i * 0.075, Alpha = 0.8 }); ring(K.Glow, 10, 34, b, 0.4, 0); break;
                case "shock": ring(K.Glow, 26, 40, b, 0.22, 0); ring(K.Ring, 2, 44, Color.White, 0.34, 4.4); ring(K.Ring, 2, 36, a, 0.42, 2.4); break;
                case "burst": ring(K.Glow, 16, 30, a, 0.25, 0); fly(K.Streak, n(12), 150, 230, 9, 0, 0.42, a); break;
                case "sparks": ring(K.Glow, 12, 20, b, 0.18, 0); fly(K.Streak, n(14), 90, 260, 6, 420, 0.6, b); break;
                case "blast":
                    ring(K.Glow, 34, 14, b, 0.24, 0); ring(K.Ring, 2, 40, b, 0.36, 3); ring(K.Ring, 2, 24, Color.White, 0.24, 2);
                    fly(K.Streak, n(9), 170, 260, 12, 0, 0.3, b); fly(K.Dot, n(6), 40, 110, 2, 0, 0.6, b); break;
                case "shot":
                    ring(K.Glow, 24, 8, b, 0.14, 0); all.Add(new P { Kind = K.Marks, X = x, Y = y, Size = 9 * k, Grow = 15 * k, Life = 0.3, C = b, Width = 2.6 * k });
                    ring(K.Ring, 4, 30, a, 0.3, 1.6); fly(K.Streak, n(7), 120, 260, 5, 300, 0.4, Color.FromArgb(255, 214, 120));
                    all.Add(new P { Kind = K.Mist, X = x, Y = y, Vx = 6 * k, Vy = -22 * k, Size = 5 * k, Grow = 12 * k, Life = 0.7, C = Color.Silver, Alpha = 0.4, Wait = 0.06 }); break;
                case "zoom": all.Add(new P { Kind = K.Corners, X = x, Y = y, Size = 48 * k, Grow = -28 * k, Life = 0.42, C = a, Width = 2.4 * k }); ring(K.Ring, 34, 10, b, 0.36, 1.4); break;
                case "splash": ring(K.Ring, 3, 18, a, 0.36, 3); fly(K.Dot, n(12), 60, 190, 3.6, 520, 0.6, a); break;
                case "ink": for (int i = 0; i < n(7); i++) { double an = R(0, 6.28), d = R(0, 11) * k; all.Add(new P { Kind = K.Mist, X = x + Math.Cos(an) * d, Y = y + Math.Sin(an) * d, Vx = Math.Cos(an) * 14 * k, Vy = Math.Sin(an) * 14 * k, Size = 4 * k, Grow = R(9, 17) * k, Life = R(0.6, 1), C = i % 2 == 0 ? a : b, Alpha = 0.6 }); } break;
                case "bubbles": for (int i = 0; i < n(9); i++) all.Add(new P { Kind = K.Bubble, X = x + R(-6, 6) * k, Y = y + R(-4, 4) * k, Vx = R(-46, 46) * k, Vy = R(-70, 10) * k, G = -90 * k, Life = R(0.6, 1.1), Size = R(2, 5.4) * k, C = i % 2 == 0 ? a : b, Width = 1.3 * k }); break;
                case "fire": if (!s.ClickColor.HasValue) { a = Color.FromArgb(255, 90, 31); b = Color.FromArgb(255, 160, 40); } ring(K.Glow, 20, 34, a, 0.3, 0); for (int i = 0; i < n(16); i++) all.Add(new P { Kind = K.Glow, X = x + R(-5, 5) * k, Y = y + R(-3, 5) * k, Vx = R(-40, 40) * k, Vy = R(-60, 0) * k, G = -170 * k, Life = R(0.35, 0.75), Size = R(5, 10) * k, Grow = -4 * k, C = i % 3 == 0 ? Color.FromArgb(255, 236, 160) : i % 3 == 1 ? b : a }); break;
                case "shards": ring(K.Glow, 14, 28, b, 0.2, 0); fly(K.Shard, n(10), 90, 200, 6, 260, 0.6, a); break;
                case "snow": for (int i = 0; i < n(9); i++) { double an = R(0, 6.28); all.Add(new P { Kind = K.Flake, X = x, Y = y, Vx = Math.Cos(an) * R(30, 100) * k, Vy = Math.Sin(an) * R(30, 100) * k, G = 60 * k, Life = R(0.7, 1.2), Size = R(3, 6) * k, C = i % 2 == 0 ? Color.White : a, Spin = R(-120, 120), Width = 1.2 * k }); } break;
                case "stars": ring(K.Glow, 14, 26, b, 0.24, 0); fly(K.Star, n(9), 60, 170, 5.4, 0, 0.7, a); break;
                case "hearts": for (int i = 0; i < n(6); i++) all.Add(new P { Kind = K.Heart, X = x, Y = y, Vx = R(-60, 60) * k, Vy = R(-130, -40) * k, G = -20 * k, Life = R(0.7, 1.1), Size = R(4, 7.4) * k, C = i % 2 == 0 ? Color.FromArgb(255, 92, 138) : Color.FromArgb(255, 150, 184), Rot = R(-22, 22), Spin = R(-20, 20) }); break;
                case "paws": all.Add(new P { Kind = K.Paw, X = x, Y = y, Size = 13 * k, Grow = 3 * k, Life = 0.55, C = a, Rot = -20 }); fly(K.Paw, n(4), 60, 110, 4.6, 0, 0.7, b); break;
                case "petals": ring(K.Glow, 10, 22, b, 0.22, 0); fly(K.Petal, n(9), 50, 130, 4.8, 70, 1, a); foreach (var q in all.Where(q => q.Kind == K.Petal && q.Age == 0)) q.Spin *= 0.5; break;
                case "confetti": fly(K.Square, n(16), 80, 230, 3.8, 420, 0.9, a); for (int i = Math.Max(0, all.Count - n(16)); i < all.Count; i++) all[i].C = new[] { a, b, Color.FromArgb(74, 144, 255), Color.FromArgb(46, 204, 141), Color.FromArgb(255, 209, 102) }[i % 5]; break;
                case "bits": for (int i = 0; i < n(10); i++) all.Add(new P { Kind = K.Bar, X = x + (int)R(-4, 4) * 6 * k, Y = y, Vx = 0, Vy = R(-120, -40) * k, Life = R(0.4, 0.8), Size = R(2, 5) * k, C = i % 3 == 0 ? Color.White : b, Width = 2 * k, Drag = 1 }); ring(K.Ring, 3, 20, b, 0.34, 2); break;
                case "pixels": fly(K.Square, n(12), 80, 170, 3.4, 0, 0.45, a); foreach (var q in all.Skip(Math.Max(0, all.Count - n(12)))) { q.Rot = q.Spin = 0; } break;
                case "coin": all.Add(new P { Kind = K.Coin, X = x, Y = y - 6 * k, Vy = -190 * k, G = 430 * k, Drag = 0.6, Life = 0.72, Size = 8 * k, C = Color.FromArgb(255, 204, 51), Spin = 900 }); break;
                case "glitch": for (int i = 0; i < n(9); i++) all.Add(new P { Kind = K.Square, X = x + R(-16, 16) * k, Y = y + R(-14, 14) * k, Vx = (rnd.Next(2) * 2 - 1) * R(40, 220) * k, Life = R(0.12, 0.34), Size = R(2, 4) * k, Width = R(3, 7), C = i % 3 == 0 ? Color.FromArgb(35, 230, 255) : i % 3 == 1 ? a : b, Wait = R(0, 0.1) }); break;
                case "boo": ring(K.Ring, 6, 30, a, 0.4, 2); for (int i = 0; i < n(6); i++) all.Add(new P { Kind = K.Mist, X = x + R(-8, 8) * k, Y = y + R(-6, 8) * k, Vx = R(-34, 34) * k, Vy = R(-60, -10) * k, Size = 4 * k, Grow = 10 * k, Life = R(0.5, 0.9), C = i % 2 == 0 ? Color.White : b, Alpha = 0.55 }); break;
            }
            if (s.Duration != 1) foreach (var q in all) if (q.Age == 0) { q.Life *= s.Duration; q.Vx /= s.Duration; q.Vy /= s.Duration; q.G /= s.Duration * s.Duration; q.Wait *= s.Duration; q.Age = 1e-6; }
        }

        /// <summary>A dark collection still needs an effect that can be seen.</summary>
        static Color Bright(Color a, Color b) { return a.GetBrightness() < 0.2 || a.GetBrightness() > 0.8 ? b : a; }

        void Follow()
        {
            moved = false;
            var s = set; W.Pt p; W.GetCursorPos(out p);
            double dx = p.X - last.X, dy = p.Y - last.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (s.Trail == "none" || far < 1) return;
            var from = last; last = p;
            if (Paused() || far > 1500) return;
            scale = W.ScaleAt(p); Leave(from, p, clock.Elapsed.TotalSeconds);
        }

        void Leave(W.Pt from, W.Pt p, double t)
        {
            var s = set; double dx = p.X - from.X, dy = p.Y - from.Y, far = Math.Sqrt(dx * dx + dy * dy);
            double k = scale * (0.55 + 0.45 * s.Size / 40), len = s.TrailLength, w = s.TrailIntensity;
            Color a = s.TrailColor ?? Bright(s.Main, s.Glow), b = s.TrailColor.HasValue ? Mix(s.TrailColor.Value, Color.White, 0.4) : s.Glow;
            if (s.Trail == "ribbon") { path.Add(new double[] { p.X, p.Y, t }); if (path.Count == 1) path.Insert(0, new double[] { from.X, from.Y, t - 0.016 }); return; }
            double step = (s.Trail == "paws" ? 34 : s.Trail == "dots" ? 7 : s.Trail == "pixels" ? 9 : 10) * k / Math.Max(0.5, w), at = left;
            int made = 0;
            for (; at <= far && made < 40; at += step, made++)
            {
                double u = at / far, x = from.X + dx * u, y = from.Y + dy * u;
                var q = new P { X = x, Y = y, Life = 0.5 * len * R(0.75, 1.15), Size = 3 * k, C = rnd.Next(3) == 0 ? b : a, Alpha = Math.Min(1, 0.5 + 0.35 * w) };
                switch (s.Trail)
                {
                    case "dots": q.Kind = K.Dot; q.Life = 0.4 * len; q.Grow = -2.6 * k; break;
                    case "sparks": q.Kind = K.Streak; q.Vx = R(-50, 50) * k; q.Vy = R(-50, 50) * k; q.G = 200 * k; q.Size = 4 * k; q.Width = 1.4 * k; break;
                    case "stardust": q.Kind = rnd.Next(3) == 0 ? K.Star : K.Glow; q.X += R(-5, 5) * k; q.Y += R(-5, 5) * k; q.Vy = 14 * k; q.Size = R(1.6, 4.2) * k; q.Spin = 90; q.Life *= 1.5; break;
                    case "bubbles": q.Kind = K.Bubble; q.X += R(-4, 4) * k; q.Vx = R(-10, 10) * k; q.Vy = -24 * k; q.Size = R(1.6, 4) * k; q.Width = 1.1 * k; q.Life *= 1.4; break;
                    case "mist": q.Kind = K.Mist; q.Size = 4 * k; q.Grow = 7 * k; q.Alpha *= 0.45; q.Life *= 1.3; break;
                    case "fire": q.Kind = K.Glow; if (!s.TrailColor.HasValue) q.C = rnd.Next(2) == 0 ? Color.FromArgb(255, 90, 31) : Color.FromArgb(255, 160, 40); q.Vy = -46 * k; q.Vx = R(-12, 12) * k; q.Size = R(4, 7) * k; q.Grow = -4 * k; if (rnd.Next(4) == 0) q.C = Color.FromArgb(255, 236, 160); break;
                    case "snow": q.Kind = K.Flake; q.X += R(-6, 6) * k; q.Vy = 34 * k; q.Vx = R(-12, 12) * k; q.Size = R(2, 4) * k; q.Width = k; q.Spin = 80; q.Life *= 1.7; if (rnd.Next(2) == 0) q.C = Color.White; break;
                    case "ink": q.Kind = K.Mist; q.Size = R(2, 5) * k; q.Grow = 3 * k; q.Alpha *= 0.75; break;
                    case "petals": q.Kind = K.Petal; q.X += R(-6, 6) * k; q.Vx = R(-16, 16) * k; q.Vy = 26 * k; q.Size = R(2.4, 4) * k; q.Rot = R(0, 360); q.Spin = R(-120, 120); q.Life *= 1.6; break;
                    case "confetti": q.Kind = K.Square; q.Vx = R(-30, 30) * k; q.Vy = R(-30, 10) * k; q.G = 160 * k; q.Size = 2.6 * k; q.Spin = 400; q.Rot = R(0, 90); q.Life *= 1.4; q.C = new[] { a, b, Color.FromArgb(74, 144, 255), Color.FromArgb(46, 204, 141) }[rnd.Next(4)]; break;
                    case "bits": q.Kind = K.Bar; q.Vy = 40 * k; q.Size = R(1.5, 4) * k; q.Width = 1.8 * k; break;
                    case "pixels": q.Kind = K.Square; q.Size = 2.4 * k; double cell = Math.Max(2, Math.Round(5 * k)); q.X = Math.Round(x / cell) * cell; q.Y = Math.Round(y / cell) * cell; break;
                    case "paws": q.Kind = K.Paw; side = -side; double an = Math.Atan2(dy, dx); q.X += -Math.Sin(an) * side * 6 * k; q.Y += Math.Cos(an) * side * 6 * k; q.Rot = an * 57.3 + 90; q.Size = 5 * k; q.Life = 0.9 * len; q.C = a; break;
                }
                q.Wait = -0.0001; all.Add(q);
            }
            left = Math.Max(0, Math.Min(step, at - far));
            if (all.Count > 420) all.RemoveRange(0, all.Count - 420);
        }
        double left; int side = 1;

        void Step()
        {
            now = clock.Elapsed.TotalSeconds; double dt = Math.Min(0.05, Math.Max(0.001, now - before)); before = now;
            if (moved) Follow();
            Act();
            Move(dt);
        }

        void Move(double dt)
        {
            double keep = 0.26 * set.TrailLength;
            while (path.Count > 0 && now - path[0][2] > keep) path.RemoveAt(0);
            double x1 = 1e9, y1 = 1e9, x2 = -1e9, y2 = -1e9;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var p = all[i];
                if (p.Wait > 0) { p.Wait -= dt; continue; }
                p.Age += dt; if (p.Age >= p.Life) { all.RemoveAt(i); continue; }
                double d = Math.Exp(-p.Drag * dt); p.Vx *= d; p.Vy = p.Vy * d + p.G * dt; p.X += p.Vx * dt; p.Y += p.Vy * dt; p.Rot += p.Spin * dt;
                double r = Math.Max(p.Size, p.Size + p.Grow) * 1.6 + p.Width * 2 + 6;
                x1 = Math.Min(x1, p.X - r); y1 = Math.Min(y1, p.Y - r); x2 = Math.Max(x2, p.X + r); y2 = Math.Max(y2, p.Y + r);
            }
            double pad = 12 * scale * set.TrailIntensity + 4;
            foreach (var q in path) { x1 = Math.Min(x1, q[0] - pad); y1 = Math.Min(y1, q[1] - pad); x2 = Math.Max(x2, q[0] + pad); y2 = Math.Max(y2, q[1] + pad); }
            if (x2 < x1) { if (shown) { W.ShowWindow(window, 0); shown = false; } return; }
            int ox = (int)Math.Floor(x1), oy = (int)Math.Floor(y1), w = Math.Min(4096, (int)Math.Ceiling(x2) - ox), h = Math.Min(4096, (int)Math.Ceiling(y2) - oy);
            Room(w, h);
            g.ResetTransform(); g.SetClip(new Rectangle(0, 0, w, h)); g.Clear(Color.Transparent);
            g.TranslateTransform(-ox, -oy);
            Ribbon(keep);
            foreach (var p in all) if (p.Wait <= 0) Draw(p);
            g.Flush(FlushIntention.Sync);
            if (window == IntPtr.Zero) return; // drawn for a picture
            var at = new W.Pt { X = ox, Y = oy }; var size = new W.Sz { W = w, H = h }; var zero = new W.Pt(); var b = new W.Blend { Alpha = 255, Format = 1 };
            W.UpdateLayeredWindow(window, IntPtr.Zero, ref at, ref size, dc, ref zero, 0, ref b, 2);
            if (!shown) { W.SetWindowPos(window, (IntPtr)(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010 | 0x0040); shown = true; }
            Frames++;
        }

        Effects(EffectSettings s) { set = s; dc = W.CreateCompatibleDC(IntPtr.Zero); }

        /// <summary>A picture of every effect at some moments, made without a window.</summary>
        public static void Sheet(string path, EffectSettings s, bool light)
        {
            var moments = new[] { 0.05, 0.13, 0.25, 0.4, 0.6 }; int cell = 118, rows = (Clicks.Length + 1) / 2;
            using (var o = new Bitmap(cell * moments.Length * 2 + 20, cell * rows + 90 * ((Trails.Length + 1) / 2)))
            using (var og = Graphics.FromImage(o))
            {
                og.Clear(light ? Color.FromArgb(242, 244, 248) : Color.FromArgb(32, 38, 52));
                for (int n = 0; n < Clicks.Length + Trails.Length; n++)
                {
                    bool trail = n >= Clicks.Length; int i = trail ? n - Clicks.Length : n, ox = i % 2 * (cell * moments.Length + 20), oy = trail ? cell * rows + i / 2 * 90 : i / 2 * cell;
                    string e = trail ? Trails[i] : Clicks[i];
                    if (trail) s.Trail = e;
                    var fx = new Effects(s); W.Pt last = new W.Pt { X = 30, Y = 60 };
                    if (!trail) fx.Spawn(e, 59, 59);
                    double done = 0; int k = 0;
                    for (int f = 1; f <= 36; f++)
                    {
                        double t = f / 60.0; fx.now = t;
                        if (trail) { var p = new W.Pt { X = 30 + f * 13, Y = 50 + (int)(24 * Math.Sin(f / 6.0)) }; if (e == "ribbon") fx.path.Add(new double[] { p.X, p.Y, t }); else fx.Leave(last, p, t); last = p; }
                        fx.Move(t - done); done = t;
                        if (!trail && k < moments.Length && t >= moments[k]) { fx.Copy(og, ox + k * cell, oy); k++; }
                    }
                    if (trail) fx.Copy(og, ox, oy);
                    og.DrawString(e, SystemFonts.DefaultFont, light ? Brushes.Black : Brushes.White, ox + 3, oy + 3);
                    fx.Free(); W.DeleteDC(fx.dc);
                }
                o.Save(path, ImageFormat.Png);
            }
        }

        void Copy(Graphics o, int x, int y) { var was = g; g = o; o.SmoothingMode = SmoothingMode.AntiAlias; var st = o.Save(); o.TranslateTransform(x, y); Ribbon(0.26 * set.TrailLength); foreach (var p in all) if (p.Wait <= 0) Draw(p); o.Restore(st); g = was; }

        void Room(int w, int h)
        {
            if (surface != null && w <= wide && h <= high) return;
            int nw = Math.Max(wide, (w + 127) & ~127), nh = Math.Max(high, (h + 127) & ~127);
            Free(); wide = nw; high = nh;
            var bi = new W.Header { Size = 40, Width = wide, Height = -high, Planes = 1, Bits = 32 }; IntPtr bits;
            dib = W.CreateDIBSection(IntPtr.Zero, ref bi, 0, out bits, IntPtr.Zero, 0); old = W.SelectObject(dc, dib);
            surface = new Bitmap(wide, high, wide * 4, PixelFormat.Format32bppPArgb, bits);
            g = Graphics.FromImage(surface); g.SmoothingMode = SmoothingMode.AntiAlias; g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        }

        void Free()
        {
            if (g != null) g.Dispose(); if (surface != null) surface.Dispose(); g = null; surface = null;
            if (dib != IntPtr.Zero) { W.SelectObject(dc, old); W.DeleteObject(dib); dib = IntPtr.Zero; }
            foreach (var b in glows.Values) b.Dispose(); glows.Clear();
        }

        // ------------------------------------------------------------------ drawing

        readonly Dictionary<long, Bitmap> glows = new Dictionary<long, Bitmap>();

        /// <summary>
        /// A soft light. Each one is made once for its color, size and strength, in steps too small
        /// to be seen, and then only copied: scaling and fading one for each particle costs far more.
        /// </summary>
        void Glow(double x, double y, double r, Color c, double al, bool soft = false)
        {
            if (r < 0.5 || al <= 0.02) return;
            int size = Math.Max(2, r < 24 ? (int)Math.Round(r) * 2 : (int)Math.Round(r / 4) * 8), level = Math.Max(1, (int)Math.Round(Math.Min(1, al) * 16));
            long key = ((long)(c.ToArgb() & 0xFFFFFF) << 32) | (long)size << 8 | (long)level << 1 | (soft ? 1L : 0);
            Bitmap b;
            if (!glows.TryGetValue(key, out b))
            {
                if (glows.Count > 600) { foreach (var o in glows.Values) o.Dispose(); glows.Clear(); }
                b = new Bitmap(size, size, PixelFormat.Format32bppPArgb);
                double f = level / 16.0; Color heart = soft ? c : Mix(c, Color.White, 0.55);
                using (var gg = Graphics.FromImage(b))
                using (var pa = new GraphicsPath())
                {
                    pa.AddEllipse(0, 0, size, size);
                    using (var br = new PathGradientBrush(pa))
                    {
                        br.InterpolationColors = new ColorBlend { Positions = new[] { 0f, 0.35f, 0.7f, 1f }, Colors = new[] { Color.FromArgb(0, c), Color.FromArgb((int)(60 * f), c), Color.FromArgb((int)(190 * f), c), Color.FromArgb((int)((soft ? 225 : 255) * f), heart) } };
                        gg.FillPath(br, pa);
                    }
                }
                glows[key] = b;
            }
            g.DrawImageUnscaled(b, (int)Math.Round(x - size / 2.0), (int)Math.Round(y - size / 2.0));
        }

        void Ribbon(double keep)
        {
            if (path.Count < 2) return;
            var s = set; double k = scale * s.TrailIntensity * (0.6 + 0.4 * s.Size / 40); Color a = s.TrailColor ?? Bright(s.Main, s.Glow), b = s.TrailColor.HasValue ? Mix(a, Color.White, 0.4) : s.Second.GetBrightness() > 0.3 ? s.Second : s.Glow;
            for (int pass = 0; pass < 2; pass++)
                for (int i = 1; i < path.Count; i++)
                {
                    double u = 1 - (now - path[i][2]) / keep; if (u <= 0) continue;
                    using (var pen = new Pen(Color.FromArgb((int)((pass == 0 ? 70 : 220) * u), Mix(b, a, u)), (float)Math.Max(0.6, (pass == 0 ? 11 : 4.6) * k * u)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                        g.DrawLine(pen, (float)path[i - 1][0], (float)path[i - 1][1], (float)path[i][0], (float)path[i][1]);
                }
        }

        void Draw(P p)
        {
            double t = p.Age / p.Life, ease = 1 - Math.Pow(1 - t, 3), al = p.Alpha * (t < 0.12 && p.Kind == K.Mist ? t / 0.12 : 1) * (1 - t * t), r = p.Kind == K.Ring || p.Kind == K.Corners || p.Kind == K.Marks || p.Kind == K.Paw || p.Kind == K.Pow || p.Kind == K.Web ? p.Size + p.Grow * ease : p.Size + p.Grow * t;
            if (al <= 0.01 || r <= 0.2) return;
            float x = (float)p.X, y = (float)p.Y, f = (float)r; Color c = Color.FromArgb((int)(255 * Math.Min(1, al)), p.C);
            switch (p.Kind)
            {
                case K.Glow: Glow(p.X, p.Y, r * 1.5, p.C, al); return;
                case K.Mist: Glow(p.X, p.Y, r * 1.5, p.C, al, true); return;
                case K.Dot: using (var b = new SolidBrush(c)) g.FillEllipse(b, x - f, y - f, f * 2, f * 2); return;
                case K.Ring:
                    float w = (float)Math.Max(0.5, p.Width * (1 - t * 0.75));
                    using (var o = new Pen(Color.FromArgb((int)(c.A * 0.3), Color.Black), w + 1.6f)) g.DrawEllipse(o, x - f, y - f, f * 2, f * 2); // seen on white too
                    using (var q = new Pen(c, w)) g.DrawEllipse(q, x - f, y - f, f * 2, f * 2); return;
                case K.Streak:
                    double v = Math.Sqrt(p.Vx * p.Vx + p.Vy * p.Vy); if (v < 1) return; float ux = (float)(p.Vx / v * r * 1.3), uy = (float)(p.Vy / v * r * 1.3);
                    using (var q = new Pen(c, (float)(p.Width * (1 - t * 0.6))) { StartCap = LineCap.Round, EndCap = LineCap.Round }) g.DrawLine(q, x - ux, y - uy, x, y); return;
                case K.Bubble:
                    using (var b = new SolidBrush(Color.FromArgb(c.A / 6, p.C))) g.FillEllipse(b, x - f, y - f, f * 2, f * 2);
                    using (var q = new Pen(c, (float)p.Width)) { g.DrawEllipse(q, x - f, y - f, f * 2, f * 2); g.DrawArc(q, x - f * 0.6f, y - f * 0.6f, f * 1.2f, f * 1.2f, 190, 60); } return;
                case K.Coin:
                    float cw = (float)(f * Math.Max(0.12, Math.Abs(Math.Cos(p.Rot * Math.PI / 180))));
                    using (var o = new SolidBrush(Color.FromArgb(c.A, 90, 50, 0))) g.FillEllipse(o, x - cw - 1.4f, y - f - 1.4f, cw * 2 + 2.8f, f * 2 + 2.8f);
                    using (var b = new SolidBrush(c)) g.FillEllipse(b, x - cw, y - f, cw * 2, f * 2);
                    using (var b = new SolidBrush(Color.FromArgb(c.A, 255, 240, 170))) g.FillRectangle(b, x - cw * 0.3f, y - f * 0.5f, cw * 0.6f, f); return;
            }
            var was = g.Save(); g.TranslateTransform(x, y); g.RotateTransform((float)p.Rot);
            using (var b = new SolidBrush(c))
            using (var q = new Pen(c, (float)Math.Max(0.8, p.Width)) { StartCap = LineCap.Round, EndCap = LineCap.Round })
                switch (p.Kind)
                {
                    case K.Pow:
                        var pw = new PointF[20]; for (int i = 0; i < 20; i++) { double an = i * Math.PI / 10, m = f * (i % 2 == 0 ? (i % 4 == 0 ? 1.25 : 0.95) : 0.62); pw[i] = new PointF((float)(Math.Sin(an) * m), (float)(-Math.Cos(an) * m)); }
                        g.FillPolygon(b, pw); using (var o = new Pen(Color.FromArgb(c.A, 40, 16, 40), (float)p.Width) { LineJoin = LineJoin.Round }) g.DrawPolygon(o, pw);
                        for (int i = 0; i < 20; i++) pw[i] = new PointF(pw[i].X * 0.5f, pw[i].Y * 0.5f); using (var o = new SolidBrush(Color.FromArgb(c.A, 255, 255, 255))) g.FillPolygon(o, pw); break;
                    case K.Slash: using (var h = new GraphicsPath()) { float open = f * (0.5f + 0.5f * (float)ease), thick = (float)(p.Width * (1 - t)) * 1.6f; h.AddBezier(-open, 0, -open * 0.4f, -thick, open * 0.4f, -thick, open, 0); h.AddBezier(open, 0, open * 0.4f, thick, -open * 0.4f, thick, -open, 0); g.FillPath(b, h); } break;
                    case K.Web:
                        using (var o = new Pen(Color.FromArgb(c.A / 3, 0, 0, 0), q.Width + 1.4f)) foreach (var pen in new[] { o, q })
                            for (int i = 0; i < 8; i++)
                            {
                                double a1 = i * Math.PI / 4, a2 = a1 + Math.PI / 4; g.DrawLine(pen, 0, 0, (float)(Math.Sin(a1) * f), (float)(Math.Cos(a1) * f));
                                foreach (var m in new[] { 0.36, 0.64, 0.92 }) { float px1 = (float)(Math.Sin(a1) * f * m), py1 = (float)(Math.Cos(a1) * f * m), px2 = (float)(Math.Sin(a2) * f * m), py2 = (float)(Math.Cos(a2) * f * m), mx = (px1 + px2) * 0.42f, my = (py1 + py2) * 0.42f; g.DrawCurve(pen, new[] { new PointF(px1, py1), new PointF(mx, my), new PointF(px2, py2) }); }
                            }
                        break;
                    case K.Square: float sw = p.Width > 2.9 ? f * (float)p.Width / 2 : f; g.FillRectangle(b, -sw, -f, sw * 2, f * 2 * (p.Width > 2.9 ? 0.5f : 1)); break;
                    case K.Bar: g.DrawLine(q, 0, -f, 0, f); break;
                    case K.Petal: using (var h = new GraphicsPath()) { h.AddBezier(0, f * 1.2f, -f * 1.3f, 0, -f * 0.7f, -f * 1.1f, 0, -f * 0.8f); h.AddBezier(0, -f * 0.8f, f * 0.7f, -f * 1.1f, f * 1.3f, 0, 0, f * 1.2f); g.FillPath(b, h); } break;
                    case K.Shard: g.FillPolygon(b, new[] { new PointF(0, -f * 1.3f), new PointF(f * 0.5f, f * 0.5f), new PointF(-f * 0.6f, f * 0.8f) }); break;
                    case K.Star: var st = new PointF[8]; for (int i = 0; i < 8; i++) { double an = i * Math.PI / 4, m = i % 2 == 0 ? f * 1.3 : f * 0.36; st[i] = new PointF((float)(Math.Sin(an) * m), (float)(-Math.Cos(an) * m)); } g.FillPolygon(b, st); break;
                    case K.Flake: for (int i = 0; i < 3; i++) { g.DrawLine(q, 0, -f, 0, f); g.DrawLine(q, -f * 0.3f, -f * 0.85f, 0, -f * 0.5f); g.DrawLine(q, f * 0.3f, -f * 0.85f, 0, -f * 0.5f); g.RotateTransform(60); } break;
                    case K.Heart: using (var h = new GraphicsPath()) { h.AddBezier(0, f, -f * 1.9f, -f * 0.3f, -f * 0.9f, -f * 1.4f, 0, -f * 0.4f); h.AddBezier(0, -f * 0.4f, f * 0.9f, -f * 1.4f, f * 1.9f, -f * 0.3f, 0, f); g.FillPath(b, h); } break;
                    case K.Paw: g.FillEllipse(b, -f * 0.55f, -f * 0.1f, f * 1.1f, f * 0.9f); for (int i = 0; i < 4; i++) { float px = (i - 1.5f) * f * 0.48f, py = i == 0 || i == 3 ? -f * 0.38f : -f * 0.72f; g.FillEllipse(b, px - f * 0.2f, py - f * 0.25f, f * 0.4f, f * 0.5f); } break;
                    case K.Marks: for (int i = 0; i < 4; i++) { g.RotateTransform(i == 0 ? 45 : 90); g.DrawLine(q, f * 0.55f, 0, f, 0); } break;
                    case K.Corners: for (int i = 0; i < 4; i++) { g.DrawLines(q, new[] { new PointF(-f, -f * 0.5f), new PointF(-f, -f), new PointF(-f * 0.5f, -f) }); g.RotateTransform(90); } break;
                }
            g.Restore(was);
        }
    }

    internal static class Ids
    {
        static readonly Dictionary<Role, uint> all = new Dictionary<Role, uint> { { Role.Arrow, 32512 }, { Role.IBeam, 32513 }, { Role.Wait, 32514 }, { Role.Crosshair, 32515 }, { Role.UpArrow, 32516 }, { Role.NWPen, 32631 }, { Role.SizeNWSE, 32642 }, { Role.SizeNESW, 32643 }, { Role.SizeWE, 32644 }, { Role.SizeNS, 32645 }, { Role.SizeAll, 32646 }, { Role.No, 32648 }, { Role.Hand, 32649 }, { Role.AppStarting, 32650 }, { Role.Help, 32651 }, { Role.Pin, 32671 }, { Role.Person, 32672 } };
        public static uint Of(Role r) { return all[r]; }
    }
}
