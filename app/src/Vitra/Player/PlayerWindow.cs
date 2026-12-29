using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shell;
using System.Windows.Threading;
using MuteFlow;

namespace Vitra.Music
{
    /// <summary>
    /// The island's fourth level: what is playing in each app and, for whoever connects it, Spotify's queue, playlists,
    /// search, likes and devices. The island's own player needs none of this.
    /// </summary>
    public sealed class PlayerWindow : Window
    {
        const string Ink = "#F4F7FD", Soft = "#A3ACC2", Faint = "#7D869C";
        const string PlayPath = "M5,3 L13,8 L5,13 Z", PausePath = "M5.2,3.5 L5.2,12.5 M10.8,3.5 L10.8,12.5", NextPath = "M4,3.5 L10.5,8 L4,12.5 Z M12.2,3.5 L12.2,12.5",
            BackPath = "M12,3.5 L5.5,8 L12,12.5 Z M3.8,3.5 L3.8,12.5", HeartPath = "M8,13 C1.5,8.6 2,4 5,3.6 C6.6,3.4 7.6,4.4 8,5.4 C8.4,4.4 9.4,3.4 11,3.6 C14,4 14.5,8.6 8,13 Z",
            PinPath = "M5.5,2.8 L10.5,2.8 L10,7 L12,9.2 L4,9.2 L6,7 Z M8,9.2 L8,13.4", QueuePath = "M2.5,4 L10,4 M2.5,8 L8,8 M2.5,12 L8,12 M12,8.5 L12,13.5 M9.5,11 L14.5,11";
        readonly AppHost host;
        readonly Spotify spotify;
        readonly StackPanel now = new StackPanel(), list = new StackPanel();
        readonly WrapPanel tabs = new WrapPanel { Margin = new Thickness(0, 12, 0, 8) };
        readonly TextBlock note = Ui.Text("", 12, "#FFD9A8", FontWeights.Normal);
        readonly DispatcherTimer beat = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        readonly Border tint = new Border();
        string tab = "now", nowKey = "", query = "", place = "spotify";
        List<Playing> playing = new List<Playing>();
        readonly List<Tuple<string, Border, TextBlock>> bars = new List<Tuple<string, Border, TextBlock>>();
        int turn;               // of the list: a late answer for another tab is dropped
        bool reading, pinned, closing;

        public PlayerWindow(AppHost host, Spotify spotify = null)
        {
            this.host = host; this.spotify = spotify ?? Spotify.Shared;
            Title = "Vitra · Player"; Width = 430; Height = 600; MinWidth = 360; MinHeight = 380;
            WindowStyle = WindowStyle.None; ResizeMode = ResizeMode.CanResize; ShowInTaskbar = false; Topmost = true;
            Background = Brushes.Transparent; FontFamily = Theme.Font; UseLayoutRounding = true;
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = SystemParameters.WorkArea.Left + (SystemParameters.WorkArea.Width - Width) / 2; Top = SystemParameters.WorkArea.Top + 54;
            WindowChrome.SetWindowChrome(this, new WindowChrome { CaptionHeight = 0, GlassFrameThickness = new Thickness(-1), ResizeBorderThickness = new Thickness(6), CornerRadius = new CornerRadius(0), UseAeroCaptionButtons = false });
            Icon = CentralWindow.LogoImage(64); Identity.Window(this);
            pinned = Store.App("player.pinned") != "0";
            SourceInitialized += delegate { Backdrop(); };
            KeyDown += (s, e) => { if (e.Key == Key.Escape) Close(); };
            Deactivated += delegate { if (!pinned && !closing && !busy) Close(); };
            Closing += delegate { closing = true; beat.Stop(); this.spotify.CancelSignIn(); };
            beat.Tick += delegate { Beat(); };
            Loaded += delegate { beat.Start(); Beat(); Ui.Animate((UIElement)Content, OpacityProperty, 0, 1, 180, Ui.CubicOut, 0); };
            Build();
        }

        bool busy;              // the browser is open for the sign-in: the focus is there on purpose

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int n);
        void Backdrop()
        {
            var src = HwndSource.FromHwnd(new WindowInteropHelper(this).Handle);
            src.CompositionTarget.BackgroundColor = Colors.Transparent;
            int dark = 1, round = 2, acrylic = 3;
            DwmSetWindowAttribute(src.Handle, 20, ref dark, 4); DwmSetWindowAttribute(src.Handle, 33, ref round, 4);
            bool see = DwmSetWindowAttribute(src.Handle, 38, ref acrylic, 4) == 0 && WindowsSetting.All[0].Get();
            tint.Background = new LinearGradientBrush(Color.FromArgb(see ? (byte)0x9C : (byte)0xFF, 0x17, 0x1C, 0x30), Color.FromArgb(see ? (byte)0xA8 : (byte)0xFF, 0x11, 0x13, 0x21), 60);
        }

        // ------------------------------------------------------------------ pieces

        static Border Glyph(string path, Action click, string tip, double size = 34, bool on = false, bool strong = false)
        {
            var i = Icons.Make(Geometry.Parse(path), Theme.Brush(on ? "#7FB2FF" : "#E3E9F6"), 16, 1.4);
            if (on || strong) ((System.Windows.Shapes.Path)i).Fill = Theme.Brush(on ? "#7FB2FF" : "#E3E9F6");
            i.HorizontalAlignment = HorizontalAlignment.Center; i.VerticalAlignment = VerticalAlignment.Center;
            var b = Ui.Button(i, Theme.Brush(strong ? "#26FFFFFF" : "#01FFFFFF"), Brushes.Transparent, click, new CornerRadius(size / 2));
            b.Width = b.Height = size; b.ToolTip = tip; b.VerticalAlignment = VerticalAlignment.Center;
            System.Windows.Automation.AutomationProperties.SetName(b, tip);
            return b;
        }

        static Border Push(string label, Action click, bool strong = false)
        {
            var t = Ui.Text(label, 12.5, "#F0F4FC", FontWeights.SemiBold); t.HorizontalAlignment = HorizontalAlignment.Center;
            var b = Ui.Button(t, Theme.Brush(strong ? "#CC2F6BFF" : "#14FFFFFF"), Theme.Brush("#22FFFFFF"), click, new CornerRadius(10));
            b.Padding = new Thickness(13, 7, 13, 7); b.Margin = new Thickness(0, 0, 8, 6);
            return b;
        }

        static TextBlock Wrap(string text, string color = Soft, double size = 12.5)
        {
            var t = Ui.Text(text, size, color, FontWeights.Normal); t.TextWrapping = TextWrapping.Wrap; t.Margin = new Thickness(2, 0, 2, 9);
            return t;
        }

        static Border Art(BitmapSource local, string url, double size)
        {
            var b = new Border { Width = size, Height = size, CornerRadius = new CornerRadius(size / 6), Background = Theme.Brush("#18FFFFFF"), VerticalAlignment = VerticalAlignment.Center };
            BitmapSource pic = local;
            if (pic == null && url != null && url.StartsWith("https://"))
                try { var w = new BitmapImage(); w.BeginInit(); w.DecodePixelWidth = (int)size * 2; w.UriSource = new Uri(url); w.EndInit(); pic = w; } catch (Exception) { }
            if (pic != null) b.Background = new ImageBrush(pic) { Stretch = Stretch.UniformToFill };
            return b;
        }

        static Border Row(UIElement art, string title, string sub, Action click, params UIElement[] ends)
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            if (art != null) g.Children.Add(art);
            var sp = new StackPanel { Margin = new Thickness(art == null ? 4 : 11, 0, 8, 0), VerticalAlignment = VerticalAlignment.Center };
            var t = Ui.Text(title ?? "", 13, Ink, FontWeights.Normal); t.TextTrimming = TextTrimming.CharacterEllipsis; sp.Children.Add(t);
            if (!string.IsNullOrEmpty(sub)) { var s = Ui.Text(sub, 11.5, Soft, FontWeights.Normal); s.TextTrimming = TextTrimming.CharacterEllipsis; sp.Children.Add(s); }
            Grid.SetColumn(sp, 1); g.Children.Add(sp);
            var e = new StackPanel { Orientation = Orientation.Horizontal }; foreach (var x in ends) e.Children.Add(x);
            Grid.SetColumn(e, 2); g.Children.Add(e);
            var b = Ui.Button(g, Theme.Brush("#0AFFFFFF"), Brushes.Transparent, click, new CornerRadius(11));
            b.Padding = new Thickness(8, 6, 6, 6); b.Margin = new Thickness(0, 0, 6, 4); b.ToolTip = title;
            if (click == null) b.Cursor = Cursors.Arrow;
            return b;
        }

        void Build()
        {
            var root = new Grid(); root.Children.Add(tint);
            var d = new DockPanel { Margin = new Thickness(18, 12, 12, 12) };
            var top = new DockPanel { Background = Brushes.Transparent, Margin = new Thickness(0, 0, 0, 10) };
            top.MouseLeftButtonDown += delegate { try { DragMove(); } catch (InvalidOperationException) { } };
            var ends = new StackPanel { Orientation = Orientation.Horizontal };
            Border pin = null;
            Action repin = null;
            repin = () =>
            {
                if (pin != null) ends.Children.Remove(pin);
                pin = Glyph(PinPath, () => { pinned = !pinned; Store.SetApp("player.pinned", pinned ? "1" : "0"); repin(); }, pinned ? Lang.T("Kept open: click to let it close by itself", "Fica aberto: clique para fechar sozinho") : Lang.T("Keep it open", "Manter aberto"), 30, pinned);
                ends.Children.Insert(0, pin);
            };
            repin();
            var gear = Glyph("M0,0", () => Go("connect"), Lang.T("Spotify's connection", "Conexão com o Spotify"), 30);
            var teeth = Icons.Make(Icons.Gear, Theme.Brush("#E3E9F6"), 16, 1.2); teeth.HorizontalAlignment = HorizontalAlignment.Center; teeth.VerticalAlignment = VerticalAlignment.Center;
            ((Grid)gear.Child).Children.Add(teeth); ends.Children.Add(gear);
            ends.Children.Add(Glyph("M4,4 L12,12 M12,4 L4,12", Close, Lang.T("Close", "Fechar"), 30));
            DockPanel.SetDock(ends, Dock.Right); top.Children.Add(ends);
            var name = Ui.Text(Lang.T("Player", "Player"), 17, Ink, FontWeights.SemiBold); name.FontFamily = Theme.DisplayFont; name.VerticalAlignment = VerticalAlignment.Center; top.Children.Add(name);
            DockPanel.SetDock(top, Dock.Top); d.Children.Add(top);
            DockPanel.SetDock(tabs, Dock.Top); d.Children.Add(tabs);
            note.TextWrapping = TextWrapping.Wrap; note.Margin = new Thickness(2, 6, 6, 0); note.Visibility = Visibility.Collapsed;
            DockPanel.SetDock(note, Dock.Bottom); d.Children.Add(note);
            d.Children.Add(new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = list, Focusable = false });
            root.Children.Add(d); Content = root;
            Go(tab);
        }

        void Tabs()
        {
            tabs.Children.Clear();
            foreach (var x in new[] { "now", "queue", "playlists", "search", "recent", "devices" })
            {
                string id = x;
                bool on = id == tab || id == "playlists" && tab.StartsWith("playlist:");
                string label = id == "now" ? Lang.T("Now", "Agora") : id == "queue" ? Lang.T("Queue", "Fila") : id == "playlists" ? "Playlists" : id == "search" ? Lang.T("Search", "Buscar")
                    : id == "recent" ? Lang.T("Recent", "Recentes") : Lang.T("Devices", "Aparelhos");
                var b = Ui.Button(Ui.Text(label, 12, Ink, FontWeights.Normal), Theme.Brush(on ? "#504D8DFF" : "#10FFFFFF"), Theme.Brush(on ? "#808FBCFF" : "#18FFFFFF"), () => Go(id), new CornerRadius(13));
                b.Padding = new Thickness(10, 4, 10, 5); b.Margin = new Thickness(0, 0, 5, 5);
                tabs.Children.Add(b);
            }
        }

        void Say(string text) { note.Text = text ?? ""; note.Visibility = string.IsNullOrEmpty(text) ? Visibility.Collapsed : Visibility.Visible; }

        /// <summary>Does it and says what went wrong, if it did.</summary>
        async Task Try(Func<Task> what, string done = null)
        {
            Say(null);
            try { await what(); if (done != null) Say(done); }
            catch (SpotifyException ex) { Say(ex.Message); }
            catch (Exception ex) { Log.Error("Player", ex); Say(Lang.T("It didn't work.", "Não funcionou.")); }
        }

        public async void Go(string id)
        {
            tab = id; int mine = ++turn;
            Tabs(); Say(null); list.Children.Clear(); nowKey = "";
            if (id == "now") { list.Children.Add(now); Now(); return; }
            if (id == "connect") { Connect(); return; }
            if (id == "search") { SearchPage(); return; }
            if (!spotify.SignedIn)
            {
                list.Children.Add(Wrap(Lang.T("This part comes from Spotify. Connect your account to use it: the rest of the player works without it.", "Esta parte vem do Spotify. Conecte sua conta para usar: o resto do player funciona sem isso.")));
                list.Children.Add(Push(Lang.T("Connect Spotify", "Conectar o Spotify"), () => Go("connect"), true));
                return;
            }
            var wait = Wrap(Lang.T("Loading...", "Carregando...")); list.Children.Add(wait);
            var rows = new List<UIElement>();
            await Try(async () =>
            {
                if (id == "queue")
                {
                    var q = await spotify.Queue();
                    if (q.Item1 != null)
                    {
                        bool liked = false; try { liked = await spotify.Liked(q.Item1.Uri); } catch (SpotifyException) { }
                        rows.Add(Head(Lang.T("Playing", "Tocando"))); rows.Add(SongRow(q.Item1, null, liked));
                    }
                    rows.Add(Head(Lang.T("Next", "A seguir")));
                    foreach (var e in q.Item2) rows.Add(Row(Art(null, e.Picture, 38), e.Title, e.Sub, null));
                    if (q.Item2.Count == 0) rows.Add(Wrap(Lang.T("The queue is empty.", "A fila está vazia.")));
                    rows.Add(Wrap(Lang.T("Spotify lets other apps see the queue and add to it. To reorder or remove, use Spotify itself.", "O Spotify permite a outros apps ver a fila e adicionar músicas. Para reordenar ou remover, use o próprio Spotify."), Faint, 11.5));
                    rows.Add(Push(Lang.T("Open Spotify", "Abrir o Spotify"), () => Open("spotify:")));
                }
                else if (id == "playlists")
                    foreach (var p in await spotify.Playlists()) { var one = p; rows.Add(Row(Art(null, one.Picture, 42), one.Title, one.Sub, () => Go("playlist:" + one.Id), Glyph(PlayPath, () => Do(() => spotify.Play(null, one.Uri)), Lang.T("Play", "Tocar"), 32))); }
                else if (id.StartsWith("playlist:"))
                {
                    string pid = id.Substring(9); var songs = await spotify.Playlist(pid);
                    rows.Add(Push("‹ Playlists", () => Go("playlists")));
                    foreach (var e in songs.Item1) rows.Add(SongRow(e, "spotify:playlist:" + pid, null));
                    if (songs.Item2) More(rows, pid, 50);
                }
                else if (id == "recent") foreach (var e in await spotify.Recent()) rows.Add(SongRow(e, null, null));
                else foreach (var x in await spotify.Devices()) { var dev = x; rows.Add(Row(null, dev.Title, dev.Active ? Lang.T("In use", "Em uso") : dev.Sub, () => Do(async () => { await spotify.UseDevice(dev.Id); await Task.Delay(700); Go("devices"); }))); }
                if (rows.Count == 0) rows.Add(Wrap(id == "devices" ? Lang.T("No device: open Spotify on one.", "Nenhum aparelho: abra o Spotify em um.") : Lang.T("Nothing here.", "Nada por aqui.")));
            });
            if (mine != turn) return;
            list.Children.Remove(wait);
            foreach (var r in rows) list.Children.Add(r);
        }

        void More(List<UIElement> rows, string pid, int from)
        {
            Border more = null;
            more = Push(Lang.T("More", "Mais"), async () =>
            {
                int mine = turn; more.IsEnabled = false;
                await Try(async () =>
                {
                    var next = await spotify.Playlist(pid, from);
                    if (mine != turn) return;
                    list.Children.Remove(more);
                    foreach (var e in next.Item1) list.Children.Add(SongRow(e, "spotify:playlist:" + pid, null));
                    var tail = new List<UIElement>(); if (next.Item2) More(tail, pid, from + 50);
                    foreach (var r in tail) list.Children.Add(r);
                });
                more.IsEnabled = true;
            });
            rows.Add(more);
        }

        static UIElement Head(string text) { var t = Ui.Text(text, 12, Soft, FontWeights.SemiBold); t.Margin = new Thickness(3, 6, 0, 6); return t; }
        async void Do(Func<Task> what, string done = null) { await Try(what, done); }

        Border SongRow(Entry e, string context, bool? liked)
        {
            var ends = new StackPanel { Orientation = Orientation.Horizontal };
            Action<bool?> heart = null;
            heart = on =>
            {
                if (ends.Children.Count > 1) ends.Children.RemoveAt(0);
                ends.Children.Insert(0, Glyph(HeartPath, () => Do(async () =>
                {
                    // Not asked for every row beforehand: it would be a request for each.
                    bool was = on ?? await spotify.Liked(e.Uri);
                    await spotify.Like(e.Uri, !was); heart(!was);
                }), on == true ? Lang.T("Remove from liked", "Remover das curtidas") : Lang.T("Like", "Curtir"), 30, on == true));
            };
            ends.Children.Add(Glyph(QueuePath, () => Do(() => spotify.Enqueue(e.Uri), Lang.T("Added to the queue: ", "Adicionada à fila: ") + e.Title), Lang.T("Add to the queue", "Adicionar à fila"), 30));
            heart(liked);
            return Row(Art(null, e.Picture, 38), e.Title, e.Sub, () => Do(() => spotify.Play(e.Uri, context)), ends);
        }

        // ------------------------------------------------------------------ now

        async void Beat()
        {
            if (reading || closing) return;
            reading = true;
            try { playing = await Sessions.Read(); if (tab == "now" && !closing) Now(); }
            catch (Exception ex) { Log.Error("Media sessions", ex); }
            finally { reading = false; }
        }

        void Now()
        {
            string key = string.Join("|", playing.Select(p => p.Service + p.Title + p.Artist + p.On + p.CanNext + p.CanPrevious + (p.Picture != null) + (p.Length > 0)));
            if (key == nowKey && now.Children.Count > 0)
            {
                for (int i = 0; i < bars.Count && i < playing.Count; i++) Bar(i);
                return;
            }
            nowKey = key; now.Children.Clear(); bars.Clear();
            if (playing.Count == 0) { now.Children.Add(Wrap(Lang.T("Nothing playing. Play something in Spotify, YouTube or any player and it shows here.", "Nada tocando. Toque algo no Spotify, no YouTube ou em qualquer player, e aparece aqui."))); }
            foreach (var one in playing)
            {
                var p = one;
                var sp = new StackPanel();
                var g = new Grid(); g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); g.ColumnDefinitions.Add(new ColumnDefinition());
                g.Children.Add(Art(p.Picture, null, 74));
                var words = new StackPanel { Margin = new Thickness(13, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center }; Grid.SetColumn(words, 1);
                words.Children.Add(Ui.Text(p.Service == p.App ? p.App : p.Service + " · " + p.App, 11.5, "#8FBCFF", FontWeights.SemiBold));
                var t = Ui.Text(p.Title ?? "", 14.5, Ink, FontWeights.SemiBold); t.TextTrimming = TextTrimming.CharacterEllipsis; t.ToolTip = p.Title; words.Children.Add(t);
                var a = Ui.Text(p.Artist ?? "", 12.5, Soft, FontWeights.Normal); a.TextTrimming = TextTrimming.CharacterEllipsis; words.Children.Add(a);
                g.Children.Add(words); sp.Children.Add(g);
                var fill = new Border { Background = Theme.Brush("#8FBCFF"), CornerRadius = new CornerRadius(2), HorizontalAlignment = HorizontalAlignment.Left, Width = 0 };
                var track = new Grid { Height = 4, Margin = new Thickness(0, 6, 0, 6) }; track.Children.Add(new Border { Background = Theme.Brush("#24FFFFFF"), CornerRadius = new CornerRadius(2) }); track.Children.Add(fill);
                var time = Ui.Text("", 11, Faint, FontWeights.Normal); time.HorizontalAlignment = HorizontalAlignment.Right;
                var hit = new Border { Background = Brushes.Transparent, Child = track, Margin = new Thickness(0, 6, 0, 0), Cursor = p.CanSeek ? Cursors.Hand : Cursors.Arrow, Visibility = p.Length > 0 ? Visibility.Visible : Visibility.Collapsed };
                hit.MouseLeftButtonUp += (s, e) => { double x = e.GetPosition(hit).X / hit.ActualWidth; int i = playing.FindIndex(q => q.Session == p.Session); if (p.CanSeek && i >= 0) Do(async () => { await p.Session.TryChangePlaybackPositionAsync((long)(x * playing[i].Length * 1e7)).Wait_(); }); };
                sp.Children.Add(hit); sp.Children.Add(time);
                var c = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
                if (p.CanPrevious) c.Children.Add(Glyph(BackPath, () => Do(async () => { await p.Session.TrySkipPreviousAsync().Wait_(); }), Lang.T("Previous", "Anterior")));
                c.Children.Add(Glyph(p.On ? PausePath : PlayPath, () => Do(async () => { await p.Session.TryTogglePlayPauseAsync().Wait_(); }), p.On ? Lang.T("Pause", "Pausar") : Lang.T("Play", "Tocar"), 42, false, true));
                if (p.CanNext) c.Children.Add(Glyph(NextPath, () => Do(async () => { await p.Session.TrySkipNextAsync().Wait_(); }), Lang.T("Next", "Próxima")));
                foreach (UIElement x in c.Children) ((FrameworkElement)x).Margin = new Thickness(5, 0, 5, 0);
                sp.Children.Add(c);
                now.Children.Add(new Border { Child = sp, CornerRadius = new CornerRadius(15), Background = Theme.Brush(p.On ? "#1A7FB2FF" : "#0CFFFFFF"), BorderBrush = Theme.Brush(p.On ? "#407FB2FF" : "#14FFFFFF"), BorderThickness = new Thickness(1), Padding = new Thickness(13), Margin = new Thickness(0, 0, 6, 8) });
                bars.Add(Tuple.Create(p.Title, fill, time));
            }
            now.UpdateLayout();
            for (int i = 0; i < bars.Count; i++) Bar(i);
        }

        void Bar(int i)
        {
            var p = playing[i]; if (p.Length <= 0) return;
            bars[i].Item2.Width = Math.Max(0, Math.Min(1, p.Position / p.Length)) * ((FrameworkElement)bars[i].Item2.Parent).ActualWidth;
            Func<double, string> f = s => { var t = TimeSpan.FromSeconds(Math.Max(0, s)); return t.TotalHours >= 1 ? t.ToString(@"h\:mm\:ss") : t.ToString(@"m\:ss"); };
            bars[i].Item3.Text = f(p.Position) + " / " + f(p.Length);
        }

        // ------------------------------------------------------------------ search

        void SearchPage()
        {
            var where = new WrapPanel();
            var results = new StackPanel();
            var box = new TextBox { Height = 34, Text = query, Margin = new Thickness(0, 0, 6, 8), FontSize = 13.5, VerticalContentAlignment = VerticalAlignment.Center };
            System.Windows.Automation.AutomationProperties.SetName(box, Lang.T("Search", "Buscar"));
            Action marks = null;
            Action run = async () =>
            {
                query = box.Text.Trim(); if (query.Length == 0) return;
                if (place == "youtube") { Open("https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(query)); return; }
                if (place == "ytmusic") { Open("https://music.youtube.com/search?q=" + Uri.EscapeDataString(query)); return; }
                if (!spotify.SignedIn) { Open("spotify:search:" + Uri.EscapeDataString(query)); return; }
                int mine = ++turn; results.Children.Clear();
                await Try(async () =>
                {
                    var found = await spotify.Search(query); if (mine != turn) return;
                    foreach (var e in found) results.Children.Add(SongRow(e, null, null));
                    if (found.Count == 0) results.Children.Add(Wrap(Lang.T("Nothing found.", "Nada encontrado.")));
                });
            };
            marks = () =>
            {
                where.Children.Clear();
                foreach (var x in new[] { "spotify", "youtube", "ytmusic" })
                {
                    string id = x; var b = Push(id == "spotify" ? "Spotify" : id == "youtube" ? "YouTube" : "YouTube Music", () => { place = id; results.Children.Clear(); marks(); box.Focus(); }, id == place); where.Children.Add(b);
                }
                results.Children.Clear();
                results.Children.Add(Wrap(place == "spotify" ? (spotify.SignedIn ? Lang.T("Enter to search. A click plays the song.", "Enter para buscar. Um clique toca a música.") : Lang.T("Enter opens the search in Spotify. Connected, the results show here.", "Enter abre a busca no Spotify. Conectado, os resultados aparecem aqui."))
                    : Lang.T("Enter opens the results in your browser. What plays there is controlled in Now.", "Enter abre os resultados no navegador. O que tocar lá é controlado em Agora."), Faint, 11.5));
            };
            marks();
            box.KeyDown += (s, e) => { if (e.Key == Key.Enter) { e.Handled = true; run(); } };
            list.Children.Add(where); list.Children.Add(box); list.Children.Add(results);
            box.Loaded += delegate { box.Focus(); box.SelectAll(); };
        }

        // ------------------------------------------------------------------ Spotify's connection

        void Connect()
        {
            if (spotify.SignedIn)
            {
                list.Children.Add(Wrap(Lang.T("Spotify is connected.", "O Spotify está conectado."), Ink));
                list.Children.Add(Wrap(Lang.T("Playing, the queue and changing devices need Premium. Spotify asks to connect again every 180 days. The permission is kept encrypted, only for this Windows account.", "Tocar, usar a fila e trocar de aparelho exigem o Premium. O Spotify pede para conectar de novo a cada 180 dias. A permissão fica criptografada, só nesta conta do Windows.")));
                list.Children.Add(Push(Lang.T("Disconnect", "Desconectar"), () => { spotify.SignOut(); Go("connect"); }));
                return;
            }
            list.Children.Add(Wrap(Lang.T("Optional. It adds the queue, playlists, search, likes and devices. Spotify only opens this to people with Premium who create a free “app” of their own, once:", "Opcional. Acrescenta fila, playlists, busca, curtidas e aparelhos. O Spotify só libera isso a quem tem Premium e cria um “app” próprio, grátis, uma única vez:")));
            list.Children.Add(Wrap(Lang.T("1. Open Spotify's dashboard and choose Create app.", "1. Abra o painel do Spotify e escolha Create app."), Ink));
            list.Children.Add(Push(Lang.T("Open the dashboard", "Abrir o painel"), () => Open("https://developer.spotify.com/dashboard")));
            list.Children.Add(Wrap(Lang.T("2. In Redirect URIs, paste this address, and tick Web API.", "2. Em Redirect URIs, cole este endereço, e marque Web API."), Ink));
            list.Children.Add(Push(Spotify.Redirect + "  ·  " + Lang.T("copy", "copiar"), () => { try { Clipboard.SetText(Spotify.Redirect); Say(Lang.T("Copied.", "Copiado.")); } catch (COMException) { Say(Lang.T("The clipboard is busy: try again.", "A área de transferência está ocupada: tente de novo.")); } }));
            list.Children.Add(Wrap(Lang.T("3. Copy the app's Client ID and paste it here. It isn't a password; never paste the Client secret.", "3. Copie o Client ID do app e cole aqui. Ele não é uma senha; nunca cole o Client secret."), Ink));
            var id = new TextBox { Height = 34, Text = Spotify.ClientId, Margin = new Thickness(0, 0, 6, 9), VerticalContentAlignment = VerticalAlignment.Center, MaxLength = 64 };
            System.Windows.Automation.AutomationProperties.SetName(id, "Client ID");
            list.Children.Add(id);
            list.Children.Add(Push(Lang.T("Connect in the browser", "Conectar no navegador"), async () =>
            {
                if (!Spotify.ValidId(id.Text)) { Say(Lang.T("A Client ID has 32 letters and digits.", "Um Client ID tem 32 letras e números.")); return; }
                Spotify.ClientId = id.Text; busy = true;
                Say(Lang.T("Waiting for the browser...", "Esperando o navegador..."));
                try { await spotify.SignIn(); busy = false; if (!closing) { Activate(); Go("queue"); } }
                catch (SpotifyException ex) { Say(ex.Message); }
                catch (Exception ex) { Log.Error("Spotify's sign-in", ex); Say(Lang.T("It didn't work.", "Não funcionou.")); }
                finally { busy = false; }
            }, true));
        }

        static void Open(string link) { try { Process.Start(new ProcessStartInfo(link) { UseShellExecute = true }); } catch (Exception ex) { Log.Error("Open", ex); } }
    }
}
