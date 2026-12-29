using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Vitra.Pointers
{
    /// <summary>A themed collection: each state is another character or object of the same world.</summary>
    public abstract class Cast : Family
    {
        protected Cast() { Group = "theme"; Compact = 0.7; }
        protected static Color C(uint v) { return Art.Rgb(v); }
        protected static Geometry G(string s) { return Art.G(s); }

        /// <summary>Parts with one outline around them all: shape, color, shape, color…</summary>
        protected void Obj(Art a, params object[] p)
        {
            for (int i = 0; i < p.Length; i += 2) a.Shadow((Geometry)p[i], 0.45, 2);
            for (int i = 0; i < p.Length; i += 2) a.Line((Geometry)p[i], a.Edge, 4.4);
            for (int i = 0; i < p.Length; i += 2) Part(a, (Geometry)p[i], (Color)p[i + 1]);
        }
        protected void Part(Art a, Geometry g, Color c)
        {
            var b = g.Bounds; a.Line(g, a.Edge, 1.8);
            a.Fill(g, Art.Grad(b.Left, b.Top, b.Right, b.Bottom, Art.Light(c, 0.26), c, Art.Dark(c, 0.24)));
            a.Inner(g, Art.Light(c, 0.7), 1.2, 0.8, 0.8, 0.9);
        }
        /// <summary>Draws something that stands up, its tip at 0, 0, leaning as a pointer does.</summary>
        protected void Tip(Art a, double scale, Action paint, double turn = -40)
        {
            a.D.PushTransform(new TranslateTransform(6, 5)); a.D.PushTransform(new RotateTransform(turn)); a.D.PushTransform(new ScaleTransform(scale, scale));
            paint(); a.D.Pop(); a.D.Pop(); a.D.Pop();
        }
        /// <summary>The same half on both sides of each direction; it points up from the center.</summary>
        protected void Ends(Art a, double[] turns, Action half)
        {
            foreach (var t in turns) foreach (var side in new[] { 0, 180 }) a.Turn(t + side, 32, 32, half);
        }
        /// <summary>Two poses of a flame.</summary>
        protected void Fire(Art a, double x, double y, double s, double t)
        {
            double w = Math.Sin(t * Math.PI * 2) * 0.12;
            a.Shift(x, y, () => a.Scale(s * (1 - w), s * (1 + w), 0, 0, () =>
            {
                a.Halo(Art.Dot(0, -6, 3, 4), C(0xFF8A2A), 7, 0.8);
                a.Fill(G("M0,-17 C2,-11 8,-8 7,-1 C6,4 -6,4 -7,-1 C-7.6,-6 -2,-9 0,-17 Z"), C(0xFF6A1F));
                a.Fill(G("M0.6,-10 C2,-7 5,-4 4,0 C3,3 -3,3 -4,0 C-4.4,-4 0,-6 0.6,-10 Z"), C(0xFFD34D));
            }));
        }
        protected void Cuff(Art a, Color c, Color trim)
        {
            Obj(a, Art.Poly(2, 17, 51, 52, 51, 54, 61, 16, 61), c); a.Fill(Art.Box(18, 54.6, 34, 2.6, 1), trim);
        }
        protected void Fist(Art a, double chubby, Color c) { Obj(a, Shapes.Hand(chubby), c); a.Line(Shapes.HandLines, Art.A(a.Edge, 0.85), 1.5); }
        protected void Quill(Art a, Color c, Color tip)
        {
            Obj(a, G("M9,56 C10,34 26,12 57,6 C59,26 46,45 24,50 L14,53 Z"), c, Art.Poly(0.6, 6.4, 57.6, 9.4, 47.6, 15.6, 54), tip);
            a.Line(G("M13,51 C22,36 34,22 50,12"), Art.Light(c, 0.7), 1.5); a.Line(G("M25,45 L38,42 M33,35 L46,31 M21,38 L20,29 M30,27 L31,18"), Art.A(a.Edge, 0.5), 1.2);
        }
        protected void Eyes(Art a, double x, double y, double apart, double r, Color white, Color ink)
        {
            foreach (int i in new[] { -1, 1 }) { a.Fill(Art.Dot(x + i * apart, y, r, r * 1.2), white); a.Fill(Art.Dot(x + i * apart + r * 0.2, y + r * 0.15, r * 0.5, r * 0.62), ink); }
        }
        protected void Skull(Art a, double x, double y, double s, Color c)
        {
            var g = Art.Move(Art.Plus(Art.Dot(0, -2, 12, 11), Art.Box(-6.5, 4, 13, 9.5, 3)), x, y, 0, s, 0, 0); Obj(a, g, c);
            a.Shift(x, y, () => a.Scale(s, s, 0, 0, () => { a.Fill(Art.Dot(-4.8, -1, 3.3, 3.8), a.Edge); a.Fill(Art.Dot(4.8, -1, 3.3, 3.8), a.Edge); a.Fill(Art.Poly(0.4, 0, 3.4, 1.7, 6.6, -1.7, 6.6), a.Edge); a.Line(G("M-2.2,9.6 L-2.2,13 M2.2,9.6 L2.2,13"), a.Edge, 1.3); }));
        }
        /// <summary>A thin red ring with a slash, so what is forbidden shows behind it.</summary>
        protected void Ban(Art a, Color c)
        {
            var g = Art.Plus(Art.Ring(32, 32, 24.6, 5), Art.Bar(15.4, 15.4, 48.6, 48.6, 5)); a.Line(g, a.Edge, 3.2); a.Fill(g, Art.Grad(8, 8, 56, 56, Art.Light(c, 0.2), c)); a.Inner(g, Colors.White, 1, 0.6, 0.7, 0.8);
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.8 : 1; a.Shadow(g, 0.9, 2); a.Line(g, a.Edge, 4.4 * k); var b = g.Bounds;
            a.Fill(g, Art.Grad(b.Left, b.Top, b.Right, b.Bottom, Art.Light(a.Main, 0.3), a.Main, Art.Dark(a.Main, 0.25))); a.Inner(g, Art.Light(a.Main, 0.7), 1.3 * k, 0.85, 0.8 * k, 0.9 * k);
        }
        protected static double Wave(double t, double turns = 1) { return Math.Sin(t * Math.PI * 2 * turns); }
        protected static double Now(Art a, double until) { return a.P < 0 ? 0 : Math.Max(0, 1 - a.P / until); }
        protected void Glint(Art a, double x, double y, double r, Color c) { a.Halo(Art.Dot(x, y, r * 0.3), c, r, 0.7); a.Fill(Art.Star(x, y, r, r * 0.28, 4), Colors.White); }
    }
}
