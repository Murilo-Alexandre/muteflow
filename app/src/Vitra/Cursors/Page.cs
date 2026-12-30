using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using MuteFlow;

namespace Vitra.Pointers
{
    /// <summary>A cursor drawn in the app, in motion while the mouse is on its card.</summary>
    public sealed class CursorPicture : FrameworkElement
    {
        readonly Func<Look> look; readonly Role role; readonly DispatcherTimer t = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(33) };
        double at, click = -1;
        // Still, it is a picture kept from one page to the next: only in motion is it drawn again and again.
        static readonly Dictionary<Tuple<Family, Role, int>, ImageSource> kept = new Dictionary<Tuple<Family, Role, int>, ImageSource>();
        readonly bool keep; bool asked;
        public CursorPicture(Func<Look> look, Role role, double size, FrameworkElement card, bool keep = false)
        {
            this.keep = keep;
            this.look = look; this.role = role; Width = Height = size; IsHitTestVisible = false;
            t.Tick += delegate { at = (at + 0.033 / (role == Role.Arrow ? 2.0 : 1.3)) % 1; if (click >= 0) { click += 0.033 / 0.4; if (click > 1) click = -1; } InvalidateVisual(); };
            card.MouseEnter += delegate { t.Start(); }; card.MouseLeave += delegate { t.Stop(); at = 0; click = -1; InvalidateVisual(); };
            card.PreviewMouseDown += delegate { if (role == Role.Arrow || role == Role.Hand) click = 0; };
            Unloaded += delegate { t.Stop(); };
        }
        protected override void OnRender(DrawingContext dc)
        {
            var l = look(); if (l == null) return;
            if (keep && !t.IsEnabled)
            {
                var from = PresentationSource.FromVisual(this); double scale = from == null ? 1 : from.CompositionTarget.TransformToDevice.M11;
                var key = Tuple.Create(l.Family, role, (int)Math.Round(Width * scale)); ImageSource still;
                if (kept.TryGetValue(key, out still)) { dc.DrawImage(still, new Rect(0, 0, Width, Height)); return; }
                // The page first; its pictures are drawn aside, and come as they are ready.
                if (!asked) { asked = true; double size = Width; Aside(() => { ImageSource made = null; try { made = Still(l, key.Item3, size); } catch (Exception ex) { Log.Error("Cursor picture", ex); } Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() => { if (made == null) return; asked = false; kept[key] = made; InvalidateVisual(); })); }); }
                return;
            }
            Paint(dc, l, Width, at, click);
        }

        static Dispatcher aside;
        static void Aside(Action draw)
        {
            if (aside == null)
            {
                var ready = new System.Threading.ManualResetEventSlim();
                var t = new System.Threading.Thread(() => { aside = Dispatcher.CurrentDispatcher; ready.Set(); Dispatcher.Run(); }) { IsBackground = true, Name = "Cursor pictures", Priority = System.Threading.ThreadPriority.BelowNormal };
                t.SetApartmentState(System.Threading.ApartmentState.STA); t.Start(); ready.Wait();
            }
            aside.BeginInvoke(draw);
        }

        ImageSource Still(Look l, int pixels, double size)
        {
            var v = new DrawingVisual(); using (var dc = v.RenderOpen()) Paint(dc, l, size, 0, -1);
            var b = new RenderTargetBitmap(pixels, pixels, 96 * pixels / size, 96 * pixels / size, PixelFormats.Pbgra32); b.Render(v); b.Freeze(); return b;
        }

        void Paint(DrawingContext dc, Look l, double size, double at, double click)
        {
            dc.PushTransform(new ScaleTransform(size / 64, size / 64));
            // The pixel collection needs a whole number of pixels.
            var a = l.Art(dc, (int)size); a.T = at > 0 ? at : role == Role.Wait || role == Role.AppStarting ? l.Family.Still : 0; a.P = click;
            l.Family.Paint(a, role); dc.Pop();
        }
    }

    public static class Page
    {
        static Border Tile(UIElement child, bool on, Action click)
        {
            var b = Ui.Button(child, Theme.Brush(on ? "#403E7BFF" : "#10FFFFFF"), Theme.Brush(on ? "#AA8FBCFF" : "#1CFFFFFF"), click, new CornerRadius(14));
            b.Margin = new Thickness(0, 0, 9, 9); return b;
        }

        /// <summary>Every collection, to choose one: the user's own, the themes and the classics.</summary>
        public static UIElement Gallery(Module m, Func<string, string, UIElement> heading, Func<Family, UIElement> more, Action done)
        {
            var all = new StackPanel();
            Action<string, string, IEnumerable<Family>> part = (name, sub, list) => { var l = list.ToList(); if (l.Count == 0) return; all.Children.Add(heading(name + "  ·  " + l.Count, sub)); all.Children.Add(Cards(m, l, more, done)); };
            part(Lang.T("Imported by you", "Importadas por você"), null, Collection.All.Where(f => f.Group == "mine"));
            part(Lang.T("From the community", "Da comunidade"), Lang.T("Made by people like you, and reviewed. Yours can be here too: see CONTRIBUTING, on GitHub.", "Feitas por gente como você, e revisadas. A sua também pode estar aqui: veja o guia de contribuição, no GitHub."), Collection.All.Where(f => f.Group == "community"));
            part(Lang.T("Themes", "Temáticas"), Lang.T("Each state is another character or object of the same world.", "Cada estado é outro personagem ou objeto do mesmo mundo."), Collection.All.Where(f => f.Group == "theme"));
            part(Lang.T("Styles", "Estilos"), Lang.T("The same drawing in every state, in glass, wood, neon, pixels…", "O mesmo traço em todos os estados: vidro, madeira, neon, pixels…"), Collection.All.Where(f => f.Group != "theme" && f.Group != "mine" && f.Group != "community"));
            return all;
        }

        static UIElement Cards(Module m, List<Family> list, Func<Family, UIElement> more, Action done)
        {
            var wrap = new WrapPanel(); var now = Engine.FamilyOf(m);
            foreach (var one in list)
            {
                var f = one; var box = new StackPanel { Width = 176 }; var row = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
                var card = Tile(box, f == now, () => { m.Set("cursors.family", f.Key); done(); }); card.Padding = new Thickness(10, 12, 10, 10);
                Func<Look> look = () => new Look { Family = f };
                foreach (var r in new[] { Role.Arrow, Role.Hand, Role.Wait }) row.Children.Add(new CursorPicture(look, r, 48, card, true) { Margin = new Thickness(5, 0, 5, 0), Visibility = f.Has(r) ? Visibility.Visible : Visibility.Hidden });
                box.Children.Add(row);
                var name = Ui.Text(f.Name.ToString(), 13, "#F4F7FD", FontWeights.SemiBold); name.Margin = new Thickness(2, 9, 0, 1); box.Children.Add(name);
                var hint = Ui.Text(f.Hint.ToString(), 11, "#A3ACC2", FontWeights.Normal); hint.TextWrapping = TextWrapping.Wrap; hint.Height = 45; hint.Margin = new Thickness(2, 0, 0, 0); box.Children.Add(hint);
                var extra = more(f); if (extra != null) { hint.Height = 17; box.Children.Add(extra); }
                wrap.Children.Add(card);
            }
            return wrap;
        }

        /// <summary>What each state looks like now; the real cursor shows over it.</summary>
        public static UIElement Try(Module m, bool names)
        {
            var wrap = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
            var real = new Dictionary<Role, Cursor> { { Role.Arrow, Cursors.Arrow }, { Role.Hand, Cursors.Hand }, { Role.IBeam, Cursors.IBeam }, { Role.Wait, Cursors.Wait }, { Role.AppStarting, Cursors.AppStarting }, { Role.SizeNS, Cursors.SizeNS }, { Role.SizeWE, Cursors.SizeWE }, { Role.SizeNWSE, Cursors.SizeNWSE }, { Role.SizeNESW, Cursors.SizeNESW }, { Role.SizeAll, Cursors.SizeAll }, { Role.Crosshair, Cursors.Cross }, { Role.Help, Cursors.Help }, { Role.No, Cursors.No }, { Role.NWPen, Cursors.Pen }, { Role.UpArrow, Cursors.UpArrow } };
            foreach (var r in Engine.RoleNames)
            {
                Cursor c; if (!real.TryGetValue(r.Key, out c) && !names) continue;
                var role = r.Key; var f = Engine.Of(m, role); var box = new StackPanel { Width = names ? 96 : 54 };
                var card = Tile(box, false, () => { }); card.Cursor = c ?? Cursors.Arrow; card.Padding = new Thickness(5, 7, 5, 6); card.Margin = new Thickness(0, 0, 6, 6); card.ToolTip = r.Value.ToString();
                if (f != null) box.Children.Add(new CursorPicture(() => Engine.LookOf(m, f), role, 40, card));
                else { var w = Ui.Text("Windows", 10.5, "#A3ACC2", FontWeights.Normal); w.Height = 40; w.TextAlignment = TextAlignment.Center; w.Padding = new Thickness(0, 12, 0, 0); box.Children.Add(w); }
                if (names) { var t = Ui.Text(r.Value.ToString(), 10.5, "#C3CBDD", FontWeights.Normal); t.TextWrapping = TextWrapping.Wrap; t.TextAlignment = TextAlignment.Center; t.Height = 29; t.Margin = new Thickness(0, 5, 0, 0); box.Children.Add(t); }
                wrap.Children.Add(card);
            }
            return wrap;
        }
    }
}
