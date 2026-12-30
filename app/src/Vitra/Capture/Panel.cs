using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using MuteFlow;

namespace Vitra.Capture
{
    /// <summary>The icons of the panel, drawn in 24 by 24.</summary>
    static class Art
    {
        public static readonly Dictionary<string, string> All = new Dictionary<string, string>
        {
            { "Use", "M6,3.5 L19,11 L12.8,12.9 L9.8,19 Z" }, { "Select", "M4,8 V4 H8 M16,4 H20 V8 M8,20 H4 V16 M10,10 L20,13.6 L15.6,15.4 L13.8,20 Z" }, { "Pen", "M4,20 L5.2,15.4 L16,4.6 A1.8,1.8 0 0 1 18.6,4.6 L19.4,5.4 A1.8,1.8 0 0 1 19.4,8 L8.6,18.8 Z M14.2,6.4 L17.6,9.8" },
            { "Pencil", "M3,16 C5,6 9,6 9,11.5 C9,18 12.5,18 14,12.5 C15.4,8 18.5,8 21,12" }, { "Marker", "M9,13.5 L16,4.5 L20,7.6 L13,16.6 L8.6,17 Z M8.6,17 L6.8,19 H4 L6.6,15.4 M3,22 H21" }, { "Line", "M5,19 L19,5" }, { "Arrow", "M5,19 L19,5 M10,5 H19 V14" },
            { "Rect", "M3.5,6.5 H20.5 V17.5 H3.5 Z" }, { "Square", "M5.5,5.5 H18.5 V18.5 H5.5 Z" }, { "Ellipse", "M12,6.5 A9,5.5 0 1 1 11.99,6.5 Z" }, { "Circle", "M12,4.5 A7.5,7.5 0 1 1 11.99,4.5 Z" }, { "Text", "M5,7.5 V5 H19 V7.5 M12,5 V19 M9,19 H15" }, { "Step", "M12,4 A8,8 0 1 1 11.99,4 Z M10.3,10 L12.6,8.4 V15.8" },
            { "Eraser", "M8.5,19 L4.5,15 A1.6,1.6 0 0 1 4.5,12.7 L12.7,4.5 A1.6,1.6 0 0 1 15,4.5 L19.5,9 A1.6,1.6 0 0 1 19.5,11.3 L11.8,19 Z M8.3,8.9 L15.1,15.7 M8.5,19 H20" }, { "Focus", "M4,8 V4 H8 M16,4 H20 V8 M20,16 V20 H16 M8,20 H4 V16 M12,8.5 A3.5,3.5 0 1 1 11.99,8.5 Z" },
            { "Zoom", "M10.5,4 A6.5,6.5 0 1 1 10.49,4 Z M15.3,15.3 L20.5,20.5 M10.5,7.6 V13.4 M7.6,10.5 H13.4" }, { "Laser", "M12,9.6 A2.4,2.4 0 1 1 11.99,9.6 Z M12,3 V6 M12,18 V21 M3,12 H6 M18,12 H21 M5.6,5.6 L7.7,7.7 M16.3,16.3 L18.4,18.4 M18.4,5.6 L16.3,7.7 M7.7,16.3 L5.6,18.4" },
            { "Cover", "M4,4 H9.3 V9.3 H4 Z M9.3,9.3 H14.6 V14.6 H9.3 Z M14.6,4 H20 V9.3 H14.6 Z M4,14.6 H9.3 V20 H4 Z M14.6,14.6 H20 V20 H14.6 Z" }, { "Dropper", "M4,20 L5,16.5 L13,8.5 L15.5,11 L7.5,19 Z M12,7.5 L16.5,12 M14,9.5 L16.8,5 A1.9,1.9 0 0 1 19.4,7.6 L15.2,10.8" },
            { "Clicks", "M12,3 A6,6 0 0 1 18,9 V15 A6,6 0 0 1 6,15 V9 A6,6 0 0 1 12,3 Z M12,3 V10 M6,10 H18" }, { "Keys", "M3,6.5 H21 V17.5 H3 Z M6.5,10 H7 M10,10 H10.5 M13.5,10 H14 M17,10 H17.5 M8,14 H16" }, { "Clock", "M12,4 A8,8 0 1 1 11.99,4 Z M12,8 V12.4 L15,14.2" },
            { "Undo", "M8.5,5 L4,9.5 L8.5,14 M4,9.5 H14.5 A5,5 0 0 1 14.5,19 H9" }, { "Redo", "M15.5,5 L20,9.5 L15.5,14 M20,9.5 H9.5 A5,5 0 0 0 9.5,19 H15" }, { "Clear", "M4.5,6.5 H19.5 M9,6.5 V4 H15 V6.5 M6.5,6.5 L7.5,20 H16.5 L17.5,6.5 M10,10.5 V16 M14,10.5 V16" }, { "Eye", "M2.5,12 C5.5,6.5 9,5.5 12,5.5 C15,5.5 18.5,6.5 21.5,12 C18.5,17.5 15,18.5 12,18.5 C9,18.5 5.5,17.5 2.5,12 Z M12,9.2 A2.8,2.8 0 1 1 11.99,9.2 Z" },
            { "More", "M5.5,12 H5.6 M12,12 H12.1 M18.5,12 H18.6" }, { "Fold", "M7,14.5 L12,9.5 L17,14.5" }, { "Unfold", "M7,9.5 L12,14.5 L17,9.5" }, { "Pause", "M8.5,5.5 V18.5 M15.5,5.5 V18.5" }, { "Play", "M8,5.5 L18.5,12 L8,18.5 Z" }, { "Stop", "M7,7 H17 V17 H7 Z" }, { "Mic", "M12,3.5 A3,3 0 0 1 15,6.5 V11.5 A3,3 0 0 1 9,11.5 V6.5 A3,3 0 0 1 12,3.5 Z M5.5,11 A6.5,6.5 0 0 0 18.5,11 M12,17.5 V20.5" },
            { "Star", "M12,4 L14.4,9.1 L20,9.8 L15.9,13.6 L17,19.1 L12,16.4 L7,19.1 L8.1,13.6 L4,9.8 L9.6,9.1 Z" }, { "Copy", "M8.5,8.5 H19 V19.5 H8.5 Z M5,15 V4.5 H15" }, { "Turn", "M4,7 H17 M13.5,3.5 L17,7 L13.5,10.5 M7,13 V20 M3.8,16.8 L7,20 L10.2,16.8" }
        };
        public static Path Of(string name, Brush ink, double size, double width = 1.7) { return new Path { Data = Geometry.Parse(All[name]), Stroke = ink, StrokeThickness = name == "More" ? 3 : width, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round, Width = 24, Height = 24, Stretch = Stretch.None, LayoutTransform = new ScaleTransform(size / 24, size / 24), IsHitTestVisible = false }; }
    }

    /// <summary>The floating control center. Only who records sees it, and so everything it opens is inside its own window: a menu of Windows would be another one, and would be in the video.</summary>
    sealed class Panel : Window
    {
        static readonly string[] common = { "Pen", "Marker", "Arrow", "Rect", "Ellipse", "Text", "Step", "Eraser" }, few = { "Pen", "Arrow", "Rect", "Text" }, every = { "Select", "Pen", "Pencil", "Marker", "Line", "Arrow", "Rect", "Square", "Ellipse", "Circle", "Text", "Step", "Eraser" };
        readonly Session session; readonly Grid root = new Grid(); readonly Border bar = new Border(), drawer = new Border(), tip = new Border(); readonly TextBlock tipText = new TextBlock(), time = new TextBlock(); readonly DispatcherTimer second = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        string open; bool folded, gone, upright, placing; Point at; double scale = 1; string pick; double hue, sat, val; readonly List<string> recent = new List<string>();
        public IntPtr Handle { get; private set; }

        public Panel(Session s)
        {
            session = s; Title = "Vitra.Capture.Panel"; WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; ShowInTaskbar = false; ShowActivated = false; Topmost = true; ResizeMode = ResizeMode.NoResize; SizeToContent = SizeToContent.WidthAndHeight; Focusable = false; WindowStartupLocation = WindowStartupLocation.Manual; FontFamily = Theme.Font; Left = Top = -4000;
            folded = Set.On("panel.collapsed"); Content = root; tip.Child = tipText; tip.IsHitTestVisible = false; tipText.FontSize = 12.5; time.FontSize = 13; time.FontWeight = FontWeights.SemiBold; time.VerticalAlignment = VerticalAlignment.Center; time.HorizontalAlignment = HorizontalAlignment.Center; System.Windows.Documents.Typography.SetNumeralAlignment(time, FontNumeralAlignment.Tabular);
            foreach (var h in (Store.App("capture.recent") ?? "").Split(',')) if (h.Length == 7) recent.Add(h); session.Board.Changed += Redo; session.Board.Picked = Picked; second.Tick += delegate { Clock(); }; second.Start(); glass = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(120) }; glass.Tick += delegate { See(); }; glass.Start(); SizeChanged += delegate { if (Handle != IntPtr.Zero && !dragging) Keep(); Settle(); }; LayoutUpdated += delegate { Settle(); };
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e); Handle = new WindowInteropHelper(this).Handle; Win.Style(Handle, Win.Tool | Win.NoActivate); Win.Secret(Handle);
            HwndSource.FromHwnd(Handle).AddHook((IntPtr h, int m, IntPtr w, IntPtr l, ref bool done) => { if (m == 0x21) { done = true; return new IntPtr(3); } return IntPtr.Zero; });
            var i = Win.At(session.Board.Region, out scale); string had = Store.App("capture.place"); var p = had == null ? null : had.Split(','); double x, y; at = new Point(-1, -1);
            if (p != null && p.Length == 2 && double.TryParse(p[0], NumberStyles.Float, CultureInfo.InvariantCulture, out x) && double.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out y)) at = new Point(i.Work.L + x * i.Work.W, i.Work.T + y * i.Work.H);
            Build(); UpdateLayout(); if (at.X < 0 && at.Y < 0 && had == null) { double k = Dpi * Size; at = new Point(i.Work.L + (i.Work.W - bar.ActualWidth * k) / 2, i.Work.B - bar.ActualHeight * k - 70 * k); } Keep(); Settle(); Appear();
        }
        double Dpi { get { var s = PresentationSource.FromVisual(this); return s == null ? scale : s.CompositionTarget.TransformToDevice.M11; } }

        public void Leave() { gone = true; second.Stop(); session.Board.Changed -= Redo; session.Board.Picked = null; glass.Stop(); Close(); }
        public void Redo() { if (gone || Handle == IntPtr.Zero || sliding) return; Build(); }
        public void Call() { if (folded) Fold(); Appear(); }
        public void Fold() { folded = !folded; open = null; Redo(); Appear(); }

        void Appear() { double ms = Set.Pace(320); if (ms <= 0) return; var t = new ScaleTransform(1, 1); bar.RenderTransformOrigin = new Point(0.5, 0.5); bar.RenderTransform = t; var ease = SpringEase.Create(0.55, 2.0); Ui.Animate(t, ScaleTransform.ScaleXProperty, 0.86, 1, ms * 1.4, ease, 0); Ui.Animate(t, ScaleTransform.ScaleYProperty, 0.86, 1, ms * 1.4, ease, 0); Ui.Animate(bar, OpacityProperty, 0, 1, ms * 0.6, Ui.CubicOut, 0); }

        // -------------------------------------------------------------- place: `at` is the corner of the bar, in pixels; what opens grows to the side with room

        void Keep()
        {
            double k = Dpi * Size, w = bar.ActualWidth * k, h = bar.ActualHeight * k; var r = new Win.Box((int)at.X, (int)at.Y, (int)(at.X + Math.Max(1, w)), (int)(at.Y + Math.Max(1, h))); double s; var i = Win.At(r, out s);
            at = new Point(Math.Max(i.Work.L + 4, Math.Min(i.Work.R - w - 4, at.X)), Math.Max(i.Work.T + 4, Math.Min(i.Work.B - h - 4, at.Y))); bool was = up; up = upright ? at.X + w / 2 > (i.Work.L + i.Work.R) / 2 : at.Y + h / 2 > (i.Work.T + i.Work.B) / 2; if (up != was) Arrange2();
        }
        bool up, dragging; Point put = new Point(double.NaN, 0);

        void Settle()
        {
            if (placing || gone || Handle == IntPtr.Zero || bar.ActualWidth < 1 || !bar.IsDescendantOf(root)) return; placing = true;
            try
            {
                double k = Dpi; var o = bar.TransformToAncestor(this).Transform(new Point()); var rt = bar.RenderTransform as ScaleTransform; if (rt != null) o = new Point(o.X - bar.ActualWidth * Size * (1 - rt.ScaleX) / 2, o.Y - bar.ActualHeight * Size * (1 - rt.ScaleY) / 2);
                var to = new Point(Math.Round(at.X - o.X * k), Math.Round(at.Y - o.Y * k)); if (to != put) { put = to; Win.SetWindowPos(Handle, IntPtr.Zero, (int)to.X, (int)to.Y, 0, 0, Win.KeepSize | Win.KeepOrder | Win.Quiet); }
                Glass(k, to);
            }
            finally { placing = false; }
        }

        /// <summary>What is behind the panel, out of focus. No capture sees the panel, this one included: what it reads is what is under it.</summary>
        sealed class Behind
        {
            public readonly ImageDrawing Picture = new ImageDrawing { Rect = new Rect(0, 0, 1, 1) }; public System.Drawing.Rectangle At; public byte[] Last;
            public Brush Under(Brush over) { var g = new DrawingGroup(); g.Children.Add(Picture); g.Children.Add(new GeometryDrawing(over, null, new RectangleGeometry(new Rect(0, 0, 1, 1)))); RenderOptions.SetBitmapScalingMode(g, BitmapScalingMode.HighQuality); return new DrawingBrush(g) { Stretch = Stretch.Fill, Viewbox = new Rect(0, 0, 1, 1), ViewboxUnits = BrushMappingMode.Absolute }; }
        }
        readonly Behind barBack = new Behind(), drawerBack = new Behind(); readonly DispatcherTimer glass; bool reading;

        static bool Blurred { get { string t = Set.S("look.theme"); return t == "liquid" || t == "frosted"; } }
        void Glass(double k, Point to)
        {
            barBack.At = new System.Drawing.Rectangle((int)at.X, (int)at.Y, (int)(bar.ActualWidth * bar.LayoutScale(root) * k), (int)(bar.ActualHeight * bar.LayoutScale(root) * k));
            if (open == null || folded || !drawer.IsDescendantOf(root) || drawer.ActualWidth < 1) { drawerBack.At = new System.Drawing.Rectangle(); return; }
            var q = drawer.TransformToAncestor(this).Transform(new Point()); double z = drawer.LayoutScale(root); drawerBack.At = new System.Drawing.Rectangle((int)(to.X + q.X * k), (int)(to.Y + q.Y * k), (int)(drawer.ActualWidth * z * k), (int)(drawer.ActualHeight * z * k));
        }

        void See()
        {
            if (reading || gone || !Blurred) return; reading = true; var list = new[] { barBack, drawerBack }.Where(b => b.At.Width > 8 && b.At.Height > 8).Select(b => new { b, r = b.At }).ToArray();
            System.Threading.ThreadPool.QueueUserWorkItem(_ =>
            {
                foreach (var x in list)
                {
                    int w = Math.Max(2, x.r.Width / 14), h = Math.Max(2, x.r.Height / 14); byte[] data = null;
                    try
                    {
                        Win.Pixels(); // (the scale of each screen is this thread's too)
                        using (var small = new System.Drawing.Bitmap(w, h, System.Drawing.Imaging.PixelFormat.Format32bppRgb)) using (var g = System.Drawing.Graphics.FromImage(small))
                        {
                            IntPtr to = g.GetHdc(), from = Win.GetDC(IntPtr.Zero); SetStretchBltMode(to, 4); StretchBlt(to, 0, 0, w, h, from, x.r.X, x.r.Y, x.r.Width, x.r.Height, 0x00CC0020); Win.ReleaseDC(IntPtr.Zero, from); g.ReleaseHdc(to);
                            var d = small.LockBits(new System.Drawing.Rectangle(0, 0, w, h), System.Drawing.Imaging.ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppRgb); data = new byte[w * h * 4]; for (int y = 0; y < h; y++) Marshal.Copy(IntPtr.Add(d.Scan0, y * d.Stride), data, y * w * 4, w * 4); small.UnlockBits(d);
                        }
                    }
                    catch (Exception) { continue; }
                    if (x.b.Last != null && x.b.Last.SequenceEqual(data)) continue; x.b.Last = data; // (nothing moved: nothing is drawn again)
                    var p = System.Windows.Media.Imaging.BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgr32, null, data, w * 4); p.Freeze(); var to2 = x.b; Dispatcher.BeginInvoke(new Action(() => { to2.Picture.ImageSource = p; }));
                }
                reading = false;
            });
        }
        [DllImport("gdi32.dll")] static extern int SetStretchBltMode(IntPtr dc, int m); [DllImport("gdi32.dll")] static extern bool StretchBlt(IntPtr d, int x, int y, int w, int h, IntPtr s, int a, int b, int c, int e, uint op);

        // -------------------------------------------------------------- what it is made of

        bool Bright { get { return Set.S("look.theme") == "light"; } }
        Brush Ink(double a = 1) { var c = Bright ? Color.FromRgb(24, 26, 38) : Color.FromRgb(245, 248, 255); return new SolidColorBrush(Color.FromArgb((byte)(255 * a), c.R, c.G, c.B)); }
        double Size { get { return Set.N("panel.size") / 100; } }

        public static IEnumerable<string> Tools(string order) { return order == "all" ? every : order == "few" ? few : common; }

        /// <summary>The material of the panel, and the light at its border.</summary>
        public static void Dress(string theme, double o, out Brush back, out Brush edge)
        {
            Color a, z;
            if (theme == "light") { a = Color.FromRgb(250, 251, 255); z = Color.FromRgb(232, 236, 246); } else if (theme == "dark") { a = Color.FromRgb(30, 32, 44); z = Color.FromRgb(18, 19, 28); } else { a = Color.FromRgb(42, 48, 74); z = Color.FromRgb(20, 22, 38); }
            double k = theme == "liquid" ? Math.Min(1, 0.3 + o * 0.7) : theme == "frosted" ? Math.Min(1, 0.25 + o * 0.75) : Math.Min(1, 0.4 + o * 0.6); var g = new LinearGradientBrush(Color.FromArgb((byte)(255 * k), a.R, a.G, a.B), Color.FromArgb((byte)(255 * Math.Min(1, k * 1.12)), z.R, z.G, z.B), 80);
            if (theme == "liquid") { g.GradientStops.Insert(0, new GradientStop(Color.FromArgb((byte)Math.Min(255, 255 * k * 0.7 + 40), 150, 165, 215), 0)); g.GradientStops[1].Offset = 0.18; }
            var e = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) }; e.GradientStops.Add(new GradientStop(Color.FromArgb(theme == "liquid" ? (byte)225 : (byte)120, 255, 255, 255), 0)); e.GradientStops.Add(new GradientStop(Color.FromArgb(45, 190, 205, 255), 0.45)); e.GradientStops.Add(new GradientStop(Color.FromArgb(theme == "liquid" ? (byte)165 : (byte)70, 220, 225, 255), 1)); back = g; edge = e;
        }

        void Dress(Border b, double radius)
        {
            string theme = Set.S("look.theme"); double o = Set.N("look.opacity") / 100, r = Math.Min(radius, 26) * Set.N("look.round") / 100; b.CornerRadius = new CornerRadius(r); b.BorderThickness = new Thickness(1.2); b.SnapsToDevicePixels = false; Brush g, e;
            Dress(theme, o, out g, out e); b.Background = Blurred ? (b == bar ? barBack : drawerBack).Under(g) : g; b.BorderBrush = e;
            if (b.Effect == null) b.Effect = new DropShadowEffect { BlurRadius = 22, ShadowDepth = 5, Direction = 270, Opacity = 0.42, RenderingBias = RenderingBias.Performance };
        }

        void Build()
        {
            upright = Set.S("panel.direction") == "vertical"; root.LayoutTransform = new ScaleTransform(Size, Size); Dress(bar, 26); Dress(drawer, 20); tip.Background = new SolidColorBrush(Color.FromArgb(235, 18, 20, 30)); tip.CornerRadius = new CornerRadius(8); tip.Padding = new Thickness(9, 4, 9, 5); tipText.Foreground = Brushes.White; if (!tip.IsVisible) tip.Opacity = 0; time.Foreground = Ink();
            var row = new StackPanel { Orientation = upright ? Orientation.Vertical : Orientation.Horizontal, Margin = new Thickness(6) }; if (time.Parent is System.Windows.Controls.Panel) ((System.Windows.Controls.Panel)time.Parent).Children.Clear(); row.Children.Add(Grip()); var b = session.Board; Tool t = b.Tool;
            if (!folded)
            {
                row.Children.Add(ToolButton("Use")); foreach (var n in Shown) row.Children.Add(ToolButton(n)); row.Children.Add(Gap()); row.Children.Add(ColorButton()); row.Children.Add(Gap());
                row.Children.Add(Act("Undo", Lang.T("Undo", "Desfazer"), "undo", false, b.CanUndo)); row.Children.Add(Act("Redo", Lang.T("Redo", "Refazer"), "redo", false, b.CanRedo)); row.Children.Add(Act("Clear", b.Selected != null ? Lang.T("Delete the selected one", "Excluir a selecionada") : Lang.T("Clear everything", "Limpar tudo"), b.Selected != null ? "delete" : "clear", false, b.Any));
                row.Children.Add(Button("More", Lang.T("More tools", "Mais ferramentas"), open == "more", true, () => Open("more"))); row.Children.Add(Gap());
            }
            else { row.Children.Add(Button(t == Tool.Use ? "Use" : t.ToString(), t == Tool.Use ? Lang.T("Draw", "Desenhar") : Lang.T("Use the computer", "Usar o computador"), t != Tool.Use, true, () => session.Do("toggle"))); }
            row.Children.Add(Timer()); bool paused = session.State.State == 3; row.Children.Add(Act(paused ? "Play" : "Pause", paused ? Lang.T("Resume the recording", "Retomar a gravação") : Lang.T("Pause the recording", "Pausar a gravação"), "pause", false, true));
            if (session.State.Mic != 2 && !folded) row.Children.Add(Act("Mic", session.State.Mic == 1 ? Lang.T("Microphone on", "Microfone ligado") : Lang.T("Microphone off", "Microfone desligado"), "mic", session.State.Mic == 1, true)); row.Children.Add(Act("Stop", Lang.T("Finish the recording", "Finalizar a gravação"), "stop", false, true, "#FF453A"));
            row.Children.Add(Button(folded ? "Unfold" : "Fold", folded ? Lang.T("Open the panel", "Abrir o painel") : Lang.T("Fold the panel", "Recolher o painel"), false, true, Fold)); bar.Child = row; if (open != null && !folded) drawer.Child = open == "color" ? Style() : More(); else drawer.Child = null; Arrange2(); Clock();
        }

        IEnumerable<string> Shown { get { string o = Set.S("panel.order"); var l = o == "all" ? every : o == "few" ? few : common; string now = session.Board.Tool.ToString(); return l.Contains(now) || now == "Use" || !every.Contains(now) ? l : l.Concat(new[] { now }); } }

        void Arrange2()
        {
            tip.Margin = new Thickness(0); root.Children.Clear(); root.RowDefinitions.Clear(); root.ColumnDefinitions.Clear(); drawer.Visibility = drawer.Child == null ? Visibility.Collapsed : Visibility.Visible; bar.HorizontalAlignment = drawer.HorizontalAlignment = upright ? HorizontalAlignment.Stretch : HorizontalAlignment.Center; if (upright) bar.VerticalAlignment = drawer.VerticalAlignment = VerticalAlignment.Center;
            // (Room around for the shadow; and the tips are over what is open, not beside it: the window doesn't change for them.)
            root.Margin = new Thickness(0); bar.Margin = new Thickness(22, 14, 22, 14); drawer.Margin = upright ? new Thickness(0, 14, 0, 14) : new Thickness(22, 0, 22, 0); for (int i = 0; i < 3; i++) if (upright) root.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); else root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            Action<UIElement, int> put = (e, n) => { if (upright) { Grid.SetColumn(e, n); Grid.SetRow(e, 0); } else { Grid.SetRow(e, n); Grid.SetColumn(e, 0); } root.Children.Add(e); }; put(bar, 1); put(drawer, up ? 0 : 2); var room = new Border { Width = upright ? 210 : 0, Height = upright ? 0 : 34, Tag = "tips" }; put(room, up ? 0 : 2); if (upright) room.Width = 190; put(tip, up ? 0 : 2);
            tip.HorizontalAlignment = upright ? up ? HorizontalAlignment.Right : HorizontalAlignment.Left : HorizontalAlignment.Left; tip.VerticalAlignment = upright ? VerticalAlignment.Top : up ? VerticalAlignment.Bottom : VerticalAlignment.Top;
        }

        void Tip(FrameworkElement on, string text)
        {
            if (text == null || !Set.On("panel.tips")) { Ui.Animate(tip, OpacityProperty, 0, 120, Ui.CubicOut); return; }
            tipText.Text = text; tip.Measure(new Size(400, 100)); var p = on.TransformToAncestor(root).Transform(new Point(on.ActualWidth / 2, on.ActualHeight / 2)); double w = root.ActualWidth, x = Math.Max(4, Math.Min(w - tip.DesiredSize.Width - 4, p.X - tip.DesiredSize.Width / 2)); tip.Margin = upright ? new Thickness(4, Math.Max(0, p.Y - tip.DesiredSize.Height / 2), 4, 0) : new Thickness(x, 0, 0, 0); Ui.Animate(tip, OpacityProperty, 1, 140, Ui.CubicOut);
        }

        FrameworkElement Gap() { return new Border { Width = upright ? 24 : 1, Height = upright ? 1 : 24, Background = Ink(0.18), Margin = upright ? new Thickness(0, 5, 0, 5) : new Thickness(5, 0, 5, 0), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }; }

        Border Button(string icon, string name, bool on, bool can, Action click, string color = null)
        {
            var accent = Set.C("look.accent"); var b = new Border { Width = 36, Height = 36, CornerRadius = new CornerRadius(11 * Set.N("look.round") / 100), Background = on ? new SolidColorBrush(accent) : Brushes.Transparent, Opacity = can ? 1 : 0.35, Cursor = Cursors.Hand, Margin = new Thickness(1), Child = Art.Of(icon, on ? Brushes.White : color != null ? Theme.Brush(color) : Ink(), 21), Tag = icon };
            ((FrameworkElement)b.Child).HorizontalAlignment = HorizontalAlignment.Center; ((FrameworkElement)b.Child).VerticalAlignment = VerticalAlignment.Center; System.Windows.Automation.AutomationProperties.SetName(b, name); var light = Ink(0.13); var t = new ScaleTransform(1, 1); b.RenderTransform = t; b.RenderTransformOrigin = new Point(0.5, 0.5);
            b.MouseEnter += delegate { if (!on) b.Background = light; Tip(b, name); }; b.MouseLeave += delegate { if (!on) b.Background = Brushes.Transparent; Tip(b, null); Press(t, 1); }; b.MouseLeftButtonDown += (s, e) => { e.Handled = true; Press(t, 0.88); }; b.MouseLeftButtonUp += (s, e) => { e.Handled = true; Press(t, 1); if (can) click(); }; return b;
        }
        static void Press(ScaleTransform t, double k) { double ms = Set.Pace(k < 1 ? 90 : 260); if (ms <= 0) return; Ui.Animate(t, ScaleTransform.ScaleXProperty, k, ms, Ui.CubicOut); Ui.Animate(t, ScaleTransform.ScaleYProperty, k, ms, Ui.CubicOut); }
        Border Act(string icon, string name, string what, bool on, bool can, string color = null) { string key = Set.M.Find("keysof." + what) == null ? "" : Set.S("keysof." + what); return Button(icon, key.Length > 0 ? name + "  ·  " + key : name, on, can, () => session.Do(what), color); }
        Border ToolButton(string n)
        {
            Tool t = (Tool)Enum.Parse(typeof(Tool), n); string key = "keysof." + n.ToLowerInvariant(), s = n == "Use" ? Set.S("keysof.toggle") : Set.M.Find(key) == null ? "" : Set.S(key), name = NameOf(n); return Button(n, s.Length > 0 ? name + "  ·  " + s : name, session.Board.Tool == t, true, () => { if (t == Tool.Use) session.Board.Tool = Tool.Use; else session.Use(t); });
        }

        public static string NameOf(string n)
        {
            switch (n)
            {
                case "Use": return Lang.T("Use the computer", "Usar o computador"); case "Select": return Lang.T("Select and move", "Selecionar e mover"); case "Pen": return Lang.T("Pen", "Caneta"); case "Pencil": return Lang.T("Pencil", "Lápis"); case "Marker": return Lang.T("Highlighter", "Marca-texto"); case "Line": return Lang.T("Line", "Linha"); case "Arrow": return Lang.T("Arrow", "Seta");
                case "Rect": return Lang.T("Rectangle", "Retângulo"); case "Square": return Lang.T("Perfect square", "Quadrado"); case "Ellipse": return Lang.T("Ellipse", "Elipse"); case "Circle": return Lang.T("Perfect circle", "Círculo"); case "Text": return Lang.T("Text", "Texto"); case "Step": return Lang.T("Numbered step", "Passo numerado"); case "Eraser": return Lang.T("Eraser", "Borracha"); case "Focus": return Lang.T("Focus", "Foco"); case "Cover": return Lang.T("Hide a region", "Ocultar uma região"); default: return Lang.T("Color picker", "Conta-gotas");
            }
        }

        // -------------------------------------------------------------- the handle and the time

        FrameworkElement Grip()
        {
            var dots = new Path { Fill = Ink(0.45), Data = Geometry.Parse(upright ? "M0,0 h3 v3 h-3 Z M6,0 h3 v3 h-3 Z M12,0 h3 v3 h-3 Z M0,6 h3 v3 h-3 Z M6,6 h3 v3 h-3 Z M12,6 h3 v3 h-3 Z" : "M0,0 h3 v3 h-3 Z M0,6 h3 v3 h-3 Z M0,12 h3 v3 h-3 Z M6,0 h3 v3 h-3 Z M6,6 h3 v3 h-3 Z M6,12 h3 v3 h-3 Z"), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
            var g = new Border { Width = upright ? 36 : 22, Height = upright ? 22 : 36, Background = Brushes.Transparent, Child = dots, Cursor = Cursors.SizeAll }; Win.Spot from = new Win.Spot(); Point was = at; bool held = false;
            g.MouseEnter += delegate { Tip(g, Lang.T("Drag to move. Double click: horizontal or vertical", "Arraste para mover. Clique duplo: horizontal ou vertical")); }; g.MouseLeave += delegate { Tip(g, null); };
            g.MouseLeftButtonDown += (s, e) => { e.Handled = true; if (e.ClickCount == 2) { Set.Put("panel.direction", upright ? "horizontal" : "vertical"); Redo(); return; } Win.GetCursorPos(out from); was = at; dragging = held = g.CaptureMouse(); Tip(g, null); };
            g.MouseMove += delegate { if (!held) return; Win.Spot p; Win.GetCursorPos(out p); at = new Point(was.X + p.X - from.X, was.Y + p.Y - from.Y); Settle(); };
            g.MouseLeftButtonUp += (s, e) => { e.Handled = true; if (!held) return; dragging = held = false; g.ReleaseMouseCapture(); Keep(); Settle(); var i = Win.At(new Win.Box((int)at.X, (int)at.Y, (int)at.X + 50, (int)at.Y + 40), out scale); Store.SetApp("capture.place", ((at.X - i.Work.L) / i.Work.W).ToString("0.####", CultureInfo.InvariantCulture) + "," + ((at.Y - i.Work.T) / i.Work.H).ToString("0.####", CultureInfo.InvariantCulture)); }; return g;
        }

        Ellipse dot;
        FrameworkElement Timer() { var p = new StackPanel { Orientation = upright ? Orientation.Vertical : Orientation.Horizontal, Margin = new Thickness(4, 2, 4, 2), VerticalAlignment = VerticalAlignment.Center }; dot = new Ellipse { Width = 9, Height = 9, Fill = Theme.Brush("#FF453A"), Margin = new Thickness(3), VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center }; time.MinWidth = 38; time.TextAlignment = TextAlignment.Center; p.Children.Add(dot); p.Children.Add(time); return p; }
        int stateShown = -1, micShown = -1;
        public void Clock()
        {
            var s = session.State; if (stateShown != s.State || micShown != s.Mic) { bool first = stateShown < 0; stateShown = s.State; micShown = s.Mic; if (!first) { Redo(); return; } }
            long since = s.State == 2 && s.Seconds > 0 ? Math.Max(0, Math.Min(950, (long)GetTickCount64() - s.Stamp)) : 0; long all = s.Seconds + since / 1000; string t = all >= 3600 ? string.Format("{0}:{1:00}:{2:00}", all / 3600, all / 60 % 60, all % 60) : string.Format("{0:00}:{1:00}", all / 60, all % 60); if (time.Text != t) time.Text = t; if (dot != null) dot.Opacity = s.State == 3 ? 0.4 : Environment.TickCount / 500 % 2 == 0 ? 1 : 0.55;
        }
        [DllImport("kernel32.dll")] static extern ulong GetTickCount64();

        // -------------------------------------------------------------- what opens

        void Open(string what) { open = open == what ? null : what; if (open == "color") { var c = Set.C("tools.color"); Hsv(c, out hue, out sat, out val); } Build(); if (open != null) { double ms = Set.Pace(200); if (ms > 0) { Ui.Animate(drawer, OpacityProperty, 0, 1, ms, Ui.CubicOut, 0); } } }

        Border ColorButton()
        {
            var c = Set.C("tools.color"); double w = Math.Max(4, Math.Min(18, Set.N("tools.width"))); var ring = new Grid { Width = 24, Height = 24, IsHitTestVisible = false }; ring.Children.Add(new Ellipse { Fill = new SolidColorBrush(c), Stroke = Ink(0.8), StrokeThickness = 1.6 }); ring.Children.Add(new Ellipse { Width = w * 0.7, Height = w * 0.7, Fill = c.R * 0.299 + c.G * 0.587 + c.B * 0.114 > 150 ? Brushes.Black : Brushes.White, Opacity = 0.75 });
            var b = Button("Circle", Lang.T("Color and line", "Cor e traço"), open == "color", true, () => Open("color")); b.Child = ring; return b;
        }

        static string Words(string key) { return Layouts.NameOf(Set.M, Set.M.Find(key)).ToString(); }
        TextBlock Label(string s) { var t = Ui.Text(s, 12, "#FFFFFF", FontWeights.Normal); t.Foreground = Ink(0.85); t.Margin = new Thickness(2, 9, 0, 4); return t; }
        void Style2(Action<Mark> how) { session.Board.Restyle(how); }

        void Paint(Color c, bool keep) { Set.Put("tools.color", Set.Hex(c)); Style2(m => m.Color = c); if (keep) { string h = Set.Hex(c); recent.Remove(h); recent.Insert(0, h); while (recent.Count > 8) recent.RemoveAt(8); Store.SetApp("capture.recent", string.Join(",", recent)); } }

        UIElement Style()
        {
            var p = new StackPanel { Margin = new Thickness(14, 8, 14, 14), Width = 268 }; var tool = session.Board.Tool; var sel = session.Board.Selected; bool text = tool == Tool.Text || tool == Tool.Step || sel != null && (sel.Kind == Kind.Text || sel.Kind == Kind.Step), shape = !text && (tool == Tool.Rect || tool == Tool.Square || tool == Tool.Ellipse || tool == Tool.Circle || sel != null && sel.Shape), arrow = tool == Tool.Arrow || sel != null && sel.Kind == Kind.Arrow, line = arrow || shape || tool == Tool.Line || sel != null && sel.Kind == Kind.Line;
            p.Children.Add(Label(Words("tools.favorites"))); p.Children.Add(Swatches(Set.S("tools.favorites").Split(','))); if (recent.Count > 0) { p.Children.Add(Label(Lang.T("Recent", "Recentes"))); p.Children.Add(Swatches(recent)); } p.Children.Add(Label(Lang.T("Any color", "Qualquer cor"))); p.Children.Add(Pad());
            if (!text) p.Children.Add(Slide("tools.width", v => Style2(m => m.Width = v))); else p.Children.Add(Slide("tools.text", v => Style2(m => m.Size = v))); p.Children.Add(Slide("tools.opacity", v => Style2(m => m.Opacity = v / 100)));
            if (shape) p.Children.Add(Pick("tools.fill", v => Style2(m => m.Fill = v))); if (line) p.Children.Add(Pick("tools.dash", v => Style2(m => m.Dash = v))); if (arrow) p.Children.Add(Pick("tools.arrow", v => Style2(m => m.Head = v))); return p;
        }

        UIElement Swatches(IEnumerable<string> list)
        {
            var w = new WrapPanel(); string now = Set.S("tools.color").ToUpperInvariant(); foreach (var h in list) { Color c; if (!Set.Parse(h, out c)) continue; var b = new Border { Width = 26, Height = 26, CornerRadius = new CornerRadius(13), Background = new SolidColorBrush(c), BorderThickness = new Thickness(2), BorderBrush = Set.Hex(c) == now ? new SolidColorBrush(Set.C("look.accent")) : Ink(0.25), Margin = new Thickness(2, 2, 5, 2), Cursor = Cursors.Hand }; var x = c; b.MouseLeftButtonUp += (s, e) => { e.Handled = true; Hsv(x, out hue, out sat, out val); Paint(x, false); Build(); }; w.Children.Add(b); } return w;
        }

        bool sliding;
        UIElement Pad()
        {
            var all = new StackPanel(); var pad = new Grid { Width = 268, Height = 110, Cursor = Cursors.Cross, ClipToBounds = true }; var under = new Border { CornerRadius = new CornerRadius(9) }; var white = new Border { CornerRadius = new CornerRadius(9), Background = new LinearGradientBrush(Colors.White, Color.FromArgb(0, 255, 255, 255), 0) }; var black = new Border { CornerRadius = new CornerRadius(9), Background = new LinearGradientBrush(Color.FromArgb(0, 0, 0, 0), Colors.Black, 90) }; var knob = new Ellipse { Width = 14, Height = 14, Stroke = Brushes.White, StrokeThickness = 2.4, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, IsHitTestVisible = false, Effect = new DropShadowEffect { BlurRadius = 4, ShadowDepth = 0, Opacity = 0.7 } }; foreach (var u in new UIElement[] { under, white, black, knob }) pad.Children.Add(u);
            var bar2 = new Grid { Width = 268, Height = 14, Margin = new Thickness(0, 9, 0, 0), Cursor = Cursors.Hand }; var rainbow = new LinearGradientBrush { EndPoint = new Point(1, 0) }; for (int i = 0; i <= 6; i++) rainbow.GradientStops.Add(new GradientStop(Rgb(i * 60 % 360, 1, 1), i / 6.0)); bar2.Children.Add(new Border { CornerRadius = new CornerRadius(7), Background = rainbow }); var pin = new Ellipse { Width = 14, Height = 14, Fill = Brushes.White, Stroke = Ink(0.5), HorizontalAlignment = HorizontalAlignment.Left, IsHitTestVisible = false }; bar2.Children.Add(pin);
            var row = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 6, 0, 0) }; var code = Ui.Text("", 14, "#FFFFFF", FontWeights.SemiBold); code.Foreground = Ink(); code.Width = 78; code.VerticalAlignment = VerticalAlignment.Center;
            Action show = () => { under.Background = new SolidColorBrush(Rgb(hue, 1, 1)); knob.Margin = new Thickness(sat * 268 - 7, (1 - val) * 110 - 7, 0, 0); pin.Margin = new Thickness(hue / 360 * 254, 0, 0, 0); code.Text = Set.Hex(Rgb(hue, sat, val)); };
            Drag(pad, q => { sat = Math.Max(0, Math.Min(1, q.X / 268)); val = 1 - Math.Max(0, Math.Min(1, q.Y / 110)); show(); }, () => { Paint(Rgb(hue, sat, val), true); }); Drag(bar2, q => { hue = Math.Max(0, Math.Min(359.9, q.X / 268 * 360)); show(); }, () => { Paint(Rgb(hue, sat, val), true); });
            row.Children.Add(code); row.Children.Add(Button("Copy", Lang.T("Copy the code", "Copiar o código"), false, true, () => { try { Clipboard.SetText(code.Text); } catch (ExternalException) { } })); row.Children.Add(Button("Dropper", Lang.T("Take a color from the screen", "Pegar uma cor da tela"), session.Board.Tool == Tool.Dropper, true, () => { var was = session.Board.Tool; back = was == Tool.Dropper ? Tool.Use : was; session.Board.Tool = Tool.Dropper; }));
            string star = Set.Hex(Set.C("tools.color")); bool fav = Set.S("tools.favorites").ToUpperInvariant().Contains(star); row.Children.Add(Button("Star", fav ? Lang.T("Take from the favorites", "Tirar das favoritas") : Lang.T("Keep in the favorites", "Guardar nas favoritas"), fav, true, () => { var l = Set.S("tools.favorites").Split(',').Select(x => x.Trim().ToUpperInvariant()).Where(x => x.Length > 0).ToList(); if (!l.Remove(star)) l.Add(star); Set.Put("tools.favorites", string.Join(",", l)); Build(); })); all.Children.Add(pad); all.Children.Add(bar2); all.Children.Add(row); show(); return all;
        }
        Tool back;
        void Picked(Point p) { IntPtr dc = Win.GetDC(IntPtr.Zero); uint c = Win.GetPixel(dc, (int)p.X, (int)p.Y); Win.ReleaseDC(IntPtr.Zero, dc); if (c == 0xFFFFFFFF) return; var x = Color.FromRgb((byte)c, (byte)(c >> 8), (byte)(c >> 16)); Hsv(x, out hue, out sat, out val); Paint(x, true); session.Board.Tool = back; Build(); }

        void Drag(FrameworkElement e, Action<Point> to, Action end) { e.Background2(); e.MouseLeftButtonDown += (s, a) => { a.Handled = true; sliding = true; e.CaptureMouse(); to(a.GetPosition(e)); }; e.MouseMove += (s, a) => { if (e.IsMouseCaptured) to(a.GetPosition(e)); }; e.MouseLeftButtonUp += (s, a) => { a.Handled = true; e.ReleaseMouseCapture(); }; e.LostMouseCapture += delegate { if (!sliding) return; sliding = false; end(); Build(); }; }

        UIElement Slide(string key, Action<double> also)
        {
            var f = Set.M.Find(key); double min = f.Min, max = f.Max, v = Set.N(key); var p = new StackPanel(); var head = new DockPanel(); var n = Label(""); n.HorizontalAlignment = HorizontalAlignment.Right; DockPanel.SetDock(n, Dock.Right); head.Children.Add(n); head.Children.Add(Label(Words(key))); p.Children.Add(head); var g = new Grid { Width = 268, Height = 18, Cursor = Cursors.Hand }; g.Children.Add(new Border { Height = 5, CornerRadius = new CornerRadius(2.5), Background = Ink(0.2) }); var full = new Border { Height = 5, CornerRadius = new CornerRadius(2.5), Background = new SolidColorBrush(Set.C("look.accent")), HorizontalAlignment = HorizontalAlignment.Left }; var knob = new Ellipse { Width = 16, Height = 16, Fill = Brushes.White, HorizontalAlignment = HorizontalAlignment.Left, IsHitTestVisible = false, Effect = new DropShadowEffect { BlurRadius = 5, ShadowDepth = 1, Opacity = 0.4 } }; g.Children.Add(full); g.Children.Add(knob);
            Action show = () => { double k = (v - min) / (max - min); full.Width = Math.Max(0, k * 252 + 8); knob.Margin = new Thickness(k * 252, 0, 0, 0); n.Text = Math.Round(v).ToString(); }; show(); Drag(g, q => { v = Math.Round(min + Math.Max(0, Math.Min(1, (q.X - 8) / 252)) * (max - min)); show(); }, () => { Set.Put(key, v); if (also != null) also(v); }); p.Children.Add(g); return p;
        }

        UIElement Pick(string key, Action<string> also)
        {
            var p = new StackPanel(); p.Children.Add(Label(Words(key))); var w = new WrapPanel(); string now = Set.S(key); foreach (var c in Set.M.Find(key).Choices) { string v = c.Value; var t = Ui.Text(c.Name.ToString(), 12.5, "#FFFFFF", FontWeights.Normal); t.Foreground = v == now ? Brushes.White : Ink(); var b = new Border { Child = t, Padding = new Thickness(10, 5, 10, 6), CornerRadius = new CornerRadius(9), Background = v == now ? new SolidColorBrush(Set.C("look.accent")) : Ink(0.1), Margin = new Thickness(0, 0, 5, 5), Cursor = Cursors.Hand }; b.MouseLeftButtonUp += (s, e) => { e.Handled = true; Set.Put(key, v); if (also != null) also(v); Build(); }; w.Children.Add(b); } p.Children.Add(w); return p;
        }

        UIElement More()
        {
            var p = new StackPanel { Margin = new Thickness(14, 6, 14, 14), Width = 268 }; var b = session.Board; var w = new WrapPanel(); foreach (var n in every) w.Children.Add(ToolButton(n)); p.Children.Add(Label(Lang.T("Draw", "Desenhar"))); p.Children.Add(w); var x = new WrapPanel(); p.Children.Add(Label(Lang.T("Show better", "Mostrar melhor")));
            x.Children.Add(Act("Focus", Lang.T("Focus: darkens the rest", "Foco: escurece o resto"), "focus", b.Focused || b.Tool == Tool.Focus, true)); x.Children.Add(Act("Zoom", "Zoom", "zoom", session.Zoom.On, true)); x.Children.Add(Act("Laser", Lang.T("Laser pointer", "Ponteiro laser"), "laser", session.Lights.Laser, true)); x.Children.Add(Switch("Clicks", "clicks.enabled")); x.Children.Add(Switch("Keys", "keys.enabled")); x.Children.Add(Switch("Clock", "tools.temporary")); x.Children.Add(Act("Eye", b.Hidden ? Lang.T("Show the marks", "Mostrar as marcações") : Lang.T("Hide the marks", "Ocultar as marcações"), "hide", b.Hidden, true)); p.Children.Add(x);
            p.Children.Add(Label(Lang.T("Privacy", "Privacidade"))); var y = new WrapPanel(); y.Children.Add(ToolButton("Cover")); if (session.Covers.Count > 0) y.Children.Add(Act("Clear", Lang.T("Show the hidden regions again", "Mostrar de novo as regiões ocultas"), "uncover", false, true)); p.Children.Add(y); if (b.Tool == Tool.Cover) { p.Children.Add(Pick("privacy.mode", null)); if (Set.S("privacy.mode") != "solid") p.Children.Add(Slide("privacy.strength", null)); }
            if (b.Focused || b.Tool == Tool.Focus) { p.Children.Add(Pick("focus.shape", v => b.Refocus())); p.Children.Add(Slide("focus.dim", v => b.Refocus())); } if (session.Zoom.On) p.Children.Add(Slide("zoom.scale", v => session.Zoom.Again())); if (Set.On("tools.temporary")) p.Children.Add(Slide("tools.seconds", null)); p.Children.Add(Label(Lang.T("Panel", "Painel"))); var z = new WrapPanel(); z.Children.Add(Button("Turn", Lang.T("Horizontal or vertical", "Horizontal ou vertical"), false, true, () => { Set.Put("panel.direction", upright ? "horizontal" : "vertical"); Build(); })); p.Children.Add(z); p.Children.Add(Slide("panel.size", null)); p.Children.Add(Slide("look.opacity", null)); return p;
        }
        Border Switch(string icon, string key) { bool on = Set.On(key); return Button(icon, Words(key), on, true, () => { Set.Put(key, !on); session.Lights.Refresh(); Build(); }); }

        static Color Rgb(double h, double s, double v) { Func<double, double> f = n => { double k = (n + h / 60) % 6; return v - v * s * Math.Max(0, Math.Min(Math.Min(k, 4 - k), 1)); }; return Color.FromRgb((byte)Math.Round(f(5) * 255), (byte)Math.Round(f(3) * 255), (byte)Math.Round(f(1) * 255)); }
        static void Hsv(Color c, out double h, out double s, out double v) { double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0, max = Math.Max(r, Math.Max(g, b)), d = max - Math.Min(r, Math.Min(g, b)); v = max; s = max <= 0 ? 0 : d / max; h = d <= 0 ? 0 : max == r ? ((g - b) / d + 6) % 6 * 60 : max == g ? ((b - r) / d + 2) * 60 : ((r - g) / d + 4) * 60; }
    }

    static class Clear { public static double LayoutScale(this FrameworkElement e, FrameworkElement of) { var t = of.LayoutTransform as ScaleTransform; return t == null ? 1 : t.ScaleX; }
        /// <summary>So that the mouse is felt between its pieces too.</summary>
        public static void Background2(this FrameworkElement e) { var p = e as System.Windows.Controls.Panel; if (p != null && p.Background == null) p.Background = Brushes.Transparent; } }
}
