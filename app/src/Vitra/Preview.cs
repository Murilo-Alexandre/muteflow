using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using MuteFlow;

namespace Vitra
{
    static class Scene
    {
        public static readonly string[] Apps = { "#3B82FF", "#FFB547", "#47E3A0", "#FF5C6C", "#B45CFF", "#2BD6FF", "#F5F8FF" };

        public static Brush Wallpaper()
        {
            var b = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
            b.GradientStops.Add(new GradientStop(StylePreset.Hex("#0E2A5E"), 0)); b.GradientStops.Add(new GradientStop(StylePreset.Hex("#3E3AA8"), 0.45));
            b.GradientStops.Add(new GradientStop(StylePreset.Hex("#B14A9B"), 0.8)); b.GradientStops.Add(new GradientStop(StylePreset.Hex("#F08A5D"), 1));
            b.Freeze();
            return b;
        }

        static double N(Func<string, string> get, string key, double usual)
        {
            double v; return double.TryParse(get(key), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : usual;
        }

        /// <summary>"RRGGBB", or with how opaque before it.</summary>
        static bool Ink(string text, out Color c)
        {
            c = Colors.Transparent; uint v; text = (text ?? "").TrimStart('#');
            if (text.Length != 6 && text.Length != 8 || !uint.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out v)) return false;
            c = Color.FromArgb(text.Length == 8 ? (byte)(v >> 24) : (byte)255, (byte)(v >> 16), (byte)(v >> 8), (byte)v); return true;
        }

        static bool On(Func<string, string> get, string key) { string v = get(key); return v == "1" || v == "true"; }

        /// <summary>The dock with these values; `mouse` is along it, `amount` how much of the wave there is.</summary>
        public static void Dock(DrawingContext dc, Func<string, string> get, double width, double height, double scale, double mouse, double amount)
        {
            string kind = get("appearance.background");
            double size = N(get, "icons.size", 24) * scale, gap = N(get, "icons.spacing", 20) * scale, tall = N(get, "appearance.height", 44) * scale;
            double edge = N(get, "appearance.edgeDistance", 2) * scale, radius = Math.Min(N(get, "appearance.cornerRadius", 25) * scale, tall / 2), pad = N(get, "appearance.padding", 8) * scale;
            double grow = On(get, "animation.enabled") ? N(get, "animation.scale", 160) / 100 - 1 : 0, reach = N(get, "animation.radius", 110) * scale;
            string shape = get("appearance.shape"); bool pieces = shape == "pieces" || shape == "groups", each = shape == "pieces";
            bool wave = On(get, "liquid.enabled") && !each, jump = get("animation.motion") == "lift", fan = get("animation.motion") == "fan";
            double force = N(get, "liquid.intensity", 100) / 100, wide = N(get, "liquid.reach", 100) * scale;
            int n = (int)N(get, "picture.icons", Apps.Length);
            double total = n * (size + gap), start = (width - total) / 2, bottom = height - edge, middle = bottom - tall / 2;
            Func<double, double> bell = d => { double t = Math.Abs(d) / Math.Max(1, reach); return t >= 1 ? 0 : (Math.Cos(t * Math.PI) + 1) / 2; };
            var mags = new double[n]; double sum = 0;
            for (int i = 0; i < n; i++) { double at = start + (i + 0.5) * (size + gap); mags[i] = 1 + grow * amount * bell(mouse - at); if (!jump) sum += (mags[i] - 1) * size; }
            double x0 = start - pad - (grow > 0 ? sum / 2 : 0), x1 = start + total + pad + (grow > 0 ? sum / 2 : 0);
            { double least = Math.Min(width, N(get, "appearance.minWidth", 0) * scale); if (x1 - x0 < least) { x0 = (width - least) / 2; x1 = (width + least) / 2; } }
            Color c;
            if (!Ink(get("appearance.color"), out c)) c = StylePreset.Hex("#1B1D27");
            double op = N(get, "appearance.opacity", 70) / 100;
            double alpha = kind == "transparent" ? 0 : kind == "solid" ? op : kind == "liquid" ? op * 0.42 : kind == "native" ? 0.85 : op * 0.75;
            // Each piece from where to where, and how much taller it is.
            var parts = new System.Collections.Generic.List<double[]>();
            if (!pieces) parts.Add(new[] { x0, x1, 0.0 });
            else
            {
                double cut = N(get, "appearance.gap", 6) * scale / 2, p0 = start - (grow > 0 ? sum / 2 : 0);
                for (int i = 0; i < n; i++)
                {
                    double slot = size * (jump ? 1 : mags[i]) + gap;
                    if (each || i == 0 || i == 1 || i == n - 2) parts.Add(new[] { p0 + cut, p0 + slot - cut, each ? (mags[i] - 1) * size : 0 }); else parts[parts.Count - 1][1] = p0 + slot - cut;
                    p0 += slot;
                }
            }
            double rounded = radius, x00 = x0, x11 = x1;
            var g = new StreamGeometry();
            using (var s = g.Open())
            foreach (var part in parts)
            {
                x0 = part[0]; x1 = part[1]; radius = Math.Min(rounded, (x1 - x0) / 2);
                double top = bottom - tall - part[2], lift = wave && grow > 0 ? (size * grow + 5 * scale * force) * amount : 0;
                s.BeginFigure(new Point(x0 + radius, bottom), true, true);
                s.ArcTo(new Point(x0, bottom - radius), new Size(radius, radius), 0, false, SweepDirection.Clockwise, true, true);
                s.LineTo(new Point(x0, top + radius), true, true);
                s.ArcTo(new Point(x0 + radius, top), new Size(radius, radius), 0, false, SweepDirection.Clockwise, true, true);
                for (double x = x0 + radius; x < x1 - radius; x += 3)
                {
                    double t = Math.Min(1, Math.Abs(x - mouse) / Math.Max(1, wide)), ends = Math.Min(1, Math.Min(x - x0 - radius, x1 - radius - x) / (18 * scale));
                    s.LineTo(new Point(x, top - lift * (Math.Cos(t * Math.PI) + 1) / 2 * ends), true, true);
                }
                s.LineTo(new Point(x1 - radius, top), true, true);
                s.ArcTo(new Point(x1, top + radius), new Size(radius, radius), 0, false, SweepDirection.Clockwise, true, true);
                s.LineTo(new Point(x1, bottom - radius), true, true);
                s.ArcTo(new Point(x1 - radius, bottom), new Size(radius, radius), 0, false, SweepDirection.Clockwise, true, true);
            }
            x0 = x00; x1 = x11; radius = rounded; g.Freeze();
            Pen pen = null;
            if (On(get, "appearance.border") && kind != "native")
            {
                Color line; string own = get("appearance.borderColor") ?? "";
                if (own.Length == 0 || !Ink(own, out line)) line = Color.FromArgb(0x60, 255, 255, 255);
                pen = new Pen(new SolidColorBrush(line), 1);
            }
            byte seen = (byte)(Math.Max(0, Math.Min(1, alpha)) * 255);
            Brush fill = new SolidColorBrush(Color.FromArgb(seen, c.R, c.G, c.B));
            Color second; string two = get("appearance.color2") ?? "";
            if (two.Length > 0 && kind != "native" && Ink(two, out second)) fill = new LinearGradientBrush(Color.FromArgb(seen, c.R, c.G, c.B), Color.FromArgb(seen, second.R, second.G, second.B), 90);
            dc.DrawGeometry(fill, pen, g);
            if (On(get, "appearance.highlight") || kind == "liquid")
            {
                var shine = new LinearGradientBrush(Color.FromArgb(0x38, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90);
                dc.DrawGeometry(shine, null, g);
            }
            double pos = start - (grow > 0 ? sum / 2 : 0);
            for (int i = 0; i < n; i++)
            {
                double w = size * (jump ? 1 : mags[i]), slot = w + gap, cx = pos + slot / 2, foot = middle + size / 2 - (jump ? (mags[i] - 1) * size : 0);
                if (i == 3) { foot -= N(get, "picture.leap", 0) * size; double more = N(get, "picture.pulse", 0) * w; w += more; foot += more / 2; }
                var r = new Rect(cx - w / 2, foot - w, w, w);
                string tile = get("icons.tile"), mark = get("elements.mark"); double room = N(get, "icons.tileSize", 7) * scale * w / size; Color ink;
                if (tile == "solid" || tile == "glass")
                {
                    if (!Ink(get("icons.tileColor"), out ink)) ink = StylePreset.Hex("#202024");
                    var at = r; at.Inflate(room, room); double k = at.Width / 2 * N(get, "icons.tileCorners", 40) / 100, o = N(get, "icons.tileOpacity", 60) / 100 * (tile == "glass" ? 0.6 : 1);
                    dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb((byte)(255 * o), ink.R, ink.G, ink.B)), tile == "glass" ? new Pen(Theme.Brush("#48FFFFFF"), 0.8) : null, at, k, k);
                }
                bool open = On(get, "elements.indicators") && i % 3 != 2, used = i == 1;
                if (open && !string.IsNullOrEmpty(mark) && mark != "windows")
                {
                    Color a, b; if (!Ink(get("elements.markColor"), out a)) a = StylePreset.Hex("#4CC2FF"); if (!Ink(get("elements.othersColor"), out b)) b = Color.FromArgb(0x90, 0xF0, 0xF0, 0xF0);
                    var paint = new SolidColorBrush(used ? a : b); double z = N(get, "elements.markSize", 100) / 100 * scale, low = bottom - Math.Max(2.5 * z, (tall - size) / 4);
                    if (mark == "dot") dc.DrawEllipse(paint, null, new Point(cx, low), (used ? 2.5 : 2) * z, (used ? 2.5 : 2) * z);
                    else if (mark == "outline" || mark == "fill")
                    {
                        var at = r; bool with = tile == "solid" || tile == "glass"; at.Inflate(with ? room : 6 * scale, with ? room : 6 * scale); double k = at.Width / 2 * (with ? N(get, "icons.tileCorners", 40) / 100 : 0.4);
                        if (mark == "fill") paint.Opacity = used ? 0.45 : 0.35;
                        dc.DrawRoundedRectangle(mark == "fill" ? paint : null, mark == "fill" ? null : new Pen(paint, 1.6 * z), at, k, k);
                    }
                    else { double l = mark == "line" ? (used ? 16 : 6) * z : mark == "wide" ? size * (used ? 1 : 0.6) : (used ? 20 : 8) * z, y = mark == "top" ? r.Top - 4 * z : low; dc.DrawRoundedRectangle(paint, null, new Rect(cx - l / 2, y - 1.4 * z, l, 2.8 * z), 1.4 * z, 1.4 * z); }
                    open = false;
                }
                bool leans = fan && amount > 0;
                if (leans) dc.PushTransform(new RotateTransform(Math.Max(-40, Math.Min(40, Math.Sin(Math.Max(-1, Math.Min(1, (start + (i + 0.5) * (size + gap) - mouse) / Math.Max(1, reach))) * Math.PI) * 60 * grow * amount)), cx, foot));
                dc.DrawRoundedRectangle(Theme.Brush(Apps[i]), null, r, w * 0.26, w * 0.26);
                if (leans) dc.Pop();
                if (open) dc.DrawRoundedRectangle(Theme.Brush(used ? "#FF4CC2FF" : "#99FFFFFF"), null, new Rect(cx - (used ? 5 : 3) * scale, bottom - 4.5 * scale, (used ? 10 : 6) * scale, 2.6 * scale), 1.3 * scale, 1.3 * scale);
                pos += slot;
            }
        }
    }

    /// <summary>A small picture of a choice: the dock or the island, as they would be with these values.</summary>
    public sealed class StylePicture : FrameworkElement
    {
        readonly Module m; readonly string list; readonly System.Collections.Generic.Dictionary<string, string> own;
        public StylePicture(Module m, string list, System.Collections.Generic.Dictionary<string, string> own, string draw = null) { this.m = m; this.list = list; this.own = own; this.draw = draw; IsHitTestVisible = false; }
        readonly string draw;
        DispatcherTimer timer; readonly System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch(); double seconds;

        /// <summary>It shows a movement, while the mouse is on its card.</summary>
        public bool Moves { get { return list == "Dock/motion" || list == "Dock/animation.launch" || list == "Island/motion.feel" || list.StartsWith("Animations/"); } }

        public void Play(bool on)
        {
            if (timer == null) { timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) }; timer.Tick += delegate { if (!IsVisible) { Play(false); return; } seconds = clock.Elapsed.TotalSeconds; InvalidateVisual(); }; }
            if (on) { clock.Restart(); timer.Start(); } else { timer.Stop(); clock.Reset(); seconds = 0; InvalidateVisual(); }
        }

        string Get(string key) { string v; return own.TryGetValue(key, out v) ? v : m.Get(key); }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight; var r = new Rect(0, 0, w, h);
            dc.PushClip(new RectangleGeometry(r, 9, 9));
            dc.DrawRectangle(Scene.Wallpaper(), null, r);
            if (m.Id == "Dock")
            {
                bool motion = list == "Dock/motion"; string start = list == "Dock/animation.launch" ? own["animation.launch"] : "none"; double x = seconds == 0 ? 0.21 : seconds % 2.2, leap = 0, pulse = 0;
                if (start == "bounce") { int k = (int)(x / 0.42); double u = x / 0.42 - k; if (k < 3) leap = 4 * u * (1 - u) * 0.55 * Math.Pow(0.8, k); }
                if (start == "pulse" && x < 0.9) pulse = 0.22 * Math.Sin(x / 0.9 * 3 * Math.PI) * (1 - x / 0.9) + (seconds == 0 ? 0.12 : 0);
                double place = 0.5 + (seconds > 0 ? 0.3 * Math.Sin(seconds * 2.1) : 0);
                bool near = list == "Dock/icons.tile" || list == "Dock/elements.mark" || list == "Dock/appearance.shape";
                if (list == "Dock/form") { Form(dc, w, h); dc.Pop(); return; }
                Func<string, string> get = k => near && k == "picture.icons" ? "4" : near && k == "icons.spacing" ? "16" : k == "picture.leap" ? leap.ToString(CultureInfo.InvariantCulture) : k == "picture.pulse" ? pulse.ToString(CultureInfo.InvariantCulture) : k == "icons.size" ? "24" : k == "icons.spacing" ? "9" : k == "appearance.edgeDistance" ? (Get("appearance.minWidth") == "4000" ? "0" : "6") : motion && k == "animation.scale" ? "170" : motion && k == "animation.radius" ? "70" : motion && k == "appearance.minWidth" ? "0" : motion && k == "liquid.reach" ? "60" : k == "liquid.intensity" ? "100" : Get(k);
                Scene.Dock(dc, get, w, h, near ? 0.82 : 0.55, w * place, motion ? 1 : 0);
            }
            else if (m.Id == "Start") Start(dc, w, h);
            else if (m.Id == "Center") Center(dc, w, h);
            else if (m.Id == "Animations") Window(dc, w, h);
            else if (m.Id == "Glass") Glass(dc, w, h);
            else if (m.Id == "Capture") { var one = System.Linq.Enumerable.First(own); Capture.Try.Card(dc, one.Key, one.Value, w, h); }
            else Island(dc, w, h);
            dc.Pop();
        }

        /// <summary>Only the outline of the bar, and where it is.</summary>
        void Form(DrawingContext dc, double w, double h)
        {
            double wide = double.Parse(own["appearance.minWidth"], CultureInfo.InvariantCulture), edge = double.Parse(own["appearance.edgeDistance"], CultureInfo.InvariantCulture) * 0.9, round = double.Parse(own["appearance.cornerRadius"], CultureInfo.InvariantCulture) * 0.5, tall = 19;
            double l = wide >= 4000 ? w : wide > 3000 ? w - 12 : 88;
            var at = new Rect((w - l) / 2, h - tall - edge, l, tall); round = Math.Min(round, tall / 2);
            dc.DrawRoundedRectangle(Theme.Brush("#B0101622"), new Pen(Theme.Brush("#70FFFFFF"), 1), at, round, round);
            for (int i = 0; i < 5; i++) dc.DrawRoundedRectangle(Theme.Brush(Scene.Apps[i]), null, new Rect(w / 2 - 36 + i * 15.5, at.Top + 4.5, 10, 10), 2.8, 2.8);
        }

        /// <summary>A window over the wallpaper, with what is behind it as that effect shows it.</summary>
        void Glass(DrawingContext dc, double w, double h)
        {
            string v = System.Linq.Enumerable.First(own.Values); var at = new Rect(22, 9, w - 44, h - 20);
            for (int i = 0; i < 3; i++) dc.DrawEllipse(Theme.Brush(new[] { "#FFB347", "#4CE0A0", "#4CC2FF" }[i]), null, new Point(30 + i * 40, 48 - i * 11), 13, 13);
            dc.PushClip(new RectangleGeometry(at, 6, 6));
            if (v == "blur" || v == "acrylic")
            {
                dc.DrawRectangle(Scene.Wallpaper(), null, new Rect(0, 0, w, h));
                for (int i = 0; i < 3; i++)
                {
                    var c = StylePreset.Hex(new[] { "#FFB347", "#4CE0A0", "#4CC2FF" }[i]); var g = new RadialGradientBrush(Color.FromArgb(190, c.R, c.G, c.B), Color.FromArgb(0, c.R, c.G, c.B));
                    dc.DrawEllipse(g, null, new Point(30 + i * 40, 48 - i * 11), 24, 24);
                }
                dc.DrawRectangle(Theme.Brush(v == "blur" ? "#66202020" : "#A02C2C32"), null, at);
                if (v == "acrylic") for (int j = 0; j < 26; j++) for (int i = 0; i < 48; i++) if (Noise(i, j) > 0.6) dc.DrawRectangle(Theme.Brush("#12FFFFFF"), null, new Rect(at.X + i * 2, at.Y + j * 2.2, 1.2, 1.2));
            }
            else if (v == "mica" || v == "micaAlt") dc.DrawRectangle(new LinearGradientBrush(StylePreset.Hex(v == "mica" ? "#232634" : "#1B2040"), StylePreset.Hex(v == "mica" ? "#2C2430" : "#3A2038"), 20), null, at);
            else if (v == "solid") dc.DrawRectangle(Theme.Brush("#202020"), null, at);
            else { dc.DrawRectangle(Theme.Brush("#F4F6FA"), null, at); dc.DrawRectangle(Theme.Brush("#DDE2EC"), null, new Rect(at.X, at.Y, at.Width, 9)); }
            bool plain = v == "none"; Brush ink = Theme.Brush(plain ? "#A0404858" : "#B0FFFFFF");
            for (int i = 0; i < 3; i++) dc.DrawRoundedRectangle(ink, null, new Rect(at.X + 9, at.Y + 17 + i * 8, 52 - i * 12, 2.6), 1.3, 1.3);
            for (int i = 0; i < 3; i++) dc.DrawEllipse(ink, null, new Point(at.Right - 8 - i * 7, at.Y + 5), 1.5, 1.5);
            dc.Pop(); dc.DrawRoundedRectangle(null, new Pen(Theme.Brush("#60FFFFFF"), 1), at, 6, 6);
        }

        /// <summary>The panels at the right: notifications, calendar, and the quick settings beside.</summary>
        void Center(DrawingContext dc, double w, double h)
        {
            var part = (draw ?? Layouts.Now(m, "Center/theme").Draw).Split(' '); Color c = StylePreset.Hex("#" + part[0]); double op = double.Parse(part[1], CultureInfo.InvariantCulture) / 100, round = double.Parse(part[2], CultureInfo.InvariantCulture) * 0.4;
            if (list == "Center/look.material")
            {
                string v = own["look.material"]; Color mine; if (StylePreset.TryHex("#" + (m.Get("look.color") ?? "").TrimStart('#'), out mine)) c = mine; else if (v != "theme") c = StylePreset.Hex("#2B2D36");
                if (v != "theme") op = v == "glass" ? 0.4 : v == "solid" ? 1 : 0.06;
            }
            string key; own.TryGetValue("panels.theme", out key); bool one = key == "Unified", dense = key == "Densy", upright = key == "BetterControl11";
            var line = part[3] == "-" ? null : new Pen(new SolidColorBrush(StylePreset.Hex("#" + part[3])), 1); Brush fill = new SolidColorBrush(Color.FromArgb((byte)(op * 255), c.R, c.G, c.B)), text = Theme.Brush("#90FFFFFF"), faint = Theme.Brush("#38FFFFFF");
            double right = w - 8, wide = 44, gap = one ? 0 : 3;
            var top = new Rect(right - wide, 6, wide, 23); var days = new Rect(right - wide, 29 + gap, wide, h - 35 - gap); var quick = new Rect(right - wide * 2 - 5, h - 44, wide, 38);
            if (one) { dc.DrawRoundedRectangle(fill, line, new Rect(top.X, top.Y, wide, h - 12), round, round); } else { dc.DrawRoundedRectangle(fill, line, top, round, round); dc.DrawRoundedRectangle(fill, line, days, round, round); }
            dc.DrawRoundedRectangle(fill, line, quick, round, round);
            for (int i = 0; i < (dense ? 3 : 2); i++) { double y = top.Y + 5 + i * (dense ? 6 : 8); dc.DrawRoundedRectangle(Theme.Brush(Scene.Apps[i]), null, new Rect(top.X + 5, y, 4.5, 4.5), 1.3, 1.3); dc.DrawRectangle(text, null, new Rect(top.X + 12, y + 0.4, 24 - i * 6, 1.5)); dc.DrawRectangle(faint, null, new Rect(top.X + 12, y + 3, 18, 1.3)); }
            for (int j = 0; j < 4; j++) for (int i = 0; i < 6; i++) { bool today = j == 1 && i == 3; dc.DrawEllipse(today ? Theme.Brush("#4CC2FF") : faint, null, new Point(days.X + 6.5 + i * 6.2, days.Y + 7 + j * 6.4), today ? 2.4 : 1.4, today ? 2.4 : 1.4); }
            for (int j = 0; j < 2; j++) for (int i = 0; i < 3; i++) dc.DrawRoundedRectangle(i + j == 0 || i + j == 2 ? Theme.Brush("#4CC2FF") : faint, null, new Rect(quick.X + 5 + i * 12, quick.Y + 5 + j * 8, 10, 5.5), Math.Min(2, round), Math.Min(2, round));
            if (upright) { for (int i = 0; i < 2; i++) { dc.DrawRoundedRectangle(faint, null, new Rect(quick.X + 14 + i * 12, quick.Y + 22, 3, 12), 1.5, 1.5); dc.DrawRoundedRectangle(Theme.Brush("#4CC2FF"), null, new Rect(quick.X + 14 + i * 12, quick.Y + 27, 3, 7), 1.5, 1.5); } }
            else for (int i = 0; i < 2; i++) { dc.DrawRoundedRectangle(faint, null, new Rect(quick.X + 5, quick.Y + 25 + i * 6, 34, 2), 1, 1); dc.DrawRoundedRectangle(Theme.Brush("#4CC2FF"), null, new Rect(quick.X + 5, quick.Y + 25 + i * 6, 22 - i * 8, 2), 1, 1); }
        }

        static double Noise(double x, double y) { double v = Math.Sin(x * 127.1 + y * 311.7) * 43758.5453; return v - Math.Floor(v); }
        static double Cloud(double x, double y)
        {
            double i = Math.Floor(x), j = Math.Floor(y), u = x - i, v = y - j; u = u * u * (3 - 2 * u); v = v * v * (3 - 2 * v);
            return (Noise(i, j) * (1 - u) + Noise(i + 1, j) * u) * (1 - v) + (Noise(i, j + 1) * (1 - u) + Noise(i + 1, j + 1) * u) * v;
        }
        static double Part(double x) { return Math.Max(0, Math.Min(1, x)); }

        /// <summary>A window in small pieces, going as that animation takes it; coming, the other way round.</summary>
        void Window(DrawingContext dc, double w, double h)
        {
            string style = System.Linq.Enumerable.First(own.Values), what = list.Substring(11); if (style == "same") style = m.Get("minimize.style");
            bool goes = what.StartsWith("minimize") || what.StartsWith("close"); double t = seconds == 0 ? 0.42 : Part(seconds % 1.7 / 1.1);
            if (seconds > 0 && !goes) t = 1 - t;
            dc.DrawRectangle(Theme.Brush("#B0181A24"), null, new Rect(0, h - 9, w, 9));
            for (int i = 0; i < 5; i++) dc.DrawRoundedRectangle(Theme.Brush(Scene.Apps[i]), null, new Rect(w / 2 - 22 + i * 9, h - 7, 5, 5), 1.4, 1.4);
            const int nx = 22, ny = 14; double W = 74, H = 46, x0 = (w - W) / 2, y0 = 8, cw = W / nx, ch = H / ny, ix = w / 2 - 1.5, iy = h - 5;
            for (int j = 0; j < ny; j++) for (int i = 0; i < nx; i++)
            {
                double u = (i + 0.5) / nx, v = (j + 0.5) / ny, x = x0 + i * cw, y = y0 + j * ch, a = 1, sx = 1, sy = 1, hot = 0;
                switch (style)
                {
                    case "genie": { double p = Part(t * 1.65 - (1 - v) * 0.65), q = p * p * (3 - 2 * p); y = y + (iy - y) * q; x = ix + (x - ix) * (1 - q); sx = 1 - q; sy = 1 + 0.6 * Math.Sin(q * Math.PI) - 0.5 * q; if (p >= 1) a = 0; break; }
                    case "windows10": { double k = 1 - 0.75 * t; x = w / 2 + (x - w / 2) * k; y = iy + (y - iy) * k; sx = sy = k; a = 1 - t * t; break; }
                    case "ink_splash": a = Cloud(u * 4, v * 3) * 0.55 + Math.Sqrt((u - 0.5) * (u - 0.5) + (v - 0.5) * (v - 0.5)) * 0.65 > t * 1.05 ? 1 : 0; break;
                    case "scorch": { double d = (1 - u) * 0.55 + (1 - v) * 0.4 + Cloud(u * 5, v * 4) * 0.25 - t * 1.25; a = d > 0 ? 1 : 0; hot = d > 0 && d < 0.14 ? 1 - d / 0.14 : 0; break; }
                    case "splinter": { double gx = Math.Floor(u * 5 + Cloud(v * 4, u * 3) * 0.8), gy = Math.Floor(v * 4 + Cloud(u * 5, v * 2) * 0.8), p = Part(t * 1.5 - Noise(gx, gy) * 0.5); x += (gx / 5 - 0.4) * 40 * p; y += (gy / 4 - 0.4) * 30 * p; a = 1 - p; break; }
                    case "mirage": x += Math.Sin(v * 24 + t * 14) * 7 * t; a = 1 - t; break;
                    case "stipple": { double k = Part(1.5 - t * 1.6 - Noise(i, j) * 0.3); sx = sy = k; x += cw * (1 - k) / 2; y += ch * (1 - k) / 2; if (k <= 0) a = 0; break; }
                    case "swell": { double k = 1 + 0.25 * t; x = w / 2 + (x - w / 2) * k; y = y0 + H / 2 + (y - y0 - H / 2) * k; sx = sy = k; a = 1 - t; break; }
                    case "thanos": { double p = Part((t - u * 0.6) / 0.4); x += p * (18 + 16 * Noise(i, j)); y -= p * 14 * Noise(j, i); sx = sy = 1 - 0.55 * p; a = 1 - p; break; }
                    case "shatter": { double p = t * t, k = 0.6 + Noise(i / 2, j / 2) * 0.8; x += (u - 0.5) * 90 * p * k; y += ((v - 0.5) * 70 + 20 * t) * p * k; a = 1 - Part(t * 1.5 - 0.5); sx = sy = 1 - 0.3 * t; break; }
                    case "perlin": { double d = Cloud(u * 7, v * 5) - t * 1.15 + 0.08; a = d > 0 ? 1 : 0; hot = d > 0 && d < 0.1 ? 0.8 : 0; break; }
                    case "glitch": { double k = Math.Floor(t * 14); if (Noise(j / 2, k) > 0.55) x += (Noise(j / 2, k + 9) - 0.5) * 26 * (0.3 + t); a = Noise(k, 3) > 0.85 * (1.3 - t) && t > 0.5 ? 0.2 : 1 - Part(t * 3 - 2); break; }
                    case "tv_off": { double p = Part(t / 0.42), q = Part((t - 0.42) / 0.36), k = 1 - 0.96 * p; y = y0 + H / 2 + (y - y0 - H / 2) * k; sy = Math.Max(0.06, k); x = w / 2 + (x - w / 2) * (1 - q); sx = 1 - q; hot = -p; a = q >= 1 ? 0 : 1; break; }
                    case "pixel_melt": { double p = Part(t * 1.5 - Noise(i / 2, 1) * 0.5); y += p * p * 46; a = 1 - p * p; break; }
                    default: a = 1 - t; break;
                }
                if (a <= 0.01 || sx <= 0 || sy <= 0) continue;
                Color c = j == 0 || j == 1 ? StylePreset.Hex(i == nx - 2 && j == 0 ? "#FF5C6C" : "#3A4256") : i < 6 ? StylePreset.Hex("#DDE3F0") : j > 3 && j < 12 && j % 2 == 0 && i > 7 && i < 19 - j % 5 ? StylePreset.Hex("#9FB0D0") : StylePreset.Hex("#F6F8FC");
                if (hot > 0) c = Color.FromRgb(255, (byte)(120 + 80 * (1 - hot)), 40); else if (hot < 0) c = Color.FromRgb((byte)(c.R + (255 - c.R) * -hot), (byte)(c.G + (255 - c.G) * -hot), 255);
                c.A = (byte)(255 * a); dc.DrawRectangle(new SolidColorBrush(c), null, new Rect(x, y, cw * sx + 0.35, ch * sy + 0.35));
            }
        }

        /// <summary>The Start menu: "color opacity corners border shape" of the theme, and what is chosen over it.</summary>
        void Start(DrawingContext dc, double w, double h)
        {
            string given = draw;
            if (given == null) { var now = Layouts.Now(m, "Start/theme"); given = now.Draw; }
            var part = given.Split(' '); string kind = part[4]; Color c = StylePreset.Hex("#" + part[0]); double op = double.Parse(part[1], CultureInfo.InvariantCulture) / 100, round = double.Parse(part[2], CultureInfo.InvariantCulture) * 0.42;
            string v;
            if (list == "Start/look.material")
            {
                v = own["look.material"]; Color mine; if (StylePreset.TryHex("#" + (m.Get("look.color") ?? "").TrimStart('#'), out mine)) c = mine; else if (v != "theme") c = StylePreset.Hex("#2B2D36");
                if (v != "theme") op = v == "glass" ? 0.4 : v == "solid" ? 1 : 0.06;
            }
            if (list == "Start/menu.layout") { v = own["menu.layout"]; if (v == "newLayoutSideBySide") kind = "side"; else if (v == "disableNewLayoutKeepPhoneLink") kind = "pinned"; else if (v != "") kind = "menu"; }
            dc.DrawRectangle(Theme.Brush("#B0181A24"), null, new Rect(0, h - 9, w, 9));
            for (int i = 0; i < 5; i++) dc.DrawRoundedRectangle(Theme.Brush(Scene.Apps[i]), null, new Rect(w / 2 - 22 + i * 9, h - 7, 5, 5), 1.4, 1.4);
            double wide = kind == "side" || kind == "side10" || kind == "tiles" ? 78 : kind == "corner" ? 44 : kind == "list" ? 74 : kind == "search" ? 74 : kind == "center" ? 72 : 56, tall = kind == "search" ? 14 : kind == "list" ? 42 : kind == "center" ? 46 : 54;
            var at = kind == "full" ? new Rect(0, 0, w, h - 9) : new Rect(kind == "side10" || kind == "tiles" ? 0 : kind == "corner" ? 6 : (w - wide) / 2, kind == "center" || kind == "list" ? 8 : h - 13 - tall + (kind == "side10" || kind == "tiles" ? 4 : 0), wide, tall);
            var line = part[3] == "-" ? null : new Pen(new SolidColorBrush(StylePreset.Hex("#" + part[3])), 1);
            dc.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb((byte)(op * 255), c.R, c.G, c.B)), line, at, round, round);
            Brush text = Theme.Brush("#90FFFFFF"), faint = Theme.Brush("#38FFFFFF");
            if (kind == "search") { dc.DrawRoundedRectangle(faint, null, new Rect(at.X + 6, at.Y + 4, at.Width - 12, 6), 3, 3); return; }
            double x = at.X + 6, y = at.Y + 5, inner = at.Width - 12;
            dc.DrawRoundedRectangle(faint, null, new Rect(x, y, inner, 5), 2.5, 2.5); y += 9;
            if (kind == "list") { for (int i = 0; i < 4; i++, y += 6.6) { dc.DrawRoundedRectangle(Theme.Brush(Scene.Apps[i]), null, new Rect(x, y, 4.5, 4.5), 1.3, 1.3); dc.DrawRectangle(text, null, new Rect(x + 8, y + 1.4, 26 + i * 5 % 14, 1.7)); } return; }
            if (kind == "cards") { dc.DrawRoundedRectangle(faint, null, new Rect(x - 2, y - 2, inner + 4, 22), 4, 4); dc.DrawRoundedRectangle(faint, null, new Rect(x - 2, y + 22, inner + 4, 14), 4, 4); }
            bool half = kind == "side" || kind == "side10" || kind == "tiles"; double left = half ? 22 : 0;
            if (half) for (int i = 0; i < 5; i++) { dc.DrawRoundedRectangle(Theme.Brush(Scene.Apps[i]), null, new Rect(x, y + i * 7, 4, 4), 1.2, 1.2); dc.DrawRectangle(text, null, new Rect(x + 6, y + 1.2 + i * 7, 11, 1.6)); }
            int across = Math.Max(3, (int)((inner - left) / 9)), rows = kind == "pinned" ? 4 : kind == "full" ? 4 : half || kind == "center" ? 4 : 2; double step = (inner - left) / across, icon = kind == "tiles" ? 8 : 5;
            for (int j = 0; j < rows; j++) for (int i = 0; i < across; i++) dc.DrawRoundedRectangle(Theme.Brush(Scene.Apps[(i + j * 3) % 7]), null, new Rect(x + left + i * step + (step - icon) / 2, y + j * 9, icon, kind == "tiles" ? 7 : icon), kind == "tiles" ? 0 : 1.4, kind == "tiles" ? 0 : 1.4);
            if (rows == 2) for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) { dc.DrawRoundedRectangle(faint, null, new Rect(x + i * inner / 2, y + 22 + j * 7, 4, 4), 1, 1); dc.DrawRectangle(text, null, new Rect(x + 6 + i * inner / 2, y + 23.2 + j * 7, 13, 1.5)); }
        }

        void Island(DrawingContext dc, double w, double h)
        {
            var glass = new LinearGradientBrush(Color.FromArgb(0x66, 255, 255, 255), Color.FromArgb(0x2A, 255, 255, 255), 90); var light = new Pen(Theme.Brush("#A0FFFFFF"), 1);
            Brush dark = Theme.Brush("#F2101218");
            string v; Rect at; double round;
            if (list == "Island/motion.feel")
            {
                // The spring that the island follows, opening and closing.
                string feel = own["motion.feel"]; double z = feel == "1" ? 1 : feel == "2" ? 0.5 : feel == "3" ? 0.9 : 0.72, pace = 8 / 0.42 * (feel == "3" ? 1.45 : 1), t = seconds % 2, open = seconds == 0 ? 1 : 0;
                if (seconds > 0) { bool closing = t > 1; double x = t % 1, o; if (feel == "4") o = 1; else if (z >= 1) o = 1 - Math.Exp(-pace * x) * (1 + pace * x); else { double d = pace * Math.Sqrt(1 - z * z); o = 1 - Math.Exp(-z * pace * x) * (Math.Cos(d * x) + z * pace / d * Math.Sin(d * x)); } open = closing ? 1 - o : o; }
                double wide = 40 + 58 * open, tall = Math.Max(4, 5 + 17 * open);
                at = new Rect(w / 2 - wide / 2, 7, wide, tall); dc.DrawRoundedRectangle(open > 0.4 ? dark : Theme.Brush("#E8E8EC"), null, at, tall / 2, tall / 2);
                if (open > 0.8) { dc.DrawRoundedRectangle(Theme.Brush("#E8FFFFFF"), null, new Rect(at.Left + 12, at.Top + tall / 2 - 2, 26, 4), 2, 2); dc.DrawEllipse(Theme.Brush("#64D2FF"), null, new Point(at.Right - 13, at.Top + tall / 2), 2.8, 2.8); }
                return;
            }
            if (list == "Island/line.shape")
            {
                own.TryGetValue("line.shape", out v);
                if (v == "1") { dc.DrawRoundedRectangle(dark, new Pen(Theme.Brush("#55FFFFFF"), 1), new Rect(w / 2 - 25, -16, 50, 32), 16, 16); return; }
                dc.DrawRoundedRectangle(Theme.Brush("#E8E8EC"), null, new Rect(w / 2 - 23, 6, 46, 4.5), 2.2, 2.2); return;
            }
            string bar = list == "Island/islandBar" ? own["islandBar"] : "0";
            if (bar == "1") { at = new Rect(-3, -3, w + 6, 19); round = 0; }
            else { at = new Rect(w / 2 - 44, 7, 88, 21); round = 10.5; }
            bool liquid = list == "Island/material" && own["islandLiquidGlass"] == "1", frosted = list == "Island/material" && own["islandFrosted"] == "1";
            dc.DrawRoundedRectangle(liquid ? (Brush)glass : frosted ? Theme.Brush("#A8505A78") : dark, liquid ? light : null, at, round, round);
            double y = bar == "1" ? 8 : at.Top + at.Height / 2;
            for (int i = 0; i < 3; i++) dc.DrawEllipse(Theme.Brush(i == 0 ? "#64D2FF" : "#E8FFFFFF"), null, new Point(bar == "1" ? w - 12 - i * 10 : at.Right - 13 - i * 10, y), 2.8, 2.8);
            dc.DrawRoundedRectangle(Theme.Brush("#E8FFFFFF"), null, new Rect(bar == "1" ? 10 : at.Left + 12, y - 2, 26, 4), 2, 2);
            // Fixed keeps its room: the window begins under it. The others are over it.
            double top = bar == "2" ? 34 : bar == "1" ? 22 : 18;
            if (list != "Island/islandBar") return;
            dc.PushOpacity(0.55); dc.PushClip(new CombinedGeometry(GeometryCombineMode.Exclude, new RectangleGeometry(new Rect(0, 0, w, h)), new RectangleGeometry(at, round, round)));
            dc.DrawRoundedRectangle(Theme.Brush("#F4F6FB"), null, new Rect(14, top, w - 28, h), 6, 6); dc.Pop(); dc.Pop();
        }
    }

    /// <summary>The dock as it is set, live: the mouse over it shows the wave.</summary>
    public sealed class DockPreview : FrameworkElement
    {
        readonly Module m;
        double mouse, amount, want;
        readonly DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(16) };

        public DockPreview(Module m)
        {
            this.m = m; Height = 170; ClipToBounds = true;
            MouseMove += (s, e) => { mouse = e.GetPosition(this).X; want = 1; timer.Start(); InvalidateVisual(); };
            MouseLeave += delegate { want = 0; timer.Start(); };
            timer.Tick += delegate { amount += (want - amount) * 0.2; if (Math.Abs(want - amount) < 0.005) { amount = want; timer.Stop(); } InvalidateVisual(); };
            var slow = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            string was = null; // drawn again only when something changed
            slow.Tick += delegate { if (!IsVisible) return; string now = m.Snapshot(); if (now != was) { was = now; InvalidateVisual(); } };
            Loaded += delegate { slow.Start(); };
            Unloaded += delegate { slow.Stop(); timer.Stop(); };
        }

        protected override void OnRender(DrawingContext dc)
        {
            var r = new Rect(0, 0, ActualWidth, ActualHeight);
            dc.PushClip(new RectangleGeometry(r, 13, 13));
            dc.DrawRectangle(Scene.Wallpaper(), null, r);
            using (Module.Reading()) Scene.Dock(dc, k => m.Get(k), ActualWidth, ActualHeight - 10, 1.3, mouse, amount);
            dc.Pop();
        }
    }

    /// <summary>A small picture of a preset: its dock and its island.</summary>
    public sealed class PresetPicture : FrameworkElement
    {
        readonly Profile p;
        public PresetPicture(Profile p) { this.p = p; IsHitTestVisible = false; }

        protected override void OnRender(DrawingContext dc)
        {
            var r = new Rect(0, 0, ActualWidth, ActualHeight);
            dc.PushClip(new RectangleGeometry(r, 9, 9));
            dc.DrawRectangle(Scene.Wallpaper(), null, r);
            var dock = Store.Get("Dock");
            System.Collections.Generic.Dictionary<string, string> own; string on;
            if (p.Values.TryGetValue("Dock", out own) && own.TryGetValue("enabled", out on) && on == "0")
            {
                dc.DrawRectangle(Theme.Brush("#D91E2130"), null, new Rect(0, ActualHeight - 19, ActualWidth, 19));
                for (int i = 0; i < 7; i++) dc.DrawRoundedRectangle(Theme.Brush(Scene.Apps[i]), null, new Rect(ActualWidth / 2 - 62 + i * 18, ActualHeight - 15, 11, 11), 3, 3);
            }
            else Scene.Dock(dc, k => { string v; System.Collections.Generic.Dictionary<string, string> d; if (p.Values.TryGetValue("Dock", out d) && d.TryGetValue(k, out v)) return v; var f = dock.Find(k); return f == null ? "" : f.Default; },
                ActualWidth, ActualHeight, 0.55, ActualWidth * 0.45, 1);
            System.Collections.Generic.Dictionary<string, string> island; string glass;
            bool see = p.Values.TryGetValue("Island", out island) && island.TryGetValue("islandLiquidGlass", out glass) && glass == "1";
            dc.DrawRoundedRectangle(Theme.Brush(see ? "#66202430" : "#FF000000"), see ? new Pen(Theme.Brush("#70FFFFFF"), 0.8) : null, new Rect(ActualWidth / 2 - 34, 5, 68, 12), 6, 6);
            dc.Pop();
        }
    }
}
