using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.Win32;

namespace Vitra.Setup
{
    /// <summary>Something that stops the installation, already said in the user's words.</summary>
    public sealed class SetupException : Exception { public readonly string En, Pt; public SetupException(string en, string pt) : base(Lang.T(en, pt)) { En = en; Pt = pt; } }

    /// <summary>Where Vitra lives. Only an administrator writes in Root; anyone may leave a package in Inbox, which is checked before use.</summary>
    public static class Where
    {
        public static readonly string Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Vitra");
        public static readonly string Versions = Path.Combine(Root, "versions");
        public static readonly string Data = Path.Combine(Root, "data");
        public static readonly string Common = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Vitra");
        public static readonly string Inbox = Path.Combine(Common, "inbox");
        public static readonly string Launcher = Path.Combine(Root, "Vitra.vbs");
        public static readonly string Current = Path.Combine(Root, "current.txt");
        public static readonly string JournalFile = Path.Combine(Data, "journal.json");
        public const string Key = @"SOFTWARE\Vitra";

        public static string CurrentName { get { try { return File.Exists(Current) ? File.ReadAllText(Current).Trim() : null; } catch (IOException) { return null; } } }

        public static object Value(string name)
        {
            using (var m = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
            using (var k = m.OpenSubKey(Key)) return k == null ? null : k.GetValue(name);
        }

        /// <summary>The installed version, or null.</summary>
        public static Version Installed { get { Version v; return File.Exists(Launcher) && Version.TryParse(Value("Version") as string, out v) ? v : null; } }
        public static Version Mine { get { var v = Assembly.GetExecutingAssembly().GetName().Version; return new Version(v.Major, v.Minor, v.Build); } }
    }

    /// <summary>What a release says about itself (vitra-update.json), only taken with Vitra's signature.</summary>
    public sealed class Manifest
    {
        public Version Version; public string File, Sha256, NotesEn, NotesPt, Date;
        public long Size;
        public string WindhawkUrl, WindhawkSha256, WindhawkVersion;
        public byte[] Raw, Signature;
        public string Notes { get { return Lang.T(NotesEn, NotesPt); } }

        public static bool Signed(byte[] data, byte[] signature)
        {
            using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream("public-key.xml"))
            using (var r = new StreamReader(s))
            using (var rsa = new RSACryptoServiceProvider())
            using (var sha = SHA256.Create())
            {
                rsa.PersistKeyInCsp = false;
                rsa.FromXmlString(r.ReadToEnd());
                try { return rsa.VerifyData(data, sha, signature); } catch (CryptographicException) { return false; }
            }
        }

        public static Manifest Read(byte[] data, byte[] signature)
        {
            if (!Signed(data, signature)) throw new SetupException("This package isn't signed by Vitra, so it was refused.", "Este pacote não tem a assinatura do Vitra e foi recusado.");
            var d = Json.Map(Encoding.UTF8.GetString(data)); var w = (Dictionary<string, object>)d["windhawk"]; var n = (Dictionary<string, object>)d["notes"];
            var m = new Manifest
            {
                Raw = data, Signature = signature, Version = Version.Parse((string)d["version"]), File = (string)d["file"], Sha256 = (string)d["sha256"], Size = Convert.ToInt64(d["size"]), Date = (string)d["date"],
                NotesEn = (string)n["en"], NotesPt = (string)n["pt-BR"], WindhawkUrl = (string)w["url"], WindhawkSha256 = (string)w["sha256"], WindhawkVersion = (string)w["version"]
            };
            if (m.File != Path.GetFileName(m.File) || m.File.IndexOf(':') >= 0) throw new InvalidDataException("file");
            return m;
        }
    }

    public static class Json
    {
        static JavaScriptSerializer S { get { return new JavaScriptSerializer { MaxJsonLength = 1 << 26 }; } }
        public static Dictionary<string, object> Map(string s) { return (Dictionary<string, object>)S.DeserializeObject(s); }
        public static string Text(object o) { return S.Serialize(o); }
    }

    /// <summary>A package: vitra-update.json, its signature and the .zip it speaks of.</summary>
    public sealed class Package
    {
        public const string Info = "vitra-update.json", Sig = "vitra-update.json.sig", Zip = "package.zip";
        public Manifest Manifest; public string ZipPath;

        /// <summary>Copies it to a place that only an administrator writes in, and checks that copy.</summary>
        public static Package Take(Func<string, Stream> open)
        {
            string work = Path.Combine(Where.Data, "work");
            Files.Drop(work); Directory.CreateDirectory(work);
            var p = new Package { ZipPath = Path.Combine(work, Zip) };
            p.Manifest = Manifest.Read(Small(open, Info), Small(open, Sig));
            using (var from = open(p.Manifest.File)) using (var to = File.Create(p.ZipPath))
            {
                var b = new byte[1 << 16]; long all = 0; int n;
                while ((n = from.Read(b, 0, b.Length)) > 0) { all += n; if (all > p.Manifest.Size) break; to.Write(b, 0, n); }
            }
            Check(p.ZipPath, p.Manifest.Sha256);
            return p;
        }

        static byte[] Small(Func<string, Stream> open, string name)
        {
            using (var s = open(name)) using (var m = new MemoryStream())
            {
                var b = new byte[8192]; int n;
                while ((n = s.Read(b, 0, b.Length)) > 0) { m.Write(b, 0, n); if (m.Length > 1 << 20) throw new InvalidDataException(name); }
                return m.ToArray();
            }
        }

        public static void Check(string file, string sha)
        {
            if (!string.Equals(Files.Hash(file), sha, StringComparison.OrdinalIgnoreCase)) throw new SetupException("The downloaded file is damaged or was changed, so it was refused.", "O arquivo baixado está danificado ou foi alterado e foi recusado.");
        }

        public void Extract(string to)
        {
            string full = Path.GetFullPath(to) + "\\";
            using (var z = ZipFile.OpenRead(ZipPath))
                foreach (var e in z.Entries)
                {
                    string path = Path.GetFullPath(Path.Combine(to, e.FullName));
                    if (!path.StartsWith(full, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException(e.FullName);
                    if (e.FullName.EndsWith("/") || e.FullName.EndsWith("\\")) { Directory.CreateDirectory(path); continue; }
                    Directory.CreateDirectory(Path.GetDirectoryName(path));
                    e.ExtractToFile(path, true);
                }
        }
    }

    public static class Files
    {
        public static string Hash(string path)
        {
            using (var sha = SHA256.Create()) using (var s = File.OpenRead(path)) return string.Concat(sha.ComputeHash(s).Select(b => b.ToString("x2")));
        }

        public static void Write(string path, string text)
        {
            string half = path + ".new"; File.WriteAllText(half, text, new UTF8Encoding(false));
            for (int i = 0; ; i++)
                try { if (File.Exists(path)) File.Replace(half, path, null); else File.Move(half, path); return; }
                // Somebody reading it at that moment: Windows says so in either way.
                catch (IOException) { if (i > 40) throw; System.Threading.Thread.Sleep(50); }
                catch (UnauthorizedAccessException) { if (i > 40) throw; System.Threading.Thread.Sleep(50); }
        }

        /// <summary>Deletes what it can; true when nothing is left. A link is removed, never followed.</summary>
        public static bool Drop(string path)
        {
            try
            {
                if (File.Exists(path)) { File.SetAttributes(path, FileAttributes.Normal); File.Delete(path); return true; }
                if (!Directory.Exists(path)) return true;
                if ((File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0) { Directory.Delete(path); return true; }
                bool all = true;
                foreach (var e in Directory.GetFileSystemEntries(path)) all &= Drop(e);
                if (all) Directory.Delete(path);
                return all;
            }
            catch (IOException) { return false; }
            catch (UnauthorizedAccessException) { return false; }
        }
    }
}
