using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

namespace Vitra
{
    /// <summary>
    /// A title bar drawn by the window, and worked by Windows: it is told which parts are the title and which is the
    /// maximize button. So a maximized window comes down when it is dragged, goes to the other monitors, snaps to the
    /// edges, and shows the layouts over the button, all as in any other window.
    /// </summary>
    sealed class TitleBar
    {
        [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
        /// <summary>
        /// Shows a window that is drawn for the scale of the monitor where it is, and again when it goes to another one.
        /// The process is PowerShell's, that only knows the main monitor's scale: this is said for this window alone.
        /// </summary>
        public static void ShowSharp(Window w)
        {
            IntPtr was = SetThreadDpiAwarenessContext(new IntPtr(-4));
            Truthful(w.Dispatcher);
            try { new WindowInteropHelper(w).EnsureHandle(); } finally { if (was != IntPtr.Zero) SetThreadDpiAwarenessContext(was); }
            w.Show();
        }

        static bool truthful;
        /// <summary>
        /// WPF also asks Windows where the mouse is by itself, whenever something under it moves or changes, and not inside a
        /// message of the window: there the answer is in the main monitor's scale. On a monitor with another one, the mouse
        /// seemed to be somewhere else until it moved again: the button lost its light and the hand turned into an arrow.
        /// Those questions are the work of priority Input and, while something is moving on the screen, of a timer of WPF's
        /// input. Only for them the answer is asked in real pixels.
        /// </summary>
        static void Truthful(System.Windows.Threading.Dispatcher d)
        {
            if (truthful) return; truthful = true;
            var open = new System.Collections.Generic.Stack<Tuple<System.Windows.Threading.DispatcherOperation, IntPtr>>();
            d.Hooks.OperationStarted += (s, e) =>
            {
                if (e.Operation.Priority != System.Windows.Threading.DispatcherPriority.Input && !Asks(e.Operation)) return;
                open.Push(Tuple.Create(e.Operation, SetThreadDpiAwarenessContext(new IntPtr(-4))));
            };
            System.Windows.Threading.DispatcherHookEventHandler end = (s, e) =>
            {
                if (open.Count == 0 || open.Peek().Item1 != e.Operation) return;
                var was = open.Pop().Item2; if (was != IntPtr.Zero) SetThreadDpiAwarenessContext(was);
            };
            d.Hooks.OperationCompleted += end; d.Hooks.OperationAborted += end;
        }

        const System.Reflection.BindingFlags Inside = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
        static readonly System.Reflection.FieldInfo work = typeof(System.Windows.Threading.DispatcherOperation).GetField("_method", Inside), clock = typeof(System.Windows.Input.InputManager).GetField("_inputTimer", Inside);
        /// <summary>Whether this is that timer. (Only looked at: in a Windows without it, nothing changes.)</summary>
        static bool Asks(System.Windows.Threading.DispatcherOperation o)
        {
            if (work == null || clock == null) return false;
            var m = work.GetValue(o) as Delegate; if (m == null || !(m.Target is System.Windows.Threading.DispatcherTimer)) return false;
            return m.Target == clock.GetValue(System.Windows.Input.InputManager.Current);
        }

        [StructLayout(LayoutKind.Sequential)] struct Box { public int L, T, R, B; }
        [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h, out Box r);
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
        [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")] static extern IntPtr GetLong(IntPtr h, int i);
        [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")] static extern IntPtr SetLong(IntPtr h, int i, IntPtr v);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, int flags);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr h, int flags);
        [DllImport("shell32.dll")] static extern IntPtr SHAppBarMessage(int m, ref AppBar d);
        [StructLayout(LayoutKind.Sequential)] struct AppBar { public int Size; public IntPtr Window; public int Callback, Edge; public Box Rect; public IntPtr Param; }
        [StructLayout(LayoutKind.Sequential)] struct Screen { public int Size; public Box All, Work; public int Flags; }
        [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr m, ref Screen i);
        const int Caption = 2, MaxButton = 9;
        [StructLayout(LayoutKind.Sequential)] struct Track { public int Size, Flags; public IntPtr Window; public int Hover; }
        [DllImport("user32.dll")] static extern bool TrackMouseEvent(ref Track t);

        readonly Window window; readonly double border;
        /// <summary>What drags the window, the maximize button, and how it looks with the mouse over it.</summary>
        public FrameworkElement[] Handles = new FrameworkElement[0]; public FrameworkElement Maximize; public Action<bool> Hover;
        bool over, down;

        /// <summary>To be called when the window has its handle: after WindowChrome's own hook, so that this one is asked first.</summary>
        public TitleBar(Window window, double border)
        {
            this.window = window; this.border = border;
            var h = new WindowInteropHelper(window).Handle; HwndSource.FromHwnd(h).AddHook(Hook);
            SetLong(h, -16, Styled(GetLong(h, -16))); SetWindowPos(h, IntPtr.Zero, 0, 0, 0, 0, 0x37); // the frame is worked out again
        }

        /// <summary>
        /// Without a title in its style, Windows takes a maximized window for a film or a game in full screen: it covers the
        /// taskbar, that doesn't come even when it hides by itself. The menu's part would bring Windows' own buttons.
        /// </summary>
        static IntPtr Styled(IntPtr style) { return new IntPtr(style.ToInt64() & ~0x80000L | 0xC00000L); }

        /// <summary>A bar that hides needs its edge of the screen free, to know that the mouse got there.</summary>
        static void LeaveEdges(IntPtr h, IntPtr at)
        {
            var s = new Screen { Size = Marshal.SizeOf(typeof(Screen)) }; if (!GetMonitorInfo(MonitorFromWindow(h, 2), ref s)) return;
            var r = (Box)Marshal.PtrToStructure(at, typeof(Box)); bool any = false;
            for (int edge = 0; edge < 4; edge++)
            {
                var d = new AppBar { Size = Marshal.SizeOf(typeof(AppBar)), Edge = edge, Rect = s.All };
                if (SHAppBarMessage(11, ref d) == IntPtr.Zero) continue; // ABM_GETAUTOHIDEBAREX
                any = true;
                if (edge == 0) r.L = Math.Max(r.L, s.All.L + 2); else if (edge == 1) r.T = Math.Max(r.T, s.All.T + 2); else if (edge == 2) r.R = Math.Min(r.R, s.All.R - 2); else r.B = Math.Min(r.B, s.All.B - 2);
            }
            if (any) Marshal.StructureToPtr(r, at, false);
        }

        int Part(IntPtr at)
        {
            long l = at.ToInt64(); var p = window.PointFromScreen(new Point((short)(l & 0xFFFF), (short)((l >> 16) & 0xFFFF)));
            if (window.WindowState == WindowState.Normal && (p.X < border || p.Y < border || p.X >= window.ActualWidth - border || p.Y >= window.ActualHeight - border)) return 0;
            for (var v = window.InputHitTest(p) as DependencyObject; v != null; v = VisualTreeHelper.GetParent(v))
            {
                if (v == Maximize) return MaxButton;
                if (Array.IndexOf(Handles, v) >= 0) return Caption;
                if (!(v is Visual)) return 0;
            }
            return 0;
        }

        void Over(bool now) { if (now == over) return; over = now; if (!now) down = false; if (Hover != null) Hover(now); }

        IntPtr Hook(IntPtr h, int msg, IntPtr w, IntPtr l, ref bool handled)
        {
            switch (msg)
            {
                case 0x007C: // WM_STYLECHANGING: WPF writes the style again when the window changes state
                    if ((int)w.ToInt64() == -16) Marshal.WriteInt32(l, 4, (int)Styled(new IntPtr(Marshal.ReadInt32(l, 4))).ToInt64());
                    break;
                case 0x0083: // WM_NCCALCSIZE
                    if (w == IntPtr.Zero || !IsZoomed(h)) break;
                    LeaveEdges(h, l); handled = true; return IntPtr.Zero;
                case 0x0084: // WM_NCHITTEST
                    int part = Part(l); if (part != MaxButton) Over(false);
                    if (part == 0) break;
                    handled = true; return new IntPtr(part);
                case 0x00A0: // WM_NCMOUSEMOVE
                    if (w.ToInt32() != MaxButton) { Over(false); break; }
                    if (!over) { var t = new Track { Size = Marshal.SizeOf(typeof(Track)), Flags = 0x12, Window = h }; TrackMouseEvent(ref t); }
                    Over(true); break;
                case 0x02E0: case 0x0232: // WM_DPICHANGED, WM_EXITSIZEMOVE: in the middle of a change of scale, WPF may keep the size of before
                    window.Dispatcher.BeginInvoke(new Action(() =>
                    {
                        Box b; if (window.WindowState == WindowState.Minimized || !GetClientRect(h, out b)) return;
                        double s = HwndSource.FromHwnd(h).CompositionTarget.TransformToDevice.M11;
                        if (Math.Abs(window.ActualWidth * s - b.R) > 2 || Math.Abs(window.ActualHeight * s - b.B) > 2) SendMessage(h, 5, new IntPtr(IsZoomed(h) ? 2 : 0), new IntPtr((b.B << 16) | b.R));
                    }), System.Windows.Threading.DispatcherPriority.Background);
                    break;
                case 0x02A2: Over(false); break; // WM_NCMOUSELEAVE
                case 0x00A1: case 0x00A3: // WM_NCLBUTTONDOWN, WM_NCLBUTTONDBLCLK: Windows would draw its own button
                    if (w.ToInt32() == MaxButton) { down = true; handled = true; }
                    break;
                case 0x00A2: // WM_NCLBUTTONUP
                    if (w.ToInt32() != MaxButton) break;
                    handled = true; if (down) Toggle(); down = false; break;
            }
            return IntPtr.Zero;
        }

        public void Toggle() { if (window.WindowState == WindowState.Maximized) SystemCommands.RestoreWindow(window); else SystemCommands.MaximizeWindow(window); }
    }
}
