using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Vitra.Capture
{
    /// <summary>What the capture tools need from Windows.</summary>
    static class Win
    {
        [StructLayout(LayoutKind.Sequential)] public struct Box { public int L, T, R, B; public int W { get { return R - L; } } public int H { get { return B - T; } } public Box(int l, int t, int r, int b) { L = l; T = t; R = r; B = b; } }
        [StructLayout(LayoutKind.Sequential)] public struct Spot { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)] public struct Monitor { public int Size; public Box All, Work; public int Flags; }
        [StructLayout(LayoutKind.Sequential)] struct Margins { public int L, R, T, B; }
        [StructLayout(LayoutKind.Sequential)] public struct RawDevice { public ushort Page, Usage; public int Flags; public IntPtr Target; }

        [DllImport("user32.dll")] public static extern IntPtr SetThreadDpiAwarenessContext(IntPtr v);
        [DllImport("user32.dll")] public static extern bool SetWindowDisplayAffinity(IntPtr h, uint a);
        [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll")] public static extern int SetWindowLong(IntPtr h, int i, int v);
        [DllImport("user32.dll")] static extern bool SetLayeredWindowAttributes(IntPtr h, uint key, byte alpha, uint flags);
        [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int c, uint flags);
        [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int how);
        [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll")] public static extern IntPtr GetTopWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern IntPtr GetWindow(IntPtr h, int which);
        public delegate void Happened(IntPtr hook, uint what, IntPtr h, int part, int child, uint thread, uint time);
        [DllImport("user32.dll")] public static extern IntPtr SetWinEventHook(uint from, uint to, IntPtr module, Happened call, uint process, uint thread, uint flags);
        [DllImport("user32.dll")] public static extern bool UnhookWinEvent(IntPtr hook);
        [DllImport("user32.dll")] public static extern IntPtr BeginDeferWindowPos(int n);
        [DllImport("user32.dll")] public static extern IntPtr DeferWindowPos(IntPtr all, IntPtr h, IntPtr after, int x, int y, int w, int t, uint flags);
        [DllImport("user32.dll")] public static extern bool EndDeferWindowPos(IntPtr all);
        [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out Box r);
        [DllImport("user32.dll")] public static extern bool GetCursorPos(out Spot p);
        [DllImport("user32.dll")] public static extern IntPtr MonitorFromPoint(Spot p, int flags);
        [DllImport("user32.dll")] public static extern IntPtr MonitorFromRect(ref Box r, int flags);
        [DllImport("user32.dll")] public static extern bool GetMonitorInfo(IntPtr m, ref Monitor i);
        [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr m, int kind, out uint x, out uint y);
        [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(Spot p);
        [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string c, string t);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindowEx(IntPtr up, IntPtr after, string c, string t);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder s, int n);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern uint RegisterWindowMessage(string s);
        [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] public static extern bool ChangeWindowMessageFilterEx(IntPtr h, uint m, uint how, IntPtr info);
        [DllImport("user32.dll")] public static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint key);
        [DllImport("user32.dll")] public static extern bool UnregisterHotKey(IntPtr h, int id);
        [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int k);
        [DllImport("user32.dll")] public static extern int GetDoubleClickTime();
        [DllImport("user32.dll")] public static extern uint GetClipboardSequenceNumber();
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetKeyNameText(int l, StringBuilder s, int n);
        [DllImport("user32.dll")] public static extern uint MapVirtualKey(uint k, uint kind);
        [DllImport("user32.dll")] public static extern bool RegisterRawInputDevices(RawDevice[] d, int n, int size);
        [DllImport("user32.dll")] public static extern int GetRawInputData(IntPtr h, uint cmd, byte[] data, ref int size, int head);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr CreateWindowEx(int ex, string c, string t, uint s, int x, int y, int w, int h, IntPtr p, IntPtr m, IntPtr i, IntPtr l);
        [DllImport("user32.dll")] public static extern bool DestroyWindow(IntPtr h);
        [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h, IntPtr dc, uint flags);
        [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr h);
        [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr h, IntPtr dc);
        [DllImport("gdi32.dll")] public static extern bool StretchBlt(IntPtr d, int x, int y, int w, int h, IntPtr s, int a, int b, int c, int e, int op);
        [DllImport("gdi32.dll")] public static extern bool BitBlt(IntPtr d, int x, int y, int w, int h, IntPtr s, int a, int b, int op);
        [DllImport("gdi32.dll")] public static extern int SetStretchBltMode(IntPtr d, int m);
        [DllImport("gdi32.dll")] public static extern uint GetPixel(IntPtr dc, int x, int y);
        [DllImport("dwmapi.dll")] static extern int DwmExtendFrameIntoClientArea(IntPtr h, ref Margins m);
        [DllImport("magnification.dll")] public static extern bool MagInitialize();
        [DllImport("magnification.dll")] public static extern bool MagSetWindowSource(IntPtr h, Box r);
        [DllImport("magnification.dll")] public static extern bool MagSetWindowTransform(IntPtr h, float[] m);
        [DllImport("magnification.dll")] public static extern bool MagSetWindowFilterList(IntPtr h, uint mode, int n, IntPtr[] l);

        public const int Transparent = 0x20, Layered = 0x80000, Tool = 0x80, NoActivate = 0x8000000;
        public static readonly IntPtr Top = new IntPtr(-1);
        public const uint KeepSize = 1, KeepPlace = 2, KeepOrder = 4, Quiet = 0x10;

        /// <summary>Everything here is in the pixels of the screen, whatever the scale of each monitor.</summary>
        public static void Pixels() { SetThreadDpiAwarenessContext(new IntPtr(-4)); }

        public static void Style(IntPtr h, int add, int remove = 0) { SetWindowLong(h, -20, GetWindowLong(h, -20) & ~remove | add); }

        /// <summary>A window drawn by the graphics card with what is behind it showing through.</summary>
        public static void See(IntPtr h)
        {
            Style(h, Layered | Tool | NoActivate); SetLayeredWindowAttributes(h, 0, 255, 2);
            var m = new Margins { L = -1, R = -1, T = -1, B = -1 }; DwmExtendFrameIntoClientArea(h, ref m);
        }

        /// <summary>Seen by who is here, and by no recording, screenshot or call.</summary>
        public static bool Secret(IntPtr h) { return Environment.GetEnvironmentVariable("VITRA_CAPTURE_SHOW") == "1" || SetWindowDisplayAffinity(h, 0x11); }

        public static Monitor At(Box r, out double scale)
        {
            var m = MonitorFromRect(ref r, 2); var i = new Monitor { Size = 40 }; GetMonitorInfo(m, ref i);
            uint x, y; scale = GetDpiForMonitor(m, 0, out x, out y) == 0 ? x / 96.0 : 1; return i;
        }
    }
}
