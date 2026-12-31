using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MuteFlow;

namespace Vitra.Capture
{
    /// <summary>What the options of a page do, on a made-up screen: it answers to the mouse, and is drawn by the same code as the real thing.</summary>
    sealed class Try : FrameworkElement
    {
        /// <summary>The pages that have one.</summary>
        public static readonly string[] Pages = { "images", "tools", "panel", "effects", "input", "privacy", "island" };

        readonly string page; readonly DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) }, slow = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew(); double Now { get { return clock.Elapsed.TotalSeconds; } }
        sealed class Click { public Point At; public int Kind; public double Born; }
        readonly List<Click> clicks = new List<Click>(); readonly List<KeyValuePair<Point, double>> path = new List<KeyValuePair<Point, double>>(); readonly List<Mark> drawn = new List<Mark>(); Mark drawing;
        Point at = new Point(-99, -99); bool over; double near, last;

        public Try(string page)
        {
            this.page = page; Height = page == "panel" ? 130 : 190; ClipToBounds = true; Cursor = page == "tools" ? Cursors.Pen : Cursors.Arrow;
            MouseMove += (s, e) => { at = e.GetPosition(this); over = true; if (drawing != null) { drawing = drawing.Copy(); drawing.P.Add(at); } timer.Start(); };
            MouseLeave += delegate { over = false; timer.Start(); };
            MouseDown += (s, e) =>
            {
                at = e.GetPosition(this); timer.Start();
                if (page == "input") { double now = Now; clicks.Add(new Click { At = at, Born = now, Kind = e.ChangedButton == MouseButton.Right ? 1 : e.ClickCount > 1 ? 2 : 0 }); }
                if (page == "tools" && e.ChangedButton == MouseButton.Left) { drawing = New(Kind.Pen, at); CaptureMouse(); }
                if (page == "tools" && e.ChangedButton == MouseButton.Right) { drawn.Clear(); InvalidateVisual(); }
            };
            MouseUp += delegate { if (drawing != null) { drawing.Born = DateTime.Now; drawn.Add(drawing); drawing = null; ReleaseMouseCapture(); timer.Start(); } };
            timer.Tick += delegate
            {
                double now = Now, step = Math.Min(0.05, now - last); last = now; near += ((over && at.X > ActualWidth / 3 && at.X < ActualWidth * 2 / 3 ? 1 : 0) - near) * Math.Min(1, step * 1000 / Math.Max(16, Set.N("zoom.time") / 3)); clicks.RemoveAll(c => now - c.Born > 0.7); path.RemoveAll(p => now - p.Value > 0.7);
                bool fading = Set.On("tools.temporary") && drawn.Count > 0; if (fading) drawn.RemoveAll(m => (DateTime.Now - m.Born).TotalSeconds > Set.N("tools.seconds") + 0.6);
                if (!over && near < 0.01 && clicks.Count == 0 && path.Count == 0 && !fading) { near = 0; timer.Stop(); } InvalidateVisual();
            };
            string was = null; slow.Tick += delegate { if (!IsVisible) return; string s = Set.M.Snapshot(); if (s != was) { was = s; Set.Forget(); InvalidateVisual(); } };
            Loaded += delegate { slow.Start(); }; Unloaded += delegate { slow.Stop(); timer.Stop(); };
        }

        static Mark New(Kind k, params Point[] p)
        {
            return new Mark { Kind = k, P = p.ToList(), Color = Set.C("tools.color"), Width = Set.N("tools.width"), Opacity = Set.N("tools.opacity") / 100, Size = Set.N("tools.text"), Fill = Set.S("tools.fill"), Dash = Set.S("tools.dash"), Head = Set.S("tools.arrow"), Plate = Set.On("tools.plate"), Smooth = Set.On("tools.smooth"), Shadow = Set.On("tools.shadow") };
        }
        static Brush B(string c) { return Theme.Brush(c); }
        static FormattedText T(string s, double size, Brush ink) { return new FormattedText(s, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, new Typeface("Segoe UI"), size, ink, 1.0); }

        /// <summary>A page with a title, lines and a picture.</summary>
        static void Page(DrawingContext dc, Rect r)
        {
            dc.DrawRectangle(B("#FFF4F6FA"), null, r); double u = Math.Min(1, r.Width / 260);
            dc.DrawRoundedRectangle(B("#FF27324A"), null, new Rect(r.X + 18, r.Y + 20, 110 * u, 11), 4, 4);
            for (double y = 46, i = 0; y < r.Height - 14; y += 17, i++) dc.DrawRoundedRectangle(B("#FFBCC5D6"), null, new Rect(r.X + 18, r.Y + y, Math.Max(20, r.Width * (i % 3 == 2 ? 0.34 : 0.52)), 6), 3, 3);
            dc.DrawRoundedRectangle(B("#FF8FB4F5"), null, new Rect(r.Right - r.Width * 0.3, r.Y + 44, r.Width * 0.22, 60), 6, 6);
            dc.DrawEllipse(B("#FFFFD27A"), null, new Point(r.Right - r.Width * 0.24, r.Y + 62), 8, 8);
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight; var r = new Rect(0, 0, w, h); dc.PushClip(new RectangleGeometry(r, 13, 13));
            using (Module.Reading()) Draw(dc, w, h, r);
            dc.Pop();
        }

        void Draw(DrawingContext dc, double w, double h, Rect r)
        {
            if (page == "tools") Tools(dc, w, h);
            else if (page == "panel") { dc.DrawRectangle(Scene.Wallpaper(), null, r); Bar(dc, new Rect(0, 0, w, h), Set.S("look.theme"), Math.Min(1.15, Set.N("panel.size") / 100)); }
            else if (page == "effects") Effects(dc, w, h);
            else if (page == "input") Input(dc, w, h);
            else if (page == "privacy") { Page(dc, r); Hidden(dc, new Rect(w * 0.24, 38, w * 0.3, 76), Set.S("privacy.mode")); }
            else if (page == "island") Island(dc, w, h);
            else Images(dc, w, h);
        }

        void Tools(DrawingContext dc, double w, double h)
        {
            dc.DrawRectangle(B("#FFF4F6FA"), null, new Rect(0, 0, w, h)); double u = w / 720;
            var wave = New(Kind.Pen); for (int i = 0; i <= 30; i++) wave.P.Add(new Point((30 + i * 4) * u, 62 + 24 * Math.Sin(i * 0.42)));
            var all = new List<Mark> { wave, New(Kind.Arrow, new Point(200 * u, 92), new Point(320 * u, 34)), New(Kind.Rect, new Point(356 * u, 30), new Point(470 * u, 96)), New(Kind.Ellipse, new Point(500 * u, 30), new Point(614 * u, 96)), New(Kind.Line, new Point(34 * u, 142), new Point(180 * u, 142)) };
            var text = New(Kind.Text, new Point(230 * u, 114)); text.Text = Lang.T("Text", "Texto"); text.Size = Math.Min(48, text.Size); all.Add(text);
            for (int i = 0; i < 3; i++) { var s = New(Kind.Step, new Point((430 + i * 74) * u, 140)); s.Number = i + 1; s.Size = Math.Min(44, s.Size); all.Add(s); }
            var over = New(Kind.Marker, new Point(640 * u, 40), new Point(700 * u, 40)); over.Width = Math.Max(14, over.Width * 1.6); all.Add(over);
            foreach (var m in all) m.Draw(dc);
            foreach (var m in drawn)
            {
                double gone = Set.On("tools.temporary") ? Math.Max(0, Math.Min(1, ((DateTime.Now - m.Born).TotalSeconds - Set.N("tools.seconds")) / 0.6)) : 0; dc.PushOpacity(1 - gone); m.Draw(dc); dc.Pop();
            }
            if (drawing != null) drawing.Draw(dc);
        }

        /// <summary>The floating panel, with its own icons and material.</summary>
        public static void Bar(DrawingContext dc, Rect room, string theme, double k)
        {
            bool tall = Set.S("panel.direction") == "vertical" && room.Height > 100, bright = theme == "light"; var tools = Panel.Tools(Set.S("panel.order")).ToList(); double slot = 34 * k, pad = 8 * k;
            if (room.Height < 100) tools = tools.Take(4).ToList();
            double most = (tall ? 9999 : room.Width - 40) - pad * 2 - slot * 3; while (!tall && tools.Count * slot > most && tools.Count > 2) tools.RemoveAt(tools.Count - 1);
            // Standing, it doesn't fit in the picture: laid in two columns of what it shows.
            if (tall) { double fit = room.Height - 20 - pad * 2; slot = Math.Min(slot, fit / 5); tools = tools.Take(3).ToList(); }
            int n = tools.Count + 2; double l = n * slot + pad * 2, thick = slot + pad * 2; var at = tall ? new Rect(room.X + (room.Width - thick) / 2, room.Y + (room.Height - l) / 2, thick, l) : new Rect(room.X + (room.Width - l) / 2, room.Y + (room.Height - thick) / 2, l, thick);
            Brush back, edge; Panel.Dress(theme, Set.N("look.opacity") / 100, out back, out edge); double round = Math.Min(thick / 2, 26 * k) * Set.N("look.round") / 100;
            dc.DrawRoundedRectangle(back, new Pen(edge, 1.2), at, round, round); var ink = B(bright ? "#D9141826" : "#EBFFFFFF"); int chosen = 1;
            for (int i = 0; i < n; i++)
            {
                string name = i == 0 ? "Use" : i <= tools.Count ? tools[i - 1] : "More"; var c = tall ? new Point(at.X + thick / 2, at.Y + pad + slot * (i + 0.5)) : new Point(at.X + pad + slot * (i + 0.5), at.Y + thick / 2);
                if (i == chosen) dc.DrawRoundedRectangle(new SolidColorBrush(Set.C("look.accent")), null, new Rect(c.X - slot * 0.44, c.Y - slot * 0.44, slot * 0.88, slot * 0.88), Math.Min(slot * 0.44, round * 0.6), Math.Min(slot * 0.44, round * 0.6));
                double z = slot * 0.56 / 24; dc.PushTransform(new MatrixTransform(z, 0, 0, z, c.X - 12 * z, c.Y - 12 * z));
                dc.DrawGeometry(null, new Pen(i == chosen ? Brushes.White : ink, name == "More" ? 3 : 1.7) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round }, Geometry.Parse(Art.All[name])); dc.Pop();
            }
        }

        void Effects(DrawingContext dc, double w, double h)
        {
            double t = w / 3; Action<double, string> name = (x, s) => { var f = T(s, 11.5, Brushes.White); dc.DrawRoundedRectangle(B("#B0141826"), null, new Rect(x + 10, h - 28, f.Width + 16, 20), 10, 10); dc.DrawText(f, new Point(x + 18, h - 26)); };
            // Focus: what is around gets dark.
            var a = new Rect(0, 0, t - 2, h); dc.PushClip(new RectangleGeometry(a)); Page(dc, a); bool here = over && at.X < t; var c = here ? at : new Point(t * 0.42, h * 0.44); double fw = t * 0.4, fh = h * 0.42; bool round = Set.S("focus.shape") == "round"; int steps = Set.On("focus.soft") ? 7 : 1; double dim = Set.N("focus.dim") / 100;
            for (int i = 0; i < steps; i++)
            {
                double grow = steps == 1 ? 0 : (i - 3) * 2.4; var hole = new Rect(c.X - fw / 2 - grow, c.Y - fh / 2 - grow, fw + grow * 2, fh + grow * 2); double o = 1 - Math.Pow(1 - dim, 1.0 / steps);
                dc.DrawGeometry(new SolidColorBrush(Color.FromArgb((byte)(o * 255), 8, 10, 18)), null, new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(a), round ? (Geometry)new EllipseGeometry(hole) : new RectangleGeometry(hole, 10, 10)));
            }
            dc.Pop(); name(0, Lang.T("Focus", "Foco"));
            // Zoom: closer while the mouse is on it.
            var b = new Rect(t, 0, t - 2, h); dc.PushClip(new RectangleGeometry(b)); double k = 1 + (Set.N("zoom.scale") / 100 - 1) * near; var z = at.X > t && at.X < t * 2 ? at : new Point(t * 1.5, h / 2); dc.PushTransform(new ScaleTransform(k, k, z.X, z.Y)); Page(dc, b); dc.Pop(); dc.Pop(); name(t, Lang.T("Zoom", "Zoom"));
            // The laser.
            var e = new Rect(t * 2, 0, w - t * 2, h); Page(dc, e); dc.PushClip(new RectangleGeometry(e)); bool on = over && at.X > t * 2; var p = on ? at : new Point(t * 2.55, h * 0.42); var trail = path;
            if (on) path.Add(new KeyValuePair<Point, double>(at, Now)); else if (path.Count == 0) trail = Enumerable.Range(0, 14).Select(i => new KeyValuePair<Point, double>(new Point(p.X - (13 - i) * 5, p.Y + 22 * Math.Sin((13 - i) * 0.24)), Now - (13 - i) * 0.03)).ToList();
            Lights.Dot(dc, trail, p, Now); dc.Pop(); name(t * 2, Lang.T("Laser pointer", "Ponteiro laser"));
        }

        void Input(DrawingContext dc, double w, double h)
        {
            Page(dc, new Rect(0, 0, w, h)); double now = Now; bool on = Set.On("clicks.enabled");
            if (on && clicks.Count == 0) for (int i = 0; i < 3; i++) Lights.Ring(dc, new[] { 0, 1, 2 }[i], new Point(w * (0.3 + i * 0.2), h * 0.4), 0.17, Set.S("clicks.style"), 0.8);
            if (on) foreach (var c in clicks) Lights.Ring(dc, c.Kind, c.At, now - c.Born, Set.S("clicks.style"), 1);
            if (Set.On("keys.enabled")) Lights.Plates(dc, new[] { "Ctrl + C" }, w, h, Set.S("keys.place"), 0.75 * Set.N("keys.size") / 100);
            if (!on && !Set.On("keys.enabled")) { var f = T(Lang.T("Turn one of them on to see it here", "Ligue um deles para ver aqui"), 13, Brushes.White); dc.DrawRoundedRectangle(B("#C0141826"), null, new Rect((w - f.Width) / 2 - 14, h / 2 - 16, f.Width + 28, 32), 16, 16); dc.DrawText(f, new Point((w - f.Width) / 2, h / 2 - 9)); }
        }

        /// <summary>A piece of the page as each way of hiding leaves it.</summary>
        public static void Hidden(DrawingContext dc, Rect at, string mode)
        {
            if (mode == "solid") { dc.DrawRectangle(new SolidColorBrush(Set.C("privacy.color")), null, at); return; }
            double strong = Set.N("privacy.strength") / 100, cell = mode == "blur" ? 3 : 5 + strong * 13; dc.PushClip(new RectangleGeometry(at));
            for (double y = at.Y; y < at.Bottom; y += cell) for (double x = at.X; x < at.Right; x += cell)
            {
                // (How much ink the lines behind have there.)
                double row = (y - at.Y - 8) % 17, d = mode == "blur" ? 0.42 + (0.4 - strong * 0.38) * Math.Cos((row - 3) / 17 * Math.PI * 2) : 0.18 + 0.62 * Math.Abs(Math.Sin(Math.Round(x / cell) * 12.9 + Math.Round(y / cell) * 78.2)) * (1 - strong * 0.4);
                byte g = (byte)(244 - 62 * d); dc.DrawRectangle(new SolidColorBrush(Color.FromRgb(g, (byte)Math.Min(255, g + 5), (byte)Math.Min(255, g + 12))), null, new Rect(x, y, cell + 0.6, cell + 0.6));
            }
            dc.Pop();
        }

        void Island(DrawingContext dc, double w, double h)
        {
            double half = w / 2; var f = T(Lang.T("What you see", "O que você vê"), 11.5, Brushes.White); var g = T(Lang.T("The video", "O vídeo"), 11.5, Brushes.White); bool show = Set.On("island.show"), hidden = Set.On("island.hidden");
            for (int i = 0; i < 2; i++)
            {
                var r = new Rect(i * half + (i == 1 ? 1 : 0), 0, half - 1, h); dc.PushClip(new RectangleGeometry(r)); Page(dc, r);
                double red = Math.Floor(Now) % 2 == 0 ? 1 : 0.9; var at = new Rect(r.X + r.Width / 2 - 46, 8, 92, 26);
                if (i == 0 || !hidden)
                {
                    dc.DrawRoundedRectangle(B("#E0101218"), new Pen(B("#50FFFFFF"), 1), at, 13, 13);
                    if (show) { dc.DrawEllipse(null, new Pen(new SolidColorBrush(Color.FromArgb((byte)(255 * red), 255, 69, 58)), 2), new Point(at.X + 26, 21), 5.5, 5.5); dc.DrawText(T("0:12", 12.5, Brushes.White), new Point(at.X + 42, 12.5)); } else dc.DrawText(T("10:42", 12.5, Brushes.White), new Point(at.X + 30, 12.5));
                }
                var t = i == 0 ? f : g; dc.DrawRoundedRectangle(B("#B0141826"), null, new Rect(r.X + 10, h - 28, t.Width + 16, 20), 10, 10); dc.DrawText(t, new Point(r.X + 18, h - 26)); dc.Pop();
            }
        }

        void Images(DrawingContext dc, double w, double h)
        {
            var r = new Rect(0, 0, w, h); Page(dc, r); var cut = new Rect(w * 0.2, 56, w * 0.6, h - 72);
            dc.DrawGeometry(B("#8C080A12"), null, new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(r), new RectangleGeometry(cut))); dc.DrawRectangle(null, new Pen(Brushes.White, 1.5), cut);
            var arrow = new Mark { Kind = Kind.Arrow, P = { new Point(cut.X + 40, cut.Bottom - 20), new Point(cut.X + cut.Width * 0.62, cut.Y + 30) }, Width = 5 }; arrow.Draw(dc);
            var icons = new List<string> { "Copy", "Pen" }; if (Set.On("images.print")) icons.Add("Print"); if (Set.On("images.search")) icons.Add("Search"); double l = icons.Count * 38 + 12; var at = new Rect((w - l) / 2, 9, l, 38);
            dc.DrawRoundedRectangle(B("#F02A2C34"), new Pen(B("#40FFFFFF"), 1), at, 8, 8);
            for (int i = 0; i < icons.Count; i++)
            {
                string d = icons[i] == "Print" ? "M7,9 V4 H17 V9 M7,17 H4 V9.5 H20 V17 H17 M7,14 H17 V20 H7 Z" : icons[i] == "Search" ? "M4,8 V4 H8 M16,4 H20 V8 M8,20 H4 V16 M11.5,8 A3.7,3.7 0 1 1 11.49,8 Z M14.4,14.4 L19,19" : Art.All[icons[i]]; bool own = i > 1;
                double z = 0.8; dc.PushTransform(new MatrixTransform(z, 0, 0, z, at.X + 6 + 38 * i + 19 - 12 * z, 28 - 12 * z)); dc.DrawGeometry(null, new Pen(B(own ? "#FF6CB8FF" : "#FFFFFFFF"), 1.8) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round }, Geometry.Parse(d)); dc.Pop();
            }
        }

        /// <summary>A card of a choice.</summary>
        public static void Card(DrawingContext dc, string key, string value, double w, double h)
        {
            var r = new Rect(0, 0, w, h);
            if (key == "look.theme") Bar(dc, r, value, 0.72);
            else if (key == "privacy.mode") { Page(dc, r); Hidden(dc, new Rect(w * 0.18, 12, w * 0.64, h - 24), value); }
            else if (key == "clicks.style") { dc.DrawRectangle(B("#FFF4F6FA"), null, r); Lights.Ring(dc, 0, new Point(w * 0.3, h / 2), 0.16, value, 0.55); Lights.Ring(dc, 1, new Point(w * 0.7, h / 2), 0.16, value, 0.55); }
        }
    }
}
