using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MuteFlow
{
    public enum GState { Active, Mixed, Muted }
    public enum AnimKind { Fluxo, Tesoura, Eco, Sutil }

    /// <summary>Colours and weights for one look. Built from a style preset plus the user's overrides.</summary>
    public sealed class Palette
    {
        public Color Speaker, Active, Mixed, Muted;
        public double Stroke = 1.2;     // stroke width in glyph units (24-unit grid)
        public double Glow = 1.0;       // 0 = no glow
        public double SpeakerGlow = 0.3;

        public Color StateColor(GState s)
        {
            return s == GState.Active ? Active : s == GState.Mixed ? Mixed : Muted;
        }
    }

    public sealed class StylePreset
    {
        public string Key, Label, Hint;
        public Color Speaker, Active, Mixed, Muted;
        public double Stroke, Glow, SpeakerGlow;

        public static readonly StylePreset[] All =
        {
            new StylePreset { Key = "clean", Label = "Clean", Hint = "Padrão, ciano",
                Speaker = Hex("#F5F8FF"), Active = Hex("#2BD6FF"), Mixed = Hex("#FFB547"), Muted = Hex("#FF5C6C"),
                Stroke = 1.2, Glow = 1.0, SpeakerGlow = 0.22 },
            new StylePreset { Key = "neon", Label = "Neon", Hint = "Violeta intenso",
                Speaker = Hex("#D9B2FF"), Active = Hex("#B45CFF"), Mixed = Hex("#FFB547"), Muted = Hex("#FF4F86"),
                Stroke = 1.25, Glow = 1.45, SpeakerGlow = 0.6 },
            new StylePreset { Key = "sofisticado", Label = "Sofisticado", Hint = "Champanhe",
                Speaker = Hex("#F7F2E8"), Active = Hex("#F2CB7A"), Mixed = Hex("#FF9548"), Muted = Hex("#FF6B5E"),
                Stroke = 1.12, Glow = 0.85, SpeakerGlow = 0.28 },
            new StylePreset { Key = "minimal", Label = "Minimal", Hint = "Sem brilho",
                Speaker = Hex("#F2F4F8"), Active = Hex("#DCE3EE"), Mixed = Hex("#FFC56B"), Muted = Hex("#FF7A7A"),
                Stroke = 1.0, Glow = 0.0, SpeakerGlow = 0.0 },
            // The colors of the island and of the center.
            new StylePreset { Key = "liquid", Label = "Liquid", Hint = "Vidro, azul da ilha",
                Speaker = Hex("#F4F7FD"), Active = Hex("#5AA9FF"), Mixed = Hex("#FFC56B"), Muted = Hex("#FA5C7A"),
                Stroke = 1.15, Glow = 0.6, SpeakerGlow = 0.15 },
        };

        public static StylePreset Get(string key)
        {
            foreach (var p in All) if (string.Equals(p.Key, key, StringComparison.OrdinalIgnoreCase)) return p;
            return All[0];
        }

        public static Color Hex(string s)
        {
            return (Color)ColorConverter.ConvertFromString(s);
        }

        public static bool TryHex(string s, out Color c)
        {
            c = Colors.White;
            if (string.IsNullOrWhiteSpace(s)) return false;
            try { c = Hex(s.Trim()); return true; } catch { return false; }
        }
    }

    public sealed class AnimInfo
    {
        public AnimKind Kind; public string Key, Label, Hint;
        public static readonly AnimInfo[] All =
        {
            new AnimInfo { Kind = AnimKind.Fluxo, Key = "fluxo", Label = "Fluxo", Hint = "Ondas recolhem, o X gira" },
            new AnimInfo { Kind = AnimKind.Tesoura, Key = "tesoura", Label = "Tesoura", Hint = "As ondas viram o X" },
            new AnimInfo { Kind = AnimKind.Eco, Key = "eco", Label = "Eco", Hint = "Eco ao ativar" },
            new AnimInfo { Kind = AnimKind.Sutil, Key = "sutil", Label = "Sutil", Hint = "Calma, sem molas" },
        };
        public static AnimInfo Get(string key)
        {
            foreach (var a in All) if (string.Equals(a.Key, key, StringComparison.OrdinalIgnoreCase)) return a;
            return All[0];
        }
    }

    /// <summary>
    /// The speaker symbol. Pure vector, redrawn from a few animatable parameters:
    ///   P0/P1  presence of the inner/outer sound wave (radius and sweep grow from the cone)
    ///   M0/M1  "Tesoura": how far each wave has rotated and straightened into a stroke of the X
    ///   Q      presence of the mute X (strokes grow from the centre while untwisting)
    ///   Amber  inner wave colour towards the "mixed" colour
    ///   Echo   a ripple that rolls outward after switching on
    ///   Hover, Press, Dim  micro-interactions / unavailable
    /// A GlowLayer (same geometry, thicker, gaussian-blurred) sits underneath.
    /// </summary>
    public sealed class GlyphLayer : FrameworkElement
    {
        public static readonly DependencyProperty P0Property = Reg("P0", 1.0);
        public static readonly DependencyProperty P1Property = Reg("P1", 1.0);
        public static readonly DependencyProperty M0Property = Reg("M0", 0.0);
        public static readonly DependencyProperty M1Property = Reg("M1", 0.0);
        public static readonly DependencyProperty QProperty = Reg("Q", 0.0);
        public static readonly DependencyProperty AmberProperty = Reg("Amber", 0.0);
        public static readonly DependencyProperty EchoProperty = Reg("Echo", 1.0);
        public static readonly DependencyProperty HoverProperty = Reg("Hover", 0.0);
        public static readonly DependencyProperty PressProperty = Reg("Press", 0.0);
        public static readonly DependencyProperty DimProperty = Reg("Dim", 0.0);

        static DependencyProperty Reg(string name, double def)
        {
            return DependencyProperty.Register(name, typeof(double), typeof(GlyphLayer),
                new FrameworkPropertyMetadata(def, FrameworkPropertyMetadataOptions.AffectsRender, OnChanged));
        }

        static void OnChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var g = (GlyphLayer)d;
            foreach (var gl in g.Glows) gl.InvalidateVisual();
        }

        public double P0 { get { return (double)GetValue(P0Property); } set { SetValue(P0Property, value); } }
        public double P1 { get { return (double)GetValue(P1Property); } set { SetValue(P1Property, value); } }
        public double M0 { get { return (double)GetValue(M0Property); } set { SetValue(M0Property, value); } }
        public double M1 { get { return (double)GetValue(M1Property); } set { SetValue(M1Property, value); } }
        public double Q { get { return (double)GetValue(QProperty); } set { SetValue(QProperty, value); } }
        public double Amber { get { return (double)GetValue(AmberProperty); } set { SetValue(AmberProperty, value); } }
        public double Echo { get { return (double)GetValue(EchoProperty); } set { SetValue(EchoProperty, value); } }
        public double Hover { get { return (double)GetValue(HoverProperty); } set { SetValue(HoverProperty, value); } }
        public double Press { get { return (double)GetValue(PressProperty); } set { SetValue(PressProperty, value); } }
        public double Dim { get { return (double)GetValue(DimProperty); } set { SetValue(DimProperty, value); } }

        public readonly List<GlowLayer> Glows = new List<GlowLayer>();
        public Palette Pal = new Palette { Speaker = Colors.White, Active = StylePreset.Hex("#2BD6FF"), Mixed = StylePreset.Hex("#FFB547"), Muted = StylePreset.Hex("#FF5C6C") };
        public AnimKind Anim = AnimKind.Fluxo;
        /// <summary>DIPs per glyph unit.</summary>
        public double Unit = 2.9;
        public Point Center;
        public double HitRadius = 34;

        public GlyphLayer() { IsHitTestVisible = true; }

        public void Repaint()
        {
            InvalidateVisual();
            foreach (var gl in Glows) gl.InvalidateVisual();
        }

        protected override HitTestResult HitTestCore(PointHitTestParameters p)
        {
            return (p.HitPoint - Center).Length <= HitRadius ? new PointHitTestResult(this, p.HitPoint) : null;
        }

        protected override void OnRender(DrawingContext dc) { GlyphPainter.Paint(dc, this, 0); }
    }

    public sealed class GlowLayer : FrameworkElement
    {
        public GlyphLayer Source;
        /// <summary>Stroke widening of this bloom pass (the blur radius is set by the owner).</summary>
        public double Spread = 2.6;
        public double Strength = 1;
        public GlowLayer() { IsHitTestVisible = false; }
        protected override void OnRender(DrawingContext dc) { if (Source != null) GlyphPainter.Paint(dc, Source, Spread, Strength); }
    }

    public static class GlyphPainter
    {
        // ---- geometry (24-unit design grid; visual centre at 11.3, 12) -------------------------
        public static readonly Geometry Speaker = Freeze(Geometry.Parse(
            "M6.9,9.1 L10.2,5.5 Q11.1,4.6 11.1,5.9 L11.1,18.1 Q11.1,19.4 10.2,18.5 L6.9,14.9 L4.4,14.9 " +
            "Q3.1,14.9 3.1,13.6 L3.1,10.4 Q3.1,9.1 4.4,9.1 Z"));

        static readonly Point WaveCenter = new Point(11.4, 12);
        const double R0 = 4.2, A0 = 52, R1 = 8.0, A1 = 54;
        static readonly Point XCenter = new Point(16.3, 12);
        const double XHalf = 2.6;
        public const double VisualCenterX = 11.3;

        static Geometry Freeze(Geometry g) { g.Freeze(); return g; }

        public static void Paint(DrawingContext dc, GlyphLayer g, double spread, double strength = 1)
        {
            var pal = g.Pal;
            bool glow = spread > 0;
            if (glow && pal.Glow <= 0.001) return;

            double hover = g.Hover, press = g.Press;
            double s = g.Unit * (1 + 0.025 * hover - 0.045 * press);
            double dim = Clamp01(g.Dim);
            int pops = 0;
            if (dim > 0.001) { dc.PushOpacity(1 - 0.55 * dim); pops++; }
            dc.PushTransform(new MatrixTransform(s, 0, 0, s, g.Center.X - VisualCenterX * s, g.Center.Y - 12 * s)); pops++;

            double baseStroke = pal.Stroke;
            double q = g.Q;
            double muteAmt = Clamp01(Math.Max(q, Math.Max(g.M0, g.M1)));

            // Speaker body
            {
                Color c = pal.Speaker;
                if (glow)
                {
                    if (pal.SpeakerGlow > 0.001)
                        DrawPath(dc, Speaker, WithA(c, Clamp01(0.55 * pal.SpeakerGlow * strength * (1 + 0.3 * hover))), baseStroke * spread * 0.8);
                }
                else DrawPath(dc, Speaker, WithA(c, 1 - 0.08 * muteAmt), baseStroke);
            }

            double wmul = glow ? spread : 1.0;
            double alphaMul = glow ? Clamp01(0.85 * strength * (1 + 0.3 * hover)) : 1.0;
            double hoverR = 1 + 0.035 * hover - 0.03 * press;

            Color inner = Lerp(pal.Active, pal.Mixed, g.Amber);
            Color outer = pal.Active;

            if (g.Anim == AnimKind.Tesoura)
            {
                DrawScissorWave(dc, 0, g.P0, g.M0, inner, pal, baseStroke * wmul, alphaMul, hoverR);
                DrawScissorWave(dc, 1, g.P1, g.M1, outer, pal, baseStroke * wmul, alphaMul, hoverR);
            }
            else
            {
                bool subtle = g.Anim == AnimKind.Sutil;
                DrawWave(dc, R0, A0, g.P0, inner, baseStroke * wmul, alphaMul, hoverR, subtle);
                DrawWave(dc, R1, A1, g.P1, outer, baseStroke * wmul, alphaMul, hoverR, subtle);
                DrawX(dc, q, pal.Muted, baseStroke * (glow ? spread * 0.78 : 1.05), alphaMul * (glow ? 0.85 : 1), subtle, press);
            }

            double e = g.Echo;
            if (e > 0.001 && e < 0.999)
            {
                double r = R1 * (1 + 0.55 * e) * hoverR, a = A1 * (1 - 0.18 * e);
                double alpha = 0.65 * Math.Pow(1 - e, 1.6) * alphaMul;
                DrawArc(dc, WaveCenter, r, a, WithA(pal.Active, alpha), baseStroke * wmul * (1 - 0.35 * e));
            }

            for (int i = 0; i < pops; i++) dc.Pop();
        }

        static void DrawWave(DrawingContext dc, double r0, double a0, double p, Color color, double stroke, double alphaMul, double hoverR, bool subtle)
        {
            if (p <= 0.001) return;
            double pc = Math.Max(0, p), p1 = Clamp01(p);
            double r, a, alpha;
            if (subtle)
            {
                r = r0 * (0.9 + 0.1 * p1);
                a = a0 * (0.78 + 0.22 * p1);
                alpha = Smooth(0, 1, p);
            }
            else
            {
                // Grows out of the cone: radius from half, sweep from zero. Spring overshoot (p>1) bulges a bit.
                r = r0 * (0.5 + 0.5 * pc);
                a = a0 * Math.Min(pc, 1.12);
                alpha = Smooth(0, 0.3, p);
            }
            DrawArc(dc, WaveCenter, r * hoverR, a, WithA(color, alpha * alphaMul), stroke * (0.62 + 0.38 * p1));
        }

        static void DrawX(DrawingContext dc, double q, Color color, double stroke, double alphaMul, bool subtle, double press)
        {
            if (q <= 0.001) return;
            double h, rot, alpha;
            if (subtle)
            {
                h = XHalf * (0.8 + 0.2 * Clamp01(q));
                rot = 0;
                alpha = Clamp01(q);
            }
            else
            {
                h = XHalf * Math.Max(0, q);
                rot = (1 - Clamp01(q)) * -55 * Math.PI / 180;
                alpha = Smooth(0, 0.22, q);
            }
            h *= 1 - 0.05 * press;
            var pen = MakePen(WithA(color, alpha * alphaMul), stroke);
            for (int k = 0; k < 2; k++)
            {
                double ang = (k == 0 ? Math.PI / 4 : -Math.PI / 4) + rot;
                var d = new Vector(Math.Cos(ang), Math.Sin(ang)) * (h * Math.Sqrt(2));
                dc.DrawLine(pen, XCenter - d, XCenter + d);
            }
        }

        /// <summary>"Tesoura": the arc's cubic Bézier is interpolated, in its own chord frame, into a straight stroke of the X.</summary>
        static void DrawScissorWave(DrawingContext dc, int i, double p, double m, Color waveColor, Palette pal, double stroke, double alphaMul, double hoverR)
        {
            if (p <= 0.001) return;
            double r0 = (i == 0 ? R0 : R1), a0 = (i == 0 ? A0 : A1);
            double pc = Math.Max(0, p);
            double r = r0 * (0.5 + 0.5 * Math.Min(pc, 1.1)) * hoverR;
            double a = a0 * Math.Min(pc, 1.1) * Math.PI / 180;
            if (a < 0.002) return;
            double alpha = Smooth(0, 0.3, p);

            // Arc as cubic Bézier in world space
            var c = WaveCenter;
            double t0 = -a, t1 = a;
            Point s0 = c + new Vector(r * Math.Cos(t0), r * Math.Sin(t0));
            Point s3 = c + new Vector(r * Math.Cos(t1), r * Math.Sin(t1));
            double kk = 4.0 / 3.0 * Math.Tan(a / 2) * r;
            Point s1 = s0 + new Vector(-Math.Sin(t0), Math.Cos(t0)) * kk;
            Point s2 = s3 - new Vector(-Math.Sin(t1), Math.Cos(t1)) * kk;

            // Arc chord frame: centre, direction 90deg
            Point frameA = new Point(c.X + r * Math.Cos(a), c.Y);
            double angA = 90, angB = i == 0 ? 45 : 135;
            double lenB = XHalf * 2 * Math.Sqrt(2);
            Point[] arcLocal = { ToLocal(s0, frameA, angA), ToLocal(s1, frameA, angA), ToLocal(s2, frameA, angA), ToLocal(s3, frameA, angA) };
            Point[] lineLocal = { new Point(-lenB / 2, 0), new Point(-lenB / 6, 0), new Point(lenB / 6, 0), new Point(lenB / 2, 0) };

            double mm = m;
            Point frame = Lerp(frameA, XCenter, mm);
            double ang = angA + (angB - angA) * mm;
            var pts = new Point[4];
            for (int k = 0; k < 4; k++) pts[k] = ToWorld(Lerp(arcLocal[k], lineLocal[k], mm), frame, ang);

            var geo = new StreamGeometry();
            using (var ctx = geo.Open())
            {
                ctx.BeginFigure(pts[0], false, false);
                ctx.BezierTo(pts[1], pts[2], pts[3], true, true);
            }
            geo.Freeze();
            Color col = Lerp(waveColor, pal.Muted, Clamp01(mm));
            double th = stroke * (0.62 + 0.38 * Clamp01(p)) * (1 + 0.05 * Clamp01(mm));
            dc.DrawGeometry(null, MakePen(WithA(col, alpha * alphaMul), th), geo);
        }

        static Point ToLocal(Point p, Point origin, double angDeg)
        {
            double a = angDeg * Math.PI / 180;
            var u = new Vector(Math.Cos(a), Math.Sin(a));
            var n = new Vector(Math.Sin(a), -Math.Cos(a));
            var d = p - origin;
            return new Point(d.X * u.X + d.Y * u.Y, d.X * n.X + d.Y * n.Y);
        }

        static Point ToWorld(Point l, Point origin, double angDeg)
        {
            double a = angDeg * Math.PI / 180;
            var u = new Vector(Math.Cos(a), Math.Sin(a));
            var n = new Vector(Math.Sin(a), -Math.Cos(a));
            return origin + u * l.X + n * l.Y;
        }

        public static void DrawArc(DrawingContext dc, Point c, double r, double aDeg, Color color, double stroke)
        {
            if (aDeg < 0.3 || r < 0.05 || color.A == 0) return;
            double a = aDeg * Math.PI / 180;
            var geo = new StreamGeometry();
            using (var ctx = geo.Open())
            {
                ctx.BeginFigure(new Point(c.X + r * Math.Cos(-a), c.Y + r * Math.Sin(-a)), false, false);
                ctx.ArcTo(new Point(c.X + r * Math.Cos(a), c.Y + r * Math.Sin(a)), new Size(r, r), 0, a > Math.PI / 2, SweepDirection.Clockwise, true, true);
            }
            geo.Freeze();
            dc.DrawGeometry(null, MakePen(color, stroke), geo);
        }

        static void DrawPath(DrawingContext dc, Geometry g, Color c, double stroke)
        {
            dc.DrawGeometry(null, MakePen(c, stroke), g);
        }

        public static Pen MakePen(Color c, double thickness)
        {
            var b = new SolidColorBrush(c); b.Freeze();
            var pen = new Pen(b, thickness)
            {
                StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round
            };
            pen.Freeze();
            return pen;
        }

        // ---- helpers ------------------------------------------------------------------------------
        public static double Clamp01(double v) { return v < 0 ? 0 : v > 1 ? 1 : v; }
        public static double Smooth(double e0, double e1, double x)
        {
            double t = Clamp01((x - e0) / (e1 - e0));
            return t * t * (3 - 2 * t);
        }
        public static Point Lerp(Point a, Point b, double t) { return new Point(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t); }
        public static Color Lerp(Color a, Color b, double t)
        {
            t = Clamp01(t);
            return Color.FromArgb((byte)Math.Round(a.A + (b.A - a.A) * t), (byte)Math.Round(a.R + (b.R - a.R) * t),
                                  (byte)Math.Round(a.G + (b.G - a.G) * t), (byte)Math.Round(a.B + (b.B - a.B) * t));
        }
        public static Color WithA(Color c, double a) { return Color.FromArgb((byte)Math.Round(255 * Clamp01(a) * c.A / 255.0), c.R, c.G, c.B); }
    }

    /// <summary>Choreography: which parameter moves when, with which curve, for each animation style.</summary>
    public static class Motion
    {
        static readonly IEasingFunction In = Fz(new CubicEase { EasingMode = EasingMode.EaseIn });
        static readonly IEasingFunction Out = Fz(new CubicEase { EasingMode = EasingMode.EaseOut });
        static readonly IEasingFunction InOut = Fz(new CubicEase { EasingMode = EasingMode.EaseInOut });
        static readonly IEasingFunction SineInOut = Fz(new SineEase { EasingMode = EasingMode.EaseInOut });
        static readonly IEasingFunction QuadOut = Fz(new QuadraticEase { EasingMode = EasingMode.EaseOut });
        static IEasingFunction Fz(EasingFunctionBase e) { e.Freeze(); return e; }

        public static void Snap(GlyphLayer g, GState s)
        {
            var t = Targets(s, g.Anim);
            foreach (var kv in t) { g.BeginAnimation(kv.Key, null); g.SetValue(kv.Key, kv.Value); }
            g.BeginAnimation(GlyphLayer.EchoProperty, null);
            g.Echo = 1;
        }

        static Dictionary<DependencyProperty, double> Targets(GState s, AnimKind k)
        {
            var d = new Dictionary<DependencyProperty, double>();
            bool sc = k == AnimKind.Tesoura;
            d[GlyphLayer.P0Property] = s == GState.Muted ? (sc ? 1 : 0) : 1;
            d[GlyphLayer.P1Property] = s == GState.Active ? 1 : (s == GState.Muted && sc ? 1 : 0);
            d[GlyphLayer.M0Property] = s == GState.Muted && sc ? 1 : 0;
            d[GlyphLayer.M1Property] = s == GState.Muted && sc ? 1 : 0;
            d[GlyphLayer.QProperty] = s == GState.Muted && !sc ? 1 : 0;
            d[GlyphLayer.AmberProperty] = s == GState.Mixed ? 1 : 0;
            return d;
        }

        public static Storyboard Transition(GlyphLayer g, GState to, double speed)
        {
            var sb = new Storyboard();
            speed = speed <= 0.1 ? 1 : speed;
            bool fromQuiet = g.P0 < 0.25 && g.M0 < 0.5; // inner wave currently invisible

            switch (g.Anim)
            {
                case AnimKind.Tesoura:
                    if (to == GState.Muted)
                    {
                        Add(sb, g, GlyphLayer.P0Property, 1, 260, Out, 0, speed);
                        Add(sb, g, GlyphLayer.P1Property, 1, 300, Out, 0, speed);
                        Add(sb, g, GlyphLayer.M1Property, 1, 700, SpringEase.Create(0.72, 1.4), 0, speed);
                        Add(sb, g, GlyphLayer.M0Property, 1, 700, SpringEase.Create(0.72, 1.4), 70, speed);
                        Add(sb, g, GlyphLayer.AmberProperty, 0, 380, Out, 0, speed);
                    }
                    else
                    {
                        Add(sb, g, GlyphLayer.M0Property, 0, 760, SpringEase.Create(0.64, 1.4), 0, speed);
                        Add(sb, g, GlyphLayer.P0Property, 1, 260, Out, 0, speed);
                        if (to == GState.Active)
                        {
                            Add(sb, g, GlyphLayer.M1Property, 0, 780, SpringEase.Create(0.64, 1.4), 80, speed);
                            Add(sb, g, GlyphLayer.P1Property, 1, 300, Out, 0, speed);
                            Add(sb, g, GlyphLayer.AmberProperty, 0, 420, Out, 60, speed);
                        }
                        else
                        {
                            Add(sb, g, GlyphLayer.M1Property, 0, 520, Out, 0, speed);
                            Add(sb, g, GlyphLayer.P1Property, 0, 420, InOut, 140, speed);
                            Add(sb, g, GlyphLayer.AmberProperty, 1, 460, Out, 120, speed);
                        }
                    }
                    Add(sb, g, GlyphLayer.QProperty, 0, 0, null, 0, speed);
                    break;

                case AnimKind.Sutil:
                    if (to == GState.Muted)
                    {
                        Add(sb, g, GlyphLayer.P1Property, 0, 480, SineInOut, 0, speed);
                        Add(sb, g, GlyphLayer.P0Property, 0, 480, SineInOut, 70, speed);
                        Add(sb, g, GlyphLayer.QProperty, 1, 520, SineInOut, 160, speed);
                        Add(sb, g, GlyphLayer.AmberProperty, 0, 0, null, 560, speed);
                    }
                    else
                    {
                        Add(sb, g, GlyphLayer.QProperty, 0, 380, SineInOut, 0, speed);
                        Add(sb, g, GlyphLayer.P0Property, 1, 560, SineInOut, 110, speed);
                        Add(sb, g, GlyphLayer.P1Property, to == GState.Active ? 1 : 0, 560, SineInOut, to == GState.Active ? 210 : 0, speed);
                        Add(sb, g, GlyphLayer.AmberProperty, to == GState.Mixed ? 1 : 0, fromQuiet ? 0 : 480, SineInOut, 0, speed);
                    }
                    break;

                default: // Fluxo and Eco
                    bool eco = g.Anim == AnimKind.Eco;
                    if (to == GState.Muted)
                    {
                        Add(sb, g, GlyphLayer.P1Property, 0, 360, InOut, 0, speed);
                        Add(sb, g, GlyphLayer.P0Property, 0, 380, InOut, 80, speed);
                        Add(sb, g, GlyphLayer.QProperty, 1, eco ? 760 : 680, eco ? SpringEase.Create(0.48, 1.7) : SpringEase.Create(0.68, 1.5), 170, speed);
                        Add(sb, g, GlyphLayer.AmberProperty, 0, 0, null, 470, speed);
                    }
                    else
                    {
                        Add(sb, g, GlyphLayer.QProperty, 0, 260, In, 0, speed);
                        Add(sb, g, GlyphLayer.P0Property, 1, 720, SpringEase.Create(0.6, 1.45), fromQuiet ? 90 : 0, speed);
                        if (to == GState.Active)
                        {
                            Add(sb, g, GlyphLayer.P1Property, 1, 760, SpringEase.Create(0.6, 1.45), fromQuiet ? 200 : 40, speed);
                            Add(sb, g, GlyphLayer.AmberProperty, 0, fromQuiet ? 0 : 420, Out, 0, speed);
                            if (eco)
                            {
                                var echo = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(1000 / speed)) { BeginTime = TimeSpan.FromMilliseconds(420 / speed), EasingFunction = QuadOut };
                                Storyboard.SetTarget(echo, g);
                                Storyboard.SetTargetProperty(echo, new PropertyPath(GlyphLayer.EchoProperty));
                                sb.Children.Add(echo);
                            }
                        }
                        else
                        {
                            Add(sb, g, GlyphLayer.P1Property, 0, 380, InOut, 0, speed);
                            Add(sb, g, GlyphLayer.AmberProperty, 1, fromQuiet ? 0 : 460, Out, 60, speed);
                        }
                    }
                    Add(sb, g, GlyphLayer.M0Property, 0, 0, null, 0, speed);
                    Add(sb, g, GlyphLayer.M1Property, 0, 0, null, 0, speed);
                    break;
            }
            sb.FillBehavior = FillBehavior.HoldEnd;
            sb.Begin(g, HandoffBehavior.SnapshotAndReplace, true);
            return sb;
        }

        static void Add(Storyboard sb, GlyphLayer g, DependencyProperty dp, double to, double ms, IEasingFunction e, double delay, double speed)
        {
            var a = new DoubleAnimation
            {
                To = to,
                Duration = TimeSpan.FromMilliseconds(Math.Max(0, ms / speed)),
                BeginTime = TimeSpan.FromMilliseconds(delay / speed),
                EasingFunction = e
            };
            Storyboard.SetTarget(a, g);
            Storyboard.SetTargetProperty(a, new PropertyPath(dp));
            sb.Children.Add(a);
        }

        /// <summary>Total length of a transition at a speed (for previews and offline rendering).</summary>
        public static double LengthMs(AnimKind k, double speed)
        {
            double ms = k == AnimKind.Eco ? 1500 : k == AnimKind.Tesoura ? 900 : k == AnimKind.Sutil ? 700 : 960;
            return ms / (speed <= 0.1 ? 1 : speed);
        }
    }
}
