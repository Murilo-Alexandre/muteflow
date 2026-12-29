using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Vitra
{
    /// <summary>
    /// The app runs inside Windows PowerShell, so the taskbar would show it with that name and icon.
    /// This gives its windows and its shortcut an identity of their own.
    /// </summary>
    public static class Identity
    {
        public const string Id = "Vitra.App";
        [StructLayout(LayoutKind.Sequential, Pack = 4)] struct Key { public Guid Set; public int Id; public Key(string g, int i) { Set = new Guid(g); Id = i; } }
        [StructLayout(LayoutKind.Sequential)] struct Value { public short Type; short a, b, c; public IntPtr P; IntPtr d; }
        [ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        interface IProps { void Count(out uint n); void At(uint i, out Key k); void Get(ref Key k, out Value v); void Set(ref Key k, ref Value v); void Commit(); }
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern int SetCurrentProcessExplicitAppUserModelID(string id);
        [DllImport("shell32.dll")] static extern int SHGetPropertyStoreForWindow(IntPtr h, ref Guid g, [MarshalAs(UnmanagedType.Interface)] out IProps p);
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern int SHGetPropertyStoreFromParsingName(string path, IntPtr bind, int flags, ref Guid g, [MarshalAs(UnmanagedType.Interface)] out IProps p);

        const string Model = "9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3";

        static void Put(IProps p, int id, string s)
        {
            var k = new Key(Model, id); var v = new Value { Type = 31, P = Marshal.StringToCoTaskMemUni(s) };
            try { p.Set(ref k, ref v); } finally { Marshal.FreeCoTaskMem(v.P); }
        }

        public static void Process() { try { SetCurrentProcessExplicitAppUserModelID(Id); } catch (Exception ex) { MuteFlow.Log.Error("Identity", ex); } }

        /// <summary>The name, the icon and what a pinned button opens.</summary>
        public static void Window(Window w)
        {
            w.SourceInitialized += delegate
            {
                try
                {
                    string home = Environment.GetEnvironmentVariable("VITRA_ROOT") ?? Environment.GetEnvironmentVariable("VITRA_HOME") ?? ""; var g = typeof(IProps).GUID; IProps p;
                    if (!File.Exists(Path.Combine(home, "Vitra.vbs")) || SHGetPropertyStoreForWindow(new WindowInteropHelper(w).Handle, ref g, out p) != 0) return;
                    Put(p, 2, "wscript.exe \"" + Path.Combine(home, "Vitra.vbs") + "\""); Put(p, 3, Path.Combine(home, "Vitra.ico") + ",0"); Put(p, 4, "Vitra"); Put(p, 5, Id);
                    Marshal.ReleaseComObject(p);
                }
                catch (Exception ex) { MuteFlow.Log.Error("Identity", ex); }
            };
        }

        public static int Shortcut(string path)
        {
            var g = typeof(IProps).GUID; IProps p; int r = SHGetPropertyStoreFromParsingName(path, IntPtr.Zero, 2, ref g, out p); if (r != 0) return r;
            Put(p, 5, Id); p.Commit(); Marshal.ReleaseComObject(p); return 0;
        }
    }
}
