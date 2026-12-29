using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;

namespace Vitra.Setup
{
    /// <summary>
    /// New versions, from GitHub Releases. This part runs as the user: it asks for the newest release's signed
    /// description, downloads its package to the mailbox and calls the "Update" task, which checks it all again.
    /// </summary>
    public static class Updates
    {
        public const string Repository = "Murilo-Alexandre/vitra";
        static readonly string Kept = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Vitra\updates");

        static string Feed
        {
            get
            {
#if VITRA_TEST
                var t = Where.Value("TestFeed") as string; if (t != null) return t;
#endif
                return "https://github.com/" + Repository + "/releases/latest/download/";
            }
        }

        public static bool Auto { get { return Store.App("updates.auto") != "0"; } set { Store.SetApp("updates.auto", value ? "1" : "0"); } }

        public static DateTime? Last
        {
            get { DateTime d; return DateTime.TryParse(Store.App("updates.last"), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out d) ? d.ToLocalTime() : (DateTime?)null; }
        }

        public static Version Installed { get { return Where.Installed ?? Where.Mine; } }

        /// <summary>This copy was put in by the installer, so it can be updated.</summary>
        public static bool Can { get { return Where.Installed != null && File.Exists(Where.Current); } }

        public static bool IsNew(Manifest m) { return m != null && m.Version > Installed; }
        public static bool Failed(Manifest m) { return m != null && (Where.Value("FailedVersion") as string) == m.Version.ToString(); }

        static byte[] Get(string name)
        {
            using (var r = Ask(name).GetResponse()) using (var s = r.GetResponseStream()) using (var m = new MemoryStream())
            {
                var b = new byte[8192]; int n;
                while ((n = s.Read(b, 0, b.Length)) > 0) { m.Write(b, 0, n); if (m.Length > 1 << 20) throw new InvalidDataException(name); }
                return m.ToArray();
            }
        }

        static WebRequest Ask(string name)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            var r = WebRequest.Create(Feed + name); r.Timeout = 30000;
            if (r.Proxy != null) r.Proxy.Credentials = CredentialCache.DefaultCredentials;
            var h = r as HttpWebRequest; if (h != null) { h.UserAgent = "Vitra"; h.ReadWriteTimeout = 60000; }
            return r;
        }

        /// <summary>The newest release. Without internet, an exception.</summary>
        public static Manifest Check()
        {
            var m = Manifest.Read(Get(Package.Info), Get(Package.Sig));
            Directory.CreateDirectory(Kept);
            File.WriteAllBytes(Path.Combine(Kept, Package.Info), m.Raw); File.WriteAllBytes(Path.Combine(Kept, Package.Sig), m.Signature);
            Store.SetApp("updates.last", DateTime.UtcNow.ToString("o"));
            return m;
        }

        /// <summary>The newest one that the last check saw.</summary>
        public static Manifest Known()
        {
            try { return File.Exists(Path.Combine(Kept, Package.Sig)) ? Manifest.Read(File.ReadAllBytes(Path.Combine(Kept, Package.Info)), File.ReadAllBytes(Path.Combine(Kept, Package.Sig))) : null; }
            catch (Exception ex) { MuteFlow.Log.Error("Updates", ex); return null; }
        }

        static string Box(string name) { return Path.Combine(Where.Inbox, name); }

        public static bool Downloaded(Manifest m) { return File.Exists(Box(m.File)) && new FileInfo(Box(m.File)).Length == m.Size; }

        public static void Download(Manifest m, Action<int> percent = null)
        {
            if (!Downloaded(m))
            {
                foreach (var f in Directory.GetFiles(Where.Inbox)) Files.Drop(f);
                string half = Box(m.File) + "." + Guid.NewGuid().ToString("N").Substring(0, 6) + ".part";
                try
                {
                    using (var r = Ask(m.File).GetResponse()) using (var s = r.GetResponseStream()) using (var to = File.Create(half))
                    {
                        var b = new byte[1 << 16]; long all = 0; int n, said = -1;
                        while ((n = s.Read(b, 0, b.Length)) > 0)
                        {
                            all += n; if (all > m.Size) throw new InvalidDataException("size"); to.Write(b, 0, n);
                            int now = (int)(all * 100 / m.Size); if (percent != null && now != said) percent(said = now);
                        }
                    }
                    Package.Check(half, m.Sha256);
                    File.Move(half, Box(m.File));
                }
                finally { Files.Drop(half); }
                Store.SetApp("updates.ready", DateTime.UtcNow.ToString("o"));
            }
            File.WriteAllBytes(Box(Package.Sig), m.Signature); File.WriteAllBytes(Box(Package.Info), m.Raw);
        }

        /// <summary>Calls the task and waits. Null when it is done, or what went wrong.</summary>
        public static string Install(Action<Progress.State> step = null)
        {
            var from = DateTime.UtcNow;
            Tasks.RunUpdate();
            for (int i = 0; i < 15 * 60 * 4; i++)
            {
                Thread.Sleep(250);
                var p = Progress.Read("update"); if (p == null || p.At < from) { if (i > 60 * 4) break; continue; }
                if (step != null) step(p);
                if (p.Kind == "failed") return p.Text;
                if (p.Kind == "done") { foreach (var f in Directory.GetFiles(Where.Inbox)) Files.Drop(f); return null; }
            }
            return Lang.T("The update didn't answer.", "A atualização não respondeu.");
        }

        [StructLayout(LayoutKind.Sequential)] struct Input { public int Size; public uint Time; }
        [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref Input i);
        static double Idle() { var i = new Input { Size = 8 }; return GetLastInputInfo(ref i) ? unchecked((uint)Environment.TickCount - i.Time) / 1000.0 : 0; }

        /// <summary>The "Check" task: silent, and over in a moment when there is nothing new.</summary>
        public static int Background(bool now)
        {
            try
            {
                if (!Can) return 0;
                if (File.Exists(Where.JournalFile)) { Tasks.RunUpdate(); return 0; } // an update was cut short: it puts things back
                Health.Heal();
                if (!Auto) return 0;
                var m = Check();
                if (!IsNew(m) || Failed(m)) return 0;
                Download(m);
                // While nobody is using the computer; after a day waiting for that, anyway.
                DateTime ready; bool late = DateTime.TryParse(Store.App("updates.ready"), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out ready) && (DateTime.UtcNow - ready.ToUniversalTime()).TotalHours > 24;
                for (int i = 0; !now && !late && Idle() < 120; i++) { if (i > 90) return 0; Thread.Sleep(20000); }
                string bad = Install();
                if (bad != null) { MuteFlow.Log.Info("Update: " + bad); return 1; }
                EventWaitHandle again; if (EventWaitHandle.TryOpenExisting(@"Local\Vitra-restart", out again)) using (again) again.Set();
                return 0;
            }
            catch (WebException ex) { MuteFlow.Log.Info("Updates: " + ex.Message); return 0; }
            catch (Exception ex) { MuteFlow.Log.Error("Updates", ex); return 1; }
        }
    }
}
