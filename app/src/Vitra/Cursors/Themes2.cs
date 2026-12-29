using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Vitra.Pointers
{
    /// <summary>A haunted night: a bony finger, a pumpkin, a bat, a mummy.</summary>
    public sealed class Haunted : Cast
    {
        public Haunted()
        {
            Key = "haunted"; Name = new Words("Haunted Night", "Noite Assombrada");
            Hint = new Words("A bony finger, a zombie, a bat and a pumpkin that flickers. The click casts a web", "Um dedo de osso, um zumbi, um morcego e uma abóbora acesa. O clique lança uma teia");
            Main = C(0xF1E8D2); Edge = C(0x1D1430); Glow = C(0xFF9A2E); Left = "web"; Right = "boo"; Trail = "mist";
        }
        static readonly Color green = Art.Rgb(0x86B95A), violet = Art.Rgb(0x6A4BB0);
        public override void Arrow(Art a)
        {
            Tip(a, 1, () =>
            {
                Obj(a, Art.Poly(3, -11, 47, 11, 47, 14, 60, 6, 56, 0, 61, -6, 56, -14, 60), violet, Art.Plus(Art.Bar(0, 32, 0, 46, 8), Art.Dot(-3, 31, 4.4), Art.Dot(3, 31, 4.4)), a.Main, Art.Plus(Art.Bar(0, 16, 0, 26, 7), Art.Dot(-2.6, 15, 4), Art.Dot(2.6, 15, 4), Art.Dot(-2.6, 26, 4), Art.Dot(2.6, 26, 4)), a.Main, G("M0,0 C4,5 5,9 5,13 L-5,13 C-5,9 -4,5 0,0 Z"), a.Main);
                a.Line(G("M-9,51 L9,51"), a.Glow, 2);
            });
        }
        public override void Hand(Art a)
        {
            Fist(a, 1.1, green); a.Line(G("M20,20 L28,18 M22,16.4 L23,21.4 M25.4,15.6 L26.4,20.6 M28,46 L42,43 M31,42.6 L32,48.4 M35,41.8 L36,47.6 M39,41 L40,46.8"), a.Edge, 1.5); var n = G("M20.6,10 C20.6,3 27.4,3 27.4,10 Z"); a.Line(n, a.Edge, 1.3); a.Fill(n, C(0x4C3A57));
            Obj(a, G("M16,52 L53,52 L55,62 L48,58 L42,62 L35,58 L28,62 L21,58 L15,62 Z"), violet);
        }
        public override void Busy(Art a)
        {
            double f = 0.75 + 0.25 * Wave(a.T, 3) * Math.Cos(a.T * 6.283); var c = C(0xF07A1F);
            a.Turn(Wave(a.T) * 5, 32, 56, () =>
            {
                Obj(a, G("M30,15 C30,9 34,6 39,5 L41,9 C37,10 36,13 36,17 Z"), C(0x5E8B3A), Art.Dot(15, 36, 10, 17), c, Art.Dot(49, 36, 10, 17), c, Art.Dot(23, 36, 11, 20), c, Art.Dot(41, 36, 11, 20), c, Art.Dot(32, 36, 10, 21), c);
                var face = Art.Plus(G("M17,34 L23,25 L29,35 Z"), G("M47,34 L41,25 L35,35 Z"), G("M15,41 L22,44 L25,41 L29,45 L35,45 L39,41 L42,44 L49,41 C46,52 39,55 32,55 C25,55 18,52 15,41 Z")); a.Halo(face, a.Glow, 4, f); a.Line(face, a.Edge, 1.8); a.Fill(face, Art.Radial(32, 44, 22, Art.Mix(C(0xFFF3A8), C(0xFF9A2E), 1 - f), C(0xFFB52E)));
            });
        }
        public override void Beam(Art a)
        {
            Obj(a, Art.Poly(2, 21, 52, 43, 52, 40, 59, 24, 59), a.Glow, Art.Box(27, 21, 10, 32, 2), a.Main); a.Line(G("M28.4,24 L28.4,34 M35.4,24 L35.4,29"), Colors.White, 2.4); a.Line(G("M32,21 L32,17"), a.Edge, 1.6); Fire(a, 32, 18, 0.78, a.T);
        }
        public override void Cross(Art a)
        {
            Obj(a, Shapes.Cross, violet, Art.Dot(32, 32, 11), Colors.White); a.Line(G("M23,28 L26,30 M24,37 L27,35 M40,27 L37,29"), C(0xE0435A), 1); a.Fill(Art.Dot(32, 32, 6), C(0x57B84E)); a.Fill(Art.Dot(32, 32, 3), a.Edge); a.Fill(Art.Dot(32, 32, 0.9), Colors.White);
        }
        public override void No(Art a)
        {
            var s = C(0x9AA0B5); Obj(a, G("M8,58 Q14,49 21,55 Q32,49 43,55 Q50,49 56,58 Z"), C(0x5E8B3A), G("M14,56 L14,26 C14,0 50,0 50,26 L50,56 Z"), s); var x = Art.Plus(Art.Bar(23, 21, 41, 40, 6.4), Art.Bar(41, 21, 23, 40, 6.4)); a.Line(x, a.Edge, 2.8); a.Fill(x, C(0xE0435A)); a.Line(G("M18,47 L25,49 L23,53 M45,14 L41,18"), Art.Dark(s, 0.5), 1.4);
        }
        public override void Write(Art a) { Quill(a, C(0x3A3350), C(0xE0435A)); }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => Obj(a, Art.Bar(32, 18, 32, 31, 6), a.Main, G("M32,3 L42,17 C39,22 34,20 32,18 C30,20 25,22 22,17 Z"), a.Main)); Obj(a, Art.Dot(32, 32, 6), C(0xE0435A)); a.Fill(Art.Dot(30.4, 30.4, 1.4), Colors.White);
        }
        public override void Up(Art a) { Obj(a, G("M32,24 C36,14 48,12 61,20 C56,24 55,30 55,36 C50,32 45,34 43,40 C39,36 35,38 32,46 C29,38 25,36 21,40 C19,34 14,32 9,36 C9,30 8,24 3,20 C16,12 28,14 32,24 Z"), violet, G("M32,4.4 L36,12 L42,8 C43,22 40,31 32,34 C24,31 21,22 22,8 L28,12 Z"), violet); Eyes(a, 32, 20, 4.2, 2.6, C(0xFFE27A), a.Edge); a.Fill(G("M29,26.4 L31,26.4 L30,29.6 Z M33,26.4 L35,26.4 L34,29.6 Z"), Colors.White); }
        public override void Mark(Art a, string what)
        {
            if (what == "help") { Obj(a, Shapes.Question, green); }
            else if (what == "pin") { Obj(a, G("M43,34 L51,34 L51,44 C57,47 60,51 58,57 C56,62 38,62 36,57 C34,51 37,47 43,44 Z"), C(0xBFE9F2), Art.Box(42, 31, 10, 5, 1.6), C(0xA4622F)); a.Fill(G("M37.4,52 Q42,49.6 47,52 Q52,54 56.8,52 C58,60 53,60.6 47,60.6 C41,60.6 36,60 37.4,52 Z"), green); a.Fill(Art.Dot(44, 55.6, 1.5), Colors.White); a.Fill(Art.Dot(50, 57, 1.1), Colors.White); }
            else { var h = Art.Dot(47, 47.6, 11, 13); Obj(a, h, a.Main); a.Clip(h, () => { a.Fill(Art.Box(34, 42.6, 27, 7), a.Edge); a.Line(G("M36,38 L59,34 M36,42 L58,39 M36,54 L58,50.6 M37,59 L58,55"), Art.Dark(a.Main, 0.42), 1.5); }); a.Halo(Art.Dot(43, 46, 1), a.Glow, 3, 0.8); a.Halo(Art.Dot(51, 46, 1), a.Glow, 3, 0.8); a.Fill(Art.Dot(43, 46, 2), a.Glow); a.Fill(Art.Dot(51, 46, 2), a.Glow); }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Shift(r == Role.Arrow ? a.Hit * 2.4 : 0, r == Role.Arrow ? a.Hit * 2.8 : 0, () => base.React(a, r, tip, paint)); }
    }

    /// <summary>A street race at night: the car, the glove, the lights, the needle.</summary>
    public sealed class Racing : Cast
    {
        public Racing()
        {
            Key = "racing"; Name = new Words("Midnight Race", "Corrida da Meia-Noite");
            Hint = new Words("The car boosts when you click, and the needle climbs to the red", "O carro acelera no clique, e o ponteiro sobe até o vermelho");
            Main = C(0xFF3D57); Edge = C(0x10131F); Glow = C(0x35D6FF); Left = "sparks"; Right = "shock"; Trail = "fire";
        }
        static readonly Color black = Art.Rgb(0x2C3247), amber = Art.Rgb(0xFFC23A), green = Art.Rgb(0x36D67C);
        public override void Arrow(Art a)
        {
            Tip(a, 1, () =>
            {
                double f = Now(a, 0.7); if (f > 0) { a.Turn(180, 0, 56, () => { Fire(a, -5, 54, 0.75 * f + 0.2, a.P * 2); Fire(a, 5, 54, 0.75 * f + 0.2, a.P * 2 + 0.3); }); }
                Obj(a, Art.Box(-13, 15, 6, 11, 2), black, Art.Box(7, 15, 6, 11, 2), black, Art.Box(-14, 40, 6, 12, 2), black, Art.Box(8, 40, 6, 12, 2), black, G("M0,0 C6,3 10,12 10,24 C10,32 11,40 11,54 L-11,54 C-11,40 -10,32 -10,24 C-10,12 -6,3 0,0 Z"), a.Main, Art.Box(-14, 53, 28, 5, 1.4), Art.Dark(a.Main, 0.25));
                a.Fill(G("M-2.4,4 L2.4,4 L2.4,52 L-2.4,52 Z"), Art.A(Colors.White, 0.9)); var w = G("M-7,24 Q0,18 7,24 L6,31 Q0,28 -6,31 Z"); a.Line(w, a.Edge, 1.6); a.Fill(w, C(0x203A5C)); a.Fill(G("M-6,24 Q-3,21.6 0,21 L-3,29 L-5.6,30 Z"), Art.A(a.Glow, 0.7)); var r = G("M-6,44 Q0,42 6,44 L6.4,49 L-6.4,49 Z"); a.Line(r, a.Edge, 1.4); a.Fill(r, C(0x203A5C));
                a.Fill(Art.Dot(-5.6, 11, 1.5, 2.6), C(0xFFF3B0)); a.Fill(Art.Dot(5.6, 11, 1.5, 2.6), C(0xFFF3B0));
            });
        }
        public override void Hand(Art a) { Fist(a, 1.12, black); a.Fill(Art.Box(20, 10, 8, 4), a.Main); a.Fill(Art.Box(20, 17, 8, 2.4), a.Main); foreach (var x in new[] { 26, 33, 40 }) foreach (var y in new[] { 43, 48 }) a.Fill(Art.Dot(x, y, 1.5), a.Edge); Cuff(a, a.Main, Colors.White); }
        public override void Busy(Art a)
        {
            double t = a.T < 0.75 ? a.T / 0.75 : 1 - (a.T - 0.75) / 0.25, k = t * t * (3 - 2 * t), v = -125 + 250 * k + (k > 0.93 ? 4 * Wave(a.T, 14) : 0);
            Obj(a, Art.Dot(32, 32, 27), Art.Light(black, 0.35)); a.Fill(Art.Dot(32, 32, 23.4), C(0x151A2B)); a.Line(Art.Arc(32, 32, 19.6, -125, 180), a.Glow, 3); a.Line(Art.Arc(32, 32, 19.6, 62, 63), a.Main, 3.6);
            for (int i = 0; i < 9; i++) { Point p = Art.On(32, 32, 16.4, -125 + i * 31.25), q = Art.On(32, 32, 13, -125 + i * 31.25); a.Line(new LineGeometry(p, q), Colors.White, 1.5); }
            a.Turn(v, 32, 32, () => { var n = Art.Poly(0.6, 32, 12, 34.6, 34, 29.4, 34); a.Halo(n, a.Main, 2.6, 0.7); a.Line(n, a.Edge, 1.4); a.Fill(n, a.Main); }); Obj(a, Art.Dot(32, 32, 4), Art.Light(black, 0.4)); a.Fill(Art.Box(25, 43, 14, 6, 1.4), Art.A(k > 0.8 ? a.Main : a.Glow, 0.9));
        }
        public override void Beam(Art a) { Obj(a, Art.Box(25.6, 5, 12.8, 41, 4), black, Art.Box(30, 46, 4, 9), Art.Light(black, 0.3), Art.Box(24, 54, 16, 5, 1.6), Art.Light(black, 0.3)); int i = 0; foreach (var c in new[] { a.Main, amber, green }) { var d = Art.Dot(32, 12.4 + i * 13, 4.4); a.Halo(d, c, 3, 0.5); a.Fill(d, Art.Radial(31, 11.4 + i * 13, 5, Art.Light(c, 0.6), c)); i++; } }
        public override void Cross(Art a) { Obj(a, Art.Ring(32, 32, 23, 6.4), black, Art.Bar(9, 32, 26, 32, 4.6), Art.Light(black, 0.4), Art.Bar(38, 32, 55, 32, 4.6), Art.Light(black, 0.4), Art.Bar(32, 38, 32, 55, 4.6), Art.Light(black, 0.4)); a.Line(Art.Arc(32, 32, 23, -14, 28), a.Main, 5); a.Line(Art.Dot(32, 32, 5.6), a.Edge, 3.6); a.Line(Art.Dot(32, 32, 5.6), a.Main, 1.8); a.Fill(Art.Dot(32, 32, 1.5), Colors.White); }
        public override void No(Art a)
        {
            Obj(a, Art.Dot(32, 32, 27), black); for (int i = 0; i < 18; i++) { Point p = Art.On(32, 32, 25.6, i * 20), q = Art.On(32, 32, 21.6, i * 20 + 7); a.Line(new LineGeometry(p, q), a.Edge, 1.7); } a.Line(Art.Dot(32, 32, 17.4), Colors.White, 1.3); a.Line(Art.Dot(32, 32, 14), a.Edge, 2);
            a.Fill(Art.Dot(32, 32, 13), C(0xB9C3D4)); for (int i = 0; i < 5; i++) a.Turn(i * 72, 32, 32, () => a.Fill(Art.Poly(1, 29.6, 21, 34.4, 21, 33.4, 28, 30.6, 28), a.Edge)); var b = Art.Bar(14, 14, 50, 50, 7.4); a.Line(b, a.Edge, 3.6); a.Fill(b, a.Main);
        }
        public override void Write(Art a) { Obj(a, Art.Poly(new[] { 0.5, 0.6, 1, 1, 0.6 }, 6.4, 57.6, 10.6, 50, 32, 28.6, 35.4, 32, 14, 53.4), C(0xC3CCDA), Art.Poly(new[] { 2.0, 5, 5, 2 }, 29, 27.6, 46.4, 7.4, 56.6, 17.6, 36.4, 35), a.Main); a.Line(G("M36,27 L48,14 M40,31 L52,18"), Art.Dark(a.Main, 0.45), 2); }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => Obj(a, Art.Box(27, 18, 10, 15), black, Art.Poly(new[] { 1.0, 3, 1, 1, 3 }, 32, 3.4, 45, 17.6, 37, 20.6, 27, 20.6, 19, 17.6), a.Main)); if (turns.Length > 1) Obj(a, Art.Box(26, 26, 12, 12, 2), black); foreach (var t in turns) a.Turn(t, 32, 32, () => a.Line(G("M32,22.6 L32,27 M32,30 L32,34 M32,37 L32,41.4"), amber, 1.9));
        }
        public override void Up(Art a)
        {
            var f = G("M34,8 C41,4 47,11 57,7 L57,31 C47,35 41,28 34,32 Z"); Obj(a, Art.Box(29.8, 5, 4.6, 54, 1.6), C(0xC3CCDA), f, Colors.White); a.Clip(f, () => { for (int y = 0; y < 6; y++) for (int x = 0; x < 5; x++) if ((x + y) % 2 == 0) a.Fill(Art.Box(34 + x * 4.7, 4 + y * 5 + (x == 1 || x == 2 ? 0.6 : 0), 4.7, 5), a.Edge); }); a.Line(f, a.Edge, 1.2);
        }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, amber);
            else if (what == "pin") Obj(a, Shapes.Pin, a.Main);
            else { Obj(a, G("M35,50 C34,33 60,33 59,50 L57,60 Q47,63 37,60 Z"), a.Main); a.Fill(G("M46,37.6 L48.6,37.6 L48.6,44 L46,44 Z"), Colors.White); var v = Art.Box(35.4, 45, 23.2, 8.4, 3.6); a.Line(v, a.Edge, 1.8); a.Fill(v, Art.Grad(36, 45, 58, 53, C(0x2C4B78), a.Glow)); a.Line(G("M39,48 L45,48"), Colors.White, 1.5); }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { double k = Math.Max(0, a.Hit); if (r == Role.Arrow) a.Shift(k * 2, k * 2.4, paint); else base.React(a, r, tip, paint); }
    }

    /// <summary>Street football: a pennant, the goalkeeper's glove, the ball and the cup.</summary>
    public sealed class Cup : Cast
    {
        public Cup()
        {
            Key = "cup"; Name = new Words("Street Cup", "Copa da Rua");
            Hint = new Words("A pennant, the keeper's glove, the trophy and a ball that bounces", "A flâmula, a luva do goleiro, a taça e uma bola que quica");
            Main = C(0x1FB25A); Edge = C(0x10241C); Glow = C(0xFFD23F); Left = "confetti"; Right = "stars"; Trail = "confetti";
        }
        static readonly Color blue = Art.Rgb(0x2E62D9), red = Art.Rgb(0xF0414F);
        public override void Arrow(Art a)
        {
            Tip(a, 1, () =>
            {
                var g = Art.Poly(new[] { 1.2, 3, 3 }, 0, 0, 16, 47, -16, 47); a.Line(G("M-11,49 L-11,58 M0,49 L0,59 M11,49 L11,58"), a.Edge, 5); a.Line(G("M-11,49 L-11,57 M0,49 L0,58 M11,49 L11,57"), a.Glow, 2.4); Obj(a, g, a.Main);
                a.Clip(g, () => { a.Fill(Art.Poly(0, -20, 40, 20, 40, 20, 50, -20, 50), a.Glow); a.Fill(Art.Poly(0, -20, 14, 20, 14, 20, 18, -20, 18), a.Glow); }); a.Line(g, a.Edge, 1.2); var d = Art.Dot(0, 29.4, 6.4); a.Line(d, a.Edge, 1.8); a.Fill(d, Colors.White); a.Fill(Art.Star(0, 29.6, 5, 2.2, 5), blue);
            });
        }
        public override void Hand(Art a) { Fist(a, 1.3, C(0xF2F5FA)); foreach (var b in new[] { Art.Bar(24, 10, 24, 25, 5.6), Art.Bar(33, 28, 33, 34, 5.4), Art.Bar(41.4, 30, 41.4, 36, 5.4) }) a.Fill(b, a.Main); a.Fill(Art.Dot(35, 46.6, 9, 5.6), a.Main); Cuff(a, a.Glow, a.Main); }
        void Ball(Art a, double x, double y, double r, double turn)
        {
            var d = Art.Dot(x, y, r); Obj(a, d, C(0xF6F8FC));
            a.Clip(d, () => a.Turn(turn, x, y, () => { a.Fill(Art.Star(x, y, r * 0.4, r * 0.33, 5), a.Edge); for (int i = 0; i < 5; i++) { Point p = Art.On(x, y, r * 0.38, i * 72), q = Art.On(x, y, r * 0.72, i * 72), s = Art.On(x, y, r * 0.98, i * 72); a.Line(new LineGeometry(p, q), a.Edge, r * 0.075); a.Fill(Art.Star(s.X, s.Y, r * 0.36, r * 0.29, 5, i * 72 + 180), a.Edge); } }));
            a.Inner(d, C(0x7D8AA5), r * 0.2, 0.55, -r * 0.09, -r * 0.1);
        }
        public override void Busy(Art a)
        {
            double h = Math.Abs(Math.Sin(a.T * Math.PI * 2)), sq = Math.Max(0, 1 - h * 5) * 0.12; a.Fill(Art.Dot(32, 58, 17 - 7 * h, 3), Art.A(Colors.Black, 0.35 - 0.15 * h)); a.Scale(1 + sq, 1 - sq, 32, 57, () => Ball(a, 32, 37 - 16 * h, 19, a.T * 360));
        }
        public override void Beam(Art a) { Obj(a, Art.Box(30, 5, 4, 51, 1.6), C(0xF2F5FA), G("M34,6 L49,12 L34,19 Z"), red, G("M18,59 Q32,50 46,59 Z"), a.Main); a.Fill(Art.Box(30, 26, 4, 6), a.Glow); a.Fill(Art.Box(30, 39, 4, 6), a.Glow); }
        public override void Cross(Art a)
        {
            foreach (int i in new[] { 0, 1 }) { Color c = i == 0 ? a.Edge : a.Main; double w = i == 0 ? 7 : 4; a.Line(Art.Dot(32, 32, 16), c, w); a.Line(G("M32,5 L32,27 M32,37 L32,59 M5,32 L27,32 M37,32 L59,32"), c, w); } a.Line(Art.Dot(32, 32, 16), Colors.White, 1.4); a.Line(G("M32,5 L32,27 M32,37 L32,59 M5,32 L27,32 M37,32 L59,32"), Colors.White, 1.4); a.Fill(Art.Dot(32, 32, 1.9), a.Edge); a.Fill(Art.Dot(32, 32, 1.1), Colors.White);
        }
        public override void No(Art a)
        {
            a.Turn(9, 32, 32, () => { Obj(a, Art.Box(15, 5, 32, 44, 4), red); a.Line(G("M20,12 L20,32"), Art.Light(red, 0.6), 2.4); }); Obj(a, Art.Plus(Art.Box(22, 44, 22, 17, 5), Art.Bar(24, 42, 24, 50, 7)), C(0xD99B6C)); a.Line(G("M29,45 L29,52 M35,45 L35,52 M40,46 L40,52"), a.Edge, 1.4); var x = Art.Plus(Art.Bar(27, 19, 39, 32, 5), Art.Bar(40, 19, 27, 32, 5)); a.Fill(x, Colors.White);
        }
        public override void Write(Art a) { Obj(a, Shapes.Pencil, a.Main, Shapes.PencilTip, blue); a.Line(G("M20,45 L45,17"), a.Glow, 4); a.Line(G("M25,48 L50,20"), Art.Dark(a.Main, 0.3), 2); }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => { Obj(a, Art.Box(27.4, 17, 9.2, 16), a.Main, Art.Poly(new[] { 2.0, 3, 1, 1, 3 }, 32, 3.4, 44.6, 17.6, 37, 20.6, 27, 20.6, 19.4, 17.6), a.Main); a.Fill(Art.Box(27.4, 22.6, 9.2, 4), a.Glow); }); Ball(a, 32, 32, 6.6, 0);
        }
        public override void Up(Art a)
        {
            Obj(a, Art.Minus(Art.Plus(Art.Dot(18, 25, 8), Art.Dot(46, 25, 8)), Art.Plus(Art.Dot(18, 25, 4), Art.Dot(46, 25, 4))), Art.Dark(a.Glow, 0.15), Art.Box(28.6, 36, 6.8, 14), a.Glow, Art.Poly(2, 21, 49, 43, 49, 46, 59, 18, 59), C(0x6B3F24), G("M18,15 L46,15 C46,30 41,40 32,41 C23,40 18,30 18,15 Z"), a.Glow, Art.Star(32, 11, 8, 3.6, 5, 0, 0.6), Art.Light(a.Glow, 0.4)); a.Line(G("M23,19 C23,27 25,32 28,35"), Colors.White, 2); a.Fill(Art.Box(26, 52, 12, 4, 1), a.Glow);
        }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, a.Glow);
            else if (what == "pin") { var s = G("M41,36 Q47,41 53,36 L61,41 L57.6,49 L54.6,47.6 L54.6,61 L39.4,61 L39.4,47.6 L36.4,49 L33,41 Z"); Obj(a, s, a.Glow); a.Line(G("M41,37 Q47,42.6 53,37"), a.Main, 2.4); a.Fill(Art.Box(45.4, 46.6, 3.4, 10), a.Main); }
            else { Obj(a, G("M35.6,46 C34,30 60,30 58.4,46 Z"), C(0x3A2418), Art.Dot(47, 49, 10.4, 11), C(0xB97749)); var b = Art.Box(36.4, 41, 21.2, 4.4, 1.6); a.Line(b, a.Edge, 1.4); a.Fill(b, red); a.Fill(Art.Dot(43, 49.6, 1.5), a.Edge); a.Fill(Art.Dot(51, 49.6, 1.5), a.Edge); a.Line(G("M42.6,54.4 Q47,58.4 51.4,54.4"), a.Edge, 1.6); }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Turn(r == Role.Arrow ? a.Hit * 9 : 0, tip.X, tip.Y, () => base.React(a, r, tip, paint)); }
    }

    /// <summary>A valley of dinosaurs: the claw, the egg about to hatch, amber and a volcano.</summary>
    public sealed class Dinos : Cast
    {
        public Dinos()
        {
            Key = "dinos"; Name = new Words("Lost Valley", "Vale Perdido");
            Hint = new Words("A claw, a volcano, amber and an egg that hatches while you wait", "Uma garra, um vulcão, âmbar e um ovo que choca enquanto você espera");
            Main = C(0x4DAA6B); Edge = C(0x1B2A22); Glow = C(0xFFA63D); Left = "shards"; Right = "fire"; Trail = "ink"; BusyFrames = 36;
        }
        static readonly Color bone = Art.Rgb(0xF4E7C8), belly = Art.Rgb(0xD9E8A0);
        public override void Arrow(Art a)
        {
            Tip(a, 1, () =>
            {
                Obj(a, G("M-10,30 C-15,40 -13,54 -9,60 L10,60 C15,53 15,40 10,30 Z"), a.Main, G("M0,0 C4,4 13,17 10,34 Q0,40 -10,34 C-12,24 -7,9 0,0 Z"), bone); a.Line(G("M4,10 C7,17 8,24 6.6,32"), Art.Dark(bone, 0.3), 1.6); a.Line(G("M-10,44 Q0,49 11,44 M-10,52 Q0,57 11,52"), Art.Dark(a.Main, 0.4), 1.8); foreach (var p in new[] { new Point(-5, 41), new Point(5, 41), new Point(0, 50) }) a.Fill(Art.Dot(p.X, p.Y, 1.8), Art.Light(a.Main, 0.45));
            });
        }
        public override void Hand(Art a)
        {
            Fist(a, 1.24, a.Main); foreach (var n in new[] { G("M24,1.6 C28,5 28.6,9 28,12 L20,12 C19.4,9 20,5 24,1.6 Z"), G("M33,20 C36,23 36.4,26 36,28.6 L30,28.6 C29.6,26 30,23 33,20 Z"), G("M41,22 C44,25 44.4,28 44,30.6 L38,30.6 C37.6,28 38,25 41,22 Z") }) { a.Line(n, a.Edge, 2); a.Fill(n, bone); } a.Fill(Art.Dot(35, 48, 9, 6.6), belly); foreach (var p in new[] { new Point(23, 20), new Point(25, 27), new Point(21, 43) }) a.Fill(Art.Dot(p.X, p.Y, 1.7), Art.Dark(a.Main, 0.3));
        }
        public override Point Aim(Role r) { return r == Role.Hand ? new Point(24, 2) : base.Aim(r); }
        public override void Busy(Art a)
        {
            double t = a.T; bool open = t > 0.62; double shake = t < 0.6 ? Math.Sin(t * 70) * (t % 0.2 < 0.1 ? 4 : 0.6) : 0, up = open ? Math.Min(1, (t - 0.62) / 0.1) * (t > 0.92 ? (1 - t) / 0.08 : 1) : 0;
            Obj(a, G("M8,58 Q12,48 22,53 Q32,47 43,53 Q53,48 56,58 Z"), C(0xB98A4A));
            a.Turn(shake, 32, 55, () =>
            {
                var egg = G("M32,6 C46,6 52,28 51,38 C50,50 42,56 32,56 C22,56 14,50 13,38 C12,28 18,6 32,6 Z"); var crack = G("M12,31 L19,36 L24,29 L30,37 L36,29 L42,36 L46,30 L53,34 L53,60 L11,60 Z"); var low = Art.Both(egg, crack); var top = Art.Minus(egg, crack);
                if (up > 0) { a.Shift(0, 8 - 8 * up, () => { Obj(a, Art.Dot(32, 31, 13, 13), a.Main); Eyes(a, 32, 28, 5.4, 3.4, Colors.White, a.Edge); a.Line(G("M28,36 Q32,39 36,36"), a.Edge, 1.5); }); }
                Obj(a, low, bone); a.Shift(0, -9 * up, () => a.Turn(-14 * up, 46, 30, () => { Obj(a, top, bone); a.Fill(Art.Dot(27, 17, 3.2, 4), a.Main); a.Fill(Art.Dot(37, 24, 2.6), a.Main); })); a.Fill(Art.Dot(24, 45, 3.6), a.Main); a.Fill(Art.Dot(40, 47, 4.4, 3.6), a.Main);
                if (t > 0.2 && !open) a.Line(G("M13,31 L19,36 L24,29 L30,37 L36,29 L42,36 L46,30 L51,33"), a.Edge, t > 0.4 ? 1.9 : 1.2);
            });
        }
        public override void Beam(Art a) { Obj(a, Art.Plus(Art.Bar(32, 12, 32, 52, 5.4), Art.Dot(28, 9.6, 4.6), Art.Dot(36, 9.6, 4.6), Art.Dot(28, 54.4, 4.6), Art.Dot(36, 54.4, 4.6)), bone); a.Line(G("M33.4,22 L33.4,31 M30.6,38 L30.6,42"), Art.Dark(bone, 0.3), 1.2); }
        public override void Cross(Art a)
        {
            Obj(a, Shapes.Cross, bone); var am = Art.Star(32, 32, 13, 12, 7, 0, 2); a.Line(am, a.Edge, 4); a.Fill(am, Art.Radial(28, 27, 18, C(0xFFE9A0), a.Glow, C(0xC96A12))); a.Line(Art.Bar(29, 35, 35, 29, 1), Art.A(a.Edge, 0.8), 1.6); a.Line(G("M30,31 L26,30 M33,34 L34,38 M33,30 L33,26 M34,31 L38,32"), Art.A(a.Edge, 0.7), 1); a.Fill(Art.Dot(32, 32, 1.4), Colors.White);
        }
        public override void No(Art a)
        {
            var p = Art.Plus(Art.Dot(32, 41, 9.5, 8.5), Art.Poly(1.6, 17, 14, 25, 22, 29, 38, 21, 38), Art.Poly(1.6, 32, 8, 37.4, 20, 36, 38, 28, 38, 26.6, 20), Art.Poly(1.6, 47, 14, 43, 38, 35, 38, 39, 22)); Obj(a, Art.Dot(32, 32, 26), bone); a.Line(p, a.Edge, 1.8); a.Fill(p, a.Main); Ban(a, C(0xE8483F));
        }
        public override void Write(Art a) { Obj(a, Art.Bar(28, 36, 52, 12, 7.4), C(0x9A6438), Art.Poly(new[] { 0.6, 2, 1, 2 }, 6.4, 57.6, 12, 40, 27, 34, 30, 45, 21, 53), C(0xAEB6BD)); a.Line(G("M12,48 L20,45 L22,38 M20,45 L22,51"), C(0x6C757E), 1.3); a.Line(G("M25,32 L32,39 M28,30 L34.6,36.6"), bone, 2.4); }
        public override void Stretch(Art a, params double[] turns)
        {
            Ends(a, turns, () => Obj(a, Art.Box(27.6, 19, 8.8, 14), a.Main, G("M32,3 C37,9 41,15 42,20 Q32,24 22,20 C23,15 27,9 32,3 Z"), bone)); if (turns.Length > 1) Obj(a, Art.Dot(32, 32, 7), a.Main); foreach (var t in turns) a.Turn(t, 32, 32, () => { foreach (var y in new[] { 26, 32, 38 }) a.Fill(Art.Dot(32, y, 2), belly); });
        }
        public override void Up(Art a)
        {
            var m = G("M26,24 L38,24 L56,58 L8,58 Z"); Obj(a, Art.Plus(Art.Bar(32, 8, 32, 27, 7), Art.Bar(24, 13, 28, 27, 5), Art.Bar(40, 13, 36, 27, 5)), C(0xFF6A24), m, C(0x7C6A63)); a.Clip(m, () => { a.Fill(G("M24,22 L40,22 L41,34 L37,31 L35,43 L31,33 L27,38 Z"), a.Glow); a.Fill(G("M4,60 Q18,47 32,54 Q46,47 60,60 Z"), a.Main); }); a.Fill(Art.Bar(32, 9, 32, 24, 3), a.Glow); a.Line(m, a.Edge, 1.2);
        }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, a.Glow);
            else if (what == "pin") { Obj(a, G("M47,62 C42,52 36,48 34,38 C40,38 44,41 46,44 C45,38 47,33 51,29 C54,34 54,39 52,44 C55,41 58,40 62,41 C60,50 52,53 47,62 Z"), a.Main); a.Line(G("M47,59 C48,50 50,42 51,34"), Art.Dark(a.Main, 0.4), 1.3); }
            else { Obj(a, G("M35,40 C37,31 52,30 56,38 C61,40 63,45 61,49 L50,50 L50,53 L60,54 C58,60 46,62 39,59 C34,56 33,47 35,40 Z"), a.Main); a.Line(G("M50,50.6 L60.4,50"), a.Edge, 1.6); a.Fill(G("M51,49.6 L53,53 L55,49.6 Z M55.6,49.4 L57.4,52.4 L59.4,49.2 Z"), Colors.White); a.Fill(Art.Dot(46.6, 40.6, 3.4), Colors.White); a.Fill(Art.Dot(47.6, 40.8, 1.8), a.Edge); a.Fill(Art.Dot(58, 42.4, 1), a.Edge); }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Turn(r == Role.Arrow ? a.Hit * 10 : 0, tip.X, tip.Y, () => base.React(a, r, tip, paint)); }
    }

    /// <summary>The reef: a swordfish, a tentacle, a jellyfish, a turtle, a puffer.</summary>
    public sealed class Reef : Cast
    {
        public Reef()
        {
            Key = "reef"; Name = new Words("Coral Reef", "Recife de Coral");
            Hint = new Words("A swordfish, an octopus, a turtle and a jellyfish that swims while you wait", "Um peixe-espada, um polvo, uma tartaruga e uma água-viva que nada na espera");
            Main = C(0x2F8FE0); Edge = C(0x0D2038); Glow = C(0x7FF0E8); Left = "bubbles"; Right = "splash"; Trail = "bubbles"; Lively = true; BusyFrames = 36;
        }
        static readonly Color coral = Art.Rgb(0xFF6F6B), sand = Art.Rgb(0xFFD98A), violet = Art.Rgb(0xA66BE8);
        public override void Arrow(Art a)
        {
            double w = Wave(a.T) * 3.4;
            Tip(a, 1, () =>
            {
                Obj(a, Art.Poly(new[] { 2.0, 2, 3, 2, 2 }, 0, 46, 11 + w, 60, w, 56, -11 + w, 60), Art.Dark(a.Main, 0.1), G("M4,24 C12,24 16,30 16,38 C12,36 8,36 5,37 Z"), Art.Dark(a.Main, 0.1), G("M-4,30 C-10,32 -12,37 -12,42 C-9,40 -6,40 -4,40 Z"), Art.Dark(a.Main, 0.1), Art.Poly(new[] { 0.6, 1, 1 }, 0, 0, 2.8, 20, -2.8, 20), C(0xD6E6F5), G("M0,15 C6,18 9,26 8,34 C7,42 3,48 0,51 C-3,48 -7,42 -8,34 C-9,26 -6,18 0,15 Z"), a.Main);
                a.Fill(G("M-1,18 C-6,22 -8,30 -6,38 C-5,43 -2,47 0,49 C-3,40 -4,28 -1,18 Z"), C(0xD6E6F5)); a.Fill(Art.Dot(3, 24, 2.4), Colors.White); a.Fill(Art.Dot(3.2, 23.6, 1.3), a.Edge); a.Line(G("M-3,31 Q0,33 3,31"), a.Edge, 1.2);
            });
        }
        public override void Hand(Art a)
        {
            var g = G("M24,4 C31,5 32,13 29,20 C27,26 31,30 38,31 C48,33 52,40 51,48 L53,60 L19,60 L20,48 C17,40 14,34 16,24 C17,16 18,6 24,4 Z"); Obj(a, g, violet); foreach (var p in new[] { new[] { 21.4, 13, 2.1 }, new[] { 20, 20.6, 2.5 }, new[] { 20.4, 28.6, 2.8 }, new[] { 23.6, 36.4, 3 }, new[] { 27.4, 45, 3.2 } }) { a.Fill(Art.Dot(p[0], p[1], p[2]), Art.Light(violet, 0.6)); a.Fill(Art.Dot(p[0], p[1], p[2] * 0.45), Art.Dark(violet, 0.25)); }
            Eyes(a, 41, 45, 4.4, 3, Colors.White, a.Edge); a.Line(G("M38,51.6 Q41,54 44,51.6"), a.Edge, 1.5);
        }
        public override void Busy(Art a)
        {
            double p = Wave(a.T), y = -3 * p, w = 1 + 0.08 * p;
            a.Shift(0, y, () =>
            {
                for (int i = 0; i < 4; i++) { double x = 20 + i * 8, s = Math.Sin(a.T * 6.283 + i * 1.2) * 4; var t = Geometry.Parse(string.Format(System.Globalization.CultureInfo.InvariantCulture, "M{0},30 C{1:0.#},38 {2:0.#},45 {3:0.#},56", x, x + s, x - s, x + s * 0.7)); a.Line(t, a.Edge, 6); a.Line(t, i % 2 == 0 ? coral : C(0xFFB3C7), 3); }
                a.Scale(w, 2 - w, 32, 30, () => { var b = G("M10,32 C9,2 55,2 54,32 C50,37 46,30 43,34 C39,38 36,31 32,34 C28,38 25,31 21,34 C18,37 14,30 10,32 Z"); a.Halo(b, coral, 4, 0.5); Obj(a, b, coral); a.Line(G("M17,22 C19,14 25,11 30,10.6"), Colors.White, 2.6); Eyes(a, 32, 24, 6, 2.8, Colors.White, a.Edge); });
            });
            for (int i = 0; i < 3; i++) { double t = (a.T + i / 3.0) % 1; a.Fade(1 - t, () => a.Line(Art.Dot(8 + i * 24 + Wave(t) * 2, 56 - t * 44, 1.6 + i * 0.5), a.Glow, 1.4)); }
        }
        public override void Beam(Art a)
        {
            var g = Art.Plus(Art.Bar(32, 9, 32, 55, 5), Art.Bar(32, 17, 25, 11, 4.4), Art.Bar(25, 11, 24, 7, 4.4), Art.Bar(32, 17, 39, 11, 4.4), Art.Bar(39, 11, 40, 7, 4.4), Art.Bar(32, 48, 25, 53, 4.4), Art.Bar(25, 53, 24, 57, 4.4), Art.Bar(32, 48, 39, 53, 4.4), Art.Bar(39, 53, 40, 57, 4.4)); Obj(a, g, coral); foreach (var y in new[] { 23, 32, 41 }) a.Fill(Art.Dot(32, y, 1.3), Art.Light(coral, 0.6));
        }
        public override void Cross(Art a)
        {
            Obj(a, Art.Ring(32, 32, 18, 7), sand); for (int i = 0; i < 8; i++) { Point p = Art.On(32, 32, 18, i * 45 + 22.5); a.Fill(Art.Dot(p.X, p.Y, 1.5), Art.Dark(sand, 0.45)); } a.Fill(Art.Dot(32, 32, 14), Art.A(a.Main, 0.3)); Obj(a, Art.Plus(Art.Bar(32, 5, 32, 25, 2.6), Art.Bar(32, 39, 32, 59, 2.6), Art.Bar(5, 32, 25, 32, 2.6), Art.Bar(39, 32, 59, 32, 2.6)), a.Glow); a.Fill(Art.Dot(32, 32, 2.4), a.Edge); a.Fill(Art.Dot(32, 32, 1.4), coral);
        }
        public override void No(Art a)
        {
            for (int i = 0; i < 14; i++) a.Turn(i * 25.7, 32, 32, () => Obj(a, Art.Poly(0.5, 29, 12, 35, 12, 32, 3.6), sand)); Obj(a, Art.Dot(32, 32, 22), sand); a.Clip(Art.Dot(32, 32, 22), () => a.Fill(Art.Dot(32, 52, 20, 14), Colors.White)); foreach (int i in new[] { -1, 1 }) { a.Line(Art.Dot(32 + i * 9, 27, 5.4), a.Edge, 1.6); a.Fill(Art.Dot(32 + i * 9, 27, 5.4), Colors.White); a.Fill(Art.Dot(32 + i * 8, 28, 2.6), a.Edge); }
            a.Line(G("M16,19 L28,23 M48,19 L36,23"), a.Edge, 3); var x = Art.Plus(Art.Bar(27, 37, 37, 46, 4.4), Art.Bar(37, 37, 27, 46, 4.4)); a.Line(x, a.Edge, 2.2); a.Fill(x, C(0xF0414F));
        }
        public override void Write(Art a)
        {
            foreach (var s in new[] { "M20,44 C17,49 11,50 6.6,57.4", "M23,46 C22,52 16,53 14,58", "M17,41 C12,43 11,48 6,50" }) { a.Line(G(s), a.Edge, 5.4); } foreach (var s in new[] { "M23,46 C22,52 16,53 14,58", "M17,41 C12,43 11,48 6,50", "M20,44 C17,49 11,50 6.6,57.4" }) a.Line(G(s), violet, 2.6);
            Obj(a, G("M43,8 L58,6 L56,21 Z"), Art.Dark(violet, 0.12), G("M55,9 C58,22 41,42 27,48 C19,49 15,45 16,37 C22,23 42,6 55,9 Z"), violet); Eyes(a, 25, 39, 4.6, 3, Colors.White, a.Edge); a.Line(G("M33,24 C38,18 43,15 48,14"), Art.Light(violet, 0.65), 2.2);
        }
        void Fish(Art a, Color c) { Obj(a, G("M32,24 L39,32 L25,32 Z"), Art.Dark(c, 0.1), G("M32,3.4 C39,8 42,14 40,20 C38,25 34,27 32,29 C30,27 26,25 24,20 C22,14 25,8 32,3.4 Z"), c); a.Line(G("M25,17 Q32,20.6 39,17"), Colors.White, 2.6); a.Fill(Art.Dot(28.6, 11.6, 1.7), Colors.White); a.Fill(Art.Dot(35.4, 11.6, 1.7), Colors.White); a.Fill(Art.Dot(28.6, 11, 0.9), a.Edge); a.Fill(Art.Dot(35.4, 11, 0.9), a.Edge); }
        public override void Stretch(Art a, params double[] turns) { Color[] c = { C(0xFF8A3D), a.Main, coral, sand }; int i = 0; foreach (var t in turns) foreach (var s in new[] { 0, 180 }) { var one = c[i++ % 4]; a.Turn(t + s, 32, 32, () => Fish(a, one)); } a.Line(Art.Dot(32, 32, 3), a.Edge, 3.6); a.Fill(Art.Dot(32, 32, 3.4), a.Glow); }
        public override void Up(Art a)
        {
            var g = C(0x58B86A); Obj(a, G("M32,3.4 C38,5 39,12 36,18 L28,18 C25,12 26,5 32,3.4 Z"), g, G("M19,23 C10,17 4,23 5,31 C10,28 16,31 20,33 Z"), g, G("M45,23 C54,17 60,23 59,31 C54,28 48,31 44,33 Z"), g, G("M20,44 C13,46 12,54 16,58 C21,56 25,54 27,50 Z"), g, G("M44,44 C51,46 52,54 48,58 C43,56 39,54 37,50 Z"), g, Art.Dot(32, 34, 15.4, 18.4), C(0xA9763C));
            a.Line(Art.Star(32, 34, 8, 6.9, 3, 0), Art.Dark(C(0xA9763C), 0.45), 1.7); a.Line(G("M32,26 L32,16.6 M39,30 L46,26 M39,38 L46,42 M32,42 L32,51.4 M25,38 L18,42 M25,30 L18,26"), Art.Dark(C(0xA9763C), 0.45), 1.7); a.Fill(Art.Dot(29, 9, 1.3), a.Edge); a.Fill(Art.Dot(35, 9, 1.3), a.Edge);
        }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Obj(a, Shapes.Question, coral);
            else if (what == "pin") { Obj(a, G("M47,61 L35,49 C32,38 40,34 47,34 C54,34 62,38 59,49 Z"), C(0xFFB3C7)); a.Line(G("M47,59 L47,38 M45,58 L39,41 M49,58 L55,41"), Art.Dark(C(0xFFB3C7), 0.35), 1.4); }
            else { Obj(a, Art.Box(36, 55, 22, 7, 2), Art.Dark(sand, 0.2), Art.Dot(47, 46.6, 12, 12), sand); a.Line(Art.Dot(47, 46.4, 7), a.Edge, 3.4); a.Fill(Art.Dot(47, 46.4, 7), Art.Grad(41, 40, 53, 53, C(0xBFF3FF), a.Main)); a.Line(G("M43.4,45 Q44,42.6 46.4,42"), Colors.White, 1.8); foreach (var x in new[] { 39, 47, 55 }) a.Fill(Art.Dot(x, 58.6, 1.2), a.Edge); }
        }
    }
}
