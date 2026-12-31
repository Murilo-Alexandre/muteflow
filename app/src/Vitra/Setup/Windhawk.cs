using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using Microsoft.Win32;

namespace Vitra.Setup
{
    /// <summary>Windhawk, the engine that Vitra's mods run on: found, or installed with its own official installer.</summary>
    public static class Windhawk
    {
        const string App = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Windhawk";
        public const string Mods = @"SOFTWARE\Windhawk\Engine\Mods", Writable = @"SOFTWARE\Windhawk\Engine\ModsWritable";
        static readonly Version Least = new Version(1, 7);

        public static RegistryKey Machine(RegistryView v = RegistryView.Registry64) { return RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, v); }

        public static string Folder
        {
            get
            {
                foreach (var v in new[] { RegistryView.Registry64, RegistryView.Registry32 })
                    using (var m = Machine(v)) using (var k = m.OpenSubKey(App))
                    {
                        string at = k == null ? null : k.GetValue("InstallLocation") as string;
                        if (at != null && File.Exists(Path.Combine(at, "windhawk.exe"))) return at;
                    }
                return null;
            }
        }

        public static Version Version
        {
            get
            {
                string f = Folder; if (f == null) return null;
                var i = FileVersionInfo.GetVersionInfo(Path.Combine(f, "windhawk.exe")); return new Version(i.FileMajorPart, i.FileMinorPart, i.FileBuildPart);
            }
        }

        public static bool Ready { get { var v = Version; return v != null && v >= Least; } }

        /// <summary>Where Windhawk keeps the mods' files, as its own windhawk.ini says.</summary>
        public static string Files
        {
            get
            {
                string f = Folder, ini = f == null ? null : Path.Combine(f, "windhawk.ini");
                string line = ini != null && File.Exists(ini) ? File.ReadAllLines(ini).FirstOrDefault(l => l.StartsWith("AppDataPath=", StringComparison.OrdinalIgnoreCase)) : null;
                return line == null ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Windhawk") : Environment.ExpandEnvironmentVariables(line.Substring(12).Trim());
            }
        }

        public static List<string> Installed()
        {
            using (var m = Machine()) using (var k = m.OpenSubKey(Mods)) return k == null ? new List<string>() : k.GetSubKeyNames().ToList();
        }

        /// <summary>The mods that do the same as Vitra's, and are on: both at once would fight for the same windows.</summary>
        public static List<string> Rivals()
        {
            var same = new[] { "mac-island-dock", "dynamic-island-for-windows", "windows-animations", "macos-minimize-animation", "translucent-windows", "taskbar-dock-animation", "taskbar-dock-animation-plus", "windows-11-start-menu-styler", "windows-11-notification-center-styler", "vitra-start", "vitra-center", "vitra-dock", "vitra-island", "vitra-animations", "vitra-glass", "vitra-desktop" };
            var on = new List<string>();
            using (var m = Machine())
                foreach (var id in Installed().Where(x => same.Contains(x.StartsWith("local@") && !x.StartsWith("local@vitra-") ? x.Substring(6) : x)))
                    using (var k = m.OpenSubKey(Mods + "\\" + id)) if (Convert.ToInt32(k.GetValue("Disabled", 0)) == 0) on.Add(id);
            return on;
        }

        public static void Ensure(string url, string sha256)
        {
            if (Ready) return;
            Directory.CreateDirectory(Path.Combine(Where.Data, "work"));
            bool had = Folder != null; var icon = File.Exists(Icon);
            Progress.Say(12, "Downloading Windhawk, from its official page", "Baixando o Windhawk, da página oficial");
            string exe = Path.Combine(Where.Data, @"work\windhawk_setup.exe");
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            try { using (var w = new WebClient()) { w.Headers["User-Agent"] = "Vitra"; w.DownloadFile(url, exe); } }
            catch (WebException ex) { MuteFlow.Log.Error("Windhawk", ex); throw new SetupException("Windhawk couldn't be downloaded. Check the internet connection and try again.", "Não foi possível baixar o Windhawk. Confira a internet e tente de novo."); }
            Package.Check(exe, sha256);
            Progress.Say(25, "Installing Windhawk", "Instalando o Windhawk");
            using (var p = Process.Start(new ProcessStartInfo(exe, "/S /STANDARD") { UseShellExecute = false }))
                if (!p.WaitForExit(10 * 60000)) throw new SetupException("Windhawk's installer took too long.", "O instalador do Windhawk demorou demais.");
            for (int i = 0; i < 60 && !Ready; i++) Thread.Sleep(1000);
            if (!Ready) throw new SetupException("Windhawk couldn't be installed.", "Não foi possível instalar o Windhawk.");
            if (!had) using (var m = Machine()) using (var k = m.CreateSubKey(Where.Key)) { k.SetValue("InstalledWindhawk", 1, RegistryValueKind.DWord); Quiet(); if (!icon) Setup.Files.Drop(Icon); CloseWindow(15); }
        }

        static string Icon { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory), "Windhawk.lnk"); } }

        /// <summary>Its installer opens Windhawk's own window at the end. For who only wanted Vitra, it is closed; the engine goes on.</summary>
        static void CloseWindow(int seconds)
        {
            string ui = Path.Combine(Folder, "UI") + "\\"; int quiet = 0; bool seen = false;
            for (int i = 0; i < seconds * 2 && quiet < 6; i++)
            {
                bool now = false;
                foreach (var p in Process.GetProcesses())
                    using (p)
                        try { if (p.MainModule.FileName.StartsWith(ui, StringComparison.OrdinalIgnoreCase)) { now = seen = true; p.Kill(); } }
                        catch (Exception) { } // not for us to look at, or it closed meanwhile: .NET says that in many ways, even with a null
                quiet = seen && !now ? quiet + 1 : 0;
                Thread.Sleep(500);
            }
        }

        /// <summary>3.0.2 left Windhawk's icon on the desktop of who never had it.</summary>
        public static void Tidy() { if (Ours) Setup.Files.Drop(Icon); }

        /// <summary>Who didn't have it only wanted Vitra: it stays behind, without an icon by the clock. It is still in the Start menu.
        /// Its little window of tasks, that shows while it gets to know Windows' files, only comes after ten minutes: it asks for attention, and Windows keeps a hidden taskbar open for that.</summary>
        static void Quiet() { using (var m = Machine()) using (var k = m.CreateSubKey(@"SOFTWARE\Windhawk\Settings")) { k.SetValue("HideTrayIcon", 1, RegistryValueKind.DWord); k.SetValue("ModTasksDialogDelay", 600000, RegistryValueKind.DWord); }
            // (What is already running only reads them again when told.)
            try { using (var p = Process.Start(new ProcessStartInfo(Path.Combine(Folder, "windhawk.exe"), "-app-settings-changed") { UseShellExecute = false })) p.WaitForExit(15000); } catch (Exception) { }
        }

        public static bool Ours { get { return Convert.ToInt32(Where.Value("InstalledWindhawk") ?? 0) != 0 && Folder != null && Installed().All(x => x.StartsWith("local@vitra-")); } }

        /// <summary>The mods of Vitra that are on, and those of them that Explorer really has. Null: no Explorer to look at.</summary>
        public static List<string> Loaded()
        {
            List<string> got = null;
            foreach (var p in Process.GetProcessesByName("explorer"))
                using (p)
                    try
                    {
                        var names = p.Modules.Cast<ProcessModule>().Select(m => m.ModuleName).ToList();
                        got = (got ?? new List<string>()).Union(Setup.Mods.Ids.Where(id => names.Any(n => n.StartsWith(id + "_", StringComparison.OrdinalIgnoreCase)))).ToList();
                    }
                    catch (Exception) { } // it closed meanwhile
            return got;
        }

        /// <summary>What Explorer should have.</summary>
        public static List<string> On()
        {
            using (var m = Machine()) return Setup.Mods.Ids.Where(id => { using (var k = m.OpenSubKey(Mods + "\\" + id)) return k != null && Convert.ToInt32(k.GetValue("Disabled", 0)) == 0; }).Where(Setup.Mods.InExplorer).ToList();
        }

        /// <summary>Waits until Explorer has every mod that is on. What is still missing after that.</summary>
        public static List<string> Missing(int seconds)
        {
            for (int i = 0; ; i++)
            {
                var got = Loaded(); if (got == null) return new List<string>();
                var missing = On().Except(got).ToList();
                if (missing.Count == 0 || i >= seconds) return missing;
                Thread.Sleep(1000);
            }
        }

        public static bool SafeMode
        {
            get { using (var m = Machine()) using (var k = m.OpenSubKey(@"SOFTWARE\Windhawk\Settings")) return k != null && Convert.ToInt32(k.GetValue("SafeMode", 0)) != 0; }
            set { using (var m = Machine()) using (var k = m.CreateSubKey(@"SOFTWARE\Windhawk\Settings")) k.SetValue("SafeMode", value ? 1 : 0, RegistryValueKind.DWord); }
        }

        public static bool Running
        {
            get { try { using (var s = new System.Management.ManagementObject("Win32_Service.Name='Windhawk'")) { s.Get(); return (string)s["State"] == "Running"; } } catch (System.Management.ManagementException) { return false; } }
        }

        /// <summary>The engine may be stopped, or not have seen the mods: once more from the start.</summary>
        public static void Restart()
        {
            MuteFlow.Log.Info("Setup: Windhawk starts again");
            foreach (var verb in new[] { "stop", "start" })
            {
                using (var p = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "sc.exe"), verb + " Windhawk") { UseShellExecute = false, CreateNoWindow = true })) p.WaitForExit(20000);
                Thread.Sleep(verb == "stop" ? 4000 : 1000);
            }
        }

        /// <summary>`all`: also what its own uninstaller leaves, its folder of data and its keys. Only for who got it from Vitra and never used it for anything else.</summary>
        public static void Remove(bool all)
        {
            string data = Files, exe = Path.Combine(Folder, "uninstall.exe");
            if (!File.Exists(exe)) return;
            // NSIS: run from its own folder (_?=), it can be waited for.
            using (var p = Process.Start(new ProcessStartInfo(exe, "/S _?=" + Folder) { UseShellExecute = false })) p.WaitForExit(3 * 60000);
            var sources = Path.Combine(data, "ModsSource");
            if (!all || Folder != null || !Path.GetFileName(data.TrimEnd('\\')).Equals("Windhawk", StringComparison.OrdinalIgnoreCase) || Directory.Exists(sources) && Directory.GetFiles(sources).Length > 0) return;
            for (int i = 0; i < 10 && !Setup.Files.Drop(data); i++) Thread.Sleep(500);
            Setup.Mods.Later(data);
            using (var m = Machine()) m.DeleteSubKeyTree(@"SOFTWARE\Windhawk", false);
        }
    }

    /// <summary>Vitra's mods inside Windhawk.</summary>
    public static class Mods
    {
        public static readonly string[] Ids = { "local@vitra-dock", "local@vitra-island", "local@vitra-animations", "local@vitra-glass", "local@vitra-start", "local@vitra-center", "local@vitra-capture" };

        /// <summary>The ones that live in Explorer. (The Start menu and the notifications are programs of their own, that Windows stops while they aren't seen.)</summary>
        public static bool InExplorer(string id) { return id != "local@vitra-start" && id != "local@vitra-center" && id != "local@vitra-capture"; }

        static string Dll(string bits, string name) { return Path.Combine(Windhawk.Files, @"Engine\Mods\" + bits, name); }
        static string Source(string id) { return Path.Combine(Windhawk.Files, @"ModsSource\" + id + ".wh.cpp"); }

        /// <summary>Its file is where Windhawk looks for it.</summary>
        public static bool There(string id) { using (var m = Windhawk.Machine()) using (var k = m.OpenSubKey(Windhawk.Mods + "\\" + id)) { var f = k == null ? null : k.GetValue("LibraryFileName") as string; return f != null && File.Exists(Dll("64", f)); } }

        /// <summary>Puts in the mods that changed. The others, and every option and what was turned off, stay as they are.</summary>
        public static void Apply(string home)
        {
            var all = (object[])Json.Map(File.ReadAllText(Path.Combine(home, @"mods\mods.json")))["mods"];
            using (var m = Windhawk.Machine())
                foreach (Dictionary<string, object> d in all)
                {
                    string id = (string)d["id"], name = (string)d["name"], version = (string)d["version"];
                    var bits = ((object[])d["bits"]).Cast<string>().ToList();
                    using (var k = m.CreateSubKey(Windhawk.Mods + "\\" + id))
                    {
                        string old = k.GetValue("LibraryFileName") as string; bool first = old == null;
                        using (var s = k.CreateSubKey("Settings"))
                        {
                            var have = new HashSet<string>(s.GetValueNames(), StringComparer.OrdinalIgnoreCase);
                            // Nothing set there: every option is at its default, given by name so that a new one gets its own.
                            foreach (var x in (Dictionary<string, object>)d["settings"])
                                if (!have.Contains(x.Key)) { if (x.Value is int) s.SetValue(x.Key, x.Value, RegistryValueKind.DWord); else s.SetValue(x.Key, Convert.ToString(x.Value, System.Globalization.CultureInfo.InvariantCulture)); }
                        }
                        if (!first && bits.All(b => File.Exists(Dll(b, old)) && Files.Hash(Dll(b, old)) == Files.Hash(Path.Combine(home, "mods", name + "." + b + ".dll")))) continue;
                        if (first) k.SetValue("Disabled", 1, RegistryValueKind.DWord);
                        string dll = id + "_" + version + "_" + new Random(Guid.NewGuid().GetHashCode()).Next(100000, 999999) + ".dll";
                        foreach (var b in bits) { Directory.CreateDirectory(Path.GetDirectoryName(Dll(b, dll))); File.Copy(Path.Combine(home, "mods", name + "." + b + ".dll"), Dll(b, dll), true); }
                        Directory.CreateDirectory(Path.GetDirectoryName(Source(id)));
                        File.Copy(Path.Combine(home, "mods", name + ".wh.cpp"), Source(id), true);
                        k.SetValue("Include", d["include"]); k.SetValue("Exclude", d["exclude"]); k.SetValue("Architecture", d["architecture"]); k.SetValue("Version", version);
                        k.SetValue("LibraryFileName", dll);
                        k.SetValue("SettingsChangeTime", (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds, RegistryValueKind.DWord);
                        if (first) k.SetValue("Disabled", 0, RegistryValueKind.DWord);
                    }
                }
        }

        /// <summary>What they are now, to be put back by Restore.</summary>
        public static Dictionary<string, object> Snapshot()
        {
            var r = new Dictionary<string, object>();
            using (var m = Windhawk.Machine())
                foreach (var id in Ids)
                    using (var k = m.OpenSubKey(Windhawk.Mods + "\\" + id))
                    {
                        if (k == null) { r[id] = null; continue; }
                        r[id] = k.GetValueNames().ToDictionary(n => n, n => k.GetValue(n));
                        string keep = Path.Combine(Where.Data, "previous"); Directory.CreateDirectory(keep);
                        if (File.Exists(Source(id))) File.Copy(Source(id), Path.Combine(keep, id + ".wh.cpp"), true);
                    }
            return r;
        }

        public static void Restore(Dictionary<string, object> was)
        {
            foreach (var id in Ids)
            {
                object o; if (!was.TryGetValue(id, out o)) continue;
                var values = o as Dictionary<string, object>;
                if (values == null) { Remove(id); continue; }
                using (var m = Windhawk.Machine()) using (var k = m.CreateSubKey(Windhawk.Mods + "\\" + id))
                {
                    if ((k.GetValue("LibraryFileName") as string) == (values.ContainsKey("LibraryFileName") ? values["LibraryFileName"] as string : null)) continue;
                    foreach (var v in values) { if (v.Value is int) k.SetValue(v.Key, v.Value, RegistryValueKind.DWord); else k.SetValue(v.Key, Convert.ToString(v.Value)); }
                    k.SetValue("SettingsChangeTime", (int)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds, RegistryValueKind.DWord);
                }
                string kept = Path.Combine(Where.Data, @"previous\" + id + ".wh.cpp");
                if (File.Exists(kept)) File.Copy(kept, Source(id), true);
            }
        }

        public static void Off(IEnumerable<string> ids, bool off)
        {
            using (var m = Windhawk.Machine()) foreach (var id in ids) using (var k = m.OpenSubKey(Windhawk.Mods + "\\" + id, true)) if (k != null) k.SetValue("Disabled", off ? 1 : 0, RegistryValueKind.DWord);
        }

        public static void Remove(string id)
        {
            using (var m = Windhawk.Machine())
            {
                Off(new[] { id }, true);
                Thread.Sleep(700);
                using (var k = m.OpenSubKey(Windhawk.Mods, true)) if (k != null) k.DeleteSubKeyTree(id, false);
                using (var k = m.OpenSubKey(Windhawk.Writable, true)) if (k != null) k.DeleteSubKeyTree(id, false);
            }
            Setup.Files.Drop(Source(id));
            Clean(id, null);
        }

        /// <summary>What the mods kept for themselves in Windhawk's folder.</summary>
        public static void Forget(string id)
        {
            string at = Path.Combine(Windhawk.Files, @"Engine\ModsWritable"); if (!Directory.Exists(at)) return;
            foreach (var d in Directory.GetDirectories(at)) foreach (var e in Directory.GetFileSystemEntries(d, "*" + id)) if (!Setup.Files.Drop(e)) Later(e);
        }

        /// <summary>What a program still holds goes at the next restart.</summary>
        public static void Later(string path)
        {
            if (Directory.Exists(path)) foreach (var e in Directory.GetFileSystemEntries(path)) Later(e); else if (!File.Exists(path)) return;
            MoveFileEx(path, null, 4);
        }

        /// <summary>The files of older builds. One that a program still holds goes at the next restart.</summary>
        public static void Clean(string id, string keep)
        {
            foreach (var b in new[] { "64", "32" })
            {
                string folder = Path.GetDirectoryName(Dll(b, "x")); if (!Directory.Exists(folder)) continue;
                foreach (var f in Directory.GetFiles(folder, id + "_*.dll"))
                    if (!string.Equals(Path.GetFileName(f), keep, StringComparison.OrdinalIgnoreCase) && !Setup.Files.Drop(f)) MoveFileEx(f, null, 4);
            }
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)] static extern bool MoveFileEx(string a, string b, int flags);

        public static void CleanAll()
        {
            using (var m = Windhawk.Machine()) foreach (var id in Ids) using (var k = m.OpenSubKey(Windhawk.Mods + "\\" + id)) if (k != null) Clean(id, k.GetValue("LibraryFileName") as string);
        }
    }
}
