using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Vitra
{
    /// <summary>A setting of Windows itself, read again each time so that both sides stay in step.</summary>
    public sealed class WindowsSetting
    {
        public Words Name, Hint;
        public Func<bool> Get;
        public Action<bool> Set;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, string l, uint f, uint t, out IntPtr r);
        [DllImport("shell32.dll")] static extern IntPtr SHAppBarMessage(uint m, ref AppBar d);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string c, string t);
        [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] static extern bool SystemParametersInfo(uint a, uint p, ref AnimationInfo i, uint f);
        [StructLayout(LayoutKind.Sequential)]
        struct AppBar { public int cb; public IntPtr hwnd; public uint msg, edge; public int l, t, r, b; public IntPtr state; }
        [StructLayout(LayoutKind.Sequential)]
        struct AnimationInfo { public uint size; public int on; }

        const string Colors = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
        const string Taskbar = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";

        static bool Flag(string path, string name, bool usual)
        {
            using (var k = Registry.CurrentUser.OpenSubKey(path)) return k == null ? usual : Convert.ToInt32(k.GetValue(name, usual ? 1 : 0)) != 0;
        }

        const string Kept = @"Software\Vitra\Windows", Hiding = "(autohide)", Animating = "(animation)";

        static int? Number(string path, string name)
        {
            using (var k = Registry.CurrentUser.OpenSubKey(path)) { object v = k == null ? null : k.GetValue(name); return v is int ? (int?)(int)v : null; }
        }

        /// <summary>What was in Windows before Vitra changed it, kept for who removes Vitra to have it back (the dock does it too). Changed by the person since, it is theirs.</summary>
        static void WillChange(string path, string name, int? now, int to)
        {
            if (now == to) return;
            using (var k = Registry.CurrentUser.CreateSubKey(Kept + "\\" + name))
            {
                object ours = k.GetValue("Now");
                if (!(ours is int) || (int)ours != now) { if (now == null) k.DeleteValue("Was", false); else k.SetValue("Was", now.Value, RegistryValueKind.DWord); if (path != null) k.SetValue("Key", path); }
                k.SetValue("Now", to, RegistryValueKind.DWord);
            }
        }

        static bool HiddenNow { get { var d = Bar(); return ((long)SHAppBarMessage(4, ref d) & 1) != 0; } set { var d = Bar(); d.state = (IntPtr)(((long)SHAppBarMessage(4, ref d) & ~1L) | (value ? 1L : 0L)); SHAppBarMessage(10, ref d); } }

        // Explorer and every open window have to answer these, and a busy one takes its time: they are asked in a line
        // of their own, one after the other, and the center's window never waits for them.
        static readonly System.Collections.Concurrent.BlockingCollection<Action> line = Line(); static int sets; static volatile bool hidden, asked; static int asking;
        static System.Collections.Concurrent.BlockingCollection<Action> Line()
        {
            var all = new System.Collections.Concurrent.BlockingCollection<Action>();
            new System.Threading.Thread(() => { foreach (var a in all.GetConsumingEnumerable()) try { a(); } catch (Exception ex) { MuteFlow.Log.Error("Windows' settings", ex); } }) { IsBackground = true, Name = "Windows' settings" }.Start();
            return all;
        }

        static bool Hidden
        {
            get
            {
                // The first time, what Explorer wrote; then, what it says, as soon as it does.
                if (!asked) { using (var k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\StuckRects3")) { var b = k == null ? null : k.GetValue("Settings") as byte[]; hidden = b != null && b.Length > 8 && (b[8] & 1) != 0; } asked = true; }
                if (System.Threading.Interlocked.Exchange(ref asking, 1) == 0) line.Add(() => { try { bool h = HiddenNow; if (System.Threading.Volatile.Read(ref sets) == 0) hidden = h; } finally { asking = 0; } });
                return hidden;
            }
            set
            {
                asked = true; hidden = value; System.Threading.Interlocked.Increment(ref sets);
                line.Add(() => { try { WillChange(null, Hiding, HiddenNow ? 1 : 0, value ? 1 : 0); HiddenNow = value; } finally { System.Threading.Interlocked.Decrement(ref sets); } });
            }
        }
        static bool Animated { get { var i = new AnimationInfo { size = 8 }; SystemParametersInfo(0x48, 8, ref i, 0); return i.on != 0; } set { var i = new AnimationInfo { size = 8, on = value ? 1 : 0 }; SystemParametersInfo(0x49, 8, ref i, 3); } }

        /// <summary>Windows' own settings as they were, for a removal that leaves nothing.</summary>
        public static void GiveBack(string from = Kept)
        {
            using (var all = Registry.CurrentUser.OpenSubKey(from))
            {
                if (all == null) return;
                foreach (var name in all.GetSubKeyNames())
                    using (var k = all.OpenSubKey(name))
                    {
                        var now = k.GetValue("Now") as int?; var was = k.GetValue("Was") as int?; var path = k.GetValue("Key") as string;
                        if (name == Hiding) { if (was != null && (HiddenNow ? 1 : 0) == now) HiddenNow = was != 0; continue; }
                        if (name == Animating) { if (was != null && (Animated ? 1 : 0) == now) Animated = was != 0; continue; }
                        if (path == null || Number(path, name) != now) continue;
                        using (var w = Registry.CurrentUser.CreateSubKey(path)) if (was == null) w.DeleteValue(name, false); else w.SetValue(name, was.Value, RegistryValueKind.DWord);
                        // (The taskbar's edge is asked of the taskbar; at the bottom, when never set.)
                        if (name == "TaskbarLocation") PostMessage(FindWindow("Shell_TrayWnd", null), 0x5CA, (IntPtr)6, (IntPtr)(was ?? 3));
                    }
            }
            IntPtr r;
            foreach (var area in new[] { "TraySettings", "ImmersiveColorSet" }) SendMessageTimeout((IntPtr)0xFFFF, 0x1A, IntPtr.Zero, area, 2, 200, out r);
        }

        static void Put(string path, string name, bool on, string area)
        {
            WillChange(path, name, Number(path, name), on ? 1 : 0);
            using (var k = Registry.CurrentUser.CreateSubKey(path)) k.SetValue(name, on ? 1 : 0, RegistryValueKind.DWord);
            line.Add(() => { IntPtr r; SendMessageTimeout((IntPtr)0xFFFF, 0x1A, IntPtr.Zero, area, 2, 200, out r); });
        }

        // Vitra Default's: without transparency there is no glass, and its colors were chosen over the dark.
        // (The taskbar's own are the dock's options, that write them.) Written once, never at each start.
        static IEnumerable<WindowsSetting> Looks { get { return new[] { All[0], All[1], All[2], All[All.Count - 1] }; } }
        /// <summary>How they are now, for who undoes it: one letter for each.</summary>
        public static string Now() { return string.Concat(Looks.Select(w => w.Get() ? "1" : "0")); }
        public static void Put(string what) { int i = 0; foreach (var w in Looks) { if (i < what.Length && w.Get() != (what[i] == '1')) w.Set(what[i] == '1'); i++; } }
        public static void Official() { Put("1111"); }

        static AppBar Bar() { return new AppBar { cb = Marshal.SizeOf(typeof(AppBar)), hwnd = FindWindow("Shell_TrayWnd", null) }; }

        public static readonly List<WindowsSetting> All = new List<WindowsSetting>
        {
            new WindowsSetting { Name = new Words("Transparency effects", "Efeitos de transparência"),
                Hint = new Words("Without them, Windows blurs nothing: the taskbar, the island and the windows get solid colors", "Sem eles, o Windows não desfoca nada: a barra, a ilha e as janelas ficam com cor sólida"),
                Get = () => Flag(Colors, "EnableTransparency", true), Set = v => Put(Colors, "EnableTransparency", v, "ImmersiveColorSet") },
            new WindowsSetting { Name = new Words("Dark mode in apps", "Modo escuro nos aplicativos"),
                Get = () => !Flag(Colors, "AppsUseLightTheme", true), Set = v => Put(Colors, "AppsUseLightTheme", !v, "ImmersiveColorSet") },
            new WindowsSetting { Name = new Words("Dark mode in Windows", "Modo escuro no Windows"), Hint = new Words("Taskbar, Start menu and panels", "Barra de tarefas, menu Iniciar e painéis"),
                Get = () => !Flag(Colors, "SystemUsesLightTheme", true), Set = v => Put(Colors, "SystemUsesLightTheme", !v, "ImmersiveColorSet") },
            new WindowsSetting { Name = new Words("Hide the taskbar automatically", "Ocultar a barra de tarefas automaticamente"),
                Hint = new Words("The taskbar follows it, unless its own page says otherwise", "A barra acompanha, a não ser que a página dela diga o contrário"),
                Get = () => Hidden, Set = v => Hidden = v },
            new WindowsSetting { Name = new Words("Taskbar icons in the center", "Ícones da barra no centro"),
                Get = () => Flag(Taskbar, "TaskbarAl", true), Set = v => Put(Taskbar, "TaskbarAl", v, "TraySettings") },
            new WindowsSetting { Name = new Words("Taskbar on every monitor", "Barra de tarefas em todos os monitores"),
                Get = () => Flag(Taskbar, "MMTaskbarEnabled", false), Set = v => Put(Taskbar, "MMTaskbarEnabled", v, "TraySettings") },
            new WindowsSetting { Name = new Words("Animate windows when minimizing and maximizing", "Animar janelas ao minimizar e maximizar"),
                Hint = new Words("Windows' own switch. Vitra's animations respect it if set to", "A chave do próprio Windows. As animações do Vitra a respeitam se configuradas assim"),
                Get = () => Animated, Set = v => { WillChange(null, Animating, Animated ? 1 : 0, v ? 1 : 0); Animated = v; } },
        };
    }
}
