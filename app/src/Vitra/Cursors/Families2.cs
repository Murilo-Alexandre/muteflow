using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Vitra.Pointers
{
    /// <summary>An armored glove that points. The core in its back charges, and fires on a click.</summary>
    public sealed class Gauntlet : Family
    {
        public Gauntlet()
        {
            Key = "gauntlet"; Group = "tech"; Name = new Words("Power Gauntlet", "Manopla de Energia");
            Hint = new Words("Armor plates and an energy core that fires through the fingertip", "Placas de armadura e um núcleo que dispara pela ponta do dedo");
            Main = Art.Rgb(0xC22B3C); Edge = Art.Rgb(0xE8C27A); Glow = Art.Rgb(0x5FF0FF); Left = "blast"; Right = "shock"; Trail = "sparks"; Compact = 0.8; Lively = true;
        }
        void Plate(Art a, Geometry g, Color c)
        {
            a.Fill(g, Art.Grad(g.Bounds.Left, g.Bounds.Top, g.Bounds.Right, g.Bounds.Bottom, Art.Light(c, 0.3), c, Art.Dark(c, 0.35)));
            a.Inner(g, Art.Light(c, 0.75), 1.1, 0.9, 0.7, 0.8); a.Line(g, Art.Dark(c, 0.78), 1);
        }
        static readonly Geometry finger1 = Art.Poly(new[] { 3.0, 3, 0.8, 0.8 }, -2.9, 0.2, 2.9, 0.2, 4.1, 10.4, -4.1, 10.4), finger2 = Art.Poly(1, -4.2, 11.4, 4.2, 11.4, 4.7, 20, -4.7, 20), finger3 = Art.Poly(1, -4.8, 21, 4.8, 21, 5, 31, -5.2, 31);
        static readonly Geometry palm = Art.Poly(new[] { 3.0, 4, 4, 3, 3, 4 }, -6.5, 29, 30, 29, 31, 44, 25, 54, 1, 54, -7.5, 43), cuff = Art.Poly(new[] { 1.5, 1.5, 3, 3 }, 0.5, 55, 25.5, 55, 30.5, 70, -4.5, 70);
        static readonly Geometry thumb1 = Art.Bar(-13.5, 29, -11.5, 35, 7), thumb2 = Art.Poly(2, -15.5, 36, -8, 34, -3, 45, -8, 50);
        static readonly Geometry[] bent = { Art.Poly(3.4, 6, 20, 14, 20, 14.4, 33, 6, 33), Art.Poly(3.4, 14.8, 21.4, 22.4, 21.4, 22.8, 33, 14.8, 33), Art.Poly(3.4, 23.2, 24, 30, 24, 30.4, 34, 23.2, 34) };
        static readonly Geometry whole = Art.Plus(finger1, finger2, finger3, Art.Bar(0, 6, 0, 32, 7.4), palm, cuff, thumb1, thumb2, bent[0], bent[1], bent[2], Art.Box(1, 50, 24, 8), Art.Bar(-12, 31, -9, 40, 6));
        /// <summary>The glove straight up, its fingertip at 0, 0.</summary>
        void Glove(Art a, double charge)
        {
            a.Shadow(whole, 1.1, 2); a.Line(whole, Art.Rgb(0x14060A), 3.2); a.Fill(whole, Art.Rgb(0x262A36));
            Plate(a, cuff, a.Main); a.Clip(cuff, () => { a.Fill(Art.Box(-6, 64.5, 40, 3), a.Edge); a.Fill(Art.Box(11, 55, 4, 9), Art.Dark(a.Edge, 0.25)); });
            Plate(a, thumb2, a.Main); Plate(a, thumb1, a.Edge);
            Plate(a, palm, a.Main);
            for (int i = 0; i < 3; i++) { Plate(a, bent[i], i == 1 ? Art.Dark(a.Main, 0.12) : a.Main); Plate(a, Art.Box(7.3 + i * 8.5, 27.6 + i * 0.7, 6 - i * 0.4, 3.6, 1.2), a.Edge); }
            Plate(a, finger3, a.Main); Plate(a, finger2, a.Edge); Plate(a, finger1, a.Main);
            // The core, and its lines to the finger.
            var line = Art.G("M8,35 L2,33 L0,27 L0,8"); double c = Math.Min(1, charge);
            a.Line(line, Art.Rgb(0x2A0A12), 2.2); a.Line(line, Art.A(a.Glow, 0.35 + 0.65 * c), 1.1); if (c > 0.6) a.Halo(line, a.Glow, 2.4, c);
            var core = Art.Dot(13, 41.5, 6.4);
            a.Fill(Art.Dot(13, 41.5, 8.6), Art.Rgb(0x1A0C12)); a.Line(Art.Dot(13, 41.5, 8), a.Edge, 1.5);
            a.Halo(core, a.Glow, 2 + 5 * charge, 0.35 + 0.8 * c);
            a.Fill(core, Art.Radial(13, 41.5, 6.6, Colors.White, Art.Mix(a.Glow, Colors.White, 0.3 + 0.4 * c), Art.Dark(a.Glow, 0.45 - 0.35 * c)));
            a.Line(Art.Star(13, 41.5, 4.4, 2.3, 3, 180), Art.A(Art.Rgb(0x08323E), 0.75), 1);
        }
        double Charge(Art a) { return a.P >= 0 ? (a.P < 0.18 ? 1.2 : a.Flash * 1.6) : 0.4 + 0.28 * Math.Sin(a.T * Math.PI * 2); }
        void Blast(Art a, double x, double y) { if (a.P < 0) return; double f = Math.Max(0, 1 - a.P * 2.2); if (f <= 0) return; a.Halo(Art.Dot(x, y, 2.5 * f), a.Glow, 9 * f, 1.5); a.Fill(Art.Dot(x, y, 2.8 * f), Colors.White); }
        public override void Arrow(Art a)
        {
            a.D.PushTransform(new TranslateTransform(5.5, 4)); a.D.PushTransform(new RotateTransform(-40)); a.D.PushTransform(new ScaleTransform(0.86, 0.86));
            Glove(a, Charge(a)); a.D.Pop(); a.D.Pop(); a.D.Pop(); Blast(a, 6, 5);
        }
        public override void Hand(Art a)
        {
            a.D.PushTransform(new TranslateTransform(24, 4.4)); a.D.PushTransform(new ScaleTransform(0.83, 0.83));
            a.Halo(Art.Dot(0, 3, 2), a.Glow, 7, 1); Glove(a, 1); a.D.Pop(); a.D.Pop(); Blast(a, 24, 5);
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.65 : 1;
            a.Shadow(g, 1, 2); a.Line(g, Art.Rgb(0x14060A), 3.6 * k); a.Line(g, a.Edge, 1.9 * k);
            a.Fill(g, Art.Grad(10, 6, 50, 58, Art.Light(a.Main, 0.3), a.Main, Art.Dark(a.Main, 0.4))); a.Inner(g, Art.Light(a.Main, 0.7), 1.3 * k, 0.9, 0.7 * k, 0.9 * k);
        }
        void Core(Art a, double x, double y, double r, double c) { a.Fill(Art.Dot(x, y, r + 2), Art.Rgb(0x14060A)); a.Halo(Art.Dot(x, y, r), a.Glow, 5, c); a.Fill(Art.Dot(x, y, r), Art.Radial(x, y, r, Colors.White, a.Glow, Art.Dark(a.Glow, 0.3))); }
        public override Geometry Head { get { return Art.Poly(new[] { 0.8, 1, 1, 1, 1 }, 32, 3, 45, 17, 41, 22, 23, 22, 19, 17); } }
        public override double Shaft { get { return 7.4; } }
        public override void Stretch(Art a, params double[] turns) { base.Stretch(a, turns); Core(a, 32, 32, 4, 0.9); }
        public override void Up(Art a) { base.Up(a); Core(a, 32, 46, 3, 0.8); }
        public override void Cross(Art a) { base.Cross(a); a.Line(Art.Dot(32, 32, 9), a.Glow, 1.2); Core(a, 32, 32, 1.6, 0.8); }
        public override void Beam(Art a)
        {
            // A ray between two emitters.
            var ray = Art.G("M32,13 L32,51"); a.Line(ray, Art.A(Art.Rgb(0x14060A), 0.8), 5.4); a.Halo(ray, a.Glow, 3.4, 0.9); a.Line(ray, a.Glow, 2.8); a.Line(ray, Colors.White, 1.2);
            Body(a, Art.Poly(new[] { 1.5, 1.5, 1, 1 }, 22, 6, 42, 6, 36, 15, 28, 15), true); Body(a, Art.Poly(new[] { 1.5, 1.5, 1, 1 }, 22, 58, 42, 58, 36, 49, 28, 49), true);
        }
        public override void No(Art a) { base.No(a); for (int i = 0; i < 4; i++) { Point p = Art.On(32, 32, 21, i * 90); Core(a, p.X, p.Y, 1.7, 0.7); } }
        public override void Write(Art a) { Body(a, Shapes.Pencil, false); var l = Art.G("M23,41 L46,18"); a.Line(l, Art.Rgb(0x14060A), 4); a.Halo(l, a.Glow, 2.6, 0.8); a.Line(l, a.Glow, 1.8); a.Halo(Art.Dot(9, 55, 1.4), a.Glow, 4, 1); a.Fill(Art.Dot(9.4, 54.6, 1.8), Colors.White); }
        public override void Busy(Art a)
        {
            a.Shadow(Art.Dot(32, 32, 24), 1); a.Fill(Art.Dot(32, 32, 25), Art.Rgb(0x14060A)); a.Fill(Art.Dot(32, 32, 23.6), Art.Grad(14, 12, 50, 54, Art.Light(a.Main, 0.35), a.Main, Art.Dark(a.Main, 0.4)));
            a.Fill(Art.Dot(32, 32, 18), Art.Rgb(0x10151E)); a.Line(Art.Dot(32, 32, 18), a.Edge, 1.3);
            for (int i = 0; i < 8; i++)
            {
                double far = ((a.T * 8 - i) % 8 + 8) % 8, on = Math.Max(0.16, 1 - far / 5); var g = Art.Arc(32, 32, 14, i * 45 + 5, 35);
                if (on > 0.5) a.Halo(g, a.Glow, 4, on * 0.7); a.Line(g, Art.A(Art.Light(a.Glow, on * 0.5), on), 4.4);
            }
            double p = 0.6 + 0.4 * Math.Sin(a.T * Math.PI * 4);
            a.Turn(-a.T * 120, 32, 32, () => a.Line(Art.Star(32, 32, 9, 4.6, 3), Art.A(a.Edge, 0.9), 1.6)); Core(a, 32, 32, 3.6, p);
        }
        public override void React(Art a, Role r, Point tip, Action paint)
        {
            double k = a.Hit * 5; bool hand = r == Role.Hand;    // thrown back by the shot, along the finger
            a.Shift(hand ? 0 : k * 0.64, hand ? k : k * 0.77, paint);
        }
    }

    /// <summary>A sight made of light. The left button fires and it recoils; the right one zooms.</summary>
    public sealed class Scope : Family
    {
        public Scope()
        {
            Key = "scope"; Group = "tech"; Name = new Words("Phantom Scope", "Mira Holográfica");
            Hint = new Words("Fires and recoils with the left button, zooms with the right one", "Dispara e recua com o botão esquerdo, aproxima com o direito");
            Main = Art.Rgb(0x7CFFE4); Edge = Art.Rgb(0x06262B); Glow = Art.Rgb(0xFF4D4D); Left = "shot"; Right = "zoom"; Trail = "none"; Lively = true; Centered = true; Compact = 0.74;
        }
        void Beam(Art a, Geometry g, Color c, double w) { a.Line(g, Art.A(a.Edge, 0.75), w + 2.4); a.Halo(g, c, 3, 0.7); a.Line(g, c, w); a.Line(g, Art.A(Colors.White, 0.75), w * 0.35); }
        public override void Body(Art a, Geometry g, bool small) { a.Line(g, Art.A(a.Edge, 0.8), small ? 3.4 : 4.2); a.Fill(g, Art.A(a.Edge, 0.55)); a.Halo(g, a.Main, 3, 0.55); a.Fill(g, Art.A(a.Main, 0.28)); a.Line(g, a.Main, small ? 1.4 : 1.7); }
        void Sight(Art a, bool link)
        {
            double kick = a.P >= 0 && !a.Right ? Math.Max(0, a.Hit) : 0, zoom = a.P >= 0 && a.Right ? Math.Sin(a.P * Math.PI) : 0;
            Color c = kick > 0.25 ? Art.Mix(a.Main, a.Glow, Math.Min(1, kick * 1.3)) : a.Main;
            double r = 20 * (1 + kick * 0.24 - zoom * 0.36), spin = a.T * 90 + zoom * 45;
            for (int i = 0; i < 4; i++) Beam(a, Art.Arc(32, 32, r, i * 90 + 14 + spin, 62), c, 2);
            for (int i = 0; i < 4; i++) { Point p = Art.On(32, 32, 8.5 + kick * 5 - zoom * 3, i * 90), q = Art.On(32, 32, 14.5 + kick * 8 - zoom * 5, i * 90); Beam(a, new LineGeometry(p, q), c, 2.2); }
            for (int i = 0; i < 4; i++) { Point p = Art.On(32, 32, Math.Min(29, r + 3.6), i * 90), q = Art.On(32, 32, Math.Min(30.5, r + 8), i * 90); Beam(a, new LineGeometry(p, q), c, 1.4); }
            if (link) for (int i = 0; i < 4; i++) a.Turn(i * 90, 32, 32, () => Beam(a, Art.G("M5,14 L5,5 L14,5"), a.Glow, 2.2));
            a.Fill(Art.Dot(32, 32, 3), Art.A(a.Edge, 0.8)); a.Fill(Art.Dot(32, 32, 1.9), a.Glow);
        }
        public override void Arrow(Art a) { Sight(a, false); }
        public override void Hand(Art a) { a.T = 0.5; Sight(a, true); }
        // Beside a sign, the sight still aims with its center: the picture keeps it where the pointer is.
        static readonly Geometry dart = Art.Poly(new[] { 1.0, 1, 2, 1 }, 5, 4, 46, 26, 26, 30, 14, 50);
        void Dart(Art a) { Body(a, dart, false); a.Fill(Art.Dot(20, 22, 2), a.Glow); }
        public override void Beside(Art a, string what) { Dart(a); Mark(a, what); }
        public override void Working(Art a) { Dart(a); a.D.PushTransform(new MatrixTransform(0.5, 0, 0, 0.5, 30, 30)); Busy(a); a.D.Pop(); }
        public override void Busy(Art a)
        {
            // A radar.
            a.Fill(Art.Dot(32, 32, 24), Art.A(a.Edge, 0.82)); Beam(a, Art.Dot(32, 32, 23), a.Main, 1.8); a.Line(Art.Dot(32, 32, 14), Art.A(a.Main, 0.4), 1); a.Line(Art.G("M32,10 L32,54 M10,32 L54,32"), Art.A(a.Main, 0.3), 0.9);
            for (int i = 0; i < 24; i++) { double t = a.T * 360 - i * 4; Point p = Art.On(32, 32, 21.5, t), q = Art.On(32, 32, 21.5, t - 4.6); a.Fill(Art.Poly(0, 32, 32, p.X, p.Y, q.X, q.Y), Art.A(a.Main, 0.55 * Math.Pow(1 - i / 24.0, 1.6))); }
            Point e = Art.On(32, 32, 21.5, a.T * 360); a.Line(new LineGeometry(new Point(32, 32), e), Art.Light(a.Main, 0.5), 1.8);
            foreach (var b in new[] { new[] { 14.0, 60 }, new[] { 9.0, 190 }, new[] { 17.0, 265 } }) { Point p = Art.On(32, 32, b[0], b[1]); double far = ((a.T * 360 - b[1]) % 360 + 360) % 360, on = Math.Max(0, 1 - far / 240); a.Halo(Art.Dot(p.X, p.Y, 1.6), a.Glow, 3, on); a.Fill(Art.Dot(p.X, p.Y, 2.2), Art.A(a.Glow, on)); }
        }
        public override Geometry Head { get { return Shapes.HeadSharp; } }
        public override void Stretch(Art a, params double[] turns)
        {
            foreach (var t in turns.SelectMany(x => new[] { x, x + 180 })) a.Turn(t, 32, 32, () => { Beam(a, Art.G("M22,15 L32,5 L42,15"), a.Main, 2.6); Beam(a, Art.G("M25.5,21 L32,14.5 L38.5,21"), Art.A(a.Main, 0.7), 1.7); });
            Beam(a, Art.Dot(32, 32, 4.6), a.Main, 1.5); a.Fill(Art.Dot(32, 32, 1.7), a.Glow);
        }
        public override void Beam(Art a) { Beam(a, Art.G("M32,10 L32,27 M32,37 L32,54"), a.Main, 2.2); Beam(a, Art.G("M23,14 L23,7 L30,7 M41,14 L41,7 L34,7 M23,50 L23,57 L30,57 M41,50 L41,57 L34,57"), a.Main, 1.9); a.Fill(Art.Dot(32, 32, 1.8), a.Glow); }
        public override void Cross(Art a) { Beam(a, Art.G("M32,3 L32,25 M32,39 L32,61 M3,32 L25,32 M39,32 L61,32 M29,10 L35,10 M29,54 L35,54 M10,29 L10,35 M54,29 L54,35"), a.Main, 1.7); a.Fill(Art.Dot(32, 32, 1.5), a.Glow); }
        public override void No(Art a) { Beam(a, Art.Dot(32, 32, 20), a.Glow, 2.6); Beam(a, Art.G("M24,24 L40,40 M40,24 L24,40"), a.Glow, 3); for (int i = 0; i < 4; i++) a.Turn(i * 90 + 45, 32, 32, () => Beam(a, Art.G("M32,5 L32,12"), a.Glow, 2)); }
        public override void Up(Art a) { Beam(a, Art.G("M20,18 L32,5 L44,18"), a.Main, 2.6); Beam(a, Art.G("M24,28 L32,19 L40,28"), a.Main, 2); Beam(a, Art.G("M32,28 L32,57"), a.Main, 2); }
        public override void React(Art a, Role r, Point tip, Action paint) { if (r == Role.Arrow || r == Role.Hand) paint(); else base.React(a, r, tip, paint); }
    }

    /// <summary>A small ghost whose hood points. It blinks, waits asleep and gets a fright on a click.</summary>
    public sealed class Ghost : Family
    {
        public Ghost()
        {
            Key = "ghost"; Group = "friends"; Name = new Words("Ghost Buddy", "Fantasminha");
            Hint = new Words("Points with its hood, blinks and jumps when you click", "Aponta com o capuz, pisca e leva um susto quando você clica");
            Main = Art.Rgb(0xF4F2FF); Edge = Art.Rgb(0x5B4B9A); Glow = Art.Rgb(0xB9A8FF); Left = "boo"; Right = "hearts"; Trail = "mist"; Lively = true; Compact = 0.8;
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.65 : 1;
            a.Shadow(g, 1, 2); a.Line(g, a.Edge, 4 * k); a.Fill(g, Art.Grad(10, 6, 48, 60, Colors.White, a.Main, Art.Mix(a.Main, a.Glow, 0.65)));
            a.Inner(g, a.Glow, 4 * k, 0.65, -1.6 * k, -1.8 * k);
        }
        static Geometry Cloth(double wave)
        {
            double w = wave * 2.4;
            return Geometry.Parse(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "M0,0 C5,3 17,9 18.5,26 C19.5,36 20,46 21,{0:0.##} Q15.5,{1:0.##} 11,{2:0.##} Q6,{3:0.##} 0,{4:0.##} Q-6,{3:0.##} -11,{2:0.##} Q-15.5,{1:0.##} -21,{0:0.##} C-20,46 -19.5,36 -18.5,26 C-17,12 -7,8 0,0 Z", 57 + w, 62 - w, 55 - w, 51 + w, 58 + w));
        }
        enum Mood { Calm, Blink, Fright, Sleep, Sad }
        void Face(Art a, double x, double y, double s, Mood m)
        {
            Color ink = Art.Rgb(0x2C2250);
            a.Shift(x, y, () => a.Scale(s, s, 0, 0, () =>
            {
                if (m != Mood.Fright) foreach (int i in new[] { -1, 1 }) a.Fill(Art.Dot(i * 10.4, 5.6, 2.6, 1.7), Art.A(Art.Rgb(0xFF8FB8), 0.75));
                foreach (int i in new[] { -1, 1 })
                {
                    if (m == Mood.Blink || m == Mood.Sleep) { a.Line(Art.G(i < 0 ? "M-9,0 Q-6.4,2.6 -3.8,0" : "M3.8,0 Q6.4,2.6 9,0"), ink, 1.7); continue; }
                    double big = m == Mood.Fright ? 1.35 : 1; a.Fill(Art.Dot(i * 6.4, 0, 2.7 * big, 3.7 * big), ink); a.Fill(Art.Dot(i * 6.4 - 0.9, -1.4, 1.1 * big), Colors.White);
                }
                if (m == Mood.Fright) a.Fill(Art.Dot(0, 8.6, 2.8, 3.8), ink); else if (m == Mood.Sad) a.Line(Art.G("M-2.8,8 Q0,5 2.8,8"), ink, 1.6); else if (m == Mood.Sleep) a.Fill(Art.Dot(0, 6.4, 1.3, 1.6), ink); else a.Line(Art.G("M-2.8,5 Q0,8.6 2.8,5"), ink, 1.6);
            }));
        }
        void Buddy(Art a, Mood m, double wave)
        {
            var g = Cloth(wave); double up = m == Mood.Fright ? -7 : 0;
            Body(a, Art.Plus(g, Art.Bar(-17, 36, -23, 38 + up, 7), Art.Bar(17, 36, 23, 38 + up, 7)), false); Face(a, 0, 27, 1, m);
        }
        Mood Now(Art a) { return a.P >= 0 && a.P < 0.75 ? Mood.Fright : a.T > 0.82 && a.T < 0.92 ? Mood.Blink : Mood.Calm; }
        public override void Arrow(Art a)
        {
            a.D.PushTransform(new TranslateTransform(5, 4)); a.D.PushTransform(new RotateTransform(-41)); a.D.PushTransform(new ScaleTransform(0.94, 0.94));
            Buddy(a, Now(a), Math.Sin(a.T * Math.PI * 2)); a.D.Pop(); a.D.Pop(); a.D.Pop();
        }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1.12), false); a.Line(Shapes.HandLines, Art.A(a.Edge, 0.7), 1.4); Face(a, 35, 46, 0.66, a.P >= 0 && a.P < 0.75 ? Mood.Fright : Mood.Calm); }
        public override void Busy(Art a)
        {
            double y = Math.Sin(a.T * Math.PI * 2) * 2.4;
            a.D.PushTransform(new TranslateTransform(29, 8 + y)); a.D.PushTransform(new ScaleTransform(0.8, 0.8)); Buddy(a, Mood.Sleep, Math.Sin(a.T * Math.PI * 2 + 1)); a.D.Pop(); a.D.Pop();
            for (int i = 0; i < 2; i++) { double t = (a.T + i * 0.5) % 1, s = 0.6 + t * 0.6; a.Fade(Math.Sin(t * Math.PI), () => a.Shift(46 + t * 6, 20 - t * 16, () => a.Scale(s, s, 0, 0, () => { a.Line(Art.G("M0,0 L8,0 L0,9 L8,9"), a.Edge, 4.4); a.Line(Art.G("M0,0 L8,0 L0,9 L8,9"), Colors.White, 2); }))); }
        }
        public override double Shaft { get { return 13; } }
        public override void Stretch(Art a, params double[] turns) { base.Stretch(a, turns); Face(a, 32, 30, turns.Length > 1 ? 0.8 : 0.62, Mood.Calm); }
        public override void No(Art a) { Body(a, Art.Dot(32, 33, 17), false); a.Line(Shapes.No, a.Edge, 3); a.Fill(Shapes.No, Art.Rgb(0xFF4E7A)); a.Shift(0, 1, () => { var b = Art.Dot(32, 33, 13, 10); a.Line(b, a.Edge, 2.6); a.Fill(b, a.Main); Face(a, 32, 31, 0.8, Mood.Sad); }); }
        public override void React(Art a, Role r, Point tip, Action paint) { double k = a.Hit; a.Scale(1 - k * 0.1, 1 + k * 0.1, tip.X, tip.Y, paint); }
    }

    /// <summary>A cat's arm. The claw is the tip; the paw shows its pads on a link.</summary>
    public sealed class Cat : Family
    {
        public Cat()
        {
            Key = "cat"; Group = "friends"; Name = new Words("Cat Paw", "Pata de Gato");
            Hint = new Words("A paw that taps, and a cat that sleeps while you wait", "Uma patinha que cutuca e um gato que dorme enquanto você espera");
            Main = Art.Rgb(0xF6A04D); Edge = Art.Rgb(0x4A2412); Glow = Art.Rgb(0xFF9DB5); Left = "paws"; Right = "hearts"; Trail = "paws"; Compact = 0.78; BusyFrames = 36;
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.65 : 1; a.Shadow(g, 1, 2); a.Line(g, a.Edge, 4 * k); a.Fill(g, Art.Grad(10, 6, 48, 60, Art.Light(a.Main, 0.3), a.Main));
            a.Inner(g, Art.Dark(a.Main, 0.4), 3.4 * k, 0.5, -1.5 * k, -1.6 * k); a.Inner(g, Art.Light(a.Main, 0.7), 1.4 * k, 0.8, 0.8 * k, 1 * k);
        }
        static readonly Geometry arm = Art.Plus(Art.Box(-9.5, 14, 19, 41, 4), Art.Dot(0, 16, 12.4, 11), Art.Dot(-8.4, 9.4, 5.8), Art.Dot(0, 6.6, 6.2), Art.Dot(8.4, 9.4, 5.8));
        static readonly Geometry claws = Art.Plus(Art.Poly(0.6, 0, -3.4, 2.4, 3.6, -2.4, 3.6), Art.Poly(0.6, -10.4, 0.6, -6.6, 6.6, -11.4, 7.6), Art.Poly(0.6, 10.4, 0.6, 11.4, 7.6, 6.6, 6.6));
        static readonly Geometry nail = Art.Poly(0.6, 0, -2.6, 2, 3.6, -2, 3.6);
        void Arm(Art a, bool pads, bool open)
        {
            var c = open ? claws : nail; a.Shadow(Art.Plus(arm, c), 1, 2); a.Line(c, a.Edge, 3.2); a.Line(arm, a.Edge, 4); a.Fill(c, Colors.White);
            a.Fill(arm, Art.Grad(-10, 0, 12, 40, Art.Light(a.Main, 0.35), a.Main));
            a.Clip(arm, () =>
            {
                foreach (var y in new[] { 34, 43, 52 }) a.Fill(Art.Poly(1.5, -12, y - 2.5, -1, y, -12, y + 3.5), Art.Dark(a.Main, 0.32)); foreach (var y in new[] { 38.5, 47.5, 56.5 }) a.Fill(Art.Poly(1.5, 12, y - 2.5, 2, y, 12, y + 3.5), Art.Dark(a.Main, 0.32));
                a.Fill(Art.Plus(Art.Dot(0, 15, 13, 10.6), Art.Dot(-8.4, 9.4, 6), Art.Dot(0, 6.6, 6.4), Art.Dot(8.4, 9.4, 6)), Art.Rgb(0xFFF4E6));
            });
            a.Inner(arm, Art.Dark(a.Main, 0.5), 3, 0.45, -1.6, -1);
            if (pads) { a.Fill(Art.G("M0,13 C6,13 8.6,18 7,21 C5.6,23.6 3,22 0,22 C-3,22 -5.6,23.6 -7,21 C-8.6,18 -6,13 0,13 Z"), a.Glow); a.Fill(Art.Dot(-8.4, 9.6, 2.5, 3), a.Glow); a.Fill(Art.Dot(0, 7, 2.7, 3.2), a.Glow); a.Fill(Art.Dot(8.4, 9.6, 2.5, 3), a.Glow); }
            else a.Line(Art.G("M-4.2,6 L-4.2,12 M4.2,6 L4.2,12"), Art.A(a.Edge, 0.75), 1.5);
        }
        public override void Arrow(Art a)
        {
            a.D.PushTransform(new TranslateTransform(6.6, 5.6)); a.D.PushTransform(new RotateTransform(-40)); a.D.PushTransform(new ScaleTransform(0.94, 0.94));
            a.Clip(Art.Poly(0, -40, -20, 40, -20, 40, 57, -40, 57), () => Arm(a, false, a.P >= 0 && a.P < 0.6)); a.D.Pop(); a.D.Pop(); a.D.Pop();
        }
        public override void Hand(Art a) { a.D.PushTransform(new TranslateTransform(24, 7)); a.D.PushTransform(new ScaleTransform(0.94, 0.94)); a.Clip(Art.Box(-24, -8, 60, 66), () => Arm(a, true, a.P >= 0 && a.P < 0.6)); a.D.Pop(); a.D.Pop(); }
        public override void Beam(Art a) { base.Beam(a); foreach (int y in new[] { 8, 56 }) foreach (int x in new[] { 24, 32, 40 }) { var t = Art.Dot(x, y, 3.6); a.Line(t, a.Edge, 2); a.Fill(t, Art.Rgb(0xFFF4E6)); } }
        public override void Busy(Art a)
        {
            double b = Math.Sin(a.T * Math.PI * 2) * 0.9;
            var body = Art.Dot(32, 39, 23, 16.5 + b); var ears = Art.Plus(Art.Poly(1.6, 11, 24, 21, 27.5, 13, 36), Art.Poly(1.6, 33, 24, 24, 27.5, 32, 36)); var head = Art.Plus(Art.Dot(22, 37, 12.4, 10.4), ears);
            Body(a, body, false);
            a.Clip(body, () => { foreach (var x in new[] { 38, 45, 52 }) a.Line(Geometry.Parse("M" + x + ",20 Q" + (x + 4) + ",28 " + (x - 1) + ",33"), Art.Dark(a.Main, 0.35), 3); });
            var tail = Geometry.Parse(string.Format(System.Globalization.CultureInfo.InvariantCulture, "M52,44 Q50,57 34,54 Q24,52.6 {0:0.#},{1:0.#}", 18 + b, 54 + b * 1.6)); a.Line(tail, a.Edge, 10.4); a.Line(tail, a.Main, 6.6); a.Line(Geometry.Parse("M24,53.6 L19,54"), Art.Rgb(0xFFF4E6), 6);
            Body(a, head, true); a.Fill(Art.Dot(22, 41, 6, 4), Art.Rgb(0xFFF4E6)); a.Fill(Art.Poly(0.5, 20.4, 39, 23.6, 39, 22, 40.8), a.Glow); a.Line(Art.G("M14.6,36.4 Q17,38.6 19,36.4 M25,36.4 Q27,38.6 29.4,36.4 M20,42.4 Q22,43.8 22,41 Q22,43.8 24,42.4"), a.Edge, 1.4);
            for (int i = 0; i < 2; i++) { double t = (a.T + i * 0.5) % 1; a.Fade(Math.Sin(t * Math.PI), () => a.Shift(36 + t * 12, 18 - t * 13, () => { var z = Art.G("M0,0 L7,0 L0,8 L7,8"); a.Line(z, a.Edge, 4.2); a.Line(z, Colors.White, 1.9); })); }
        }
        static Geometry Print(double x, double y, double s) { return Art.Plus(Art.Dot(x, y + 2 * s, 4.6 * s, 3.8 * s), Art.Dot(x - 5 * s, y - 1.8 * s, 1.9 * s, 2.4 * s), Art.Dot(x - 1.8 * s, y - 4.6 * s, 1.9 * s, 2.5 * s), Art.Dot(x + 1.8 * s, y - 4.6 * s, 1.9 * s, 2.5 * s), Art.Dot(x + 5 * s, y - 1.8 * s, 1.9 * s, 2.4 * s)); }
        public override double Shaft { get { return 8; } }
        public override void Stretch(Art a, params double[] turns) { base.Stretch(a, turns); var p = Print(32, 32, 0.95); a.Line(p, a.Edge, 3); a.Fill(p, Art.Rgb(0xFFF4E6)); }
        public override void No(Art a) { var p = Print(32, 32.5, 2.3); a.Line(p, a.Edge, 3); a.Fill(p, Art.Rgb(0xFFF4E6)); a.Shadow(Shapes.No, 0.8); a.Line(Shapes.No, a.Edge, 3); a.Fill(Shapes.No, Art.Rgb(0xF2503C)); }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Turn(r == Role.Arrow ? a.Hit * 7 : 0, tip.X, tip.Y, () => a.Scale(1 - a.Hit * 0.1, 1 - a.Hit * 0.1, tip.X, tip.Y, paint)); }
    }

    /// <summary>A little machine in the shape of a pointer, with eyes on its screen.</summary>
    public sealed class Bot : Family
    {
        public Bot()
        {
            Key = "bot"; Group = "friends"; Name = new Words("Bit the Bot", "Bit, o Robô");
            Hint = new Words("A pointer with a face on its screen. It winks and loads its battery", "Um ponteiro com rosto na tela. Pisca e recarrega a bateria");
            Main = Art.Rgb(0xF3F6FB); Edge = Art.Rgb(0x26334D); Glow = Art.Rgb(0x35E0FF); Left = "bits"; Right = "ring"; Trail = "bits"; Lively = true; Compact = 0.8;
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.65 : 1; a.Shadow(g, 1, 2); a.Line(g, a.Edge, 4 * k); a.Fill(g, Art.Grad(10, 6, 48, 60, Art.Light(a.Main, 0.6), a.Main, Art.Dark(a.Main, 0.2)));
            a.Inner(g, Art.Dark(a.Main, 0.45), 2.6 * k, 0.6, -1.3 * k, -1.5 * k); a.Inner(g, Colors.White, 1.3 * k, 1, 0.8 * k, 0.9 * k);
        }
        static readonly Geometry shell = Art.Poly(new[] { 4.0, 9, 9, 9 }, 4.6, 3.4, 60, 24, 48, 50, 23, 61);
        static readonly Geometry screen = Art.Poly(new[] { 5.0, 6, 6, 6 }, 15.5, 14, 49, 27, 42.5, 43.5, 27, 50);
        void Eyes(Art a, double x, double y, double s, int mood, double look)
        {
            a.Shift(x, y, () => a.Scale(s, s, 0, 0, () =>
            {
                for (int i = -1; i <= 1; i += 2)
                {
                    Geometry e = mood == 2 ? Art.G(i < 0 ? "M-9,-3 L-4.6,0 L-9,3" : "M9,-3 L4.6,0 L9,3") : mood == 1 && i > 0 || mood == 3 ? Art.G(i < 0 ? "M-9,1 Q-6.6,-2 -4.2,1" : "M4.2,1 Q6.6,-2 9,1") : Art.Box(i * 6.6 - 2 + look, -3.6, 4, 7.2, 2);
                    a.Halo(e, a.Glow, 3, 0.8); if (mood == 0 || mood == 1 && i < 0) a.Fill(e, a.Glow); else a.Line(e, a.Glow, 2.2);
                }
            }));
        }
        public override void Arrow(Art a)
        {
            Body(a, shell, false); a.Line(screen, a.Edge, 2.4); a.Fill(screen, Art.Grad(16, 14, 44, 50, Art.Rgb(0x1B2A45), Art.Rgb(0x0A1120)));
            double look = a.T < 0.3 ? 0 : a.T < 0.55 ? -1.4 : a.T < 0.75 ? 1.4 : 0; int mood = a.P >= 0 && a.P < 0.8 ? 2 : a.T > 0.86 && a.T < 0.95 ? 1 : 0;
            a.Turn(-18, 33, 33, () => Eyes(a, 33.4, 33.4, 1.02, mood, look));
            a.Clip(screen, () => a.Fill(Art.Poly(0, 14, 12, 34, 20, 20, 36), Art.A(Colors.White, 0.14)));
        }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1.1), false); a.Line(Shapes.HandLines, a.Edge, 1.5); var s = Art.Box(25, 41, 24, 13, 4); a.Fill(s, Art.Rgb(0x101A2E)); a.Line(s, a.Edge, 1.2); Eyes(a, 37, 47.5, 0.72, a.P >= 0 && a.P < 0.8 ? 2 : 3, 0); }
        public override void Busy(Art a)
        {
            var box = Art.Plus(Art.Box(8, 18, 44, 28, 8), Art.Box(50, 26, 7, 12, 2.5)); Body(a, box, false); var s = Art.Box(12, 22, 36, 20, 4.5); a.Fill(s, Art.Rgb(0x0E1728));
            double t = a.T; int n = t < 0.8 ? (int)(t / 0.8 * 5) : 5;
            if (t > 0.8) Eyes(a, 30, 32, 1, 3, 0); else for (int i = 0; i < n + 1 && i < 5; i++) { double on = i < n ? 1 : (t / 0.8 * 5) % 1; var b = Art.Box(14.6 + i * 6.4, 25, 4.8, 14, 1.4); a.Fade(on, () => { a.Halo(b, a.Glow, 2, 0.4); a.Fill(b, Art.Mix(Art.Rgb(0xFF5C6C), a.Glow, i / 3.0)); }); }
        }
        public override double Shaft { get { return 12; } }
        public override void Stretch(Art a, params double[] turns) { base.Stretch(a, turns); var s = Art.Box(22.5, 26.5, 19, 11, 4); a.Fill(s, Art.Rgb(0x101A2E)); a.Line(s, a.Edge, 1.2); Eyes(a, 32, 32, 0.62, 0, 0); }
        public override void No(Art a) { Body(a, Art.Dot(32, 32, 24), false); a.Fill(Art.Dot(32, 32, 18), Art.Rgb(0x190B14)); var x = Art.G("M23,23 L41,41 M41,23 L23,41"); Color r = Art.Rgb(0xFF4D66); a.Halo(x, r, 4, 0.9); a.Line(x, r, 5); }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Shift(a.Hit * 1.5, a.Hit * 1.5, () => base.React(a, r, tip, paint)); }
    }
}
