using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Threading;
using Microsoft.Win32;
using MuteFlow;

namespace Vitra.Setup
{
    /// <summary>What belongs to the user who installs: starting with Windows, an older copy of the app, and their settings.</summary>
    public static class UserPart
    {
        const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run", Apps = @"Software\Microsoft\Windows\CurrentVersion\Uninstall";
        static readonly string Local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        static readonly string Script = Path.Combine(Environment.SystemDirectory, "wscript.exe");

        static bool Runs(string name) { using (var k = Registry.CurrentUser.OpenSubKey(Run)) return k != null && k.GetValue(name) != null; }

        static bool Old { get { return File.Exists(Path.Combine(Local, @"Programs\Vitra\Vitra.ps1")) || File.Exists(Path.Combine(Local, @"Programs\MuteFlow\MuteFlow.dll")); } }
        static bool Before { get { return Where.Installed != null || Old; } }

        /// <summary>As it is now, for who already has the app; on, for who installs it for the first time.</summary>
        public static bool StartsWithWindows { get { return Before ? Runs("Vitra") || Runs("MuteFlow") : true; } }

        /// <summary>Closes the app, not the copies of it that are running a command.</summary>
        public static void StopApp()
        {
            int me = Process.GetCurrentProcess().Id, session = Process.GetCurrentProcess().SessionId;
            using (var q = new ManagementObjectSearcher("SELECT ProcessId, SessionId, CommandLine FROM Win32_Process WHERE Name='powershell.exe'"))
                foreach (ManagementObject o in q.Get())
                {
                    string line = o["CommandLine"] as string ?? ""; int id = Convert.ToInt32(o["ProcessId"]);
                    if (id == me || Convert.ToInt32(o["SessionId"]) != session) continue;
                    if (line.IndexOf(@"\Vitra\Vitra.ps1", StringComparison.OrdinalIgnoreCase) < 0 && line.IndexOf(@"\MuteFlow\MuteFlow.ps1", StringComparison.OrdinalIgnoreCase) < 0) continue;
                    string rest = line; foreach (var x in new[] { "--startup", "--music", "--player", "--wait", "--center" }) if (x != "--center") rest = rest.Replace(x, "");
                    if (rest.Contains("--")) continue;
                    try { using (var p = Process.GetProcessById(id)) { p.Kill(); p.WaitForExit(5000); } } catch (ArgumentException) { } catch (InvalidOperationException) { } catch (Win32Exception) { }
                }
        }

        /// <summary>The copies that lived in the user's own folder (MuteFlow 2, Vitra 3.0.0 and 3.0.1). Their settings are elsewhere, and stay.</summary>
        static void OldCopies()
        {
            foreach (var name in new[] { "Vitra", "MuteFlow" })
            {
                string at = Path.Combine(Local, @"Programs\" + name);
                if (File.Exists(Path.Combine(at, name + ".ps1")) || File.Exists(Path.Combine(at, name + ".dll"))) Files.Drop(at);
                using (var k = Registry.CurrentUser.OpenSubKey(Apps, true)) if (k != null) k.DeleteSubKeyTree(name, false);
                Files.Drop(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), name + ".lnk"));
                using (var k = Registry.CurrentUser.OpenSubKey(Run, true)) if (k != null) k.DeleteValue(name, false);
            }
        }

        public static void Installed(bool startWithWindows, bool desktop, bool open, bool start)
        {
            StopApp(); if (Old) { Store.Load(); Store.KeepBefore(); } OldCopies();
            Environment.SetEnvironmentVariable("VITRA_ROOT", Where.Root);
            AutoStart.Set(startWithWindows);
            if (desktop) Shortcut(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Vitra.lnk"));
            if (!start) return;
            // The app never needs an administrator: from a window that is one, it is Explorer that opens it.
            if (Machine.IsAdmin) Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe"), "\"" + Where.Launcher + "\"");
            else Process.Start(Script, "\"" + Where.Launcher + "\"" + (open ? "" : " --startup"));
        }

        public static void Shortcut(string path)
        {
            dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            dynamic s = shell.CreateShortcut(path);
            s.TargetPath = Script; s.Arguments = "\"" + Where.Launcher + "\""; s.IconLocation = Path.Combine(Where.Root, "Vitra.ico") + ",0"; s.Description = "Windows, reimagined.";
            s.Save();
            Identity.Shortcut(path);
        }

        /// <summary>Before Vitra's files go: the sound outputs on again, and Windows' own cursors.</summary>
        public static void Uninstalling(bool keep)
        {
            StopApp();
            try { Cli.Run(new[] { "--set", "on" }); } catch (Exception ex) { Log.Error("Uninstall: sound", ex); }
            Store.Load();
            try { Pointers.Engine.Restore(); } catch (Exception ex) { Log.Error("Uninstall: cursors", ex); }
            try { TerminalGlass.On = false; } catch (Exception ex) { Log.Error("Uninstall: terminal", ex); }
        }

        public static void Uninstalled(bool keep)
        {
            OldCopies();
            var link = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Vitra.lnk"); Files.Drop(link);
            if (keep) return;
            try { WindowsSetting.GiveBack(); } catch (Exception ex) { Log.Error("Uninstall: Windows' settings", ex); }
            Registry.CurrentUser.DeleteSubKeyTree(@"Software\Vitra", false);
            foreach (var d in new[] { "Vitra", "MuteFlow" }) Files.Drop(Path.Combine(Local, d));
        }
    }

    /// <summary>Joins the two parts: this process is the user's, and the one that it starts for the machine asks for the administrator.</summary>
    public static class Flow
    {
        /// <summary>The installer (.exe) has its package inside; otherwise it is in a folder.</summary>
        public static Func<string, Stream> Embedded; public static string Folder;

        /// <summary>Runs the machine's part. Null when done, or what to tell. `step`: how it goes.</summary>
        public static string Elevated(string arguments, Action<Progress.State> step)
        {
            string id = Guid.NewGuid().ToString("N"); arguments = "--setup " + arguments + " --id " + id;
            var i = Embedded != null ? new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName, arguments)
                : new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe"), "-NoProfile -NonInteractive -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + Path.Combine(Environment.GetEnvironmentVariable("VITRA_ROOT") ?? Store.Home, "Vitra.ps1") + "\" " + arguments);
            i.UseShellExecute = true; i.WindowStyle = ProcessWindowStyle.Hidden; if (!Machine.IsAdmin) i.Verb = "runas";
            string say = null;
            try
            {
                using (var p = Process.Start(i))
                {
                    while (!p.WaitForExit(200)) { var s = Progress.Read(id); if (s != null) { if (s.Kind == "failed") say = s.Text; if (step != null) step(s); } }
                    if (p.ExitCode == 0) return null;
                    var last = Progress.Read(id); if (last != null && last.Kind == "failed") say = last.Text;
                    return say ?? Lang.T("It didn't finish (", "Não terminou (") + p.ExitCode + ").";
                }
            }
            catch (Win32Exception ex) { if (ex.NativeErrorCode != 1223) throw; return Lang.T("Windows' question wasn't accepted, so nothing was changed.", "A pergunta do Windows não foi aceita, então nada foi alterado."); }
        }

        public static string Install(bool pauseOthers, bool startWithWindows, bool desktop, bool open, bool start, Action<Progress.State> step)
        {
            string bad = Elevated("install" + (Folder != null ? " --package \"" + Folder.TrimEnd('\\') + "\"" : "") + (pauseOthers ? " --pause-others" : ""), step);
            if (bad == null) UserPart.Installed(startWithWindows, desktop, open, start);
            return bad;
        }

        public static string Uninstall(bool keep, bool windhawk, Action<Progress.State> step)
        {
            UserPart.Uninstalling(keep);
            string bad = Elevated("uninstall" + (keep ? " --keep" : "") + (windhawk ? " --windhawk" : ""), step);
            if (bad == null) UserPart.Uninstalled(keep);
            return bad;
        }

        /// <summary>--install [folder] | --uninstall, with --quiet, --keep, --no-start, --no-autostart, --keep-windhawk.</summary>
        public static int Run(string[] a)
        {
            bool quiet = a.Contains("--quiet") || a.Contains("/S"), remove = a.Contains("--uninstall");
            if (!remove && a.Length > 1 && a[0] == "--install" && !a[1].StartsWith("--")) Folder = Path.GetFullPath(a[1]);
            if (!quiet) return SetupWindow.Open(remove);
            string bad = remove ? Uninstall(a.Contains("--keep"), !a.Contains("--keep-windhawk") && Windhawk.Ours, null)
                : Install(true, !a.Contains("--no-autostart") && UserPart.StartsWithWindows, false, false, !a.Contains("--no-start"), null);
            if (bad == null) return 0;
            Log.Info("Setup: " + bad); Console.Error.WriteLine(bad); return 1;
        }
    }

    /// <summary>Vitra-Setup.exe.</summary>
    static class SetupExe
    {
        [STAThread]
        static int Main(string[] a)
        {
            var me = typeof(SetupExe).Assembly;
            Flow.Embedded = n => me.GetManifestResourceStream(n);
            try { return a.Length > 0 && a[0] == "--setup" ? Machine.Run(a, Flow.Embedded) : Flow.Run(a); }
            catch (Exception ex) { Log.Error("Setup", ex); if (!a.Contains("/S") && !a.Contains("--quiet")) System.Windows.MessageBox.Show(ex.Message, "Vitra"); return 1; }
        }
    }
}
