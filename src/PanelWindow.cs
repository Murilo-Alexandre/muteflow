using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using MuteFlow.Interop;

namespace MuteFlow
{
    /// <summary>
    /// The floating glass panel ("Áudio · Controle dos dispositivos"). A separate window that opens at a
    /// comfortable distance from the widget, on whichever side has room, with no pointer between them.
    /// </summary>
    public sealed class PanelWindow : Window
    {
        const double PanelWidth = 356, Margin_ = 40, Gap = 20;
        readonly AppHost host;
        readonly StackPanel rows = new StackPanel();
        readonly Grid surface;
        readonly ScaleTransform scale = new ScaleTransform(1, 1);
        readonly TranslateTransform shift = new TranslateTransform();
        readonly Dictionary<string, Row> rowMap = new Dictionary<string, Row>(StringComparer.OrdinalIgnoreCase);
        string rowKey = "";
        IntPtr hwnd;
        bool closing;
        WidgetWindow anchor;
        GlyphView allOffIcon, allOnIcon;

        sealed class Row
        {
            public Border Root, Tile;
            public Toggle Switch;
            public GlyphView Glyph;
            public System.Windows.Shapes.Path Icon;
            public TextBlock Sub;
            public DeviceView Device;
        }

        public bool IsOpen { get; private set; }

        public PanelWindow(AppHost host)
        {
            this.host = host;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            Topmost = true;
            SizeToContent = SizeToContent.WidthAndHeight;
            Title = "MuteFlow — Áudio";
            UseLayoutRounding = true;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Ideal);

            var content = new StackPanel();
            content.Children.Add(Header());
            rows.Margin = new Thickness(0, 18, 0, 0);
            content.Children.Add(rows);
            content.Children.Add(Footer());

            Border body;
            surface = Ui.GlassSurface(content, 30, new Thickness(22, 20, 22, 22), out body);
            surface.Width = PanelWidth;
            surface.Margin = new Thickness(Margin_);
            surface.RenderTransformOrigin = new Point(0.5, 1);
            var tg = new TransformGroup();
            tg.Children.Add(scale); tg.Children.Add(shift);
            surface.RenderTransform = tg;
            Content = surface;

            SourceInitialized += delegate
            {
                hwnd = new WindowInteropHelper(this).Handle;
                long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE).ToInt64();
                ex = (ex | Native.WS_EX_TOOLWINDOW) & ~Native.WS_EX_APPWINDOW;
                Native.SetWindowLongPtr(hwnd, Native.GWL_EXSTYLE, new IntPtr(ex));
                HwndSource.FromHwnd(hwnd).CompositionTarget.RenderMode = RenderMode.SoftwareOnly;
            };
            Deactivated += delegate { if (IsOpen) Hide_(); };
            KeyDown += (s, e) => { if (e.Key == Key.Escape) Hide_(); };
            Sync(false);
        }

        UIElement Header()
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var titles = new StackPanel();
            var t = Ui.Text("Áudio", 22, "#F7F9FF", FontWeights.SemiBold);
            t.FontFamily = Theme.DisplayFont;
            titles.Children.Add(t);
            var st = Ui.Text("Controle dos dispositivos", 12.5, "#8E97AD", FontWeights.Normal);
            st.Margin = new Thickness(0, 1, 0, 0);
            titles.Children.Add(st);
            g.Children.Add(titles);

            var gear = Icons.Make(Icons.Gear, Theme.Brush("#DDE3F0"), 18, 1.3);
            gear.HorizontalAlignment = HorizontalAlignment.Center; gear.VerticalAlignment = VerticalAlignment.Center;
            var btn = Ui.Button(gear, Theme.Brush("#14FFFFFF"), Theme.Brush("#24FFFFFF"), () => { Hide_(); host.ShowSettings(); }, new CornerRadius(19));
            btn.Width = 38; btn.Height = 38; btn.VerticalAlignment = VerticalAlignment.Top;
            btn.ToolTip = "Personalizar";
            Grid.SetColumn(btn, 1);
            g.Children.Add(btn);
            return g;
        }

        UIElement Footer()
        {
            var g = new Grid { Margin = new Thickness(0, 16, 0, 0) };
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(10) });
            g.ColumnDefinitions.Add(new ColumnDefinition());

            var pal = host.Config.BuildPalette();
            allOffIcon = new GlyphView(0.92, pal, AnimKind.Fluxo, GState.Muted) { IsHitTestVisible = false };
            allOnIcon = new GlyphView(0.92, pal, AnimKind.Fluxo, GState.Active) { IsHitTestVisible = false };

            var off = Ui.Button(ButtonContent(allOffIcon, "Desativar todos"), Theme.Brush("#12FFFFFF"), Theme.Brush("#22FFFFFF"),
                () => host.Audio.Set(VisibleDevices().Select(d => d.Id), false), new CornerRadius(16));
            var onBg = new LinearGradientBrush(Color.FromArgb(0x4A, 0x2F, 0x6B, 0xFF), Color.FromArgb(0x38, 0x2B, 0xA8, 0xFF), 0);
            var onEdge = new LinearGradientBrush(Color.FromArgb(0xA0, 0x4D, 0x8D, 0xFF), Color.FromArgb(0x80, 0x2B, 0xD6, 0xFF), 0);
            var on = Ui.Button(ButtonContent(allOnIcon, "Ativar todos"), onBg, onEdge,
                () => host.Audio.Set(VisibleDevices().Select(d => d.Id), true), new CornerRadius(16));
            off.Height = on.Height = 46;
            Grid.SetColumn(on, 2);
            g.Children.Add(off); g.Children.Add(on);
            return g;
        }

        static UIElement ButtonContent(GlyphView icon, string label)
        {
            var sp = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            icon.Margin = new Thickness(-6, 0, 0, 0);
            sp.Children.Add(icon);
            var t = Ui.Text(label, 13, "#F2F5FB", FontWeights.SemiBold);
            t.VerticalAlignment = VerticalAlignment.Center;
            t.Margin = new Thickness(2, 0, 0, 1);
            sp.Children.Add(t);
            return sp;
        }

        List<DeviceView> VisibleDevices()
        {
            return host.Audio.Devices().Where(d => !host.Config.HiddenDevices.Contains(d.Id, StringComparer.OrdinalIgnoreCase)).ToList();
        }

        public void ApplyLook()
        {
            var pal = host.Config.BuildPalette();
            allOffIcon.SetPalette(pal); allOnIcon.SetPalette(pal);
            foreach (var r in rowMap.Values) if (r.Glyph != null) r.Glyph.SetPalette(TilePalette(pal));
            rowKey = "";
            Sync(false);
        }

        static Palette TilePalette(Palette p)
        {
            return new Palette { Speaker = p.Speaker, Active = p.Active, Mixed = p.Mixed, Muted = p.Muted, Stroke = 1.35, Glow = Math.Min(p.Glow, 0.8), SpeakerGlow = 0 };
        }

        /// <summary>Rebuilds the list when devices appear/disappear; otherwise animates the switches in place.</summary>
        public void Sync(bool animate)
        {
            var list = VisibleDevices();
            string key = string.Join("|", list.Select(d => d.Id + ":" + d.Unplugged));
            if (key != rowKey)
            {
                rowKey = key;
                rowMap.Clear();
                rows.Children.Clear();
                if (list.Count == 0)
                {
                    var empty = Ui.Text("Nenhum dispositivo de saída encontrado.", 12.5, "#8E97AD", FontWeights.Normal);
                    empty.Margin = new Thickness(4, 8, 0, 8);
                    rows.Children.Add(empty);
                }
                foreach (var d in list)
                {
                    var r = BuildRow(d);
                    rowMap[d.Id] = r;
                    rows.Children.Add(r.Root);
                }
                animate = false;
            }
            var pal = host.Config.BuildPalette();
            foreach (var d in list)
            {
                Row r;
                if (!rowMap.TryGetValue(d.Id, out r)) continue;
                r.Device = d;
                if (r.Switch.IsOn != d.Enabled || !animate) r.Switch.SetOn(d.Enabled, animate);
                if (r.Glyph != null) r.Glyph.GoTo(d.Enabled ? GState.Active : GState.Muted, animate);
                if (r.Icon != null)
                    Ui.AnimateColor((SolidColorBrush)r.Icon.Stroke, d.Enabled ? StylePreset.Hex("#EEF4FF") : StylePreset.Hex("#7F8699"), animate ? 300 : 0);
                Color tint = d.Enabled ? GlyphPainter.WithA(pal.Active, 0.13) : GlyphPainter.WithA(pal.Muted, 0.10);
                Ui.AnimateColor((SolidColorBrush)r.Tile.Background, tint, animate ? 360 : 0);
                Ui.AnimateColor((SolidColorBrush)r.Tile.BorderBrush, d.Enabled ? GlyphPainter.WithA(pal.Active, 0.32) : GlyphPainter.WithA(pal.Muted, 0.22), animate ? 360 : 0);
                r.Sub.Text = d.Unplugged ? d.Sub + " · desconectado" : d.Sub;
            }
            bool anyOn = list.Any(d => d.Enabled), anyOff = list.Any(d => !d.Enabled);
            if (allOffIcon != null) { allOffIcon.Opacity = anyOn ? 1 : 0.55; allOnIcon.Opacity = anyOff ? 1 : 0.55; }
        }

        Row BuildRow(DeviceView d)
        {
            var r = new Row { Device = d };
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            r.Tile = new Border
            {
                Width = 44, Height = 44, CornerRadius = new CornerRadius(14), BorderThickness = new Thickness(1),
                Background = new SolidColorBrush(Colors.Transparent), BorderBrush = new SolidColorBrush(Colors.Transparent),
                ClipToBounds = false
            };
            if (d.Kind == DeviceKind.Headphones)
            {
                r.Icon = Icons.Make(Icons.Headphones, new SolidColorBrush(Colors.White), 22, 1.25);
                r.Icon.HorizontalAlignment = HorizontalAlignment.Center; r.Icon.VerticalAlignment = VerticalAlignment.Center;
                r.Tile.Child = r.Icon;
            }
            else
            {
                r.Glyph = new GlyphView(1.18, TilePalette(host.Config.BuildPalette()), AnimKind.Fluxo, d.Enabled ? GState.Active : GState.Muted)
                {
                    IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(-8)
                };
                r.Tile.Child = r.Glyph;
            }
            g.Children.Add(r.Tile);

            var texts = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(14, 0, 10, 0) };
            var name = Ui.Text(d.Name, 14, "#F4F7FD", FontWeights.SemiBold);
            name.TextTrimming = TextTrimming.CharacterEllipsis;
            r.Sub = Ui.Text(d.Sub, 11.5, "#8992A8", FontWeights.Normal);
            r.Sub.TextTrimming = TextTrimming.CharacterEllipsis;
            r.Sub.Margin = new Thickness(0, 1, 0, 0);
            texts.Children.Add(name); texts.Children.Add(r.Sub);
            Grid.SetColumn(texts, 1);
            g.Children.Add(texts);

            r.Switch = new Toggle { VerticalAlignment = VerticalAlignment.Center };
            r.Switch.SetOn(d.Enabled, false);
            string id = d.Id;
            r.Switch.Toggled += on => host.Audio.Set(new[] { id }, on);
            Grid.SetColumn(r.Switch, 2);
            g.Children.Add(r.Switch);

            r.Root = new Border
            {
                Child = g, Padding = new Thickness(10, 10, 12, 10), CornerRadius = new CornerRadius(18), Margin = new Thickness(0, 0, 0, 8),
                Background = new SolidColorBrush(Color.FromArgb(0x0C, 0xFF, 0xFF, 0xFF)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(0x14, 0xFF, 0xFF, 0xFF)), BorderThickness = new Thickness(1)
            };
            var bg = (SolidColorBrush)r.Root.Background;
            r.Root.MouseEnter += delegate { Ui.AnimateColor(bg, Color.FromArgb(0x16, 0xFF, 0xFF, 0xFF), 160); };
            r.Root.MouseLeave += delegate { Ui.AnimateColor(bg, Color.FromArgb(0x0C, 0xFF, 0xFF, 0xFF), 240); };
            // Clicking anywhere on the row flips it too.
            r.Root.MouseLeftButtonUp += (s, e) =>
            {
                if (e.Handled) return;
                host.Audio.Set(new[] { id }, !r.Switch.IsOn);
            };
            return r;
        }

        // ================================================================== show / hide

        public void ShowFor(WidgetWindow w)
        {
            anchor = w;
            closing = false;
            IsOpen = true;
            rowKey = "";
            Sync(false);
            Opacity = 0;
            if (hwnd == IntPtr.Zero) new WindowInteropHelper(this).EnsureHandle(); // raises SourceInitialized now
            if (!IsVisible) Show();
            UpdateLayout();
            bool below = Place(w);
            Activate();

            // Open: fade + slight rise from the widget's side + spring scale. No pointer, no glue.
            surface.RenderTransformOrigin = new Point(0.5, below ? 0 : 1);
            Ui.Animate(this, OpacityProperty, 0, 1, 220, Ui.CubicOut, 0);
            Ui.Animate(scale, ScaleTransform.ScaleXProperty, 0.94, 1, 620, SpringEase.Create(0.72, 1.5), 0);
            Ui.Animate(scale, ScaleTransform.ScaleYProperty, 0.94, 1, 620, SpringEase.Create(0.72, 1.5), 0);
            Ui.Animate(shift, TranslateTransform.YProperty, below ? -12 : 12, 0, 620, SpringEase.Create(0.8, 1.3), 0);
            // Rows cascade in.
            int i = 0;
            foreach (UIElement c in rows.Children)
            {
                var tt = new TranslateTransform();
                c.RenderTransform = tt;
                Ui.Animate(c, OpacityProperty, 0, 1, 280, Ui.CubicOut, 60 + 45 * i);
                Ui.Animate(tt, TranslateTransform.YProperty, 8, 0, 520, SpringEase.Create(0.8, 1.4), 60 + 45 * i);
                i++;
            }
        }

        public void Hide_()
        {
            if (!IsOpen || closing) return;
            closing = true;
            IsOpen = false;
            var a = new DoubleAnimation(0, TimeSpan.FromMilliseconds(160)) { EasingFunction = Ui.QuadIn };
            a.Completed += delegate { if (closing) { Hide(); closing = false; } };
            BeginAnimation(OpacityProperty, a);
            Ui.Animate(scale, ScaleTransform.ScaleXProperty, 0.97, 180, Ui.QuadIn);
            Ui.Animate(scale, ScaleTransform.ScaleYProperty, 0.97, 180, Ui.QuadIn);
        }

        public bool IsAnchoredTo(WidgetWindow w) { return IsOpen && anchor == w; }

        /// <summary>Above the widget if it fits, else below, else beside it; clamped to the work area. Returns true if below.</summary>
        bool Place(WidgetWindow w)
        {
            var wr = w.VisibleRect();
            Native.RECT me;
            Native.GetWindowRect(hwnd, out me);
            int pw = me.Right - me.Left, ph = me.Bottom - me.Top;
            double px = pw / Math.Max(1, ActualWidth);
            int m = (int)(Margin_ * px), gap = (int)(Gap * px);
            var mi = new Native.MONITORINFO { cbSize = Marshal.SizeOf(typeof(Native.MONITORINFO)) };
            Native.GetMonitorInfo(Native.MonitorFromRect(ref wr, Native.MONITOR_DEFAULTTONEAREST), ref mi);
            var wa = mi.rcWork;
            int vw = pw - 2 * m, vh = ph - 2 * m; // visible panel size
            int cx = (wr.Left + wr.Right) / 2;
            int x, y;
            bool below = false;
            if (wr.Top - gap - vh >= wa.Top) { y = wr.Top - gap - vh; x = cx - vw / 2; }
            else if (wr.Bottom + gap + vh <= wa.Bottom) { y = wr.Bottom + gap; x = cx - vw / 2; below = true; }
            else if (wr.Left - gap - vw >= wa.Left) { x = wr.Left - gap - vw; y = (wr.Top + wr.Bottom) / 2 - vh / 2; }
            else { x = wr.Right + gap; y = (wr.Top + wr.Bottom) / 2 - vh / 2; }
            x = Math.Max(wa.Left + 8, Math.Min(wa.Right - vw - 8, x));
            y = Math.Max(wa.Top + 8, Math.Min(wa.Bottom - vh - 8, y));
            Native.SetWindowPos(hwnd, IntPtr.Zero, x - m, y - m, 0, 0, Native.SWP_NOSIZE | Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
            return below;
        }
    }
}
