using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace Vitra.Capture
{
    /// <summary>Laser, clicks and keys: drawn over the region, by the frame, and only while there is something to draw.</summary>
    sealed class Lights : IDisposable
    {
        sealed class Click { public Point At; public int Kind; public double Born; }
        sealed class Word { public string Text; public double Born; public int Times = 1; }

        readonly Board board; readonly DrawingVisual art; readonly Stopwatch clock = Stopwatch.StartNew(); readonly DispatcherTimer ask;
        readonly List<KeyValuePair<Point, double>> path = new List<KeyValuePair<Point, double>>(); readonly List<Click> clicks = new List<Click>(); readonly List<Word> words = new List<Word>();
        readonly HashSet<string> mine; bool running, left, right, laser; Point lastAt; double lastTime = -9; HwndSource ear;

        public Lights(Board board, IEnumerable<string> ownShortcuts)
        {
            this.board = board; art = board.Effects.Add(); mine = new HashSet<string>(ownShortcuts.Select(Plain));
            ask = new DispatcherTimer(DispatcherPriority.Input) { Interval = TimeSpan.FromMilliseconds(12) }; ask.Tick += delegate { Buttons(); }; Refresh();
        }

        public bool Laser { get { return laser; } set { laser = value; if (value) Run(); } }

        /// <summary>After an option changed: what isn't used isn't listened to.</summary>
        public void Refresh()
        {
            if (Set.On("clicks.enabled")) ask.Start(); else ask.Stop();
            bool keys = Set.On("keys.enabled");
            if (keys && ear == null)
            {
                ear = new HwndSource(new HwndSourceParameters("Vitra.Capture.Keys") { ParentWindow = new IntPtr(-3), WindowStyle = 0 }); ear.AddHook(Hear);
                Win.RegisterRawInputDevices(new[] { new Win.RawDevice { Page = 1, Usage = 6, Flags = 0x100, Target = ear.Handle } }, 1, Marshal.SizeOf(typeof(Win.RawDevice)));
            }
            else if (!keys && ear != null) Deaf();
        }
        void Deaf() { Win.RegisterRawInputDevices(new[] { new Win.RawDevice { Page = 1, Usage = 6, Flags = 1, Target = IntPtr.Zero } }, 1, Marshal.SizeOf(typeof(Win.RawDevice))); ear.Dispose(); ear = null; words.Clear(); }

        public void Dispose() { ask.Stop(); if (ear != null) Deaf(); if (running) CompositionTarget.Rendering -= Frame; running = false; }

        double Now { get { return clock.Elapsed.TotalSeconds; } }
        void Run() { if (running) return; running = true; CompositionTarget.Rendering += Frame; }
        Point Mouse { get { Win.Spot p; Win.GetCursorPos(out p); return new Point(p.X - board.Region.L, p.Y - board.Region.T); } }
        bool Inside(Point p) { return p.X >= 0 && p.Y >= 0 && p.X < board.Region.W && p.Y < board.Region.H; }

        void Buttons()
        {
            // (The lower bit: pressed since the last time, also when it was quicker than this.)
            short l = Win.GetAsyncKeyState(1), r = Win.GetAsyncKeyState(2); bool nl = (l & 0x8000) != 0, nr = (r & 0x8000) != 0; var p = Mouse;
            if ((nl && !left || !nl && !left && (l & 1) != 0) && Inside(p) && board.Tool == Tool.Use)
            {
                bool twice = Now - lastTime < Win.GetDoubleClickTime() / 1000.0 && (p - lastAt).Length < 6; clicks.Add(new Click { At = p, Kind = twice ? 2 : 0, Born = Now }); lastTime = twice ? -9 : Now; lastAt = p; Run();
            }
            if ((nr && !right || !nr && !right && (r & 1) != 0) && Inside(p) && board.Tool == Tool.Use) { clicks.Add(new Click { At = p, Kind = 1, Born = Now }); Run(); }
            left = nl; right = nr;
        }

        // -------------------------------------------------------------- keys: only shortcuts, never what is typed

        readonly byte[] raw = new byte[64];
        IntPtr Hear(IntPtr h, int m, IntPtr w, IntPtr l, ref bool done)
        {
            if (m != 0xFF) return IntPtr.Zero;
            int size = raw.Length, header = 8 + 2 * IntPtr.Size;
            if (Win.GetRawInputData(l, 0x10000003, raw, ref size, header) <= 0) return IntPtr.Zero;
            int vk = BitConverter.ToUInt16(raw, header + 6), flags = BitConverter.ToUInt16(raw, header + 2);
            if ((flags & 1) == 0) Pressed(vk); // going down
            return IntPtr.Zero;
        }

        static bool Down(int k) { return (Win.GetAsyncKeyState(k) & 0x8000) != 0; }
        void Pressed(int vk)
        {
            if (vk == 0 || vk == 255 || vk >= 0x10 && vk <= 0x12 || vk >= 0xA0 && vk <= 0xA5 || vk == 0x5B || vk == 0x5C || vk == 0x14 || vk == 0x90) return;
            string text = Combination(vk, Down(0x11), Down(0x12), Down(0x10), Down(0x5B) || Down(0x5C), Down(0xA5)); if (text == null || mine.Contains(Plain(text))) return;
            var had = words.LastOrDefault(); if (had != null && had.Text == text && Now - had.Born < Set.N("keys.seconds")) { if (Now - had.Born > 0.12) had.Times++; had.Born = Now; }
            else { words.Add(new Word { Text = text, Born = Now }); if (words.Count > 3) words.RemoveAt(0); }
            Run();
        }

        /// <summary>What to show for a key, or null for what somebody is typing: letters, numbers and signs alone, with Shift, or with AltGr.</summary>
        internal static string Combination(int vk, bool ctrl, bool alt, bool shift, bool win, bool altGr)
        {
            string name = Name(vk); bool plain = vk >= 0x30 && vk <= 0x5A || vk >= 0x60 && vk <= 0x6F || vk >= 0xBA && vk <= 0xE2 || vk == 0x20 || vk == 0x08 || vk == 0xE7;
            if (name == null || altGr || plain && !ctrl && !alt && !win) return null;
            var parts = new List<string>(); if (win) parts.Add("Win"); if (ctrl) parts.Add("Ctrl"); if (alt) parts.Add("Alt"); if (shift) parts.Add("Shift"); parts.Add(name); return string.Join(" + ", parts);
        }

        static string Name(int vk)
        {
            if (vk >= 0x30 && vk <= 0x39 || vk >= 0x41 && vk <= 0x5A) return ((char)vk).ToString(); if (vk >= 0x60 && vk <= 0x69) return ((char)(vk - 0x30)).ToString(); if (vk >= 0x70 && vk <= 0x87) return "F" + (vk - 0x6F);
            switch (vk)
            {
                case 0x08: return "Backspace"; case 0x09: return "Tab"; case 0x0D: return "Enter"; case 0x1B: return "Esc"; case 0x20: return Lang.T("Space", "Espaço"); case 0x21: return "Page Up"; case 0x22: return "Page Down"; case 0x23: return "End"; case 0x24: return "Home";
                case 0x25: return "←"; case 0x26: return "↑"; case 0x27: return "→"; case 0x28: return "↓"; case 0x2C: return "Print Screen"; case 0x2D: return "Insert"; case 0x2E: return "Delete";
            }
            if (vk >= 0x6A && vk <= 0x6F || vk >= 0xBA && vk <= 0xE2) { char c = (char)(Win.MapVirtualKey((uint)vk, 2) & 0x7FFF); if (c > 32) return char.ToUpper(c).ToString(); }
            return null;
        }
        static string Plain(string s) { return new string(s.ToLowerInvariant().Where(c => c != ' ').ToArray()).Replace("espaço", "space"); }

        // -------------------------------------------------------------- drawing

        void Frame(object s, EventArgs e)
        {
            double now = Now, keep = Math.Max(0.5, Set.N("keys.seconds")); clicks.RemoveAll(c => now - c.Born > 0.7); words.RemoveAll(w => now - w.Born > keep + 0.35);
            using (var dc = art.RenderOpen())
            {
                foreach (var c in clicks) Ring(dc, c.Kind, c.At, now - c.Born, Set.S("clicks.style"), 1);
                if (laser) Beam(dc, now); else path.Clear();
                Keys(dc, now, keep);
            }
            if (!laser && clicks.Count == 0 && words.Count == 0) { running = false; CompositionTarget.Rendering -= Frame; }
        }

        static Color A(Color c, double a) { return Color.FromArgb((byte)(Math.Max(0, Math.Min(1, a)) * 255), c.R, c.G, c.B); }

        void Beam(DrawingContext dc, double now)
        {
            var p = Mouse; double trail = Set.N("laser.trail") / 100 * 0.7;
            if (path.Count == 0 || path[path.Count - 1].Key != p) path.Add(new KeyValuePair<Point, double>(p, now)); path.RemoveAll(x => now - x.Value > trail);
            Dot(dc, path, Inside(p) ? p : new Point(double.NaN, 0), now);
        }

        internal static void Dot(DrawingContext dc, List<KeyValuePair<Point, double>> path, Point p, double now)
        {
            var color = Set.C("laser.color"); double size = Set.N("laser.size"), glow = Set.N("laser.glow") / 100, trail = Set.N("laser.trail") / 100 * 0.7;
            for (int i = 1; i < path.Count; i++) { double k = 1 - (now - path[i].Value) / Math.Max(0.01, trail); if (k <= 0) continue; dc.DrawLine(new Pen(new SolidColorBrush(A(color, k * 0.55)), Math.Max(1, size * 0.75 * k)) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, path[i - 1].Key, path[i].Key); }
            if (double.IsNaN(p.X)) return;
            if (glow > 0) { var g = new RadialGradientBrush(A(color, 0.75 * glow), A(color, 0)); dc.DrawEllipse(g, null, p, size * 1.7, size * 1.7); }
            dc.DrawEllipse(new SolidColorBrush(color), null, p, size / 2, size / 2); dc.DrawEllipse(new SolidColorBrush(A(Colors.White, 0.85)), null, p, size / 5, size / 5);
        }

        internal static void Ring(DrawingContext dc, int kind, Point at, double t, string style, double scale)
        {
            var color = Set.C(kind == 0 ? "clicks.left" : kind == 1 ? "clicks.right" : "clicks.double"); double size = Set.N("clicks.size") * scale, k = Math.Min(1, t / 0.6), o = 1 - Math.Pow(1 - k, 3), gone = 1 - k;
            if (style == "spark")
            {
                int n = kind == 2 ? 14 : 8; for (int i = 0; i < n; i++) { double a = Math.PI * 2 * i / n + (kind == 1 ? Math.PI / 8 : 0); var v = new Vector(Math.Cos(a), Math.Sin(a)); dc.DrawLine(new Pen(new SolidColorBrush(A(color, gone)), 3.5) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, at + v * size * (0.18 + o * 0.42), at + v * size * (0.3 + o * 0.7)); }
                return;
            }
            if (style == "drop") { dc.DrawEllipse(new SolidColorBrush(A(color, gone * 0.5)), null, at, size * (0.25 + 0.45 * o), size * (0.25 + 0.45 * o)); if (kind == 2) dc.DrawEllipse(new SolidColorBrush(A(color, gone * 0.35)), null, at, size * o * 0.9, size * o * 0.9); }
            else
            {
                dc.DrawEllipse(null, new Pen(new SolidColorBrush(A(color, gone)), 3.5 * (1 - k * 0.5)), at, size * (0.2 + 0.6 * o), size * (0.2 + 0.6 * o));
                if (kind == 2) { double k2 = Math.Max(0, Math.Min(1, (t - 0.1) / 0.6)), o2 = 1 - Math.Pow(1 - k2, 3); dc.DrawEllipse(null, new Pen(new SolidColorBrush(A(color, 1 - k2)), 3.5), at, size * 0.5 * o2, size * 0.5 * o2); }
            }
            // The right button also says so without its color: half of the circle filled.
            if (kind == 1) { double r = size * 0.22; var g = new StreamGeometry(); using (var x = g.Open()) { x.BeginFigure(at + new Vector(0, -r), true, true); x.ArcTo(at + new Vector(0, r), new Size(r, r), 0, false, SweepDirection.Clockwise, true, true); } dc.DrawGeometry(new SolidColorBrush(A(color, gone * 0.8)), null, g); }
        }

        static readonly Typeface Face = new Typeface(new FontFamily("Segoe UI Variable Display, Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);
        internal static void Plates(DrawingContext dc, string[] said, double w, double h, string where, double k)
        {
            var t = new FormattedText(string.Join(" ", said), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, Face, 24 * k, Brushes.White, 1.0); double pad = 14 * k, wide = t.Width + pad * 2, tall = t.Height + pad;
            double x = where == "left" ? 16 : where == "right" ? w - wide - 16 : (w - wide) / 2, y = where == "top" ? 14 : h - tall - 16;
            dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(215, 18, 20, 30)), new Pen(new SolidColorBrush(Color.FromArgb(90, 255, 255, 255)), 1.2), new Rect(x, y, wide, tall), 11 * k, 11 * k); dc.DrawText(t, new Point(x + pad, y + pad / 2));
        }

        void Keys(DrawingContext dc, double now, double keep)
        {
            if (words.Count == 0) return; double k = Set.N("keys.size") / 100, gap = 8 * k, pad = 14 * k; string where = Set.S("keys.place");
            var all = words.Select(w => new { W = w, T = new FormattedText(w.Text + (w.Times > 1 ? "  ×" + w.Times : ""), CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, Face, 24 * k, Brushes.White, 1.0) }).ToList();
            double total = all.Sum(x => x.T.Width + pad * 2 + gap) - gap, h = all[0].T.Height + pad, x0 = where == "left" ? 28 : where == "right" ? board.Region.W - total - 28 : (board.Region.W - total) / 2, y = where == "top" ? 28 : board.Region.H - h - 36;
            foreach (var x in all)
            {
                double age = now - x.W.Born, seen = Math.Min(1, Math.Min(age / 0.12 + (x.W.Times > 1 ? 1 : 0), (keep + 0.35 - age) / 0.35)), w = x.T.Width + pad * 2; dc.PushOpacity(Math.Max(0, seen));
                dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(215, 18, 20, 30)), new Pen(new SolidColorBrush(Color.FromArgb(90, 255, 255, 255)), 1.2), new Rect(x0, y, w, h), 11 * k, 11 * k); dc.DrawText(x.T, new Point(x0 + pad, y + pad / 2)); dc.Pop(); x0 += w + gap;
            }
        }
    }

    /// <summary>A window of Windows' magnifier: it shows, live, another part of the screen.</summary>
    sealed class Lens : IDisposable
    {
        [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr h, uint key, byte alpha, uint flags);
        public readonly IntPtr Handle; readonly IntPtr glass; double scale;
        public Lens(Win.Box r)
        {
            Win.MagInitialize();             Handle = Win.CreateWindowEx(Win.Transparent | Win.Layered | Win.Tool | Win.NoActivate | 8, "Static", "Vitra.Capture.Lens", 0x80000000u, r.L, r.T, r.W, r.H, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero); SetLayeredWindowAttributes(Handle, 0, 255, 2);
            glass = Win.CreateWindowEx(0, "Magnifier", "", 0x50000000, 0, 0, r.W, r.H, Handle, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
        }
        public bool Works { get { return glass != IntPtr.Zero; } }
        public void Without(params IntPtr[] windows) { Win.MagSetWindowFilterList(glass, 0, windows.Length, windows); }
        public void Place(Win.Box r, IntPtr after) { Win.SetWindowPos(Handle, after, r.L, r.T, r.W, r.H, Win.Quiet); Win.SetWindowPos(glass, IntPtr.Zero, 0, 0, r.W, r.H, Win.Quiet | Win.KeepOrder); }
        public void Show(bool on) { Win.ShowWindow(Handle, on ? 8 : 0); }
        public void Seen(bool on) { SetLayeredWindowAttributes(Handle, 0, (byte)(on ? 255 : 0), 2); }
        public void Look(Win.Box source, double k) { if (k != scale) { scale = k; Win.MagSetWindowTransform(glass, new[] { (float)k, 0, 0, 0, (float)k, 0, 0, 0, 1f }); } Win.MagSetWindowSource(glass, source); }
        public void Dispose() { Win.DestroyWindow(Handle); }
    }

    /// <summary>The region from closer. What is under the mouse stays under it, so that clicks and drawings go where they seem to.</summary>
    sealed class Zoom : IDisposable
    {
        readonly Board board; readonly Func<IntPtr[]> without; readonly Action order; readonly Stopwatch clock = Stopwatch.StartNew();
        Lens lens; double from = 1, to = 1, now = 1, began; Point origin; bool running, drew; int warm;
        public Zoom(Board board, Func<IntPtr[]> without, Action order) { this.board = board; this.without = without; this.order = order; }
        public IntPtr Handle { get { return lens == null ? IntPtr.Zero : lens.Handle; } }

        public bool On
        {
            get { return to > 1; }
            set
            {
                if (value == On) return; from = now; to = value ? Math.Max(1.1, Set.N("zoom.scale") / 100) : 1; began = clock.Elapsed.TotalMilliseconds;
                if (lens == null) { lens = new Lens(board.Region); if (!lens.Works) { lens.Dispose(); lens = null; to = 1; MuteFlow.Log.Info("Capture: no magnifier here"); return; } Filter(); }
                if (!running) { running = true; warm = 4; lens.Seen(false); lens.Show(true); order(); CompositionTarget.Rendering += Frame; }
            }
        }
        public void Again() { if (On) { from = now; to = Math.Max(1.1, Set.N("zoom.scale") / 100); began = clock.Elapsed.TotalMilliseconds; } }
        public void Filter() { if (lens != null) lens.Without(without()); }

        void Frame(object s, EventArgs e)
        {
            // Windows takes a moment to give the first picture, and until then it is of another place: the lens is only seen after it, and only then does it start to come closer.
            if (warm > 0) { lens.Look(board.Region, 1); began = clock.Elapsed.TotalMilliseconds; if (--warm > 0) return; lens.Seen(true); }
            double all = Set.On("motion.enabled") ? Set.N("zoom.time") : 0, t = all < 1 ? 1 : Math.Min(1, (clock.Elapsed.TotalMilliseconds - began) / all); now = from + (to - from) * (1 - Math.Pow(1 - t, 3));
            if (to <= 1 && t >= 1) { Stop(); return; }
            var r = board.Region; Win.Spot p; Win.GetCursorPos(out p); double x = Math.Max(0, Math.Min(r.W, p.X - r.L)), y = Math.Max(0, Math.Min(r.H, p.Y - r.T)); var want = new Point(x * (1 - 1 / now), y * (1 - 1 / now));
            // It stays still while something is drawn, and then goes softly to where it should be.
            if (board.Busy && drew) want = new Point(Math.Min(origin.X, r.W * (1 - 1 / now)), Math.Min(origin.Y, r.H * (1 - 1 / now)));
            else if (board.Tool != Tool.Use && drew) want = origin + (want - origin) * 0.22;
            drew = true; origin = want; int ox = (int)Math.Round(origin.X), oy = (int)Math.Round(origin.Y), w = (int)Math.Ceiling(r.W / now), h = (int)Math.Ceiling(r.H / now);
            lens.Look(new Win.Box(r.L + ox, r.T + oy, r.L + ox + w, r.T + oy + h), now); board.View = new Matrix(now, 0, 0, now, -ox * now, -oy * now);
        }

        void Stop() { running = drew = false; now = from = to = 1; CompositionTarget.Rendering -= Frame; board.View = Matrix.Identity; if (lens != null) { lens.Dispose(); lens = null; } }
        public void Dispose() { if (running) Stop(); }
    }

    /// <summary>Regions that the video doesn't show. The cover is opaque from its first moment: what is behind is never recorded, only a few averages of its colors.</summary>
    sealed class Covers : IDisposable
    {
        sealed class Cover { public Sheet Window; public Image Picture; public Rect Place; public Lens Eye; public string Filter; public volatile bool Gone; public Win.Box Read; }
        readonly Board board; readonly Func<IntPtr[]> without; readonly List<Cover> all = new List<Cover>(); readonly object gate = new object(); readonly Dispatcher ui = Dispatcher.CurrentDispatcher; Thread thread; bool ending; Cover held, made; public Action Order;
        public Covers(Board board, Func<IntPtr[]> without)
        {
            this.board = board; this.without = without;
            board.CoverAt = p => { held = all.LastOrDefault(c => c.Place.Contains(p)); return held != null; };
            board.CoverMoved = (v, end) => { if (held == null) return; if (!end) { held.Place.Offset(v); Put(held); } else held = null; };
            board.Covered = (r, end) =>
            {
                if (made == null) { if (r.Width < 4 || r.Height < 4) return; made = New(); }
                made.Place = r; Put(made); if (!end) return; var c = made; made = null; if (r.Width < 12 || r.Height < 12) Remove(c);
            };
            board.Covers = () => all.Select(c => c.Place);
        }

        public int Count { get { return all.Count; } }
        public IEnumerable<IntPtr> Eyes { get { return all.Where(c => c.Eye != null).Select(c => c.Eye.Handle); } }
        public IEnumerable<IntPtr> Handles { get { return all.Select(c => c.Window.Handle); } }

        Cover New()
        {
            var c = new Cover { Window = new Sheet(false, "Vitra.Capture.Cover"), Picture = new Image { Stretch = Stretch.Fill } }; c.Window.Root.Background = Solid(); c.Window.Root.Children.Add(c.Picture);
            c.Window.Show(); all.Add(c); if (Order != null) Order();
            if (thread == null) { thread = new Thread(Watch) { IsBackground = true, Name = "Hidden regions", Priority = ThreadPriority.BelowNormal }; thread.Start(); }
            return c;
        }
        static Brush Solid() { var b = new SolidColorBrush(Set.C("privacy.color")); b.Freeze(); return b; }

        void Put(Cover c)
        {
            var r = board.Region; var p = new Win.Box(r.L + (int)Math.Floor(c.Place.Left), r.T + (int)Math.Floor(c.Place.Top), r.L + (int)Math.Ceiling(c.Place.Right), r.T + (int)Math.Ceiling(c.Place.Bottom));
            c.Picture.Source = null; c.Window.Place(p); lock (gate) c.Read = p; board.Reframe(); // (solid until there is a picture of the new place)
        }
        public void Again() { mode = Set.S("privacy.mode"); block = 8 + Set.N("privacy.strength") * 0.36; foreach (var c in all) { c.Window.Root.Background = Solid(); c.Picture.Source = null; RenderOptions.SetBitmapScalingMode(c.Picture, mode == "blur" ? BitmapScalingMode.HighQuality : BitmapScalingMode.NearestNeighbor); } }
        void Remove(Cover c) { c.Gone = true; all.Remove(c); if (c.Eye != null) c.Eye.Dispose(); c.Eye = null; c.Window.Close(); board.Reframe(); }
        public void Clear() { foreach (var c in all.ToList()) Remove(c); }
        public bool Undo() { if (all.Count == 0) return false; Remove(all[all.Count - 1]); return true; }
        public void Follow() { foreach (var c in all) Put(c); }
        public void Dispose() { ending = true; Clear(); }

        volatile string mode = "mosaic"; double block = 30;

        /// <summary>Windows' magnifier works in one thread of a program, and so the lenses are of the panel's; reading them, that takes long, is done here.</summary>
        void Watch()
        {
            Win.Pixels();
            try
            {
                while (!ending)
                {
                    var clock = Stopwatch.StartNew(); List<Cover> list = null; bool plain = mode == "solid"; try { ui.Invoke(new Action(() => { list = all.ToList(); if (!plain) { var skip = without(); foreach (var c in list) Aim(c, skip); } })); } catch (Exception) { break; } if (list == null) break;
                    if (!plain) foreach (var c in list) Read(c);
                    Thread.Sleep(Math.Max(8, (list.Count == 0 || plain ? 250 : 60) - (int)clock.ElapsedMilliseconds));
                }
            }
            catch (Exception ex) { MuteFlow.Log.Error("Hidden regions", ex); } // (the covers stay as they are: opaque)
        }

        void Aim(Cover c, IntPtr[] skip)
        {
            Win.Box r = c.Read; if (r.W < 4 || r.H < 4) return;
            if (c.Eye == null) { c.Eye = new Lens(r); if (!c.Eye.Works) return; c.Eye.Place(r, c.Window.Handle); c.Eye.Show(true); }
            var list = skip.Concat(all.Select(x => x.Window.Handle)).Concat(all.Where(x => x.Eye != null).Select(x => x.Eye.Handle)).Distinct().ToArray(); string now = string.Join(",", list); if (c.Filter != now) { c.Filter = now; c.Eye.Without(list); }
            c.Eye.Place(r, c.Window.Handle); c.Eye.Look(r, 1);
        }

        void Read(Cover c)
        {
            Win.Box r; lock (gate) r = c.Read; var eye = c.Eye; if (c.Gone || eye == null || !eye.Works || r.W < 4 || r.H < 4) return; bool soft = mode == "blur"; double b = soft ? block * 0.75 : block; int w = Math.Max(1, (int)Math.Round(r.W / b)), h = Math.Max(1, (int)Math.Round(r.H / b)); BitmapSource small = null;
            using (var big = new System.Drawing.Bitmap(r.W, r.H, System.Drawing.Imaging.PixelFormat.Format32bppRgb)) using (var few = new System.Drawing.Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppRgb))
            {
                bool ok; using (var g = System.Drawing.Graphics.FromImage(big)) { var dc = g.GetHdc(); ok = Win.PrintWindow(eye.Handle, dc, 2); g.ReleaseHdc(dc); } if (!ok) return;
                Average(big, few); var d = few.LockBits(new System.Drawing.Rectangle(0, 0, w, h), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppRgb); small = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgr32, null, d.Scan0, d.Stride * h, d.Stride); few.UnlockBits(d); small.Freeze();
            }
            ui.BeginInvoke(new Action(() => { lock (gate) if (c.Gone || !c.Read.Equals(r) || mode == "solid") return; c.Picture.Source = small; }));
        }

        /// <summary>Each point of the small picture is the average of all of its block.</summary>
        static void Average(System.Drawing.Bitmap a, System.Drawing.Bitmap b)
        {
            var f = System.Drawing.Imaging.PixelFormat.Format32bppRgb; int aw = a.Width, ah = a.Height, bw = b.Width, bh = b.Height;
            var s = a.LockBits(new System.Drawing.Rectangle(0, 0, aw, ah), System.Drawing.Imaging.ImageLockMode.ReadOnly, f); int line = s.Stride; var px = new byte[line * ah]; Marshal.Copy(s.Scan0, px, 0, px.Length); a.UnlockBits(s);
            var d = b.LockBits(new System.Drawing.Rectangle(0, 0, bw, bh), System.Drawing.Imaging.ImageLockMode.WriteOnly, f); int row = d.Stride; var o = new byte[row * bh];
            for (int y = 0; y < bh; y++)
                for (int x = 0; x < bw; x++)
                {
                    int x0 = x * aw / bw, x1 = Math.Max(x0 + 1, (x + 1) * aw / bw), y0 = y * ah / bh, y1 = Math.Max(y0 + 1, (y + 1) * ah / bh); long rd = 0, gr = 0, bl = 0; int n = 0;
                    for (int j = y0; j < y1; j += 2) for (int i = x0, q = j * line + x0 * 4; i < x1; i += 2, q += 8) { bl += px[q]; gr += px[q + 1]; rd += px[q + 2]; n++; }
                    int k = y * row + x * 4; o[k] = (byte)(bl / n); o[k + 1] = (byte)(gr / n); o[k + 2] = (byte)(rd / n); o[k + 3] = 255;
                }
            Marshal.Copy(o, 0, d.Scan0, o.Length); b.UnlockBits(d);
        }
    }
}
