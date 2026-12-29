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
            try { new WindowInteropHelper(w).EnsureHandle(); } finally { if (was != IntPtr.Zero) SetThreadDpiAwarenessContext(was); }
            w.Show();
        }

        [StructLayout(LayoutKind.Sequential)] struct Box { public int L, T, R, B; }
        [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h, out Box r);
        [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l);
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
            HwndSource.FromHwnd(new WindowInteropHelper(window).Handle).AddHook(Hook);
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
                        if (Math.Abs(window.ActualWidth * s - b.R) > 2 || Math.Abs(window.ActualHeight * s - b.B) > 2) SendMessage(h, 5, IntPtr.Zero, new IntPtr((b.B << 16) | b.R));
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
