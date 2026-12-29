using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Vitra.Pointers
{
    /// <summary>
    /// Pixel art made from shapes: each cell takes the color of the shape over its center, and the
    /// outline goes around them, so it is sharp at any size.
    /// </summary>
    public abstract class Dotted : Family
    {
        protected sealed class L { public Geometry G; public Color C; public bool Bare; }
        protected sealed class Set : List<L>
        {
            public Set Add(Geometry g, uint c) { Add(new L { G = g, C = Art.Rgb(c) }); return this; }
            public Set Add(Geometry g, Color c) { Add(new L { G = g, C = c }); return this; }
            /// <summary>Without an outline: light, sparks.</summary>
            public Set Bare(Geometry g, uint c) { Add(new L { G = g, C = Art.Rgb(c), Bare = true }); return this; }
        }
        protected Dotted() { Group = "theme"; Compact = 0.66; Left = "pixels"; Right = "stars"; Trail = "pixels"; BusyFrames = 24; }
        protected static Geometry G(string s) { return Art.G(s); }
        /// <summary>From standing up, its tip at 0, 0, to leaning as a pointer.</summary>
        protected static Geometry T(Geometry g) { return Art.Move(g, 6, 5, -40, 1, 0, 0); }
        protected static Geometry On(Geometry g, double x, double y, double s = 1, double turn = 0) { return Art.Move(g, x, y, turn, s, 0, 0); }
        protected static Geometry Spin(Geometry g, double turn) { return Art.Move(g, 0, 0, turn); }
        protected static Geometry Sq(double x, double y, double w, double h) { return Art.Box(x, y, w, h); }

        protected abstract Set Make(Role r, double t, double click);
        protected abstract Set Sign(string what);
        public override void Body(Art a, Geometry g, bool small) { }
        public override void Arrow(Art a) { }
        public override void Busy(Art a) { }
        protected virtual Color Paint(Art a, Color c) { return c; }

        static Set Fit(Set s, double k, double x, double y) { var r = new Set(); foreach (var l in s) r.Add(new L { G = On(l.G, x, y, k), C = l.C, Bare = l.Bare }); return r; }

        public override void Paint(Art a, Role r)
        {
            double p = a.P; Set s;
            if (r == Role.AppStarting) { s = Fit(Make(Role.Arrow, 0, -1), Compact, 6 * (1 - Compact), 5 * (1 - Compact)); s.AddRange(Fit(Make(Role.Wait, a.T, -1), 0.52, 30, 30)); }
            else if (r == Role.Help || r == Role.Pin || r == Role.Person) { s = Fit(Make(Role.Arrow, 0, -1), Compact, 6 * (1 - Compact), 5 * (1 - Compact)); s.AddRange(Sign(r == Role.Help ? "help" : r == Role.Pin ? "pin" : "person")); }
            else s = Make(r, a.T, p);
            if (p >= 0) { double k = 1 - a.Hit * 0.14; Point tip = Aim(r); a.Scale(k, k, tip.X, tip.Y, () => Cells(a, s)); } else Cells(a, s);
        }

        void Cells(Art a, Set all)
        {
            int px = Math.Max(1, (int)Math.Round(a.Pixels / 19.0)), n = (a.Pixels + px - 1) / px; double u = px * 64.0 / a.Pixels;
            var c = new Color[n, n]; var bounds = all.Select(l => l.G.Bounds).ToArray(); var full = new bool[n, n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    var p = new Point((x + 0.5) * u, (y + 0.5) * u);
                    for (int i = all.Count - 1; i >= 0; i--) if (bounds[i].Contains(p) && all[i].G.FillContains(p, 0.1, ToleranceType.Absolute)) { c[x, y] = Paint(a, all[i].C); full[x, y] = !all[i].Bare; break; }
                }
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    Color k = c[x, y];
                    if (!full[x, y] && (x > 0 && full[x - 1, y] || y > 0 && full[x, y - 1] || x < n - 1 && full[x + 1, y] || y < n - 1 && full[x, y + 1])) k = a.Edge;
                    if (k.A == 0) continue; a.D.DrawRectangle(Art.B(k), null, new Rect(x * u, y * u, u, u));
                }
        }

        protected static Set Arrows(double[] turns, Geometry head, uint c, uint light, Geometry shaft, uint wood)
        {
            var s = new Set(); foreach (var t in turns) s.Add(Spin(shaft, t), wood); foreach (var t in turns) foreach (var d in new[] { 0, 180 }) { s.Add(Spin(head, t + d), c); s.Add(Spin(Art.Both(head, Sq(0, 0, 32, 64)), t + d), light); } return s;
        }
        protected static double[] Turns(Role r) { switch (r) { case Role.SizeNS: return new double[] { 0 }; case Role.SizeWE: return new double[] { 90 }; case Role.SizeNWSE: return new double[] { 135 }; case Role.SizeNESW: return new double[] { 45 }; default: return new double[] { 0, 90 }; } }
        protected static readonly Geometry Head8 = Art.Poly(0, 32, 5, 46, 20, 18, 20), Shaft8 = Art.Box(28.4, 15, 7.2, 34), Mark8 = Art.Plus(Art.Box(37, 31, 18, 6), Art.Box(37, 31, 6.6, 12), Art.Box(50, 31, 7, 14), Art.Box(43.6, 42, 11, 6), Art.Box(43.6, 42, 7, 9), Art.Box(43.6, 54.6, 7, 6.6));
        static readonly Geometry hand = Art.Plus(Art.Box(20, 5, 7.4, 34), Art.Box(27, 23, 7.4, 16), Art.Box(34, 26, 7.4, 14), Art.Box(41, 29, 7, 14), Art.Box(10, 32, 10, 8), Art.Box(14, 37, 34, 12), Art.Box(18, 48, 27, 6));
        protected static Set Glove(uint c, uint light, uint cuff) { return new Set().Add(hand, c).Add(Art.Box(20, 5, 3.4, 30), light).Add(Art.Box(16, 52, 32, 8), cuff).Add(Art.Plus(Art.Box(27, 27, 1.6, 12), Art.Box(34, 30, 1.6, 10), Art.Box(41, 33, 1.6, 9)), 0x14121F); }
        public override Point Aim(Role r) { return r == Role.Hand ? new Point(23, 4) : base.Aim(r); }
    }

    /// <summary>A dungeon to explore: a ruby dagger, a torch, a key, a chest and a slime.</summary>
    public sealed class Dungeon : Dotted
    {
        public Dungeon()
        {
            Key = "dungeon"; Name = new Words("8-bit Dungeon", "Masmorra 8-bit");
            Hint = new Words("A ruby blade, a key, a slime and a potion that bubbles, dot by dot", "Lâmina de rubi, chave, gosma e uma poção que borbulha, ponto a ponto");
            Main = Art.Rgb(0xE23B57); Edge = Art.Rgb(0x17121F); Glow = Art.Rgb(0xFFC83D); Left = "pixels"; Right = "coin"; Lively = false;
        }
        const uint steel = 0xB9C4D6, light = 0xF1F5FC, gold = 0xFFC83D, dark = 0xC98A1E, wood = 0x8A5230, ruby = 0xE23B57, blood = 0x9C2440, pink = 0xFF8FA0, green = 0x58C465, mint = 0xA8F0A0;
        static readonly Geometry blade = Art.Poly(0, 0, 0, 9, 11, 9, 32, -9, 32, -9, 11), guard = Art.Plus(Art.Box(-16, 31, 32, 6), Art.Box(-16, 27, 6, 6), Art.Box(10, 27, 6, 6)), grip = Art.Box(-3.4, 37, 6.8, 13), ball = Art.Box(-5, 49, 10, 8);
        protected override Color Paint(Art a, Color c) { return c == Art.Rgb(ruby) ? a.Main : c == Art.Rgb(gold) ? a.Glow : c; }
        protected override Set Make(Role r, double t, double click)
        {
            var s = new Set();
            switch (r)
            {
                case Role.Arrow: return s.Add(T(grip), wood).Add(T(ball), gold).Add(T(blade), ruby).Add(T(Art.Both(blade, Art.Box(-12, 0, 9, 40))), pink).Add(T(Art.Both(blade, Art.Box(4, 0, 9, 40))), blood).Add(T(guard), gold);
                case Role.Hand: return Glove(steel, light, wood).Add(Sq(16, 54.6, 32, 3.4), gold);
                case Role.Wait:
                    double lift = Math.Sin(t * 6.283) * 1.6; var glass = Art.Plus(Art.Dot(32, 40, 19, 18), Art.Box(25, 13, 14, 16)); s.Add(glass, 0xCFE9F5).Add(Art.Both(glass, Sq(8, 34 + lift, 48, 40)), ruby).Add(Art.Both(glass, Sq(8, 34 + lift, 48, 4)), pink).Add(Sq(23, 5, 18, 9), wood).Add(Sq(19, 32, 4, 8), 0xFFFFFF);
                    for (int i = 0; i < 3; i++) { double q = (t + i / 3.0) % 1; s.Add(Sq(22 + i * 8, 54 - q * 20, 4, 4), 0xFFC2CC); } return s;
                case Role.IBeam: return s.Add(Sq(28.6, 24, 6.8, 34), gold).Add(Art.Minus(Art.Box(20, 5, 24, 21), Art.Box(27, 11, 10, 9)), gold).Add(Sq(35, 45, 8, 5), gold).Add(Sq(35, 53, 8, 5), gold).Add(Sq(20, 5, 4, 18), 0xFFEBA0);
                case Role.Crosshair: for (int i = 0; i < 4; i++) { s.Add(Spin(Sq(28.8, 4, 6.4, 18), i * 90), steel); s.Add(Spin(Sq(28.8, 18, 6.4, 5), i * 90), ruby); } return s.Bare(Sq(30.4, 30.4, 3.4, 3.4), 0xFFFFFF);
                case Role.No: return s.Add(Art.Dot(32, 27, 23, 20), light).Add(Sq(20, 42, 24, 15), light).Add(Sq(18, 24, 10, 10), 0x17121F).Add(Sq(36, 24, 10, 10), 0x17121F).Bare(Sq(21, 27, 4, 4), ruby).Bare(Sq(39, 27, 4, 4), ruby).Add(Sq(30, 36, 4, 5), 0x17121F).Add(Sq(26, 49, 3.4, 9), 0x17121F).Add(Sq(34.6, 49, 3.4, 9), 0x17121F).Add(Sq(40, 10, 8, 10), steel);
                case Role.NWPen: return s.Add(Art.Poly(0, 14, 49, 22, 25, 56, 5, 53, 32, 30, 48), steel).Add(Art.Poly(0, 14, 49, 22, 25, 56, 5), light).Add(Art.Bar(18, 46, 44, 18, 3), 0x6D7890).Add(Art.Poly(0, 4, 60, 8, 48, 18, 55), wood);
                case Role.UpArrow: return s.Add(Sq(28.6, 22, 6.8, 38), wood).Add(Art.Poly(0, 32, 3, 44, 14, 32, 27, 20, 14), ruby).Add(Art.Poly(0, 32, 3, 32, 27, 20, 14), pink).Add(Sq(20, 24, 24, 5), gold).Add(Sq(28.6, 38, 6.8, 4), gold);
                default: return Arrows(Turns(r), Head8, steel, light, Shaft8, wood).Add(Sq(27, 27, 10, 10), r == Role.SizeAll ? ruby : gold);
            }
        }
        protected override Set Sign(string what)
        {
            var s = new Set();
            if (what == "help") return s.Add(Mark8, gold);
            if (what == "pin") return s.Add(Sq(31, 37, 30, 24), wood).Add(Sq(31, 37, 30, 9), 0xB4703F).Add(Sq(31, 45, 30, 3.4), gold).Add(Sq(42.6, 42, 7, 10), gold).Add(Sq(33, 37, 3.4, 24), dark).Add(Sq(55, 37, 3.4, 24), dark);
            return s.Add(Art.Plus(Art.Dot(46, 48, 14, 13), Art.Box(32, 48, 28, 13)), green).Add(Sq(36, 38, 7, 4), mint).Add(Sq(38, 46, 4, 7), 0x17121F).Add(Sq(49, 46, 4, 7), 0x17121F);
        }
    }

    /// <summary>A little witch's things: a crystal, a cauldron, a candle, a crow's feather, a toad.</summary>
    public sealed class Grimoire : Dotted
    {
        public Grimoire()
        {
            Key = "grimoire"; Name = new Words("Moon Grimoire", "Grimório da Lua");
            Hint = new Words("A moon crystal, a candle, a hat and a cauldron bubbling, in pixels", "Um cristal lunar, uma vela, um chapéu e o caldeirão fervendo, em pixels");
            Main = Art.Rgb(0x4CB8A4); Edge = Art.Rgb(0x16182E); Glow = Art.Rgb(0xFFD86B); Left = "stars"; Right = "bubbles"; Trail = "stardust"; Lively = true;
        }
        const uint teal = 0x4CB8A4, pale = 0xB5F2DE, deep = 0x2B6F7A, gold = 0xFFD86B, night = 0x3A3F6E, dusk = 0x5C63A3, iron = 0x2E3350, wood = 0x8B5A3C, cream = 0xFFF3DA, rose = 0xE8557F, leaf = 0x6FA84F;
        static readonly Geometry shard = Art.Poly(0, 0, 0, 10, 13, 10, 33, 0, 41, -10, 33, -10, 13), moon = Art.Minus(Art.Dot(0, 0, 9), Art.Dot(5, -3, 7.4));
        protected override Color Paint(Art a, Color c) { return c == Art.Rgb(teal) ? a.Main : c == Art.Rgb(gold) ? a.Glow : c; }
        static Geometry Spark(double x, double y) { return Art.Plus(Art.Box(x - 1.7, y - 5, 3.4, 10), Art.Box(x - 5, y - 1.7, 10, 3.4)); }
        protected override Set Make(Role r, double t, double click)
        {
            var s = new Set();
            switch (r)
            {
                case Role.Arrow:
                    s.Add(T(Art.Box(-3.4, 38, 6.8, 21)), wood).Add(T(shard), teal).Add(T(Art.Both(shard, Art.Box(-12, 0, 9, 42))), pale).Add(T(Art.Both(shard, Art.Box(4, 0, 9, 42))), deep).Add(T(Art.Box(-9, 36, 18, 5.4)), gold);
                    if (t < 0.4 || click >= 0) s.Bare(Spark(43, 12), gold); else if (t < 0.75) s.Bare(Spark(12, 46), gold); return s;
                case Role.Hand: return Glove(night, dusk, gold).Add(On(moon, 34, 45, 0.7), gold);
                case Role.Wait:
                    s.Add(Art.Plus(Art.Dot(32, 40, 23, 18), Art.Box(8, 26, 48, 7)), iron).Add(Sq(6, 24, 52, 7), 0x454C74).Add(Sq(15, 55, 7, 6), iron).Add(Sq(42, 55, 7, 6), iron).Add(Sq(12, 20, 40, 6), teal).Add(Sq(14, 35, 5, 10), 0x5E6694).Add(On(moon, 34, 43, 0.8), gold);
                    for (int i = 0; i < 4; i++) { double q = (t * 2 + i * 0.25) % 1; double b = 4 + (i % 2) * 3; if (q < 0.86) s.Add(Sq(15 + i * 10, 18 - q * 14, b, b), q > 0.6 ? pale : teal); } return s;
                case Role.IBeam: return s.Add(Sq(27, 21, 10, 30), cream).Add(Sq(27, 21, 3.4, 18), 0xFFFFFF).Add(Sq(33.6, 25, 3.4, 12), 0xE4CDA5).Add(Sq(20, 51, 24, 7), gold).Bare(Art.Poly(0, 32, 4, 37.6, 14, 32, 20, 26.4, 14), 0xFF9A3D).Bare(Sq(30.2, 12, 3.6, 6), 0xFFF3A8);
                case Role.Crosshair: for (int i = 0; i < 4; i++) { s.Add(Spin(Art.Poly(0, 32, 3, 36.4, 22, 27.6, 22), i * 90), gold); s.Add(Spin(Sq(29, 19, 6, 4), i * 90), teal); } return s.Bare(Sq(30.4, 30.4, 3.4, 3.4), 0xFFFFFF);
                case Role.No:
                    s.Add(Art.Plus(Art.Dot(32, 24, 25, 17), Art.Box(7, 22, 50, 11)), rose).Add(Sq(22, 33, 20, 25), cream).Add(Sq(14, 16, 9, 8), cream).Add(Sq(34, 11, 9, 7), cream).Add(Sq(44, 22, 7, 7), cream).Add(Sq(25, 39, 5, 5), 0x16182E).Add(Sq(34, 39, 5, 5), 0x16182E); return s.Add(Sq(28, 49, 8, 3.4), 0x16182E);
                case Role.NWPen: return s.Add(Art.Poly(0, 14, 49, 22, 25, 56, 5, 53, 32, 30, 48), night).Add(Art.Poly(0, 14, 49, 22, 25, 56, 5), dusk).Add(Art.Bar(18, 46, 44, 18, 3), pale).Add(Art.Poly(0, 4, 60, 8, 48, 18, 55), gold);
                case Role.UpArrow: return s.Add(Sq(29, 5, 6, 36), wood).Add(Art.Poly(0, 23, 38, 41, 38, 47, 60, 17, 60), 0xD9A24A).Add(Sq(23, 36, 18, 5), rose).Add(Sq(27, 44, 3.4, 16), 0xA8742C).Add(Sq(35, 44, 3.4, 16), 0xA8742C).Add(Art.Poly(0, 32, 3, 39, 12, 25, 12), teal);
                default: return Arrows(Turns(r), Head8, teal, pale, Shaft8, night).Add(r == Role.SizeAll ? Art.Dot(32, 32, 8) : Sq(27, 27, 10, 10), gold);
            }
        }
        protected override Set Sign(string what)
        {
            var s = new Set();
            if (what == "help") return s.Add(Mark8, gold);
            if (what == "pin") return s.Add(Sq(29, 52, 34, 8), night).Add(Art.Poly(0, 35, 54, 40, 36, 54, 27, 53, 38, 58, 54), night).Add(Sq(36.6, 47, 19, 5), gold).Add(Sq(42, 38, 3.4, 9), dusk);
            return s.Add(Art.Plus(Art.Dot(46, 51, 16, 10), Art.Dot(38, 41, 5.6), Art.Dot(54, 41, 5.6)), leaf).Add(Sq(36, 39, 4, 5), 0x16182E).Add(Sq(52, 39, 4, 5), 0x16182E).Add(Sq(37, 52, 18, 3.4), 0x2F5A32);
        }
    }
}
