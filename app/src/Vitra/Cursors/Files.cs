using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Vitra.Pointers
{
    /// <summary>How a collection is drawn: its colors, or the ones chosen instead.</summary>
    public sealed class Look
    {
        public Family Family;
        public Color? Main, Edge, Glow;
        public bool Shadows = true, Moves = true;
        public double Speed = 1;
        public double Small = 1;    // how much of the picture the drawing takes

        public Art Art(DrawingContext dc, int pixels)
        {
            return new Art { D = dc, Pixels = pixels, Main = Main ?? Family.Main, Edge = Edge ?? Family.Edge, Glow = Glow ?? Family.Glow, Shadows = Shadows };
        }
    }

    public sealed class Picture
    {
        public int Size, HotX, HotY;
        public byte[] Bgra; // straight alpha, from the top
    }

    /// <summary>Draws cursors and writes them as .cur and .ani, with a picture for each size.</summary>
    public static class Files
    {
        public static Picture Draw(Look look, Role role, int size, double t, double p = -1, bool right = false)
        {
            var v = new DrawingVisual();
            using (var dc = v.RenderOpen())
            {
                // A small drawing stays around the point it aims with, on whole pixels.
                double k = look.Small; Point aim = look.Family.Aim(role); int wide = Math.Max(1, (int)Math.Round(size * k));
                dc.PushTransform(new TranslateTransform(Math.Round(aim.X * (size - wide) / 64), Math.Round(aim.Y * (size - wide) / 64)));
                dc.PushTransform(new ScaleTransform(wide / 64.0, wide / 64.0));
                var a = look.Art(dc, wide); a.T = t; a.P = p; a.Right = right;
                look.Family.Paint(a, role);
                dc.Pop(); dc.Pop();
            }
            var b = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
            b.Render(v);
            var px = new byte[size * size * 4];
            b.CopyPixels(px, size * 4, 0);
            for (int i = 0; i < px.Length; i += 4)
            {
                int al = px[i + 3]; if (al == 0 || al == 255) continue;
                for (int k = 0; k < 3; k++) px[i + k] = (byte)Math.Min(255, px[i + k] * 255 / al);
            }
            return new Picture { Size = size, Bgra = px };
        }

        /// <summary>The pixel that a cursor points with, found in its picture at rest.</summary>
        public static void Aim(Look look, Role role, Picture p)
        {
            Point aim = look.Family.Aim(role); int s = p.Size, bestX = (int)(aim.X * s / 64 + 0.001), bestY = (int)(aim.Y * s / 64 + 0.001);
            if (!look.Family.Exact && (aim.X != 32 || aim.Y != 32))
            {
                double best = double.MaxValue;
                for (int y = 0; y < s; y++)
                    for (int x = 0; x < s; x++)
                    {
                        if (p.Bgra[(y * s + x) * 4 + 3] < 150) continue;
                        double far = role == Role.Hand || role == Role.UpArrow ? y * 8 + Math.Abs(x - aim.X * s / 64) : role == Role.NWPen ? x - y : x + y + Math.Abs(x - y) * 0.05;
                        if (far < best) { best = far; bestX = x; bestY = y; }
                    }
            }
            else if (look.Family.Exact && (aim.X != 32 || aim.Y != 32))
            {
                // The very point may fall on a soft edge, or just off the drawing: the nearest pixel that can be seen.
                double best = double.MaxValue; int near = Math.Max(3, s / 16), px = Math.Min(s - 1, bestX), py = Math.Min(s - 1, bestY);
                for (int y = Math.Max(0, py - near); y <= Math.Min(s - 1, py + near); y++)
                    for (int x = Math.Max(0, px - near); x <= Math.Min(s - 1, px + near); x++)
                    {
                        double far = (x - px) * (x - px) + (y - py) * (y - py);
                        if (p.Bgra[(y * s + x) * 4 + 3] >= 150 && far < best) { best = far; bestX = x; bestY = y; }
                    }
            }
            p.HotX = Math.Min(s - 1, bestX); p.HotY = Math.Min(s - 1, bestY);
        }

        public static byte[] Cur(IList<Picture> all)
        {
            var m = new MemoryStream(); var w = new BinaryWriter(m);
            w.Write((short)0); w.Write((short)2); w.Write((short)all.Count);
            int at = 6 + 16 * all.Count;
            foreach (var p in all)
            {
                int mask = (p.Size + 31) / 32 * 4 * p.Size, len = 40 + p.Size * p.Size * 4 + mask;
                w.Write((byte)(p.Size >= 256 ? 0 : p.Size)); w.Write((byte)(p.Size >= 256 ? 0 : p.Size)); w.Write((short)0);
                w.Write((short)p.HotX); w.Write((short)p.HotY); w.Write(len); w.Write(at); at += len;
            }
            foreach (var p in all)
            {
                int row = (p.Size + 31) / 32 * 4;
                w.Write(40); w.Write(p.Size); w.Write(p.Size * 2); w.Write((short)1); w.Write((short)32); w.Write(0); w.Write(p.Size * p.Size * 4 + row * p.Size); w.Write(new byte[16]);
                for (int y = p.Size - 1; y >= 0; y--) w.Write(p.Bgra, y * p.Size * 4, p.Size * 4);
                var bits = new byte[row * p.Size];
                for (int y = 0; y < p.Size; y++) for (int x = 0; x < p.Size; x++) if (p.Bgra[(y * p.Size + x) * 4 + 3] == 0) bits[(p.Size - 1 - y) * row + x / 8] |= (byte)(0x80 >> (x & 7));
                w.Write(bits);
            }
            return m.ToArray();
        }

        public static byte[] Ani(IList<byte[]> frames, int jiffies)
        {
            var m = new MemoryStream(); var w = new BinaryWriter(m); Action<string> id = s => w.Write(System.Text.Encoding.ASCII.GetBytes(s));
            int list = 4 + frames.Sum(f => 8 + f.Length + (f.Length & 1));
            id("RIFF"); w.Write(4 + 8 + 36 + 8 + list); id("ACON"); id("anih"); w.Write(36); w.Write(36); w.Write(frames.Count); w.Write(frames.Count); w.Write(new byte[16]); w.Write(jiffies); w.Write(1);
            id("LIST"); w.Write(list); id("fram");
            foreach (var f in frames) { id("icon"); w.Write(f.Length); w.Write(f); if ((f.Length & 1) == 1) w.Write((byte)0); }
            return m.ToArray();
        }

        /// <summary>Writes one cursor and says its path.</summary>
        public static string Write(string folder, Look look, Role role, int[] still, int[] moving)
        {
            int n = look.Moves ? look.Family.Frames(role) : 1;
            if (n > 1)
            {
                var aim = new Dictionary<int, Picture>();
                foreach (int s in moving) { var p = Draw(look, role, s, 0); Aim(look, role, p); aim[s] = p; }
                // 2 seconds for the normal pointer, about one for waiting.
                int jiffies = look.Family.Pace(role) > 0 ? Math.Max(1, (int)Math.Round(look.Family.Pace(role) / look.Speed)) : Math.Max(1, (int)Math.Round((role == Role.Arrow ? 6 : look.Family.BusyFrames > 24 ? 3 : 4) / look.Speed));
                var frames = Enumerable.Range(0, n).Select(i => Cur(moving.Select(s => { var p = Draw(look, role, s, i / (double)n); p.HotX = aim[s].HotX; p.HotY = aim[s].HotY; return p; }).ToList())).ToList();
                string ani = Path.Combine(folder, role + ".ani"); File.WriteAllBytes(ani, Ani(frames, jiffies)); return ani;
            }
            string cur = Path.Combine(folder, role + ".cur");
            File.WriteAllBytes(cur, Cur(still.Select(s => { var p = Draw(look, role, s, role == Role.Wait || role == Role.AppStarting ? look.Family.Still : 0); Aim(look, role, p); return p; }).ToList()));
            return cur;
        }

        /// <summary>A sheet with every state of some collections, to look at.</summary>
        public static void Sheet(string path, IList<Family> all, int size, bool light)
        {
            var roles = (Role[])Enum.GetValues(typeof(Role)); int cell = size + 10;
            var v = new DrawingVisual();
            using (var dc = v.RenderOpen())
            {
                dc.DrawRectangle(Vitra.Pointers.Art.B(light ? Color.FromRgb(0xF2, 0xF4, 0xF8) : Color.FromRgb(0x20, 0x26, 0x34)), null, new Rect(0, 0, cell * (roles.Length + 2), cell * all.Count));
                for (int y = 0; y < all.Count; y++)
                    for (int x = 0; x < roles.Length + 2; x++)
                    {
                        Role r = x < roles.Length ? roles[x] : Role.Arrow; bool click = x >= roles.Length;
                        var p = Draw(new Look { Family = all[y] }, r, size, r == Role.Wait || r == Role.AppStarting ? all[y].Still : 0.1, click ? 0.12 : -1, x == roles.Length + 1);
                        var b = BitmapSource.Create(size, size, 96, 96, PixelFormats.Bgra32, null, p.Bgra, size * 4);
                        dc.DrawImage(b, new Rect(x * cell + 5, y * cell + 5, size, size));
                    }
            }
            var o = new RenderTargetBitmap(cell * (roles.Length + 2), cell * all.Count, 96, 96, PixelFormats.Pbgra32); o.Render(v);
            var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(o)); using (var f = File.Create(path)) e.Save(f);
        }
    }
}
