using System;
using System.Windows;
using System.Windows.Media;

namespace Vitra.Pointers
{
    /// <summary>A team of heroes of our own: a comet, a stone giant, a crystal, a ribbon, a lookout…</summary>
    public sealed class Heroes : Cast
    {
        public Heroes()
        {
            Key = "heroes"; Name = new Words("Aurora Squad", "Esquadrão Aurora");
            Hint = new Words("Eight heroes, one for each state. The click lands like a comic book punch", "Oito heróis, um em cada estado. O clique acerta como soco de quadrinhos");
            Main = C(0x6B4DFF); Edge = C(0x1A1238); Glow = C(0xFFC531); Left = "pow"; Right = "shock"; Trail = "stardust"; Lively = true;
        }
        void Mask(Art a, double x, double y, double s, Color c)
        {
            a.Shift(x, y, () => a.Scale(s, s, 0, 0, () => { var m = G("M-13,-4 C-8,-7 -3,-5 0,-3 C3,-5 8,-7 13,-4 C13,3 8,7 3,4 C1,2.4 -1,2.4 -3,4 C-8,7 -13,3 -13,-4 Z"); a.Line(m, a.Edge, 2); a.Fill(m, c); a.Fill(Art.Dot(-6, 0, 3, 2.1), Colors.White); a.Fill(Art.Dot(6, 0, 3, 2.1), Colors.White); }));
        }
        public override void Arrow(Art a) // Comet
        {
            double w = Wave(a.T) * 2.4;
            Tip(a, 1, () =>
            {
                var cape = Art.Poly(3, -9, 26, 9, 26, 15 + w, 56, 5 + w, 51, 0, 58, -6 + w, 51, -15 + w, 55);
                Obj(a, cape, C(0x19C5C0), Art.Poly(new[] { 1.2, 4, 5, 4 }, 0, 0, 14.5, 35, 0, 29, -14.5, 35), a.Main);
                a.Line(G("M0,31 L0,51"), Art.A(a.Edge, 0.4), 1.4);
                a.Halo(Art.Dot(0, 21, 3), a.Glow, 4, 0.5 + a.Flash); var s = Art.Star(0, 21.5, 6.6, 2.9, 5, 0, 0.4); a.Line(s, a.Edge, 1.8); a.Fill(s, a.Glow);
            });
        }
        public override void Hand(Art a) // Granite
        {
            Fist(a, 1.16, C(0x8B95A7)); double f = 0.7 + a.Flash;
            var crack = G("M22,14 L26,20 L23,26 L27,33 L36,40 L33,47 M36,40 L45,43 L43,52"); a.Halo(crack, C(0xFF7A2E), 2.6, f); a.Line(crack, C(0xFF9A3D), 1.9); a.Line(crack, C(0xFFE3A0), 0.8);
        }
        public override void Busy(Art a) // Prism
        {
            a.Halo(Art.Dot(32, 32, 12), C(0xFF5FC4), 14, 0.5 + 0.2 * Wave(a.T));
            a.Turn(a.T * 60, 32, 32, () => { var hex = Art.Minus(Art.Star(32, 32, 27, 23.4, 6, 0, 1), Art.Star(32, 32, 18, 15.6, 6)); Obj(a, hex, C(0xFF5FC4)); for (int i = 0; i < 6; i++) { Point p = Art.On(32, 32, 22, i * 60); a.Fill(Art.Dot(p.X, p.Y, 1.8), Colors.White); } });
            a.Turn(-a.T * 120, 32, 32, () => { Obj(a, Art.Star(32, 32, 13, 11.2, 3, 0, 1), C(0x5FE3FF)); a.Fill(Art.Poly(0, 32, 32, 32, 20, 42, 37), Art.A(Colors.White, 0.5)); });
        }
        public override void Beam(Art a) // Ribbon
        {
            Obj(a, Shapes.Beam, C(0x2FCB7B)); Mask(a, 32, 32, 0.95, C(0xFFC531));
        }
        public override void Cross(Art a) // Lookout
        {
            Obj(a, Shapes.Cross, C(0xFF4D6D)); a.Line(Art.Dot(32, 32, 10), a.Edge, 4); a.Line(Art.Dot(32, 32, 10), C(0x5FE3FF), 1.9); a.Fill(Art.Dot(32, 32, 2.2), a.Edge); a.Fill(Art.Dot(32, 32, 1.3), Colors.White);
        }
        public override void No(Art a) // Rampart
        {
            var hex = Art.Star(32, 32, 27, 23.4, 6, 30, 2); Obj(a, hex, C(0xE5364F)); a.Line(Art.Star(32, 32, 21, 18.2, 6, 30), Art.Light(C(0xE5364F), 0.55), 1.6);
            var x = Art.Plus(Art.Bar(23, 23, 41, 41, 7), Art.Bar(41, 23, 23, 41, 7)); a.Line(x, a.Edge, 3); a.Fill(x, Colors.White);
        }
        public override void Write(Art a) // Ink
        {
            Obj(a, Shapes.Pencil, C(0x2B3352), Shapes.PencilTip, C(0x5FE3FF)); var d = G("M39,17 C43,23 46,25 45,29 C44,33 36,33 35,29 C34,25 38,22 39,17 Z"); a.Line(d, a.Edge, 1.6); a.Fill(d, C(0x5FE3FF)); a.Fill(Art.Dot(38, 28, 1.3), Colors.White);
        }
        public override void Stretch(Art a, params double[] turns) // Polarity
        {
            var one = Art.Plus(Head, Art.Bar(32, 17, 32, 30, 8)); bool blue = false;
            foreach (var t in turns) foreach (var side in new[] { 0, 180 }) { var c = blue ? C(0x2F8CFF) : C(0xFF4358); blue = !blue; a.Turn(t + side, 32, 32, () => { Obj(a, one, c); a.Fill(Art.Box(28.6, 22, 6.8, 4, 0.5), Colors.White); }); }
            Obj(a, Art.Dot(32, 32, 5.6), a.Glow);
        }
        public override void Up(Art a) // Jet
        {
            Obj(a, G("M22,27 L42,27 L52,57 Q42,51 32,58 Q22,51 12,57 Z"), C(0xFF4D6D), Art.Bar(37, 12, 37, 32, 7), a.Main, Art.Dot(36, 9.6, 5.4), C(0xFFD3A8), Art.Dot(25, 21, 7.4), C(0xFFD3A8), Art.Box(23, 28, 17, 15, 5), a.Main);
            Mask(a, 25, 21, 0.56, a.Glow); var s = Art.Star(31.5, 35.5, 5, 2.2, 5); a.Fill(s, a.Glow);
        }
        public override Point Aim(Role r) { return r == Role.UpArrow ? new Point(36, 4) : base.Aim(r); }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, a.Glow);
            else if (what == "pin") { Obj(a, Shapes.Pin, C(0xFF4D6D)); }
            else { Obj(a, Art.Dot(47, 47, 12.5), C(0xFFD3A8)); a.Clip(Art.Dot(47, 47, 12.5), () => a.Fill(Art.Box(33, 33, 28, 9), C(0x2B3352))); Mask(a, 47, 47.5, 0.86, C(0xFF4D6D)); a.Line(G("M43.6,54 Q47,56.6 50.4,54"), a.Edge, 1.5); }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Turn(r == Role.Arrow ? a.Hit * 6 : 0, tip.X, tip.Y, () => base.React(a, r, tip, paint)); }
    }

    /// <summary>The frontier: a revolver, a cylinder that turns, a wanted poster.</summary>
    public sealed class Frontier : Cast
    {
        public Frontier()
        {
            Key = "frontier"; Name = new Words("Dust Frontier", "Fronteira do Pó");
            Hint = new Words("The revolver fires and kicks, and the cylinder turns while you wait", "O revólver dispara e dá coice, e o tambor gira enquanto você espera");
            Main = C(0x94A0B2); Edge = C(0x24160F); Glow = C(0xE9B44C); Left = "shot"; Right = "coin"; Trail = "mist";
        }
        static readonly Color wood = Art.Rgb(0x9A552A), hide = Art.Rgb(0xB9793F);
        public override void Arrow(Art a)
        {
            Tip(a, 1, () =>
            {
                var ring = Art.Ring(11, 38, 5, 2.4);
                Obj(a, ring, Art.Dark(a.Main, 0.2), Art.Poly(new[] { 2.0, 3, 5, 5, 3 }, -7, 35, 6, 34, 11, 44, 15, 58, 4, 61, -3, 46), wood, Art.Box(-4, 0.6, 7.4, 23, 1), a.Main, Art.Box(-7, 20, 14, 17, 2.5), Art.Dark(a.Main, 0.12), Art.Poly(1, -7, 33, -12, 38, -10, 41, -5, 39), Art.Dark(a.Main, 0.3));
                a.Line(G("M0,3 L0,18"), Art.A(Colors.White, 0.5), 1.2); a.Line(G("M-3.4,23 L-3.4,34 M0.4,23 L0.4,34 M4.2,23 L4.2,34"), Art.A(a.Edge, 0.75), 1.6);
                a.Line(G("M3,45 L10,43 M5.4,51 L12,49"), Art.Dark(wood, 0.4), 1.2); a.Fill(Art.Dot(4, 40, 1.7), a.Glow);
            });
            double f = Now(a, 0.4); if (f > 0) { a.Halo(Art.Dot(7, 6, 2), C(0xFFB03A), 9 * f, 1.5); a.Fill(Art.Star(8, 7, 8.5 * f, 3.4 * f, 6, 20), C(0xFFE28A)); a.Fill(Art.Dot(8, 7, 3 * f), Colors.White); }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { double k = Math.Max(0, a.Hit); if (r == Role.Arrow) a.Turn(-k * 11, 44, 50, () => a.Shift(k * 2, k * 2.4, paint)); else base.React(a, r, tip, paint); }
        public override void Hand(Art a)
        {
            Fist(a, 1.06, hide); Cuff(a, Art.Dark(hide, 0.3), a.Glow);
            a.Line(G("M20.8,12 L20.8,30 M27.2,12 L27.2,26"), Art.Light(hide, 0.55), 0.9); var s = Art.Star(36, 47, 5.4, 2.4, 5); a.Line(s, a.Edge, 1.8); a.Fill(s, a.Glow);
        }
        public override void Busy(Art a)
        {
            double n = a.T * 6, step = Math.Floor(n), f = n - step, turn = (step + (f < 0.55 ? 0 : (f - 0.55) / 0.45)) * 60;
            Obj(a, Art.Dot(32, 32, 26), Art.Dark(a.Main, 0.08));
            a.Turn(turn, 32, 32, () =>
            {
                for (int i = 0; i < 6; i++) { Point p = Art.On(32, 32, 15.6, i * 60), q = Art.On(32, 32, 25.6, i * 60 + 30); a.Fill(Art.Dot(q.X, q.Y, 3.2), Art.Dark(a.Main, 0.45)); a.Fill(Art.Dot(p.X, p.Y, 6.4), a.Edge); a.Fill(Art.Dot(p.X, p.Y, 5), Art.Radial(p.X - 1, p.Y - 1, 6, Art.Light(a.Glow, 0.55), a.Glow, Art.Dark(a.Glow, 0.35))); a.Fill(Art.Dot(p.X, p.Y, 1.9), i == 0 ? C(0xC9402F) : Art.Dark(a.Glow, 0.4)); }
            });
            a.Fill(Art.Dot(32, 32, 5), a.Edge); a.Fill(Art.Dot(32, 32, 3.4), Art.Light(a.Main, 0.4));
        }
        public override void Beam(Art a)
        {
            Obj(a, Art.Box(27.4, 17, 9.2, 40, 2.4), C(0xD8412F)); a.Fill(Art.Box(27.4, 24, 9.2, 3.4), C(0xF4E3C0)); a.Fill(Art.Box(27.4, 47, 9.2, 3.4), C(0xF4E3C0));
            var w = G("M32,17 C32,11 38,13 38,7"); a.Line(w, a.Edge, 4); a.Line(w, C(0xD9C49A), 1.8); Glint(a, 38, 6.4, 5, C(0xFFB03A));
        }
        public override void Cross(Art a)
        {
            for (int i = 0; i < 4; i++) a.Turn(i * 90, 32, 32, () => { Obj(a, Art.Box(28.6, 3.4, 6.8, 11, 1.2), a.Glow, Art.Poly(new[] { 1.0, 1, 3, 3 }, 28.6, 14, 35.4, 14, 34, 23, 30, 23), C(0xB4572C)); });
            a.Fill(Art.Dot(32, 32, 2.8), a.Edge); a.Fill(Art.Dot(32, 32, 1.6), C(0xFF5A3C));
        }
        public override void No(Art a)
        {
            a.Turn(-5, 32, 32, () =>
            {
                Obj(a, G("M12,7 L30,8.6 L52,6.6 L50.6,30 L52.4,57 L33,55.6 L12.6,57.6 L13.8,33 Z"), C(0xE8CF9C)); a.Fill(Art.Box(19, 13, 26, 4.4, 1), a.Edge); a.Fill(Art.Dot(32, 30, 7), Art.Dark(C(0xE8CF9C), 0.45)); a.Fill(Art.Plus(Art.Box(22, 23, 20, 3, 1.5), Art.Box(27, 17.6, 10, 7, 2)), a.Edge); a.Line(G("M20,45 L44,45 M24,50 L40,50"), Art.Dark(C(0xE8CF9C), 0.5), 2);
                var x = Art.Plus(Art.Bar(18, 20, 46, 50, 6), Art.Bar(46, 20, 18, 50, 6)); a.Line(x, a.Edge, 2.6); a.Fill(x, C(0xD8412F));
            });
        }
        public override void Write(Art a) { Quill(a, C(0xD9A566), C(0x3B2A20)); }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => { Obj(a, Art.Box(29.6, 16, 4.8, 17), wood, G("M32,3.4 L41.4,18 L35,16.6 L35,20 L29,20 L29,16.6 L22.6,18 Z"), C(0xA9B4BF)); a.Line(G("M29,20.4 L35,22.6 M29,23.4 L35,25.6"), C(0xE8CF9C), 1.8); });
            Obj(a, Art.Dot(32, 32, 4.4), a.Glow);
        }
        public override void Up(Art a)
        {
            var c = C(0x4E9A4B); Obj(a, Art.Plus(Art.Bar(32, 13, 32, 56, 13), Art.Bar(17, 27, 17, 36, 7.6), Art.Bar(17, 38, 30, 41, 7.6), Art.Bar(47, 21, 47, 31, 7.6), Art.Bar(47, 33, 34, 37, 7.6)), c, Art.Dot(32, 7.6, 4), C(0xFF6FA0));
            a.Line(G("M29.6,17 L29.6,53 M34.6,17 L34.6,53"), Art.Dark(c, 0.35), 1.2); a.Line(G("M25,24 L27,25 M38,28 L40,27 M25,46 L27,47 M38,48 L40,47"), Colors.White, 1.2);
        }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, a.Glow);
            else if (what == "pin") { var h = Art.Minus(G("M34,40 C34,30 60,30 60,40 C60,50 56,56 55,61 L48,60 C50,54 53,48 53,41 C53,37 41,37 41,41 C41,48 44,54 46,60 L39,61 C38,56 34,50 34,40 Z"), Art.Dot(-9, -9, 1)); Obj(a, h, a.Main); foreach (var p in new[] { new Point(37.4, 42), new Point(39.6, 51), new Point(56.6, 42), new Point(54.4, 51) }) a.Fill(Art.Dot(p.X, p.Y, 1.2), a.Edge); }
            else { Obj(a, Art.Dot(47, 49, 9.6, 10.6), C(0xF0BE93), G("M37.6,51 L56.4,51 L47,63 Z"), C(0xD8412F), G("M31,43 Q47,49 63,43 Q58,38.6 56,38 L54,29 Q47,32.6 40,29 L38,38 Q36,38.6 31,43 Z"), wood); a.Line(G("M38.6,37.4 Q47,41 55.4,37.4"), a.Glow, 2); a.Fill(Art.Dot(43.4, 47.8, 1.3), a.Edge); a.Fill(Art.Dot(50.6, 47.8, 1.3), a.Edge); }
        }
    }

    /// <summary>A tournament of fighters: a jade dagger, a wrapped fist, a demon mask, a flying star.</summary>
    public sealed class Duel : Cast
    {
        public Duel()
        {
            Key = "duel"; Name = new Words("Shadow Tournament", "Torneio das Sombras");
            Hint = new Words("Each state is another fighter's weapon. The click cuts the air", "Cada estado é a arma de um lutador. O clique corta o ar");
            Main = C(0x2FBF9A); Edge = C(0x15101E); Glow = C(0xE8B23F); Left = "slash"; Right = "fire"; Trail = "mist";
        }
        static readonly Color red = Art.Rgb(0xD63040), steel = Art.Rgb(0xC4CEDB);
        public override void Arrow(Art a)
        {
            Tip(a, 1, () =>
            {
                Obj(a, G("M-3,50 C-10,54 -8,60 -13,62 L-6,63 C-2,61 0,56 1,52 Z"), red, Art.Box(-3.4, 39, 6.8, 15, 2), C(0x3A2A44), Art.Dot(0, 55.4, 4), a.Glow, G("M0,0 C9,10 11,24 5,38 L-6,38 C-4,28 -3,14 0,0 Z"), a.Main, G("M-12,35 Q0,41 12,33 L13,38 Q0,46 -12,40 Z"), a.Glow);
                a.Line(G("M1.4,8 C5,16 5,26 1.6,35"), Art.Light(a.Main, 0.75), 1.6); a.Line(G("M-3,43.6 L3,46 M-3,48 L3,50.4"), red, 1.8);
            });
        }
        public override void Hand(Art a)
        {
            Fist(a, 1.12, C(0xE0AE84)); var g = Shapes.Hand(1.12);
            a.Clip(g, () => { foreach (var y in new[] { 34, 40, 46, 52, 58 }) { a.Line(Geometry.Parse("M12," + (y + 3) + " L56," + (y - 3)), a.Edge, 5.8); a.Line(Geometry.Parse("M12," + (y + 3) + " L56," + (y - 3)), C(0xEFE6D6), 4.4); } a.Line(G("M18,24 L30,21"), C(0xEFE6D6), 4); });
            Obj(a, Art.Poly(2, 18, 54, 51, 54, 51, 61, 18, 61), red); if (a.P >= 0) a.Halo(Art.Dot(24, 8, 3), C(0xFF7A2E), 8 * a.Flash, 1.2);
        }
        public override void Busy(Art a)
        {
            a.Halo(Art.Dot(32, 32, 21), Art.Mix(red, a.Main, 0.5 + 0.5 * Wave(a.T)), 7, 0.8); a.Fill(Art.Dot(32, 32, 24.4), a.Edge);
            a.Turn(a.T * 360, 32, 32, () =>
            {
                a.Fill(Art.Dot(32, 32, 22), Art.Grad(10, 32, 54, 32, Art.Light(red, 0.2), red)); a.Fill(G("M32,10 A22,22 0 0 1 32,54 A11,11 0 0 1 32,32 A11,11 0 0 0 32,10 Z"), Art.Grad(32, 10, 54, 54, Art.Light(a.Main, 0.35), a.Main));
                a.Line(G("M32,10 A11,11 0 0 1 32,32 A11,11 0 0 0 32,54"), a.Edge, 2.2); a.Fill(Art.Star(32, 21, 5, 2.2, 4), Colors.White); a.Fill(Art.Star(32, 43, 5, 2.2, 4), a.Glow);
            });
            a.Line(Art.Arc(32, 32, 27.4, a.T * 720, 70), Art.A(a.Glow, 0.9), 2.4); a.Line(Art.Arc(32, 32, 27.4, a.T * 720 + 180, 70), Art.A(a.Glow, 0.9), 2.4);
        }
        public override void Beam(Art a) { var w = C(0x9C6334); Obj(a, Art.Box(29.4, 6, 5.2, 52, 2), w, Art.Box(27.8, 5, 8.4, 9, 2), a.Glow, Art.Box(27.8, 50, 8.4, 9, 2), a.Glow); a.Line(G("M29.6,28 L34.4,30.4 M29.6,32 L34.4,34.4 M29.6,36 L34.4,38.4"), red, 2.4); }
        public override void Cross(Art a) { Obj(a, Art.Minus(G("M32,3 C33,19 36,27 34,30 C37,28 45,31 61,32 C45,33 37,36 34,34 C36,37 33,45 32,61 C31,45 28,37 30,34 C27,36 19,33 3,32 C19,31 27,28 30,30 C28,27 31,19 32,3 Z"), Art.Dot(32, 32, 0.6)), steel); a.Line(Art.Dot(32, 32, 7.4), a.Edge, 3.6); a.Line(Art.Dot(32, 32, 7.4), red, 1.7); a.Fill(Art.Dot(32, 32, 1.4), a.Edge); }
        void Sword(Art a) { Obj(a, Art.Box(29.6, 43, 4.8, 15, 1.6), C(0x3A2A44), Art.Poly(new[] { 0.6, 2, 0.6, 0.6 }, 33.6, 3, 35, 9, 34.6, 42, 29.4, 42, 29.6, 8), steel, Art.Box(25, 40.6, 14, 4, 1.6), a.Glow); a.Line(G("M32.6,9 L32.4,39"), Colors.White, 1); }
        public override void No(Art a) { a.Fill(Art.Dot(32, 32, 27), a.Edge); Part(a, Art.Dot(32, 32, 24.6), red); a.Turn(45, 32, 32, () => Sword(a)); a.Turn(-45, 32, 32, () => Sword(a)); }
        public override void Write(Art a)
        {
            Obj(a, Art.Bar(27, 37, 52, 12, 7), C(0xC79A54), Art.Bar(24, 40, 28, 36, 9), red, G("M6.4,57.6 C9,49 13,40 20,36 L28,44 C24,51 15,55 6.4,57.6 Z"), C(0x2B2438)); a.Line(G("M35,24.6 L39.4,29 M44,15.6 L48.4,20"), Art.Dark(C(0xC79A54), 0.45), 1.6); a.Line(G("M13,50 L22,41"), C(0x6E6584), 1.4);
        }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => Obj(a, Art.Box(30, 20, 4, 12), C(0x9C6334), G("M27,20 L37,20 L39,27 L34,24 L32,28 L30,24 L25,27 Z"), red, G("M32,3 L40,15 L35,21 L29,21 L24,15 Z"), steel)); Obj(a, Art.Dot(32, 32, 4.2), a.Glow);
        }
        public override void Up(Art a)
        {
            var f = G("M32,3 C36,13 49,18 49,35 C49,49 41,58 32,58 C23,58 15,49 15,36 C15,28 20,25 21,17 C25,20 26,23 26,26 C31,19 30,11 32,3 Z"); Obj(a, f, C(0xFF6A24)); a.Fill(G("M33,20 C36,27 42,30 42,39 C42,48 38,53 32,53 C26,53 22,48 22,41 C22,36 25,34 27,31 C29,33 33,28 33,20 Z"), C(0xFFC53D));
            Obj(a, Art.Plus(Art.Box(22, 34, 20, 15, 5), Art.Bar(23, 41, 21, 45, 6)), C(0xE0AE84)); a.Line(G("M27,35 L27,41 M32,35 L32,41 M37,35 L37,41"), a.Edge, 1.3); Obj(a, Art.Box(24, 49, 16, 8, 2), C(0xEFE6D6));
        }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, red);
            else if (what == "pin") { Obj(a, Art.Dot(47, 48, 11.5, 10.5), red, Art.Box(41, 35, 12, 4, 1), a.Glow, Art.Box(41, 57, 12, 4, 1), a.Glow); a.Line(G("M42.6,39.6 Q40,48 42.6,56.6 M51.4,39.6 Q54,48 51.4,56.6 M47,39 L47,57"), Art.Light(red, 0.5), 1.2); }
            else // a demon mask
            {
                Obj(a, G("M38,40 C33,38 32,32 34,28 C36,34 40,35 43,37 Z"), C(0xEFE6D6), G("M56,40 C61,38 62,32 60,28 C58,34 54,35 51,37 Z"), C(0xEFE6D6), G("M36,40 Q47,33 58,40 C59,50 55,57 47,62 C39,57 35,50 36,40 Z"), red);
                a.Fill(G("M39,44 L45.4,47.4 L40.4,49 Z M55,44 L48.6,47.4 L53.6,49 Z"), Colors.White); a.Fill(Art.Box(41.4, 52.6, 11.2, 4, 1.4), a.Edge); a.Fill(G("M42.4,52.6 L44.6,52.6 L43.5,56 Z M49.4,52.6 L51.6,52.6 L50.5,56 Z"), Colors.White);
            }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Turn(r == Role.Arrow ? a.Hit * 13 : 0, tip.X, tip.Y, paint); }
    }

    /// <summary>Two kingdoms at war: a sword, a wizard, a tower, a shield.</summary>
    public sealed class Realms : Cast
    {
        public Realms()
        {
            Key = "realms"; Name = new Words("War of the Realms", "Guerra dos Reinos");
            Hint = new Words("Knights, archers, a wizard and a tower. The hourglass turns over", "Cavaleiros, arqueiros, um mago e uma torre. A ampulheta vira de verdade");
            Main = C(0x3D7BFF); Edge = C(0x1B1B33); Glow = C(0xFFC93C); Left = "slash"; Right = "stars"; Trail = "sparks"; BusyFrames = 36;
        }
        static readonly Color steel = Art.Rgb(0xD5DEEA), wood = Art.Rgb(0xA8683A), stone = Art.Rgb(0xA7AFC2), red = Art.Rgb(0xE8434F);
        public override void Arrow(Art a)
        {
            Tip(a, 1, () =>
            {
                Obj(a, Art.Box(-3.2, 38, 6.4, 15, 2), wood, Art.Dot(0, 55.6, 4.8), a.Glow, Art.Poly(new[] { 0.8, 2, 0.8, 0.8, 2 }, 0, 0, 8, 9, 6.6, 36, -6.6, 36, -8, 9), steel, G("M-14,32 L-9,35 L9,35 L14,32 L14,40 L9,41.4 L-9,41.4 L-14,40 Z"), a.Main);
                a.Fill(Art.Poly(0.6, 0, 7, 2, 12, 2, 34, -2, 34, -2, 12), Art.Dark(steel, 0.25)); a.Fill(Art.Dot(0, 38, 2.4), a.Glow); a.Fill(Art.Dot(0, 55.6, 1.8), red);
            });
        }
        public override void Hand(Art a) { Fist(a, 1.2, C(0xF2B98C)); Cuff(a, wood, a.Glow); foreach (var x in new[] { 22, 35, 48 }) a.Fill(Art.Dot(x, 58.6, 1.5), a.Glow); a.Line(G("M20.6,11 Q24,8 27.4,11"), Art.Dark(C(0xF2B98C), 0.35), 1.3); }
        public override void Busy(Art a)
        {
            double f = Math.Min(1, a.T / 0.78), turn = a.T < 0.82 ? 0 : (a.T - 0.82) / 0.18; turn = turn * turn * (3 - 2 * turn) * 180;
            a.Turn(turn, 32, 32, () =>
            {
                var glass = G("M17,12 L47,12 C47,24 35,27 35,32 C35,37 47,40 47,52 L17,52 C17,40 29,37 29,32 C29,27 17,24 17,12 Z"); a.Shadow(glass, 0.6, 2); a.Line(glass, a.Edge, 4.4); a.Fill(glass, C(0xDDF1FF));
                a.Clip(glass, () => { a.Fill(Art.Box(12, 14 + 16 * f, 40, 18 - 16 * f), a.Glow); a.Fill(Art.Dot(32, 54, 6 + 14 * f, 3 + 15 * f), a.Glow); if (f < 1) a.Line(G("M32,30 L32,52"), a.Glow, 2); });
                a.Inner(glass, C(0x7FB6E8), 2, 0.7, -1, 0); a.Line(G("M21,16 Q22,22 26,25"), Colors.White, 1.8); Obj(a, Art.Box(12, 5, 40, 8, 2.5), wood, Art.Box(12, 51, 40, 8, 2.5), wood); a.Fill(Art.Box(28, 7.4, 8, 3.2, 1), a.Glow); a.Fill(Art.Box(28, 53.4, 8, 3.2, 1), a.Glow);
            });
        }
        public override void Beam(Art a)
        {
            Obj(a, Art.Box(27.6, 15, 8.8, 36), stone, G("M21,5 L26,5 L26,9 L29.4,9 L29.4,5 L34.6,5 L34.6,9 L38,9 L38,5 L43,5 L43,15 L21,15 Z"), Art.Light(stone, 0.2), Art.Poly(1.5, 25, 50, 39, 50, 43, 59, 21, 59), Art.Dark(stone, 0.12)); a.Fill(Art.Box(30.4, 21, 3.2, 7, 1.6), a.Edge); a.Line(G("M28,34 L32,34 M32,40 L36,40 M28,46 L31,46"), Art.Dark(stone, 0.35), 1.2);
        }
        public override void Cross(Art a)
        {
            Obj(a, Art.Ring(32, 32, 20, 6), red); a.Line(Art.Dot(32, 32, 20), Colors.White, 1.8); Obj(a, Art.Plus(Art.Bar(32, 5, 32, 24, 3), Art.Bar(32, 40, 32, 59, 3), Art.Bar(5, 32, 24, 32, 3), Art.Bar(40, 32, 59, 32, 3)), steel); a.Fill(Art.Dot(32, 32, 3), a.Edge); a.Fill(Art.Dot(32, 32, 1.8), a.Glow);
        }
        public override void No(Art a)
        {
            var s = G("M32,5 Q44,11 55,11 C56,34 48,50 32,59 C16,50 8,34 9,11 Q20,11 32,5 Z"); Obj(a, s, red); a.Clip(s, () => { a.Fill(Art.Box(4, 4, 28, 60), Art.A(Colors.White, 0.12)); }); a.Line(Art.Move(s, 0, -0.6, 0, 0.8), a.Glow, 2);
            var x = Art.Plus(Art.Bar(23, 22, 41, 40, 6.6), Art.Bar(41, 22, 23, 40, 6.6)); a.Line(x, a.Edge, 3); a.Fill(x, Colors.White);
        }
        public override void Write(Art a) { Quill(a, C(0xF3F5FB), C(0x4A3A5C)); a.Line(G("M19,49 L30,45"), a.Main, 3); }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => { Obj(a, Art.Box(29.6, 16, 4.8, 17), wood, Art.Poly(new[] { 0.6, 1.4, 1, 1.4 }, 32, 3, 43, 18, 32, 14.4, 21, 18), steel); a.Fill(Art.Box(29.6, 21, 4.8, 3.6), a.Main); }); Obj(a, Art.Dot(32, 32, 5), a.Glow); if (turns.Length > 1) a.Fill(Art.Dot(32, 32, 2.2), red);
        }
        public override void Up(Art a) { Obj(a, Art.Box(29.8, 12, 4.4, 47, 1.4), wood, G("M34,16 C42,12 46,20 56,16 L52,25 L56,34 C46,38 42,30 34,34 Z"), a.Main, G("M32,3 L37.4,12 L32,16 L26.6,12 Z"), a.Glow); a.Fill(Art.Star(43, 25, 4.6, 2, 5), Colors.White); }
        public override void Mark(Art a, string what)
        {
            if (what == "help") { Obj(a, G("M33,56 Q47,49 61,56 Q47,65 33,56 Z"), C(0x7A3FE0), G("M37,54 C41,46 40,36 52,28 C50,36 55,46 57,54 Q47,58 37,54 Z"), C(0x7A3FE0)); var q = Art.Move(Shapes.Question, 0.4, -2.4, 0, 0.58, 47, 48); a.Line(q, a.Edge, 1.8); a.Fill(q, a.Glow); }
            else if (what == "pin") { Obj(a, G("M34,40 L41,46 L47,35 L53,46 L60,40 L57,59 L37,59 Z"), a.Glow); a.Fill(Art.Dot(47, 53, 2.6), red); a.Fill(Art.Dot(40.4, 53.4, 1.6), a.Main); a.Fill(Art.Dot(53.6, 53.4, 1.6), a.Main); }
            else { Obj(a, G("M47,38 C46,28 56,27 60,33 C55,32 52,34 50,39 Z"), red, G("M36,49 C36,33 58,33 58,49 L56,61 L38,61 Z"), steel); a.Fill(Art.Box(38.6, 46, 16.8, 4, 1), a.Edge); a.Line(G("M47,50 L47,60 M42.4,54 L42.4,58 M51.6,54 L51.6,58"), a.Edge, 1.6); a.Fill(Art.Box(45.8, 36.6, 2.4, 9), a.Glow); }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Turn(r == Role.Arrow ? a.Hit * 12 : 0, 44, 50, () => base.React(a, r, tip, paint)); }
    }

    /// <summary>A tiny kingdom among the leaves, with fireflies, a ladybug and a caterpillar.</summary>
    public sealed class Dewdrop : Cast
    {
        public Dewdrop()
        {
            Key = "dewdrop"; Name = new Words("Dewdrop Kingdom", "Reino do Orvalho");
            Hint = new Words("Insects of the garden: a thorn, a ladybug and fireflies in a jar", "Os insetos do jardim: um espinho, uma joaninha e vaga-lumes no pote");
            Main = C(0x5DB653); Edge = C(0x14281F); Glow = C(0xE8FF7A); Left = "splash"; Right = "stars"; Trail = "stardust"; Lively = true; BusyFrames = 36;
        }
        static readonly Color bark = Art.Rgb(0x8A5A3A), red = Art.Rgb(0xEE4B3E);
        void Lady(Art a, double x, double y, double s)
        {
            a.Shift(x, y, () => a.Scale(s, s, 0, 0, () => { var h = Art.Dot(0, -7, 5, 4); var b = Art.Dot(0, 1, 8.6, 8); a.Line(h, a.Edge, 2.6); a.Line(b, a.Edge, 2.6); a.Fill(h, a.Edge); a.Fill(b, Art.Radial(-3, -2, 12, Art.Light(red, 0.4), red)); a.Line(G("M0,-6 L0,9"), a.Edge, 1.5); foreach (var p in new[] { new Point(-4, -1), new Point(4, -1), new Point(-3.6, 5), new Point(3.6, 5) }) a.Fill(Art.Dot(p.X, p.Y, 1.6), a.Edge); a.Fill(Art.Dot(-2, -8, 1), Colors.White); a.Fill(Art.Dot(2, -8, 1), Colors.White); }));
        }
        public override void Arrow(Art a)
        {
            Tip(a, 1, () =>
            {
                Obj(a, Art.Bar(0, 44, 1, 58, 5.4), bark, G("M0,0 C3,12 6,24 6,38 L-6,38 C-6,24 -3,12 0,0 Z"), Art.Light(a.Main, 0.3), G("M0,40 C-7,31 -16,32 -20,36 C-15,44 -6,46 0,42 Z"), a.Main, G("M0,40 C7,31 16,32 20,36 C15,44 6,46 0,42 Z"), a.Main);
                a.Line(G("M-2,40 L-16,37 M2,40 L16,37"), Art.Dark(a.Main, 0.4), 1.3); a.Line(G("M-1,10 C-2,20 -2.6,28 -2.6,36"), Colors.White, 1.3);
                double g = 0.7 + 0.3 * Wave(a.T) + a.Flash; a.Halo(Art.Dot(0, 40, 3), a.Glow, 6, g); a.Line(Art.Dot(0, 40, 4), a.Edge, 1.8); a.Fill(Art.Dot(0, 40, 4), Art.Radial(-1, 39, 4.4, Colors.White, a.Glow));
            });
        }
        public override void Hand(Art a) { Fist(a, 1.1, Art.Light(a.Main, 0.12)); a.Line(G("M24,12 L24,30 M24,18 L21.6,15.6 M24,18 L26.4,15.6"), Art.Dark(a.Main, 0.35), 1.3); a.Turn(20 + (a.P >= 0 ? a.Hit * 25 : 0), 37, 48, () => Lady(a, 37, 48.5, 0.98)); }
        public override void Busy(Art a)
        {
            var jar = Art.Plus(Art.Box(13, 17, 38, 42, 9), Art.Box(18, 11, 28, 10, 2)); a.Shadow(jar, 0.6, 2); a.Line(jar, a.Edge, 4.4); a.Fill(jar, Art.Grad(13, 11, 51, 59, C(0x2B4A5C), C(0x16303C)));
            a.Clip(jar, () =>
            {
                for (int i = 0; i < 3; i++)
                {
                    double t = (a.T + i / 3.0) % 1, an = t * Math.PI * 2, x = 32 + Math.Cos(an) * 11, y = 38 + Math.Sin(an * 2 + i) * 10, on = 0.55 + 0.45 * Math.Sin(a.T * Math.PI * 4 + i * 2);
                    a.Halo(Art.Dot(x, y, 2.4), a.Glow, 8, on); a.Fill(Art.Dot(x, y, 2.9), Art.Mix(a.Glow, Colors.White, on)); double w = a.T * 36 % 2 < 1 ? 2.6 : 1.4; a.Fill(Art.Dot(x - 2.6, y - 3, w, 1.4), Art.A(Colors.White, 0.7)); a.Fill(Art.Dot(x + 2.6, y - 3, w, 1.4), Art.A(Colors.White, 0.7));
                }
                a.Fill(G("M12,60 Q22,50 32,55 Q43,49 52,60 Z"), a.Main);
            });
            a.Line(G("M18.4,25 L18.4,46"), Art.A(Colors.White, 0.7), 2.4); Obj(a, Art.Box(16, 5, 32, 8, 2.5), bark);
        }
        public override void Beam(Art a)
        {
            Obj(a, Art.Bar(32, 17, 32, 58, 4), a.Main, G("M32,58 C25,55 22,50 21,46 C28,47 31,51 32,58 Z"), a.Main, G("M32,58 C39,55 42,50 43,46 C36,47 33,51 32,58 Z"), a.Main); a.Line(Art.Dot(32, 13, 6.4), a.Edge, 4.4);
            for (int i = 0; i < 10; i++) { Point p = Art.On(32, 13, 8, i * 36); a.Line(new LineGeometry(new Point(32, 13), p), a.Edge, 3); } for (int i = 0; i < 10; i++) { Point p = Art.On(32, 13, 8.4, i * 36); a.Line(new LineGeometry(new Point(32, 13), p), Colors.White, 1.2); a.Fill(Art.Dot(p.X, p.Y, 1.5), Colors.White); } a.Fill(Art.Dot(32, 13, 2.2), bark);
        }
        public override void Cross(Art a)
        {
            foreach (int pass in new[] { 0, 1 })
            {
                Color c = pass == 0 ? a.Edge : Colors.White; double w = pass == 0 ? 4 : 1.7;
                for (int i = 0; i < 8; i++) { Point p = Art.On(32, 32, i % 2 == 0 ? 28 : 21, i * 45), q = Art.On(32, 32, 5, i * 45); a.Line(new LineGeometry(q, p), c, w); }
                foreach (var r in new[] { 11.0, 18 }) a.Line(Art.Star(32, 32, r, r * 0.8, 8), c, w * 0.85);
            }
            foreach (var d in new[] { 0, 135, 225 }) { Point p = Art.On(32, 32, 18, d); a.Fill(Art.Dot(p.X, p.Y, 3), a.Edge); a.Fill(Art.Dot(p.X, p.Y, 2.1), C(0x8FE3FF)); } a.Fill(Art.Dot(32, 32, 1.5), a.Glow);
        }
        public override void No(Art a)
        {
            var v = Shapes.No; Obj(a, v, bark); for (int i = 0; i < 8; i++) a.Turn(i * 45 + 20, 32, 32, () => { var th = Art.Poly(0.4, 29, 9.4, 35, 9.4, 33, 3.4); a.Line(th, a.Edge, 2.4); a.Fill(th, Art.Light(bark, 0.3)); }); a.Turn(45, 32, 32, () => a.Shift(0, 0, () => Lady(a, 32, 32, 1)));
        }
        public override void Write(Art a) { Obj(a, Art.Poly(new[] { 0.6, 2, 3, 3, 2 }, 6.4, 57.6, 12, 45, 45, 11, 52, 18, 19, 52), bark, G("M36,28 C30,17 35,8 43,4 C46,13 45,22 38,27 Z"), a.Main, G("M41,24 C48,30 56,28 60,22 C54,16 47,17 41,22 Z"), a.Main); a.Line(G("M38,25 L42,9 M43,23 L55,22.4"), Art.Dark(a.Main, 0.4), 1.2); a.Line(G("M20,43 L30,33"), Art.Dark(bark, 0.4), 1.3); }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => { Obj(a, G("M32,3 C39,8 42,13 42,19 C38,21 34,19 32,17 C30,19 26,21 22,19 C22,13 25,8 32,3 Z"), a.Main); a.Line(G("M32,7 L32,17"), Art.Dark(a.Main, 0.4), 1.3); });
            var body = C(0xB7E05A); foreach (var t in turns) foreach (var d in new[] { 11.0, -11, 5.6, -5.6 }) { Point p = Art.On(32, 32, d, t); a.Fill(Art.Dot(p.X, p.Y, 6.6), a.Edge); } foreach (var t in turns) foreach (var d in new[] { 11.0, -11, 5.6, -5.6 }) { Point p = Art.On(32, 32, d, t); a.Fill(Art.Dot(p.X, p.Y, 4.6), Math.Abs(d) > 6 ? body : Art.Dark(body, 0.18)); }
            a.Fill(Art.Dot(32, 32, 7), a.Edge); a.Fill(Art.Dot(32, 32, 5.4), body); Eyes(a, 32, 31.4, 2.2, 1.6, Colors.White, a.Edge);
        }
        public override void Up(Art a) { Obj(a, Art.Bar(32, 34, 32, 58, 4.4), bark, G("M32,3 C45,14 49,26 45,40 C40,45 35,44 32,42 C29,44 24,45 19,40 C15,26 19,14 32,3 Z"), a.Main); a.Line(G("M32,11 L32,42 M32,20 L40,16 M32,28 L42,24 M32,36 L41,33 M32,20 L24,16 M32,28 L22,24 M32,36 L23,33"), Art.Dark(a.Main, 0.35), 1.4); Lady(a, 38, 36, 0.6); }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, a.Glow);
            else if (what == "pin") { Obj(a, G("M37,46 L57,46 C57,55 52,60 47,63 C42,60 37,55 37,46 Z"), C(0xD99A4A), G("M35,47 C35,38 59,38 59,47 Z"), bark, Art.Bar(47, 40, 49, 35, 3), bark); a.Line(G("M41,50 Q42,55 45,58"), Colors.White, 1.4); }
            else { a.Line(G("M43,40 Q41,32 35,31 M51,40 Q53,32 59,31"), a.Edge, 4); a.Line(G("M43,40 Q41,32 35,31 M51,40 Q53,32 59,31"), bark, 1.8); Obj(a, Art.Dot(47, 57, 12, 6), C(0xFFF0C9), Art.Dot(47, 48, 10.4, 9.6), C(0xD9A36A)); Eyes(a, 47, 48, 4.4, 3, a.Edge, Colors.White); a.Line(G("M44.6,54 Q47,55.6 49.4,54"), a.Edge, 1.3); }
        }
    }

    /// <summary>A pirate crew: the cutlass, the hook, the wheel and the black flag.</summary>
    public sealed class Corsairs : Cast
    {
        public Corsairs()
        {
            Key = "corsairs"; Name = new Words("Storm Corsairs", "Corsários da Tormenta");
            Hint = new Words("A cutlass, a hook, a compass rose and the ship's wheel turning", "Um sabre, um gancho, a rosa dos ventos e o leme girando");
            Main = C(0xCFD8E3); Edge = C(0x1D1A26); Glow = C(0xE7B045); Left = "splash"; Right = "coin"; Trail = "bubbles";
        }
        static readonly Color wood = Art.Rgb(0xA4622F), red = Art.Rgb(0xD93B3B), sea = Art.Rgb(0x2C9FB5);
        public override void Arrow(Art a)
        {
            Tip(a, 1, () => { Obj(a, Art.Bar(-1, 42, 0, 55, 6), wood, G("M0,0 C12,10 14,26 5,40 L-6,40 C0,28 2,14 0,0 Z"), a.Main, G("M-11,38 L10,38 C16,42 14,54 5,57 C9,50 7,45 2,44 L-11,43 Z"), a.Glow, Art.Dot(-1, 57, 3.6), a.Glow); a.Line(G("M5,11 C8,20 7,29 2,37"), Colors.White, 1.4); });
        }
        public override void Hand(Art a)
        {
            // It comes from the right, so that its tip is the finger.
            var hook = Art.Plus(G("M24,4 C31,10 28,17 26,22 C22,33 26,42 33,41 C39,40 41,33 42,24 L50,26 C49,40 45,51 32,51 C17,51 12,38 16,23 C18,15 22,11 24,4 Z"));
            Obj(a, hook, a.Main); a.Line(G("M23,13 C17,25 17,37 23,43"), Colors.White, 1.6);
            a.Turn(10, 47, 16, () => { Obj(a, Art.Poly(2.4, 38, 4, 60, 4, 56, 24, 40, 24), wood, Art.Box(37, 21, 21, 6.4, 2), a.Glow); a.Line(G("M45,6.4 L45.6,20 M52,6.4 L51,20"), Art.Dark(wood, 0.4), 1.3); });
        }
        public override void Busy(Art a)
        {
            double t = a.T * 45 + 7 * Wave(a.T); a.Turn(t, 32, 32, () =>
            {
                Geometry s = null; for (int i = 0; i < 8; i++) { Point p = Art.On(32, 32, 27.4, i * 45), q = Art.On(32, 32, 7, i * 45); var g = Art.Bar(q.X, q.Y, p.X, p.Y, 4.2); s = s == null ? g : Art.Plus(s, g); }
                Obj(a, s, Art.Light(wood, 0.2), Art.Ring(32, 32, 17, 6.6), wood, Art.Dot(32, 32, 7), a.Glow); a.Line(Art.Dot(32, 32, 17), Art.Light(wood, 0.45), 1); for (int i = 0; i < 8; i++) { Point p = Art.On(32, 32, 17, i * 45 + 22.5); a.Fill(Art.Dot(p.X, p.Y, 1.2), a.Glow); }
            }); a.Fill(Art.Dot(32, 32, 2.6), a.Edge);
        }
        public override void Beam(Art a) { Obj(a, Art.Box(29.6, 5, 4.8, 18, 1), a.Glow, Art.Box(28, 21, 8, 18, 1), wood, Art.Box(26, 37, 12, 21, 1.5), a.Glow, Art.Box(27.6, 19.6, 8.8, 3.6, 1), Art.Light(a.Glow, 0.3), Art.Box(25, 35.6, 14, 4, 1), Art.Light(a.Glow, 0.3), Art.Box(24.4, 54.6, 15.2, 4.6, 1.4), Art.Light(a.Glow, 0.3)); }
        public override void Cross(Art a)
        {
            a.Turn(45, 32, 32, () => Obj(a, Art.Star(32, 32, 20, 6, 4), a.Glow)); Obj(a, Art.Star(32, 32, 29, 6.6, 4), C(0xF2EAD6)); a.Fill(G("M32,3 L36.6,27.4 L32,32 Z M61,32 L36.6,36.6 L32,32 Z M32,61 L27.4,36.6 L32,32 Z M3,32 L27.4,27.4 L32,32 Z"), Art.A(a.Edge, 0.45)); a.Fill(G("M32,3 L36.6,27.4 L32,32 L27.4,27.4 Z"), red); a.Fill(Art.Dot(32, 32, 3), a.Edge); a.Fill(Art.Dot(32, 32, 1.6), Colors.White);
        }
        public override void No(Art a)
        {
            Obj(a, Art.Dot(32, 32, 27), C(0x2A2836)); a.Line(Art.Dot(32, 32, 23), red, 3.4); var b = C(0xF2EAD6); foreach (var t in new[] { 45, -45 }) a.Turn(t, 32, 34, () => { var g = Art.Plus(Art.Bar(32, 16, 32, 52, 4), Art.Dot(30, 15, 2.8), Art.Dot(34, 15, 2.8), Art.Dot(30, 53, 2.8), Art.Dot(34, 53, 2.8)); a.Line(g, a.Edge, 2.4); a.Fill(g, b); }); Skull(a, 32, 31, 0.98, b);
        }
        public override void Write(Art a) { Quill(a, C(0x2FB05B), C(0x3B2A20)); a.Fill(G("M57,6 C58,16 54,26 47,34 C50,24 52,14 57,6 Z"), red); a.Fill(G("M57,6 C45,8 36,13 29,19 C40,16 50,12 57,6 Z"), a.Glow); }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => Obj(a, Art.Box(29.4, 14, 5.2, 19), C(0xD9C08C), G("M32,3 L41.6,20 L35.4,17.4 L35.4,21 L28.6,21 L28.6,17.4 L22.4,20 Z"), a.Main)); foreach (var t in turns) a.Turn(t, 32, 32, () => a.Line(G("M30,24 L34,26.4 M30,28.4 L34,30.8 M30,33.2 L34,35.6 M30,37.6 L34,40"), wood, 1.6)); if (turns.Length > 1) Obj(a, Art.Dot(32, 32, 5), a.Glow);
        }
        public override void Up(Art a) { Obj(a, Art.Box(29.6, 13, 4.8, 46, 1.4), wood, G("M29,16 L10,20 C14,30 14,38 10,46 L29,44 Z"), C(0x2A2836), G("M32,3 L38.4,14 L25.6,14 Z"), a.Glow); a.Scale(0.55, 0.55, 20, 31, () => Skull(a, 20, 30, 0.9, C(0xF2EAD6))); }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, a.Glow);
            else if (what == "pin") Obj(a, Art.Plus(Art.Bar(38, 40, 56, 58, 7), Art.Bar(56, 40, 38, 58, 7)), red);
            else { Obj(a, G("M57,42 L63,39 L61,46 L64,50 L57,48 Z"), red, Art.Dot(47, 50, 10.4, 11), C(0xEDB78B), G("M36,46 C36,33 58,33 58,46 Q47,41 36,46 Z"), red); a.Fill(Art.Dot(42, 40, 1.4), Colors.White); a.Fill(Art.Dot(49, 38.6, 1.4), Colors.White); a.Line(G("M37,45 L56,53"), a.Edge, 1.5); a.Fill(Art.Dot(43, 49.6, 3.4, 3), a.Edge); a.Fill(Art.Dot(51.4, 50, 1.6), a.Edge); a.Line(G("M43.6,57 Q47,58.8 51,56.4"), a.Edge, 1.5); }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Turn(r == Role.Arrow ? a.Hit * 12 : r == Role.Hand ? a.Hit * 8 : 0, tip.X, tip.Y, paint); }
    }
}
