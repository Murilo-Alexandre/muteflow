using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Vitra.Capture
{
    enum Kind { Pen, Pencil, Marker, Line, Arrow, Rect, Square, Ellipse, Circle, Text, Step }

    /// <summary>One thing drawn on the screen. It never changes after it is there: a change is another one in its place, and so each step can be undone.</summary>
    sealed class Mark
    {
        public Kind Kind;
        public List<Point> P = new List<Point>(); // the stroke, or two corners, or where it is
        public Color Color = Colors.Red;
        public double Width = 5, Opacity = 1, Size = 32;
        public string Fill = "none", Dash = "solid", Head = "filled", Text = "";
        public bool Plate, Shadow = true, Smooth = true;
        public int Number = 1;
        public bool Fades; public DateTime Born;

        public bool Hand { get { return Kind == Kind.Pen || Kind == Kind.Pencil || Kind == Kind.Marker; } }
        public bool Ends { get { return Kind == Kind.Line || Kind == Kind.Arrow; } }
        public bool Shape { get { return Kind == Kind.Rect || Kind == Kind.Square || Kind == Kind.Ellipse || Kind == Kind.Circle; } }

        public Mark Copy() { var m = (Mark)MemberwiseClone(); m.P = new List<Point>(P); return m; }

        static readonly Typeface Face = new Typeface(new FontFamily("Segoe UI Variable Display, Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal);

        public FormattedText Letters() { return new FormattedText(Text.Length == 0 ? " " : Text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight, Face, Math.Max(6, Size), Ink(1), 1.0); }
        double Radius { get { return Math.Max(11, Size * 0.62); } }
        SolidColorBrush Ink(double alpha) { var b = new SolidColorBrush(Color.FromArgb((byte)(Math.Max(0, Math.Min(1, alpha)) * 255), Color.R, Color.G, Color.B)); b.Freeze(); return b; }

        /// <summary>The two corners, or the box of the stroke.</summary>
        public Rect Box
        {
            get
            {
                if (P.Count == 0) return Rect.Empty;
                if (Kind == Kind.Text) { var t = Letters(); return new Rect(P[0].X - (Plate ? Size * 0.35 : 0), P[0].Y - (Plate ? Size * 0.15 : 0), Math.Max(8, t.WidthIncludingTrailingWhitespace) + (Plate ? Size * 0.7 : 0), t.Height + (Plate ? Size * 0.3 : 0)); }
                if (Kind == Kind.Step) return new Rect(P[0].X - Radius, P[0].Y - Radius, Radius * 2, Radius * 2);
                double l = P.Min(p => p.X), t0 = P.Min(p => p.Y), r = P.Max(p => p.X), b = P.Max(p => p.Y); return new Rect(l, t0, r - l, b - t0);
            }
        }

        public Rect Bounds { get { var b = Box; if (b.IsEmpty) return b; double w = Hand || Ends || Shape ? Width / 2 + (Kind == Kind.Arrow ? HeadSize : 0) + 3 : 3; b.Inflate(w, w); return b; } }

        /// <summary>The same thing in another box.</summary>
        public Mark Into(Rect to)
        {
            var m = Copy(); var from = Box; if (from.IsEmpty) return m;
            if (Kind == Kind.Text || Kind == Kind.Step)
            {
                double k = Math.Max(to.Width / Math.Max(1, from.Width), to.Height / Math.Max(1, from.Height)); if (Math.Abs(to.Width - from.Width) < 0.01 && Math.Abs(to.Height - from.Height) < 0.01) k = 1;
                m.Size = Math.Max(8, Math.Min(400, Size * k)); var now = m.Box; m.P[0] += to.TopLeft - now.TopLeft; return m;
            }
            double kx = from.Width < 0.5 ? 1 : to.Width / from.Width, ky = from.Height < 0.5 ? 1 : to.Height / from.Height;
            for (int i = 0; i < P.Count; i++) m.P[i] = new Point(to.X + (P[i].X - from.X) * kx, to.Y + (P[i].Y - from.Y) * ky);
            return m;
        }
        public Mark Moved(Vector v) { var m = Copy(); for (int i = 0; i < P.Count; i++) m.P[i] = P[i] + v; return m; }

        double HeadSize { get { return Math.Max(12, Width * 3.4); } }

        static Geometry Curve(IList<Point> p, bool smooth)
        {
            var g = new StreamGeometry();
            using (var c = g.Open())
            {
                c.BeginFigure(p[0], false, false);
                if (p.Count == 1) c.LineTo(new Point(p[0].X + 0.01, p[0].Y), true, true);
                else if (!smooth || p.Count < 3) for (int i = 1; i < p.Count; i++) c.LineTo(p[i], true, true);
                else
                {
                    // Through the middle of each piece, with the points as handles: soft, and without leaving what the hand did.
                    for (int i = 1; i < p.Count - 1; i++) c.QuadraticBezierTo(p[i], new Point((p[i].X + p[i + 1].X) / 2, (p[i].Y + p[i + 1].Y) / 2), true, true);
                    c.LineTo(p[p.Count - 1], true, true);
                }
            }
            g.Freeze(); return g;
        }

        static Rect Between(Point a, Point b) { return new Rect(a, b); }

        Geometry Body()
        {
            if (Hand) return Curve(P, Smooth && Kind != Kind.Pencil);
            if (Kind == Kind.Line) return new LineGeometry(P[0], P[1]);
            var r = Between(P[0], P[1]);
            if (Kind == Kind.Rect || Kind == Kind.Square) { double c = Math.Min(Math.Min(r.Width, r.Height) / 4, 3 + Width * 0.6); return new RectangleGeometry(r, c, c); }
            return new EllipseGeometry(r);
        }

        Pen Line(Brush b)
        {
            var p = new Pen(b, Kind == Kind.Pencil ? Math.Max(1.2, Width * 0.55) : Width) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
            if (Kind == Kind.Marker) { p.StartLineCap = p.EndLineCap = PenLineCap.Flat; p.Thickness = Math.Max(10, Width * 3.6); }
            if (!Hand && Dash != "solid") { p.DashStyle = Dash == "dot" ? new DashStyle(new double[] { 0.01, 2.1 }, 0) : new DashStyle(new double[] { 2.6, 2.4 }, 0); p.DashCap = PenLineCap.Round; }
            p.Freeze(); return p;
        }

        static readonly Dictionary<Color, Brush> grains = new Dictionary<Color, Brush>();
        /// <summary>The grain of a pencil over paper.</summary>
        static Brush Grain(Color c)
        {
            Brush had; lock (grains) if (grains.TryGetValue(c, out had)) return had;
            const int n = 96; var px = new byte[n * n * 4]; var rnd = new Random(7);
            for (int i = 0; i < n * n; i++) { double a = 0.55 + rnd.NextDouble() * 0.45; if (rnd.Next(7) == 0) a *= 0.35; px[i * 4] = (byte)(c.B * a); px[i * 4 + 1] = (byte)(c.G * a); px[i * 4 + 2] = (byte)(c.R * a); px[i * 4 + 3] = (byte)(255 * a); }
            var b = new ImageBrush(BitmapSource.Create(n, n, 96, 96, PixelFormats.Pbgra32, null, px, n * 4)) { TileMode = TileMode.Tile, Viewport = new Rect(0, 0, n, n), ViewportUnits = BrushMappingMode.Absolute }; b.Freeze();
            lock (grains) grains[c] = b; return b;
        }

        static readonly Vector Fall = new Vector(1.5, 2);
        static readonly Brush Dark = Frozen(new SolidColorBrush(Color.FromArgb(70, 0, 0, 0)));
        static Brush Frozen(Brush b) { b.Freeze(); return b; }

        /// <summary>How much of it there is, from 0 to 1, as it appears.</summary>
        public void Draw(DrawingContext dc, double grown = 1)
        {
            if (P.Count == 0) return;
            bool faint = Opacity < 0.999; if (faint) dc.PushOpacity(Opacity);
            var box = Box; bool grow = grown < 1 && !Hand;
            if (grow) { double k = 0.82 + 0.18 * grown; dc.PushTransform(new ScaleTransform(k, k, box.X + box.Width / 2, box.Y + box.Height / 2)); dc.PushOpacity(grown); }
            if (Shadow && Kind != Kind.Marker) { dc.PushTransform(new TranslateTransform(Fall.X, Fall.Y)); Paint(dc, true); dc.Pop(); }
            Paint(dc, false);
            if (grow) { dc.Pop(); dc.Pop(); }
            if (faint) dc.Pop();
        }

        void Paint(DrawingContext dc, bool shadow)
        {
            Brush ink = shadow ? Dark : Kind == Kind.Pencil ? Grain(Color) : Ink(Kind == Kind.Marker ? 0.42 : 1);
            if (Kind == Kind.Text)
            {
                var t = Letters();
                if (Plate) { var b = Box; if (shadow) { dc.DrawRoundedRectangle(Dark, null, b, Size * 0.28, Size * 0.28); return; } dc.DrawRoundedRectangle(Ink(1), null, b, Size * 0.28, Size * 0.28); t.SetForegroundBrush(Over()); }
                else if (shadow) t.SetForegroundBrush(Dark);
                dc.DrawText(t, P[0]); return;
            }
            if (Kind == Kind.Step)
            {
                double r = Radius; dc.DrawEllipse(ink, shadow ? null : new Pen(Over(), Math.Max(1.5, r * 0.09)), P[0], r, r); if (shadow) return;
                var t = new FormattedText(Number.ToString(), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, Face, r * (Number > 9 ? 0.98 : 1.2), Over(), 1.0);
                dc.DrawText(t, new Point(P[0].X - t.Width / 2, P[0].Y - t.Height / 2)); return;
            }
            if (Kind == Kind.Arrow) { Arrow(dc, ink); return; }
            if (P.Count < 2 && !Hand) return;
            var g = Body(); Brush fill = null;
            if (Shape && Fill != "none" && !shadow) fill = Ink(Fill == "full" ? 1 : 0.22);
            if (Shape && Fill == "full" && shadow) fill = Dark;
            dc.DrawGeometry(fill, Line(ink), g);
        }

        void Arrow(DrawingContext dc, Brush ink)
        {
            if (P.Count < 2) return;
            Point a = P[0], b = P[1]; var v = b - a; double len = v.Length; if (len < 1) return; v /= len; var n = new Vector(-v.Y, v.X);
            double h = Math.Min(HeadSize, len * (Head == "both" ? 0.45 : 0.75)), w = h * 0.52;
            if (Head == "taper")
            {
                var g = new StreamGeometry(); double t0 = Math.Max(0.7, Width * 0.18), t1 = Width * 0.75, wide = Math.Max(w * 1.05, t1 + 3); Point neck = b - v * h;
                using (var c = g.Open()) { c.BeginFigure(a + n * t0, true, true); c.PolyLineTo(new[] { neck + n * t1, neck - v * h * 0.12 + n * wide, b, neck - v * h * 0.12 - n * wide, neck - n * t1, a - n * t0 }, true, true); }
                g.Freeze(); dc.DrawGeometry(ink, new Pen(ink, 1) { LineJoin = PenLineJoin.Round }, g); return;
            }
            bool open = Head == "open"; var pen = Line(ink);
            dc.DrawLine(pen, Head == "both" ? a + v * h * 0.8 : a, open ? b : b - v * h * 0.8);
            Action<Point, Vector> tip = (at, d) =>
            {
                var m = new Vector(-d.Y, d.X); var g = new StreamGeometry();
                using (var c = g.Open()) { c.BeginFigure(at - d * h + m * w, !open, !open); c.LineTo(at, true, true); c.LineTo(at - d * h - m * w, true, true); if (!open) c.LineTo(at - d * h * 0.78, true, true); }
                g.Freeze(); dc.DrawGeometry(open ? null : ink, new Pen(ink, open ? Width : Math.Max(1, Width * 0.35)) { LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, g);
            };
            tip(b, v); if (Head == "both") tip(a, -v);
        }

        /// <summary>What reads over this color.</summary>
        Brush Over() { return Color.R * 0.299 + Color.G * 0.587 + Color.B * 0.114 > 160 ? Brushes.Black : Brushes.White; }

        public bool Hit(Point at, double near)
        {
            if (P.Count == 0) return false; var b = Bounds; b.Inflate(near, near); if (!b.Contains(at)) return false;
            if (Kind == Kind.Text || Kind == Kind.Step) return true;
            if (Shape && Fill != "none" && Body().FillContains(at)) return true;
            if (P.Count < 2 && !Hand) return false;
            var pen = new Pen(Brushes.Black, (Kind == Kind.Marker ? Math.Max(10, Width * 3.6) : Kind == Kind.Arrow ? HeadSize : Width) + near * 2);
            return (Kind == Kind.Arrow ? new LineGeometry(P[0], P[1]) : Body()).StrokeContains(pen, at);
        }

        /// <summary>What is left of a stroke when the eraser goes over it: nothing, some pieces, or null when it wasn't touched.</summary>
        public List<Mark> Rubbed(Point at, double r)
        {
            if (!Hit(at, r)) return null;
            var left = new List<Mark>(); if (!Hand) return left;
            // More points than the hand left, so that only what is under the eraser goes.
            var fine = new List<Point> { P[0] };
            for (int i = 1; i < P.Count; i++) { var d = P[i] - P[i - 1]; int n = Math.Max(1, (int)(d.Length / 4)); for (int j = 1; j <= n; j++) fine.Add(P[i - 1] + d * j / n); }
            double reach = r + (Kind == Kind.Marker ? Math.Max(10, Width * 3.6) : Width) / 2; List<Point> run = null; bool cut = false;
            foreach (var p in fine)
                if ((p - at).Length <= reach) { cut = true; run = null; }
                else { if (run == null) { run = new List<Point>(); var m = Copy(); m.P = run; left.Add(m); } run.Add(p); }
            if (!cut) return null; left.RemoveAll(m => m.P.Count < 3); return left;
        }
    }
}
