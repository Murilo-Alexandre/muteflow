using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace MuteFlow
{
    /// <summary>Personalização: estilo, animação (com prévia ao vivo), tamanho, brilho, cores, widgets e painel.</summary>
    public sealed class SettingsWindow : Window
    {
        readonly AppHost host;
        Config C { get { return host.Config; } }

        GlyphView preview;
        Capsule previewTag;
        readonly DispatcherTimer loop = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1900) };
        int loopStep;
        readonly List<Action> refreshers = new List<Action>();
        readonly List<GlyphView> animCards = new List<GlyphView>();
        StackPanel widgetList, deviceList;
        string deviceKey = "";

        static readonly string[] Swatches = { "#2BD6FF", "#3B82FF", "#B45CFF", "#FF4F86", "#FF5C6C", "#FFB547", "#F2CB7A", "#47E3A0", "#F5F8FF" };

        public SettingsWindow(AppHost host)
        {
            this.host = host;
            Title = "MuteFlow — Personalizar";
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            Width = 960; Height = 760;
            WindowStartupLocation = WindowStartupLocation.CenterScreen;
            UseLayoutRounding = true;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Ideal);
            FontFamily = Theme.Font;

            var root = new Grid();
            root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            root.RowDefinitions.Add(new RowDefinition());
            root.Children.Add(TitleBar());
            var body = new Grid { Margin = new Thickness(0, 18, 0, 0) };
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(300) });
            body.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(24) });
            body.ColumnDefinitions.Add(new ColumnDefinition());
            body.Children.Add(PreviewColumn());
            var sv = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = Sections(), Padding = new Thickness(0, 0, 10, 0) };
            Grid.SetColumn(sv, 2);
            body.Children.Add(sv);
            Grid.SetRow(body, 1);
            root.Children.Add(body);

            Border surfaceBody;
            var surface = Ui.GlassSurface(root, 28, new Thickness(26, 20, 18, 22), out surfaceBody);
            surface.Margin = new Thickness(36);
            Content = surface;

            SourceInitialized += delegate { HwndSource.FromHwnd(new WindowInteropHelper(this).Handle).CompositionTarget.RenderMode = RenderMode.Default; };
            loop.Tick += delegate { LoopStep(); };
            Loaded += delegate
            {
                loop.Start();
                Opacity = 0;
                Ui.Animate(this, OpacityProperty, 0, 1, 240, Ui.CubicOut, 0);
            };
            Closed += delegate { loop.Stop(); };
            KeyDown += (s, e) => { if (e.Key == Key.Escape && !(Keyboard.FocusedElement is TextBox)) Close(); };
        }

        // ------------------------------------------------------------------ chrome

        UIElement TitleBar()
        {
            var g = new Grid { Background = Brushes.Transparent };
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var sp = new StackPanel();
            var t = Ui.Text("Personalizar", 24, "#F7F9FF", FontWeights.SemiBold);
            t.FontFamily = Theme.DisplayFont;
            sp.Children.Add(t);
            sp.Children.Add(Ui.Text("Aparência, animação e widgets do MuteFlow · as mudanças valem na hora", 12.5, "#8E97AD", FontWeights.Normal));
            g.Children.Add(sp);
            var x = Icons.Make(Icons.Close, Theme.Brush("#DDE3F0"), 16, 1.6);
            x.HorizontalAlignment = HorizontalAlignment.Center; x.VerticalAlignment = VerticalAlignment.Center;
            var close = Ui.Button(x, Theme.Brush("#14FFFFFF"), Theme.Brush("#24FFFFFF"), Close, new CornerRadius(18));
            close.Width = 36; close.Height = 36; close.VerticalAlignment = VerticalAlignment.Top;
            Grid.SetColumn(close, 1);
            g.Children.Add(close);
            g.MouseLeftButtonDown += (s, e) => { if (e.ButtonState == MouseButtonState.Pressed) try { DragMove(); } catch { } };
            return g;
        }

        // ------------------------------------------------------------------ live preview

        UIElement PreviewColumn()
        {
            var col = new StackPanel();
            var stageBg = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
            stageBg.GradientStops.Add(new GradientStop(StylePreset.Hex("#1A1F45"), 0));
            stageBg.GradientStops.Add(new GradientStop(StylePreset.Hex("#2A1A4A"), 0.6));
            stageBg.GradientStops.Add(new GradientStop(StylePreset.Hex("#120F2A"), 1));
            var stage = new Border
            {
                Height = 300, CornerRadius = new CornerRadius(22), Background = stageBg,
                BorderBrush = Theme.Brush("#1FFFFFFF"), BorderThickness = new Thickness(1), ClipToBounds = true
            };
            var inner = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
            preview = new GlyphView(C.Size, C.BuildPalette(), C.AnimKind, GState.Active) { HorizontalAlignment = HorizontalAlignment.Center, IsHitTestVisible = false, Speed = C.Speed };
            previewTag = new Capsule { Label = "Alto-falantes", IsHitTestVisible = false };
            inner.Children.Add(preview);
            inner.Children.Add(previewTag);
            stage.Child = inner;
            col.Children.Add(stage);

            var caption = Ui.Text("Prévia ao vivo · clique para ver cada transição", 11.5, "#7F889E", FontWeights.Normal);
            caption.Margin = new Thickness(4, 10, 0, 8);
            col.Children.Add(caption);

            var seg = new UniformGrid { Columns = 3 };
            seg.Children.Add(SegButton("Ativo", GState.Active));
            seg.Children.Add(SegButton("Misto", GState.Mixed));
            seg.Children.Add(SegButton("Desativado", GState.Muted));
            col.Children.Add(seg);

            var autoRow = Row("Repetir animações", null, MakeToggle(true, on => { if (on) loop.Start(); else loop.Stop(); }));
            autoRow.Margin = new Thickness(0, 14, 0, 0);
            col.Children.Add(autoRow);
            refreshers.Add(SyncPreviewLook);
            SyncPreviewLook();
            return col;
        }

        UIElement SegButton(string label, GState s)
        {
            var t = Ui.Text(label, 12.5, "#E8ECF5", FontWeights.SemiBold);
            t.HorizontalAlignment = HorizontalAlignment.Center; t.VerticalAlignment = VerticalAlignment.Center;
            var b = Ui.Button(t, Theme.Brush("#12FFFFFF"), Theme.Brush("#22FFFFFF"), () => { loop.Stop(); loop.Start(); ShowPreview(s); }, new CornerRadius(12));
            b.Height = 36; b.Margin = new Thickness(3, 0, 3, 0);
            return b;
        }

        void ShowPreview(GState s)
        {
            preview.GoTo(s, true);
            previewTag.SetStateColor(TagColor(s), true);
        }

        Color TagColor(GState s)
        {
            var pal = C.BuildPalette();
            return s == GState.Active ? GlyphPainter.Lerp(pal.Active, StylePreset.Hex("#3B82FF"), 0.45) : pal.StateColor(s);
        }

        void LoopStep()
        {
            GState[] seq = { GState.Muted, GState.Active, GState.Mixed, GState.Active };
            var s = seq[loopStep++ % seq.Length];
            ShowPreview(s);
            for (int i = 0; i < animCards.Count; i++)
                animCards[i].GoTo(s == GState.Mixed ? GState.Active : s, true);
        }

        void SyncPreviewLook()
        {
            var pal = C.BuildPalette();
            preview.SetUnit(C.Size);
            preview.SetPalette(pal);
            preview.SetAnim(C.AnimKind);
            preview.Speed = C.Speed;
            double k = Math.Max(0.8, Math.Min(1.25, C.Size / 2.7));
            previewTag.SetScale(k);
            previewTag.SetLook(pal.Glow, C.Style == "minimal" ? 0.85 : 0);
            previewTag.SetStateColor(TagColor(preview.State), false);
            foreach (var a in animCards) { a.SetPalette(CardPalette(pal)); a.Speed = C.Speed; }
        }

        static Palette CardPalette(Palette p)
        {
            return new Palette { Speaker = p.Speaker, Active = p.Active, Mixed = p.Mixed, Muted = p.Muted, Stroke = p.Stroke * 1.1, Glow = p.Glow * 0.8, SpeakerGlow = p.SpeakerGlow * 0.6 };
        }

        // ------------------------------------------------------------------ sections

        UIElement Sections()
        {
            var sp = new StackPanel();

            sp.Children.Add(Heading("Estilo", "Define a paleta, a espessura e o brilho do ícone."));
            var styles = new UniformGrid { Columns = 4 };
            foreach (var p in StylePreset.All) styles.Children.Add(StyleCard(p));
            sp.Children.Add(styles);

            sp.Children.Add(Heading("Animação", "Como o ícone se transforma ao desativar e ativar."));
            var anims = new UniformGrid { Columns = 4 };
            foreach (var a in AnimInfo.All) anims.Children.Add(AnimCard(a));
            sp.Children.Add(anims);
            sp.Children.Add(SliderRow("Velocidade", 0.5, 1.8, C.Speed, v => C.Speed = v, v => v < 0.85 ? "Calma" : v > 1.25 ? "Rápida" : "Natural"));

            sp.Children.Add(Heading("Tamanho e brilho", null));
            sp.Children.Add(SliderRow("Tamanho", 1.9, 3.8, C.Size, v => C.Size = v, v => Math.Round(v / 2.7 * 100) + "%"));
            sp.Children.Add(SliderRow("Intensidade do brilho", 0, 2, C.Glow, v => C.Glow = v, v => v < 0.05 ? "Sem brilho" : Math.Round(v * 100) + "%"));

            sp.Children.Add(Heading("Cores", "Escolha uma cor por estado, ou deixe a do estilo."));
            sp.Children.Add(ColorRow("Alto-falante", () => C.SpeakerColor, v => C.SpeakerColor = v, p => p.Speaker));
            sp.Children.Add(ColorRow("Ativo (ondas)", () => C.ActiveColor, v => C.ActiveColor = v, p => p.Active));
            sp.Children.Add(ColorRow("Misto", () => C.MixedColor, v => C.MixedColor = v, p => p.Mixed));
            sp.Children.Add(ColorRow("Desativado (X)", () => C.MutedColor, v => C.MutedColor = v, p => p.Muted));

            sp.Children.Add(Heading("Widgets", "Cada widget controla um dispositivo ou um grupo. O nome é só seu: não muda nada no Windows."));
            widgetList = new StackPanel();
            sp.Children.Add(widgetList);
            var addLbl = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            addLbl.Children.Add(Icons.Make(Icons.Plus, Theme.Brush("#9FD8FF"), 14, 1.7));
            var addT = Ui.Text("Adicionar widget", 13, "#E8F2FF", FontWeights.SemiBold);
            addT.Margin = new Thickness(8, 0, 0, 1);
            addLbl.Children.Add(addT);
            var add = Ui.Button(addLbl, Theme.Brush("#1A3B7BFF"), Theme.Brush("#553B8BFF"), AddWidget, new CornerRadius(14));
            add.Height = 42;
            sp.Children.Add(add);
            BuildWidgetList();

            sp.Children.Add(Heading("Painel de dispositivos", "Quais saídas aparecem no painel (e em “Ativar/Desativar todos”)."));
            deviceList = new StackPanel();
            sp.Children.Add(deviceList);
            BuildDeviceList();

            sp.Children.Add(Heading("Geral", null));
            bool auto = false;
            try { auto = AutoStart.IsEnabled(); } catch { }
            sp.Children.Add(Row("Iniciar com o Windows", "Abre os widgets ao entrar na sua conta", MakeToggle(auto, on =>
            {
                try { AutoStart.Set(on); } catch (Exception ex) { Log.Error("AutoStart", ex); }
            })));
            var foot = Ui.Text("MuteFlow · ativa/desativa saídas de áudio como “Permitir / Não permitir” do Windows", 11, "#5F677B", FontWeights.Normal);
            foot.Margin = new Thickness(2, 18, 0, 6);
            sp.Children.Add(foot);
            return sp;
        }

        static UIElement Heading(string title, string sub)
        {
            var sp = new StackPanel { Margin = new Thickness(2, 22, 0, 10) };
            sp.Children.Add(Ui.Text(title, 15, "#F4F7FD", FontWeights.SemiBold));
            if (sub != null)
            {
                var s = Ui.Text(sub, 12, "#8790A6", FontWeights.Normal);
                s.TextWrapping = TextWrapping.Wrap;
                s.Margin = new Thickness(0, 2, 0, 0);
                sp.Children.Add(s);
            }
            return sp;
        }

        static Border Card(UIElement child)
        {
            return new Border
            {
                Child = child, CornerRadius = new CornerRadius(16), Padding = new Thickness(12, 12, 12, 12), Margin = new Thickness(0, 0, 8, 8),
                Background = new SolidColorBrush(Color.FromArgb(0x0E, 0xFF, 0xFF, 0xFF)),
                BorderBrush = new SolidColorBrush(Color.FromArgb(0x1A, 0xFF, 0xFF, 0xFF)), BorderThickness = new Thickness(1.2), Cursor = Cursors.Hand
            };
        }

        static void MarkCard(Border b, bool selected, bool animate)
        {
            Ui.AnimateColor((SolidColorBrush)b.BorderBrush, selected ? Color.FromArgb(0xD0, 0x4D, 0x9B, 0xFF) : Color.FromArgb(0x1A, 0xFF, 0xFF, 0xFF), animate ? 260 : 0);
            Ui.AnimateColor((SolidColorBrush)b.Background, selected ? Color.FromArgb(0x24, 0x3B, 0x7B, 0xFF) : Color.FromArgb(0x0E, 0xFF, 0xFF, 0xFF), animate ? 260 : 0);
        }

        UIElement StyleCard(StylePreset p)
        {
            var sp = new StackPanel();
            var pal = new Palette { Speaker = p.Speaker, Active = p.Active, Mixed = p.Mixed, Muted = p.Muted, Stroke = p.Stroke * 1.1, Glow = p.Glow * 0.8, SpeakerGlow = p.SpeakerGlow * 0.6 };
            var g = new GlyphView(1.75, pal, AnimKind.Fluxo, GState.Active) { IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Center };
            sp.Children.Add(g);
            sp.Children.Add(Ui.Text(p.Label, 13, "#F2F5FB", FontWeights.SemiBold));
            var h = Ui.Text(p.Hint, 11, "#8790A6", FontWeights.Normal);
            h.TextTrimming = TextTrimming.CharacterEllipsis;
            sp.Children.Add(h);
            var card = Card(sp);
            MarkCard(card, C.Style == p.Key, false);
            card.MouseLeftButtonUp += delegate
            {
                C.Style = p.Key;
                C.SpeakerColor = C.ActiveColor = C.MixedColor = C.MutedColor = null;
                Changed();
            };
            refreshers.Add(() => MarkCard(card, C.Style == p.Key, true));
            return card;
        }

        UIElement AnimCard(AnimInfo a)
        {
            var sp = new StackPanel();
            var g = new GlyphView(1.75, CardPalette(C.BuildPalette()), a.Kind, GState.Active) { IsHitTestVisible = false, HorizontalAlignment = HorizontalAlignment.Center, Speed = C.Speed };
            animCards.Add(g);
            sp.Children.Add(g);
            sp.Children.Add(Ui.Text(a.Label, 13, "#F2F5FB", FontWeights.SemiBold));
            var h = Ui.Text(a.Hint, 11, "#8790A6", FontWeights.Normal);
            h.TextTrimming = TextTrimming.CharacterEllipsis;
            sp.Children.Add(h);
            var card = Card(sp);
            MarkCard(card, C.Anim == a.Key, false);
            card.MouseLeftButtonUp += delegate
            {
                C.Anim = a.Key;
                Changed();
                loop.Stop(); loop.Start();
                preview.GoTo(GState.Active, false);
                ShowPreview(GState.Muted);
            };
            refreshers.Add(() => MarkCard(card, C.Anim == a.Key, true));
            return card;
        }

        UIElement SliderRow(string label, double min, double max, double value, Action<double> set, Func<double, string> fmt)
        {
            var g = new Grid { Margin = new Thickness(2, 4, 8, 4) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(170) });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(84) });
            var l = Ui.Text(label, 13, "#DCE2EE", FontWeights.Normal);
            l.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(l);
            var s = new Slider { Minimum = min, Maximum = max, Value = value, VerticalAlignment = VerticalAlignment.Center };
            Grid.SetColumn(s, 1);
            g.Children.Add(s);
            var v = Ui.Text(fmt(value), 12, "#8FA0C0", FontWeights.SemiBold);
            v.HorizontalAlignment = HorizontalAlignment.Right; v.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(v, 2);
            g.Children.Add(v);
            s.ValueChanged += (o, e) => { set(e.NewValue); v.Text = fmt(e.NewValue); Changed(); };
            return g;
        }

        UIElement ColorRow(string label, Func<string> get, Action<string> set, Func<Palette, Color> styleDefault)
        {
            var g = new Grid { Margin = new Thickness(2, 3, 8, 3) };
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            var l = Ui.Text(label, 13, "#DCE2EE", FontWeights.Normal);
            l.VerticalAlignment = VerticalAlignment.Center;
            g.Children.Add(l);
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            var rings = new List<KeyValuePair<string, Border>>();

            var auto = new Border
            {
                Height = 26, Padding = new Thickness(10, 0, 10, 0), CornerRadius = new CornerRadius(13), Margin = new Thickness(0, 0, 8, 0),
                BorderThickness = new Thickness(1.5), Cursor = Cursors.Hand, Background = Theme.Brush("#12FFFFFF")
            };
            var autoSp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            var dot = new System.Windows.Shapes.Ellipse { Width = 10, Height = 10, Margin = new Thickness(0, 0, 6, 0) };
            autoSp.Children.Add(dot);
            autoSp.Children.Add(Ui.Text("Estilo", 11.5, "#C9D1E0", FontWeights.SemiBold));
            auto.Child = autoSp;
            auto.MouseLeftButtonUp += delegate { set(null); Changed(); };
            row.Children.Add(auto);
            rings.Add(new KeyValuePair<string, Border>(null, auto));

            foreach (var hex in Swatches)
            {
                string h = hex;
                var ring = new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(13), BorderThickness = new Thickness(1.5), Margin = new Thickness(0, 0, 6, 0), Cursor = Cursors.Hand };
                ring.Child = new System.Windows.Shapes.Ellipse { Width = 16, Height = 16, Fill = Theme.Brush(h) };
                ring.MouseLeftButtonUp += delegate { set(h); Changed(); };
                row.Children.Add(ring);
                rings.Add(new KeyValuePair<string, Border>(h, ring));
            }
            Grid.SetColumn(row, 1);
            g.Children.Add(row);

            Action refresh = () =>
            {
                string cur = get();
                var p = StylePreset.Get(C.Style);
                var stylePal = new Palette { Speaker = p.Speaker, Active = p.Active, Mixed = p.Mixed, Muted = p.Muted };
                dot.Fill = new SolidColorBrush(styleDefault(stylePal));
                foreach (var kv in rings)
                {
                    bool sel = string.Equals(kv.Key, cur, StringComparison.OrdinalIgnoreCase) || (kv.Key == null && cur == null);
                    kv.Value.BorderBrush = sel ? Theme.Brush("#F2F6FF") : Theme.Brush("#00FFFFFF");
                }
            };
            refreshers.Add(refresh);
            refresh();
            return g;
        }

        static Grid Row(string label, string sub, UIElement control)
        {
            var g = new Grid { Margin = new Thickness(2, 6, 8, 6) };
            g.ColumnDefinitions.Add(new ColumnDefinition());
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            sp.Children.Add(Ui.Text(label, 13, "#DCE2EE", FontWeights.Normal));
            if (sub != null) sp.Children.Add(Ui.Text(sub, 11.5, "#7F889E", FontWeights.Normal));
            g.Children.Add(sp);
            Grid.SetColumn(control, 1);
            g.Children.Add(control);
            return g;
        }

        static Toggle MakeToggle(bool on, Action<bool> changed)
        {
            var t = new Toggle { VerticalAlignment = VerticalAlignment.Center };
            t.SetOn(on, false);
            t.Toggled += changed;
            return t;
        }

        // ------------------------------------------------------------------ widgets & devices

        void BuildWidgetList()
        {
            widgetList.Children.Clear();
            var devices = host.Audio.Devices();
            foreach (var w in C.Widgets.ToList()) widgetList.Children.Add(WidgetEditor(w, devices));
        }

        UIElement WidgetEditor(WidgetConfig w, List<DeviceView> devices)
        {
            var sp = new StackPanel();
            var top = new Grid();
            top.ColumnDefinitions.Add(new ColumnDefinition());
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var name = new TextBox { Text = w.Name ?? "", Height = 36, ToolTip = "Nome exibido na cápsula" };
            name.TextChanged += delegate { w.Name = name.Text.Trim().Length == 0 ? null : name.Text.Trim(); host.WidgetChanged(w); };
            top.Children.Add(name);
            if (C.Widgets.Count > 1)
            {
                var trash = Icons.Make(Icons.Trash, Theme.Brush("#FF8A93"), 16, 1.5);
                trash.HorizontalAlignment = HorizontalAlignment.Center; trash.VerticalAlignment = VerticalAlignment.Center;
                var del = Ui.Button(trash, Theme.Brush("#14FF5C6C"), Theme.Brush("#33FF5C6C"), () => { host.RemoveWidget(w); BuildWidgetList(); }, new CornerRadius(12));
                del.Width = 36; del.Height = 36; del.Margin = new Thickness(8, 0, 0, 0); del.ToolTip = "Remover widget";
                Grid.SetColumn(del, 1);
                top.Children.Add(del);
            }
            sp.Children.Add(top);
            var hint = Ui.Text("Dispositivos controlados por este widget:", 11.5, "#7F889E", FontWeights.Normal);
            hint.Margin = new Thickness(2, 10, 0, 4);
            sp.Children.Add(hint);
            foreach (var d in devices)
            {
                string id = d.Id;
                bool on = w.Devices.Contains(id, StringComparer.OrdinalIgnoreCase);
                var t = MakeToggle(on, v =>
                {
                    w.Devices.RemoveAll(x => string.Equals(x, id, StringComparison.OrdinalIgnoreCase));
                    if (v) w.Devices.Add(id);
                    host.WidgetChanged(w);
                });
                t.Width = 40; t.Height = 24;
                sp.Children.Add(Row(d.Name, d.Sub + (d.Unplugged ? " · desconectado" : ""), t));
            }
            var missing = w.Devices.Where(id => devices.All(d => !string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase))).Count();
            if (missing > 0)
            {
                var m = Ui.Text(missing + " dispositivo(s) deste widget não estão presentes agora.", 11.5, "#FFB547", FontWeights.Normal);
                m.Margin = new Thickness(2, 4, 0, 0);
                sp.Children.Add(m);
            }
            var card = new Border
            {
                Child = sp, CornerRadius = new CornerRadius(18), Padding = new Thickness(14), Margin = new Thickness(0, 0, 0, 10),
                Background = Theme.Brush("#0CFFFFFF"), BorderBrush = Theme.Brush("#1AFFFFFF"), BorderThickness = new Thickness(1)
            };
            return card;
        }

        void AddWidget()
        {
            var w = new WidgetConfig { Id = AppHost.NewId() };
            var first = host.Audio.Devices().FirstOrDefault(d => C.Widgets.All(x => !x.Devices.Contains(d.Id, StringComparer.OrdinalIgnoreCase)))
                        ?? host.Audio.Devices().FirstOrDefault();
            if (first != null) w.Devices.Add(first.Id);
            host.AddWidget(w);
            BuildWidgetList();
        }

        void BuildDeviceList()
        {
            deviceList.Children.Clear();
            var devices = host.Audio.Devices();
            deviceKey = string.Join("|", devices.Select(d => d.Id));
            foreach (var d in devices)
            {
                string id = d.Id;
                bool shown = !C.HiddenDevices.Contains(id, StringComparer.OrdinalIgnoreCase);
                var t = MakeToggle(shown, v =>
                {
                    C.HiddenDevices.RemoveAll(x => string.Equals(x, id, StringComparison.OrdinalIgnoreCase));
                    if (!v) C.HiddenDevices.Add(id);
                    Changed();
                });
                deviceList.Children.Add(Row(d.Name, d.Sub + (d.Unplugged ? " · desconectado" : ""), t));
            }
        }

        public void OnDevicesChanged()
        {
            var key = string.Join("|", host.Audio.Devices().Select(d => d.Id));
            if (key == deviceKey) return;
            BuildDeviceList();
            BuildWidgetList();
        }

        void Changed()
        {
            host.ApplyLook();
            foreach (var r in refreshers) r();
        }
    }
}
