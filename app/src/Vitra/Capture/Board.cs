using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace Vitra.Capture
{
    enum Tool { Use, Select, Pen, Pencil, Marker, Line, Arrow, Rect, Square, Ellipse, Circle, Text, Step, Eraser, Focus, Cover, Dropper }

    /// <summary>A sheet of glass over a part of the screen, measured in its pixels. Secret: no recording sees it.</summary>
    class Sheet : Window
    {
        public readonly Grid Root = new Grid();
        public IntPtr Handle { get; private set; }
        readonly bool secret; Win.Box place;

        public Sheet(bool secret, string title)
        {
            this.secret = secret; Title = title;
            WindowStyle = WindowStyle.None; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; Topmost = true; ShowActivated = false;
            WindowStartupLocation = WindowStartupLocation.Manual; Left = Top = 0; Width = Height = 40; Background = Brushes.Transparent; Focusable = false;
            Root.HorizontalAlignment = HorizontalAlignment.Left; Root.VerticalAlignment = VerticalAlignment.Top; Content = Root;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            Handle = new WindowInteropHelper(this).Handle; var source = HwndSource.FromHwnd(Handle);
            source.AddHook(Hook); outside = Outside; SetWindowSubclass(Handle, outside, new UIntPtr(1), UIntPtr.Zero); source.CompositionTarget.BackgroundColor = Colors.Transparent; Win.See(Handle);
            if (secret) Win.Secret(Handle);
            Put();
        }

        delegate IntPtr Proc(IntPtr h, uint m, IntPtr w, IntPtr l, UIntPtr id, UIntPtr data);
        [DllImport("comctl32.dll")] static extern bool SetWindowSubclass(IntPtr h, Proc p, UIntPtr id, UIntPtr data); [DllImport("comctl32.dll")] static extern IntPtr DefSubclassProc(IntPtr h, uint m, IntPtr w, IntPtr l);
        Proc outside; bool through = true, typing;

        /// <summary>WPF takes away the style of a layered window that isn't its own kind of one: put back after it, or the mouse wouldn't go through.</summary>
        IntPtr Outside(IntPtr h, uint m, IntPtr w, IntPtr l, UIntPtr id, UIntPtr data)
        {
            var r = DefSubclassProc(h, m, w, l);
            if (m == 0x007C && w.ToInt64() == -20) { int s = Marshal.ReadInt32(l, 4) | Win.Layered | Win.Tool; s = through ? s | Win.Transparent : s & ~Win.Transparent; s = typing ? s & ~Win.NoActivate : s | Win.NoActivate; Marshal.WriteInt32(l, 4, s); }
            return r;
        }

        IntPtr Hook(IntPtr h, int m, IntPtr w, IntPtr l, ref bool done)
        {
            if (m == 0x02E0) { done = true; Dispatcher.BeginInvoke(new Action(Put)); } // the scale changed: the place stays the one asked for
            if (m == 0x0021 && !typing) { done = true; return new IntPtr(3); } // a click doesn't take the keyboard from who has it
            return IntPtr.Zero;
        }

        public void Place(Win.Box r) { place = r; if (Handle != IntPtr.Zero) Put(); }

        void Put()
        {
            Win.SetWindowPos(Handle, Win.Top, place.L, place.T, place.W, place.H, Win.Quiet);
            double k = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice.M11;
            Root.LayoutTransform = new ScaleTransform(1 / k, 1 / k); Root.Width = place.W; Root.Height = place.H;
        }

        /// <summary>The mouse goes through it to what is under.</summary>
        public void Through(bool yes) { through = yes; Win.Style(Handle, 0); }
        /// <summary>It takes the keyboard, for a text.</summary>
        public void Typing(bool yes) { typing = yes; Win.Style(Handle, 0); Focusable = yes; }
    }

    /// <summary>Drawings, each kept by the graphics card until it changes.</summary>
    sealed class Layer : FrameworkElement
    {
        readonly VisualCollection all;
        public Layer() { all = new VisualCollection(this); IsHitTestVisible = false; }
        public DrawingVisual Add() { var v = new DrawingVisual(); all.Add(v); return v; }
        public void Remove(DrawingVisual v) { all.Remove(v); }
        public void Last(DrawingVisual v) { all.Remove(v); all.Add(v); }
        protected override int VisualChildrenCount { get { return all.Count; } }
        protected override Visual GetVisualChild(int i) { return all[i]; }
    }

    /// <summary>What is drawn over the recorded region, and the tools that draw it.</summary>
    sealed class Board : IDisposable
    {
        public readonly Sheet Ink = new Sheet(false, "Vitra.Capture.Ink"), Guide = new Sheet(true, "Vitra.Capture.Guide");
        public readonly Layer Effects = new Layer(); // laser, clicks and keys: over everything, and never scaled
        public Win.Box Region { get; private set; }
        public event Action Changed;
        public Action<Point> Picked;                                   // the eyedropper
        public Action<Rect, bool> Covered; public Func<Point, bool> CoverAt; public Action<Vector, bool> CoverMoved; // hidden regions are windows of their own

        readonly Grid scene = new Grid(); readonly MatrixTransform view = new MatrixTransform();
        readonly Layer focusLayer = new Layer(), markLayer = new Layer(), guideLayer = new Layer(); readonly DrawingVisual focusArt, guideArt, liveArt;
        readonly Dictionary<Mark, DrawingVisual> shown = new Dictionary<Mark, DrawingVisual>();
        List<Mark> marks = new List<Mark>(); readonly Stack<List<Mark>> past = new Stack<List<Mark>>(), future = new Stack<List<Mark>>();
        readonly DispatcherTimer fade = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };

        Tool tool = Tool.Use; Mark live, selected, before; Point from, last; int corner = -1; bool down, erased, moving; TextBox box; IntPtr had;

        public Board(Win.Box region)
        {
            Region = region; scene.RenderTransform = view; Guide.Root.RenderTransform = view;
            focusArt = focusLayer.Add(); liveArt = markLayer.Add(); guideArt = guideLayer.Add();
            scene.Children.Add(focusLayer); scene.Children.Add(markLayer); Ink.Root.Children.Add(scene); Ink.Root.Children.Add(Effects);
            Ink.Root.Background = Brushes.Transparent; Ink.Root.ClipToBounds = true; Guide.Root.Children.Add(guideLayer);
            Ink.Root.MouseLeftButtonDown += Down; Ink.Root.MouseMove += Move; Ink.Root.MouseLeftButtonUp += Up;
            Ink.Root.MouseRightButtonUp += (s, e) => { e.Handled = true; Tool = Tool.Use; };
            Ink.Root.MouseLeave += delegate { if (!down) Guides(); };
            Ink.Root.LostMouseCapture += delegate { if (down) Finish(); };
            fade.Tick += delegate { Fade(); };
            Ink.Place(region); Guide.Place(region); Ink.Show(); Guide.Show();
        }

        public void Dispose() { Write(false); fade.Stop(); Ink.Close(); Guide.Close(); }

        public void Follow(Win.Box region) { if (region.Equals(Region)) return; Region = region; Ink.Place(region); Guide.Place(region); Focus(); }

        /// <summary>What the zoom shows of the region: the marks go with it.</summary>
        public Matrix View { get { return view.Matrix; } set { view.Matrix = value; } }
        public bool Writing { get { return box != null; } }
        public bool Busy { get { return down || box != null; } }
        public bool Any { get { return marks.Count > 0; } }
        public bool CanUndo { get { return past.Count > 0; } }
        public bool CanRedo { get { return future.Count > 0; } }
        public Mark Selected { get { return selected; } }
        void Tell() { if (Changed != null) Changed(); }

        public Tool Tool
        {
            get { return tool; }
            set
            {
                if (down) Finish(); Write(true);
                tool = value; if (value != Tool.Select) selected = null;
                Ink.Through(value == Tool.Use);
                Ink.Root.Cursor = value == Tool.Select ? Cursors.Arrow : value == Tool.Text ? Cursors.IBeam : value == Tool.Eraser ? Cursors.None : Cursors.Cross;
                Guides(); Tell();
            }
        }

        bool hidden;
        public bool Hidden { get { return hidden; } set { hidden = value; markLayer.Visibility = value ? Visibility.Hidden : Visibility.Visible; Tell(); } }

        // -------------------------------------------------------------- what there is, and going back

        void Keep() { past.Push(marks); future.Clear(); marks = marks.ToList(); }
        public void Undo() { Write(true); if (past.Count == 0) return; future.Push(marks); marks = past.Pop(); Back(); }
        public void Redo() { Write(true); if (future.Count == 0) return; past.Push(marks); marks = future.Pop(); Back(); }
        void Back() { marks = marks.Where(m => !Gone(m)).ToList(); selected = null; Sync(false); Guides(); Tell(); }
        public void Clear() { Write(true); if (marks.Count == 0) return; Keep(); marks.Clear(); selected = null; Sync(false); Guides(); Tell(); }
        public void Delete() { if (selected == null) return; Keep(); marks.Remove(selected); selected = null; Sync(false); Guides(); Tell(); }

        void Put(Mark m)
        {
            m.Fades = Set.On("tools.temporary"); m.Born = DateTime.UtcNow; Keep(); marks.Add(m); Sync(m.Shape || m.Kind == Kind.Step || m.Kind == Kind.Text); if (m.Fades) fade.Start(); Tell();
        }

        /// <summary>Another one in the place of this.</summary>
        void Swap(Mark old, Mark now) { int i = marks.IndexOf(old); if (i < 0) return; marks[i] = now; if (selected == old) selected = now; }

        void Sync(bool grow)
        {
            foreach (var gone in shown.Keys.Where(m => !marks.Contains(m)).ToList()) { markLayer.Remove(shown[gone]); shown.Remove(gone); }
            foreach (var m in marks)
            {
                DrawingVisual v; if (!shown.TryGetValue(m, out v)) { shown[m] = v = markLayer.Add(); using (var dc = v.RenderOpen()) m.Draw(dc); }
            }
            // In their order, only when it isn't so.
            int at = -1; bool tidy = true; foreach (var m in marks) { int i = Index(shown[m]); if (i < at) { tidy = false; break; } at = i; }
            if (!tidy) foreach (var m in marks) markLayer.Last(shown[m]);
            markLayer.Last(liveArt);
        }
        int Index(DrawingVisual v) { for (int i = 0; i < VisualTreeHelper.GetChildrenCount(markLayer); i++) if (VisualTreeHelper.GetChild(markLayer, i) == v) return i; return -1; }

        static double Life { get { return Math.Max(1, Set.N("tools.seconds")); } }
        static bool Gone(Mark m) { return m.Fades && (DateTime.UtcNow - m.Born).TotalSeconds > Life + 0.6; }
        void Fade()
        {
            bool any = false, gone = false;
            foreach (var m in marks.ToList())
            {
                if (!m.Fades || m == selected) continue; any = true; double t = (DateTime.UtcNow - m.Born).TotalSeconds - Life;
                if (t > 0.6) { marks = marks.Where(x => x != m).ToList(); gone = true; }
                else if (t > 0) { DrawingVisual v; if (shown.TryGetValue(m, out v)) v.Opacity = 1 - t / 0.6; }
            }
            fade.Interval = TimeSpan.FromMilliseconds(marks.Any(m => m.Fades && (DateTime.UtcNow - m.Born).TotalSeconds > Life - 0.2) ? 33 : 100);
            if (gone) { Sync(false); Tell(); } if (!any) fade.Stop();
        }

        // -------------------------------------------------------------- drawing

        static Kind KindOf(Tool t)
        {
            switch (t) { case Tool.Pencil: return Kind.Pencil; case Tool.Marker: return Kind.Marker; case Tool.Line: return Kind.Line; case Tool.Arrow: return Kind.Arrow; case Tool.Rect: return Kind.Rect; case Tool.Square: return Kind.Square;
                case Tool.Ellipse: return Kind.Ellipse; case Tool.Circle: return Kind.Circle; case Tool.Text: return Kind.Text; case Tool.Step: return Kind.Step; default: return Kind.Pen; }
        }

        Mark New(Kind k)
        {
            return new Mark { Kind = k, Color = Set.C("tools.color"), Width = Set.N("tools.width"), Opacity = Set.N("tools.opacity") / 100, Size = Set.N("tools.text"), Fill = Set.S("tools.fill"), Dash = Set.S("tools.dash"), Head = Set.S("tools.arrow"),
                Plate = Set.On("tools.plate"), Shadow = Set.On("tools.shadow"), Smooth = Set.On("tools.smooth"), Number = k == Kind.Step ? marks.Where(m => m.Kind == Kind.Step).Select(m => m.Number).DefaultIfEmpty(0).Max() + 1 : 1 };
        }

        /// <summary>What is chosen in the panel, for the mark that is selected.</summary>
        public void Restyle(Action<Mark> how) { if (selected == null) return; var m = selected.Copy(); how(m); Keep(); Swap(selected, m); Sync(false); Guides(); }

        void Down(object s, MouseButtonEventArgs e)
        {
            e.Handled = true; bool wrote = box != null; Write(true); var p = e.GetPosition(markLayer); from = last = p;
            if (tool == Tool.Use) return;
            if (tool == Tool.Dropper) { if (Picked != null) Picked(Ink.Root.PointToScreen(e.GetPosition(Ink.Root))); return; }
            if (tool == Tool.Text)
            {
                if (wrote) return; var under = marks.LastOrDefault(m => m.Kind == Kind.Text && m.Hit(p, 0)); Begin(p, under); return;
            }
            if (tool == Tool.Step) { var m = New(Kind.Step); m.P.Add(p); Put(m); return; }
            down = true; Ink.Root.CaptureMouse();
            if (tool == Tool.Eraser) { erased = false; Rub(p); }
            else if (tool == Tool.Select)
            {
                corner = selected == null ? -1 : Corner(p);
                if (corner < 0) { selected = marks.LastOrDefault(m => m.Hit(p, 6)); Tell(); }
                before = selected; moving = false; if (e.ClickCount == 2 && selected != null && selected.Kind == Kind.Text) { down = false; Ink.Root.ReleaseMouseCapture(); Begin(p, selected); return; }
                Guides();
            }
            else if (tool == Tool.Cover) { moving = CoverAt != null && CoverAt(p); }
            else if (tool == Tool.Focus) { moving = focus != null && focus.Value.Contains(p); before = null; start = focus; }
            else { live = New(KindOf(tool)); live.P.Add(p); if (!live.Hand) live.P.Add(p); Live(); }
        }

        Rect? start;
        static bool Shift { get { return (Win.GetAsyncKeyState(0x10) & 0x8000) != 0; } }

        void Move(object s, MouseEventArgs e)
        {
            var p = e.GetPosition(markLayer);
            if (!down) { last = p; if (tool == Tool.Eraser || tool == Tool.Select) Guides(); return; }
            if (live != null)
            {
                if (live.Hand)
                {
                    // Every point the mouse went through, not only the last of the frame.
                    var way = e.StylusDevice == null ? new[] { p } : e.StylusDevice.GetStylusPoints(markLayer).Select(x => x.ToPoint()).ToArray();
                    foreach (var q in way) if ((q - live.P[live.P.Count - 1]).Length > 1.2) live.P.Add(q);
                    if (Shift) { live.P.RemoveRange(1, live.P.Count - 1); live.P.Add(Straight(from, p)); }
                }
                else live.P[1] = live.Ends ? (Shift ? Straight(from, p) : p) : live.Kind == Kind.Square || live.Kind == Kind.Circle || Shift ? Even(from, p) : p;
                Live();
            }
            else if (tool == Tool.Eraser) { var d = p - last; int n = Math.Max(1, (int)(d.Length / Math.Max(4, Rubber / 2))); for (int i = 1; i <= n; i++) Rub(last + d * i / n); }
            else if (tool == Tool.Select && before != null && ((p - from).Length > 2 || moving))
            {
                if (!moving) { moving = true; Keep(); }
                Swap(selected, corner < 0 ? before.Moved(p - from) : before.Into(Stretched(before.Box, corner, p - from))); Sync(false);
            }
            else if (tool == Tool.Cover) { if (moving) { if (CoverMoved != null) CoverMoved(p - last, false); } else if (Covered != null) Covered(new Rect(from, p), false); }
            else if (tool == Tool.Focus) { if (moving && start != null) { var r = start.Value; r.Offset(p - from); focus = r; } else focus = new Rect(from, p); Focus(); }
            last = p; Guides();
        }

        void Up(object s, MouseButtonEventArgs e) { e.Handled = true; if (down) Finish(); }

        void Finish()
        {
            down = false; Ink.Root.ReleaseMouseCapture();
            if (live != null)
            {
                var m = live; live = null; using (liveArt.RenderOpen()) { }
                if (m.Hand || (m.P[1] - m.P[0]).Length > 3) Put(m);
            }
            else if (tool == Tool.Cover) { if (moving) { if (CoverMoved != null) CoverMoved(new Vector(), true); } else if (Covered != null) Covered(new Rect(from, last), true); }
            else if (tool == Tool.Focus && !moving && focus != null && (focus.Value.Width < 8 || focus.Value.Height < 8)) { focus = null; Focus(); }
            before = null; corner = -1; moving = false; Guides(); Tell();
        }

        void Live() { using (var dc = liveArt.RenderOpen()) live.Draw(dc); }

        static Point Straight(Point a, Point b) { var v = b - a; double len = v.Length, turn = Math.Round(Math.Atan2(v.Y, v.X) / (Math.PI / 4)) * Math.PI / 4; return a + new Vector(Math.Cos(turn) * len, Math.Sin(turn) * len); }
        static Point Even(Point a, Point b) { var v = b - a; double n = Math.Max(Math.Abs(v.X), Math.Abs(v.Y)); return new Point(a.X + (v.X < 0 ? -n : n), a.Y + (v.Y < 0 ? -n : n)); }

        double Rubber { get { return Math.Max(8, Set.N("tools.width") * 2); } }
        void Rub(Point p)
        {
            foreach (var m in marks.ToList())
            {
                var left = m.Rubbed(p, Rubber); if (left == null) continue;
                if (!erased) { Keep(); erased = true; }
                int i = marks.IndexOf(m); marks.RemoveAt(i); marks.InsertRange(i, left);
            }
            Sync(false);
        }

        // -------------------------------------------------------------- text

        void Begin(Point p, Mark old)
        {
            var m = old ?? New(Kind.Text); if (old == null) m.P.Add(new Point(p.X, p.Y - m.Size * 0.7)); before = old;
            if (old != null) { Keep(); marks.Remove(old); Sync(false); }
            live = null; selected = null; writing = m; had = Win.GetForegroundWindow();
            box = new TextBox { Text = m.Text, FontFamily = new FontFamily("Segoe UI Variable Display, Segoe UI"), FontWeight = FontWeights.SemiBold, FontSize = m.Size, Foreground = new SolidColorBrush(m.Color), CaretBrush = new SolidColorBrush(m.Color), Background = Brushes.Transparent,
                BorderThickness = new Thickness(0), Padding = new Thickness(-2, 0, 0, 0), AcceptsReturn = false, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top, MinWidth = 12, Margin = new Thickness(m.P[0].X, m.P[0].Y, 0, 0), ContextMenu = null, FocusVisualStyle = null };
            box.PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape) { e.Handled = true; Write(true); }
                else if (e.Key == Key.Return) { e.Handled = true; if ((Keyboard.Modifiers & ModifierKeys.Shift) != 0) { int at = box.SelectionStart; box.SelectedText = "\n"; box.SelectionLength = 0; box.SelectionStart = at + 1; } else Write(true); }
            };
            scene.Children.Add(box); Ink.Typing(true); Ink.Activate(); Win.SetForegroundWindow(Ink.Handle); box.Focus(); box.SelectionStart = box.Text.Length; Tell();
        }
        Mark writing;

        void Write(bool keep)
        {
            if (box == null) return; var b = box; box = null; var m = writing.Copy(); m.Text = b.Text.TrimEnd(); scene.Children.Remove(b); Ink.Typing(false);
            if (had != IntPtr.Zero && Win.GetForegroundWindow() == Ink.Handle) Win.SetForegroundWindow(had); // the keyboard goes back to where it was
            if (!keep || m.Text.Length == 0) { Tell(); return; }
            m.Fades = Set.On("tools.temporary"); m.Born = DateTime.UtcNow; if (before == null) Keep(); before = null; marks.Add(m); Sync(true); if (m.Fades) fade.Start(); Tell();
        }

        // -------------------------------------------------------------- what only who records sees: handles, the eraser's size

        static Point[] Corners(Rect r) { double x = r.X + r.Width / 2, y = r.Y + r.Height / 2; return new[] { r.TopLeft, new Point(x, r.Top), r.TopRight, new Point(r.Right, y), r.BottomRight, new Point(x, r.Bottom), r.BottomLeft, new Point(r.Left, y) }; }
        Rect Frame { get { var r = selected.Bounds; r.Inflate(5, 5); return r; } }
        int Corner(Point p) { var c = Corners(Frame); for (int i = 0; i < 8; i++) if ((c[i] - p).Length <= 11) return i; return -1; }

        static Rect Stretched(Rect r, int c, Vector v)
        {
            double l = r.Left, t = r.Top, rt = r.Right, b = r.Bottom;
            if (c == 0 || c == 6 || c == 7) l = Math.Min(rt - 4, l + v.X); if (c == 2 || c == 3 || c == 4) rt = Math.Max(l + 4, rt + v.X);
            if (c == 0 || c == 1 || c == 2) t = Math.Min(b - 4, t + v.Y); if (c == 4 || c == 5 || c == 6) b = Math.Max(t + 4, b + v.Y);
            return new Rect(l, t, rt - l, b - t);
        }

        public Func<IEnumerable<Rect>> Covers; // their frames, while they are being placed

        void Guides()
        {
            using (var dc = guideArt.RenderOpen())
            {
                var line = new Pen(new SolidColorBrush(Set.C("look.accent")), 1.6); var under = new Pen(new SolidColorBrush(Color.FromArgb(120, 0, 0, 0)), 3.2); var dash = new Pen(line.Brush, 1.6) { DashStyle = new DashStyle(new double[] { 4, 3 }, 0) };
                Action<Rect> frame = r => { dc.DrawRoundedRectangle(null, under, r, 4, 4); dc.DrawRoundedRectangle(null, dash, r, 4, 4); };
                if (tool == Tool.Select)
                {
                    var over = selected == null || !down ? marks.LastOrDefault(m => m.Hit(last, 6)) : null;
                    if (over != null && over != selected && Ink.Root.IsMouseOver) { var r = over.Bounds; r.Inflate(5, 5); dc.PushOpacity(0.55); frame(r); dc.Pop(); }
                    if (selected != null) { frame(Frame); foreach (var c in Corners(Frame)) { dc.DrawEllipse(Brushes.White, under, c, 5, 5); dc.DrawEllipse(Brushes.White, line, c, 5, 5); } }
                }
                if (tool == Tool.Eraser && (Ink.Root.IsMouseOver || down)) { dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(50, 255, 255, 255)), under, last, Rubber, Rubber); dc.DrawEllipse(null, new Pen(Brushes.White, 1.6), last, Rubber, Rubber); }
                if (tool == Tool.Cover && Covers != null) foreach (var r in Covers()) frame(r);
                if (tool == Tool.Focus && focus != null) frame(focus.Value);
            }
        }
        public void Reframe() { Guides(); }

        // -------------------------------------------------------------- focus: the rest gets dark

        Rect? focus;
        public bool Focused { get { return focus != null; } }
        public void Refocus() { Focus(); Guides(); }
        public void Unfocus() { focus = null; Focus(); Guides(); Tell(); }

        void Focus()
        {
            using (var dc = focusArt.RenderOpen())
            {
                if (focus == null) return; var r = focus.Value; var all = new Rect(-20000, -20000, 40000, 40000); bool round = Set.S("focus.shape") == "round";
                double dim = Set.N("focus.dim") / 100; int n = Set.On("focus.soft") ? 14 : 1; double kept = 1;
                // The soft edge: thin rings, one over the other, that together make the darkness asked for.
                for (int i = 0; i < n; i++)
                {
                    var hole = r; double grow = n == 1 ? 0 : (i - n / 2.0) * 3; if (hole.Width + grow * 2 < 2 || hole.Height + grow * 2 < 2) grow = 0; hole.Inflate(grow, grow);
                    double target = 1 - dim * (i + 1) / n, a = 1 - target / kept; kept = target;
                    Geometry g = round ? (Geometry)new EllipseGeometry(hole) : new RectangleGeometry(hole, 14, 14);
                    var cut = new GeometryGroup { FillRule = FillRule.EvenOdd }; cut.Children.Add(new RectangleGeometry(all)); cut.Children.Add(g); cut.Freeze();
                    dc.DrawGeometry(new SolidColorBrush(Color.FromArgb((byte)Math.Round(a * 255), 0, 0, 0)), null, cut);
                }
            }
        }
    }
}
