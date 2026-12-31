using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using System.Windows.Threading;
using MuteFlow;

namespace Vitra
{
    /// <summary>The place where everything is set. What it changes applies at once; what changes elsewhere shows here.</summary>
    /// <summary>
    /// Windows Terminal's documented way for other apps to add to it: a file in its Fragments folder. Its settings.json
    /// stays as it is, and deleting the file undoes everything.
    /// </summary>
    static class TerminalGlass
    {
        static readonly string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        static readonly string folder = System.IO.Path.Combine(local, @"Microsoft\Windows Terminal\Fragments\Vitra");
        static readonly string file = System.IO.Path.Combine(folder, "vitra.json");
        public static bool There { get { return System.IO.File.Exists(System.IO.Path.Combine(local, @"Microsoft\WindowsApps\wt.exe")); } }
        public static bool On
        {
            get { return System.IO.File.Exists(file); }
            set
            {
                try
                {
                    if (!value) { System.IO.File.Delete(file); System.IO.Directory.Delete(folder); return; }
                    System.IO.Directory.CreateDirectory(folder);
                    // The two profiles every Terminal has: Windows PowerShell and Command Prompt.
                    var one = "{ \"updates\": \"{ID}\", \"useAcrylic\": true, \"opacity\": 55 }";
                    System.IO.File.WriteAllText(file, "{\n  \"profiles\": [\n    " + one.Replace("ID", "61c54bbd-c2c6-5271-96e7-009a87ff44bf") + ",\n    " + one.Replace("ID", "0caa0dad-35be-5f56-a8ff-afceeeaa6101") + "\n  ]\n}\n");
                }
                catch (Exception ex) { MuteFlow.Log.Error("Terminal", ex); }
            }
        }
    }

    public sealed class CentralWindow : Window
    {
        const string Ink = "#F4F7FD", Soft = "#A3ACC2", Faint = "#7D869C";
        readonly AppHost host;
        readonly StackPanel nav = new StackPanel();
        readonly Grid page = new Grid();
        readonly DispatcherTimer watch = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.2) };
        readonly List<Action> live = new List<Action>();
        readonly Dictionary<string, string> group = new Dictionary<string, string>();
        string current = "home", seen = "";
        DemoWindow demo;

        public CentralWindow(AppHost host)
        {
            this.host = host;
            Title = "Vitra";
            // Whole on the screen, also on a small one.
            var room = SystemParameters.WorkArea; Width = Math.Min(1120, room.Width - 24); Height = Math.Min(760, room.Height - 24);
            MinWidth = Math.Min(820, Width); MinHeight = Math.Min(520, Height);
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            WindowStyle = WindowStyle.None; ResizeMode = ResizeMode.CanResize;
            Background = Brushes.Transparent; FontFamily = Theme.Font; UseLayoutRounding = true;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Ideal);
            WindowChrome.SetWindowChrome(this, new WindowChrome { CaptionHeight = 0, GlassFrameThickness = new Thickness(-1), ResizeBorderThickness = new Thickness(6), CornerRadius = new CornerRadius(0), UseAeroCaptionButtons = false });
            Icon = LogoImage(64); Identity.Window(this);
            SourceInitialized += delegate { Backdrop(); bar = new TitleBar(this, 6); Bar(); };
            StateChanged += delegate { ((FrameworkElement)Content).Margin = WindowState == WindowState.Maximized ? new Thickness(7) : new Thickness(0); };
            KeyDown += (s, e) => { if (e.Key == Key.F && (Keyboard.Modifiers & ModifierKeys.Control) != 0 && Store.Modules.Any(m => m.Id == current)) { e.Handled = true; if (search != null) search.Focus(); } };
            watch.Tick += delegate { CheckOutside(); Setup.Health.Look(); };
            Loaded += delegate { watch.Start(); Waits(); };
            Closed += delegate { watch.Stop(); if (demo != null) demo.Close(); };
            Build();
        }

        /// <summary>When the window takes too long to answer, the log says where and for how long.</summary>
        void Waits()
        {
            bool open = true; Closed += delegate { open = false; };
            new System.Threading.Thread(() =>
            {
                while (open)
                {
                    var clock = Stopwatch.StartNew(); string at = current;
                    try { Dispatcher.Invoke(new Action(() => { }), DispatcherPriority.Input); } catch (OperationCanceledException) { return; }
                    if (clock.ElapsedMilliseconds > 700) Log.Info("The window took " + clock.ElapsedMilliseconds + " ms to answer: " + at + " (drawing: " + (RenderCapability.Tier >> 16) + (Ui.Light ? ", light)" : ")"));
                    System.Threading.Thread.Sleep(500);
                }
            }) { IsBackground = true, Name = "Waits" }.Start();
        }

        // ------------------------------------------------------------------ window

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int n);

        void Backdrop()
        {
            var src = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
            src.CompositionTarget.BackgroundColor = Colors.Transparent;
            int dark = 1, round = 2, acrylic = 3;
            DwmSetWindowAttribute(src.Handle, 20, ref dark, 4);
            DwmSetWindowAttribute(src.Handle, 33, ref round, 4);
            // Without this (before Windows 11 22H2), a solid background.
            backed = DwmSetWindowAttribute(src.Handle, 38, ref acrylic, 4) == 0;
            Tint();
        }

        TitleBar bar; FrameworkElement[] handles; Border maximize;
        void Bar() { if (bar == null) return; bar.Handles = handles; bar.Maximize = maximize; bar.Hover = on => Ui.Animate(((Grid)maximize.Child).Children[0], OpacityProperty, on ? 1 : 0, on ? 160 : 220, Ui.CubicOut); }

        bool backed;
        Border tint;
        void Tint()
        {
            bool see = backed && WindowsSetting.All[0].Get();
            var g = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0.6, 1) };
            byte a = see ? (byte)0xB4 : (byte)0xFF;
            g.GradientStops.Add(new GradientStop(Color.FromArgb(a, 0x17, 0x1C, 0x30), 0));
            g.GradientStops.Add(new GradientStop(Color.FromArgb(a, 0x11, 0x13, 0x21), 1));
            tint.Background = g;
        }

        public static BitmapSource LogoImage(int size)
        {
            var v = new DrawingVisual();
            using (var dc = v.RenderOpen()) Logo.Draw(dc, size);
            var b = new RenderTargetBitmap(size, size, 96, 96, PixelFormats.Pbgra32);
            b.Render(v); b.Freeze();
            return b;
        }

        void Build()
        {
            Store.Load(); Language = System.Windows.Markup.XmlLanguage.GetLanguage(Lang.Code); // the shapes of Chinese and Japanese letters
            var root = new Grid();
            tint = new Border();
            root.Children.Add(tint);
            var cols = new Grid();
            cols.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(228) });
            cols.ColumnDefinitions.Add(new ColumnDefinition());
            var side = new Border { Background = Theme.Brush("#14000000"), BorderBrush = Theme.Brush("#12FFFFFF"), BorderThickness = new Thickness(0, 0, 1, 0), Padding = new Thickness(12, 18, 12, 14) };
            var sideGrid = new DockPanel();
            var brand = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(8, 0, 0, 20) };
            brand.Children.Add(new Logo { Width = 34, Height = 34 });
            var words = new StackPanel { Margin = new Thickness(10, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            var name = Ui.Text("Vitra", 18, Ink, FontWeights.SemiBold); name.FontFamily = Theme.DisplayFont;
            words.Children.Add(name); words.Children.Add(Ui.Text("Windows, reimagined.", 11, Soft, FontWeights.Normal));
            brand.Children.Add(words);
            DockPanel.SetDock(brand, Dock.Top);
            nav.Children.Clear();
            if (nav.Parent != null) ((Panel)nav.Parent).Children.Remove(nav); // (the language was changed: this is the second time)
            sideGrid.Children.Add(brand);
            var foot = LanguageButton(); DockPanel.SetDock(foot, Dock.Bottom);
            sideGrid.Children.Add(foot); sideGrid.Children.Add(nav);
            side.Child = sideGrid;
            var drag = new Border { Height = 40, VerticalAlignment = VerticalAlignment.Top, Background = Brushes.Transparent };
            brand.Background = Brushes.Transparent; handles = new FrameworkElement[] { drag, brand };
            if (page.Parent != null) ((Grid)page.Parent).Children.Remove(page);
            Grid.SetColumn(page, 1); Grid.SetColumn(drag, 1);
            page.Margin = new Thickness(30, 22, 14, 0);
            cols.Children.Add(side); cols.Children.Add(page); cols.Children.Add(drag);
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Top };
            buttons.Children.Add(Caption("M3.5,8 L12.5,8", () => WindowState = WindowState.Minimized, Lang.T("Minimize", "Minimizar")));
            maximize = Caption("M4,4 L12,4 L12,12 L4,12 Z", () => bar.Toggle(), null); buttons.Children.Add(maximize); // Windows shows its layouts there
            System.Windows.Automation.AutomationProperties.SetName(maximize, Lang.T("Maximize", "Maximizar"));
            buttons.Children.Add(Caption("M4,4 L12,12 M12,4 L4,12", Close, Lang.T("Close", "Fechar")));
            Grid.SetColumn(buttons, 1);
            cols.Children.Add(buttons);
            root.Children.Add(cols);
            Content = root;
            Tint(); Bar();

            NavItem("home", Lang.T("Start", "Início"), "M2.5,7.5 L8,2.8 L13.5,7.5 M4,6.6 L4,13 L12,13 L12,6.6");
            NavItem("profiles", Lang.T("Presets and profiles", "Presets e perfis"), "M3,3 L7,3 L7,7 L3,7 Z M9,3 L13,3 L13,7 L9,7 Z M3,9 L7,9 L7,13 L3,13 Z M9,9 L13,9 L13,13 L9,13 Z");
            NavItem("Dock", Store.Get("Dock").Name.ToString(), "M2,9 L14,9 L14,13 L2,13 Z M4.5,11 L5.5,11 M7.5,11 L8.5,11 M10.5,11 L11.5,11");
            NavItem("Island", Store.Get("Island").Name.ToString(), "M4.5,3.5 L11.5,3.5 A2,2 0 0 1 11.5,7.5 L4.5,7.5 A2,2 0 0 1 4.5,3.5 Z M3,12.5 L13,12.5");
            NavItem("Start", Store.Get("Start").Name.ToString(), "M3,3 L7.3,3 L7.3,7.3 L3,7.3 Z M8.7,3 L13,3 L13,7.3 L8.7,7.3 Z M3,8.7 L7.3,8.7 L7.3,13 L3,13 Z M8.7,8.7 L13,8.7 L13,13 L8.7,13 Z");
            NavItem("Center", Store.Get("Center").Name.ToString(), "M3.5,11.5 L12.5,11.5 L11.5,10 L11.5,7 A3.5,3.5 0 0 0 4.5,7 L4.5,10 Z M7,13.2 L9,13.2");
            NavItem("Animations", Store.Get("Animations").Name.ToString(), "M3,3 L10,3 L10,8 L3,8 Z M8,10.5 L13,10.5 M9.5,13 L13,13");
            NavItem("Glass", Store.Get("Glass").Name.ToString(), "M2.5,3.5 L10,3.5 L10,10 L2.5,10 Z M6,6.5 L13.5,6.5 L13.5,13 L6,13 Z");
            NavItem("Capture", Store.Get("Capture").Name.ToString(), "M2.6,5 L5,5 L6,3.4 L10,3.4 L11,5 L13.4,5 L13.4,12.6 L2.6,12.6 Z M8,6.4 A2.2,2.2 0 1 1 7.99,6.4 Z");
            NavItem("Cursors", Store.Get("Cursors").Name.ToString(), "M4,2.6 L12.6,7.4 L8.6,8.6 L6.6,12.6 Z");
            NavItem("widgets", "Widgets", "M2.2,6.1 L4.4,6.1 L8,3 L8,13 L4.4,9.9 L2.2,9.9 Z M10.6,5.6 A3.3,3.3 0 0 1 10.6,10.4");
            NavItem("windows", "Windows", "M3,3.6 L7.4,3 L7.4,7.6 L3,7.6 Z M8.6,2.9 L13.4,2.3 L13.4,7.6 L8.6,7.6 Z M3,8.8 L7.4,8.8 L7.4,13 L3,12.5 Z M8.6,8.8 L13.4,8.8 L13.4,13.8 L8.6,13.2 Z");
            NavItem("updates", Lang.T("Updates", "Atualizações"), "M13,8 A5,5 0 1 1 11.3,4.2 M11.6,1.8 L11.6,4.6 L8.8,4.6");
            NavItem("about", Lang.T("About", "Sobre"), "M8,2.5 A5.5,5.5 0 1 0 8.001,2.5 Z M8,7.2 L8,11 M8,5 L8,5.1");
            Go(current);
        }

        static Border Caption(string path, Action click, string tip)
        {
            var i = Icons.Make(Geometry.Parse(path), Theme.Brush("#D5DBE8"), 16, 1.2);
            i.HorizontalAlignment = HorizontalAlignment.Center; i.VerticalAlignment = VerticalAlignment.Center;
            var b = Ui.Button(i, Brushes.Transparent, Brushes.Transparent, click, new CornerRadius(8));
            b.Width = 40; b.Height = 32; b.Margin = new Thickness(0, 6, 6, 0); b.ToolTip = tip;
            return b;
        }

        /// <summary>The notes come as in GitHub: **bold** and *names*.</summary>
        static void Marked(TextBlock t, string notes)
        {
            foreach (var part in System.Text.RegularExpressions.Regex.Split(notes, @"(\*\*[^*\r\n]+\*\*|\*[^*\r\n]+\*)"))
            {
                if (part.Length == 0) continue;
                bool bold = part.Length > 4 && part.StartsWith("**"), name = !bold && part.Length > 2 && part[0] == '*' && part[part.Length - 1] == '*';
                var r = new System.Windows.Documents.Run(bold ? part.Substring(2, part.Length - 4) : name ? part.Substring(1, part.Length - 2) : part);
                if (bold) r.FontWeight = FontWeights.SemiBold; if (name) r.FontStyle = FontStyles.Italic;
                t.Inlines.Add(r);
            }
        }

        UIElement LanguageButton()
        {
            Func<string, UIElement> row = code =>
            {
                var sp = new StackPanel { Orientation = Orientation.Horizontal };
                sp.Children.Add(new Flag(code));
                var t = Ui.Text(Lang.Name(code), 12.5, Ink, FontWeights.Normal); t.Margin = new Thickness(10, 0, 0, 1); t.VerticalAlignment = VerticalAlignment.Center;
                sp.Children.Add(t);
                return sp;
            };
            var line = new DockPanel();
            var arrow = Icons.Make(Geometry.Parse("M4.5,9.5 L8,6 L11.5,9.5"), Theme.Brush("#AEB8CE"), 16, 1.4); DockPanel.SetDock(arrow, Dock.Right);
            line.Children.Add(arrow); line.Children.Add(row(Lang.Code));
            Border b = null;
            b = Ui.Button(line, Theme.Brush("#0CFFFFFF"), Theme.Brush("#18FFFFFF"), () =>
            {
                Menus.Open(b, Lang.All.Select(l => new Menus.Line { Look = row(l[0]), Name = l[1], On = l[0] == Lang.Code, Click = () => { if (l[0] == Lang.Code) return; Store.SetApp("language", l[0]); Lang.Code = l[0]; Build(); } }));
            }, new CornerRadius(10));
            b.Padding = new Thickness(12, 8, 9, 8); b.ToolTip = Lang.T("Language", "Idioma");
            return b;
        }

        void NavItem(string id, string label, string path)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            row.Children.Add(Icons.Make(Geometry.Parse(path), Theme.Brush("#C9D3EA"), 16, 1.3));
            var t = Ui.Text(label, 13, Ink, FontWeights.Normal); t.Margin = new Thickness(11, 0, 0, 1); t.VerticalAlignment = VerticalAlignment.Center;
            row.Children.Add(t);
            var b = Ui.Button(row, new SolidColorBrush(Colors.Transparent), new SolidColorBrush(Colors.Transparent), () => Go(id), new CornerRadius(10));
            b.Padding = new Thickness(10, 9, 10, 9); b.Margin = new Thickness(0, 0, 0, 3); b.Tag = id;
            nav.Children.Add(b);
        }

        public void Go(string id)
        {
            int slash = id.IndexOf('/'); if (slash > 0) { group[id.Substring(0, slash)] = id.Substring(slash + 1); id = id.Substring(0, slash); } // "Dock/icons": the page, open there
            current = id;
            foreach (Border b in nav.Children)
            {
                bool on = (string)b.Tag == id;
                ((SolidColorBrush)b.Background).Color = on ? Color.FromArgb(0x38, 0x4D, 0x8D, 0xFF) : Colors.Transparent;
                ((SolidColorBrush)b.BorderBrush).Color = on ? Color.FromArgb(0x50, 0x7F, 0xB2, 0xFF) : Colors.Transparent;
            }
            Show(0);
        }

        void Show(double offset) { using (Module.Reading()) Fill(offset); }

        void Fill(double offset)
        {
            Menus.Close(); live.Clear(); page.Children.Clear(); search = null;
            UIElement body;
            var m = Store.Modules.FirstOrDefault(x => x.Id == current);
            if (m != null) body = ModulePage(m);
            else body = current == "profiles" ? ProfilesPage() : current == "widgets" ? WidgetsPage() : current == "windows" ? WindowsPage() : current == "updates" ? UpdatesPage() : current == "about" ? AboutPage() : HomePage();
            page.Children.Add(body);
            var sv = Scroller(body);
            if (sv != null && offset > 0) { sv.UpdateLayout(); sv.ScrollToVerticalOffset(offset); }
            else { Ui.Animate(page, OpacityProperty, 0.2, 1, 180, Ui.CubicOut, 0); Ui.Watch(260); }
            seen = State();
        }

        static ScrollViewer Scroller(UIElement e)
        {
            var g = e as Panel;
            return e as ScrollViewer ?? (g == null ? null : g.Children.OfType<ScrollViewer>().FirstOrDefault());
        }

        string State()
        {
            var m = Store.Modules.FirstOrDefault(x => x.Id == current);
            if (m != null) return m.Snapshot();
            if (current == "home") return string.Join("|", Store.Modules.Select(x => x.Enabled + "" + x.IsInstalled + x.IsOffInWindhawk)) + Setup.Health.Text + mending;
            return current == "windows" ? string.Join("|", WindowsSetting.All.Select(w => w.Get())) : "";
        }

        /// <summary>Something changed in the island, in Windhawk or in Windows: shown here too.</summary>
        void CheckOutside()
        {
            if (WindowState == WindowState.Minimized || Mouse.LeftButton == MouseButtonState.Pressed || Keyboard.FocusedElement is TextBox) return;
            string now = State();
            if (now == seen) return;
            seen = now;
            Tint();
            var sv = page.Children.Count > 0 ? Scroller(page.Children[0]) : null;
            Show(sv == null ? 0 : sv.VerticalOffset);
        }

        void Touched() { using (Module.Reading()) { seen = State(); foreach (var f in live.ToList()) f(); } }

        // ------------------------------------------------------------------ pieces

        static StackPanel Head(string title, string sub)
        {
            var sp = new StackPanel { Margin = new Thickness(0, 0, 150, 18) };
            var t = Ui.Text(title, 25, Ink, FontWeights.SemiBold); t.FontFamily = Theme.DisplayFont;
            sp.Children.Add(t);
            var s = Ui.Text(sub, 13, Soft, FontWeights.Normal); s.TextWrapping = TextWrapping.Wrap; s.Margin = new Thickness(0, 3, 0, 0);
            sp.Children.Add(s);
            return sp;
        }

        static UIElement Heading(string text, string sub = null)
        {
            var sp = new StackPanel { Margin = new Thickness(2, 20, 0, 9) };
            sp.Children.Add(Ui.Text(text, 15, Ink, FontWeights.SemiBold));
            if (sub != null) { var s = Ui.Text(sub, 12, Soft, FontWeights.Normal); s.TextWrapping = TextWrapping.Wrap; sp.Children.Add(s); }
            return sp;
        }

        internal static Border Card(UIElement child)
        {
            return new Border { Child = child, CornerRadius = new CornerRadius(13), Background = Theme.Brush("#10FFFFFF"), BorderBrush = Theme.Brush("#16FFFFFF"), BorderThickness = new Thickness(1), Padding = new Thickness(16, 11, 14, 11), Margin = new Thickness(0, 0, 14, 7) };
        }

        internal static Border Push(string label, Action click, bool strong = false)
        {
            var t = Ui.Text(label, 12.5, strong ? "#FFFFFF" : "#DDE4F2", FontWeights.SemiBold);
            t.HorizontalAlignment = HorizontalAlignment.Center; t.VerticalAlignment = VerticalAlignment.Center;
            var b = Ui.Button(t, Theme.Brush(strong ? "#CC2F6BFF" : "#14FFFFFF"), Theme.Brush(strong ? "#55A8CCFF" : "#22FFFFFF"), click, new CornerRadius(10));
            b.Padding = new Thickness(14, 8, 14, 8); b.Margin = new Thickness(0, 0, 8, 0);
            return b;
        }

        internal static Grid Line(string label, string hint, UIElement control)
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 18, 0) };
            var l = Ui.Text(label, 13, Ink, FontWeights.Normal); l.TextWrapping = TextWrapping.Wrap;
            sp.Children.Add(l);
            if (!string.IsNullOrEmpty(hint)) { var h = Ui.Text(hint, 11.5, Soft, FontWeights.Normal); h.TextWrapping = TextWrapping.Wrap; h.Margin = new Thickness(0, 2, 0, 0); sp.Children.Add(h); }
            g.Children.Add(sp);
            Grid.SetColumn(control, 1);
            g.Children.Add(control);
            return g;
        }

        internal static Toggle Switch(bool on, Action<bool> set)
        {
            var t = new Toggle { VerticalAlignment = VerticalAlignment.Center };
            t.SetOn(on, false);
            t.Toggled += set;
            return t;
        }

        static ScrollViewer Scroll(UIElement content)
        {
            return new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = content, Padding = new Thickness(0, 0, 4, 20), Focusable = false };
        }

        static Border Drop(IEnumerable<Choice> choices, string value, Action<string> pick)
        {
            var list = choices.ToList();
            var text = Ui.Text("", 12.5, Ink, FontWeights.Normal);
            text.TextTrimming = TextTrimming.CharacterEllipsis; text.MaxWidth = 260;
            var now = list.FirstOrDefault(c => c.Value == value);
            text.Text = now == null ? value : now.Name.ToString();
            var sp = new StackPanel { Orientation = Orientation.Horizontal };
            sp.Children.Add(text);
            var arrow = Icons.Make(Geometry.Parse("M4.5,6.5 L8,10 L11.5,6.5"), Theme.Brush("#AEB8CE"), 16, 1.4); arrow.Margin = new Thickness(8, 0, 0, 0);
            sp.Children.Add(arrow);
            Border b = null;
            b = Ui.Button(sp, Theme.Brush("#16FFFFFF"), Theme.Brush("#22FFFFFF"), () =>
            {
                Menus.Open(b, list.Select(c => new Menus.Line { Look = Ui.Text(c.Name.ToString(), 13, Ink, FontWeights.Normal), Name = c.Name.ToString(), On = c.Value == value, Click = () => { value = c.Value; text.Text = c.Name.ToString(); pick(c.Value); } }));
            }, new CornerRadius(9));
            b.Padding = new Thickness(12, 7, 9, 7); b.VerticalAlignment = VerticalAlignment.Center;
            return b;
        }

        // ------------------------------------------------------------------ a module's options

        TextBox search;

        UIElement ModulePage(Module m)
        {
            var g = new Grid();
            for (int i = 0; i < 4; i++) g.RowDefinitions.Add(new RowDefinition { Height = i == 3 ? new GridLength(1, GridUnitType.Star) : GridLength.Auto });
            g.Children.Add(Head(m.Name.ToString(), m.Hint.ToString()));

            var bar = new DockPanel { Margin = new Thickness(0, 0, 14, 12), LastChildFill = true };
            var on = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 18, 0) };
            on.Children.Add(Switch(m.Enabled && !m.IsOffInWindhawk, v =>
            {
                m.Enabled = v;
                if (v && m.IsOffInWindhawk) Tell(Lang.T("It is turned off in Windhawk: turn it on there.", "O módulo está desligado no Windhawk: ligue-o por lá."));
                Touched();
            }));
            var state = Ui.Text("", 12.5, Soft, FontWeights.Normal); state.Margin = new Thickness(10, 0, 0, 0); state.VerticalAlignment = VerticalAlignment.Center;
            Action say = () => state.Text = StateOf(m);
            say(); live.Add(say);
            on.Children.Add(state);
            DockPanel.SetDock(on, Dock.Left); bar.Children.Add(on);
            var reset = Push("Vitra Default", () =>
            {
                if (!Ask(string.Format(Lang.T("Put “{0}” back to Vitra Default, the official look? Only this part changes, and the current one is kept in “Undo”, in Presets and profiles.", "Voltar “{0}” ao Vitra Default, o visual oficial? Só esta parte muda, e o estado atual fica em “Desfazer”, em Presets e perfis."), m.Name))) return;
                Store.KeepForUndo(); m.ResetAll(); Show(0);
            });
            reset.ToolTip = Lang.T("Puts only this part back to the official look", "Volta só esta parte ao visual oficial"); DockPanel.SetDock(reset, Dock.Right); bar.Children.Add(reset);
            search = new TextBox { Height = 34, MaxWidth = 300, HorizontalAlignment = HorizontalAlignment.Right, Width = 260, Margin = new Thickness(0, 0, 10, 0), ToolTip = "Ctrl+F" };
            var hint = Ui.Text(Lang.T("Search the options", "Procurar nas opções"), 12.5, Faint, FontWeights.Normal);
            hint.IsHitTestVisible = false; hint.HorizontalAlignment = HorizontalAlignment.Right; hint.Width = 250; hint.VerticalAlignment = VerticalAlignment.Center;
            var box = new Grid(); box.Children.Add(search); box.Children.Add(hint);
            bar.Children.Add(box);
            Grid.SetRow(bar, 1); g.Children.Add(bar);

            var chips = new WrapPanel { Margin = new Thickness(0, 0, 14, 10) };
            Grid.SetRow(chips, 2); g.Children.Add(chips);
            var content = new StackPanel();
            var sv = Scroll(content); Grid.SetRow(sv, 3); g.Children.Add(sv);

            var sheets = Layouts.For(m);
            Action<Sheet> fill = null;
            int always = live.Count; // the ones after it are of the sheet that is open
            fill = part =>
            {
                Menus.Close();
                group[m.Id] = part.Key;
                foreach (Border c in chips.Children) MarkChip(c, c.Tag == part);
                content.Children.Clear();
                if (live.Count > always) live.RemoveRange(always, live.Count - always);
                if (m.Id == "Dock" && part.Key != "items" && part.Key != "hide" && part.Key != "monitors") content.Children.Add(new DockPreview(m) { Margin = new Thickness(0, 0, 14, 10) });
                if (m.Id == "Capture" && Capture.Try.Pages.Contains(part.Key)) content.Children.Add(new Capture.Try(part.Key) { Margin = new Thickness(0, 0, 14, 10) });
                string about = part.Hint.ToString();
                if (about.Length > 0) { var t = Ui.Text(about, 12.5, Soft, FontWeights.Normal); t.TextWrapping = TextWrapping.Wrap; t.Margin = new Thickness(2, 0, 14, 10); content.Children.Add(t); }
                if (Store.Rival(m.Id) != null) content.Children.Add(Card(Line(Lang.T("Another mod also changes this", "Outro mod também muda isto"), string.Format(Lang.T("Turn “{0}” off in Windhawk: both paint the same place, and Vitra already has its themes.", "Desligue o “{0}” no Windhawk: os dois pintam o mesmo lugar, e o Vitra já tem os temas dele."), m.Id == "Start" ? "Windows 11 Start Menu Styler" : "Windows 11 Notification Center Styler"), new Border())));
                if (m.Id == "Cursors")
                {
                    if (Pointers.Engine.Rival() != null) content.Children.Add(Card(Line(Lang.T("Another mod also changes the cursors", "Outro mod também troca os cursores"), Lang.T("“Mouse Cursor Themes” covers these. Turn it off in Windhawk to see the ones chosen here.", "O “Mouse Cursor Themes” cobre estes. Desligue-o no Windhawk para ver os escolhidos aqui."), new Border())));
                    if (part.Key == "cursors") { 
                        var bring = Push(Lang.T("Choose files…", "Escolher arquivos…"), () => { if (BringCursors(m)) { Touched(); Show(0); } }, true); bring.Margin = new Thickness(0); bring.VerticalAlignment = VerticalAlignment.Center;
                        content.Children.Add(Card(Line(Lang.T("Import cursors", "Importar cursores"), Lang.T("Use here the packs that you downloaded: .cur, .ani, .png, or the whole .zip. They stay only in this computer", "Use aqui os pacotes que você baixou: .cur, .ani, .png ou o .zip inteiro. Eles ficam só neste computador"), bring)));
                        content.Children.Add(Pointers.Page.Gallery(m, Heading, f => f.Group != "mine" ? null : Remove(m, f, () => { Touched(); Show(0); }), () => { Touched(); Show(sv.VerticalOffset); })); }
                    content.Children.Add(Heading(Lang.T("Try them here", "Experimente aqui"), Lang.T("Move over each one, and click with both buttons.", "Passe por cima de cada um e clique com os dois botões.")));
                    content.Children.Add(Pointers.Page.Try(m, part.Key == "roles"));
                }
                if (m.Id == "Animations" || m.Id == "Glass") content.Children.Add(TryBar());
                if (part.Key == "effect" && m.Id == "Glass" && TerminalGlass.There)
                    content.Children.Add(Card(Line("Windows Terminal", Lang.T("Windows Terminal's own acrylic, for PowerShell and Command Prompt. It is an extension of the Terminal: your settings there aren't touched, and win over it. Counts for new Terminal windows", "O acrílico do próprio Windows Terminal, para PowerShell e Prompt de Comando. É uma extensão do Terminal: suas configurações de lá não são alteradas e têm prioridade. Vale para novas janelas do Terminal"), Switch(TerminalGlass.On, yes => TerminalGlass.On = yes))));
                foreach (var place in part.Places) content.Children.Add(PlaceOf(m, place));
                var keys = part.Places.SelectMany(p => p.Rows.Select(Layouts.Key).Concat(p.Cards == null ? new string[0] : new[] { p.Cards })).Distinct().ToList();
                var one = Push(Lang.T("Reset this page", "Redefinir esta página"), () => { foreach (var k in keys) if (m.IsChanged(k)) m.Reset(k); foreach (var p in part.Places) if (p.Styles != null) foreach (var k in Layouts.Styles[p.Styles].SelectMany(x => x.Values.Keys).Distinct()) if (m.IsChanged(k)) m.Reset(k); Show(0); });
                one.HorizontalAlignment = HorizontalAlignment.Left; one.Margin = new Thickness(0, 10, 0, 0);
                content.Children.Add(one);
                sv.ScrollToTop();
            };
            foreach (var part in sheets)
            {
                var p = part;
                var t = Ui.Text(p.Name.ToString(), 12.5, Ink, FontWeights.Normal);
                var c = Ui.Button(t, new SolidColorBrush(), new SolidColorBrush(), () => { search.Text = ""; fill(p); }, new CornerRadius(14));
                c.Padding = new Thickness(12, 5, 12, 6); c.Margin = new Thickness(0, 0, 6, 6); c.Tag = p;
                chips.Children.Add(c);
            }
            if (m.Groups.Count == 0) { content.Children.Add(Ui.Text(Lang.T("The options' file is missing: install the app again.", "O arquivo de opções não foi encontrado: instale o aplicativo de novo."), 13, Soft, FontWeights.Normal)); return g; }
            string last;
            var first = group.TryGetValue(m.Id, out last) ? sheets.FirstOrDefault(x => x.Key == last) : null;
            fill(first ?? sheets[0]);

            search.TextChanged += delegate
            {
                string q = search.Text.Trim();
                hint.Visibility = search.Text.Length > 0 ? Visibility.Collapsed : Visibility.Visible;
                if (q.Length < 2) { if (q.Length == 0) fill(sheets.FirstOrDefault(x => x.Key == group[m.Id]) ?? sheets[0]); return; }
                foreach (Border c in chips.Children) MarkChip(c, false);
                content.Children.Clear();
                if (live.Count > always) live.RemoveRange(always, live.Count - always);
                int hits = 0;
                foreach (var f in m.Fields.Where(f => !Layouts.Derived.Contains(m.Id + "/" + f.Key)).Where(f => Layouts.NameOf(m, f).Has(q) || f.Name.Has(q) || f.Hint.Has(q) || f.Choices.Any(c => c.Name.Has(q))))
                {
                    Place place; bool now; var sheet = Layouts.Of(m, f.Key, out place, out now); if (sheet == null) continue;
                    if (++hits > 60) break;
                    string where = sheet.Name + (string.IsNullOrEmpty(place.Name.ToString()) ? "" : " › " + place.Name);
                    var there = Ui.Text(now ? where : where + " — " + Lang.T("without effect with what is chosen now", "sem efeito com o que está escolhido agora"), 11.5, now ? Soft : Faint, FontWeights.Normal);
                    there.Margin = new Thickness(4, 4, 0, 3); there.Cursor = Cursors.Hand; there.MouseLeftButtonUp += delegate { search.Text = ""; fill(sheet); };
                    content.Children.Add(there);
                    var row = Row(m, f); if (!now) row.Opacity = 0.5; content.Children.Add(row);
                }
                if (hits == 0) content.Children.Add(Ui.Text(Lang.T("Nothing found.", "Nada encontrado."), 13, Soft, FontWeights.Normal));
            };
            return g;
        }

        static void MarkChip(Border c, bool on)
        {
            ((SolidColorBrush)c.Background).Color = on ? Color.FromArgb(0x50, 0x4D, 0x8D, 0xFF) : Color.FromArgb(0x10, 255, 255, 255);
            ((SolidColorBrush)c.BorderBrush).Color = on ? Color.FromArgb(0x80, 0x8F, 0xBC, 0xFF) : Color.FromArgb(0x18, 255, 255, 255);
        }

        static string StateOf(Module m)
        {
            return !m.IsInstalled ? Lang.T("Not installed in Windhawk", "Não instalado no Windhawk")
                : m.IsOffInWindhawk ? Lang.T("Turned off in Windhawk", "Desligado no Windhawk") : m.Enabled ? Lang.T("On", "Ligado") : Lang.T("Off", "Desligado");
        }

        UIElement TryBar()
        {
            var sp = new WrapPanel();
            Action<string, Action<DemoWindow>> add = (label, act) => { var b = Push(label, () => { if (demo == null) { demo = new DemoWindow(); demo.Closed += delegate { demo = null; }; demo.Show(); if (act == null) return; } if (act != null) act(demo); else demo.Activate(); }); b.Margin = new Thickness(0, 2, 8, 2); sp.Children.Add(b); };
            add(Lang.T("Open a test window", "Abrir janela de teste"), null);
            add(Lang.T("Minimize", "Minimizar"), d => d.Command(0xF020));
            add(Lang.T("Restore", "Restaurar"), d => d.Command(0xF120));
            add(Lang.T("Maximize", "Maximizar"), d => d.Command(0xF030));
            add(Lang.T("Close", "Fechar"), d => d.Command(0xF060));
            return Card(sp);
        }

        /// <summary>A title and its options; each one is seen while it has an effect with what is chosen.</summary>
        UIElement PlaceOf(Module m, Place place)
        {
            var sp = new StackPanel();
            string name = place.Name.ToString();
            if (name.Length > 0) sp.Children.Add(Heading(name, place.Hint.ToString()));
            var seen = new List<Action>();
            if (place.Styles != null) sp.Children.Add(StyleCards(m, place.Styles, seen));
            if (place.Cards != null) { var f = m.Find(place.Cards); if (f != null) sp.Children.Add(ChoiceCards(m, f, seen)); }
            foreach (var one in place.Rows)
            {
                var f = m.Find(Layouts.Key(one)); if (f == null) continue; // of a newer module
                string when = Layouts.When(one); var row = (UIElement)Row(m, f); sp.Children.Add(row);
                if (when != null) seen.Add(() => row.Visibility = Layouts.Holds(when, m.Get) ? Visibility.Visible : Visibility.Collapsed);
            }
            if (place.When != null) seen.Add(() => sp.Visibility = Layouts.Holds(place.When, m.Get) ? Visibility.Visible : Visibility.Collapsed);
            Action show = () => { foreach (var x in seen) x(); };
            show(); live.Add(show);
            return sp;
        }

        UIElement PictureCards(IEnumerable<KeyValuePair<string, Words>> choices, Func<string, UIElement> picture, Func<string> now, Action<string> use, List<Action> seen, Func<string, string> tip = null)
        {
            var wrap = new WrapPanel { Margin = new Thickness(0, 0, 6, 4) };
            foreach (var one in choices)
            {
                string key = one.Key;
                var box = new StackPanel { Width = 139 };
                string title = one.Value.ToString(), more = null; int cut = title.IndexOf(": "); if (cut < 0) cut = title.IndexOf(" (");
                if (cut < 0) cut = title.IndexOf("："); if (cut > 0) { more = title.Substring(cut).Trim(' ', ':', '(', ')', '：'); title = title.Substring(0, cut); }
                var pic = new Border { Height = 74, CornerRadius = new CornerRadius(9), Child = picture(key), IsHitTestVisible = false }; box.Children.Add(pic);
                var t = Ui.Text(title, 12.5, Ink, FontWeights.SemiBold); t.Margin = new Thickness(2, 7, 0, 0); t.TextTrimming = TextTrimming.CharacterEllipsis; box.Children.Add(t);
                if (more != null) { var h = Ui.Text(char.ToUpper(more[0]) + more.Substring(1), 11, Soft, FontWeights.Normal); h.TextWrapping = TextWrapping.Wrap; h.Margin = new Thickness(2, 2, 0, 0); h.MaxHeight = 32; h.TextTrimming = TextTrimming.CharacterEllipsis; box.Children.Add(h); }
                var b = Ui.Button(box, new SolidColorBrush(), new SolidColorBrush(), () => { if (now() != key) { use(key); Touched(); } }, new CornerRadius(13));
                b.Padding = new Thickness(7, 7, 7, 9); b.Margin = new Thickness(0, 0, 8, 8); b.BorderThickness = new Thickness(1.5);
                if (tip != null && tip(key) != null) b.ToolTip = tip(key);
                var moves = pic.Child as StylePicture;
                if (moves != null && moves.Moves) { b.MouseEnter += delegate { moves.Play(true); }; b.MouseLeave += delegate { moves.Play(false); }; }
                seen.Add(() => MarkChip(b, now() == key));
                wrap.Children.Add(b);
            }
            return wrap;
        }

        UIElement StyleCards(Module m, string list, List<Action> seen)
        {
            var styles = Layouts.Styles[list];
            if (styles.Any(s => s.Group.En != null))
            {
                var all = new StackPanel();
                foreach (var part in styles.GroupBy(s => s.Group.En))
                {
                    if (part.Key != null) all.Children.Add(Heading(part.First().Group.ToString(), ""));
                    all.Children.Add(StyleCards(m, list, part.ToArray(), seen));
                }
                return all;
            }
            return StyleCards(m, list, styles, seen);
        }

        UIElement StyleCards(Module m, string list, Style[] styles, List<Action> seen)
        {
            return PictureCards(styles.Select(s => new KeyValuePair<string, Words>(s.Key, s.Name)), k => new StylePicture(m, list, styles.First(s => s.Key == k).Values, styles.First(s => s.Key == k).Draw), () => Layouts.Now(m, list).Key,
                k => { var s = styles.First(x => x.Key == k); if (list == "Dock/style" || list.EndsWith("/theme")) Store.KeepForUndo(); Layouts.Use(m, list, s); }, seen,
                k => { var s = styles.First(x => x.Key == k); return s.Credit == null ? null : string.Format(Lang.T("After the theme “{0}”, of the community", "Inspirado no tema “{0}”, da comunidade"), s.Credit); });
        }

        UIElement ChoiceCards(Module m, Field f, List<Action> seen)
        {
            return PictureCards(f.Choices.Select(c => new KeyValuePair<string, Words>(c.Value, c.Name)), k => new StylePicture(m, m.Id + "/" + f.Key, new Dictionary<string, string> { { f.Key, k } }), () => m.Get(f.Key), k => m.Set(f.Key, k), seen);
        }

        UIElement Row(Module m, Field f)
        {
            if (f.Kind == FieldKind.List) return ListRow(m, f);
            bool other = Layouts.Inverted.Contains(m.Id + "/" + f.Key); // how opaque, said as how transparent
            Func<string, bool, string> turn = (v, inward) => { double n; return other && double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out n) ? Math.Round(Layouts.Turn(f, n, inward)).ToString(CultureInfo.InvariantCulture) : v; };
            var control = Control(other ? new Field { Key = f.Key, Kind = f.Kind, Min = 0, Max = Layouts.Turn(f, f.Min, false), Step = 1 } : f, () => turn(m.Get(f.Key), false), v => { m.Set(f.Key, turn(v, true)); Touched(); });
            var back = Icons.Make(Geometry.Parse("M4,5.2 A5,5 0 1 1 3.2,9.4 M4,2.4 L4,5.4 L7,5.4"), Theme.Brush("#8FA0C4"), 16, 1.3);
            var undo = Ui.Button(back, Brushes.Transparent, Brushes.Transparent, () => { m.Reset(f.Key); Redraw(); }, new CornerRadius(8));
            undo.Padding = new Thickness(5); undo.Margin = new Thickness(0, 0, 8, 0); undo.VerticalAlignment = VerticalAlignment.Center;
            undo.ToolTip = Lang.T("Back to the default", "Voltar ao padrão");
            Action show = () => undo.Visibility = m.IsChanged(f.Key) ? Visibility.Visible : Visibility.Hidden;
            show(); live.Add(show);
            var right = new StackPanel { Orientation = Orientation.Horizontal };
            right.Children.Add(undo); right.Children.Add(control);
            return Card(Line(Layouts.NameOf(m, f).ToString(), Layouts.HintOf(m, f).ToString(), right));
        }

        void Redraw()
        {
            var sv = page.Children.Count > 0 ? Scroller(page.Children[0]) : null;
            Show(sv == null ? 0 : sv.VerticalOffset);
        }

        static UIElement Control(Field f, Func<string> get, Action<string> set)
        {
            var ci = CultureInfo.InvariantCulture;
            string v = get();
            if (f.Kind == FieldKind.Toggle) return Switch(v == "1" || v == "true" || v == "-1", on => set(on ? "1" : "0"));
            if (f.Kind == FieldKind.Choice) return Drop(f.Choices, v, set);
            if (f.Kind == FieldKind.Number)
            {
                double n;
                if (!double.TryParse(v, NumberStyles.Float, ci, out n)) n = 0;
                var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                var s = new Slider { Minimum = Math.Min(f.Min, n), Maximum = Math.Max(f.Max, n), Width = 190, SmallChange = f.Step, LargeChange = f.Step * 5, TickFrequency = f.Step, IsSnapToTickEnabled = true, Value = n };
                var box = new TextBox { Text = v, Width = 62, Height = 32, Margin = new Thickness(12, 0, 0, 0), TextAlignment = TextAlignment.Right };
                bool busy = false;
                // While it is dragged, not more often than the parts can follow.
                var later = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
                later.Tick += delegate { later.Stop(); set(Math.Round(s.Value).ToString(ci)); };
                s.ValueChanged += delegate { if (busy) return; box.Text = Math.Round(s.Value).ToString(ci); if (!later.IsEnabled) later.Start(); };
                Action typed = () =>
                {
                    double x;
                    if (!double.TryParse(box.Text.Trim(), NumberStyles.Float, ci, out x)) { box.Text = Math.Round(s.Value).ToString(ci); return; }
                    x = Math.Round(Math.Max(s.Minimum, Math.Min(s.Maximum, x)));
                    busy = true; s.Value = x; busy = false; box.Text = x.ToString(ci); if (get() != box.Text) set(box.Text);
                };
                box.LostKeyboardFocus += delegate { typed(); };
                box.KeyDown += (o, e) => { if (e.Key == Key.Enter) typed(); };
                sp.Children.Add(s); sp.Children.Add(box);
                return sp;
            }
            if (f.Kind == FieldKind.Color)
            {
                var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                var sample = new Border { Width = 32, Height = 32, CornerRadius = new CornerRadius(9), BorderBrush = Theme.Brush("#40FFFFFF"), BorderThickness = new Thickness(1), Cursor = Cursors.Hand };
                var box = new TextBox { Text = v, Width = 104, Height = 32, Margin = new Thickness(8, 0, 0, 0) };
                Action paint = () => { Color c; bool ok = StylePreset.TryHex(Hex(box.Text), out c); sample.Background = ok ? new SolidColorBrush(c) : (Brush)Brushes.Transparent; };
                Action done = () => { Color c; string t = box.Text.Trim(); if (t.Length > 0 && !StylePreset.TryHex(Hex(t), out c)) { box.Text = get(); } else if (get() != t) set(t); paint(); };
                paint();
                box.LostKeyboardFocus += delegate { done(); };
                box.KeyDown += (o, e) => { if (e.Key == Key.Enter) done(); };
                sample.MouseLeftButtonUp += delegate
                {
                    var wrap = new WrapPanel { Width = 190, Margin = new Thickness(5) };
                    foreach (var h in new[] { "#101218", "#1F1F1F", "#2B2F3A", "#4A5168", "#8A93A8", "#F3F3F3", "#FFFFFF", "#0F1C3F", "#17408B", "#2F6BFF", "#2BD6FF", "#12B5A5", "#47E3A0", "#A4D65E", "#FFD166", "#FF9548", "#FF5C6C", "#FF4F86", "#B45CFF", "#5B3FA8", "#3B1D4A" })
                    {
                        string hex = h;
                        var one = new Border { Width = 22, Height = 22, Margin = new Thickness(2.5), CornerRadius = new CornerRadius(7), Background = Theme.Brush(h), BorderBrush = Theme.Brush("#33FFFFFF"), BorderThickness = new Thickness(1), Cursor = Cursors.Hand };
                        one.MouseLeftButtonUp += delegate { box.Text = hex; Menus.Close(); done(); };
                        wrap.Children.Add(one);
                    }
                    Menus.Open(sample, null, wrap);
                };
                sp.Children.Add(sample); sp.Children.Add(box);
                return sp;
            }
            var text = new TextBox { Text = v, Width = 220, Height = 32, VerticalAlignment = VerticalAlignment.Center };
            text.LostKeyboardFocus += delegate { if (get() != text.Text) set(text.Text.Trim()); };
            text.KeyDown += (o, e) => { if (e.Key == Key.Enter && get() != text.Text) set(text.Text.Trim()); };
            return text;
        }

        static string Hex(string s) { s = (s ?? "").Trim(); return s.Length > 0 && s[0] != '#' ? "#" + s : s; }

        UIElement ListRow(Module m, Field f)
        {
            var sp = new StackPanel();
            sp.Children.Add(Ui.Text(f.Name.ToString(), 13, Ink, FontWeights.SemiBold));
            string h = f.Hint.ToString();
            if (h.Length > 0) { var t = Ui.Text(h, 11.5, Soft, FontWeights.Normal); t.TextWrapping = TextWrapping.Wrap; sp.Children.Add(t); }
            var items = m.List(f);
            var rows = new StackPanel { Margin = new Thickness(0, 6, 0, 0) };
            sp.Children.Add(rows);
            Action save = () => { m.SetList(f, items.Where(i => !string.IsNullOrWhiteSpace(i.First().Value)).ToList()); Touched(); };
            Action draw = null;
            draw = () =>
            {
                rows.Children.Clear();
                foreach (var one in items)
                {
                    var item = one;
                    var box = new StackPanel();
                    foreach (var c in f.Children.Count == 0 ? new List<Field> { new Field { Key = "", Name = new Words("App", "Aplicativo") } } : f.Children)
                    {
                        var part = c;
                        if (!item.ContainsKey(part.Key) || item[part.Key] == "" && part.Kind != FieldKind.Color) { if (part != f.Children.FirstOrDefault()) item[part.Key] = part.Default; }
                        var line = Line(part.Name.ToString(), part.Hint.ToString(), Control(part, () => { string x; return item.TryGetValue(part.Key, out x) ? x : ""; }, v => { item[part.Key] = v; save(); }));
                        line.Margin = new Thickness(0, 4, 0, 4);
                        box.Children.Add(line);
                    }
                    var remove = Push(Lang.T("Remove", "Remover"), () => { items.Remove(item); save(); draw(); });
                    remove.HorizontalAlignment = HorizontalAlignment.Right; remove.Margin = new Thickness(0, 4, 0, 0);
                    box.Children.Add(remove);
                    var card = Card(box); card.Margin = new Thickness(0, 0, 0, 7);
                    rows.Children.Add(card);
                }
                var add = Push(Lang.T("Add", "Adicionar"), () =>
                {
                    var n = new Dictionary<string, string>();
                    if (f.Children.Count == 0) n[""] = ""; else foreach (var c in f.Children) n[c.Key] = c.Default;
                    items.Add(n); draw();
                });
                add.HorizontalAlignment = HorizontalAlignment.Left;
                rows.Children.Add(add);
            };
            draw();
            return Card(sp);
        }

        // ------------------------------------------------------------------ other pages

        UIElement HomePage()
        {
            var sp = new StackPanel();
            if (Setup.Updates.IsNew(Setup.Updates.Known())) { var up = Card(Line(string.Format(Lang.T("Vitra {0} is available", "O Vitra {0} está disponível"), Setup.Updates.Known().Version), null, Push(Lang.T("See", "Ver"), () => Go("updates")))); sp.Children.Add(up); }
            sp.Children.Insert(0, Head(Lang.T("Your Windows, as you like it", "Seu Windows, do seu jeito"), Lang.T("Each part works by itself. Turn on only what you want; everything applies at once.", "Cada parte funciona sozinha. Ligue só o que quiser; tudo vale na hora.")));
            if (Setup.Health.Text != "" || mending != null) sp.Children.Add(HealthCard());
            if (applied != null && Store.CanUndo) sp.Children.Add(Card(Line(string.Format(Lang.T("“{0}” is in use", "“{0}” está em uso"), applied), Lang.T("Your look from before was kept.", "O seu visual de antes ficou guardado."), Push(Lang.T("Undo", "Desfazer"), () => { applied = null; Store.Undo(host); Go(current); }, true))));
            foreach (var one in Store.Modules)
            {
                var m = one;
                var right = new StackPanel { Orientation = Orientation.Horizontal };
                var state = Ui.Text(StateOf(m), 12, Soft, FontWeights.Normal); state.VerticalAlignment = VerticalAlignment.Center; state.Margin = new Thickness(0, 0, 12, 0);
                right.Children.Add(state);
                if (m.IsInstalled && !m.IsOffInWindhawk) right.Children.Add(Switch(m.Enabled, v => { m.Enabled = v; state.Text = StateOf(m); seen = State(); }));
                var open = Push(Lang.T("Customize", "Personalizar"), () => Go(m.Id)); open.Margin = new Thickness(12, 0, 0, 0);
                right.Children.Add(open);
                sp.Children.Add(Card(Line(m.Name.ToString(), m.Hint.ToString(), right)));
            }
            sp.Children.Add(Heading(Lang.T("Ready looks", "Visuais prontos"), Lang.T("A starting point: change anything afterwards.", "Um ponto de partida: mude o que quiser depois.")));
            sp.Children.Add(PresetCards());
            sp.Children.Add(BackToDefault("home"));
            return Scroll(sp);
        }

        static string mending; // what the repair is doing, or how it ended

        /// <summary>A part that is on and isn't working: which one, why, and the button that puts it right.</summary>
        UIElement HealthCard()
        {
            bool busy = Setup.Health.Mending;
            var what = Ui.Text(Setup.Health.Text != "" ? Setup.Health.Title : Lang.T("Repairing", "Reparando"), 14, Ink, FontWeights.SemiBold); what.TextWrapping = TextWrapping.Wrap;
            var why = Ui.Text(mending ?? Setup.Health.Text, 12, Soft, FontWeights.Normal); why.TextWrapping = TextWrapping.Wrap; why.Margin = new Thickness(0, 3, 16, 0);
            var words = new StackPanel { VerticalAlignment = VerticalAlignment.Center }; words.Children.Add(what); words.Children.Add(why);
            var g = new Grid(); g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); g.Children.Add(words);
            if (!busy)
            {
                var b = Push(Lang.T("Repair", "Reparar"), () =>
                {
                    Setup.Health.Repair(s => Dispatcher.BeginInvoke(new Action(() => { mending = s; if (current == "home") Go("home"); })));
                }, true);
                Grid.SetColumn(b, 1); g.Children.Add(b);
            }
            var card = Card(g); card.BorderBrush = Theme.Brush("#66FFB454"); card.BorderThickness = new Thickness(1); return card;
        }

        string applied; // the ready look chosen now, to undo it from the first page

        /// <summary>The official look, everything of it: how Vitra is born.</summary>
        UIElement BackToDefault(string page)
        {
            return Card(Line(Lang.T("Everything as Vitra is born", "Tudo como o Vitra nasce"), Lang.T("The official look and behavior, in every part. To go back in one part only, use the button of its page.", "O visual e o comportamento oficiais, em todas as partes. Para voltar só uma parte, use o botão da página dela."), Push(Lang.T("Back to Vitra Default", "Voltar ao Vitra Default"), () =>
            {
                if (!Ask(Lang.T("Put everything back to Vitra Default, the official look? You can undo it in Presets and profiles.", "Voltar tudo ao Vitra Default, o visual oficial? Dá para desfazer em Presets e perfis."))) return;
                Store.Official(host); Go(page);
            })));
        }

        UIElement PresetCards()
        {
            var wrap = new WrapPanel();
            foreach (var one in Store.Profiles(true))
            {
                var p = one;
                var box = new StackPanel { Width = 226 };
                box.Children.Add(new PresetPicture(p) { Height = 92, Margin = new Thickness(0, 0, 0, 9) });
                box.Children.Add(Ui.Text(p.Name.ToString(), 13.5, Ink, FontWeights.SemiBold));
                var h = Ui.Text(p.Hint.ToString(), 11.5, Soft, FontWeights.Normal); h.TextWrapping = TextWrapping.Wrap; h.Height = 46; h.Margin = new Thickness(0, 2, 0, 0);
                box.Children.Add(h);
                var b = Ui.Button(box, Theme.Brush("#10FFFFFF"), Theme.Brush("#1CFFFFFF"), () => { if (!Message(string.Format(Lang.T("Change the look of everything to “{0}”? It changes the taskbar, the island, the windows, the glass and the cursors. The look you have now is kept: “Undo” brings it back.", "Trocar todo o visual para “{0}”? Isso muda a barra, a ilha, as janelas, o vidro e os cursores. O visual de agora fica guardado: “Desfazer” traz ele de volta."), p.Name), true)) return; Store.Apply(p, host); applied = p.Name.ToString(); Go(current); }, new CornerRadius(14));
                b.Padding = new Thickness(11); b.Margin = new Thickness(0, 0, 10, 10);
                wrap.Children.Add(b);
            }
            return wrap;
        }

        UIElement ProfilesPage()
        {
            var sp = new StackPanel();
            sp.Children.Add(Head(Lang.T("Presets and profiles", "Presets e perfis"), Lang.T("Presets change the look and leave your rules alone. Profiles keep everything you chose.", "Os presets mudam o visual e preservam suas regras. Os perfis guardam tudo o que você escolheu.")));
            var bar = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
            var name = new TextBox { Width = 210, Height = 34, Margin = new Thickness(0, 0, 8, 0), Text = Lang.T("My look", "Meu visual") };
            bar.Children.Add(name);
            bar.Children.Add(Push(Lang.T("Save what is on now", "Salvar o que está em uso"), () =>
            {
                string file = string.Concat(name.Text.Split(Path.GetInvalidFileNameChars())).Trim();
                if (file.Length == 0) return;
                if (File.Exists(Path.Combine(Store.Folder, file + ".vitra")) && !Ask(string.Format(Lang.T("Replace the profile “{0}”?", "Substituir o perfil “{0}”?"), file))) return;
                Store.Save(name.Text); Go("profiles");
            }, true));
            bar.Children.Add(Push(Lang.T("Import…", "Importar…"), Import));
            if (Store.CanUndo) bar.Children.Add(Push(Lang.T("Undo the last change of look", "Desfazer a última troca de visual"), () => { Store.Undo(host); Go("profiles"); }));
            sp.Children.Add(bar);
            foreach (var one in Store.Profiles(false))
            {
                var p = one;
                var right = new StackPanel { Orientation = Orientation.Horizontal };
                right.Children.Add(Push(Lang.T("Use", "Usar"), () => { Store.Apply(p, host); Go("profiles"); }, true));
                right.Children.Add(Push(Lang.T("Export…", "Exportar…"), () => Export(p)));
                right.Children.Add(Push(Lang.T("Delete", "Excluir"), () => { if (Ask(string.Format(Lang.T("Delete the profile “{0}”?", "Excluir o perfil “{0}”?"), p.Name))) { File.Delete(p.Path); Go("profiles"); } }));
                sp.Children.Add(Card(Line(p.Name.ToString(), File.GetLastWriteTime(p.Path).ToString("g"), right)));
            }
            sp.Children.Add(Heading("Presets"));
            sp.Children.Add(PresetCards());
            sp.Children.Add(Heading("Vitra Default"));
            sp.Children.Add(BackToDefault("profiles"));
            return Scroll(sp);
        }

        UIElement Remove(Module m, Pointers.Family f, Action done)
        {
            var b = Push(Lang.T("Delete", "Excluir"), () =>
            {
                if (!Ask(string.Format(Lang.T("Delete the imported collection “{0}”? The files that you downloaded aren't touched.", "Excluir a coleção importada “{0}”? Os arquivos que você baixou não são alterados."), f.Name))) return;
                try { Pointers.Imported.Remove(f); } catch (Exception ex) { Log.Error("Remove cursors", ex); }
                Pointers.Engine.Again(m); done();
            });
            b.MouseLeftButtonUp += (s, e) => e.Handled = true; b.Padding = new Thickness(10, 3, 10, 4); b.Margin = new Thickness(0, 4, 0, 0); return b;
        }

        /// <summary>Cursor files of the user's: what each one is for, a name, and they become a collection.</summary>
        bool BringCursors(Module m)
        {
            var d = new Microsoft.Win32.OpenFileDialog { Multiselect = true, Title = Lang.T("Import cursors", "Importar cursores"), Filter = Lang.T("Cursors", "Cursores") + " (*.cur;*.ani;*.png;*.zip;*.inf)|*.cur;*.ani;*.png;*.ico;*.zip;*.inf" };
            if (d.ShowDialog(this) != true) return false;
            List<Pointers.Imported.Item> items; string title;
            try { items = Pointers.Imported.Offer(d.FileNames, out title); } catch (Exception ex) { Log.Error("Import cursors", ex); items = new List<Pointers.Imported.Item>(); title = ""; }
            if (items.Count == 0) { Tell(Lang.T("There are no cursors that can be read in these files.", "Não há cursores que possam ser lidos nestes arquivos.")); return false; }
            bool yes = false; var w = CursorSheet(items, title, name =>
            {
                try { var f = Pointers.Imported.Save(name, items); Pointers.Engine.Again(m); m.Set("cursors.family", f.Key); yes = true; } catch (Exception ex) { Log.Error("Save cursors", ex); Tell(Lang.T("The collection couldn't be saved.", "Não foi possível salvar a coleção.")); }
            });
            w.Owner = this; w.ShowDialog(); return yes;
        }

        internal static Window CursorSheet(List<Pointers.Imported.Item> items, string title, Action<string> save)
        {
            var w = new Window { WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = Brushes.Transparent, SizeToContent = SizeToContent.WidthAndHeight, WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false, ResizeMode = ResizeMode.NoResize, FontFamily = Theme.Font, Title = "Vitra" };
            var sp = new StackPanel { Width = 560 }; var t = Ui.Text(Lang.T("What is each one for?", "Para que serve cada um?"), 18, Ink, FontWeights.SemiBold); sp.Children.Add(t);
            var h = Ui.Text(Lang.T("Vitra guessed by the names. Correct what isn't right; the states left out keep Windows' cursor.", "O Vitra adivinhou pelos nomes. Corrija o que não estiver certo; os estados que faltarem ficam com o cursor do Windows."), 12, Soft, FontWeights.Normal); h.TextWrapping = TextWrapping.Wrap; h.Margin = new Thickness(0, 4, 0, 12); sp.Children.Add(h);
            var box = new TextBox { Text = string.IsNullOrWhiteSpace(title) ? Lang.T("My cursors", "Meus cursores") : title.Trim(), Height = 34, MaxLength = 60, VerticalContentAlignment = VerticalAlignment.Center }; sp.Children.Add(box);
            var list = new StackPanel(); var drops = new List<Border>(); Action fill = null;
            fill = () =>
            {
                list.Children.Clear();
                foreach (var one in items)
                {
                    var i = one; var row = new Grid { Margin = new Thickness(0, 0, 8, 6) }; row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(48) }); row.ColumnDefinitions.Add(new ColumnDefinition()); row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                    row.Children.Add(new Image { Source = i.Look.Frames[0].Last().Image, Width = 34, Height = 34, HorizontalAlignment = HorizontalAlignment.Left });
                    var n = Ui.Text(i.Name, 12.5, "#DDE4F2", FontWeights.Normal); n.TextTrimming = TextTrimming.CharacterEllipsis; n.VerticalAlignment = VerticalAlignment.Center; n.ToolTip = i.Name; n.Margin = new Thickness(0, 0, 10, 0); Grid.SetColumn(n, 1); row.Children.Add(n);
                    var pick = Drop(new[] { new Choice { Value = "", Name = new Words("Don't use", "Não usar") } }.Concat(Pointers.Engine.RoleNames.Select(r => new Choice { Value = r.Key.ToString(), Name = r.Value })), i.Role == null ? "" : i.Role.ToString(), v =>
                    {
                        Pointers.Role r; if (!Enum.TryParse(v, out r)) i.Role = null; else { foreach (var o in items) if (o != i && o.Role == r) o.Role = null; i.Role = r; } // one file for each state
                        w.Dispatcher.BeginInvoke(fill);
                    }); Grid.SetColumn(pick, 2); row.Children.Add(pick); list.Children.Add(row);
                }
            };
            fill(); sp.Children.Add(new ScrollViewer { Content = list, MaxHeight = 380, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Margin = new Thickness(0, 12, 0, 0), Focusable = false });
            var b = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 14, -8, 0) }; b.Children.Add(Push(Lang.T("Cancel", "Cancelar"), w.Close));
            b.Children.Add(Push(Lang.T("Import", "Importar"), () => { if (!items.Any(i => i.Role != null)) return; w.Close(); string name = box.Text.Trim(); save(name.Length == 0 ? Lang.T("My cursors", "Meus cursores") : name); }, true)); sp.Children.Add(b);
            w.Content = Ui.Glass(sp, 20, new Thickness(24, 22, 24, 18)); w.KeyDown += (s, e) => { if (e.Key == Key.Escape) w.Close(); }; return w;
        }

        void Import()
        {
            var d = new Microsoft.Win32.OpenFileDialog { Filter = "Vitra (*.vitra)|*.vitra" };
            if (d.ShowDialog(this) != true) return;
            try
            {
                if (new FileInfo(d.FileName).Length > 1 << 20) throw new InvalidDataException();
                var p = Profile.Read(d.FileName);
                if (p.Values.Count == 0) throw new InvalidDataException();
                string to = Path.Combine(Store.Folder, Path.GetFileNameWithoutExtension(d.FileName) + ".vitra");
                if (File.Exists(to) && !Ask(string.Format(Lang.T("Replace the profile “{0}”?", "Substituir o perfil “{0}”?"), p.Name))) return;
                p.Write(to);
                Go("profiles");
            }
            catch (Exception ex) { Log.Error("Import", ex); Tell(Lang.T("This file isn't a Vitra profile.", "Este arquivo não é um perfil do Vitra.")); }
        }

        void Export(Profile p)
        {
            var d = new Microsoft.Win32.SaveFileDialog { Filter = "Vitra (*.vitra)|*.vitra", FileName = Path.GetFileName(p.Path) };
            if (d.ShowDialog(this) != true) return;
            try { File.Copy(p.Path, d.FileName, true); } catch (Exception ex) { Log.Error("Export", ex); Tell(ex.Message); }
        }

        UIElement WidgetsPage()
        {
            var sp = new StackPanel();
            sp.Children.Add(Head("Widgets", Lang.T("Small floating controls that work with or without the rest.", "Pequenos controles flutuantes, que funcionam com ou sem o resto.")));
            var audio = new StackPanel { Orientation = Orientation.Horizontal };
            audio.Children.Add(Push(Lang.T("Customize", "Personalizar"), host.ShowSettings));
            audio.Children.Add(Switch(host.AudioOn, host.SetAudio));
            sp.Children.Add(Card(Line("MuteFlow", Lang.T("Turns audio outputs on and off, for one device or a group", "Liga e desliga saídas de áudio, de um dispositivo ou de um grupo"), audio)));
            sp.Children.Add(Card(Line(Lang.T("MuteFlow above everything", "MuteFlow acima de tudo"), Lang.T("Over the other windows, not only on the desktop. A right click on a widget pins only that one", "Por cima das outras janelas, não só na área de trabalho. O botão direito em um widget fixa só ele"), Switch(host.AudioTop, host.SetAudioTop))));
            sp.Children.Add(Card(Line(Lang.T("Notepad as a note", "Bloco de Notas como post-it"), Lang.T("A pin on the title bar of Windows' Notepad: pinned, it becomes a small note above everything. Right click to pin it at its own size", "Um alfinete na barra de título do Bloco de Notas do Windows: fixado, ele vira um bilhete pequeno acima de tudo. Botão direito para fixar no tamanho atual"), Switch(NotePin.On, host.SetNotes))));
            sp.Children.Add(Card(Line("Player", Lang.T("What plays in each app and browser tab and, if you connect it, Spotify's queue, playlists and search. The island's player has these same pages", "O que toca em cada aplicativo e aba do navegador e, se você conectar, a fila, as playlists e a busca do Spotify. O player da ilha tem estas mesmas páginas"), Push(Lang.T("Open", "Abrir"), host.ShowPlayer))));
            sp.Children.Add(Card(Line(Lang.T("Brightness", "Brilho"), Lang.T("The brightness of each monitor. Click to open the sliders, use the wheel to change them all", "O brilho de cada monitor. Clique para abrir os controles, use a roda do mouse para mudar todos"), Switch(host.BrightnessOn, host.SetBrightness))));
            sp.Children.Add(Card(Line(Lang.T("Brightness above everything", "Brilho acima de tudo"), null, Switch(Store.App("brightness.top") == "1", v => { Store.SetApp("brightness.top", v ? "1" : "0"); host.RestartBrightness(); }))));
            if (BrightnessService.Blocked) sp.Children.Add(Card(Line(Lang.T("External monitors are paused", "Monitores externos em pausa"), Lang.T("Windows stopped during a brightness change. A monitor's driver may be the cause", "O Windows parou durante uma troca de brilho. O driver de um monitor pode ser a causa"), Push(Lang.T("Try again", "Tentar de novo"), () => { BrightnessService.Allow(); host.RestartBrightness(); Go("widgets"); }))));
            bool auto = false;
            try { auto = AutoStart.IsEnabled(); } catch (Exception ex) { Log.Error("AutoStart", ex); }
            sp.Children.Add(Card(Line(Lang.T("Start with Windows", "Iniciar com o Windows"), Lang.T("For the widgets and the cursors' effects: the taskbar, the island and the windows' effects start with Windhawk", "Para os widgets e os efeitos dos cursores: a barra, a ilha e os efeitos das janelas iniciam com o Windhawk"), Switch(auto, v => { try { AutoStart.Set(v); } catch (Exception ex) { Log.Error("AutoStart", ex); } }))));
            return Scroll(sp);
        }

        UIElement WindowsPage()
        {
            var sp = new StackPanel();
            sp.Children.Add(Head("Windows", Lang.T("Windows' own settings that these parts depend on. Changed here or there, both show it.", "Configurações do próprio Windows das quais essas partes dependem. Mudou aqui ou lá, os dois mostram.")));
            foreach (var one in WindowsSetting.All)
            {
                var w = one;
                sp.Children.Add(Card(Line(w.Name.ToString(), w.Hint.ToString(), Switch(w.Get(), v => { w.Set(v); seen = State(); Tint(); }))));
            }
            var b = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 8, 0, 0) };
            b.Children.Add(Push(Lang.T("Taskbar settings", "Configurações da barra de tarefas"), () => Open("ms-settings:taskbar")));
            b.Children.Add(Push(Lang.T("Colors", "Cores"), () => Open("ms-settings:colors")));
            sp.Children.Add(b);
            return Scroll(sp);
        }

        // ------------------------------------------------------------------ updates

        static Setup.Manifest found; static bool working; static string news; // of this run: they outlive a visit to another page

        UIElement UpdatesPage()
        {
            var sp = new StackPanel(); var last = Setup.Updates.Last;
            if (found == null) found = Setup.Updates.Known();
            bool isNew = Setup.Updates.IsNew(found), can = Setup.Updates.Can, old = can && Setup.Where.Mine < Setup.Where.Installed;
            sp.Children.Add(Head(Lang.T("Updates", "Atualizações"), Lang.T("New versions come from Vitra's page on GitHub, and are only installed with its signature.", "As novas versões vêm da página do Vitra no GitHub e só são instaladas com a assinatura dele.")));
            var status = Ui.Text(news ?? (old ? Lang.T("Installed: open Vitra again to use it", "Instalada: abra o Vitra de novo para usá-la") : isNew ? Lang.T("There is a new version", "Há uma versão nova") : last == null ? Lang.T("Not checked yet", "Ainda não verificado") : Lang.T("Vitra is up to date", "O Vitra está atualizado")), 14, Ink, FontWeights.SemiBold);
            status.TextWrapping = TextWrapping.Wrap;
            var numbers = Ui.Text(Lang.T("Installed: ", "Instalada: ") + Setup.Updates.Installed + (found == null ? "" : Lang.T("   ·   Available: ", "   ·   Disponível: ") + found.Version) + (last == null ? "" : Lang.T("   ·   Checked: ", "   ·   Verificado: ") + last.Value.ToString("g")), 12, Soft, FontWeights.Normal);
            numbers.Margin = new Thickness(0, 3, 0, 0);
            var words = new StackPanel { VerticalAlignment = VerticalAlignment.Center }; words.Children.Add(status); words.Children.Add(numbers);
            var g = new Grid(); g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); g.Children.Add(words);
            UIElement button = null;
            if (old) button = Push(Lang.T("Open again", "Abrir de novo"), () => host.Restart(true), true);
            else if (!working && isNew && can) button = Push(Lang.T("Update now", "Atualizar agora"), () => Work(say =>
            {
                var m = found; Setup.Updates.Download(m, n => say(Lang.T("Downloading: ", "Baixando: ") + n + "%"));
                string bad = Setup.Updates.Install(p => say(p.Text)); if (bad == null) Dispatcher.BeginInvoke(new Action(() => host.Restart(true)));
                return bad;
            }), true);
            else if (!working) button = Push(Lang.T("Check now", "Verificar agora"), () => Work(say => { say(Lang.T("Checking…", "Verificando…")); found = Setup.Updates.Check(); return null; }));
            if (button != null) { Grid.SetColumn(button, 1); g.Children.Add(button); }
            tell = status; sp.Children.Add(Card(g));
            sp.Children.Add(Card(Line(Lang.T("Update by itself", "Atualizar automaticamente"), Lang.T("Looks for a new version every six hours, downloads it and installs it while you aren't using the computer. Nothing stays open for this", "Procura uma versão nova a cada seis horas, baixa e instala enquanto você não está usando o computador. Nada fica aberto só para isso"), Switch(Setup.Updates.Auto, v => Setup.Updates.Auto = v))));
            if (!can) sp.Children.Add(Card(Line(Lang.T("This copy doesn't update by itself", "Esta cópia não se atualiza sozinha"), Lang.T("It wasn't put in by the installer. Get the installer once, and the next versions come here", "Ela não foi colocada pelo instalador. Baixe o instalador uma vez, e as próximas versões chegam por aqui"), Push(Lang.T("Open", "Abrir"), () => Open("https://github.com/" + Setup.Updates.Repository + "/releases/latest")))));
            if (found != null)
            {
                sp.Children.Add(Heading(string.Format(Lang.T("What is new in {0}", "Novidades da {0}"), found.Version)));
                var t = Ui.Text("", 13, "#D5DBE8", FontWeights.Normal); Marked(t, found.Notes.Trim()); t.TextWrapping = TextWrapping.Wrap; t.LineHeight = 21; sp.Children.Add(Card(t));
            }
            return Scroll(sp);
        }

        TextBlock tell;

        /// <summary>Off the window's thread, saying how it goes; the page is drawn again at the end.</summary>
        void Work(Func<Action<string>, string> what)
        {
            if (working) return; working = true; news = null; Go("updates");
            ThreadPool.QueueUserWorkItem(delegate
            {
                string bad;
                try { bad = what(s => Dispatcher.BeginInvoke(new Action(() => { news = s; if (tell != null) tell.Text = s; }))); }
                catch (System.Net.WebException ex) { Log.Info("Updates: " + ex.Message); bad = Lang.T("GitHub didn't answer. Check the internet connection.", "O GitHub não respondeu. Confira a internet."); }
                catch (Exception ex) { Log.Error("Updates", ex); bad = ex.Message; }
                Dispatcher.BeginInvoke(new Action(() => { working = false; news = bad; if (current == "updates") Go("updates"); news = null; }));
            });
        }

        UIElement AboutPage()
        {
            var sp = new StackPanel();
            sp.Children.Add(new Logo { Width = 96, Height = 96, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 4, 0, 10) });
            sp.Children.Add(Head("Vitra " + Setup.Updates.Installed, "Windows, reimagined."));
            Action<string, string, string> credit = (what, who, link) =>
            {
                var c = Card(Line(what, who, Push(Lang.T("Open", "Abrir"), () => Open(link))));
                sp.Children.Add(c);
            };
            sp.Children.Add(Heading(Lang.T("Built upon the work of", "Construído sobre o trabalho de")));
            credit("Mac Island & Dock", "caliberda · GPL-3.0 · " + Lang.T("the island", "a ilha"), "https://windhawk.net/mods/mac-island-dock");
            credit("Windows Animations", "ReDrag · MIT · " + Lang.T("the windows' animations", "as animações de janelas"), "https://windhawk.net/mods/windows-animations");
            credit("MacOS Minimize Animation", "Abdullah Masood · MIT · " + Lang.T("ideas for the animations", "ideias para as animações"), "https://windhawk.net/mods/macos-minimize-animation");
            credit("Translucent Windows", "Undisputed00x · MIT · " + Lang.T("the windows' glass", "o vidro das janelas"), "https://windhawk.net/mods/translucent-windows");
            credit("Windows 11 Taskbar Styler", "m417z · GPL-3.0 · " + Lang.T("the taskbar's blur and taskbar code", "o desfoque e o acesso à barra na barra"), "https://windhawk.net/mods/windows-11-taskbar-styler");
            credit("TranslucentTB", "TranslucentTB · GPL-3.0 · " + Lang.T("the blur brush", "o pincel de desfoque"), "https://github.com/TranslucentTB/TranslucentTB");
            credit("Taskbar Dock Animation", "Ph0en1x-dev, incconutwo · " + Lang.T("inspiration for the magnification", "inspiração para a ampliação"), "https://windhawk.net/mods/taskbar-dock-animation");
            credit("Windhawk", "Ramen Software", "https://windhawk.net");
            return Scroll(sp);
        }

        static void Open(string link) { try { Process.Start(new ProcessStartInfo(link) { UseShellExecute = true }); } catch (Exception ex) { Log.Error("Open", ex); } }

        // ------------------------------------------------------------------ messages

        bool Ask(string text) { return Message(text, true); }
        void Tell(string text) { Message(text, false); }

        bool Message(string text, bool question)
        {
            var w = new Window { Owner = this, WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = Brushes.Transparent, SizeToContent = SizeToContent.WidthAndHeight, WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false, ResizeMode = ResizeMode.NoResize, FontFamily = Theme.Font, Title = "Vitra" };
            var sp = new StackPanel { Width = 360 };
            var t = Ui.Text(text, 13.5, Ink, FontWeights.Normal); t.TextWrapping = TextWrapping.Wrap; t.LineHeight = 20;
            sp.Children.Add(t);
            var b = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 18, -8, 0) };
            bool yes = false;
            if (question) b.Children.Add(Push(Lang.T("Cancel", "Cancelar"), w.Close));
            b.Children.Add(Push(question ? Lang.T("Continue", "Continuar") : "OK", () => { yes = true; w.Close(); }, true));
            sp.Children.Add(b);
            w.Content = Ui.Glass(sp, 20, new Thickness(24, 22, 24, 18));
            w.KeyDown += (s, e) => { if (e.Key == Key.Escape) w.Close(); if (e.Key == Key.Enter) { yes = true; w.Close(); } };
            w.ShowDialog();
            return yes;
        }
    }

    /// <summary>A normal window to see the animations and the glass on.</summary>
    public sealed class DemoWindow : Window
    {
        [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);

        public DemoWindow()
        {
            Title = Lang.T("Vitra — test window", "Vitra — janela de teste");
            Width = 640; Height = 400; WindowStartupLocation = WindowStartupLocation.CenterScreen; Icon = CentralWindow.LogoImage(64);
            var g = new LinearGradientBrush(StylePreset.Hex("#1D2B63"), StylePreset.Hex("#6A2E8F"), 45);
            var logo = new Logo { Width = 120, Height = 120 };
            Content = new Border { Background = g, Child = logo };
        }

        public void Command(int c) { PostMessage(new WindowInteropHelper(this).Handle, 0x112, (IntPtr)c, IntPtr.Zero); }
    }
}
