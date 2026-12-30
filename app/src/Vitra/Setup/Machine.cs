using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;
using Microsoft.Win32;

namespace Vitra.Setup
{
    /// <summary>How far it is, for the window of whoever asked: data\progress.json.</summary>
    public static class Progress
    {
        public static string Id = "update";
        static string PathOf { get { return Path.Combine(Where.Data, "progress.json"); } }
        public sealed class State { public string Kind = "", Text = ""; public int Percent; public DateTime At; }

        public static void Say(int percent, string en, string pt, string kind = "working")
        {
            MuteFlow.Log.Info("Setup: " + percent + "% " + en);
            // Only tells how it goes: it is never a reason for an installation to fail.
            try { Files.Write(PathOf, Json.Text(new Dictionary<string, object> { { "id", Id }, { "kind", kind }, { "percent", percent }, { "en", en }, { "pt-BR", pt }, { "at", DateTime.UtcNow.Ticks.ToString() } })); }
            catch (IOException ex) { MuteFlow.Log.Error("Progress", ex); }
            catch (UnauthorizedAccessException ex) { MuteFlow.Log.Error("Progress", ex); }
        }

        public static State Read(string id)
        {
            try
            {
                if (!File.Exists(PathOf)) return null;
                string s; using (var f = new FileStream(PathOf, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) using (var r = new StreamReader(f)) s = r.ReadToEnd();
                var d = Json.Map(s); if ((string)d["id"] != id) return null;
                return new State { Kind = (string)d["kind"], Percent = (int)d["percent"], Text = Lang.T((string)d["en"], (string)d["pt-BR"]), At = new DateTime(long.Parse((string)d["at"]), DateTimeKind.Utc) };
            }
            catch (Exception) { return null; } // half written: the next look has it
        }
    }

    /// <summary>
    /// The part of the installation that needs an administrator. Each version has its own folder and current.txt says
    /// which one is in use, so going to a new one, or back, never touches files in use. A journal, written before
    /// anything changes, has what is needed to go back: also after a power cut, the next time that this runs.
    /// </summary>
    public static class Machine
    {
        public static bool IsAdmin { get { using (var i = WindowsIdentity.GetCurrent()) return new WindowsPrincipal(i).IsInRole(WindowsBuiltInRole.Administrator); } }

        static string Arg(string[] a, string name) { int i = Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }

        /// <summary>--setup install|update|apply|uninstall. 0 when it is done.</summary>
        public static int Run(string[] a, Func<string, Stream> embedded = null)
        {
            string verb = a.Length > 1 ? a[1] : "";
            Progress.Id = Arg(a, "--id") ?? "update";
            if (!IsAdmin) return 5;
            MuteFlow.Log.Folder = Where.Data;
            if (verb == "apply") return Try(() => Apply(), false); // inside another one's turn
            using (var turn = new Mutex(false, @"Global\Vitra-setup"))
            {
                try { if (!turn.WaitOne(verb == "update" ? 0 : 60000)) return 6; } catch (AbandonedMutexException) { }
                try
                {
                    return Try(() =>
                    {
                        Folders();
                        Recover();
                        string from = Arg(a, "--package");
                        Func<string, Stream> open = embedded ?? (n => File.OpenRead(Path.Combine(from ?? Where.Inbox, n)));
                        if (verb == "install") Install(open, a.Contains("--pause-others"));
                        else if (verb == "update") { if (File.Exists(Path.Combine(Where.Inbox, Package.Info))) Update(open); else Repair(); }
                        else if (verb == "uninstall") Uninstall(a.Contains("--keep"), a.Contains("--windhawk"));
                        else throw new ArgumentException(verb);
                    });
                }
                finally { turn.ReleaseMutex(); }
            }
        }

        static int Try(Action what, bool tell = true)
        {
            try { what(); return 0; }
            catch (Exception ex)
            {
                MuteFlow.Log.Error("Setup", ex);
                var known = ex as SetupException;
                if (tell) try { Progress.Say(100, known == null ? "It stopped: " + ex.Message : known.En, known == null ? "Parou: " + ex.Message : known.Pt, "failed"); } catch (Exception) { }
                return 1;
            }
        }

        static void Folders()
        {
            foreach (var d in new[] { Where.Versions, Where.Data }) Directory.CreateDirectory(d);
            // The mailbox: any user of this computer may leave a package, and what is in it is only ever read, as data.
            var s = new DirectorySecurity(); s.SetAccessRuleProtection(true, false);
            Action<WellKnownSidType, FileSystemRights> allow = (who, what) => s.AddAccessRule(new FileSystemAccessRule(new SecurityIdentifier(who, null), what, InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit, PropagationFlags.None, AccessControlType.Allow));
            allow(WellKnownSidType.BuiltinAdministratorsSid, FileSystemRights.FullControl); allow(WellKnownSidType.LocalSystemSid, FileSystemRights.FullControl); allow(WellKnownSidType.BuiltinUsersSid, FileSystemRights.Modify);
            Directory.CreateDirectory(Where.Common);
            if (!Directory.Exists(Where.Inbox)) Directory.CreateDirectory(Where.Inbox, s);
        }

        // ------------------------------------------------------------------ in, and to a new version

        static void Install(Func<string, Stream> open, bool pauseOthers)
        {
            Progress.Say(2, "Checking the package", "Conferindo o pacote");
            if (Environment.OSVersion.Version.Build < 22000) throw new SetupException("Vitra needs Windows 11.", "O Vitra precisa do Windows 11.");
            if (!Pc()) throw new SetupException("Vitra needs a 64-bit Intel or AMD processor.", "O Vitra precisa de um processador Intel ou AMD de 64 bits.");
            var p = Package.Take(open); var had = Where.Installed;
            if (had != null && p.Manifest.Version < had) throw new SetupException("A newer Vitra (" + had + ") is already installed.", "Já existe um Vitra mais novo instalado (" + had + ").");
            bool fresh = had == null;
            try
            {
                Windhawk.Ensure(p.Manifest.WindhawkUrl, p.Manifest.WindhawkSha256);
                Deploy(p, pauseOthers);
            }
            catch (Exception) { if (fresh && Where.CurrentName == null) { Forget(); } throw; }
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll")] static extern bool IsWow64Process2(IntPtr process, out ushort mine, out ushort native);
        /// <summary>The processor itself: on ARM, Windows tells an Intel program that it is on Intel.</summary>
        static bool Pc() { ushort mine, native; return IsWow64Process2(Process.GetCurrentProcess().Handle, out mine, out native) && native == 0x8664; }

        /// <summary>The installed version put right: the engine there and running, every mod with its files, and all of them in Explorer.</summary>
        static void Repair()
        {
            string name = Where.CurrentName; if (name == null || Where.Installed == null) return;
            string home = Path.Combine(Where.Versions, name), ask = Path.Combine(Where.Inbox, Health.Ask); bool asked = File.Exists(ask); Files.Drop(ask);
            if (!asked && !Health.Broken) { Progress.Say(100, "Nothing to repair", "Nada a reparar", "done"); return; }
            if (Windhawk.SafeMode) Windhawk.SafeMode = false;
            Progress.Say(10, "Looking at each part", "Conferindo cada parte");
            var w = Json.Map(File.ReadAllText(Path.Combine(home, "windhawk.json")));
            Windhawk.Ensure((string)w["url"], (string)w["sha256"]);
            Progress.Say(50, "Putting the mods right", "Consertando os mods");
            Mods.Apply(home);
            Progress.Say(60, "Starting the engine again", "Reiniciando o motor");
            if (!Windhawk.Running || Windhawk.Missing(15).Count > 0) Windhawk.Restart();
            Progress.Say(80, "Checking that every part is working", "Conferindo se cada parte está funcionando");
            var missing = Windhawk.Missing(45); Note(missing); Mods.CleanAll();
            if (missing.Count > 0 || !Windhawk.Running) throw new SetupException("Windows still doesn't start it. Restart the computer; if it goes on, an antivirus may be blocking it.", "O Windows ainda não a inicia. Reinicie o computador; se continuar, um antivírus pode estar bloqueando.");
            Progress.Say(100, "Every part is working", "Todas as partes estão funcionando", "done");
        }

        static void Note(List<string> missing)
        {
            if (missing.Count > 0) MuteFlow.Log.Info("Setup: not in Explorer: " + string.Join(", ", missing));
            using (var m = Windhawk.Machine()) using (var k = m.CreateSubKey(Where.Key)) if (missing.Count > 0) k.SetValue("NotLoaded", missing.ToArray()); else k.DeleteValue("NotLoaded", false);
        }

        static void Update(Func<string, Stream> open)
        {
            Progress.Say(5, "Checking the update", "Conferindo a atualização");
            var had = Where.Installed; var p = Package.Take(open);
            if (had == null || p.Manifest.Version <= had) { Progress.Say(100, "Vitra is up to date", "O Vitra está atualizado", "done"); return; }
            try { Deploy(p, false); }
            catch (Exception)
            {
                // Not tried again by itself: only when asked, or when there is a newer one.
                using (var m = Windhawk.Machine()) using (var k = m.CreateSubKey(Where.Key)) k.SetValue("FailedVersion", p.Manifest.Version.ToString());
                throw;
            }
        }

        static void Deploy(Package p, bool pauseOthers)
        {
            Progress.Say(40, "Copying Vitra's files", "Copiando os arquivos do Vitra");
            string before = Where.CurrentName, name = p.Manifest.Version + "-" + p.Manifest.Sha256.Substring(0, 8);
            if (name == before) name += "-" + DateTime.UtcNow.ToString("yyMMddHHmmss"); // a repair
            string home = Path.Combine(Where.Versions, name);
            Files.Drop(home); p.Extract(home);

            var paused = pauseOthers ? Windhawk.Rivals() : new List<string>();
            Files.Write(Where.JournalFile, Json.Text(new Dictionary<string, object> { { "before", before }, { "to", name }, { "version", (Where.Installed ?? new Version(0, 0)).ToString() }, { "mods", Mods.Snapshot() }, { "paused", paused } }));
            try
            {
                if (paused.Count > 0)
                {
                    Mods.Off(paused, true);
                    using (var m = Windhawk.Machine()) using (var k = m.CreateSubKey(Where.Key)) k.SetValue("Paused", ((k.GetValue("Paused") as string[]) ?? new string[0]).Union(paused).ToArray());
                }
                // The new version puts itself in: its own steps, and proof that it starts here.
                int code = Shell(home, "--setup apply --id " + Progress.Id, 5 * 60000);
                if (code != 0) throw new SetupException("The new version didn't work on this computer. Everything was put back as it was.", "A nova versão não funcionou neste computador. Tudo voltou a ser como era.");
            }
            catch (Exception) { Recover(); throw; }
            File.Delete(Where.JournalFile);
            using (var m = Windhawk.Machine()) using (var k = m.CreateSubKey(Where.Key)) k.DeleteValue("FailedVersion", false);
            Mods.CleanAll();
            // The version from before stays until the next one: its window may still be open, and it reads its files.
            foreach (var d in Directory.GetDirectories(Where.Versions)) if (Path.GetFileName(d) != name && Path.GetFileName(d) != before) Files.Drop(d);
            foreach (var d in new[] { "work", "previous" }) Files.Drop(Path.Combine(Where.Data, d));
            Progress.Say(100, "Vitra " + p.Manifest.Version + " is ready", "O Vitra " + p.Manifest.Version + " está pronto", "done");
        }

        static int Shell(string home, string arguments, int wait)
        {
            var i = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe"), "-NoProfile -NonInteractive -STA -ExecutionPolicy Bypass -File \"" + Path.Combine(home, "Vitra.ps1") + "\" " + arguments) { UseShellExecute = false, CreateNoWindow = true };
            i.EnvironmentVariables.Remove("VITRA_HOME"); i.EnvironmentVariables.Remove("VITRA_ROOT"); i.EnvironmentVariables.Remove("PSModulePath");
            using (var p = Process.Start(i))
            {
                if (p.WaitForExit(wait)) return p.ExitCode;
                try { p.Kill(); } catch (InvalidOperationException) { }
                return -1;
            }
        }

        /// <summary>Run by the new version itself, from its own folder.</summary>
        static void Apply()
        {
            string home = Store.Home;
            Store.Load();
            if (Store.Modules.Any(m => !m.BuiltIn && m.Groups.Count == 0)) throw new InvalidDataException("schema");
            var shell = Explorers(); var worked = Windhawk.Loaded() ?? new List<string>();
            Progress.Say(60, "Setting up the taskbar, the dynamic island, the Start menu and the windows", "Preparando a barra de tarefas, a ilha dinâmica, o menu Iniciar e as janelas");
            Kept(false);
            Mods.Apply(home);
            Progress.Say(75, "Finishing", "Finalizando");
            Register(home, Where.Mine);
            Progress.Say(85, "Checking that Windows is well", "Conferindo se está tudo bem com o Windows");
            // One that closed alone is a folder's window. The taskbar's comes back by itself, as another process.
            bool closed = false;
            for (int i = 0; i < 12 || (closed && i < 18); i++)
            {
                Thread.Sleep(1000);
                var now = Explorers(); closed = shell.Except(now).Any();
                if (closed && (now.Count == 0 ? i >= 3 : now.Except(shell).Any())) throw new InvalidOperationException("Explorer closed after the new mods");
            }
            // In Windhawk's list isn't enough: they have to be in Explorer.
            Progress.Say(92, "Checking that every part is working", "Conferindo se cada parte está funcionando");
            var missing = Windhawk.Missing(20);
            if (missing.Count > 0) { Windhawk.Restart(); missing = Windhawk.Missing(30); }
            if (missing.Intersect(worked).Any()) throw new InvalidOperationException("Worked before and doesn't now: " + string.Join(", ", missing.Intersect(worked)));
            Note(missing); Windhawk.Tidy();
        }

        static List<int> Explorers() { return Process.GetProcessesByName("explorer").Select(x => { using (x) return x.Id; }).ToList(); }

        /// <summary>What Windows knows about this version: the launchers, the tasks, the shortcut and the list of apps.</summary>
        static void Register(string home, Version version)
        {
            foreach (var f in new[] { "Vitra.vbs", "Vitra.ps1", "Vitra.ico", "LICENSE", "CREDITS.md" }) File.Copy(Path.Combine(home, f), Path.Combine(Where.Root, f), true);
            Files.Write(Where.Current, Path.GetFileName(home.TrimEnd('\\')));
            Tasks.Create();
            string link = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms), "Vitra.lnk");
            UserPart.Shortcut(link);
            using (var m = Windhawk.Machine())
            {
                using (var k = m.CreateSubKey(Where.Key)) { k.SetValue("Version", version.ToString()); k.SetValue("Root", Where.Root); }
                using (var k = m.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Vitra"))
                {
                    string shell = "\"" + Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe") + "\" -NoProfile -STA -ExecutionPolicy Bypass -WindowStyle Hidden -File \"" + Path.Combine(Where.Root, "Vitra.ps1") + "\" --uninstall";
                    k.SetValue("DisplayName", "Vitra"); k.SetValue("DisplayVersion", version.ToString()); k.SetValue("Publisher", "Murilo-Alexandre"); k.SetValue("DisplayIcon", Path.Combine(Where.Root, "Vitra.ico")); k.SetValue("InstallLocation", Where.Root);
                    k.SetValue("URLInfoAbout", "https://github.com/" + Updates.Repository); k.SetValue("UninstallString", shell); k.SetValue("QuietUninstallString", shell + " --quiet");
                    foreach (var n in new[] { "NoModify", "NoRepair" }) k.SetValue(n, 1, RegistryValueKind.DWord);
                    k.SetValue("EstimatedSize", (int)(new DirectoryInfo(home).GetFiles("*", SearchOption.AllDirectories).Sum(f => f.Length) / 1024), RegistryValueKind.DWord);
                }
            }
        }

        // ------------------------------------------------------------------ back

        /// <summary>A journal left here means that a change didn't end: back to how it was before it.</summary>
        static void Recover()
        {
            if (!File.Exists(Where.JournalFile)) return;
            MuteFlow.Log.Info("Setup: going back");
            var j = Json.Map(File.ReadAllText(Where.JournalFile)); string before = j["before"] as string;
            Mods.Restore((Dictionary<string, object>)j["mods"]);
            var paused = ((object[])j["paused"]).Cast<string>().ToList();
            Mods.Off(paused, false);
            if (before != null) Register(Path.Combine(Where.Versions, before), Version.Parse((string)j["version"]));
            else { Tasks.Delete(); Unregister(); Files.Drop(Where.Current); }
            Mods.CleanAll();
            Files.Drop(Path.Combine(Where.Versions, (string)j["to"]));
            foreach (var d in new[] { "work", "previous" }) Files.Drop(Path.Combine(Where.Data, d));
            File.Delete(Where.JournalFile);
        }

        static void Unregister()
        {
            Files.Drop(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonPrograms), "Vitra.lnk"));
            using (var m = Windhawk.Machine())
            {
                m.DeleteSubKeyTree(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Vitra", false);
                using (var k = m.OpenSubKey(Where.Key, true)) if (k != null) foreach (var n in new[] { "Version", "Root", "FailedVersion", "Paused", "NotLoaded" }) k.DeleteValue(n, false);
            }
        }

        // ------------------------------------------------------------------ out

        static void Uninstall(bool keep, bool windhawk)
        {
            Progress.Say(20, "Giving Windows its taskbar and windows back", "Devolvendo ao Windows a barra de tarefas e as janelas");
            var paused = (Where.Value("Paused") as string[]) ?? new string[0];
            if (keep) Kept(true);
            Mods.Off(Mods.Ids, true); Thread.Sleep(4000);
            foreach (var id in Mods.Ids) { Mods.Remove(id); if (!keep) Mods.Forget(id); }
            Mods.Off(paused, false);
            Progress.Say(60, "Removing Vitra", "Removendo o Vitra");
            if (windhawk && Windhawk.Ours) { Progress.Say(70, "Removing Windhawk", "Removendo o Windhawk"); Windhawk.Remove(!keep); }
            Tasks.Delete(); Unregister();
            if (!keep) using (var m = Windhawk.Machine()) m.DeleteSubKeyTree(Where.Key, false);
            Progress.Say(100, "Vitra was removed", "O Vitra foi removido", "done");
            Thread.Sleep(1500); // for the window that is looking
            Forget();
        }

        static void Forget() { MuteFlow.Log.Folder = null; Files.Drop(Where.Common); Files.Drop(Where.Root); }

        /// <summary>The mods' options that are the machine's, kept from an uninstallation for the next installation.</summary>
        static void Kept(bool save)
        {
            using (var m = Windhawk.Machine())
                foreach (var id in Mods.Ids)
                    foreach (var part in new[] { Windhawk.Mods + "\\" + id + "\\Settings", Windhawk.Writable + "\\" + id })
                    {
                        string kept = Where.Key + "\\Kept\\" + id + (part.EndsWith("Settings") ? "\\Settings" : "\\Writable");
                        Copy(m, save ? part : kept, save ? kept : part);
                    }
            if (!save) using (var m = Windhawk.Machine()) m.DeleteSubKeyTree(Where.Key + "\\Kept", false);
        }

        static void Copy(RegistryKey m, string from, string to)
        {
            using (var a = m.OpenSubKey(from))
            {
                if (a == null) return;
                using (var b = m.CreateSubKey(to)) foreach (var n in a.GetValueNames()) b.SetValue(n, a.GetValue(n, null, RegistryValueOptions.DoNotExpandEnvironmentNames), a.GetValueKind(n));
                foreach (var s in a.GetSubKeyNames()) Copy(m, from + "\\" + s, to + "\\" + s);
            }
        }
    }

    /// <summary>
    /// Two scheduled tasks, so that nothing stays open only to update. "Check" runs for a moment as the user, looks for
    /// a new version and downloads it. "Update" runs as the system, only when called: it installs what is in the
    /// mailbox if it has Vitra's signature and is newer.
    /// </summary>
    public static class Tasks
    {
        const string Folder = @"\Vitra";

        static dynamic Service() { dynamic s = Activator.CreateInstance(Type.GetTypeFromProgID("Schedule.Service")); s.Connect(); return s; }

        static string X(string s) { return System.Security.SecurityElement.Escape(s); }

        static string Xml(string triggers, string principal, string command, string arguments, string more)
        {
            return "<?xml version=\"1.0\"?><Task version=\"1.2\" xmlns=\"http://schemas.microsoft.com/windows/2004/02/mit/task\"><RegistrationInfo><Author>Vitra</Author><Description>" + X(Lang.T("Keeps Vitra up to date.", "Mantém o Vitra atualizado.")) + "</Description></RegistrationInfo><Triggers>" + triggers
                + "</Triggers><Principals><Principal id=\"a\">" + principal + "</Principal></Principals><Settings><MultipleInstancesPolicy>IgnoreNew</MultipleInstancesPolicy><DisallowStartIfOnBatteries>false</DisallowStartIfOnBatteries><StopIfGoingOnBatteries>false</StopIfGoingOnBatteries>" + more
                + "</Settings><Actions Context=\"a\"><Exec><Command>" + X(command) + "</Command><Arguments>" + X(arguments) + "</Arguments></Exec></Actions></Task>";
        }

        public static void Create()
        {
            dynamic s = Service(), folder;
            try { folder = s.GetFolder(Folder); } catch (Exception) { folder = s.GetFolder(@"\").CreateFolder(Folder, null); }
            string system = Environment.SystemDirectory;
            // Eight minutes after signing in, and then every six hours.
            string look = Xml("<LogonTrigger><Delay>PT8M</Delay><Repetition><Interval>PT6H</Interval></Repetition></LogonTrigger>",
                "<GroupId>S-1-5-32-545</GroupId><RunLevel>LeastPrivilege</RunLevel>", Path.Combine(system, "wscript.exe"), "\"" + Where.Launcher + "\" --check-updates",
                "<RunOnlyIfNetworkAvailable>true</RunOnlyIfNetworkAvailable><ExecutionTimeLimit>PT2H</ExecutionTimeLimit><Priority>8</Priority>");
            folder.RegisterTask("Check", look, 6, null, null, 4, null);
            string put = Xml("", "<UserId>S-1-5-18</UserId><RunLevel>HighestAvailable</RunLevel>", Path.Combine(system, @"WindowsPowerShell\v1.0\powershell.exe"),
                "-NoProfile -NonInteractive -STA -ExecutionPolicy Bypass -File \"" + Path.Combine(Where.Root, "Vitra.ps1") + "\" --setup update",
                "<AllowStartOnDemand>true</AllowStartOnDemand><ExecutionTimeLimit>PT30M</ExecutionTimeLimit><Priority>6</Priority>");
            // The users of this computer may start it, and nothing else.
            folder.RegisterTask("Update", put, 6, null, null, 5, "D:P(A;;FA;;;BA)(A;;FA;;;SY)(A;;GRGX;;;BU)");
        }

        public static void Delete()
        {
            try
            {
                dynamic s = Service(), folder = s.GetFolder(Folder);
                foreach (var n in new[] { "Check", "Update" }) try { folder.DeleteTask(n, 0); } catch (Exception) { }
                s.GetFolder(@"\").DeleteFolder("Vitra", 0);
            }
            catch (Exception ex) { MuteFlow.Log.Info("Tasks: " + ex.Message); }
        }

        public static void RunUpdate() { dynamic s = Service(); s.GetFolder(Folder).GetTask("Update").Run(null); }
    }
}
