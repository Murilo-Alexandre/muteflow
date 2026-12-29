using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Vitra.Pointers
{
    /// <summary>Small, black and round, in a white outline. The waiting pebbles chase each other.</summary>
    public sealed class Pebble : Family
    {
        public Pebble()
        {
            Key = "pebble"; Group = "minimal"; Name = new Words("Midnight Pebble", "Seixo Noturno");
            Hint = new Words("Compact and round, black with a white outline", "Compacto e redondo, preto com contorno branco");
            Main = Art.Rgb(0x0A0B0F); Edge = Art.Rgb(0xFFFFFF); Glow = Art.Rgb(0x8ECAFF); Left = "ripple"; Right = "ring"; Trail = "dots";
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double w = small ? 4.2 : 5;
            a.Shadow(g, 1, w); a.Line(g, a.Edge, w); a.Fill(g, a.Main);
            a.Inner(g, Art.Light(a.Main, 0.5), 2.2, 0.5, 0.6, 1.2);
        }
        // Drawn by hand: a blade without a stem, its sides a little bent, its corners round.
        static readonly Geometry shape = Art.G("M10,7 C6,4 4,7 5,13 L8,49 C8.5,56 14,58 18,52 L29,37 Q31,34 35,34 L51,31 C58,30 59,25 53,21 Z");
        public override void Arrow(Art a)
        {
            a.Shadow(shape, 1, 4.6); a.Fill(shape, a.Main);
            a.Line(Art.G("M11,12 L47,25.5"), Art.A(Art.Light(a.Main, 1), 0.12), 1.3);
            a.Line(shape, a.Edge, 4.6);
        }
        public override void Busy(Art a)
        {
            for (int i = 0; i < 3; i++)
            {
                // Each one runs, and waits for the others.
                double t = (a.T + i / 3.0) % 1, turn = (t < 0.5 ? 2 * t * t : 1 - Math.Pow(-2 * t + 2, 2) / 2) * 360, fast = Math.Sin(t * Math.PI);
                a.Turn(turn, 32, 32, () => Body(a, Art.Bar(32 - fast * 7, 14, 32, 14 - fast * 0.5, 9), true));
            }
        }
        public override void Beam(Art a) { Body(a, Art.Plus(Art.Bar(32, 10, 32, 54, 5.6), Art.Bar(27, 9, 37, 9, 5), Art.Bar(27, 55, 37, 55, 5)), false); }
    }

    /// <summary>White, thick and soft like glazed porcelain, in a blue outline.</summary>
    public sealed class Porcelain : Family
    {
        public Porcelain()
        {
            Key = "porcelain"; Group = "solid"; Name = new Words("Porcelain", "Porcelana");
            Hint = new Words("White 3D volume with a blue outline", "Volume 3D branco com contorno azul");
            Main = Art.Rgb(0xFCFCFE); Edge = Art.Rgb(0x4C68E0); Glow = Art.Rgb(0x7C98FF); Left = "ring"; Right = "bubbles"; Trail = "dots";
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double w = small ? 4 : 5.4;
            a.Shadow(g, 1.1, w);
            a.Line(g, Art.Grad(10, 4, 50, 60, Art.Light(a.Edge, 0.3), a.Edge, Art.Dark(a.Edge, 0.2)), w);
            a.Fill(g, Art.Grad(8, 4, 48, 60, a.Main, Art.Mix(a.Main, Art.Rgb(0xD9DCE6), 0.7)));
            double k = small ? 0.6 : 1;
            a.Inner(g, Art.Rgb(0x7F879C), 5 * k, 0.75, -2.4 * k, -2.8 * k);
            a.Inner(g, Colors.White, 2.6 * k, 1, 1.4 * k, 1.8 * k);
        }
        public override void Arrow(Art a) { Body(a, Shapes.Classic, false); }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1.05), false); a.Line(Shapes.HandLines, Art.Rgb(0x9AA2B6), 1.4); }
        public override void Busy(Art a)
        {
            var ring = Art.Minus(Art.Ring(32, 32, 17, 11), Art.Poly(0, 32, 32, 26, 0, 58, 6, 54, 26));
            a.Turn(a.T * 360, 32, 32, () => Body(a, Art.Plus(ring, Art.Dot(Art.On(32, 32, 17, 74).X, Art.On(32, 32, 17, 74).Y, 5.5), Art.Dot(Art.On(32, 32, 17, -8).X, Art.On(32, 32, 17, -8).Y, 5.5)), false));
        }
        public override double Shaft { get { return 8; } }
    }

    /// <summary>A drop of glass: it bends what it is made of, and shakes when it clicks.</summary>
    public sealed class LiquidGlass : Family
    {
        public LiquidGlass()
        {
            Key = "liquid"; Group = "glass"; Name = new Words("Liquid Glass", "Vidro Líquido");
            Hint = new Words("A clear drop with light on its rim. It wobbles when it clicks", "Uma gota transparente com luz na borda. Balança ao clicar");
            Main = Art.Rgb(0xBFE6FF); Edge = Art.Rgb(0xFFFFFF); Glow = Art.Rgb(0x73DDFF); Left = "wave"; Right = "bubbles"; Trail = "bubbles";
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.62 : 1;
            if (a.P >= 0)
            {
                double amp = 4.2 * Math.Exp(-2.6 * a.P) * Math.Sin(a.P * Math.PI) * k, ph = a.P * 15;
                g = Art.Warp(g, p => { double far = Math.Min(1, (p - new Point(6, 5)).Length / 22); return new Point(p.X + Math.Sin(p.Y * 0.21 - ph) * amp * far, p.Y + Math.Sin(p.X * 0.23 - ph) * amp * far); });
            }
            a.Shadow(g, 1.15);
            a.Line(g, Art.A(Art.Rgb(0x10253E), 0.62), 2.6 * k);      // readable on white
            a.Fill(g, Art.Grad(6, 4, 44, 58, Art.A(Art.Light(a.Main, 0.7), 0.62), Art.A(a.Main, 0.3), Art.A(Art.Mix(a.Main, a.Glow, 0.7), 0.55)));
            // The rim, as thick glass bends the light: warm on one side, cold on the other.
            a.Inner(g, Art.Rgb(0x6A4DFF), 5 * k, 0.42, -2 * k, -2.4 * k);
            a.Inner(g, Art.Rgb(0xFF7AC8), 2.8 * k, 0.3, -1.2 * k, -0.4 * k);
            a.Inner(g, a.Glow, 4.4 * k, 0.55, 1.6 * k, 2 * k);
            a.Inner(g, a.Edge, 2 * k, 1, 0.7 * k, 1.1 * k);
            a.Line(g, Art.Grad(6, 4, 46, 58, Art.A(a.Edge, 1), Art.A(a.Edge, 0.35), Art.A(a.Edge, 0.95)), 1.15 * k);
        }
        static readonly Geometry shape = Art.Poly(new[] { 5.0, 8, 9, 8 }, 5, 3.5, 56, 30, 30, 37, 12, 59);
        public override void Arrow(Art a)
        {
            Body(a, shape, false);
            double s = a.P < 0 ? 0 : a.Hit * 2;
            a.Fill(Art.Dot(14.5 + s, 15 + s, 2.6, 4.4), Art.A(Colors.White, 0.85));
            a.Fill(Art.Dot(18.6 + s, 23.5 + s, 1.3), Art.A(Colors.White, 0.7));
        }
        public override void Busy(Art a)
        {
            double t = a.T * Math.PI * 2;
            var big = Art.Warp(Art.Ring(32, 32, 15, 10), p => { var v = p - new Point(32, 32); double an = Math.Atan2(v.Y, v.X); return new Point(32, 32) + v * (1 + 0.1 * Math.Sin(3 * an - t * 2) + 0.05 * Math.Sin(2 * an + t)); });
            Point d = Art.On(32, 32, 22, a.T * 360);
            Body(a, Art.Plus(big, Art.Dot(d.X, d.Y, 5.2)), false);
            Point h = Art.On(32, 32, 16, -40);
            a.Fill(Art.Dot(h.X, h.Y, 2.6), Art.A(Colors.White, 0.8));
        }
        public override double Shaft { get { return 9; } }
        public override Geometry Head { get { return Art.Poly(5, 32, 3, 47, 21, 17, 21); } }
        public override void React(Art a, Role r, Point tip, Action paint) { double h = a.Hit; a.Scale(1 - h * 0.2, 1 + h * 0.09, tip.X, tip.Y, paint); }
    }

    /// <summary>Bent glass tubes with gas inside.</summary>
    public sealed class NeonTube : Family
    {
        public NeonTube()
        {
            Key = "neon"; Group = "light"; Name = new Words("Neon Sign", "Letreiro Neon");
            Hint = new Words("Two lit tubes, like a shop sign at night", "Dois tubos acesos, como um letreiro à noite");
            Main = Art.Rgb(0xFF2FA8); Edge = Art.Rgb(0x25F4FF); Glow = Art.Rgb(0xFF2FA8); Left = "burst"; Right = "ring"; Trail = "ribbon"; Lively = true;
        }
        void Tube(Art a, Geometry line, Color c, double w, double on = 1)
        {
            a.Line(line, Art.A(Art.Rgb(0x0B0716), 0.72), w + 3.4);
            if (on < 0.5) { a.Line(line, Art.Dark(c, 0.62), w); return; }
            double f = 1 + a.Flash * 0.5;
            a.Halo(line, c, 5.5 * f, 0.95 * on * f);
            a.Line(line, c, w); a.Line(line, Art.Light(c, 0.72), w * 0.52); a.Line(line, Colors.White, w * 0.24);
        }
        public override void Body(Art a, Geometry g, bool small) { a.Fill(g, Art.A(Art.Rgb(0x140A24), 0.62)); Tube(a, g, a.Main, small ? 2 : 2.6); }
        static readonly Geometry dark = Art.Poly(new[] { 3.0, 4, 3, 4 }, 6, 5, 53, 30, 29, 36, 12, 57);
        static readonly Geometry outer = Art.G("M29.5,36 L51,31 Q55,29.6 51.5,27.4 L10,6.6 Q6,5 6.3,9 L10.6,54 Q11.4,58 14,54.6 L24.4,42");
        static readonly Geometry inner = Art.G("M14.5,17 L16.6,38 M19.5,18.4 L35.5,26.4");
        public override void Arrow(Art a)
        {
            a.Fill(dark, Art.A(Art.Rgb(0x140A24), 0.6));
            // The inner tube fails now and then.
            double t = a.T; bool off = t > 0.60 && t < 0.64 || t > 0.70 && t < 0.79;
            Tube(a, inner, a.Edge, 2.4, off ? 0 : 1);
            Tube(a, outer, a.Main, 2.8);
        }
        static readonly Geometry hand = Art.G("M20,40 L20,9 Q20,4.5 24,4.5 Q28,4.5 28,9 L28,30 M28,24 Q36.5,20 36.5,28 L36.5,31 M36.5,27.5 Q45,23.5 45,31 L45,33 M45,30.5 Q53,28 53,36 L53,45 Q52,59 39,59 L32,59 Q24,59 19,50 L10,36.5 Q9,30 15,32.5 L20,38");
        public override void Hand(Art a) { a.Fill(hand, Art.A(Art.Rgb(0x140A24), 0.6)); Tube(a, hand, a.Main, 2.7); Tube(a, Art.G("M26,49 L44,49"), a.Edge, 2.4); }
        public override void Busy(Art a)
        {
            // The parts of the ring are lit in turn.
            for (int i = 0; i < 6; i++)
            {
                double far = ((a.T * 6 - i) % 6 + 6) % 6;
                Tube(a, Art.Arc(32, 32, 19, i * 60 + 8, 42), i % 2 == 0 ? a.Main : a.Edge, 3.2, far < 3 ? 1 - far * 0.13 : 0);
            }
        }
        public override void Stretch(Art a, params double[] turns)
        {
            foreach (var t in turns) a.Turn(t, 32, 32, () => { Tube(a, Art.G("M32,13 L32,51"), a.Edge, 2.4); Tube(a, Art.G("M21,17 L32,6 L43,17 M21,47 L32,58 L43,47"), a.Main, 2.8); });
        }
        public override void Beam(Art a) { Tube(a, Art.G("M32,12 L32,52"), a.Edge, 2.6); Tube(a, Art.G("M23,7 Q32,7 32,12 Q32,7 41,7 M23,57 Q32,57 32,52 Q32,57 41,57"), a.Main, 2.6); }
        public override void Cross(Art a) { Tube(a, Art.G("M32,5 L32,23 M32,41 L32,59 M5,32 L23,32 M41,32 L59,32"), a.Edge, 2.4); Tube(a, Art.Dot(32, 32, 1.4), a.Main, 2); }
        public override void No(Art a) { Tube(a, Art.Dot(32, 32, 20), a.Main, 3.2); Tube(a, Art.G("M19,19 L45,45"), a.Edge, 3); }
        public override void Up(Art a) { Tube(a, Art.G("M32,14 L32,56"), a.Edge, 2.6); Tube(a, Art.G("M19,19 L32,6 L45,19"), a.Main, 2.8); }
        public override void Write(Art a) { a.Fill(Shapes.Pencil, Art.A(Art.Rgb(0x140A24), 0.6)); Tube(a, Art.G("M8,56 L12,42 L44,10 Q49,6 54,11 Q59,16 54.5,20.5 L22,52 Z"), a.Main, 2.6); Tube(a, Art.G("M37,18 L46,27"), a.Edge, 2.2); }
        public override void Mark(Art a, string what)
        {
            if (what == "help") Tube(a, Art.G("M40,42 Q41,35.5 47.5,35.5 Q54.5,36 54,42 Q53.6,46 48,49 L48,52 M48,58.6 L48,58.8"), a.Edge, 2.6);
            else if (what == "pin") { Tube(a, Art.G("M47,61 C41,54 37,50 37,44 A10,10 0 1 1 57,44 C57,50 53,54 47,61 Z"), a.Edge, 2.4); Tube(a, Art.Dot(47, 44, 2), a.Main, 2); }
            else { Tube(a, Art.Dot(47, 40, 4.6), a.Edge, 2.4); Tube(a, Art.G("M37,60 C37,47 57,47 57,60"), a.Edge, 2.4); }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { paint(); }
    }

    /// <summary>Polished steel, with the horizon in it.</summary>
    public sealed class Chrome : Family
    {
        public Chrome()
        {
            Key = "chrome"; Group = "metal"; Name = new Words("Liquid Chrome", "Cromo");
            Hint = new Words("A mirror blade with the sky and the ground on it", "Uma lâmina espelhada que reflete céu e chão");
            Main = Art.Rgb(0xDCE4EE); Edge = Art.Rgb(0x1A2230); Glow = Art.Rgb(0x9CC8FF); Left = "shock"; Right = "sparks"; Trail = "ribbon";
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            var b = g.Bounds; double k = small ? 0.6 : 1;
            a.Shadow(g, 1.2, 2); a.Line(g, a.Edge, 3 * k);
            Color hi = Art.Light(a.Main, 0.85), mid = Art.Dark(a.Main, 0.3), low = Art.Dark(a.Main, 0.68);
            var m = new LinearGradientBrush { MappingMode = BrushMappingMode.Absolute, StartPoint = new Point(b.Left + b.Width * 0.2, b.Top), EndPoint = new Point(b.Left + b.Width * 0.45, b.Bottom) };
            double[] at = { 0, 0.3, 0.47, 0.5, 0.62, 0.86, 1 }; Color[] c = { hi, Art.Mix(a.Main, a.Glow, 0.25), Colors.White, low, mid, hi, a.Main };
            for (int i = 0; i < at.Length; i++) m.GradientStops.Add(new GradientStop(c[i], at[i]));
            m.Freeze();
            a.Fill(g, m);
            a.Inner(g, Colors.White, 1.5 * k, 1, 0.7 * k, 0.9 * k); a.Inner(g, Art.Dark(a.Main, 0.75), 1.6 * k, 0.8, -0.8 * k, -0.9 * k);
        }
        static readonly Geometry shape = Art.Poly(new[] { 1.4, 1.2, 4, 1.2 }, 4.5, 3, 57, 27, 27, 31.5, 15, 60);
        public override void Arrow(Art a) { Body(a, shape, false); a.Line(Art.G("M6.5,5.5 L26,30.5"), Art.A(Art.Rgb(0x1A2230), 0.45), 1); a.Line(Art.G("M7.6,5 L27,29.6"), Art.A(Colors.White, 0.9), 0.9); }
        public override Geometry Head { get { return Shapes.HeadSharp; } }
        public override double Shaft { get { return 4.6; } }
        public override void Busy(Art a)
        {
            Body(a, Art.Ring(32, 32, 20, 7), false); a.Line(Art.Dot(32, 32, 20), Art.A(a.Edge, 0.55), 1.4);
            for (int i = 0; i < 5; i++)
            {
                double t = a.T * 360 + i * 26 + 10 * Math.Sin(a.T * Math.PI * 2 + i); Point p = Art.On(32, 32, 20, t); double r = 5.6 - i * 0.55;
                a.Fill(Art.Dot(p.X, p.Y, r + 0.9), a.Edge);
                a.Fill(Art.Dot(p.X, p.Y, r), Art.Radial(p.X - r * 0.35, p.Y - r * 0.4, r * 1.6, Colors.White, a.Main, Art.Dark(a.Main, 0.7)));
            }
        }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Turn(a.Hit * 9, tip.X, tip.Y, paint); if (a.Flash > 0.05) a.Fade(a.Flash, () => a.Line(Art.Star(tip.X + 5, tip.Y + 5, 13, 1.5, 4), Colors.White, 1.4)); }
    }

    /// <summary>A cut jewel: every facet has its own gold.</summary>
    public sealed class Jewel : Family
    {
        public Jewel()
        {
            Key = "jewel"; Group = "metal"; Name = new Words("Crown Jewel", "Joia da Coroa");
            Hint = new Words("Faceted gold with a set stone, and a coin that spins", "Ouro facetado com uma pedra cravada e uma moeda que gira");
            Main = Art.Rgb(0xF2B640); Edge = Art.Rgb(0x5A3206); Glow = Art.Rgb(0xE0234E); Left = "stars"; Right = "burst"; Trail = "stardust"; Still = 0.06;
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.62 : 1;
            a.Shadow(g, 1.1, 2); a.Line(g, a.Edge, 3.2 * k);
            a.Fill(g, Art.Grad(6, 6, 52, 56, Art.Light(a.Main, 0.75), a.Main, Art.Dark(a.Main, 0.32), Art.Light(a.Main, 0.35), Art.Dark(a.Main, 0.2)));
            a.Inner(g, Art.Light(a.Main, 0.85), 1.8 * k, 1, 0.9 * k, 1.1 * k); a.Inner(g, Art.Dark(a.Main, 0.55), 2 * k, 0.75, -1 * k, -1.2 * k);
        }
        void Facets(Art a, double[] xy, double[] shade)
        {
            for (int i = 0; i < shade.Length; i++)
            {
                var g = Art.Poly(0, xy.Skip(i * 6).Take(6).ToArray());
                Color c = shade[i] > 0 ? Art.Light(a.Main, shade[i]) : Art.Dark(a.Main, -shade[i]);
                a.Fill(g, c); a.Line(g, c, 0.35);
            }
        }
        void Stone(Art a, double x, double y, double r)
        {
            double f = a.Flash;
            if (f > 0) a.Halo(Art.Dot(x, y, r), a.Glow, 9 * f, 1.2 * f);
            a.Fill(Art.Dot(x, y, r + 1.5), a.Edge); a.Fill(Art.Dot(x, y, r + 0.7), Art.Light(a.Main, 0.6));
            a.Fill(Art.Dot(x, y, r), Art.Radial(x + r * 0.3, y + r * 0.5, r * 1.5, Art.Light(a.Glow, 0.45), a.Glow, Art.Dark(a.Glow, 0.5)));
            a.Fill(Art.Dot(x - r * 0.35, y - r * 0.4, r * 0.32, r * 0.24), Art.A(Colors.White, 0.95));
        }
        static readonly Geometry shape = Art.Poly(new[] { 1.0, 1.5, 1.5, 1.5 }, 5, 3.5, 55, 30, 29, 37, 12.5, 59);
        public override void Arrow(Art a)
        {
            a.Shadow(shape, 1.1, 2); a.Line(shape, a.Edge, 3.4); a.Fill(shape, a.Main);
            a.Clip(shape, () => Facets(a, new[] { 5, 3.5, 30, 17, 19, 22, 30, 17, 55, 30, 34, 27, 30, 17, 34, 27, 19, 22, 55, 30, 29, 37, 34, 27, 34, 27, 29, 37, 19, 22, 5, 3.5, 19, 22, 9, 32, 9, 32, 19, 22, 22, 38, 9, 32, 22, 38, 12.5, 59, 22, 38, 29, 37, 12.5, 59, 19, 22, 29, 37, 22, 38.0 },
                new[] { 0.72, 0.35, 0.1, -0.35, -0.12, 0.45, 0.2, -0.18, -0.48, -0.05 }));
            a.Line(shape, Art.A(Art.Light(a.Main, 0.9), 0.65), 0.7);
            Stone(a, 24.5, 26.5, 5);
        }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1), false); a.Line(Shapes.HandLines, Art.Dark(a.Main, 0.6), 1.3); Stone(a, 24, 25, 3.4); }
        public override Geometry Head { get { return Shapes.HeadSharp; } }
        public override void Stretch(Art a, params double[] turns) { base.Stretch(a, turns); Stone(a, 32, 32, 4.4); }
        public override void Beam(Art a) { base.Beam(a); Stone(a, 32, 8.5, 3); Stone(a, 32, 55.5, 3); }
        public override void Cross(Art a) { Body(a, Art.Star(32, 32, 28, 3.4, 4), true); a.Fill(Art.Dot(32, 32, 1.6), a.Edge); }
        public override void No(Art a) { base.No(a); foreach (int t in new[] { 45, 135, 225, 315 }) { Point p = Art.On(32, 32, 21, t); Stone(a, p.X, p.Y, 2.6); } }
        public override void Up(Art a) { base.Up(a); Stone(a, 32, 55, 3.6); }
        public override void Write(Art a) { base.Write(a); Stone(a, 47.5, 16.5, 3.6); }
        public override void Busy(Art a)
        {
            double c = Math.Cos(a.T * Math.PI * 2), w = Math.Max(0.09, Math.Abs(c)); bool back = c < 0;
            a.Scale(w, 1, 32, 32, () =>
            {
                a.Shadow(Art.Dot(32, 32, 22), 1); a.Fill(Art.Dot(32, 32, 23.4), a.Edge);
                a.Fill(Art.Dot(32, 32, 22), Art.Grad(14, 12, 50, 52, Art.Light(a.Main, 0.8), a.Main, Art.Dark(a.Main, 0.3), Art.Light(a.Main, 0.3)));
                a.Line(Art.Dot(32, 32, 17), Art.Dark(a.Main, 0.42), 1.6); a.Line(Art.Dot(32, 32, 16), Art.Light(a.Main, 0.7), 0.8);
                var s = back ? Art.Poly(1, 20, 26, 26, 31, 32, 21, 38, 31, 44, 26, 42, 41, 22, 41) : Art.Star(32, 32.5, 12, 5.2, 5, 0, 0.6);
                a.Fill(Art.Move(s, 0.8, 1), Art.Dark(a.Main, 0.5)); a.Fill(s, Art.Light(a.Main, 0.72));
            });
            double g = Math.Max(0, 1 - Math.Abs(a.T - 0.12) * 14);
            if (g > 0) a.Fill(Art.Star(43, 18, 9 * g, 1.3, 4), Colors.White);
        }
    }

    /// <summary>A sheet of paper, folded: two or three flat tones and nothing else.</summary>
    public sealed class Origami : Family
    {
        public Origami()
        {
            Key = "origami"; Group = "minimal"; Name = new Words("Origami", "Origami");
            Hint = new Words("Folded paper: a plane, a crane's wing and a pinwheel", "Papel dobrado: avião, dobras e um cata-vento");
            Main = Art.Rgb(0xFF5D5D); Edge = Art.Rgb(0xFFF6EC); Glow = Art.Rgb(0xFFB02E); Left = "confetti"; Right = "ripple"; Trail = "confetti";
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            var b = g.Bounds;
            a.Shadow(g, 1.2, 1.4); a.Line(g, Art.Dark(a.Main, 0.62), 2.6);
            a.Fill(g, a.Main);
            a.Clip(g, () => { a.Fill(Art.Poly(0, b.Left - 2, b.Bottom + 2, b.Right + 2, b.Bottom + 2, b.Right + 2, b.Top - 2), Art.Dark(a.Main, 0.24)); });
            a.Line(g, a.Edge, 1.1);
        }
        void Fold(Art a, Color c, params double[] xy) { var g = Art.Poly(0.4, xy); a.Line(g, c, 0.5); a.Fill(g, c); }
        public override void Arrow(Art a)
        {
            double f = a.Hit * 5; // the wings flap
            var all = Art.Plus(Art.Poly(0.6, 5, 4, 58, 24 - f, 31, 31), Art.Poly(0.6, 5, 4, 31, 31, 24 - f, 58), Art.Poly(0.6, 5, 4, 32, 31, 30, 45, 23.5, 36));
            a.Shadow(all, 1.3, 1); a.Line(all, Art.Dark(a.Main, 0.62), 2.8);
            Fold(a, Art.Dark(a.Main, 0.45), 5, 4, 32, 31, 30, 45, 23.5, 36);
            Fold(a, Art.Light(a.Main, 0.26), 5, 4, 58, 24 - f, 31, 31);
            Fold(a, a.Main, 5, 4, 26.5, 32.5, 24 - f, 58);
            Fold(a, Art.Light(a.Main, 0.55), 5, 4, 58, 24 - f, 50, 25.5 - f * 0.8);
            a.Line(Art.G("M5,4 L31,31"), a.Edge, 0.9);
        }
        public override void Hand(Art a)
        {
            var g = Art.Poly(1.2, 20, 6, 26, 4, 29, 24, 50, 27, 55, 42, 47, 60, 26, 60, 9, 37, 14, 31, 21, 36);
            a.Shadow(g, 1.2, 1); a.Line(g, Art.Dark(a.Main, 0.62), 2.8); a.Fill(g, a.Main);
            a.Clip(g, () =>
            {
                Fold(a, Art.Light(a.Main, 0.5), 20, 6, 26, 4, 25, 40, 21, 36); Fold(a, Art.Light(a.Main, 0.2), 29, 24, 50, 27, 25, 40);
                Fold(a, Art.Dark(a.Main, 0.22), 50, 27, 55, 42, 47, 60, 25, 40); Fold(a, Art.Dark(a.Main, 0.4), 9, 37, 14, 31, 25, 40, 26, 60);
            });
            a.Line(g, a.Edge, 0.9);
        }
        public override Geometry Head { get { return Shapes.HeadSharp; } }
        public override void Stretch(Art a, params double[] turns)
        {
            var rays = turns.SelectMany(t => new[] { t, t + 180 }).ToArray();
            var all = Art.Plus(rays.Select(t => Art.Move(Art.Poly(0.5, 32, 3, 45, 22, 36, 20, 34, 32, 30, 32, 28, 20, 19, 22), 0, 0, t)).ToArray());
            a.Shadow(all, 1.1, 1); a.Line(all, Art.Dark(a.Main, 0.62), 2.8);
            foreach (var t in rays) a.Turn(t, 32, 32, () => { Fold(a, Art.Light(a.Main, 0.35), 32, 3, 32, 32, 30, 32, 28, 20, 19, 22); Fold(a, Art.Dark(a.Main, 0.2), 32, 3, 45, 22, 36, 20, 34, 32, 32, 32); });
            Fold(a, a.Glow, 32, 27.5, 36.5, 32, 32, 36.5, 27.5, 32);
        }
        public override void Busy(Art a)
        {
            a.Turn(a.T * 360, 32, 32, () =>
            {
                Color[] c = { a.Main, a.Glow, Art.Mix(a.Main, Art.Rgb(0x3E7BFF), 0.85), Art.Mix(a.Glow, Art.Rgb(0x2EC48D), 0.85) };
                for (int i = 0; i < 4; i++) { var g = Art.Move(Art.Poly(0.8, 32, 32, 32, 7, 54, 10), 0, 0, i * 90); a.Shadow(g, 0.7); a.Line(g, Art.Dark(c[i], 0.6), 2.4); }
                for (int i = 0; i < 4; i++) a.Turn(i * 90, 32, 32, () => { Fold(a, Art.Light(c[i], 0.3), 32, 32, 32, 7, 54, 10); Fold(a, Art.Dark(c[i], 0.25), 32, 32, 54, 10, 43, 21, 38, 29); });
                a.Fill(Art.Dot(32, 32, 3), a.Edge);
            });
        }
        public override double Shaft { get { return 5; } }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Turn(r == Role.Arrow ? 0 : -a.Hit * 8, tip.X, tip.Y, paint); }
    }

    /// <summary>Shards of ice, almost transparent, and a snowflake that grows.</summary>
    public sealed class Frost : Family
    {
        public Frost()
        {
            Key = "frost"; Group = "glass"; Name = new Words("Frost Shard", "Lasca de Gelo");
            Hint = new Words("Sharp ice with cold light in it. The snowflake grows while you wait", "Gelo afiado com luz fria. O floco cresce enquanto você espera");
            Main = Art.Rgb(0x7FD0FF); Edge = Art.Rgb(0xF2FCFF); Glow = Art.Rgb(0x4FB4FF); Left = "shards"; Right = "snow"; Trail = "snow"; Still = 0.7;
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.62 : 1; var b = g.Bounds;
            a.Shadow(g, 1); a.Line(g, Art.Rgb(0x0F3D66), 2.8 * k);
            a.Fill(g, Art.Grad(b.Left, b.Top, b.Right, b.Bottom, Art.A(Art.Light(a.Main, 0.75), 0.95), Art.A(a.Main, 0.78), Art.A(Art.Dark(a.Main, 0.3), 0.85)));
            a.Clip(g, () => { for (double x = b.Left - b.Height; x < b.Right; x += 11 * k) a.Fill(Art.Poly(0, x, b.Bottom, x + 4.5 * k, b.Bottom, x + b.Height * 0.8 + 4.5 * k, b.Top, x + b.Height * 0.8, b.Top), Art.A(Colors.White, 0.3)); });
            a.Line(g, a.Edge, 1.1 * k);
        }
        static readonly Geometry shape = Art.Poly(0.3, 4.5, 3, 38, 14.5, 58, 27, 37, 31.5, 41, 46, 28, 40, 18, 61, 10, 40);
        public override void Arrow(Art a)
        {
            a.Halo(shape, a.Glow, 3.4 + a.Flash * 1.4, 0.5 + a.Flash);
            a.Shadow(shape, 1); a.Line(shape, Art.Rgb(0x0F3D66), 2.8); a.Fill(shape, Art.A(a.Main, 0.72));
            Action<double, uint, double[]> f = (o, c, p) => a.Fill(Art.Poly(0, p), Art.A(Art.Rgb(c), o));
            a.Clip(shape, () =>
            {
                f(0.8, 0xF4FCFF, new double[] { 4.5, 3, 38, 14.5, 24, 22 }); f(0.55, 0xBCE8FF, new double[] { 38, 14.5, 58, 27, 37, 31.5, 24, 22 }); f(0.65, 0x3F9FE0, new double[] { 58, 27, 37, 31.5, 29, 26.0 });
                f(0.5, 0x2B7FC4, new double[] { 37, 31.5, 41, 46, 28, 40, 24, 22 }); f(0.75, 0xDDF5FF, new double[] { 4.5, 3, 24, 22, 10, 40 }); f(0.6, 0x5DB9F2, new double[] { 10, 40, 24, 22, 28, 40, 18, 61 }); f(0.55, 0x226FB0, new double[] { 28, 40, 18, 61, 16, 45.0 });
            });
            a.Line(Art.G("M4.5,3 L24,22 L37,31.5 M24,22 L28,40 M24,22 L38,14.5 M24,22 L10,40"), Art.A(Colors.White, 0.75), 0.8); a.Line(shape, a.Edge, 1.1);
        }
        public override Geometry Head { get { return Art.Poly(0.3, 32, 2.5, 42, 19, 37, 17.5, 36, 24, 28, 24, 27, 17.5, 22, 19); } }
        public override double Shaft { get { return 4; } }
        Geometry Flake(double grow)
        {
            var g = new System.Text.StringBuilder(); var ci = System.Globalization.CultureInfo.InvariantCulture;
            for (int i = 0; i < 6; i++)
            {
                double len = 22 * Math.Min(1, grow * 1.7); Point e = Art.On(32, 32, len, i * 60);
                g.AppendFormat(ci, "M32,32 L{0:0.##},{1:0.##} ", e.X, e.Y);
                foreach (var at in new[] { 0.46, 0.76 })
                {
                    double s = Math.Max(0, Math.Min(1, grow * 1.7 - at)) * (at < 0.6 ? 11 : 8); if (s < 0.4 || at * 22 > len) continue;
                    Point p = Art.On(32, 32, 22 * at, i * 60), l = Art.On(p.X, p.Y, s, i * 60 - 52), r = Art.On(p.X, p.Y, s, i * 60 + 52);
                    g.AppendFormat(ci, "M{0:0.##},{1:0.##} L{2:0.##},{3:0.##} L{4:0.##},{5:0.##} ", l.X, l.Y, p.X, p.Y, r.X, r.Y);
                }
            }
            return Geometry.Parse(g.ToString());
        }
        void Snow(Art a, double grow, double turn)
        {
            var g = Flake(grow);
            a.Turn(turn, 32, 32, () => { a.Line(g, Art.Rgb(0x0F3D66), 5.4); a.Halo(g, a.Glow, 4, 0.35); a.Line(g, a.Main, 3); a.Line(g, a.Edge, 1.5); });
        }
        public override void Busy(Art a) { double t = a.T; Snow(a, t < 0.62 ? 0.12 + t / 0.62 * 0.98 : t < 0.86 ? 1.1 : 1.1 - (t - 0.86) / 0.14 * 0.98, 60 * t); }
        public override void Cross(Art a) { Body(a, Art.Star(32, 32, 28, 2.4, 4), true); a.Fill(Art.Dot(32, 32, 1.4), Art.Rgb(0x0F3D66)); }
        public override void React(Art a, Role r, Point tip, Action paint) { a.Shift(a.Hit * 1.6 * Math.Cos(a.P * 40), a.Hit * 1.6, paint); }
    }
}
