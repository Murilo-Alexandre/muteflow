using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Vitra.Pointers
{
    /// <summary>A signal that breaks: slices out of place, with the colors apart.</summary>
    public sealed class Glitch : Family
    {
        public Glitch()
        {
            Key = "glitch"; Group = "retro"; Name = new Words("Lost Signal", "Sinal Perdido"); Hint = new Words("Black, with cyan and pink out of register. It breaks up by itself and on a click", "Preto, com ciano e rosa fora de registro. Falha sozinho e no clique");
            Main = Art.Rgb(0x0B0B12); Edge = Art.Rgb(0x18F0FF); Glow = Art.Rgb(0xFF2BB4); Left = "glitch"; Right = "bits"; Trail = "bits"; Lively = true; BusyFrames = 24;
        }
        static double Noise(int n) { double v = Math.Sin(n * 127.1 + 3.7) * 43758.5453; return v - Math.Floor(v); }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.7 : 1, bad = a.P >= 0 ? 1.6 * (1 - a.P) + 0.3 : a.T > 0.7 && a.T < 0.95 ? 1 : 0; int now = a.P >= 0 ? 50 + (int)(a.P * 9) : (int)(a.T * 24);
            a.Shadow(g, 0.7, 2);
            for (int i = 0; i < 8; i++)
            {
                double dx = i == 2 ? 2.4 : i == 5 ? -2.2 : 0; if (bad > 0 && Noise(now * 11 + i) > 0.45) dx += (Noise(now * 7 + i * 3) - 0.5) * 13 * bad; dx *= k;
                a.Clip(Art.Box(-20, i * 8, 104, 8.06), () => a.Shift(dx, 0, () => { a.Shift(-2.3 * k, 0, () => a.Line(g, a.Edge, 2.6 * k)); a.Shift(2.3 * k, 0.8 * k, () => a.Line(g, a.Glow, 2.6 * k)); a.Line(g, Colors.White, 1.5 * k); a.Fill(g, a.Main); }));
            }
            foreach (var y in new[] { 15.6, 41 }) a.Clip(g, () => a.Fill(Art.Box(0, y, 64, 1.3), Art.A(a.Edge, 0.55)));
        }
        public override void Arrow(Art a) { Body(a, Shapes.Classic, false); a.Line(Art.G("M46,20 L56,20"), a.Glow, 1.8); a.Line(Art.G("M4,44 L11,44"), a.Edge, 1.8); }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1.05), false); a.Line(Shapes.HandLines, Art.A(a.Edge, 0.8), 1.2); a.Line(Art.G("M33,12 L42,12"), a.Glow, 1.8); a.Line(Art.G("M8,52 L15,52"), a.Edge, 1.8); }
        public override void Busy(Art a)
        {
            var g = Art.Ring(32, 32, 19, 8); Body(a, g, false); a.Clip(g, () => { int n = (int)(a.T * 12); for (int i = 0; i < 5; i++) { double at = (n - i) * 30; a.Line(Art.Arc(32, 32, 19, at + 3, 23), Art.A(i % 2 == 0 ? a.Edge : a.Glow, 1 - i * 0.19), 6); } });
        }
    }

    /// <summary>Drawn with a pen on a page: the line shakes, as in a flip book.</summary>
    public sealed class Notebook : Family
    {
        public Notebook()
        {
            Key = "notebook"; Group = "craft"; Name = new Words("Doodle", "Rabisco de Caderno"); Hint = new Words("A paper plane drawn in class. The line trembles like a flip book", "Um avião de papel desenhado na aula. O traço treme como em um flip book");
            Main = Art.Rgb(0xFFFDF4); Edge = Art.Rgb(0x23408E); Glow = Art.Rgb(0xFF5A5A); Left = "stars"; Right = "hearts"; Trail = "dots"; Lively = true; BusyFrames = 24;
        }
        static Geometry Shake(Geometry g, double t, double much) { int n = (int)(t * 6) % 3; return Art.Warp(g, p => new Point(p.X + Math.Sin(p.Y * 0.31 + n * 2.1) * much, p.Y + Math.Sin(p.X * 0.27 + n * 1.7 + 1) * much)); }
        public override void Body(Art a, Geometry g, bool small)
        {
            var one = Shake(g, a.T, 0.6); a.Shadow(one, 0.8, 3); a.Line(one, a.Main, small ? 5 : 7); a.Fill(one, a.Main);
            a.Clip(one, () => { for (int i = -6; i < 16; i++) a.Line(Geometry.Parse("M" + (i * 6) + ",64 L" + (i * 6 + 28) + ",0"), Art.A(a.Edge, 0.17), 1.5); }); a.Line(one, a.Edge, small ? 1.9 : 2.5); a.Line(Shake(g, a.T + 0.4, 0.9), Art.A(a.Edge, 0.42), 1);
        }
        void Ink(Art a, string s, Color c, double w) { a.Line(Shake(Art.G(s), a.T, 0.4), c, w); }
        public override void Arrow(Art a) { Body(a, Art.Poly(new[] { 1.0, 1.4, 1, 1.4, 1, 1.4 }, 6, 5, 58, 27, 35, 36, 33, 51, 25, 42, 17, 57), false); Ink(a, "M6,5 L35,36 M6,5 L25,42", a.Edge, 1.8); Ink(a, "M45,45 Q51,48 50,55 M39,51 Q42,55 40,60", Art.A(a.Edge, 0.7), 1.6); }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1.05), false); Ink(a, "M28.4,26 L28.4,36 M36.9,29 L36.9,37 M45.2,32 L45.2,38 M20.4,11 Q24,8 27.4,11", a.Edge, 1.7); var h = Shake(Art.G("M36,55 C27,49 28,42 32,42 C35,42 36,45 36,45 C36,45 37,42 40,42 C44,42 45,49 36,55 Z"), a.T, 0.3); a.Line(h, a.Glow, 1.8); a.Fill(h, Art.A(a.Glow, 0.35)); }
        public override void Busy(Art a)
        {
            var d = Art.Dot(32, 32, 22); Body(a, d, false); int n = (int)(a.T * 12); for (int i = 0; i < 12; i++) { Point p = Art.On(32, 32, 19, i * 30), q = Art.On(32, 32, 16, i * 30); a.Line(new LineGeometry(p, q), a.Edge, 1.5); }
            a.Turn(n * 30, 32, 32, () => a.Line(Art.G("M32,32 L32,17"), a.Glow, 2.6)); a.Turn(60 + n * 2.5, 32, 32, () => a.Line(Art.G("M32,32 L32,22"), a.Edge, 2.8)); a.Fill(Art.Dot(32, 32, 2), a.Edge);
        }
        public override void No(Art a) { Body(a, Art.Dot(32, 32, 23), false); Ink(a, "M20,20 L44,44 M44,19 L20,45", a.Glow, 5); Ink(a, "M22,18 L46,42 M42,18 L18,43", Art.A(a.Glow, 0.5), 2); }
        public override void Beside(Art a, string what) { a.Scale(Compact, Compact, 6, 5, () => Arrow(a)); Color was = a.Edge; if (what != "person") a.Edge = a.Glow; Mark(a, what); a.Edge = was; }
    }

    /// <summary>Supper at midnight: a slice of pizza, a sausage, a doughnut, an ice pop.</summary>
    public sealed class Snacks : Cast
    {
        public Snacks()
        {
            Key = "snacks"; Name = new Words("Midnight Snack", "Lanche da Madrugada"); Hint = new Words("Pizza, watermelon, fries, a burnt egg and a doughnut that turns", "Pizza, melancia, batata frita, um ovo queimado e uma rosquinha girando");
            Main = C(0xFFC94D); Edge = C(0x3A1D14); Glow = C(0xFF5B4A); Left = "confetti"; Right = "hearts"; Trail = "confetti";
        }
        static readonly Color crust = Art.Rgb(0xD98B3A), pink = Art.Rgb(0xFF86B4), green = Art.Rgb(0x4DB35A), cream = Art.Rgb(0xFFF4DC);
        public override void Arrow(Art a)
        {
            Tip(a, 1, () =>
            {
                Obj(a, Art.Plus(Art.Poly(new[] { 1.4, 3, 3 }, 0, 0, 18, 48, -18, 48), Art.Bar(-9, 47, -9, 53, 6), Art.Bar(7, 46, 7, 55, 5)), a.Main, G("M-22,46 Q0,36 22,46 C24,53 19,56 15,53 Q0,45 -15,53 C-19,56 -24,53 -22,46 Z"), crust);
                foreach (var p in new[] { new[] { 0.5, 18, 3.8 }, new[] { -5.6, 32, 4.8 }, new[] { 7, 34, 4.4 } }) { a.Line(Art.Dot(p[0], p[1], p[2]), a.Edge, 1.3); a.Fill(Art.Dot(p[0], p[1], p[2]), a.Glow); a.Fill(Art.Dot(p[0] - 1.2, p[1] - 1.2, p[2] * 0.3), Art.Light(a.Glow, 0.6)); } a.Fill(Art.Bar(-1, 26, 2, 28, 1.6), green); a.Fill(Art.Bar(2, 41, 4, 39, 1.6), green);
            });
        }
        public override void Hand(Art a)
        {
            Fist(a, 1.16, C(0xE9A25C)); a.Line(G("M22,10 C27,14 21,18 26,22 C22,26 27,30 23,35"), C(0xD8362F), 2.6); a.Line(G("M22,10 C27,14 21,18 26,22 C22,26 27,30 23,35"), Art.A(Colors.White, 0.35), 0.8); Obj(a, Art.Poly(3, 14, 47, 55, 47, 51, 61, 18, 61), C(0xF3F0EA)); a.Fill(G("M21,50 L27,50 L26,59 L22,59 Z M33,50 L39,50 L38.6,59 L33.4,59 Z M45,50 L51,50 L49,59 L44.6,59 Z"), a.Glow);
        }
        public override void Busy(Art a)
        {
            a.Turn(a.T * 360, 32, 32, () =>
            {
                Obj(a, Art.Ring(32, 32, 17.5, 18), crust); var ice = Art.Minus(Art.Star(32, 32, 24, 21, 9, 0, 3), Art.Dot(32, 32, 10.4)); a.Line(ice, Art.Dark(pink, 0.35), 1); a.Fill(ice, Art.Grad(12, 12, 52, 52, Art.Light(pink, 0.4), pink)); Color[] c = { Colors.White, a.Main, C(0x5BC8FF), C(0x8CE36B), C(0xA66BE8) };
                for (int i = 0; i < 14; i++) { Point p = Art.On(32, 32, i % 2 == 0 ? 14.6 : 19.4, i * 25.7); a.Turn(i * 67, p.X, p.Y, () => a.Fill(Art.Bar(p.X - 1.7, p.Y, p.X + 1.7, p.Y, 1.9), c[i % 5])); }
            });
        }
        public override void Beam(Art a) { Obj(a, Art.Box(30.4, 36, 3.2, 23, 1.4), C(0xE8C590), Art.Box(25.4, 5, 13.2, 34, 6.4), C(0xFF8A3D)); a.Fill(Art.Both(Art.Box(25.4, 5, 13.2, 34, 6.4), Art.Box(20, 5, 24, 12)), pink); a.Line(G("M29.4,12 L29.4,32 M34.6,12 L34.6,32"), Art.A(Colors.White, 0.6), 1.7); }
        public override void Cross(Art a)
        {
            Obj(a, Shapes.Cross, green); Obj(a, Art.Dot(32, 32, 13), C(0x9BD64A)); a.Fill(Art.Dot(32, 32, 10.6), cream); for (int i = 0; i < 8; i++) a.Turn(i * 45, 32, 32, () => a.Fill(G("M32,29 L35,23.4 Q32,20.6 29,23.4 Z"), C(0xB9E45F))); a.Fill(Art.Dot(32, 32, 1.5), a.Edge);
        }
        public override void No(Art a)
        {
            Obj(a, G("M32,6 C44,4 50,14 56,22 C62,32 56,42 49,47 C44,58 32,60 24,55 C12,56 5,47 8,37 C3,27 10,16 19,15 C22,9 26,7 32,6 Z"), C(0xF2EBDD), Art.Dot(32, 32, 13), a.Main); a.Fill(Art.Dot(28, 28, 3, 2.2), Colors.White); a.Line(G("M10,34 C9,28 12,21 18,19 M50,44 C46,52 38,55 30,54"), C(0x8A5A34), 2.4); Ban(a, C(0xE23B3B));
        }
        public override void Write(Art a) { Obj(a, Art.Plus(Art.Poly(new[] { 0.6, 1, 4, 4, 1 }, 6.4, 57.6, 13, 43, 40, 8, 56, 24, 21, 51)), C(0xFF8A3D), G("M42,10 C40,2 47,2 48,8 C52,2 58,6 55,11 C62,11 61,18 56,20 C52,18 46,16 42,10 Z"), green); a.Line(G("M20,40 L25,43 M30,28 L35,31.6 M36,37 L41,40 M26,47 L28,48.6"), Art.Dark(C(0xFF8A3D), 0.35), 1.7); }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => { var w = Art.Poly(new[] { 1.4, 3, 3 }, 32, 3.4, 45, 20, 19, 20); Obj(a, Art.Box(28, 17, 8, 16), a.Main, Art.Plus(w), green); var m = Art.Poly(1, 32, 3.6, 41.6, 16.4, 22.4, 16.4); a.Fill(m, cream); a.Fill(Art.Poly(1, 32, 4, 40, 14.8, 24, 14.8), a.Glow); foreach (var p in new[] { new Point(29.6, 12.6), new Point(34.4, 12.6), new Point(32, 9) }) a.Fill(Art.Dot(p.X, p.Y, 0.9, 1.4), a.Edge); }); if (turns.Length > 1) Obj(a, Art.Dot(32, 32, 6.6), a.Main); 
        }
        public override void Up(Art a)
        {
            Obj(a, Art.Poly(1.4, 20, 34, 44, 34, 33, 60, 31, 60), crust, Art.Plus(Art.Dot(25, 29, 8), Art.Dot(39, 29, 8), Art.Dot(32, 31, 8)), cream, Art.Dot(32, 20, 9.6), pink, Art.Dot(32, 8.6, 4.6), a.Glow); a.Line(G("M25,39 L36,51 M39,39 L28,51 M31,38 L38,45 M33,38 L26,45"), Art.Dark(crust, 0.35), 1.2); a.Line(G("M26,18 Q27,14 30,13"), Colors.White, 2);
        }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, a.Glow);
            else if (what == "pin") { foreach (var x in new[] { 38, 43.4, 49, 54.4 }) Obj(a, Art.Box(x - 2, 31 + (x % 5), 4.4, 20, 0.8), a.Main); Obj(a, G("M34,43 Q47,50 60,43 L56,62 L38,62 Z"), a.Glow); a.Fill(Art.Star(47, 54.4, 4.4, 2, 5), Colors.White); }
            else { Obj(a, Art.Plus(G("M35,45 C35,31 59,31 59,45 Z")), crust, Art.Box(35, 54, 24, 7.6, 3), crust, Art.Box(33.6, 49.4, 26.8, 5.4, 2.4), C(0x7A3F22), G("M33,46 L61,46 L58,50.4 L54,47.6 L49,51.4 L44,47.6 L39,51 Z"), green); a.Fill(Art.Dot(43, 40, 1.6), a.Edge); a.Fill(Art.Dot(51, 40, 1.6), a.Edge); a.Line(G("M45,43 Q47,44.6 49,43"), a.Edge, 1.3); }
        }
    }

    /// <summary>Carved wood, held by brass nails, with a leaf that grew back.</summary>
    public sealed class Carved : Family
    {
        public Carved()
        {
            Key = "carved"; Group = "craft"; Name = new Words("Carved Wood", "Madeira Entalhada"); Hint = new Words("Real grain, brass nails and a sprout. The gear turns while you wait", "Veios de verdade, pregos de latão e um broto. A engrenagem gira na espera");
            Main = Art.Rgb(0xB87942); Edge = Art.Rgb(0x3A2012); Glow = Art.Rgb(0xF0C35A); Left = "shards"; Right = "splash"; Trail = "dots";
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.7 : 1; a.Shadow(g, 1, 2); a.Line(g, a.Edge, 4.4 * k); a.Fill(g, Art.Grad(8, 4, 52, 60, Art.Light(a.Main, 0.32), a.Main, Art.Dark(a.Main, 0.2)));
            a.Clip(g, () => { for (int i = -2; i < 9; i++) a.Line(Geometry.Parse(string.Format(System.Globalization.CultureInfo.InvariantCulture, "M{0},-4 C{1},18 {2},34 {3},68", i * 8, i * 8 + 7, i * 8 - 4, i * 8 + 8)), Art.A(Art.Dark(a.Main, 0.5), 0.5), i % 2 == 0 ? 1.5 : 0.9); a.Line(Art.Dot(24, 30, 3.4, 5), Art.A(Art.Dark(a.Main, 0.55), 0.7), 1.2); });
            a.Inner(g, Art.Light(a.Main, 0.7), 1.4 * k, 0.8, 0.9 * k, 1 * k); a.Inner(g, Art.Dark(a.Main, 0.65), 1.6 * k, 0.55, -0.9 * k, -1 * k);
        }
        void Nail(Art a, double x, double y) { a.Fill(Art.Dot(x, y, 2.9), a.Edge); a.Fill(Art.Dot(x, y, 2), Art.Radial(x - 0.6, y - 0.6, 2.4, Art.Light(a.Glow, 0.6), a.Glow, Art.Dark(a.Glow, 0.3))); }
        void Sprout(Art a, double x, double y) { a.Shift(x, y, () => { a.Line(Art.G("M0,0 C1,-3 3,-5 5,-6"), a.Edge, 3.4); var l = Art.G("M4,-5 C5,-12 12,-14 16,-12 C15,-6 11,-3 4,-5 Z"); var m = Art.G("M2,-3 C-4,-4 -7,-8 -6,-12 C-1,-12 2,-9 2,-3 Z"); foreach (var g in new[] { l, m }) { a.Line(g, a.Edge, 2.6); a.Fill(g, Art.Rgb(0x6CBF4B)); } a.Line(Art.G("M5,-6 L13,-11"), Art.Rgb(0xC4F09A), 1); }); }
        public override void Arrow(Art a) { Body(a, Shapes.Classic, false); Nail(a, 14, 15.6); Nail(a, 36, 50.6); Sprout(a, 43, 24); }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1.05), false); a.Line(Shapes.HandLines, Art.A(a.Edge, 0.85), 1.6); Nail(a, 28, 53); Nail(a, 42, 53); }
        public override void Busy(Art a)
        {
            Geometry g = Art.Dot(32, 32, 18); for (int i = 0; i < 8; i++) g = Art.Plus(g, Spin(Art.Box(27.4, 6, 9.2, 12, 2), i * 45)); g = Art.Minus(g, Art.Dot(32, 32, 7)); a.Turn(a.T * 90, 32, 32, () => { Body(a, g, false); for (int i = 0; i < 4; i++) { Point p = Art.On(32, 32, 13, i * 90 + 22); Nail(a, p.X, p.Y); } });
        }
        static Geometry Spin(Geometry g, double t) { return Art.Move(g, 0, 0, t); }
        public override double Shaft { get { return 7; } }
        public override void Stretch(Art a, params double[] t) { base.Stretch(a, t); Nail(a, 32, 32); }
        public override void No(Art a) { base.No(a); Nail(a, 32, 32); for (int i = 0; i < 4; i++) { Point p = Art.On(32, 32, 20, i * 90 + 90 * 0.0); Nail(a, p.X, p.Y); } }
        public override void Up(Art a) { base.Up(a); Sprout(a, 34, 40); }
    }

    /// <summary>White marble with gold in its cracks.</summary>
    public sealed class Marble : Family
    {
        public Marble()
        {
            Key = "marble"; Group = "light"; Name = new Words("Marble and Gold", "Mármore e Ouro"); Hint = new Words("Broken once, and mended with gold. The ring shines as it turns", "Quebrou uma vez e foi colado com ouro. O anel brilha ao girar");
            Main = Art.Rgb(0xF4F2EF); Edge = Art.Rgb(0x55504C); Glow = Art.Rgb(0xE3A93A); Left = "shards"; Right = "stars"; Trail = "stardust";
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.7 : 1; a.Shadow(g, 1.1, 2); a.Line(g, a.Edge, 3.8 * k); a.Line(g, a.Glow, 2 * k); a.Fill(g, Art.Grad(8, 4, 50, 60, Colors.White, a.Main, Art.Dark(a.Main, 0.16)));
            a.Clip(g, () =>
            {
                foreach (var s in new[] { "M-2,26 C10,20 20,30 34,22 C44,16 52,20 66,10", "M4,60 C14,46 28,52 40,40 C48,32 56,36 66,30" }) { a.Line(Art.G(s), Art.A(Art.Rgb(0x8C8A92), 0.25), 5); a.Line(Art.G(s), Art.A(Art.Rgb(0x8C8A92), 0.55), 1.1); }
                foreach (var s in new[] { "M0,14 L13,21 L18,33 L30,36 L35,48 L48,56 M18,33 L10,46 M30,36 L41,29 L58,33" }) { a.Line(Art.G(s), Art.Dark(a.Glow, 0.4), 2.7 * k); a.Line(Art.G(s), a.Glow, 1.8 * k); a.Line(Art.G(s), Art.Light(a.Glow, 0.7), 0.6 * k); }
            });
            a.Inner(g, Art.Rgb(0x8C8A92), 2.2 * k, 0.5, -1 * k, -1.2 * k);
        }
        public override void Arrow(Art a) { Body(a, Shapes.Dart, false); }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1.05), false); a.Line(Shapes.HandLines, Art.A(a.Edge, 0.7), 1.4); a.Line(Art.G("M20,17 L28,17 M20,20.4 L28,20.4"), a.Glow, 2); }
        public override void Busy(Art a) { var g = Art.Ring(32, 32, 19, 9); Body(a, g, false); a.Turn(a.T * 360, 32, 32, () => { for (int i = 0; i < 9; i++) a.Line(Art.Arc(32, 32, 19, -i * 11, 9), Art.A(i == 0 ? Colors.White : a.Glow, 1 - i * 0.1), 5.4); var s = Art.Star(32, 13, 8, 2, 4); a.Halo(Art.Dot(32, 13, 2), a.Glow, 6, 0.9); a.Fill(s, Colors.White); }); }
        public override Geometry Head { get { return Shapes.HeadSharp; } }
    }

    /// <summary>A holographic sticker, with a corner coming off.</summary>
    public sealed class Sticker : Family
    {
        public Sticker()
        {
            Key = "sticker"; Group = "light"; Name = new Words("Holo Sticker", "Adesivo Holográfico"); Hint = new Words("Every color slides over it, and one corner is coming off", "Todas as cores deslizam por cima, e uma ponta está descolando");
            Main = Art.Rgb(0xB9A6FF); Edge = Art.Rgb(0xFFFFFF); Glow = Art.Rgb(0x7CF5E4); Left = "stars"; Right = "confetti"; Trail = "stardust"; Lively = true; BusyFrames = 24;
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.66 : 1; a.Shadow(g, 1.3, 7 * k); a.Line(g, Art.Rgb(0x4A4668), 8 * k); a.Line(g, a.Edge, 6.4 * k);
            Color[] c = { Art.Mix(a.Main, Art.Rgb(0xFF9AD5), 0.75), a.Main, Art.Rgb(0x8CC6FF), a.Glow, Art.Rgb(0xFFF2A0), Art.Rgb(0xFFB08A) }; double t = (a.P >= 0 ? a.P * 1.4 : a.T) * 80;
            var b = new LinearGradientBrush { MappingMode = BrushMappingMode.Absolute, StartPoint = new Point(-t, -t * 0.4), EndPoint = new Point(56.5 - t, 56.5 * 0.4 - t * 0.4 + 34), SpreadMethod = GradientSpreadMethod.Repeat }; for (int i = 0; i <= 6; i++) b.GradientStops.Add(new GradientStop(c[i % 6], i / 6.0)); a.Fill(g, b);
            a.Clip(g, () => { for (int i = 0; i < 6; i++) for (int j = 0; j < 6; j++) if ((i * 7 + j * 3 + (int)(a.T * 8)) % 4 == 0) a.Fill(Art.Star(6 + i * 11 + j % 2 * 5, 6 + j * 11, 2.6, 0.7, 4), Art.A(Colors.White, 0.85)); a.Fill(Art.G("M-10,50 L50,-10 L58,-2 L-2,58 Z"), Art.A(Colors.White, 0.22)); });
            a.Line(g, Art.A(Art.Rgb(0x3A3560), 0.55), 1.3 * k);
        }
        public override void Arrow(Art a) { Body(a, Shapes.Classic, false); var f = Art.G("M52,33 L42,30.6 C42,35 40,37 37.6,38.4 Z"); a.Shift(-1.4, 1.2, () => a.Fill(f, Art.A(Colors.Black, 0.3))); a.Line(f, Art.Rgb(0x4A4668), 1.2); a.Fill(f, Art.Grad(41, 30, 48, 38, Colors.White, Art.Rgb(0xC5CBDD))); }
        public override void Hand(Art a) { a.Shift(1.4, 3.4, () => a.Scale(0.94, 0.94, 24, 5, () => { Body(a, Shapes.Hand(1.02), false); a.Line(Shapes.HandLines, Art.Rgb(0x4A4668), 1.6); })); }
        public override void Busy(Art a) { a.Turn(a.T * 72, 32, 32, () => Body(a, Art.Star(32, 32, 24, 12.4, 5, 0, 2.6), false)); a.Fill(Art.Dot(26, 31, 2, 2.8), Art.Rgb(0x3A3560)); a.Fill(Art.Dot(38, 31, 2, 2.8), Art.Rgb(0x3A3560)); a.Line(Art.G("M28.6,37 Q32,40.4 35.4,37"), Art.Rgb(0x3A3560), 1.8); }
    }

    /// <summary>Jelly: it wobbles, with bubbles caught inside.</summary>
    public sealed class Jelly : Family
    {
        public Jelly()
        {
            Key = "jelly"; Group = "light"; Name = new Words("Jelly", "Gelatina"); Hint = new Words("Soft and see-through, with bubbles inside. It wobbles a lot when you click", "Macia e transparente, com bolhas por dentro. Balança bastante no clique");
            Main = Art.Rgb(0xFF4F8B); Edge = Art.Rgb(0xA3134F); Glow = Art.Rgb(0xFFD0E2); Left = "splash"; Right = "bubbles"; Trail = "bubbles"; Lively = true; BusyFrames = 30;
        }
        static Geometry Fat(Geometry g, double w) { return Art.Plus(g, g.GetWidenedPathGeometry(Art.Round(Colors.Black, w), 0.05, ToleranceType.Absolute)); }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.7 : 1; a.Shadow(g, 0.9, 2); a.Line(g, Art.A(a.Edge, 0.95), 3.8 * k); a.Fill(g, Art.Grad(8, 4, 48, 60, Art.A(Art.Light(a.Main, 0.35), 0.86), Art.A(a.Main, 0.84), Art.A(Art.Dark(a.Main, 0.16), 0.92)));
            a.Clip(g, () => { foreach (var b in new[] { new[] { 16, 38, 2.6 }, new[] { 24, 27, 1.8 }, new[] { 34, 42, 3.2 }, new[] { 42, 30, 2.0 }, new[] { 30, 54, 2.2 }, new[] { 14, 20, 1.6 }, new[] { 46, 48, 2.4 } }) { double y = b[1] - a.T * 6 * (b[2] - 1); a.Fill(Art.Dot(b[0], y, b[2]), Art.A(a.Glow, 0.4)); a.Line(Art.Dot(b[0], y, b[2]), Art.A(Colors.White, 0.7), 0.8); } });
            a.Inner(g, Art.Dark(a.Main, 0.35), 3.4 * k, 0.5, -1.4 * k, -1.8 * k); a.Inner(g, Colors.White, 1.9 * k, 0.95, 1.5 * k, 1.8 * k);
        }
        static readonly Geometry soft = Art.Poly(new[] { 3.4, 8, 7, 8 }, 4.6, 3, 56, 30, 30, 38, 11, 60);
        public override void Arrow(Art a) { double w = 0.02 * Math.Sin(a.T * 6.283); a.Scale(1 + w, 1 - w, 6, 5, () => Body(a, soft, false)); a.Fill(Art.Dot(17, 14, 5, 2.4), Art.A(Colors.White, 0)); }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1.18), false); a.Line(Shapes.HandLines, Art.A(a.Edge, 0.6), 1.5); }
        public override void Busy(Art a)
        {
            for (int i = 0; i < 3; i++) { double t = a.T * 6.283 - i * 0.9, h = Math.Max(0, Math.Sin(t)) * 20, s = h < 2 ? 0.2 : -0.08; int n = i; a.Shift(13 + n * 19, 46 - h, () => a.Scale(1 + s, 1 - s, 0, 8, () => { var d = Art.Dot(0, 0, 8.2); Body(a, d, true); })); }
        }
        public override double Shaft { get { return 9; } }
        public override void React(Art a, Role r, Point tip, Action paint) { double k = a.P < 0 ? 0 : Math.Sin(a.P * Math.PI * 5) * Math.Exp(-2.6 * a.P) * 0.24; a.Scale(1 - k, 1 + k, tip.X, tip.Y, paint); }
    }

    /// <summary>Black, with an edge that goes through every color, as a gamer's keyboard does.</summary>
    public sealed class Spectrum : Family
    {
        public Spectrum()
        {
            Key = "spectrum"; Group = "tech"; Name = new Words("RGB Setup", "Setup RGB"); Hint = new Words("Matte black, with a light that goes around the edge through every color", "Preto fosco, com a luz correndo pela borda por todas as cores");
            Main = Art.Rgb(0x15171F); Edge = Art.Rgb(0x05060A); Glow = Art.Rgb(0x35E0FF); Left = "burst"; Right = "ring"; Trail = "ribbon"; Lively = true; BusyFrames = 30;
        }
        static Color Hue(double h) { h = (h % 1 + 1) % 1 * 6; double x = 1 - Math.Abs(h % 2 - 1); double r = h < 1 || h >= 5 ? 1 : h < 2 || h >= 4 ? x : 0, g = h < 1 ? x : h < 3 ? 1 : h < 4 ? x : 0, b = h < 2 ? 0 : h < 3 ? x : h < 5 ? 1 : x; return Color.FromRgb((byte)(70 + 185 * r), (byte)(70 + 185 * g), (byte)(70 + 185 * b)); }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.7 : 1, t = a.P >= 0 ? a.P * 2 : a.T; Color[] c = Enumerable.Range(0, 7).Select(i => Hue(i / 6.0 - t)).ToArray(); var b = Art.Grad(6, 4, 54, 60, c);
            a.Shadow(g, 0.9, 3); for (int i = 4; i >= 1; i--) a.Fade(0.13, () => a.Line(g, b, 3 + i * 2.2 * k)); a.Line(g, a.Edge, 5.4 * k); a.Line(g, b, 3.4 * k); a.Fill(g, Art.Grad(8, 4, 46, 58, Art.Light(a.Main, 0.22), a.Main, a.Edge));
            a.Inner(g, Colors.White, 0.9 * k, 0.4, 0.8 * k, 0.9 * k);
        }
        public override void Arrow(Art a) { Body(a, Shapes.Dart, false); double t = a.T; a.Line(Art.G("M15,16 L25,34 M15,16 L36,29"), Hue(0.2 - t), 1.5); }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1), false); a.Line(Shapes.HandLines, Hue(0.5 - a.T), 1.4); }
        public override void Busy(Art a) { a.Fill(Art.Dot(32, 32, 25), a.Edge); for (int i = 0; i < 36; i++) { double on = i / 35.0; a.Line(Art.Arc(32, 32, 20, a.T * 360 + i * 9, 9.6), Art.A(Hue(i / 36.0 - a.T), 0.1 + 0.9 * on), 6); } Point p = Art.On(32, 32, 20, a.T * 360 + 330); a.Halo(Art.Dot(p.X, p.Y, 3), Hue(0.95 - a.T), 7, 1); a.Fill(Art.Dot(p.X, p.Y, 3), Colors.White); }
        public override Geometry Head { get { return Shapes.HeadSharp; } }
    }

    /// <summary>A beach at the end of the afternoon: palms, a surfboard, the sun going down.</summary>
    public sealed class Seaside : Cast
    {
        public Seaside()
        {
            Key = "seaside"; Group = "theme"; Name = new Words("Tropical Coast", "Costa Tropical"); Hint = new Words("Palms against the light, a surfboard, a parasol and the sun setting", "Palmeiras na contraluz, prancha, guarda-sol e o sol se pondo");
            Main = C(0xFF8E4F); Edge = C(0x173A4A); Glow = C(0xFFE07A); Left = "splash"; Right = "burst"; Trail = "bubbles"; BusyFrames = 36;
        }
        static readonly Color teal = Art.Rgb(0x17A2A8), deep = Art.Rgb(0x0F5C73), coral = Art.Rgb(0xFF5E6C);
        Brush Sky(Art a) { return Art.Grad(16, 4, 26, 62, a.Glow, a.Main, coral, deep); }
        void Palm(Art a, double x, double y, double s, Color c)
        {
            a.Shift(x, y, () => a.Scale(s, s, 0, 0, () => { a.Line(G("M0,0 C2,-10 2,-18 5,-25"), c, 2.8); foreach (var l in new[] { "M5,-25 C0,-32 -7,-31 -11,-25 C-6,-28 -1,-27 5,-25 Z", "M5,-25 C9,-33 16,-33 21,-27 C15,-29 10,-27 5,-25 Z", "M5,-25 C-1,-25 -7,-21 -8,-14 C-4,-20 0,-22 5,-25 Z", "M5,-25 C11,-26 17,-21 18,-14 C13,-20 10,-22 5,-25 Z", "M5,-25 C5,-31 7,-36 12,-38 C10,-33 8,-29 5,-25 Z" }) a.Fill(G(l), c); }));
        }
        void Scene(Art a, Geometry g, double x, double y, double s) { a.Shadow(g, 1, 3); a.Line(g, a.Edge, 6); a.Line(g, Colors.White, 3.2); a.Fill(g, Sky(a)); a.Clip(g, () => { a.Fill(Art.Dot(x - 8, y - 12, 7), Art.A(Colors.White, 0.75)); a.Fill(Art.Box(0, y - 4, 64, 40), Art.A(deep, 0.75)); a.Line(Geometry.Parse("M4," + (y + 1) + " L" + 30 + "," + (y + 1)), Art.A(a.Glow, 0.7), 1.2); Palm(a, x, y + 6, s, C(0x12303E)); }); }
        public override void Arrow(Art a) { Scene(a, Art.Poly(new[] { 2.0, 5, 4, 5 }, 6, 5, 55, 30, 32, 39, 16, 59), 23, 43, 0.95); }
        public override void Hand(Art a) { Scene(a, Shapes.Hand(1.1), 36, 52, 0.62); a.Line(Shapes.HandLines, Art.A(C(0x12303E), 0.8), 1.4); }
        public override void Busy(Art a)
        {
            double t = 0.5 - 0.5 * Math.Cos(a.T * Math.PI * 2), y = 21 + 22 * t; var d = Art.Dot(32, 32, 25); a.Shadow(d, 1, 3); a.Line(d, a.Edge, 5.6); a.Line(d, Colors.White, 2.8); a.Fill(d, Art.Grad(32, 6, 32, 44, Art.Mix(C(0x6ED3F0), C(0x3B2D6E), t), Art.Mix(C(0xD8F6FF), a.Main, t)));
            a.Clip(d, () => { a.Halo(Art.Dot(32, y, 8), a.Glow, 8, 0.8); a.Fill(Art.Dot(32, y, 8.4), Art.Mix(Colors.White, a.Glow, 0.4 + 0.6 * t)); a.Fill(Art.Box(0, 40, 64, 30), Art.Mix(teal, deep, t)); for (int i = 0; i < 4; i++) a.Line(Geometry.Parse(string.Format(System.Globalization.CultureInfo.InvariantCulture, "M{0:0.#},{1} L{2:0.#},{1}", 26 - i * 1.5 + 2 * Wave(a.T + i * 0.2), 43 + i * 3.4, 38 + i * 1.5 + 2 * Wave(a.T + i * 0.2))), Art.A(a.Glow, 0.85 - i * 0.15), 1.5); Palm(a, 46, 54, 0.95, C(0x12303E)); });
        }
        public override void Beam(Art a) { Obj(a, G("M32,4 C40,12 40,48 36,59 Q32,61 28,59 C24,48 24,12 32,4 Z"), teal); a.Line(G("M32,8 L32,57"), Colors.White, 1.7); a.Line(G("M26.6,40 L37.4,34 M26.6,45 L37.4,39"), a.Glow, 2.4); }
        public override void Cross(Art a)
        {
            Obj(a, Shapes.Cross, coral, Art.Ring(32, 32, 16, 7), Colors.White); for (int i = 0; i < 4; i++) a.Line(Art.Arc(32, 32, 16, i * 90 + 27, 36), coral, 5.6); a.Fill(Art.Dot(32, 32, 2.2), a.Edge); a.Fill(Art.Dot(32, 32, 1.3), a.Glow);
        }
        public override void No(Art a)
        {
            var c = coral; foreach (int i in new[] { -1, 1 }) { int s = i; a.Scale(s, 1, 32, 32, () => { foreach (var l in new[] { "M46,42 L57,40 L60,46", "M46,47 L56,49 L58,55", "M43,51 L50,56 L50,60" }) { a.Line(G(l), a.Edge, 5.4); a.Line(G(l), c, 2.8); } a.Line(G("M46,34 L52,27"), a.Edge, 6.6); a.Line(G("M46,34 L52,27"), c, 3.8); Obj(a, G("M50,29 C42,22 45,8 55,6 L53,15 L61,12 C63,22 58,30 50,29 Z"), c); }); }
            Obj(a, Art.Dot(32, 42, 18, 12.6), c); a.Line(G("M26,31 L26,24 M38,31 L38,24"), a.Edge, 3.4); Eyes(a, 32, 23, 6, 4, Colors.White, a.Edge); var x = Art.Plus(Art.Bar(27, 38, 37, 47, 4.6), Art.Bar(37, 38, 27, 47, 4.6)); a.Fill(x, Colors.White);
        }
        public override void Write(Art a) { Obj(a, Art.Bar(23, 41, 50, 14, 6), teal, G("M6.4,57.6 C8,48 14,39 20,37 L27,44 C25,50 16,56 6.4,57.6 Z"), a.Glow, Art.Dot(51.6, 12.4, 5), coral); a.Line(G("M33,25 L39,31 M39,19 L45,25"), Colors.White, 2.4); }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => { Obj(a, Art.Box(29, 18, 6, 15), C(0xF3E3C0), G("M32,3.4 C39,9 44,14 45,20 Q38,18 32,20 Q26,18 19,20 C20,14 25,9 32,3.4 Z"), teal); a.Line(G("M32,7 L32,19 M32,8 C36,12 38,15 38.6,18 M32,8 C28,12 26,15 25.4,18"), Art.Light(teal, 0.6), 1.1); }); Obj(a, Art.Dot(32, 32, 5), a.Glow);
        }
        public override void Up(Art a) { Obj(a, Art.Box(30.4, 9, 3.2, 50, 1.4), C(0xF3E3C0), G("M32,5 C46,6 58,16 60,30 Q55,26 50.6,30 Q46,26 41.4,30 Q36.6,26 32,30 Q27.4,26 22.6,30 Q18,26 13.4,30 Q9,26 4,30 C6,16 18,6 32,5 Z"), coral); a.Fill(G("M32,6 C36,12 40,20 41,29 Q36.6,26 32,29.6 Q27.4,26 23,29 C24,20 28,12 32,6 Z"), Colors.White); a.Fill(G("M32,6 C42,10 50,18 51,29 Q55,26 59,29 C56,16 46,8 32,6 Z"), Colors.White); a.Fill(G("M32,6 C22,10 14,18 13,29 Q9,26 5,29 C8,16 18,8 32,6 Z"), Colors.White); }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, a.Glow);
            else if (what == "pin") { Obj(a, Art.Dot(47, 50, 12, 11.6), C(0x8B5532)); a.Fill(Art.Dot(47, 46.4, 9.4, 5.6), C(0xFFF6E6)); a.Line(G("M50,45 L57,31"), a.Edge, 4); a.Line(G("M50,45 L57,31"), coral, 2.2); }
            else { Obj(a, Art.Dot(47, 48, 11, 12), C(0xE3A672)); var g = Art.Plus(Art.Box(37, 44, 9, 7, 2.6), Art.Box(48, 44, 9, 7, 2.6), Art.Box(44, 44.6, 6, 2.4)); a.Line(g, a.Edge, 1.6); a.Fill(g, C(0x22304A)); a.Line(G("M39,46.4 L42,46.4 M50,46.4 L53,46.4"), a.Glow, 1.3); a.Line(G("M42.6,55 Q47,58.6 51.4,55"), a.Edge, 1.6); Obj(a, G("M34,41 C36,31 58,31 60,41 Q47,36.6 34,41 Z"), a.Glow); }
        }
    }
}
