using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

[assembly: TargetFramework(".NETFramework,Version=v4.8", FrameworkDisplayName = ".NET Framework 4.8")]
[assembly: AssemblyTitle("MuteFlow")]
[assembly: AssemblyDescription("Widgets flutuantes que permitem / não permitem saídas de áudio")]
[assembly: AssemblyProduct("MuteFlow")]
[assembly: AssemblyCopyright("MuteFlow")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.0.0")]

namespace MuteFlow
{
    internal static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) => Log.Error("Unhandled", e.ExceptionObject as Exception);
            try
            {
                if (args.Length > 0 && args[0] == "--probe") return RunUi(true);
                if (args.Length > 0) return Cli.Run(args);
                return RunUi(false);
            }
            catch (Exception ex)
            {
                Log.Error("Fatal", ex);
                return 1;
            }
        }

        static int RunUi(bool probe)
        {
            bool created;
            using (var mutex = new Mutex(true, probe ? @"Local\MuteFlow-probe" : @"Local\MuteFlow-7E1C2B54", out created))
            {
                if (!created) return 0; // already running

                Timeline.DesiredFrameRateProperty.OverrideMetadata(typeof(Timeline),
                    new FrameworkPropertyMetadata((int?)Display.RefreshRate()));

                var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                app.DispatcherUnhandledException += (s, e) => { Log.Error("Dispatcher", e.Exception); e.Handled = true; };
                Theme.Install(app);

                var config = Config.Load();
                using (var audio = new AudioHub())
                {
                    var host = new AppHost(app, config, audio);
                    app.Startup += delegate { host.Start(); };
                    if (probe)
                    {
                        var t = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
                        t.Tick += delegate { t.Stop(); Log.Info("probe: exit"); app.Shutdown(); };
                        t.Start();
                    }
                    Log.Info("MuteFlow started");
                    return app.Run();
                }
            }
        }
    }

    /// <summary>Command-line helpers used for diagnostics, tests and build steps.</summary>
    internal static class Cli
    {
        public static int Run(string[] a)
        {
            string arg1 = a.Length > 1 ? a[1] : null;
            string arg2 = a.Length > 2 ? a[2] : null;
            switch (a[0].ToLowerInvariant())
            {
                case "--diag": return Diag(arg1);
                case "--set": return Set(arg1, arg2);
                case "--shots": return Preview.Shots(arg1);
                case "--export-icon": return Preview.ExportIcon(arg1);
                default: return 2;
            }
        }

        static void Write(string path, string text)
        {
            if (path == null) return;
            File.WriteAllText(path, text, new UTF8Encoding(false));
        }

        static int Diag(string outPath)
        {
            var sb = new StringBuilder();
            using (var ctl = new AudioController())
                foreach (var e in ctl.ListRenderEndpoints())
                    sb.AppendLine((AudioController.IsRealtekSpeaker(e) ? "[ALTO-FALANTE] " : "               ") + e);
            using (var hub = new AudioHub())
            {
                foreach (var d in hub.Devices())
                    sb.AppendLine(string.Format("painel: {0} / {1} [{2}] enabled={3} unplugged={4}", d.Name, d.Sub, d.Kind, d.Enabled, d.Unplugged));
                var cfg = Config.Load();
                foreach (var w in cfg.Widgets)
                    sb.AppendLine(string.Format("widget {0} '{1}' -> {2} = {3}", w.Id, w.Name, string.Join(",", w.Devices), hub.StateOf(w.Devices)));
            }
            Write(outPath, sb.ToString());
            return 0;
        }

        /// <summary>--set on|off [out]: switches the Realtek speakers (used by tests and by the uninstaller).</summary>
        static int Set(string value, string outPath)
        {
            bool on = string.Equals(value, "on", StringComparison.OrdinalIgnoreCase);
            using (var ctl = new AudioController())
            {
                ctl.Resolve(null);
                var before = ctl.GetState();
                var sw = System.Diagnostics.Stopwatch.StartNew();
                int hr = AudioController.SetEnabled(ctl.DeviceId, on);
                long ms = sw.ElapsedMilliseconds;
                Thread.Sleep(250);
                var after = ctl.GetState();
                Write(outPath, string.Format("device={0}\nbefore={1}\nhr=0x{2:X8}\nelapsedMs={3}\nafter={4}\n", ctl.DeviceName, before, hr, ms, after));
                return hr == 0 && after == (on ? SpeakerState.Enabled : SpeakerState.Disabled) ? 0 : 1;
            }
        }
    }

    /// <summary>
    /// Offline renders of the real components (same classes as the running app) for visual review:
    /// widgets over the Windows wallpapers, the four styles, animation filmstrips, the panel and the settings.
    /// </summary>
    internal static class Preview
    {
        static readonly string[] Wallpapers =
        {
            @"C:\Windows\Web\Wallpaper\Windows\img0.jpg",
            @"C:\Windows\Web\Wallpaper\Windows\img19.jpg",
            @"C:\Windows\Web\Wallpaper\ThemeA\img20.jpg",
            @"C:\Windows\Web\Wallpaper\ThemeB\img24.jpg",
            @"C:\Windows\Web\Wallpaper\ThemeC\img28.jpg",
            @"C:\Windows\Web\Wallpaper\ThemeD\img32.jpg",
        };

        static Brush ReferenceBg()
        {
            var b = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
            b.GradientStops.Add(new GradientStop(StylePreset.Hex("#171C40"), 0));
            b.GradientStops.Add(new GradientStop(StylePreset.Hex("#2A1847"), 0.55));
            b.GradientStops.Add(new GradientStop(StylePreset.Hex("#0F0E26"), 1));
            return b;
        }

        static Brush Wall(string path)
        {
            return new ImageBrush(new BitmapImage(new Uri(path))) { Stretch = Stretch.UniformToFill, AlignmentX = AlignmentX.Right, AlignmentY = AlignmentY.Bottom };
        }

        public static int Shots(string dir)
        {
            Directory.CreateDirectory(dir);
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            Theme.Install(app);
            var cfg = Config.Load();
            if (cfg.Widgets.Count == 0) cfg.Widgets.Add(new WidgetConfig { Id = "w1", Name = "Alto-falantes" });

            // 1. Widgets over different wallpapers, at real size (1x) and zoomed (2x).
            int n = 0;
            foreach (var wp in Wallpapers.Where(File.Exists))
            {
                Save(Render(WidgetsScene(cfg, Wall(wp), 700, 230), 700, 230, 1), Path.Combine(dir, "widgets_wp" + n + "_1x.png"));
                if (n < 2) Save(Render(WidgetsScene(cfg, Wall(wp), 700, 230), 700, 230, 2), Path.Combine(dir, "widgets_wp" + n + "_2x.png"));
                n++;
            }
            Save(Render(WidgetsScene(cfg, ReferenceBg(), 700, 230), 700, 230, 2), Path.Combine(dir, "widgets_ref_2x.png"));

            // 2. The four styles, each in its three states.
            Save(Render(StylesScene(cfg), 860, 700, 2), Path.Combine(dir, "styles_2x.png"));

            // 3. Animation filmstrips (frames sampled from the real storyboards).
            foreach (var a in AnimInfo.All)
                Save(Render(Filmstrip(cfg, a.Kind), 1180, 420, 2), Path.Combine(dir, "anim_" + a.Key + "_2x.png"));

            // 4. Panel next to its widget over wallpapers, and the settings window.
            using (var hub = new AudioHub())
            {
                var host = new AppHost(app, cfg, hub);
                int m = 0;
                foreach (var wp in new[] { Wallpapers[0], Wallpapers[4] }.Where(File.Exists))
                {
                    Save(Render(PanelScene(cfg, host, Wall(wp)), 620, 700, 1), Path.Combine(dir, "panel_wp" + m + "_1x.png"));
                    m++;
                }
                Save(Render(PanelScene(cfg, host, ReferenceBg()), 620, 700, 2), Path.Combine(dir, "panel_ref_2x.png"));

                var sw = new SettingsWindow(host);
                var content = (FrameworkElement)sw.Content;
                sw.Content = null;
                var holder = new Grid { Background = Wall(Wallpapers[1]) };
                holder.Children.Add(content);
                Save(Render(holder, 960, 760, 1), Path.Combine(dir, "settings_1x.png"));
            }
            return 0;
        }

        static WidgetFace Face(Config c, GState s, string label, IconKind icon)
        {
            var f = new WidgetFace(c, s);
            f.ApplyLook(c, label, icon);
            return f;
        }

        static FrameworkElement WidgetsScene(Config c, Brush bg, double w, double h)
        {
            var g = new Grid { Background = bg, Width = w, Height = h };
            var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            row.Children.Add(Face(c, GState.Active, "Alto-falantes", IconKind.Speaker));
            row.Children.Add(Face(c, GState.Muted, "Fone GM2 Pro", IconKind.Headphones));
            row.Children.Add(Face(c, GState.Mixed, "Áudio (Grupo)", IconKind.Group));
            g.Children.Add(row);
            return g;
        }

        static FrameworkElement StylesScene(Config baseCfg)
        {
            var g = new Grid { Background = ReferenceBg(), Width = 860, Height = 700 };
            var col = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            foreach (var p in StylePreset.All)
            {
                var c = new Config { Style = p.Key, Anim = baseCfg.Anim, Size = 2.7, Glow = 1 };
                var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, -10, 0, -10) };
                var lbl = Ui.Text(p.Label, 15, "#C9D1E0", FontWeights.SemiBold);
                lbl.Width = 130; lbl.VerticalAlignment = VerticalAlignment.Center;
                row.Children.Add(lbl);
                row.Children.Add(Face(c, GState.Active, "Alto-falantes", IconKind.Speaker));
                row.Children.Add(Face(c, GState.Muted, "Alto-falantes", IconKind.Speaker));
                row.Children.Add(Face(c, GState.Mixed, "Áudio (Grupo)", IconKind.Group));
                col.Children.Add(row);
            }
            g.Children.Add(col);
            return g;
        }

        static FrameworkElement Filmstrip(Config baseCfg, AnimKind kind)
        {
            var g = new Grid { Background = ReferenceBg(), Width = 1180, Height = 420 };
            var col = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16, 0, 0, 0) };
            var transitions = new[] { new[] { GState.Active, GState.Muted }, new[] { GState.Muted, GState.Active }, new[] { GState.Active, GState.Mixed } };
            var c = new Config { Style = baseCfg.Style, Size = 1.9, Glow = baseCfg.Glow, SpeakerColor = baseCfg.SpeakerColor, ActiveColor = baseCfg.ActiveColor, MixedColor = baseCfg.MixedColor, MutedColor = baseCfg.MutedColor };
            string[] names = { "desativar", "ativar", "misto" };
            for (int r = 0; r < transitions.Length; r++)
            {
                var row = new StackPanel { Orientation = Orientation.Horizontal };
                var lbl = Ui.Text(names[r], 12, "#9AA3B8", FontWeights.SemiBold);
                lbl.Width = 70; lbl.VerticalAlignment = VerticalAlignment.Center;
                row.Children.Add(lbl);
                double total = Motion.LengthMs(kind, 1);
                const int frames = 12;
                for (int i = 0; i < frames; i++)
                {
                    double t = total * i / (frames - 1);
                    var v = new GlyphView(c.Size, c.BuildPalette(), kind, transitions[r][0]);
                    var sb = Motion.Transition(v.Glyph, transitions[r][1], 1);
                    sb.Pause(v.Glyph);
                    sb.SeekAlignedToLastTick(v.Glyph, TimeSpan.FromMilliseconds(t), TimeSeekOrigin.BeginTime);
                    var cell = new StackPanel();
                    cell.Children.Add(v);
                    var tl = Ui.Text(((int)t) + " ms", 9.5, "#6F7890", FontWeights.Normal);
                    tl.HorizontalAlignment = HorizontalAlignment.Center;
                    cell.Children.Add(tl);
                    row.Children.Add(cell);
                }
                col.Children.Add(row);
            }
            g.Children.Add(col);
            return g;
        }

        static FrameworkElement PanelScene(Config cfg, AppHost host, Brush bg)
        {
            var g = new Grid { Background = bg, Width = 620, Height = 700 };
            var panel = new PanelWindow(host);
            var surface = (FrameworkElement)panel.Content;
            panel.Content = null;
            surface.HorizontalAlignment = HorizontalAlignment.Center;
            surface.Margin = new Thickness(0);
            var col = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 10) };
            col.Children.Add(surface);
            var face = Face(cfg, host.Audio.StateOf(cfg.Widgets[0].Devices) ?? GState.Active, string.IsNullOrEmpty(cfg.Widgets[0].Name) ? "Alto-falantes" : cfg.Widgets[0].Name, IconKind.Speaker);
            face.HorizontalAlignment = HorizontalAlignment.Center;
            face.Margin = new Thickness(18, 20, 18, 18); // same 20 DIP gap the live panel keeps from the widget
            col.Children.Add(face);
            g.Children.Add(col);
            return g;
        }

        static BitmapSource Render(FrameworkElement el, double w, double h, double scale)
        {
            el.Measure(new Size(w, h));
            el.Arrange(new Rect(0, 0, w, h));
            el.UpdateLayout();
            var rtb = new RenderTargetBitmap((int)(w * scale), (int)(h * scale), 96 * scale, 96 * scale, PixelFormats.Pbgra32);
            rtb.Render(el);
            rtb.Freeze();
            return rtb;
        }

        public static int ExportIcon(string path)
        {
            int[] sizes = { 256, 64, 48, 40, 32, 24, 20, 16 };
            var images = new List<byte[]>();
            foreach (int size in sizes)
            {
                // Same glyph as the widget, on a small dark rounded tile so it reads on light taskbars too.
                double box = 64;
                var g = new Grid { Width = box, Height = box };
                g.Children.Add(new Border { CornerRadius = new CornerRadius(15), Background = ReferenceBg(), Margin = new Thickness(2) });
                var p = StylePreset.Get("clean");
                var v = new GlyphView(1.9, new Palette { Speaker = p.Speaker, Active = p.Active, Mixed = p.Mixed, Muted = p.Muted, Stroke = size <= 24 ? 1.9 : 1.45, Glow = size <= 24 ? 0 : 0.8, SpeakerGlow = 0 }, AnimKind.Fluxo, GState.Active)
                { HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
                g.Children.Add(v);
                g.Measure(new Size(box, box));
                g.Arrange(new Rect(0, 0, box, box));
                double dpi = 96.0 * size / box;
                var rtb = new RenderTargetBitmap(size, size, dpi, dpi, PixelFormats.Pbgra32);
                rtb.Render(g);
                var enc = new PngBitmapEncoder();
                enc.Frames.Add(BitmapFrame.Create(rtb));
                using (var ms = new MemoryStream()) { enc.Save(ms); images.Add(ms.ToArray()); }
            }
            using (var fs = File.Create(path))
            using (var bw = new BinaryWriter(fs))
            {
                bw.Write((ushort)0); bw.Write((ushort)1); bw.Write((ushort)sizes.Length);
                int offset = 6 + 16 * sizes.Length;
                for (int i = 0; i < sizes.Length; i++)
                {
                    bw.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                    bw.Write((byte)(sizes[i] >= 256 ? 0 : sizes[i]));
                    bw.Write((byte)0); bw.Write((byte)0);
                    bw.Write((ushort)1); bw.Write((ushort)32);
                    bw.Write(images[i].Length); bw.Write(offset);
                    offset += images[i].Length;
                }
                foreach (var img in images) bw.Write(img);
            }
            return 0;
        }

        static void Save(BitmapSource bmp, string path)
        {
            var enc = new PngBitmapEncoder();
            enc.Frames.Add(BitmapFrame.Create(bmp));
            using (var fs = File.Create(path)) enc.Save(fs);
        }
    }
}
