using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using MuteFlow;

namespace Vitra.Music
{
    /// <summary>What Spotify answered instead of doing it, in words for the person.</summary>
    public sealed class SpotifyException : Exception { public SpotifyException(string m) : base(m) { } }

    /// <summary>A song, a playlist or a device, as listed.</summary>
    public sealed class Entry { public string Id, Uri, Title, Sub, Picture; public bool Active, Mine; }
    /// <summary>What Spotify plays, and where.</summary>
    public sealed class NowPlaying { public Entry Song; public string Device, DeviceId; public int Volume; public bool CanVolume; public string Context, Repeat; public bool Shuffle, Playing; public int Progress, Duration; }

    /// <summary>
    /// Spotify's official Web API, with the person's own (free to create) client ID and sign-in in the browser
    /// (PKCE: no secret). Only what the API offers: it has no way to reorder the queue or take a song out of it (see QueuePlan).
    /// The tokens are kept encrypted for this Windows account.
    /// </summary>
    public sealed class Spotify
    {
        const string Scopes = "user-read-playback-state user-modify-playback-state user-read-recently-played user-library-read user-library-modify playlist-read-private playlist-read-collaborative playlist-modify-private playlist-modify-public";
        public const string Redirect = "http://127.0.0.1:8000/vitra";
        readonly string api = "https://api.spotify.com/v1", accounts = "https://accounts.spotify.com", file;
        readonly JavaScriptSerializer json = new JavaScriptSerializer { MaxJsonLength = 16 << 20 };
        readonly SemaphoreSlim one = new SemaphoreSlim(1);
        string access, refresh, granted = "", me;
        static readonly Lazy<Spotify> shared = new Lazy<Spotify>(() => new Spotify());
        /// <summary>The one everything here uses: each answer may change the sign-in kept, so there can't be two.</summary>
        public static Spotify Shared { get { return shared.Value; } }
        /// <summary>Whoever connected before playlists could be changed gave no permission for it.</summary>
        public bool CanEdit { get { return granted.Contains("playlist-modify-private") && granted.Contains("playlist-modify-public"); } }
        DateTime until;
        CancellationTokenSource signing;
        public Action<string> OpenBrowser = u => Process.Start(new ProcessStartInfo(u) { UseShellExecute = true });

        /// <summary>`test`: a server on this computer that answers like Spotify, for the tests.</summary>
        public Spotify(string test = null, string folder = null)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            if (test != null && new Uri(test).IsLoopback) { api = test + "/v1"; accounts = test; }
            file = Path.Combine(folder ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Vitra"), "spotify.bin");
            try
            {
                if (File.Exists(file))
                {
                    var p = Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(file), null, DataProtectionScope.CurrentUser)).Split('\n');
                    if (p.Length >= 2 && p[0] == ClientId) { refresh = p[1]; if (p.Length > 2) granted = p[2]; }
                }
            }
            catch (Exception ex) { Log.Error("Spotify's sign-in", ex); }
        }

        public static string ClientId { get { return Store.App("spotify.client") ?? ""; } set { Store.SetApp("spotify.client", (value ?? "").Trim()); } }
        public static bool ValidId(string id) { return id != null && id.Trim().Length == 32 && id.Trim().All(Uri.IsHexDigit); }
        public bool SignedIn { get { return !string.IsNullOrEmpty(refresh); } }

        void Keep()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllBytes(file, ProtectedData.Protect(Encoding.UTF8.GetBytes(ClientId + "\n" + refresh + "\n" + granted), null, DataProtectionScope.CurrentUser));
        }

        public void SignOut()
        {
            access = refresh = me = null; granted = "";
            try { File.Delete(file); } catch (IOException ex) { Log.Error("Spotify's sign-in", ex); }
        }

        static string Base64(byte[] b) { return Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_'); }
        static string Random(int bytes) { var b = new byte[bytes]; using (var r = RandomNumberGenerator.Create()) r.GetBytes(b); return Base64(b); }
        static string E(string s) { return Uri.EscapeDataString(s ?? ""); }

        public void CancelSignIn() { var s = signing; if (s != null) s.Cancel(); }

        /// <summary>Opens Spotify's own page in the browser and waits, up to five minutes, for its answer on this computer.</summary>
        public async Task SignIn()
        {
            CancelSignIn();
            var stop = signing = new CancellationTokenSource(TimeSpan.FromMinutes(5));
            string verifier = Random(48), state = Random(16), challenge;
            using (var h = SHA256.Create()) challenge = Base64(h.ComputeHash(Encoding.ASCII.GetBytes(verifier)));
            var door = new TcpListener(IPAddress.Loopback, 0);
            door.Start();
            string back = "http://127.0.0.1:" + ((IPEndPoint)door.LocalEndpoint).Port + "/vitra";
            using (stop.Token.Register(door.Stop))
            {
                try
                {
                    OpenBrowser(accounts + "/authorize?response_type=code&client_id=" + E(ClientId) + "&redirect_uri=" + E(back) + "&scope=" + E(Scopes) + "&state=" + state + "&code_challenge_method=S256&code_challenge=" + challenge);
                    for (; ; )
                    {
                        using (var c = await door.AcceptTcpClientAsync())
                        {
                            c.ReceiveTimeout = 4000;
                            var s = c.GetStream();
                            var buf = new byte[8192]; int n = 0;
                            while (n < buf.Length && Encoding.ASCII.GetString(buf, 0, n).IndexOf("\r\n", StringComparison.Ordinal) < 0)
                            {
                                var read = s.ReadAsync(buf, n, buf.Length - n);
                                if (await Task.WhenAny(read, Task.Delay(4000)) != read || read.Result == 0) break;
                                n += read.Result;
                            }
                            var first = Encoding.ASCII.GetString(buf, 0, n).Split('\r')[0].Split(' ');
                            bool ours = first.Length > 1 && first[1].StartsWith("/vitra?");
                            var q = new Dictionary<string, string>();
                            if (ours) foreach (var p in first[1].Substring(7).Split('&')) { int i = p.IndexOf('='); if (i > 0) q[p.Substring(0, i)] = Uri.UnescapeDataString(p.Substring(i + 1).Replace('+', ' ')); }
                            string got, code;
                            ours = ours && q.TryGetValue("state", out got) && got == state;
                            bool ok = q.TryGetValue("code", out code) && ours;
                            string text = !ours ? "" : ok ? Lang.T("Connected. You can close this tab.", "Conectado. Você já pode fechar esta aba.") : Lang.T("Not connected.", "Não foi conectado.");
                            var page = Encoding.UTF8.GetBytes("<!doctype html><meta charset=utf-8><title>Vitra</title><body style='font:18px Segoe UI;background:#14182a;color:#f4f7fd;display:grid;place-items:center;height:90vh'>" + text);
                            var head = Encoding.ASCII.GetBytes("HTTP/1.1 " + (ours ? "200 OK" : "404 Not Found") + "\r\nContent-Type: text/html; charset=utf-8\r\nContent-Length: " + page.Length + "\r\nConnection: close\r\n\r\n");
                            try { await s.WriteAsync(head, 0, head.Length); await s.WriteAsync(page, 0, page.Length); } catch (IOException) { }
                            if (!ours) continue; // something else on this computer knocked
                            if (!ok) throw new SpotifyException(Lang.T("Spotify's permission was not given.", "A permissão do Spotify não foi dada."));
                            await Token("grant_type=authorization_code&code=" + E(code) + "&redirect_uri=" + E(back) + "&client_id=" + E(ClientId) + "&code_verifier=" + verifier);
                            return;
                        }
                    }
                }
                catch (ObjectDisposedException) { throw new SpotifyException(Lang.T("The sign-in was not finished.", "A entrada não foi concluída.")); }
                catch (SocketException) { throw new SpotifyException(Lang.T("The sign-in was not finished.", "A entrada não foi concluída.")); }
                finally { door.Stop(); if (signing == stop) signing = null; }
            }
        }

        async Task Token(string form)
        {
            var r = await Send("POST", accounts + "/api/token", form, "application/x-www-form-urlencoded", null);
            var d = r.Item2 as Dictionary<string, object>;
            if (r.Item1 == 400 || r.Item1 == 401)
            {
                // Expired (Spotify's last 180 days), taken back, or another client ID.
                if (S(d, "error") == "invalid_grant") SignOut();
                throw new SpotifyException(Lang.T("Spotify asks you to connect again.", "O Spotify pede que você conecte de novo."));
            }
            if (r.Item1 != 200 || S(d, "access_token") == null) throw Fail(r.Item1, d);
            access = S(d, "access_token");
            until = DateTime.UtcNow.AddSeconds(Num(d, "expires_in", 3600) - 60);
            // Not always there; when it is, the old one stops working.
            if (S(d, "refresh_token") != null) refresh = S(d, "refresh_token");
            if (S(d, "scope") != null) granted = S(d, "scope");
            Keep();
        }

        async Task<Tuple<int, object>> Send(string method, string url, string body, string type, string token)
        {
            var q = (HttpWebRequest)WebRequest.Create(url);
            q.Method = method; q.Timeout = q.ReadWriteTimeout = 12000; q.UserAgent = "Vitra"; q.AllowAutoRedirect = false;
            if (token != null) q.Headers["Authorization"] = "Bearer " + token;
            HttpWebResponse a = null;
            try
            {
                if (body != null || method != "GET")
                {
                    var b = Encoding.UTF8.GetBytes(body ?? "");
                    q.ContentType = type; q.ContentLength = b.Length;
                    using (var s = await q.GetRequestStreamAsync()) await s.WriteAsync(b, 0, b.Length);
                }
                var answer = q.GetResponseAsync();
                if (await Task.WhenAny(answer, Task.Delay(12000)) != answer) { q.Abort(); var late = answer.ContinueWith(t => t.Exception, TaskContinuationOptions.OnlyOnFaulted); throw new WebException("timeout", WebExceptionStatus.Timeout); }
                a = (HttpWebResponse)await answer;
            }
            catch (WebException ex)
            {
                a = ex.Response as HttpWebResponse;
                if (a == null) throw new SpotifyException(Lang.T("Spotify could not be reached. Check the connection.", "Não foi possível falar com o Spotify. Verifique a conexão."));
            }
            using (a) using (var r = new StreamReader(a.GetResponseStream(), Encoding.UTF8))
            {
                string text = await r.ReadToEndAsync(); object o = null;
                if (text.Length > 0) try { o = json.DeserializeObject(text); } catch (ArgumentException) { }
                return Tuple.Create((int)a.StatusCode, o);
            }
        }

        static SpotifyException Fail(int code, Dictionary<string, object> d)
        {
            var e = D(d, "error"); string reason = S(e, "reason"), message = S(e, "message");
            Log.Info("Spotify: " + code + " " + reason);
            return new SpotifyException(
                reason == "NO_ACTIVE_DEVICE" || code == 404 ? Lang.T("Open Spotify on a device first, or choose one in Devices.", "Abra o Spotify em um aparelho primeiro, ou escolha um em Aparelhos.")
                : reason == "PREMIUM_REQUIRED" ? Lang.T("Spotify only allows this with Premium.", "O Spotify só permite isso com o Premium.")
                : code == 403 ? Lang.T("Spotify refused it. It may need Premium, or your account added to the app in the dashboard.", "O Spotify recusou. Pode ser preciso o Premium, ou incluir sua conta no app criado no painel.")
                : code == 429 ? Lang.T("Too many requests: Spotify asks to wait a little.", "Muitos pedidos: o Spotify pede para esperar um pouco.")
                : "Spotify: " + code + (message == null ? "" : " · " + message));
        }

        async Task<object> Call(string method, string path, object body = null)
        {
            if (!SignedIn) throw new SpotifyException(Lang.T("Connect Spotify first.", "Conecte o Spotify primeiro."));
            for (int turn = 0; ; turn++)
            {
                await one.WaitAsync();
                try { if (access == null || DateTime.UtcNow > until) await Token("grant_type=refresh_token&refresh_token=" + E(refresh) + "&client_id=" + E(ClientId)); }
                finally { one.Release(); }
                var r = await Send(method, api + path, body == null ? null : json.Serialize(body), "application/json", access);
                if (r.Item1 == 401 && turn == 0) { access = null; continue; }
                if (r.Item1 >= 200 && r.Item1 < 300) return r.Item2;
                throw Fail(r.Item1, r.Item2 as Dictionary<string, object>);
            }
        }

        // ------------------------------------------------------------------ reading the answers

        static object V(Dictionary<string, object> d, string k) { object o; return d != null && d.TryGetValue(k, out o) ? o : null; }
        static string S(Dictionary<string, object> d, string k) { return V(d, k) as string; }
        static Dictionary<string, object> D(object d, string k) { return V(d as Dictionary<string, object>, k) as Dictionary<string, object>; }
        static double Num(Dictionary<string, object> d, string k, double other) { var o = V(d, k); return o == null ? other : Convert.ToDouble(o); }
        static IEnumerable<Dictionary<string, object>> L(object d, string k)
        {
            var a = V(d as Dictionary<string, object>, k) as IEnumerable;
            return a == null ? Enumerable.Empty<Dictionary<string, object>>() : a.OfType<Dictionary<string, object>>();
        }

        static Entry Song(Dictionary<string, object> t)
        {
            if (S(t, "uri") == null) return null;
            // The smallest picture that is enough for a row.
            var pics = L(D(t, "album") ?? t, "images").ToList();
            string who = string.Join(", ", L(t, "artists").Select(a => S(a, "name")).Where(n => n != null));
            return new Entry { Id = S(t, "id"), Uri = S(t, "uri"), Title = S(t, "name") ?? "", Sub = who.Length > 0 ? who : S(D(t, "show"), "name"), Picture = pics.Count == 0 ? null : S(pics[pics.Count - 1], "url") };
        }

        static List<Entry> Songs(IEnumerable<Dictionary<string, object>> l) { return l.Select(Song).Where(e => e != null).ToList(); }

        public async Task<Tuple<Entry, List<Entry>>> Queue()
        {
            var r = await Call("GET", "/me/player/queue");
            return Tuple.Create(Song(D(r, "currently_playing")), Songs(L(r, "queue")));
        }

        async Task Me() { if (me == null) me = S(await Call("GET", "/me") as Dictionary<string, object>, "id"); }

        static Entry List(Dictionary<string, object> p, string mine)
        {
            var o = D(p, "owner");
            return new Entry { Id = S(p, "id"), Uri = S(p, "uri"), Title = S(p, "name") ?? "", Sub = S(o, "display_name"), Picture = Small(p), Mine = mine != null && S(o, "id") == mine };
        }
        static string Small(Dictionary<string, object> d) { return L(d, "images").Select(i => S(i, "url")).LastOrDefault(); }

        public async Task<List<Entry>> Playlists(int from = 0)
        {
            await Me();
            return L(await Call("GET", "/me/playlists?limit=50&offset=" + from), "items").Where(p => S(p, "uri") != null).Select(p => List(p, me)).ToList();
        }

        /// <summary>Its songs, fifty at a time, and whether there are more.</summary>
        public async Task<Tuple<List<Entry>, bool>> Playlist(string id, int from = 0)
        {
            var r = await Call("GET", "/playlists/" + E(id) + "/items?limit=50&offset=" + from);
            return Tuple.Create(Songs(L(r, "items").Select(i => D(i, "item") ?? D(i, "track"))), S(r as Dictionary<string, object>, "next") != null);
        }

        public async Task<Tuple<List<Entry>, bool>> LikedSongs(int from = 0)
        {
            var r = await Call("GET", "/me/tracks?limit=50&offset=" + from);
            return Tuple.Create(Songs(L(r, "items").Select(i => D(i, "track"))), S(r as Dictionary<string, object>, "next") != null);
        }

        static Entry Disc(Dictionary<string, object> a)
        {
            string year = S(a, "release_date"), who = string.Join(", ", L(a, "artists").Select(x => S(x, "name")));
            return new Entry { Id = S(a, "id"), Uri = S(a, "uri"), Title = S(a, "name") ?? "", Sub = who + (year == null || year.Length < 4 ? "" : " · " + year.Substring(0, 4)), Picture = Small(a) };
        }

        public async Task<List<Entry>> Album(string id)
        {
            var a = await Call("GET", "/albums/" + E(id)) as Dictionary<string, object>; string pic = Small(a);
            var l = Songs(L(D(a, "tracks"), "items")); foreach (var e in l) e.Picture = pic;
            return l;
        }

        public async Task<List<Entry>> Artist(string id)
        {
            return L(await Call("GET", "/artists/" + E(id) + "/albums?include_groups=album,single&limit=10"), "items").Where(a => S(a, "id") != null).Select(Disc).ToList();
        }

        /// <summary>Songs, artists, albums and playlists, in this order.</summary>
        public async Task<List<Entry>[]> SearchAll(string text)
        {
            await Me();
            var r = await Call("GET", "/search?type=track,artist,album,playlist&limit=6&q=" + E(text.Length > 250 ? text.Substring(0, 250) : text));
            return new[]
            {
                Songs(L(D(r, "tracks"), "items")),
                L(D(r, "artists"), "items").Where(a => S(a, "id") != null).Take(4).Select(a => new Entry { Id = S(a, "id"), Uri = S(a, "uri"), Title = S(a, "name") ?? "", Sub = Lang.T("Artist", "Artista"), Picture = Small(a) }).ToList(),
                L(D(r, "albums"), "items").Where(a => S(a, "id") != null).Take(4).Select(Disc).ToList(),
                L(D(r, "playlists"), "items").Where(a => S(a, "id") != null).Take(4).Select(p => List(p, me)).ToList()
            };
        }

        public async Task<NowPlaying> Now()
        {
            var r = await Call("GET", "/me/player") as Dictionary<string, object>; var d = D(r, "device"); var song = D(r, "item");
            return new NowPlaying { Song = song == null ? null : Song(song), Device = S(d, "name"), DeviceId = S(d, "id"), Volume = (int)Num(d, "volume_percent", 0), CanVolume = true.Equals(V(d, "supports_volume")),
                Context = S(D(r, "context"), "uri"), Repeat = S(r, "repeat_state"), Shuffle = true.Equals(V(r, "shuffle_state")), Playing = true.Equals(V(r, "is_playing")), Progress = (int)Num(r, "progress_ms", 0), Duration = (int)Num(song, "duration_ms", 0) };
        }

        public Task Volume(int percent) { return Call("PUT", "/me/player/volume?volume_percent=" + percent); }
        public Task Shuffle(bool on) { return Call("PUT", "/me/player/shuffle?state=" + (on ? "true" : "false")); }
        /// <summary>To a song of the queue: Spotify has no way there but going past the ones before it.</summary>
        public async Task Jump(int songs) { for (int i = 0; i < songs; i++) { if (i > 0) await Task.Delay(180); await Call("POST", "/me/player/next"); } }
        public Task AddTo(string playlist, string uri) { return Call("POST", "/playlists/" + E(playlist) + "/items", new { uris = new[] { uri } }); }
        public Task RemoveFrom(string playlist, string uri) { return Call("DELETE", "/playlists/" + E(playlist) + "/items", new { items = new[] { new { uri = uri } } }); }

        public async Task<List<Entry>> Recent()
        {
            return Songs(L(await Call("GET", "/me/player/recently-played?limit=50"), "items").Select(i => D(i, "track"))).GroupBy(e => e.Uri).Select(g => g.First()).ToList();
        }

        public async Task<List<Entry>> Search(string text)
        {
            return Songs(L(D(await Call("GET", "/search?type=track&limit=10&q=" + E(text.Length > 250 ? text.Substring(0, 250) : text)), "tracks"), "items"));
        }

        public async Task<List<Entry>> Devices()
        {
            return L(await Call("GET", "/me/player/devices"), "devices").Where(d => S(d, "id") != null && !true.Equals(V(d, "is_restricted")))
                .Select(d => new Entry { Id = S(d, "id"), Title = S(d, "name"), Sub = S(d, "type"), Active = true.Equals(V(d, "is_active")) }).ToList();
        }

        public Task UseDevice(string id) { return Call("PUT", "/me/player", new { device_ids = new[] { id } }); }
        public Task Enqueue(string uri) { return Call("POST", "/me/player/queue?uri=" + E(uri)); }
        /// <summary>One song, or one inside a playlist (`context`), which then goes on from it.</summary>
        public Task PlayThese(string[] uris) { return Start(new { uris = uris }); }
        /// <summary>Where it's already playing: without asking for the devices first.</summary>
        public Task PlayNow(string[] uris) { return Call("PUT", "/me/player/play", new { uris = uris }); }
        public Task PlayNow(string context, string from) { return Call("PUT", "/me/player/play", new { context_uri = context, offset = new { uri = from } }); }
        public Task Play(string uri, string context = null)
        {
            return Start(context == null ? new { uris = new[] { uri } } : uri == null ? (object)new { context_uri = context } : new { context_uri = context, offset = new { uri = uri } });
        }

        async Task Start(object what)
        {
            string on = "";
            // Nothing in use: this computer's own Spotify, when it's open. Never another device on its own.
            var all = await Call("GET", "/me/player/devices");
            var open = L(all, "devices").ToList();
            if (!open.Any(d => true.Equals(V(d, "is_active"))))
            {
                var here = open.FirstOrDefault(d => string.Equals(S(d, "name"), Environment.MachineName, StringComparison.OrdinalIgnoreCase));
                if (here != null) on = "?device_id=" + E(S(here, "id"));
            }
            await Call("PUT", "/me/player/play" + on, what);
        }
        public async Task<bool> Liked(string uri)
        {
            var a = await Call("GET", "/me/library/contains?uris=" + E(uri)) as IEnumerable;
            return a != null && a.OfType<bool>().FirstOrDefault();
        }
        public Task Like(string uri, bool on) { return Call(on ? "PUT" : "DELETE", "/me/library?uris=" + E(uri)); }
    }
}
