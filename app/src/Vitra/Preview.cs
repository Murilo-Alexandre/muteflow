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

        static bool On(Func<string, string> get, string key) { string v = get(key); return v == "1" || v == "true"; }

        /// <summary>The dock with these values; `mouse` is along it, `amount` how much of the wave there is.</summary>
        public static void Dock(DrawingContext dc, Func<string, string> get, double width, double height, double scale, double mouse, double amount)
        {
            string kind = get("appearance.background");
            double size = N(get, "icons.size", 24) * scale, gap = N(get, "icons.spacing", 20) * scale, tall = N(get, "appearance.height", 44) * scale;
            double edge = N(get, "appearance.edgeDistance", 2) * scale, radius = Math.Min(N(get, "appearance.cornerRadius", 25) * scale, tall / 2), pad = N(get, "appearance.padding", 8) * scale;
            double grow = On(get, "animation.enabled") ? N(get, "animation.scale", 160) / 100 - 1 : 0, reach = N(get, "animation.radius", 110) * scale;
            bool wave = On(get, "liquid.enabled");
            double force = N(get, "liquid.intensity", 100) / 100, wide = N(get, "liquid.reach", 100) * scale;
            int n = Apps.Length;
            double total = n * (size + gap), start = (width - total) / 2, bottom = height - edge, middle = bottom - tall / 2;
            Func<double, double> bell = d => { double t = Math.Abs(d) / Math.Max(1, reach); return t >= 1 ? 0 : (Math.Cos(t * Math.PI) + 1) / 2; };
            var mags = new double[n]; double sum = 0, before = 0;
            for (int i = 0; i < n; i++) { double at = start + (i + 0.5) * (size + gap); mags[i] = 1 + grow * amount * bell(mouse - at); sum += (mags[i] - 1) * size; if (at < mouse) before += (mags[i] - 1) * size; }
            double x0 = start - pad - (grow > 0 ? sum / 2 : 0), x1 = start + total + pad + (grow > 0 ? sum / 2 : 0);
            Color c;
            if (!StylePreset.TryHex((get("appearance.color") ?? "").Length > 0 ? "#" + get("appearance.color").TrimStart('#') : "#1B1D27", out c)) c = StylePreset.Hex("#1B1D27");
            double op = N(get, "appearance.opacity", 70) / 100;
            double alpha = kind == "transparent" ? 0 : kind == "solid" ? op : kind == "liquid" ? op * 0.42 : kind == "native" ? 0.85 : op * 0.75;
            var g = new StreamGeometry();
            using (var s = g.Open())
            {
                double top = bottom - tall, lift = wave && grow > 0 ? (size * grow + 5 * scale * force) * amount : 0;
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
            g.Freeze();
            Pen pen = null;
            if (On(get, "appearance.border") && kind != "native")
            {
                Color line; string own = get("appearance.borderColor") ?? "";
                if (own.Length == 0 || !StylePreset.TryHex("#" + own.TrimStart('#'), out line)) line = Color.FromArgb(0x60, 255, 255, 255);
                pen = new Pen(new SolidColorBrush(line), 1);
            }
            var fill = new SolidColorBrush(Color.FromArgb((byte)(Math.Max(0, Math.Min(1, alpha)) * 255), c.R, c.G, c.B));
            dc.DrawGeometry(fill, pen, g);
            if (On(get, "appearance.highlight") || kind == "liquid")
            {
                var shine = new LinearGradientBrush(Color.FromArgb(0x38, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), 90);
                dc.DrawGeometry(shine, null, g);
            }
            double pos = start - (grow > 0 ? sum / 2 : 0);
            for (int i = 0; i < n; i++)
            {
                double w = size * mags[i], slot = w + gap, cx = pos + slot / 2, foot = middle + size / 2;
                var r = new Rect(cx - w / 2, foot - w, w, w);
                dc.DrawRoundedRectangle(Theme.Brush(Apps[i]), null, r, w * 0.26, w * 0.26);
                if (On(get, "elements.indicators") && i % 3 != 2) dc.DrawEllipse(Theme.Brush("#CCFFFFFF"), null, new Point(cx, bottom - 3.5 * scale), 1.7 * scale, 1.7 * scale);
                pos += slot;
            }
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
