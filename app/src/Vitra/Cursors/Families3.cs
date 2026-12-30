using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Vitra.Pointers
{
    /// <summary>Real pixels: a grid of 16, always in whole pixels of the screen.</summary>
    public sealed class Pixel : Family
    {
        public Pixel()
        {
            Key = "pixel"; Group = "retro"; Name = new Words("Pixel Quest", "Pixel Quest");
            Hint = new Words("Drawn dot by dot, always sharp. The hourglass really runs", "Desenhado ponto a ponto, sempre nítido. A ampulheta escorre de verdade");
            Main = Art.Rgb(0xFFFFFF); Edge = Art.Rgb(0x14121F); Glow = Art.Rgb(0xFFCC33); Left = "pixels"; Right = "coin"; Trail = "pixels"; BusyFrames = 20;
        }
        static readonly string[] arrow = { "##", "#w#", "#ww#", "#wwo#", "#wwoo#", "#wwooo#", "#wwoooo#", "#wwooooo#", "#wwoooooo#", "#wwooosss##", "#woo#so#", "#oo##oos#", "###  #os#", "#    #oos#", "      #os#", "       ##" };
        static readonly string[] hand = { "    ##", "   #ww#", "   #wo#", "   #wo#", "   #wo###", "   #wo#wo##", "   #wo#wo#w##", " ###wo#wo#wo#", "#ww#woooooooo#", "#wwowoooooooo#", " #wwooooooooo#", "  #wooooooos#", "  #wooooooos#", "   #wooooos#", "   #gggggggg#", "   ##########" };
        static readonly string[] beam = { "", "   ###  ###", "   #ww##ww#", "    ##ww##", "     #ww#", "     #ww#", "     #ww#", "     #ww#", "     #ww#", "     #ww#", "     #ww#", "     #ww#", "    ##ww##", "   #ww##ww#", "   ###  ###", "" };
        static readonly string[] no = { "    ########", "   #rrrrrrrr#", "  #rrrrrrrrrr#", " #rrr######rrr#", "#rrrr#    ##rrr#", "#rrrrr#     #rr#", "#rr#rrr#    #rr#", "#rr##rrr#   #rr#", "#rr# #rrr#  #rr#", "#rr#  #rrr# #rr#", "#rr#   #rrr##rr#", "#rrr#   #rrrrrr#", " #rrr######rrr#", "  #rrrrrrrrrr#", "   #rrrrrrrr#", "    ########" };
        static readonly string[] ns = { "       ##", "      #ww#", "     #wwoo#", "    #wwoooo#", "   #wwoooooo#", "   ####oo####", "      #wo#", "      #wo#", "      #wo#", "      #wo#", "   ####wo####", "   #wwoooooo#", "    #wwoooo#", "     #wooo#", "      #oo#", "       ##" };
        static readonly string[] nwse = { "########", "#wwwww#", "#woooo#", "#wooo#", "#wooo##", "#wo#oo##", "#w# #oo##", "##   #oo#   ##", "      #oo# #o#", "      ##oo#oo#", "       ##ooos#", "        #ooos#", "       #oooos#", "       #sssss#", "       ########", "" };
        static readonly string[] all = { "       ##", "      #ww#", "     #wwoo#", "     ##oo##", "   ## #wo# ##", "  #w# #wo# #o#", " #ww###wo###oo#", "#wwowwwwoooooos#", "#wwooooooooooos#", " #oo###oo###os#", "  #o# #wo# #s#", "   ## #wo# ##", "     ##oo##", "     #oooo#", "      #ss#", "       ##" };
        static readonly string[] cross = { "      ####", "      #ww#", "      #ww#", "      #ww#", "      #ww#", "      ####", "######    ######", "#wwww#    #wwww#", "#wwww#    #wwww#", "######    ######", "      ####", "      #ww#", "      #ww#", "      #ww#", "      #ww#", "      ####" };
        static readonly string[] up = { "       ##", "      #ww#", "     #wwoo#", "    #wwoooo#", "   #wwoooooo#", "  #wwoooooooo#", "  #####oo#####", "      #wo#", "      #wo#", "      #wo#", "      #wo#", "      #wo#", "      #wo#", "      #gg#", "      ####", "" };
        static readonly string[] pen = { "           ###", "          #rrr#", "         #grrrr#", "        #wggrrr#", "       #wwoggr#", "      #wwoosg#", "     #wwoos##", "    #wwoos#", "   #wwoos#", "  #wwoos#", " #gwoos#", " #ggos#", "#ggggs#", "#kgg##", "#kk#", "###" };
        static readonly string[] help = { " ######", "#gggggg#", "#gg##gg#", " ## #gg#", "   #gg#", "   #gg#", "    ##", "   #gg#", "    ##" };
        static readonly string[] pin = { "  ####", " #rrrr#", "#rrwwrr#", "#rrwwrr#", "#rrrrrr#", " #rrrr#", "  #rr#", "   ##" };
        static readonly string[] person = { "  ####", " #gggg#", " #gggg#", "  ####", " #oooo#", "#oooooo#", "#oooooo#", "########" };

        static double Cell(Art a) { return Math.Max(1, a.Pixels / 16) * 64.0 / a.Pixels; }
        void Map(Art a, string[] m, double col = 0, double row = 0, bool center = false, bool flip = false, bool turn = false)
        {
            double u = Cell(a), px = 64.0 / a.Pixels, off = center ? Math.Floor((a.Pixels - 16 * u / px) / 2) * px : 0; bool hot = a.P >= 0 && a.P < 0.3;
            for (int y = 0; y < m.Length; y++)
                for (int x = 0; x < m[y].Length; x++)
                {
                    char k = m[y][x]; if (k == ' ') continue;
                    Color c = k == '#' ? a.Edge : k == 'w' ? Art.Light(a.Main, 0.5) : k == 'o' ? a.Main == Colors.White ? Art.Rgb(0xE9ECF7) : a.Main : k == 's' ? Art.Mix(a.Main, a.Edge, 0.3) : k == 'g' ? a.Glow : k == 'r' ? Art.Rgb(0xF0414F) : k == 'k' ? Art.Rgb(0x3A3350) : Art.Mix(a.Glow, Colors.White, 0.5);
                    if (hot && k != '#') c = a.Glow;
                    double cx = turn ? y : x, cy = turn ? x : y; if (flip) cx = 15 - cx;
                    a.D.DrawRectangle(Art.B(c), null, new Rect(off + (col + cx) * u, off + (row + cy) * u, u, u));
                }
        }
        public override void Body(Art a, Geometry g, bool small) { a.Line(g, a.Edge, 4); a.Fill(g, a.Main); }
        public override void Arrow(Art a) { Map(a, arrow); }
        public override void Hand(Art a) { Map(a, hand); }
        public override void Beam(Art a) { Map(a, beam, 1, 0, true); }
        public override void No(Art a) { Map(a, no, 0, 0, true); }
        public override void Up(Art a) { Map(a, up, 0, 0, true); }
        public override void Cross(Art a) { Map(a, cross, 0, 0, true); }
        public override void Write(Art a) { double rows = Math.Floor(64 / Cell(a) + 0.01) - 16; Map(a, pen, 0, rows); }
        public override void Stretch(Art a, params double[] t)
        {
            if (t.Length > 1) Map(a, all, 0, 0, true); else if (t[0] == 0) Map(a, ns, 0, 0, true); else if (t[0] == 90) Map(a, ns, 0, 0, true, false, true); else Map(a, nwse, 0, 0, true, t[0] == 45);
        }
        public override void Beside(Art a, string what) { Map(a, arrow); Map(a, what == "help" ? help : what == "pin" ? pin : person, 8, what == "help" ? 0 : 8); }
        string[] Glass(double t)
        {
            // The sand: rows of the upper half empty as the lower half fills.
            var m = new[] { "##############", " #gggggggggg#", " ############", "  #        #", "  #        #", "  #        #", "   #      #", "    #    #", "    #    #", "   #      #", "  #        #", "  #        #", "  #        #", " ############", " #gggggggggg#", "##############" }.Select(s => s.ToCharArray()).ToArray();
            int gone = (int)(Math.Min(1, t / 0.85) * 5.99);
            int[] rows = { 3, 4, 5, 6, 7 };
            for (int i = 0; i < 5; i++) if (i >= gone) Row(m[rows[i]], 'y'); else Row(m[12 - i], 'y');
            if (gone < 5) for (int y = 8; y < 13; y++) if (m[y][6] == ' ') m[y][6] = 'y';
            return m.Select(r => new string(r)).ToArray();
        }
        static void Row(char[] r, char c) { int f = Array.IndexOf(r, '#'), l = Array.LastIndexOf(r, '#'); for (int x = f + 1; x < l; x++) r[x] = c; }
        public override void Busy(Art a)
        {
            if (a.T < 0.85) Map(a, Glass(a.T), 1, 0, true);
            else Map(a, Glass(0.85), 0, 1, true, false, true);   // on its side: it is being turned
        }
        static readonly string[] small = { "######", "#yyyy#", " #yy#", " #  #", "#yyyy#", "######" };
        static readonly string[] small2 = { "######", "#    #", " #yy#", " #yy#", "#yyyy#", "######" };
        public override void Working(Art a) { Map(a, arrow); if (a.T < 0.85) Map(a, a.T < 0.42 ? small : small2, 10, 0); else Map(a, small2, 10, 0, false, false, true); }
        public override void React(Art a, Role r, Point tip, Action paint) { double u = a.P < 0.3 && r != Role.IBeam ? Cell(a) : 0; if (r == Role.Arrow || r == Role.Hand) paint(); else a.Shift(u, u, paint); }
    }

    /// <summary>A small rocket, with its engine lit.</summary>
    public sealed class Rocket : Family
    {
        public Rocket()
        {
            Key = "rocket"; Group = "future"; Name = new Words("Cosmic Orbit", "Órbita Cósmica");
            Hint = new Words("A rocket with a live flame, and a planet with its moon", "Um foguete com a chama acesa e um planeta com sua lua");
            Main = Art.Rgb(0xF1EFFF); Edge = Art.Rgb(0x2A1D5E); Glow = Art.Rgb(0xFF8A3D); Left = "stars"; Right = "shock"; Trail = "stardust"; Lively = true;
        }
        Color Fin { get { return Art.Rgb(0x8B5CFF); } }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.65 : 1; a.Shadow(g, 1, 2); a.Line(g, a.Edge, 4 * k); a.Fill(g, Art.Grad(10, 6, 50, 58, Colors.White, a.Main, Art.Mix(a.Main, Fin, 0.55)));
            a.Inner(g, Fin, 3 * k, 0.55, -1.4 * k, -1.5 * k); a.Inner(g, Colors.White, 1.2 * k, 1, 0.8 * k, 0.9 * k);
        }
        static readonly Geometry hull = Art.G("M0,0 C7,6 11.5,16 11.5,27 C11.5,35 9.5,41 7.5,45 L-7.5,45 C-9.5,41 -11.5,35 -11.5,27 C-11.5,16 -7,6 0,0 Z"), nose = Art.G("M0,0 C4,3.4 7,8 9,13.5 L-9,13.5 C-7,8 -4,3.4 0,0 Z");
        static readonly Geometry fins = Art.Plus(Art.Poly(1.5, 9, 27, 20, 41, 19, 52, 7, 44), Art.Poly(1.5, -9, 27, -20, 41, -19, 52, -7, 44));
        void Ship(Art a, double power)
        {
            double f = 13 + 4 * Math.Sin(a.T * Math.PI * 6) + power * 14;
            foreach (var l in new[] { new object[] { 1.0, a.Glow }, new object[] { 0.68, Art.Mix(a.Glow, Art.Rgb(0xFFE36B), 0.75) }, new object[] { 0.36, Colors.White } })
            { double k = (double)l[0], w = 7 * Math.Sqrt(k); var g = Geometry.Parse(string.Format(System.Globalization.CultureInfo.InvariantCulture, "M{0:0.##},45 C{1:0.##},{2:0.##} {3:0.##},{4:0.##} 0,{5:0.##} C{6:0.##},{4:0.##} {7:0.##},{2:0.##} {8:0.##},45 Z", -w, -w * 1.25, 45 + f * k * 0.4, -w * 0.3, 45 + f * k * 0.75, 45 + f * k, w * 0.3, w * 1.25, w)); if (k == 1.0) a.Halo(g, a.Glow, 3.4, 0.7); a.Fill(g, (Color)l[1]); }
            a.Shadow(Art.Plus(hull, fins), 1, 2); a.Line(fins, a.Edge, 3.6); a.Line(hull, a.Edge, 3.6);
            a.Fill(fins, Art.Grad(-18, 28, 18, 52, Art.Light(Fin, 0.3), Fin)); a.Line(Art.G("M-11.4,30 C-11,37 -9,42 -7.5,45 M11.4,30 C11,37 9,42 7.5,45"), a.Edge, 1.6);
            a.Fill(hull, Art.Grad(-11, 0, 12, 0, Colors.White, a.Main, Art.Mix(a.Main, a.Edge, 0.32)));
            a.Fill(nose, Art.Grad(-9, 0, 9, 0, Art.Light(Fin, 0.4), Fin, Art.Dark(Fin, 0.3)));
            a.Fill(Art.Dot(0, 23, 6), a.Edge); a.Fill(Art.Dot(0, 23, 4.4), Art.Radial(-1.4, 21.4, 6, Art.Rgb(0xD5F6FF), Art.Rgb(0x4CC3FF), Art.Rgb(0x1D5FB8)));
            a.Line(Art.G("M-10.6,34.5 L10.6,34.5"), Art.A(a.Edge, 0.6), 1.2);
        }
        public override void Arrow(Art a)
        {
            a.D.PushTransform(new TranslateTransform(5, 4)); a.D.PushTransform(new RotateTransform(-43)); a.D.PushTransform(new ScaleTransform(0.98, 0.98)); Ship(a, a.Flash); a.D.Pop(); a.D.Pop(); a.D.Pop();
        }
        static readonly Geometry suit = Art.Poly(2.5, 21, 52, 50, 52, 50, 61, 21, 61);
        public override void Hand(Art a) { a.Scale(0.95, 0.95, 24, 5, () => { Body(a, Shapes.Hand(1.18), false); a.Line(Shapes.HandLines, Art.A(a.Edge, 0.75), 1.4); a.Line(suit, a.Edge, 3.4); a.Fill(suit, Art.Grad(20, 50, 50, 62, Art.Light(Fin, 0.35), Fin)); a.Fill(Art.Box(22, 55, 27, 2.6), a.Glow); }); }
        public override void Busy(Art a)
        {
            double t = a.T * 360, front = Math.Cos(a.T * Math.PI * 2); Point m = new Point(32 + Math.Sin(a.T * Math.PI * 2) * 25, 32 + front * 8); var ring = Art.Dot(32, 32, 25, 8);
            Action moon = () => { a.Fill(Art.Dot(m.X, m.Y, 5.2 + front), a.Edge); a.Fill(Art.Dot(m.X, m.Y, 3.8 + front), Art.Radial(m.X - 1.5, m.Y - 1.5, 6, Colors.White, Art.Rgb(0xFFD98A), a.Glow)); };
            a.Turn(-20, 32, 32, () =>
            {
                a.Line(ring, a.Edge, 4.4); a.Line(ring, Art.Light(Fin, 0.4), 1.8); if (front < 0) moon();
                var p = Art.Dot(32, 32, 14.5); a.Shadow(p, 1); a.Fill(Art.Dot(32, 32, 16.2), a.Edge); a.Fill(p, Art.Radial(27, 26, 22, Art.Rgb(0xE2C8FF), Fin, Art.Rgb(0x3D1F96)));
                a.Clip(p, () => { for (int i = 0; i < 3; i++) a.Line(Geometry.Parse(string.Format(System.Globalization.CultureInfo.InvariantCulture, "M{0:0.#},{1} q6,3 12,0 t12,0 t12,0 t12,0", 4 - ((t / 15) % 24) + i * 5, 25 + i * 7)), Art.A(i == 1 ? a.Glow : Colors.White, 0.5), 2.4); });
                a.Clip(Art.Box(0, 32, 64, 32), () => { a.Line(ring, a.Edge, 4.4); a.Line(ring, Art.Light(Fin, 0.4), 1.8); }); if (front >= 0) moon();
            });
        }
        public override Geometry Head { get { return Art.G("M32,2.5 C38,7 42,13 43.5,21 L20.5,21 C22,13 26,7 32,2.5 Z"); } }
        public override void Stretch(Art a, params double[] turns) { base.Stretch(a, turns); a.Fill(Art.Dot(32, 32, 5.4), a.Edge); a.Fill(Art.Dot(32, 32, 3.8), Art.Radial(31, 31, 5, Colors.White, Art.Rgb(0xFFD98A), a.Glow)); }
        public override void Beam(Art a) { base.Beam(a); foreach (int y in new[] { 8, 56 }) { a.Fill(Art.Dot(32, y, 4.4), a.Edge); a.Fill(Art.Dot(32, y, 3), Art.Radial(31, y - 1, 5, Colors.White, Art.Rgb(0xFFD98A), a.Glow)); } }
        public override void No(Art a)
        {
            var p = Art.Dot(32, 32, 19); a.Fill(Art.Dot(32, 32, 20.8), a.Edge); a.Fill(p, Art.Radial(26, 24, 28, Art.Rgb(0xE2C8FF), Fin, Art.Rgb(0x3D1F96)));
            a.Line(Shapes.No, a.Edge, 3); a.Fill(Shapes.No, Art.Rgb(0xFF5A5F));
        }
        public override void Cross(Art a) { Body(a, Art.Star(32, 32, 28, 3, 4), true); Body(a, Art.Star(32, 32, 11, 3, 4, 45), true); a.Fill(Art.Dot(32, 32, 2), a.Edge); }
        public override void React(Art a, Role r, Point tip, Action paint) { double k = a.Hit; a.Shift(k * 2.2, k * 2.4, paint); }
    }

    /// <summary>Wet ink from a brush.</summary>
    public sealed class Ink : Family
    {
        public Ink()
        {
            Key = "ink"; Group = "art"; Name = new Words("Ink Bloom", "Flor de Tinta");
            Hint = new Words("A brush stroke, still wet. It splashes where you click", "Uma pincelada ainda molhada. Respinga onde você clica");
            Main = Art.Rgb(0xE0357F); Edge = Art.Rgb(0xFFF4F9); Glow = Art.Rgb(0x7A2BFF); Left = "splash"; Right = "ink"; Trail = "ink";
        }
        static Geometry Wet(Geometry g, double by) { return Art.Warp(g, p => new Point(p.X + (Math.Sin(p.Y * 0.9) + Math.Sin(p.Y * 0.37 + 1)) * by, p.Y + Math.Sin(p.X * 0.8 + 2) * by)); }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.65 : 1; g = Wet(g, 0.42); a.Shadow(g, 1, 3); a.Line(g, a.Edge, 4.4 * k);
            a.Fill(g, Art.Grad(8, 4, 48, 60, Art.Light(a.Main, 0.18), a.Main, a.Glow)); a.Inner(g, Colors.White, 1.4 * k, 0.75, 1.1 * k, 1.5 * k);
        }
        static readonly Geometry shape = Art.Plus(Art.G("M4.5,3.5 C22,8 42,16 57,27 C49,29 38,30 31,34 C27,42 22,51 14.5,59 C14,42 11,20 4.5,3.5 Z"), Art.G("M29,30 C38,38 45,45 48.5,55 C49,58.5 45,59.5 43,57 C37,49 31,42 25,37 Z"));
        public override void Arrow(Art a) { Body(a, Art.Plus(shape, Art.Dot(54.5, 45, 2.4), Art.Dot(37, 60, 1.6)), false); a.Line(Art.G("M12,13 C20,16 28,20 34,24"), Art.A(Colors.White, 0.7), 1.8); }
        public override Geometry Head { get { return Art.G("M32,3 C35,9 41,15 46,19 C41,19 37,20 32,24 C27,20 23,19 18,19 C23,15 29,9 32,3 Z"); } }
        public override double Shaft { get { return 5.4; } }
        public override void Busy(Art a)
        {
            double t = a.T;
            if (t < 0.42)
            {
                double k = t / 0.42, y = 10 + k * k * 34, r = 4 + 4 * Math.Min(1, k * 2.4);
                Body(a, Geometry.Parse(string.Format(System.Globalization.CultureInfo.InvariantCulture, "M32,{0:0.##} C{1:0.##},{2:0.##} {1:0.##},{3:0.##} 32,{3:0.##} C{4:0.##},{3:0.##} {4:0.##},{2:0.##} 32,{0:0.##} Z", y - r * 2.4, 32 + r * 1.5, y - r * 0.4, y + r, 32 - r * 1.5)), false);
            }
            else
            {
                double k = (t - 0.42) / 0.58, r = 6 + 17 * (1 - Math.Pow(1 - Math.Min(1, k * 1.5), 3)), fade = k > 0.7 ? 1 - (k - 0.7) / 0.3 : 1;
                a.Fade(fade, () =>
                {
                    var g = Art.Warp(Art.Dot(32, 47, r, r * 0.42), p => { double an = Math.Atan2(p.Y - 47, p.X - 32), s = 1 + 0.13 * Math.Sin(an * 5) + 0.07 * Math.Sin(an * 9 + 1); return new Point(32 + (p.X - 32) * s, 47 + (p.Y - 47) * s); });
                    double up = Math.Sin(Math.Min(1, k * 1.7) * Math.PI) * 24;
                    if (up > 2) g = Art.Plus(g, Art.Poly(1.5, 27, 47, 32, 45 - up * 0.7, 37, 47), Art.Dot(32, 43 - up, 3.4), Art.Dot(20, 45 - up * 0.6, 2.4), Art.Dot(45, 45 - up * 0.72, 2.6)); Body(a, g, false);
                });
            }
        }
        public override void Write(Art a)
        {
            var wood = Art.Poly(new[] { 2.0, 3, 3, 2 }, 24, 33, 54, 4, 60, 10, 31, 40); a.Shadow(wood, 1); a.Line(wood, a.Edge, 4); a.Fill(wood, Art.Grad(30, 20, 40, 32, Art.Rgb(0x5B3A2A), Art.Rgb(0x2A1810)));
            Body(a, Art.G("M6,58 C9,48 13,40 22,34 L30,42 C25,51 16,55 6,58 Z"), false); var band = Art.Poly(1, 20, 34, 25, 30, 34, 39, 30, 44); a.Line(band, a.Edge, 2); a.Fill(band, Art.Rgb(0xD9B66A));
        }
        public override void React(Art a, Role r, Point tip, Action paint) { double h = a.Hit; a.Scale(1 - h * 0.14, 1 + h * 0.12, tip.X, tip.Y, paint); }
    }

    /// <summary>Fire that burns while it points.</summary>
    public sealed class Ember : Family
    {
        public Ember()
        {
            Key = "ember"; Group = "light"; Name = new Words("Ember", "Brasa");
            Hint = new Words("A live flame, white at its heart", "Uma chama viva, branca no centro");
            Main = Art.Rgb(0xFF5A1F); Edge = Art.Rgb(0x4A0D05); Glow = Art.Rgb(0xFFC93C); Left = "fire"; Right = "burst"; Trail = "fire"; Lively = true;
        }
        void Burn(Art a, Geometry g, double still, double k)
        {
            double t = a.T * Math.PI * 2, wild = 1.7 * k * (1 + a.Flash * 1.6);
            var hot = Art.Warp(g, p => { double far = Math.Min(1, (p - new Point(6, 5)).Length / still); return new Point(p.X + Math.Sin(p.Y * 0.34 - t * 2) * wild * far, p.Y + Math.Sin(p.X * 0.31 - t * 2 + 1) * wild * far); });
            a.Halo(hot, a.Main, 5 * k, 0.7); a.Line(hot, Art.A(a.Edge, 0.85), 2.6 * k); a.Fill(hot, Art.Grad(6, 5, 46, 58, a.Main, Art.Mix(a.Main, Art.Rgb(0xE01A2B), 0.6)));
            a.Inner(hot, Art.Rgb(0xC3131B), 3 * k, 0.6); 
        }
        static readonly Geometry shape = Art.Poly(new[] { 1.0, 3, 1, 3, 1, 3, 1, 3, 1 }, 5, 3.5, 40, 16, 60, 24, 46, 31, 50, 47, 33, 40, 26, 60, 17, 46, 9, 40), mid = Art.Poly(new[] { 1.0, 3 }, 8, 7.5, 36, 20, 45, 26, 34, 29, 35, 38, 26, 35, 21, 47, 16, 38), core = Art.Poly(new[] { 1.0, 3 }, 11, 11, 29, 21.5, 24, 27, 19, 33);
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.65 : 1; a.Halo(g, a.Main, 4.4 * k, 0.6); a.Line(g, Art.A(a.Edge, 0.9), 3 * k); a.Fill(g, a.Main); a.Inner(g, Art.Rgb(0xC3131B), 2.2 * k, 0.8);
            a.D.PushClip(g); a.D.PushOpacity(0.95); a.Fill(Art.Dot(32, 32, small ? 16 : 13), Art.Radial(32, 32, small ? 16 : 14, Colors.White, a.Glow, Art.A(a.Glow, 0))); a.D.Pop(); a.D.Pop();
            a.Line(g, Art.A(a.Glow, 0.85), 1 * k);
        }
        public override void Arrow(Art a)
        {
            Burn(a, shape, 20, 1); double t = a.T * Math.PI * 2;
            a.Fill(Art.Warp(mid, p => new Point(p.X + Math.Sin(p.Y * 0.4 - t * 2) * 1.1 * Math.Min(1, (p.Y - 7) / 20), p.Y)), Art.Grad(8, 8, 36, 40, a.Glow, Art.Mix(a.Glow, a.Main, 0.5)));
            a.Fill(core, Art.A(Colors.White, 0.9));
        }
        public override void Hand(Art a) { Body(a, Shapes.Hand(1), false); a.Fill(Art.Dot(24, 11, 3.4, 5), Art.Radial(24, 11, 5, Colors.White, a.Glow, Art.A(a.Glow, 0))); a.Line(Shapes.HandLines, Art.Rgb(0x9C1712), 1.3); }
        public override void Busy(Art a)
        {
            double t = a.T * Math.PI * 2; string[] f = { "M32,4 C38,14 53,22 53,40 C53,52 44,60 32,60 C20,60 11,52 11,40 C11,31 17,27 19,19 C23,22 25,25 26,28 C30,21 31,13 32,4 Z", "M33,20 C37,28 46,33 46,43 C46,52 40,57 32,57 C24,57 18,52 18,44 C18,38 22,35 24,31 C26,33 27,35 28,37 C31,32 32,26 33,20 Z", "M32,36 C35,41 39,44 39,49 C39,54 36,56 32,56 C28,56 25,54 25,49 C25,45 30,41 32,36 Z" };
            Color[] c = { a.Main, a.Glow, Colors.White };
            for (int i = 0; i < 3; i++)
            {
                int n = i; var g = Art.Warp(Art.G(f[i]), p => { double up = Math.Max(0, (58 - p.Y) / 54); return new Point(p.X + Math.Sin(p.Y * 0.16 + t + n) * 5 * up * up + Math.Sin(p.Y * 0.4 + t * 2) * 1.6 * up, p.Y + Math.Sin(t * 2 + n) * 3 * up); });
                if (i == 0) { a.Halo(g, a.Main, 4, 0.7); a.Line(g, Art.A(a.Edge, 0.85), 2.6); } a.Fill(g, i == 0 ? Art.Grad(32, 6, 32, 60, Art.Mix(a.Main, a.Glow, 0.25), a.Main, Art.Rgb(0xD21A22)) : Art.B(c[i]));
            }
        }
        public override Geometry Head { get { return Art.Poly(new[] { 0.8, 1.5, 3, 1.5 }, 32, 2.5, 46, 22, 32, 18, 18, 22); } }
        public override double Shaft { get { return 5; } }
        public override void React(Art a, Role r, Point tip, Action paint) { double h = a.Hit; a.Scale(1 - h * 0.12, 1 - h * 0.12, tip.X, tip.Y, paint); }
    }

    /// <summary>The eighties: a sunset in stripes, with its colors out of register.</summary>
    public sealed class Synth : Family
    {
        public Synth()
        {
            Key = "synth"; Group = "retro"; Name = new Words("Synthwave 84", "Synthwave 84");
            Hint = new Words("A striped sunset with its colors slipping. It glitches on a click", "Um pôr do sol listrado com as cores fora do lugar. Falha ao clicar");
            Main = Art.Rgb(0xFF3D9A); Edge = Art.Rgb(0x1B0B3B); Glow = Art.Rgb(0xFFC861); Left = "glitch"; Right = "shock"; Trail = "ribbon";
        }
        public override void Body(Art a, Geometry g, bool small)
        {
            double k = small ? 0.6 : 1, slip = 1.8 * k + (a.P >= 0 ? a.Flash * 5 : 0); var b = g.Bounds;
            a.Shadow(g, 0.8, 2);
            a.Shift(slip, slip * 0.5, () => { a.Line(g, a.Edge, 2.4 * k); a.Fill(g, Art.Rgb(0x23E6FF)); }); a.Shift(-slip * 0.35, slip * 0.75, () => a.Fill(g, Art.Rgb(0x7A2BFF)));
            a.Line(g, a.Edge, 3 * k); a.Fill(g, Art.Grad(b.Left, b.Top, b.Left, b.Bottom, a.Glow, Art.Mix(a.Glow, a.Main, 0.55), a.Main, Art.Mix(a.Main, Art.Rgb(0x7A2BFF), 0.6)));
            a.Clip(g, () => { double step = b.Height / 8; for (int i = 3; i < 8; i++) a.Fill(Art.Box(b.Left - 1, b.Top + step * i + step * 0.3, b.Width + 2, step * (0.12 + i * 0.05)), a.Edge); });
            a.Line(g, Art.A(Colors.White, 0.9), 0.9 * k);
        }
        static readonly Geometry shape = Art.Poly(new[] { 0.5, 0.5, 0.8, 0.5, 0.5, 0.8, 0.5 }, 4.5, 3, 53, 32, 34, 34.5, 45.5, 55, 37, 59.5, 26, 39, 12.5, 54);
        public override void Arrow(Art a) { Body(a, shape, false); }
        public override Geometry Head { get { return Shapes.HeadSharp; } }
        public override void Busy(Art a)
        {
            // The sun over the grid, and the grid coming.
            var all = Art.Dot(32, 32, 25); a.Shadow(all, 1); a.Fill(Art.Dot(32, 32, 26.6), a.Edge);
            a.Clip(all, () =>
            {
                a.Fill(all, Art.Grad(32, 7, 32, 57, Art.Rgb(0x2A0E5C), Art.Rgb(0x7A1F8C), Art.Rgb(0x1B0B3B))); var sun = Art.Dot(32, 27, 14); a.Halo(sun, a.Main, 5, 0.7); a.Fill(sun, Art.Grad(32, 13, 32, 41, a.Glow, a.Main));
                for (int i = 0; i < 4; i++) { double y = 24 + ((i + a.T) % 4) * 4.4; a.Fill(Art.Box(16, y, 32, 0.6 + (y - 24) * 0.12), Art.Rgb(0x5A177A)); }
                a.Fill(Art.Box(5, 38, 54, 22), a.Edge); a.Line(Art.G("M5,38 L59,38"), Art.Rgb(0x23E6FF), 1.6);
                for (int i = -4; i <= 4; i++) a.Line(new LineGeometry(new Point(32 + i * 5, 38), new Point(32 + i * 15, 60)), Art.A(Art.Rgb(0x23E6FF), 0.8), 1);
                for (int i = 0; i < 4; i++) { double z = (i + a.T) / 4; a.Line(new LineGeometry(new Point(4, 38 + z * z * 20), new Point(60, 38 + z * z * 20)), Art.A(Art.Rgb(0x23E6FF), 0.3 + z * 0.7), 1.1); }
            });
            a.Line(all, Colors.White, 1.2);
        }
        public override void React(Art a, Role r, Point tip, Action paint) { double j = a.P < 0.5 ? ((int)(a.P * 14) % 2 == 0 ? 1.6 : -1) * a.Flash : 0; a.Shift(Math.Max(0, j), 0, paint); }
    }

    /// <summary>For those who need to see it at once: thick, yellow and black, nothing moves by itself.</summary>
    public sealed class Beacon : Family
    {
        public Beacon()
        {
            Key = "beacon"; Group = "minimal"; Name = new Words("Beacon", "Farol");
            Hint = new Words("High contrast on any background: yellow, black and white", "Alto contraste em qualquer fundo: amarelo, preto e branco");
            Main = Art.Rgb(0xFFD400); Edge = Art.Rgb(0x000000); Glow = Art.Rgb(0xFFFFFF); Left = "ring"; Right = "ripple"; Trail = "none"; BusyFrames = 24;
        }
        public override void Body(Art a, Geometry g, bool small) { double k = small ? 0.72 : 1; a.Line(g, a.Glow, 7.4 * k); a.Line(g, a.Edge, 4.6 * k); a.Fill(g, a.Main); }
        static readonly Geometry shape = Art.Poly(new[] { 1.4, 2, 1, 2, 2, 1, 2 }, 6.5, 5, 50, 33, 36, 35, 45, 52, 36, 57, 27, 40, 14.5, 53);
        public override void Arrow(Art a) { Body(a, shape, false); }
        public override double Shaft { get { return 8; } }
        public override void Busy(Art a) { Body(a, Art.Dot(32, 32, 20), false); double t = a.T; a.Fill(Art.Dot(32, 32, 17), a.Edge); var w = Art.Arc(32, 32, 8.5, 0, Math.Max(1, t * 359)); a.D.DrawGeometry(null, new Pen(Art.B(a.Main), 17), w); a.Fill(Art.Dot(32, 32, 4), a.Edge); }
    }

    public static class Collection
    {
        public static readonly List<Family> All = new List<Family>
        {
            new LiquidGlass(), new Pebble(), new Porcelain(), new Gauntlet(), new Scope(), new Ghost(), new Cat(), new Bot(), new NeonTube(), new Ember(),
            new Chrome(), new Jewel(), new Frost(), new Origami(), new Rocket(), new Ink(), new Pixel(), new Synth(), new Beacon(),
            new Heroes(), new Frontier(), new Duel(), new Realms(), new Dewdrop(), new Corsairs(),
            new Haunted(), new Racing(), new Cup(), new Dinos(), new Reef(), new Dungeon(), new Grimoire(), new Snacks(), new Seaside(),
            new Glitch(), new Notebook(), new Carved(), new Marble(), new Sticker(), new Jelly(), new Spectrum(),
        };
        static Collection()
        {
            All.AddRange(Imported.Shipped("vitra")); All.AddRange(Imported.Shipped("community"));
            try { All.AddRange(Imported.Load()); } catch (Exception ex) { MuteFlow.Log.Error("Imported cursors", ex); }
        }
        public static Family Find(string key) { return All.FirstOrDefault(f => f.Key == key); }
    }
}
