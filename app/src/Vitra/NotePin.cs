using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using MuteFlow;
using MuteFlow.Interop;

namespace Vitra
{
    /// <summary>
    /// A pin on the title bar of Windows' Notepad: pinned, its window stays above the others, at a note's size, until
    /// unpinned. Notepad itself isn't touched: the pin is a small window of ours that follows it.
    /// </summary>
    public sealed class NotePin : IDisposable
    {
        const uint LocationChange = 0x800B, Destroy = 0x8001;
        const int NoteSize = 340;

        readonly Dictionary<IntPtr, Pin> pins = new Dictionary<IntPtr, Pin>();
        readonly Dictionary<uint, IntPtr> hooks = new Dictionary<uint, IntPtr>();
        readonly Native.WinEventDelegate moved;

        public static bool On { get { return Store.App("notes.pin") != "0"; } }

        public NotePin()
        {
            moved = (h, e, w, o, c, t, tm) =>
            {
                Pin p;
                if (o != 0 || c != 0 || !pins.TryGetValue(w, out p)) return;
                if (e == Destroy) Forget(w); else p.Follow();
            };
            // The ones left pinned.
            EnumWindows((w, l) => { if (IsNotepad(w) && IsTop(w)) Of(w).Follow(); return true; }, IntPtr.Zero);
            Front(Native.GetForegroundWindow());
        }

        /// <summary>Another window is in front.</summary>
        public void Front(IntPtr w)
        {
            if (w != IntPtr.Zero && !pins.ContainsKey(w) && Native.ClassOf(w) == "Notepad")
            {
                // (It comes to the front before it's seen.)
                if (IsNotepad(w)) Of(w); else Later(w, 12);
            }
            foreach (var p in new List<Pin>(pins.Values)) if (IsWindow(p.Note)) p.Follow(); else Forget(p.Note);
        }

        void Later(IntPtr w, int times)
        {
            var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            t.Tick += delegate
            {
                t.Stop();
                if (!On || pins.ContainsKey(w) || !IsWindow(w)) return;
                if (IsNotepad(w)) Of(w); else if (times > 1) Later(w, times - 1);
            };
            t.Start();
        }

        Pin Of(IntPtr w)
        {
            uint pid;
            Native.GetWindowThreadProcessId(w, out pid);
            if (!hooks.ContainsKey(pid)) hooks[pid] = Native.SetWinEventHook(Destroy, LocationChange, IntPtr.Zero, moved, pid, 0, Native.WINEVENT_OUTOFCONTEXT);
            return pins[w] = new Pin(w);
        }

        void Forget(IntPtr w)
        {
            Pin p;
            if (!pins.TryGetValue(w, out p)) return;
            pins.Remove(w); p.Close();
            if (pins.Count > 0) return;
            foreach (var h in hooks.Values) Native.UnhookWinEvent(h);
            hooks.Clear();
        }

        public void Dispose() { foreach (var w in new List<IntPtr>(pins.Keys)) Forget(w); }

        static bool IsNotepad(IntPtr w)
        {
            if (Native.ClassOf(w) != "Notepad" || !Native.IsWindowVisible(w)) return false;
            uint pid;
            Native.GetWindowThreadProcessId(w, out pid);
            try { using (var p = Process.GetProcessById((int)pid)) return p.ProcessName.Equals("notepad", StringComparison.OrdinalIgnoreCase); }
            catch (ArgumentException) { return false; }
        }

        static bool IsTop(IntPtr w) { return (Native.GetWindowLongPtr(w, Native.GWL_EXSTYLE).ToInt64() & Native.WS_EX_TOPMOST) != 0; }

        sealed class Pin : Window
        {
            public readonly IntPtr Note;
            readonly Border face;
            IntPtr hwnd;
            // Its place before it became a note, and the size it was given as one.
            Native.RECT before; bool small, wasZoomed; int givenW, givenH;
            bool drawn;

            public Pin(IntPtr note)
            {
                Note = note;
                Title = "Vitra · " + Lang.T("Pin", "Fixar");
                WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; ResizeMode = ResizeMode.NoResize;
                ShowInTaskbar = false; ShowActivated = false; Width = 28; Height = 28; Left = -4000; Top = -4000; WindowStartupLocation = WindowStartupLocation.Manual;
                face = new Border { CornerRadius = new CornerRadius(8), Background = Theme.Brush("#01FFFFFF"), Cursor = Cursors.Hand };
                Content = face;
                face.MouseEnter += delegate { Paint(true); };
                face.MouseLeave += delegate { Paint(false); };
                face.MouseLeftButtonUp += delegate { if (IsTop(Note)) Unpin(); else PinIt(true); };
                face.MouseRightButtonUp += delegate { Menu(); };
                SourceInitialized += delegate
                {
                    hwnd = new WindowInteropHelper(this).Handle;
                    long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE).ToInt64();
                    Native.SetWindowLongPtr(hwnd, Native.GWL_EXSTYLE, new IntPtr(ex | Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE));
                    HwndSource.FromHwnd(hwnd).CompositionTarget.RenderMode = RenderMode.SoftwareOnly;
                };
                Paint(false);
                Topmost = true;
                Show();
                Follow();
            }

            void Paint(bool over)
            {
                bool on = IsTop(Note); drawn = on;
                face.Background = Theme.Brush(on ? (over ? "#FF5A9BFF" : "#FF3B82FF") : over ? "#40808898" : "#01FFFFFF");
                face.Child = Icons.Make(Shape, Theme.Brush(on ? "#FFFFFF" : "#8C95A8"), 14, 1.6);
                face.ToolTip = on ? Lang.T("Unpin", "Desafixar") : Lang.T("Pin above everything, like a note", "Fixar acima de tudo, como um post-it");
            }
            static readonly Geometry Shape = Geometry.Parse("M5.5,2.8 L10.5,2.8 L10,7 L12,9.2 L4,9.2 L6,7 Z M8,9.2 L8,13.4");

            void Menu()
            {
                var m = new ContextMenu { PlacementTarget = face };
                Action<string, Action> add = (text, act) => { var i = new MenuItem { Header = text }; i.Click += delegate { act(); }; m.Items.Add(i); };
                if (IsTop(Note)) add(Lang.T("Unpin", "Desafixar"), Unpin);
                else
                {
                    add(Lang.T("Pin like a note", "Fixar como post-it"), () => PinIt(true));
                    add(Lang.T("Pin at this size", "Fixar neste tamanho"), () => PinIt(false));
                }
                m.IsOpen = true;
            }

            void PinIt(bool asNote)
            {
                int x = 0, y = 0; uint keep = Native.SWP_NOMOVE | Native.SWP_NOSIZE;
                small = false;
                if (asNote)
                {
                    wasZoomed = IsZoomed(Note);
                    if (wasZoomed) ShowWindow(Note, 9);
                    Native.GetWindowRect(Note, out before);
                    double k = Scale();
                    int w = before.Right - before.Left, h = before.Bottom - before.Top;
                    givenW = Math.Min(w, (int)(NoteSize * k)); givenH = Math.Min(h, (int)(NoteSize * k));
                    small = wasZoomed || givenW < w || givenH < h;
                    // It shrinks towards its pin.
                    x = before.Right - givenW; y = before.Top; keep = 0;
                }
                Native.SetWindowPos(Note, Native.HWND_TOPMOST, x, y, givenW, givenH, keep | Native.SWP_NOACTIVATE);
                if (small)
                {
                    // (Notepad has a smallest size.)
                    Native.RECT r; Native.GetWindowRect(Note, out r); givenW = r.Right - r.Left; givenH = r.Bottom - r.Top;
                    if (r.Right != before.Right) Native.SetWindowPos(Note, IntPtr.Zero, before.Right - givenW, before.Top, 0, 0, Native.SWP_NOSIZE | Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
                }
                Paint(false); Follow();
            }

            void Unpin()
            {
                Native.RECT r; Native.GetWindowRect(Note, out r);
                // Back to the size it had, unless it was changed since.
                bool back = small && r.Right - r.Left == givenW && r.Bottom - r.Top == givenH;
                int w = before.Right - before.Left, h = before.Bottom - before.Top;
                Native.SetWindowPos(Note, Native.HWND_NOTOPMOST, back ? Math.Max(r.Right - w, Area(r).Left) : 0, back ? r.Top : 0, w, h, (back ? 0 : Native.SWP_NOMOVE | Native.SWP_NOSIZE) | Native.SWP_NOACTIVATE);
                if (back && wasZoomed) ShowWindow(Note, 3);
                small = false;
                Paint(false); Follow();
            }

            static Native.RECT Area(Native.RECT r)
            {
                var mi = new Native.MONITORINFO { cbSize = Marshal.SizeOf(typeof(Native.MONITORINFO)) };
                Native.GetMonitorInfo(Native.MonitorFromRect(ref r, Native.MONITOR_DEFAULTTONEAREST), ref mi);
                return mi.rcWork;
            }

            double Scale() { return Math.Max(96, GetDpiForWindow(Note)) / 96.0; }

            /// <summary>Beside the title bar's buttons; seen while Notepad is in front, or pinned.</summary>
            public void Follow()
            {
                if (hwnd == IntPtr.Zero) return;
                bool top = IsTop(Note);
                if (top != drawn) Paint(false);
                bool seen = Native.IsWindowVisible(Note) && !Native.IsIconic(Note) && !Native.IsCloaked(Note) && (top || Native.GetForegroundWindow() == Note);
                if (!seen) { Native.SetWindowPos(hwnd, IntPtr.Zero, 0, 0, 0, 0, 0x80 | Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOZORDER | Native.SWP_NOACTIVATE); return; }
                Native.RECT r;
                if (DwmGetWindowAttribute(Note, 9, out r, 16) != 0) Native.GetWindowRect(Note, out r);
                double k = Scale();
                int s = (int)Math.Round(28 * k);
                Native.SetWindowPos(hwnd, Native.HWND_TOPMOST, r.Right - (int)(3 * 46 * k) - s - (int)(6 * k), r.Top + (int)(7 * k), s, s, 0x40 | Native.SWP_NOACTIVATE);
            }
        }

        delegate bool Each(IntPtr w, IntPtr l);
        [DllImport("user32.dll")] static extern bool EnumWindows(Each e, IntPtr l);
        [DllImport("user32.dll")] static extern bool IsWindow(IntPtr w);
        [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr w);
        [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr w, int how);
        [DllImport("user32.dll")] static extern int GetDpiForWindow(IntPtr w);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr w, int attr, out Native.RECT value, int size);
    }
}
