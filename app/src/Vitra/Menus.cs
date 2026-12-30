using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MuteFlow;

namespace Vitra
{
    /// <summary>
    /// The menus of the center, drawn in the window itself. A menu of WPF is another window, in the scale that the process
    /// knows: on a monitor of another scale its texts are smaller, and what is under the mouse isn't what it lights up.
    /// </summary>
    static class Menus
    {
        public sealed class Line { public UIElement Look; public string Name; public bool On; public Action Click; }

        static Action close;
        public static void Close() { if (close != null) close(); }

        /// <summary>Under the anchor, or over it when there is no room. `body` instead of lines: a palette.</summary>
        public static void Open(FrameworkElement anchor, IEnumerable<Line> lines, FrameworkElement body = null)
        {
            Close();
            var window = Window.GetWindow(anchor); if (window == null) return;
            var root = window.Content as Panel;
            if (root == null) { var was = (UIElement)window.Content; window.Content = null; var g = new Grid(); g.Children.Add(was); window.Content = root = g; }
            var back = Keyboard.FocusedElement;
            // Over everything, and it takes every click: outside of the menu, it closes.
            var layer = new Canvas { Background = Brushes.Transparent, Focusable = true, FocusVisualStyle = null, Cursor = Cursors.Arrow };
            Grid.SetColumnSpan(layer, 99); Grid.SetRowSpan(layer, 99); Panel.SetZIndex(layer, 1000);
            layer.Margin = new Thickness(0);
            var rows = new List<Border>(); var all = (lines ?? new Line[0]).ToList(); int at = Math.Max(-1, all.FindIndex(l => l.On)); bool keys = false;
            Action mark = () => { for (int i = 0; i < rows.Count; i++) rows[i].Background = i == at ? Theme.Brush("#24FFFFFF") : Brushes.Transparent; };
            if (body == null)
            {
                var sp = new StackPanel();
                foreach (var l in all)
                {
                    var line = l; int n = rows.Count;
                    var row = new Grid(); row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(26) }); row.ColumnDefinitions.Add(new ColumnDefinition());
                    if (l.On) { var tick = Icons.Make(Geometry.Parse("M3,8.2 L6.5,11.7 L13,4.6"), Theme.Brush("#5CC8FF"), 16, 1.8); tick.HorizontalAlignment = HorizontalAlignment.Left; tick.VerticalAlignment = VerticalAlignment.Center; row.Children.Add(tick); }
                    Grid.SetColumn(l.Look, 1); row.Children.Add(l.Look);
                    var b = new Border { Child = row, CornerRadius = new CornerRadius(9), Padding = new Thickness(9, 8, 18, 9), Background = Brushes.Transparent, Cursor = Cursors.Hand };
                    System.Windows.Automation.AutomationProperties.SetName(b, l.Name ?? "");
                    b.MouseMove += delegate { keys = false; if (at != n) { at = n; mark(); } };
                    b.MouseLeave += delegate { if (!keys && at == n) { at = -1; mark(); } };
                    b.MouseLeftButtonDown += (s, e) => e.Handled = true;
                    b.MouseLeftButtonUp += (s, e) => { e.Handled = true; Close(); line.Click(); };
                    rows.Add(b); sp.Children.Add(b);
                }
                body = new ScrollViewer { Content = sp, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Focusable = false };
            }
            var card = new Border
            {
                Child = body, Padding = new Thickness(6), CornerRadius = new CornerRadius(14), Background = Theme.Brush("#FA171B2A"), BorderBrush = Theme.Brush("#46FFFFFF"), BorderThickness = new Thickness(1),
                Effect = Ui.Light ? null : new System.Windows.Media.Effects.DropShadowEffect { BlurRadius = 26, ShadowDepth = 6, Direction = 270, Opacity = 0.5, Color = Colors.Black }, UseLayoutRounding = true
            };
            card.MouseLeftButtonDown += (s, e) => e.Handled = true; card.MouseLeftButtonUp += (s, e) => e.Handled = true;
            layer.Children.Add(card); root.Children.Add(layer);
            Action place = () =>
            {
                var a = anchor.TransformToAncestor(root).TransformBounds(new Rect(anchor.RenderSize));
                double w = root.ActualWidth, h = root.ActualHeight, under = h - a.Bottom - 14, over = a.Top - 14;
                card.MinWidth = Math.Min(Math.Max(a.Width, 200), w - 16); card.MaxWidth = w - 16;
                card.MaxHeight = double.PositiveInfinity; card.Measure(new Size(w - 16, double.PositiveInfinity));
                double tall = card.DesiredSize.Height; bool down = tall <= under || under >= over;
                card.MaxHeight = Math.Max(80, Math.Min(480, down ? under : over)); tall = Math.Min(tall, card.MaxHeight);
                double wide = card.DesiredSize.Width;
                Canvas.SetLeft(card, Math.Max(8, Math.Min(w - wide - 8, a.Right - wide >= 8 && a.Left + wide > w - 8 ? a.Right - wide : a.Left)));
                Canvas.SetTop(card, down ? a.Bottom + 6 : a.Top - tall - 6);
            };
            SizeChangedEventHandler moved = delegate { Close(); }; EventHandler gone = delegate { Close(); };
            close = () =>
            {
                close = null; root.Children.Remove(layer); window.SizeChanged -= moved; window.Deactivated -= gone;
                var f = back as UIElement; if (f != null && f.IsVisible) f.Focus();
            };
            layer.MouseLeftButtonDown += (s, e) => { e.Handled = true; Close(); };
            layer.MouseRightButtonDown += (s, e) => { e.Handled = true; Close(); };
            layer.PreviewMouseWheel += (s, e) => { if (!card.IsMouseOver) { e.Handled = true; Close(); } };
            layer.PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape || e.Key == Key.Tab) { e.Handled = true; Close(); return; }
                if (rows.Count == 0) return;
                if (e.Key == Key.Down || e.Key == Key.Up) { keys = true; at = (at + (e.Key == Key.Down ? 1 : at < 0 ? 0 : -1) + rows.Count) % rows.Count; mark(); rows[at].BringIntoView(); e.Handled = true; }
                else if ((e.Key == Key.Enter || e.Key == Key.Space) && at >= 0) { e.Handled = true; var go = all[at].Click; Close(); go(); }
            };
            window.SizeChanged += moved; window.Deactivated += gone;
            root.UpdateLayout(); place(); mark(); layer.Focus();
            if (at >= 0 && at < rows.Count) { root.UpdateLayout(); rows[at].BringIntoView(); }
            Ui.Animate(card, UIElement.OpacityProperty, 1, 120, Ui.CubicOut);
        }
    }
}
