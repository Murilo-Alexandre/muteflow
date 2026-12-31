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
[assembly: AssemblyTitle("Vitra")]
[assembly: AssemblyDescription("Vitra: Windows, reimagined.")]
[assembly: AssemblyProduct("Vitra")]
[assembly: AssemblyCopyright("Vitra")]

namespace MuteFlow
{
    internal static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            AppDomain.CurrentDomain.UnhandledException += (s, e) => Log.Error("Unhandled", e.ExceptionObject as Exception);
            // PowerShell doesn't say for which .NET it was made, and WPF would keep to the main monitor's scale.
            AppContext.SetSwitch("Switch.System.Windows.DoNotScaleForDpiChanges", false);
            try
            {
                if (args.Length > 0 && args[0] == "--setup") return Vitra.Setup.Machine.Run(args);
                if (args.Length > 0 && (args[0] == "--install" || args[0] == "--uninstall")) return Vitra.Setup.Flow.Run(args);
                if (args.Length > 0 && args[0] == "--check-updates") return Vitra.Setup.Updates.Background(args.Contains("--now"));
                if (args.Length > 0 && args[0] == "--updated") return RunUi(false, args.Contains("--center"), false, args.Contains("--music"), true);
                if (args.Length > 0 && args[0] == "--probe") return RunUi(true, false);
                if (args.Length > 0 && args[0] == "--startup") return RunUi(false, false);
                if (args.Length > 0 && args[0] == "--capture") return RunUi(false, false); // the Snipping Tool asked for something
                if (args.Length > 0 && args[0] == "--player") return RunUi(false, false, true);
                if (args.Length > 0 && args[0] == "--music") return RunUi(false, false, false, true);
                if (args.Length > 0) return Cli.Run(args);
                return RunUi(false, true);
            }
            catch (Exception ex)
            {
                Log.Error("Fatal", ex);
                return 1;
            }
        }

        static int RunUi(bool probe, bool central, bool player = false, bool music = false, bool wait = false)
        {
            bool created;
            Vitra.Identity.Process();
            using (var mutex = new Mutex(true, probe ? @"Local\MuteFlow-probe" : @"Local\MuteFlow-7E1C2B54", out created))
            {
                // A new version, opened by the old one on its way out.
                if (wait && !created) try { created = mutex.WaitOne(20000); } catch (AbandonedMutexException) { created = true; }
                var show = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\Vitra-show-center");
                var showPlayer = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\Vitra-show-player"); // the island sets it too
                var again = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\Vitra-restart"); // an update was installed
                if (!created) { if (central) show.Set(); if (player) showPlayer.Set(); return 0; } // already running

                Timeline.DesiredFrameRateProperty.OverrideMetadata(typeof(Timeline),
                    new FrameworkPropertyMetadata((int?)(Ui.Light ? 30 : Display.RefreshRate())));

                var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                app.DispatcherUnhandledException += (s, e) => { Log.Error("Dispatcher", e.Exception); e.Handled = true; };
                Theme.Install(app);

                var config = Config.Load();
                using (var audio = new AudioHub())
                {
                    var host = new AppHost(app, config, audio);
                    host.KeepMusic = music;
                    app.Startup += delegate
                    {
                        host.Start();
                        ThreadPool.RegisterWaitForSingleObject(showPlayer, (o, late) => app.Dispatcher.BeginInvoke(new Action(host.ShowPlayer)), null, -1, false);
                        ThreadPool.RegisterWaitForSingleObject(again, (o, late) => app.Dispatcher.BeginInvoke(new Action(() => host.Restart(false))), null, -1, false);
                        if (central) host.ShowCentral(wait ? "updates" : null);
                        else if (player) host.ShowPlayer();
                        else if (!probe && !host.Needed) { app.Shutdown(); return; }
                        ThreadPool.RegisterWaitForSingleObject(show, (o, late) => app.Dispatcher.BeginInvoke(new Action(() => host.ShowCentral())), null, -1, false);
                    };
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
                case "--shortcut": return Vitra.Identity.Shortcut(arg1);
                case "--cursors-off": return Vitra.Pointers.Engine.Restore() ? 0 : 1;
                case "--cursor-effects":
                {
                    var f = Vitra.Pointers.Collection.Find(arg2 ?? "gauntlet"); Func<System.Windows.Media.Color, System.Drawing.Color> c = x => System.Drawing.Color.FromArgb(x.R, x.G, x.B);
                    Vitra.Pointers.Effects.Sheet(arg1, new Vitra.Pointers.EffectSettings { Main = c(f.Main), Second = c(f.Edge), Glow = c(f.Glow) }, Environment.GetCommandLineArgs().Contains("light"));
                    return 0;
                }
                case "--cursors":
                {
                    var all = Vitra.Pointers.Collection.All; int per = 5; string only = Environment.GetEnvironmentVariable("VITRA_ONLY"); if (only != null) all = all.Where(f => only.Split(new[] { (char)44 }).Contains(f.Key)).ToList();
                    for (int i = 0; i * per < all.Count; i++) Vitra.Pointers.Files.Sheet(arg1 + i + ".png", all.Skip(i * per).Take(per).ToList(), int.Parse(arg2 ?? "96"), Environment.GetCommandLineArgs().Contains("light"));
                    return 0;
                }
                case "--center": return Preview.Center(arg1, arg2);
                case "--bench": return Preview.Bench(arg1);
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

        /// <summary>--center dir en|pt-BR|…: each page of the center as a picture, with a real window off the screen.</summary>
        public static int Center(string dir, string language, string only = null)
        {
            Vitra.Lang.Code = language;
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
            Theme.Install(app);
            using (var audio = new AudioHub())
            {
                var host = new AppHost(app, Config.Load(), audio);
                var w = new Vitra.CentralWindow(host) { WindowStartupLocation = WindowStartupLocation.Manual, Left = -9000, Top = -9000, ShowActivated = false, ShowInTaskbar = false };
                w.Show();
                Directory.CreateDirectory(dir);
                w.Height = 980;
                var pages = new List<string> { "home", "profiles" };
                foreach (var m in Vitra.Store.Modules) pages.AddRange(Vitra.Layouts.For(m).Select(x => m.Id + "/" + x.Key));
                pages.AddRange(new[] { "widgets", "windows", "updates", "about" });
                foreach (var page in pages.Where(x => only == null || x.StartsWith(only)))
                {
                    w.Go(page);
                    var until = DateTime.Now.AddMilliseconds(420);
                    while (DateTime.Now < until) w.Dispatcher.Invoke(new Action(() => Thread.Sleep(5)), System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                    var b = new RenderTargetBitmap((int)w.ActualWidth, (int)w.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                    var back = new DrawingVisual();
                    using (var dc = back.RenderOpen()) dc.DrawRectangle(new LinearGradientBrush(Color.FromRgb(0x30, 0x34, 0x60), Color.FromRgb(0x50, 0x30, 0x58), 45), null, new Rect(0, 0, w.ActualWidth, w.ActualHeight));
                    b.Render(back); b.Render((Visual)w.Content);
                    Save(b, Path.Combine(dir, page.Replace('/', '-') + ".png"));
                }
                w.Close();
            }
            return 0;
        }

        /// <summary>--bench file: how long each page of the center takes to be ready, first and again, and what a frame costs while scrolling.</summary>
        public static int Bench(string file)
        {
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown }; Theme.Install(app); var o = new System.Text.StringBuilder();
            using (var audio = new AudioHub())
            {
                var clock = System.Diagnostics.Stopwatch.StartNew(); var w = new Vitra.CentralWindow(new AppHost(app, Config.Load(), audio)) { WindowStartupLocation = WindowStartupLocation.Manual, Left = -9000, Top = -9000, ShowActivated = false, ShowInTaskbar = false };
                Action settle = () => w.Dispatcher.Invoke(new Action(() => { }), System.Windows.Threading.DispatcherPriority.ContextIdle);
                w.Show(); settle(); o.AppendLine("window: " + clock.ElapsedMilliseconds + " ms");
                foreach (var page in new[] { "home", "profiles", "Dock", "Island", "Start", "Center", "Animations", "Glass", "Capture", "Cursors", "widgets", "windows", "about" })
                {
                    var t = new long[3]; for (int i = 0; i < 3; i++) { clock.Restart(); w.Go(page); w.Dispatcher.Invoke(new Action(() => { }), System.Windows.Threading.DispatcherPriority.Loaded); long seen = clock.ElapsedMilliseconds; settle(); if (i == 0) o.Append(page + " on the screen in " + seen + " ms; ready: "); t[i] = clock.ElapsedMilliseconds; }
                    o.AppendLine(t[0] + " / " + t[1] + " / " + t[2] + " ms");
                }
                foreach (var m in Vitra.Store.Modules) { m.Snapshot(); clock.Restart(); for (int i = 0; i < 10; i++) m.Snapshot(); o.AppendLine("reading " + m.Id + ": " + (clock.Elapsed.TotalMilliseconds / 10).ToString("0.0") + " ms"); }
                clock.Restart(); for (int i = 0; i < 10; i++) audio.Refresh(); o.AppendLine("reading the sound devices: " + (clock.Elapsed.TotalMilliseconds / 10).ToString("0.0") + " ms");
                w.Go("Cursors"); settle(); var find = new Stack<DependencyObject>(); find.Push(w); ScrollViewer sv = null;
                while (find.Count > 0 && sv == null) { var e = find.Pop(); var x = e as ScrollViewer; if (x != null && x.ScrollableHeight > 400) sv = x; else for (int i = 0; i < VisualTreeHelper.GetChildrenCount(e); i++) find.Push(VisualTreeHelper.GetChild(e, i)); }
                var cpu = System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime; clock.Restart(); int n = 0;
                EventHandler tick = delegate { n++; sv.ScrollToVerticalOffset((n * 14) % sv.ScrollableHeight); }; CompositionTarget.Rendering += tick;
                while (clock.ElapsedMilliseconds < 3000) w.Dispatcher.Invoke(new Action(() => Thread.Sleep(1)), System.Windows.Threading.DispatcherPriority.Background); CompositionTarget.Rendering -= tick;
                o.AppendLine("scrolling the cursors: " + (n / clock.Elapsed.TotalSeconds).ToString("0") + " frames/s, " + ((System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime - cpu).TotalMilliseconds / clock.ElapsedMilliseconds * 100).ToString("0") + "% of a core");
                w.Close();
            }
            File.WriteAllText(file, o.ToString()); return 0;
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
                var rtb = Vitra.CentralWindow.LogoImage(size);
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
