using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Vitra.Pointers
{
    /// <summary>A cursor read from a file: each frame in the sizes it has.</summary>
    public sealed class Loaded
    {
        public sealed class Shot { public BitmapSource Image; public int Size; public double X, Y; } // the hotspot, from 0 to 1
        public readonly List<List<Shot>> Frames = new List<List<Shot>>();
        public int Pace = 6;

        const int MostFrames = 90, MostBytes = 16 << 20;

        public static Loaded Read(string name, byte[] b, Role role)
        {
            if (b.Length > MostBytes || b.Length < 24) throw new InvalidDataException(name);
            var one = new Loaded();
            if (b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F') one.Ani(b);
            else if (b[0] == 0x89 && b[1] == 'P') one.Frames.Add(new List<Shot> { Png(b, role) });
            else one.Frames.Add(Cur(b));
            if (one.Frames.Count == 0 || one.Frames.Any(f => f.Count == 0)) throw new InvalidDataException(name);
            return one;
        }

        static BitmapSource Plain(BitmapSource s)
        {
            if (s.PixelWidth > 1024 || s.PixelHeight > 1024) throw new InvalidDataException("size");
            var f = new FormatConvertedBitmap(s, PixelFormats.Bgra32, null, 0); int w = f.PixelWidth, h = f.PixelHeight, n = Math.Max(w, h);
            var px = new byte[n * n * 4]; f.CopyPixels(new Int32Rect(0, 0, w, h), px, n * 4, 0); // square, from the top left
            var r = BitmapSource.Create(n, n, 96, 96, PixelFormats.Bgra32, null, px, n * 4); r.Freeze(); return r;
        }

        static List<Shot> Cur(byte[] from)
        {
            // To WPF, a cursor is an icon with another number, and its hotspot in place of the colors.
            var b = (byte[])from.Clone(); int n = BitConverter.ToUInt16(b, 4); if (BitConverter.ToUInt16(b, 0) != 0 || n == 0 || n > 64 || 6 + 16 * n > b.Length) throw new InvalidDataException("cur");
            bool cursor = b[2] == 2; var hot = new List<Point>(); b[2] = 1;
            for (int i = 0; i < n; i++) { int e = 6 + 16 * i; hot.Add(cursor ? new Point(BitConverter.ToUInt16(b, e + 4), BitConverter.ToUInt16(b, e + 6)) : new Point()); if (cursor) { b[e + 4] = 1; b[e + 5] = 0; b[e + 6] = 32; b[e + 7] = 0; } }
            var d = new IconBitmapDecoder(new MemoryStream(b), BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad); var all = new List<Shot>();
            for (int i = 0; i < d.Frames.Count && i < n; i++)
            {
                // WPF gives them in its own order: the hotspot is of the entry with the same size.
                var p = Plain(d.Frames[i]); int e = Enumerable.Range(0, n).FirstOrDefault(k => (b[6 + 16 * k] == 0 ? 256 : b[6 + 16 * k]) == d.Frames[i].PixelWidth);
                all.Add(new Shot { Image = p, Size = p.PixelWidth, X = Math.Min(1, hot[e].X / p.PixelWidth), Y = Math.Min(1, hot[e].Y / p.PixelWidth) });
             }
            // The same size may come in fewer colors; the last one is the best.
            return all.GroupBy(s => s.Size).Select(g => g.Last()).OrderBy(s => s.Size).ToList();
        }

        /// <summary>A picture has no hotspot: the tip of the drawing, or its center.</summary>
        static Shot Png(byte[] b, Role role)
        {
            var p = Plain(new PngBitmapDecoder(new MemoryStream(b), BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad).Frames[0]); int s = p.PixelWidth;
            var px = new byte[s * s * 4]; p.CopyPixels(px, s * 4, 0); double best = double.MaxValue; int bx = s / 2, by = s / 2;
            bool top = role == Role.Hand || role == Role.UpArrow, pen = role == Role.NWPen, tip = role == Role.Arrow || role == Role.AppStarting || role == Role.Help || role == Role.Pin || role == Role.Person;
            if (top || pen || tip)
                for (int y = 0; y < s; y++) for (int x = 0; x < s; x++) if (px[(y * s + x) * 4 + 3] >= 128) { double far = top ? y : pen ? x - y : x + y + Math.Abs(x - y) * 0.05; if (far < best) { best = far; bx = x; by = y; } }
            return new Shot { Image = p, Size = s, X = bx / (double)s, Y = by / (double)s };
        }

        void Ani(byte[] b)
        {
            var icons = new List<byte[]>(); int[] rate = null, order = null; int each = 6;
            Action<int, int> walk = null;
            walk = (at, end) =>
            {
                while (at + 8 <= end)
                {
                    string id = Encoding.ASCII.GetString(b, at, 4); long len = BitConverter.ToUInt32(b, at + 4); int from = at + 8; if (from + len > end) len = end - from; int n = (int)len;
                    if (id == "LIST" && n >= 4) { if (Encoding.ASCII.GetString(b, from, 4) == "fram") walk(from + 4, from + n); }
                    else if (id == "anih" && n >= 36) each = BitConverter.ToInt32(b, from + 28);
                    else if (id == "rate") rate = Enumerable.Range(0, n / 4).Select(i => BitConverter.ToInt32(b, from + i * 4)).ToArray();
                    else if (id == "seq ") order = Enumerable.Range(0, n / 4).Select(i => BitConverter.ToInt32(b, from + i * 4)).ToArray();
                    else if (id == "icon" && icons.Count < MostFrames) { var one = new byte[n]; Buffer.BlockCopy(b, from, one, 0, n); icons.Add(one); }
                    at = from + n + (n & 1);
                }
            };
            walk(12, b.Length);
            var shots = icons.Select(Cur).ToList(); if (order == null || order.Length == 0) order = Enumerable.Range(0, shots.Count).ToArray();
            order = order.Where(i => i >= 0 && i < shots.Count).Take(MostFrames).ToArray();
            var last = order.Select((x, i) => Math.Max(1, Math.Min(600, rate != null && i < rate.Length ? rate[i] : each))).ToArray();
            // Every frame lasts the same in the file we write: a longer one is repeated.
            int step = last.Length == 0 ? 6 : last.Aggregate(Common); if (step > 0 && last.Sum() / step > MostFrames) step = Math.Max(1, (int)Math.Ceiling(last.Sum() / (double)MostFrames));
            Pace = step; for (int i = 0; i < order.Length; i++) for (int k = 0; k < Math.Max(1, (int)Math.Round(last[i] / (double)step)); k++) Frames.Add(shots[order[i]]);
        }
        static int Common(int a, int b) { while (b != 0) { int t = a % b; a = b; b = t; } return a; }
    }

    /// <summary>A collection made of files: the user's own, kept in this computer only, one that comes with Vitra (app/cursors), or one that the community gave to it (community/cursors).</summary>
    public sealed class Imported : Family
    {
        readonly Dictionary<Role, string> all = new Dictionary<Role, string>(); // a file for each state, read when it is needed
        public readonly string Folder;

        public bool Mine { get { return Group == "mine"; } }

        // Their pictures take memory: only the last few states used stay in it.
        const int Kept = 6;
        static readonly List<KeyValuePair<string, Loaded>> kept = new List<KeyValuePair<string, Loaded>>();
        static readonly Loaded Nothing = Blank();
        static Loaded Blank() { var p = BitmapSource.Create(1, 1, 96, 96, PixelFormats.Bgra32, null, new byte[4], 4); p.Freeze(); var l = new Loaded(); l.Frames.Add(new List<Loaded.Shot> { new Loaded.Shot { Image = p, Size = 1 } }); return l; }

        Loaded Get(Role r)
        {
            string path = all[r];
            lock (kept)
            {
                int at = kept.FindIndex(x => x.Key == path); var one = at < 0 ? default(KeyValuePair<string, Loaded>) : kept[at];
                if (at >= 0) kept.RemoveAt(at);
                else
                    try { one = new KeyValuePair<string, Loaded>(path, Loaded.Read(Path.GetFileName(path), File.ReadAllBytes(path), r)); }
                    catch (Exception ex) { MuteFlow.Log.Error("Imported cursor", ex); one = new KeyValuePair<string, Loaded>(path, Nothing); }
                kept.Add(one); if (kept.Count > Kept) kept.RemoveAt(0);
                return one.Value;
            }
        }

        Imported(string folder, string group = "mine")
        {
            bool mine = group == "mine";
            Folder = folder; Exact = true; Group = group; Key = (mine ? "my-" : group == "community" ? "by-" : "") + Path.GetFileName(folder); string name = Path.Combine(folder, "name.txt");
            string text = File.Exists(name) ? File.ReadAllText(name).Trim() : Path.GetFileName(folder); Name = new Words(text, text);
            Main = Art.Rgb(0x6FA8FF); Edge = Art.Rgb(0x1B2540); Glow = Art.Rgb(0xFFFFFF); Left = "ripple"; Right = "ring"; Trail = "ribbon"; Still = 0;
            var stamp = new StringBuilder();
            foreach (var f in new DirectoryInfo(folder).GetFiles().OrderBy(f => f.Name))
            {
                Role r; if (!Enum.TryParse(Path.GetFileNameWithoutExtension(f.Name), out r) || !Enum.IsDefined(typeof(Role), r)) continue;
                if (f.Length < 24 || !Kinds.Contains(f.Extension.ToLowerInvariant())) continue;
                all[r] = f.FullName; stamp.Append(f.Name).Append(f.Length).Append(f.LastWriteTimeUtc.Ticks);
            }
            Stamp = stamp.ToString(); int n = all.Count; Hint = new Words("Imported by you. States: " + n + " of 17", "Importada por você. Estados: " + n + " de 17");
            if (mine && !File.Exists(Path.Combine(folder, "about.txt"))) return;
            var about = About(folder); Func<string, string, string> say = (k, or) => about.ContainsKey(k) ? about[k] : or;
            Name = new Words(about["name"], say("name:pt-BR", about["name"]));
            // The effects that go with it, and their colors.
            string click = say("left", Left), other = say("right", Right), trail = say("trail", Trail);
            if (Effects.Clicks.Contains(click)) Left = click; if (Effects.Clicks.Contains(other)) Right = other; if (Effects.Trails.Contains(trail)) Trail = trail;
            Main = Tone(say("main", null), Main); Edge = Tone(say("edge", null), Edge); Glow = Tone(say("glow", null), Glow);
            if (about.ContainsKey("hint")) { Hint = new Words(about["hint"], say("hint:pt-BR", about["hint"])); return; }
            if (!mine) Hint = new Words("By " + about["author"] + ". States: " + n + " of 17", "Por " + about["author"] + ". Estados: " + n + " de 17");
        }

        static Color Tone(string s, Color or) { uint v; return s != null && uint.TryParse(s.TrimStart('#'), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v) ? Art.Rgb(v) : or; }

        /// <summary>about.txt of a collection: name, name:pt-BR, author, license, source; and, if it has them, hint, hint:pt-BR, main, edge, glow, left, right and trail.</summary>
        public static Dictionary<string, string> About(string folder)
        {
            return File.ReadAllLines(Path.Combine(folder, "about.txt"), Encoding.UTF8).Select(l => l.Split(new[] { '=' }, 2)).Where(p => p.Length == 2 && !p[0].StartsWith(";") && p[1].Trim().Length > 0).GroupBy(p => p[0].Trim()).ToDictionary(g => g.Key, g => g.Last()[1].Trim());
        }

        /// <summary>The ones that come with Vitra (group "vitra") or from the community, each group in its folder.</summary>
        public static List<Family> Shipped(string group, string at = null)
        {
            var l = new List<Family>(); at = at ?? Path.Combine(Store.Home, group == "vitra" ? "collections" : "cursors"); if (!Directory.Exists(at)) return l;
            foreach (var d in Directory.GetDirectories(at).OrderBy(d => d)) try { var f = new Imported(d, group); if (f.all.Count > 0) l.Add(f); } catch (Exception ex) { MuteFlow.Log.Error("Shipped cursors", ex); }
            return l;
        }

        public override bool Has(Role r) { return all.ContainsKey(r); }
        public override int Frames(Role r) { return Has(r) ? Get(r).Frames.Count : 1; }
        public override int Pace(Role r) { return Has(r) ? Get(r).Pace : 0; }
        public override Point Aim(Role r) { if (!Has(r)) return base.Aim(r); var s = Get(r).Frames[0].Last(); return new Point(s.X * 64, s.Y * 64); }
        public override void Body(Art a, Geometry g, bool small) { }
        public override void Arrow(Art a) { }
        public override void Busy(Art a) { }
        protected override void Draw(Art a, Role r)
        {
            if (!Has(r)) return; var one = Get(r); int n = one.Frames.Count; var f = one.Frames[(int)Math.Round(a.T * n) % n];
            var s = f.FirstOrDefault(x => x.Size >= a.Pixels) ?? f.Last();
            var g = new DrawingGroup(); RenderOptions.SetBitmapScalingMode(g, a.Pixels % s.Size == 0 ? BitmapScalingMode.NearestNeighbor : BitmapScalingMode.HighQuality);
            // Every frame around the same point, as Windows does.
            var hot = one.Frames[0].Last(); double dx = (hot.X - s.X) * 64, dy = (hot.Y - s.Y) * 64; if (Math.Abs(dx) < 1.5) dx = 0; if (Math.Abs(dy) < 1.5) dy = 0;
            g.Children.Add(new ImageDrawing(s.Image, new Rect(dx, dy, 64, 64))); a.D.DrawDrawing(g);
        }

        // ------------------------------------------------------------------ the user's collections

        public static string Home { get { return Environment.GetEnvironmentVariable("VITRA_MYCURSORS") ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Vitra\MyCursors"); } }

        public static List<Family> Load()
        {
            var l = new List<Family>(); if (!Directory.Exists(Home)) return l;
            foreach (var d in Directory.GetDirectories(Home).OrderBy(d => d)) try { var f = new Imported(d); if (f.all.Count > 0) l.Add(f); } catch (Exception ex) { MuteFlow.Log.Error("Imported cursors", ex); }
            return l;
        }

        /// <summary>One file offered by the user.</summary>
        public sealed class Item { public string Name; public byte[] Bytes; public Role? Role; public Loaded Look; }

        static readonly string[] Kinds = { ".cur", ".ani", ".png", ".ico" };

        /// <summary>Reads files, or a .zip with them, and guesses what each one is for.</summary>
        public static List<Item> Offer(IEnumerable<string> paths, out string title)
        {
            var items = new List<Item>(); string inf = null; title = null; var list = paths.ToList();
            // An .inf says which file is which: the ones in the same folder come with it.
            foreach (var p in list.ToArray()) if (Path.GetExtension(p).ToLowerInvariant() == ".inf") foreach (var f in Directory.GetFiles(Path.GetDirectoryName(p))) if (Kinds.Contains(Path.GetExtension(f).ToLowerInvariant()) && !list.Contains(f)) list.Add(f);
            foreach (var p in list)
            {
                string kind = Path.GetExtension(p).ToLowerInvariant(); if (new FileInfo(p).Length > 64 << 20) continue;
                if (kind == ".zip")
                {
                    if (title == null) title = Path.GetFileNameWithoutExtension(p);
                    // Read in memory: nothing in the archive says where to write.
                    using (var s = File.OpenRead(p)) using (var z = new ZipArchive(s, ZipArchiveMode.Read)) foreach (var e in z.Entries.Take(2000))
                    {
                        string k = Path.GetExtension(e.Name).ToLowerInvariant(); bool rules = k == ".inf"; if (e.Length > 16 << 20 || items.Count >= 120 || !rules && !Kinds.Contains(k)) continue;
                        var b = Bytes(e.Open(), 16 << 20); if (b == null) continue; if (rules) { if (inf == null) inf = Decode(b); } else Add(items, e.Name, b);
                    }
                }
                else if (kind == ".inf") { if (inf == null) inf = Decode(File.ReadAllBytes(p)); }
                else if (Kinds.Contains(kind) && items.Count < 120) Add(items, Path.GetFileName(p), File.ReadAllBytes(p));
            }
            if (title == null && list.Count > 0) title = Path.GetFileName(Path.GetDirectoryName(list[0]));
            var said = inf == null ? new Dictionary<string, Role>(StringComparer.OrdinalIgnoreCase) : Rules(inf, ref title); var used = new HashSet<Role>();
            foreach (var i in items) { Role r; if (said.TryGetValue(i.Name, out r) && used.Add(r)) i.Role = r; }
            bool pair = items.Any(i => Clean(i.Name).EndsWith("cursor")) && items.Any(i => Clean(i.Name).EndsWith("pointer")); // as pages of cursors name them
            foreach (var i in items.Where(i => i.Role == null).OrderBy(i => i.Name.Length)) { var r = pair && Clean(i.Name).EndsWith("pointer") ? Role.Hand : pair && Clean(i.Name).EndsWith("cursor") ? Role.Arrow : Guess(i.Name); if (r != null && used.Add(r.Value)) i.Role = r; }
            if (items.Count == 1 && items[0].Role == null) items[0].Role = Role.Arrow;
            return items.OrderBy(i => i.Role == null ? 99 : (int)i.Role.Value).ThenBy(i => i.Name).ToList();
        }
        static void Add(List<Item> l, string name, byte[] b) { try { l.Add(new Item { Name = name, Bytes = b, Look = Loaded.Read(name, b, Role.Arrow) }); } catch (Exception) { MuteFlow.Log.Info("Not a cursor: " + Path.GetExtension(name)); } }
        static byte[] Bytes(Stream s, int most) { using (s) { var m = new MemoryStream(); var b = new byte[65536]; int n; while ((n = s.Read(b, 0, b.Length)) > 0) { m.Write(b, 0, n); if (m.Length > most) return null; } return m.ToArray(); } }
        static string Decode(byte[] b) { return b.Length > 2 && b[0] == 0xFF && b[1] == 0xFE ? Encoding.Unicode.GetString(b) : b.Length > 3 && b[0] == 0xEF ? Encoding.UTF8.GetString(b) : Encoding.Default.GetString(b); }

        static string Clean(string s)
        {
            var o = new StringBuilder(); foreach (char c in Path.GetFileNameWithoutExtension(s).ToLowerInvariant().Normalize(NormalizationForm.FormD)) if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) o.Append(char.IsLetterOrDigit(c) ? c : ' ');
            return Regex.Replace(o.ToString(), " +", " ").Trim();
        }

        // What packs call each state, from the most particular to the most general.
        static readonly KeyValuePair<Role, string>[] Names =
        {
            P(Role.AppStarting, "appstarting|app starting|working|work|background|segundo plano|trabalhando"), P(Role.SizeNWSE, "nwse|dgn1|diagonal ?(resize)? ?1|diag1|diagonal1|lnwse"), P(Role.SizeNESW, "nesw|dgn2|diagonal ?(resize)? ?2|diag2|diagonal2"),
            P(Role.SizeNS, "sizens|size ns|vert|vertical|vertical resize|ns"), P(Role.SizeWE, "sizewe|size we|horz|horizontal|horiz|we|ew"), P(Role.SizeAll, "sizeall|size all|move|mover|fleur"), P(Role.UpArrow, "uparrow|up arrow|up|alternate|alternativo|alternativa"),
            P(Role.NWPen, "nwpen|pen|handwriting|caneta|escrita|pencil|lapis"), P(Role.IBeam, "ibeam|beam|text|texto|select text"), P(Role.No, "no|unavailable|unavailiable|forbidden|indisponivel|proibido|not allowed"), P(Role.Crosshair, "cross|crosshair|precision|precisao|cruz|mira"),
            P(Role.Help, "help|ajuda|question"), P(Role.Person, "person|pessoa"), P(Role.Pin, "pin|location|local|localizacao"), P(Role.Wait, "wait|busy|loading|ocupado|espera|carregando"), P(Role.Hand, "hand|link|mao|pointing"),
            P(Role.Arrow, "arrow|normal|pointer|default|cursor|seta|padrao|normal select"),
        };
        static KeyValuePair<Role, string> P(Role r, string s) { return new KeyValuePair<Role, string>(r, s); }
        static Role? Guess(string name)
        {
            string s = Clean(name); string spaced = Clean(Regex.Replace(Path.GetFileNameWithoutExtension(name), "([a-z])([A-Z])", "$1 $2"));
            foreach (var n in Names) if (Regex.IsMatch(s, "\\b(" + n.Value + ")\\b") || Regex.IsMatch(spaced, "\\b(" + n.Value + ")\\b")) return n.Key;
            return null;
        }

        static readonly Role[] Order = { Role.Arrow, Role.Help, Role.AppStarting, Role.Wait, Role.Crosshair, Role.IBeam, Role.NWPen, Role.No, Role.SizeNS, Role.SizeWE, Role.SizeNWSE, Role.SizeNESW, Role.SizeAll, Role.UpArrow, Role.Hand, Role.Pin, Role.Person };
        /// <summary>The scheme that an .inf installs: its files in Windows' order.</summary>
        static Dictionary<string, Role> Rules(string inf, ref string title)
        {
            var d = new Dictionary<string, Role>(StringComparer.OrdinalIgnoreCase); var words = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (Match m in Regex.Matches(inf, "^\\s*([\\w.]+)\\s*=\\s*\"?([^\"\\r\\n]*)\"?", RegexOptions.Multiline)) words[m.Groups[1].Value] = m.Groups[2].Value.Trim();
            Func<string, string> fill = s => Regex.Replace(s, "%([\\w.]+)%", x => { string v; return words.TryGetValue(x.Groups[1].Value, out v) ? v : x.Value; });
            string best = Regex.Matches(inf, "\"([^\"\\r\\n]*)\"").Cast<Match>().Select(m => m.Groups[1].Value).OrderByDescending(s => s.Count(c => c == ',')).FirstOrDefault(); string name;
            if (words.TryGetValue("SCHEME_NAME", out name) && name.Length > 0) title = name;
            if (best == null || best.Count(c => c == ',') < 4) return d; int n = 0;
            foreach (var part in best.Split(',')) { if (n >= Order.Length) break; string f = fill(part).Trim().Trim('"'); f = f.Substring(f.LastIndexOf('\\') + 1); if (f.Length > 0 && !d.ContainsKey(f)) d[f] = Order[n]; n++; }
            return d;
        }

        /// <summary>Keeps the chosen files as a new collection.</summary>
        public static Family Save(string name, IEnumerable<Item> items)
        {
            string slug = Regex.Replace(Clean(name).Replace(' ', '-'), "[^a-z0-9-]", ""); if (slug.Length == 0) slug = "cursors"; if (slug.Length > 40) slug = slug.Substring(0, 40);
            string at = Path.Combine(Home, slug); for (int i = 2; Directory.Exists(at); i++) at = Path.Combine(Home, slug + "-" + i);
            Directory.CreateDirectory(at);
            foreach (var i in items.Where(i => i.Role != null)) File.WriteAllBytes(Path.Combine(at, i.Role.Value + Path.GetExtension(i.Name).ToLowerInvariant()), i.Bytes);
            File.WriteAllText(Path.Combine(at, "name.txt"), name); var f = new Imported(at); Collection.All.Add(f); return f;
        }

        public static void Remove(Family f)
        {
            var mine = f as Imported; if (mine == null || !mine.Mine) return; Collection.All.Remove(f);
            string root = Path.GetFullPath(Home) + "\\", full = Path.GetFullPath(mine.Folder); if (full.StartsWith(root, StringComparison.OrdinalIgnoreCase) && Directory.Exists(full)) Directory.Delete(full, true);
        }
    }
}
