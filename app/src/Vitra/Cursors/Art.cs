using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Vitra.Pointers
{
    /// <summary>The cursors that Windows uses, in the order of its schemes.</summary>
    public enum Role { Arrow, Help, AppStarting, Wait, Crosshair, IBeam, NWPen, No, SizeNS, SizeWE, SizeNWSE, SizeNESW, SizeAll, UpArrow, Hand, Pin, Person }

    /// <summary>What a cursor is drawn with, on a canvas of 64 x 64 whatever the size in pixels.</summary>
    public sealed class Art
    {
        public DrawingContext D;
        public Color Main, Edge, Glow;
        public bool Shadows = true;
        public double T;            // 0..1: where the loop is
        public double P = -1;       // 0..1: how far the reaction to a click is; -1 for none
        public bool Right;          // the click's button
        public int Pixels = 64;     // of the picture

        /// <summary>The click as a blow that fades: 0, up to 1, a little below 0, 0.</summary>
        public double Hit { get { return P < 0 ? 0 : Math.Sin(P * Math.PI * 2.4) * Math.Exp(-3.2 * P) * 1.5; } }
        /// <summary>The click as a flash: 1 at once, then 0.</summary>
        public double Flash { get { return P < 0 ? 0 : Math.Pow(1 - P, 2); } }

        // ---------------------------------------------------------------- colors

        public static Color Rgb(uint v) { return v > 0xFFFFFF ? Color.FromArgb((byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v) : Color.FromRgb((byte)(v >> 16), (byte)(v >> 8), (byte)v); }
        public static Color A(Color c, double a) { return Color.FromArgb((byte)Math.Max(0, Math.Min(255, a * 255)), c.R, c.G, c.B); }
        public static Color Mix(Color a, Color b, double t)
        {
            t = Math.Max(0, Math.Min(1, t));
            return Color.FromArgb((byte)(a.A + (b.A - a.A) * t), (byte)(a.R + (b.R - a.R) * t), (byte)(a.G + (b.G - a.G) * t), (byte)(a.B + (b.B - a.B) * t));
        }
        public static Color Light(Color c, double t) { return Mix(c, Color.FromArgb(c.A, 255, 255, 255), t); }
        public static Color Dark(Color c, double t) { return Mix(c, Color.FromArgb(c.A, 0, 0, 0), t); }

        public static Brush B(Color c) { var b = new SolidColorBrush(c); b.Freeze(); return b; }
        /// <summary>A gradient between two points of the canvas; the colors are spread evenly.</summary>
        public static Brush Grad(double x1, double y1, double x2, double y2, params Color[] c)
        {
            var g = new LinearGradientBrush { MappingMode = BrushMappingMode.Absolute, StartPoint = new Point(x1, y1), EndPoint = new Point(x2, y2) };
            for (int i = 0; i < c.Length; i++) g.GradientStops.Add(new GradientStop(c[i], c.Length == 1 ? 0 : i / (double)(c.Length - 1)));
            g.Freeze();
            return g;
        }
        public static Brush Radial(double x, double y, double r, params Color[] c)
        {
            var g = new RadialGradientBrush { MappingMode = BrushMappingMode.Absolute, Center = new Point(x, y), GradientOrigin = new Point(x, y), RadiusX = r, RadiusY = r };
            for (int i = 0; i < c.Length; i++) g.GradientStops.Add(new GradientStop(c[i], i / (double)Math.Max(1, c.Length - 1)));
            g.Freeze();
            return g;
        }

        // ---------------------------------------------------------------- shapes

        static readonly Dictionary<string, Geometry> parsed = new Dictionary<string, Geometry>();
        public static Geometry G(string path)
        {
            lock (parsed)
            {
                Geometry g;
                if (!parsed.TryGetValue(path, out g)) { g = Geometry.Parse(path); g.Freeze(); parsed[path] = g; }
                return g;
            }
        }

        /// <summary>A polygon with round corners: x, y, x, y… The radius can be given for each corner.</summary>
        public static Geometry Poly(double radius, params double[] xy) { return Poly(new[] { radius }, xy); }
        public static Geometry Poly(double[] radius, params double[] xy)
        {
            int n = xy.Length / 2;
            var s = new StreamGeometry();
            using (var c = s.Open())
            {
                for (int i = 0; i < n; i++)
                {
                    Point a = At(xy, (i + n - 1) % n), p = At(xy, i), b = At(xy, (i + 1) % n);
                    Vector va = a - p, vb = b - p;
                    double r = radius[i % radius.Length], half = Vector.AngleBetween(va, vb) * Math.PI / 360;
                    double cut = Math.Min(r / Math.Max(0.2, Math.Abs(Math.Tan(half))), Math.Min(va.Length, vb.Length) * 0.46);
                    va.Normalize(); vb.Normalize();
                    Point from = p + va * cut, to = p + vb * cut;
                    if (i == 0) c.BeginFigure(from, true, true); else c.LineTo(from, true, true);
                    if (r > 0) c.BezierTo(from - va * cut * 0.56, to - vb * cut * 0.56, to, true, true);
                }
            }
            s.Freeze();
            return s;
        }
        static Point At(double[] xy, int i) { return new Point(xy[i * 2], xy[i * 2 + 1]); }

        public static Geometry Dot(double x, double y, double rx, double ry = -1) { var g = new EllipseGeometry(new Point(x, y), rx, ry < 0 ? rx : ry); g.Freeze(); return g; }
        public static Geometry Box(double x, double y, double w, double h, double r = 0) { var g = new RectangleGeometry(new Rect(x, y, w, h), r, r); g.Freeze(); return g; }
        /// <summary>A bar with round ends.</summary>
        public static Geometry Bar(double x1, double y1, double x2, double y2, double w)
        {
            var g = new LineGeometry(new Point(x1, y1), new Point(x2, y2)).GetWidenedPathGeometry(Round(Colors.Black, w), 0.02, ToleranceType.Absolute);
            g.Freeze();
            return g;
        }
        public static Geometry Ring(double x, double y, double r, double w) { return Minus(Dot(x, y, r + w / 2), Dot(x, y, r - w / 2)); }
        /// <summary>A part of a ring, in degrees from the top.</summary>
        public static Geometry Arc(double x, double y, double r, double from, double sweep)
        {
            var s = new StreamGeometry();
            sweep = Math.Min(sweep, 359.9);
            using (var c = s.Open())
            {
                c.BeginFigure(On(x, y, r, from), false, false);
                c.ArcTo(On(x, y, r, from + sweep), new Size(r, r), 0, sweep > 180, SweepDirection.Clockwise, true, true);
            }
            s.Freeze();
            return s;
        }
        public static Point On(double x, double y, double r, double degrees) { double a = (degrees - 90) * Math.PI / 180; return new Point(x + Math.Cos(a) * r, y + Math.Sin(a) * r); }
        public static Geometry Star(double x, double y, double outer, double inner, int points, double turn = 0, double round = 0)
        {
            var xy = new double[points * 4];
            for (int i = 0; i < points * 2; i++) { var p = On(x, y, i % 2 == 0 ? outer : inner, turn + i * 180.0 / points); xy[i * 2] = p.X; xy[i * 2 + 1] = p.Y; }
            return Poly(round, xy);
        }
        public static Geometry Plus(params Geometry[] all)
        {
            Geometry r = all[0];
            for (int i = 1; i < all.Length; i++) r = Geometry.Combine(r, all[i], GeometryCombineMode.Union, null, 0.02, ToleranceType.Absolute);
            r.Freeze();
            return r;
        }
        public static Geometry Minus(Geometry a, Geometry b) { var r = Geometry.Combine(a, b, GeometryCombineMode.Exclude, null, 0.02, ToleranceType.Absolute); r.Freeze(); return r; }
        public static Geometry Both(Geometry a, Geometry b) { var r = Geometry.Combine(a, b, GeometryCombineMode.Intersect, null, 0.02, ToleranceType.Absolute); r.Freeze(); return r; }
        public static Geometry Move(Geometry g, double x, double y, double turn = 0, double scale = 1, double cx = 32, double cy = 32)
        {
            var c = g.Clone();
            var t = new TransformGroup();
            if (g.Transform != null) t.Children.Add(g.Transform);
            t.Children.Add(new ScaleTransform(scale, scale, cx, cy)); t.Children.Add(new RotateTransform(turn, cx, cy)); t.Children.Add(new TranslateTransform(x, y));
            c.Transform = t;
            c.Freeze();
            return c;
        }
        /// <summary>Bends a shape point by point.</summary>
        public static Geometry Warp(Geometry g, Func<Point, Point> f)
        {
            var flat = g.GetFlattenedPathGeometry(0.03, ToleranceType.Absolute);
            var s = new StreamGeometry { FillRule = flat.FillRule };
            using (var c = s.Open())
                foreach (var fig in flat.Figures)
                {
                    c.BeginFigure(f(fig.StartPoint), fig.IsFilled, fig.IsClosed);
                    foreach (var seg in fig.Segments)
                    {
                        var l = seg as LineSegment; var p = seg as PolyLineSegment;
                        if (l != null) c.LineTo(f(l.Point), true, true);
                        else if (p != null) c.PolyLineTo(p.Points.Select(f).ToList(), true, true);
                    }
                }
            s.Freeze();
            return s;
        }

        // ---------------------------------------------------------------- painting

        public static Pen Round(Color c, double w) { return Round(B(c), w); }
        public static Pen Round(Brush b, double w)
        {
            var p = new Pen(b, w) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
            p.Freeze();
            return p;
        }

        public void Fill(Geometry g, Brush b) { D.DrawGeometry(b, null, g); }
        public void Fill(Geometry g, Color c) { D.DrawGeometry(B(c), null, g); }
        public void Line(Geometry g, Color c, double w) { D.DrawGeometry(null, Round(c, w), g); }
        public void Line(Geometry g, Brush b, double w) { D.DrawGeometry(null, Round(b, w), g); }

        /// <summary>Light around a shape: strokes that add up, brighter near it.</summary>
        public void Halo(Geometry g, Color c, double reach, double strength = 1)
        {
            const int n = 6;
            for (int i = n; i >= 1; i--) Line(g, A(c, strength * 0.16 * (1 - (i - 1.0) / n) + strength * 0.03), reach * 2 * i / n);
        }

        public void Shadow(Geometry g, double strength = 1, double outline = 0)
        {
            if (!Shadows) return;
            D.PushTransform(new TranslateTransform(1.1, 2.1));
            for (int i = 4; i >= 1; i--) D.DrawGeometry(i == 1 ? B(A(Colors.Black, 0.16 * strength)) : null, Round(A(Colors.Black, 0.075 * strength), outline + i * 1.5), g);
            D.Pop();
        }

        /// <summary>Light or shade that comes from inside a shape's edge; moved, only on one side.</summary>
        public void Inner(Geometry g, Color c, double reach, double strength, double dx = 0, double dy = 0)
        {
            const int n = 5;
            D.PushClip(g);
            D.PushTransform(new TranslateTransform(dx, dy));
            for (int i = n; i >= 1; i--) Line(g, A(c, strength / n * 1.25), reach * 2 * i / n);
            D.Pop(); D.Pop();
        }

        public void Clip(Geometry g, Action paint) { D.PushClip(g); paint(); D.Pop(); }
        public void Turn(double degrees, double x, double y, Action paint) { D.PushTransform(new RotateTransform(degrees, x, y)); paint(); D.Pop(); }
        public void Scale(double sx, double sy, double x, double y, Action paint) { D.PushTransform(new ScaleTransform(sx, sy, x, y)); paint(); D.Pop(); }
        public void Shift(double x, double y, Action paint) { D.PushTransform(new TranslateTransform(x, y)); paint(); D.Pop(); }
        public void Fade(double a, Action paint) { D.PushOpacity(Math.Max(0, Math.Min(1, a))); paint(); D.Pop(); }
    }

    /// <summary>
    /// A collection. It says what it is made of (Body) and its main shapes; the other states come
    /// from those, unless the collection has its own idea for them.
    /// </summary>
    public abstract class Family
    {
        public string Key, Group;
        public Words Name, Hint;
        public Color Main, Edge, Glow;
        public string Left = "ripple", Right = "ring", Trail = "ribbon";
        public bool Lively;                 // the normal pointer moves too
        public double Compact = 0.74;       // the pointer's size when it shares the picture
        public int BusyFrames = 30;
        public double Still = 0.3;          // the moment of waiting that shows when nothing moves
        public bool Centered;               // the normal pointer aims with its center
        public bool Exact;                  // Aim says the very pixel
        public string Stamp = "";           // changes when an imported collection does
        public virtual bool Has(Role r) { return true; }
        public virtual int Pace(Role r) { return 0; } // of each frame, in 1/60 s; 0: the usual

        public abstract void Body(Art a, Geometry g, bool small);
        public abstract void Arrow(Art a);
        public abstract void Busy(Art a);
        public virtual void Hand(Art a) { Body(a, Shapes.Hand(1), false); }
        public virtual void Mark(Art a, string what)   // help, pin, person: beside the pointer
        {
            if (what == "help") { var q = Shapes.Question; Body(a, q, true); }
            else if (what == "pin") Body(a, Shapes.Pin, true);
            else Body(a, Shapes.Person, true);
        }
        public virtual Geometry Head { get { return Shapes.HeadRound; } } // points up, tip at 32,5
        public virtual double Shaft { get { return 6; } }
        public virtual void Stretch(Art a, params double[] turns)
        {
            Geometry g = null;
            foreach (var t in turns)
                foreach (var side in new[] { 0, 180 })
                {
                    var one = Art.Move(Head, 0, 0, t + side);
                    g = g == null ? one : Art.Plus(g, one);
                    if (Shaft > 0) { Point p = Art.On(32, 32, 16, t + side); g = Art.Plus(g, Art.Bar(32, 32, p.X, p.Y, Shaft)); }
                }
            Body(a, g, false);
        }
        public virtual void Up(Art a) { Body(a, Art.Plus(Art.Move(Head, 0, 0), Art.Bar(32, 18, 32, 54, Math.Max(6, Shaft))), false); }
        public virtual void Beam(Art a) { Body(a, Shapes.Beam, false); }
        public virtual void Cross(Art a) { Body(a, Shapes.Cross, true); Body(a, Art.Dot(32, 32, 2.6), true); }
        public virtual void No(Art a) { Body(a, Shapes.No, false); }
        public virtual void Write(Art a) { Body(a, Shapes.Pencil, false); Body(a, Shapes.PencilTip, true); }
        public virtual void Working(Art a)
        {
            a.Scale(Compact, Compact, 6, 5, () => Arrow(a));
            a.D.PushTransform(new MatrixTransform(0.5, 0, 0, 0.5, 46 - 16, 46 - 16));
            Busy(a);
            a.D.Pop();
        }

        /// <summary>How the pointer takes a click; its tip doesn't leave its place.</summary>
        public virtual void React(Art a, Role r, Point tip, Action paint) { double k = 1 - a.Hit * 0.16; a.Scale(k, k, tip.X, tip.Y, paint); }

        public virtual int Frames(Role r) { return r == Role.Wait || r == Role.AppStarting ? BusyFrames : r == Role.Arrow && Lively ? 24 : 1; }

        public virtual void Paint(Art a, Role r)
        {
            Action draw = () => Draw(a, r);
            if (a.P >= 0) React(a, r, Aim(r), draw); else draw();
        }

        /// <summary>About where it points. The exact pixel is taken from the picture.</summary>
        public virtual Point Aim(Role r)
        {
            switch (r)
            {
                case Role.Arrow: case Role.Help: case Role.AppStarting: case Role.Pin: case Role.Person: return Centered && r == Role.Arrow ? new Point(32, 32) : new Point(6, 5);
                case Role.Hand: return Centered ? new Point(32, 32) : new Point(24, 5);
                case Role.UpArrow: return new Point(32, 5);
                case Role.NWPen: return new Point(7, 57);
                default: return new Point(32, 32);
            }
        }

        protected virtual void Draw(Art a, Role r)
        {
            switch (r)
            {
                case Role.Arrow: Arrow(a); break;
                case Role.Help: Beside(a, "help"); break;
                case Role.Pin: Beside(a, "pin"); break;
                case Role.Person: Beside(a, "person"); break;
                case Role.AppStarting: Working(a); break;
                case Role.Wait: Busy(a); break;
                case Role.Crosshair: Cross(a); break;
                case Role.IBeam: Beam(a); break;
                case Role.NWPen: Write(a); break;
                case Role.No: No(a); break;
                case Role.SizeNS: Stretch(a, 0); break;
                case Role.SizeWE: Stretch(a, 90); break;
                case Role.SizeNWSE: Stretch(a, 135); break;
                case Role.SizeNESW: Stretch(a, 45); break;
                case Role.SizeAll: Stretch(a, 0, 90); break;
                case Role.UpArrow: Up(a); break;
                case Role.Hand: Hand(a); break;
            }
        }

        public virtual void Beside(Art a, string what) { a.Scale(Compact, Compact, 6, 5, () => Arrow(a)); Mark(a, what); }
    }

    /// <summary>Shapes that several collections share.</summary>
    public static class Shapes
    {
        public static readonly Geometry Dart = Art.Poly(new[] { 4.2, 4, 5, 4 }, 5, 3.5, 53, 31, 27.5, 37.5, 10, 58);
        public static readonly Geometry Classic = Art.Poly(new[] { 4, 4.5, 3, 4.5, 4.5, 3, 4.5 }, 5, 3.5, 53, 33, 38.5, 37.5, 47, 53.5, 36, 59, 27, 44, 13, 57.5);
        public static readonly Geometry HeadRound = Art.Poly(3, 32, 4, 44.5, 19, 19.5, 19);
        public static readonly Geometry HeadSharp = Art.Poly(0.6, 32, 3, 44, 21, 32, 16.5, 20, 21);
        public static readonly Geometry HeadOpen = Art.Plus(Art.Bar(32, 7, 21, 18, 5.4), Art.Bar(32, 7, 43, 18, 5.4));
        public static readonly Geometry Beam = Art.Plus(Art.Bar(32, 11, 32, 53, 5), Art.Bar(23, 7.5, 29, 8.5, 4.6), Art.Bar(29, 8.5, 32, 12, 4.6), Art.Bar(41, 7.5, 35, 8.5, 4.6), Art.Bar(35, 8.5, 32, 12, 4.6),
            Art.Bar(23, 56.5, 29, 55.5, 4.6), Art.Bar(29, 55.5, 32, 52, 4.6), Art.Bar(41, 56.5, 35, 55.5, 4.6), Art.Bar(35, 55.5, 32, 52, 4.6));
        public static readonly Geometry Cross = Art.Plus(Art.Bar(32, 5, 32, 24, 3.6), Art.Bar(32, 40, 32, 59, 3.6), Art.Bar(5, 32, 24, 32, 3.6), Art.Bar(40, 32, 59, 32, 3.6));
        public static readonly Geometry No = Art.Plus(Art.Ring(32, 32, 20, 7), Art.Bar(18.5, 18.5, 45.5, 45.5, 7));
        public static readonly Geometry Pencil = Art.Poly(new[] { 1.0, 3, 5, 5, 3 }, 6, 58, 11, 41, 44, 8, 56, 20, 23, 53);
        public static readonly Geometry PencilTip = Art.Poly(0.8, 6, 58, 8.6, 49, 15, 55.4);
        public static readonly Geometry Question = Art.Plus(Art.Arc(47, 42.5, 6.5, -80, 200).GetWidenedPathGeometry(Art.Round(Colors.Black, 5)), Art.Bar(50.2, 48.2, 47, 51.5, 5), Art.Bar(47, 51.5, 47, 52.5, 5), Art.Dot(47, 59.4, 2.9));
        public static readonly Geometry Pin = Art.Minus(Art.G("M47,62 C41,54 36,50 36,44 A11,11 0 1 1 58,44 C58,50 53,54 47,62 Z"), Art.Dot(47, 44, 4));
        public static readonly Geometry Person = Art.Plus(Art.Dot(47, 40, 6), Art.G("M36,61 C36,45 58,45 58,61 Q47,64 36,61 Z"));

        static Geometry hand;
        /// <summary>A hand that points up, its fingertip at about 24, 5.</summary>
        public static Geometry Hand(double chubby)
        {
            if (hand != null && chubby == 1) return hand;
            double w = 8.4 * chubby;
            var g = Art.Plus(Art.Bar(24, 8.5, 24, 36, w), Art.Bar(32.6, 25, 32.6, 38, w), Art.Bar(41, 27, 41, 40, w), Art.Bar(49, 30, 49, 42, w * 0.94), Art.Bar(12.5, 33, 21, 43, w),
                Art.Poly(6, 20, 32, 53, 32, 53, 44, 48.5, 60, 26, 60, 17, 46));
            if (chubby == 1) hand = g;
            return g;
        }
        /// <summary>The lines between the bent fingers.</summary>
        public static readonly Geometry HandLines = Art.G("M28.4,26 L28.4,36 M36.9,29 L36.9,37 M45.2,32 L45.2,38");
    }
}
