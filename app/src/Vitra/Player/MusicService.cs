using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Net;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MuteFlow;

namespace Vitra.Music
{
    /// <summary>
    /// Spotify for the island: it draws the pages, this app talks to Spotify and keeps the sign-in, which never leaves here.
    /// One question per connection, on a pipe only this user can open: a line with a verb and its values, tabs between them;
    /// the answer is lines too ("row", "more", "now", "ok", "connect", "error").
    /// </summary>
    public sealed class MusicService
    {
        public static string PipeName { get { return "Vitra-music-" + System.Diagnostics.Process.GetCurrentProcess().SessionId; } }
        readonly Spotify spotify;
        readonly Covers covers;
        readonly QueuePlan plan;
        public QueuePlan Plan { get { return plan; } }
        readonly string name;

        public MusicService(Spotify spotify, string name = null, string covers = null)
        {
            this.spotify = spotify; this.name = name ?? PipeName; this.covers = new Covers(covers); plan = new QueuePlan(spotify);
        }

        public void Start() { for (int i = 0; i < 4; i++) Task.Run((Func<Task>)Serve); }

        async Task Serve()
        {
            var who = new PipeSecurity();
            who.AddAccessRule(new PipeAccessRule(WindowsIdentity.GetCurrent().User, PipeAccessRights.FullControl, AccessControlType.Allow));
            for (; ; )
            {
                try
                {
                    using (var p = new NamedPipeServerStream(name, PipeDirection.InOut, 4, PipeTransmissionMode.Byte, PipeOptions.Asynchronous, 4096, 65536, who))
                    {
                        await Task.Factory.FromAsync(p.BeginWaitForConnection, p.EndWaitForConnection, null);
                        string ask = await Line(p);
                        if (ask == null) continue;
                        var b = Encoding.UTF8.GetBytes(await Answer(ask));
                        await p.WriteAsync(b, 0, b.Length);
                        p.WaitForPipeDrain();
                    }
                }
                catch (IOException) { } // the island closed it first
                catch (Exception ex) { Log.Error("Music service", ex); Thread.Sleep(1000); }
            }
        }

        static async Task<string> Line(Stream s)
        {
            var b = new byte[16384]; int n = 0;
            while (n < b.Length)
            {
                var read = s.ReadAsync(b, n, b.Length - n);
                if (await Task.WhenAny(read, Task.Delay(3000)) != read) return null;
                if (read.Result <= 0) return null;
                n += read.Result;
                int end = Array.IndexOf(b, (byte)'\n', 0, n);
                if (end >= 0) return Encoding.UTF8.GetString(b, 0, end).TrimEnd('\r');
            }
            return null;
        }

        static string Clean(string s) { return (s ?? "").Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' '); }
        static string Join(params string[] a) { return string.Join("\t", a.Select(Clean)) + "\n"; }
        string Row(string kind, Entry e, string flags = "") { return Join("row", kind, e.Id, e.Uri, e.Title, e.Sub, covers.For(e.Picture), (e.Active ? "a" : "") + (e.Mine ? "m" : "") + flags); }
        static string Head(string en, string pt) { return Join("row", "head", "", "", Lang.T(en, pt), "", "", ""); }
        string Rows(string kind, IEnumerable<Entry> l) { return string.Concat(l.Select(e => Row(kind, e))); }
        static int Int(string s) { int n; return int.TryParse(s, out n) ? n : 0; }

        public async Task<string> Answer(string ask)
        {
            var a = ask.Split('\t'); Func<int, string> at = i => i < a.Length && a[i].Length > 0 ? a[i] : null;
            if (!spotify.SignedIn) return Join("connect", Lang.T("Connect your Spotify account to see your queue, playlists and search here.", "Conecte sua conta do Spotify para ver a fila, as playlists e a busca aqui."));
            try
            {
                switch (a[0])
                {
                    case "now":
                        var s = await spotify.Now(); await plan.Check(s);
                        bool liked = s.Song != null && s.Song.Uri.StartsWith("spotify:track:") && await spotify.Liked(s.Song.Uri);
                        return Join("now", s.Song == null ? "" : s.Song.Uri, liked ? "1" : "0", s.Device, s.Volume.ToString(), s.CanVolume ? "1" : "0", spotify.CanEdit ? "1" : "0");
                    case "queue":
                        var q = await plan.Show();
                        return (plan.Waiting ? Join("plan") : "") + (q.Item1 == null ? "" : Head("Playing", "Tocando agora") + Row("playing", q.Item1)) + (q.Item2.Count == 0 ? "" : Head("Next", "A seguir") + Rows("queued", q.Item2));
                    case "playlists":
                        int from = Int(at(1));
                        var lists = await spotify.Playlists(from);
                        return (from > 0 ? "" : Row("liked", new Entry { Id = "liked", Title = Lang.T("Liked songs", "Músicas curtidas"), Sub = Lang.T("Your library", "Sua biblioteca") })) + Rows("playlist", lists) + More(lists.Count, 50, from);
                    case "pick":
                        if (!spotify.CanEdit) return Join("permit", Lang.T("Changing playlists needs one more permission. Spotify asks for it in the browser, once.", "Mudar playlists pede mais uma permissão. O Spotify pergunta no navegador, uma única vez."));
                        return Rows("target", (await spotify.Playlists(Int(at(1)))).Where(p => p.Mine));
                    case "playlist": var songs = await spotify.Playlist(at(1), Int(at(2))); return Rows("song", songs.Item1) + (songs.Item2 ? Join("more", (Int(at(2)) + 50).ToString()) : "");
                    case "liked": var mine = await spotify.LikedSongs(Int(at(2))); return Rows("song", mine.Item1) + (mine.Item2 ? Join("more", (Int(at(2)) + 50).ToString()) : "");
                    case "album": return Rows("song", await spotify.Album(at(1)));
                    case "artist": return Rows("album", await spotify.Artist(at(1)));
                    case "recent": return Rows("song", await spotify.Recent());
                    case "search":
                        if (at(1) == null) return "";
                        var r = await spotify.SearchAll(at(1));
                        return Group("song", r[0], "Songs", "Músicas") + Group("artist", r[1], "Artists", "Artistas") + Group("album", r[2], "Albums", "Álbuns") + Group("playlist", r[3], "Playlists", "Playlists");
                    case "devices": return Rows("device", await spotify.Devices());
                    case "order":
                        long when; long.TryParse(at(1), out when);
                        return Join("ok", await plan.Set(when, at(2), a.Skip(3).Where(u => u.StartsWith("spotify:")).ToArray()) ? Lang.T("Your order starts with the next song", "Sua ordem vale a partir da próxima música") : "");
                    case "next": if (!await plan.Go(1)) await spotify.Jump(1); return Join("ok", "");
                    case "play": plan.Clear(); await spotify.Play(at(1), at(2)); return Join("ok", "");
                    case "mix": plan.Clear(); await spotify.Shuffle(true); await spotify.Play(null, at(1)); return Join("ok", "");
                    case "songs": plan.Clear(); if (at(1) == "1") await spotify.Shuffle(true); await spotify.PlayThese(a.Skip(2).Where(u => u.StartsWith("spotify:")).ToArray()); return Join("ok", "");
                    case "jump": int ahead = Math.Max(1, Math.Min(20, Int(at(1)))); if (!await plan.Go(ahead)) await spotify.Jump(ahead); return Join("ok", "");
                    case "enqueue": await plan.Enqueue(at(1)); return Join("ok", Lang.T("Added to the queue", "Adicionada à fila"));
                    case "like": await spotify.Like(at(1), at(2) == "1"); return Join("ok", at(2) == "1" ? Lang.T("Saved to your liked songs", "Salva nas músicas curtidas") : Lang.T("Removed from your liked songs", "Tirada das músicas curtidas"));
                    case "use": await spotify.UseDevice(at(1)); return Join("ok", "");
                    case "volume": await spotify.Volume(Math.Max(0, Math.Min(100, Int(at(1))))); return Join("ok", "");
                    case "add": await spotify.AddTo(at(1), at(2)); return Join("ok", Lang.T("Added to the playlist", "Adicionada à playlist"));
                    case "remove": await spotify.RemoveFrom(at(1), at(2)); return Join("ok", Lang.T("Removed from the playlist", "Tirada da playlist"));
                    case "permit": await spotify.SignIn(); return Join("ok", Lang.T("Permission given", "Permissão concedida"));
                    default: return Join("error", "?");
                }
            }
            catch (SpotifyException ex) { return Join(spotify.SignedIn ? "error" : "connect", ex.Message); }
            catch (OperationCanceledException) { return Join("error", Lang.T("Not finished in the browser.", "Não foi concluído no navegador.")); }
            catch (Exception ex) { Log.Error("Music: " + a[0], ex); return Join("error", Lang.T("Something went wrong with this request.", "Algo deu errado com este pedido.")); }
        }

        string Group(string kind, List<Entry> l, string en, string pt) { return l.Count == 0 ? "" : Head(en, pt) + Rows(kind, l); }
        static string More(int got, int page, int from) { return got < page ? "" : Join("more", (from + page).ToString()); }
    }

    /// <summary>The pictures of the rows, kept as files the island can read. Only from Spotify's own picture servers.</summary>
    public sealed class Covers
    {
        const int Kept = 500;
        readonly string folder;
        readonly ConcurrentDictionary<string, bool> asked = new ConcurrentDictionary<string, bool>();
        readonly SemaphoreSlim few = new SemaphoreSlim(6);

        public Covers(string folder)
        {
            this.folder = folder ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Vitra", "Covers");
            Task.Run(() =>
            {
                try
                {
                    Directory.CreateDirectory(this.folder);
                    foreach (var f in new DirectoryInfo(this.folder).GetFiles("*.jpg").OrderByDescending(x => x.LastWriteTimeUtc).Skip(Kept)) f.Delete();
                    foreach (var f in new DirectoryInfo(this.folder).GetFiles("*.part")) f.Delete();
                }
                catch (Exception ex) { Log.Error("Covers", ex); }
            });
        }

        public static bool Trusted(string url)
        {
            Uri u; if (!Uri.TryCreate(url, UriKind.Absolute, out u) || u.Scheme != "https") return false;
            return new[] { ".scdn.co", ".spotifycdn.com" }.Any(h => u.Host.EndsWith(h, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Where the picture is, or will be in a moment.</summary>
        public string For(string url)
        {
            if (!Trusted(url)) return "";
            string id; using (var h = SHA1.Create()) id = BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(url))).Replace("-", "").Substring(0, 24);
            string file = Path.Combine(folder, id + ".jpg");
            if (!File.Exists(file) && asked.TryAdd(id, true)) Task.Run(() => Fetch(url, file, id));
            return file;
        }

        async Task Fetch(string url, string file, string id)
        {
            await few.WaitAsync();
            try
            {
                var q = (HttpWebRequest)WebRequest.Create(url); q.Timeout = 10000; q.UserAgent = "Vitra"; q.AllowAutoRedirect = false;
                using (var a = await q.GetResponseAsync()) using (var s = a.GetResponseStream()) using (var f = File.Create(file + ".part")) await s.CopyToAsync(f);
                File.Move(file + ".part", file);
            }
            catch (Exception ex) { Log.Info("Cover: " + ex.Message); }
            finally { few.Release(); bool gone; asked.TryRemove(id, out gone); }
        }
    }
}
