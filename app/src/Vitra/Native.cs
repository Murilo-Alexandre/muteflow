using System;
using System.Collections.Generic;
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

        static void Put(string path, string name, bool on, string area)
        {
            using (var k = Registry.CurrentUser.CreateSubKey(path)) k.SetValue(name, on ? 1 : 0, RegistryValueKind.DWord);
            IntPtr r;
            SendMessageTimeout((IntPtr)0xFFFF, 0x1A, IntPtr.Zero, area, 2, 200, out r);
        }

        static AppBar Bar() { return new AppBar { cb = Marshal.SizeOf(typeof(AppBar)), hwnd = FindWindow("Shell_TrayWnd", null) }; }

        public static readonly List<WindowsSetting> All = new List<WindowsSetting>
        {
            new WindowsSetting { Name = new Words("Transparency effects", "Efeitos de transparência"),
                Hint = new Words("Without them, Windows blurs nothing: the dock, the island and the windows get solid colors", "Sem eles, o Windows não desfoca nada: a dock, a ilha e as janelas ficam com cor sólida"),
                Get = () => Flag(Colors, "EnableTransparency", true), Set = v => Put(Colors, "EnableTransparency", v, "ImmersiveColorSet") },
            new WindowsSetting { Name = new Words("Dark mode in apps", "Modo escuro nos aplicativos"),
                Get = () => !Flag(Colors, "AppsUseLightTheme", true), Set = v => Put(Colors, "AppsUseLightTheme", !v, "ImmersiveColorSet") },
            new WindowsSetting { Name = new Words("Dark mode in Windows", "Modo escuro no Windows"), Hint = new Words("Taskbar, Start menu and panels", "Barra de tarefas, menu Iniciar e painéis"),
                Get = () => !Flag(Colors, "SystemUsesLightTheme", true), Set = v => Put(Colors, "SystemUsesLightTheme", !v, "ImmersiveColorSet") },
            new WindowsSetting { Name = new Words("Hide the taskbar automatically", "Ocultar a barra de tarefas automaticamente"),
                Hint = new Words("The dock follows it, unless its own page says otherwise", "A dock acompanha, a não ser que a página dela diga o contrário"),
                Get = () => { var d = Bar(); return ((long)SHAppBarMessage(4, ref d) & 1) != 0; },
                Set = v => { var d = Bar(); d.state = (IntPtr)(((long)SHAppBarMessage(4, ref d) & ~1L) | (v ? 1L : 0L)); SHAppBarMessage(10, ref d); } },
            new WindowsSetting { Name = new Words("Taskbar icons in the center", "Ícones da barra no centro"),
                Get = () => Flag(Taskbar, "TaskbarAl", true), Set = v => Put(Taskbar, "TaskbarAl", v, "TraySettings") },
            new WindowsSetting { Name = new Words("Taskbar on every monitor", "Barra de tarefas em todos os monitores"),
                Get = () => Flag(Taskbar, "MMTaskbarEnabled", false), Set = v => Put(Taskbar, "MMTaskbarEnabled", v, "TraySettings") },
            new WindowsSetting { Name = new Words("Animate windows when minimizing and maximizing", "Animar janelas ao minimizar e maximizar"),
                Hint = new Words("Windows' own switch. Vitra's animations respect it if set to", "A chave do próprio Windows. As animações do Vitra a respeitam se configuradas assim"),
                Get = () => { var i = new AnimationInfo { size = 8 }; SystemParametersInfo(0x48, 8, ref i, 0); return i.on != 0; },
                Set = v => { var i = new AnimationInfo { size = 8, on = v ? 1 : 0 }; SystemParametersInfo(0x49, 8, ref i, 3); } },
        };
    }
}
