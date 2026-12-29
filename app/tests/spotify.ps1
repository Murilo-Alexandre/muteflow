# Checks the player's Spotify part against a small server on this computer that answers like Spotify's documentation.
# Nothing is sent to Spotify and no account is needed.
$ErrorActionPreference = 'Stop'
$env:VITRA_HOME = Join-Path $PSScriptRoot '..\bin'
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Join-Path $env:VITRA_HOME 'Vitra.dll')))
Add-Type -TypeDefinition @'
using System; using System.Collections.Generic; using System.IO; using System.Net; using System.Net.Sockets; using System.Text; using System.Threading;
public static class Fake {
  public static List<string> Log = new List<string>(); public static int Port; public static string Mode = "", Grant = ""; public static int Tokens;
  public static string Now = "0", Next = "1,2", Ctx = "", Mixed = "false";
  static TcpListener l;
  public static void Start() { l = new TcpListener(IPAddress.Loopback, 0); l.Start(); Port = ((IPEndPoint)l.LocalEndpoint).Port; var t = new Thread(Loop); t.IsBackground = true; t.Start(); }
  static void Loop() { for (;;) { TcpClient c; try { c = l.AcceptTcpClient(); } catch { return; } ThreadPool.QueueUserWorkItem(o => { try { One(c); } catch { } }); } }
  static void One(TcpClient c) { using (c) { var s = c.GetStream(); var b = new List<byte>(); int k; string head;
      while ((k = s.ReadByte()) >= 0) { b.Add((byte)k); int n = b.Count; if (n > 3 && b[n-1] == 10 && b[n-2] == 13 && b[n-3] == 10) break; }
      head = Encoding.ASCII.GetString(b.ToArray()); int len = 0; bool wait = false; string auth = "";
      foreach (var h in head.Split('\n')) { if (h.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase)) len = int.Parse(h.Substring(15)); if (h.StartsWith("Expect:", StringComparison.OrdinalIgnoreCase)) wait = true; if (h.StartsWith("Authorization:", StringComparison.OrdinalIgnoreCase)) auth = h.Substring(14).Trim(); }
      if (wait) { var go = Encoding.ASCII.GetBytes("HTTP/1.1 100 Continue\r\n\r\n"); s.Write(go, 0, go.Length); }
      var body = new byte[len]; for (int i = 0; i < len; ) i += s.Read(body, i, len - i);
      string line = head.Split('\r')[0], path = line.Split(' ')[1], what = line.Split(' ')[0] + " " + path; lock (Log) Log.Add(what + " " + Encoding.UTF8.GetString(body));
      int code = 200; string r = "";
      const string song = "{\"uri\":\"spotify:track:NN\",\"id\":\"NN\",\"name\":\"Song NN\",\"artists\":[{\"name\":\"A\"},{\"name\":\"B\"}],\"album\":{\"images\":[]}}";
      if (path == "/api/token") { Tokens++; if (Mode == "expired") { code = 400; r = "{\"error\":\"invalid_grant\"}"; } else r = "{\"access_token\":\"t" + Tokens + "\",\"expires_in\":3600" + (Grant == "" ? "" : ",\"scope\":\"" + Grant + "\"") + (Tokens == 1 || Mode == "rotate" ? ",\"refresh_token\":\"r" + Tokens + "\"" : "") + "}"; }
      else if (auth != "Bearer t" + Tokens || Mode == "401") { code = 401; if (Mode == "401") Mode = ""; r = "{\"error\":{\"status\":401,\"message\":\"The access token expired\"}}"; }
      else if (Mode == "429") { code = 429; r = "{\"error\":{\"status\":429}}"; }
      else if (Mode == "nodevice") { code = 404; r = "{\"error\":{\"status\":404,\"reason\":\"NO_ACTIVE_DEVICE\"}}"; }
      else if (what.StartsWith("GET /v1/me/player/queue")) r = "{\"currently_playing\":" + song.Replace("NN", Now) + ",\"queue\":[" + string.Join(",", Array.ConvertAll(Next.Split(','), n => song.Replace("NN", n))) + "]}";
      else if (what == "GET /v1/me") r = "{\"id\":\"u1\"}";
      else if (what == "GET /v1/me/player") r = "{\"device\":{\"id\":\"d1\",\"name\":\"PC\",\"volume_percent\":40,\"supports_volume\":true},\"is_playing\":true,\"shuffle_state\":" + Mixed + (Ctx == "" ? "" : ",\"context\":{\"uri\":\"" + Ctx + "\"}") + ",\"item\":" + song.Replace("NN", Now) + "}";
      else if (what.StartsWith("GET /v1/me/tracks")) r = "{\"items\":[{\"track\":" + song.Replace("NN", "5") + "}],\"next\":\"x\"}";
      else if (what.StartsWith("GET /v1/albums/a1")) r = "{\"id\":\"a1\",\"images\":[{\"url\":\"https://i.scdn.co/none\"}],\"tracks\":{\"items\":[" + song.Replace("NN", "4") + "]}}";
      else if (what.StartsWith("GET /v1/artists/r1/albums")) r = "{\"items\":[{\"id\":\"a1\",\"uri\":\"spotify:album:a1\",\"name\":\"Disc\",\"release_date\":\"1999-01-01\",\"artists\":[{\"name\":\"A\"}]}]}";
      else if (what.StartsWith("POST /v1/playlists/p1/items") || what.StartsWith("DELETE /v1/playlists/p1/items")) r = "{\"snapshot_id\":\"s\"}";
      else if (what.StartsWith("GET /v1/me/playlists")) r = "{\"items\":[null,{\"id\":\"p1\",\"uri\":\"spotify:playlist:p1\",\"name\":\"List\",\"images\":null,\"owner\":{\"id\":\"u1\",\"display_name\":\"me\"}}]}";
      else if (what.StartsWith("GET /v1/playlists/p1/items")) r = "{\"items\":[{\"item\":" + song.Replace("NN", "7") + "},{\"item\":null}]}";
      else if (what.StartsWith("GET /v1/me/player/recently-played")) r = "{\"items\":[{\"track\":" + song.Replace("NN", "8") + "},{\"track\":" + song.Replace("NN", "8") + "}]}";
      else if (what.StartsWith("GET /v1/search")) r = "{\"tracks\":{\"items\":[" + song.Replace("NN", "9") + "]},\"artists\":{\"items\":[{\"id\":\"r1\",\"uri\":\"spotify:artist:r1\",\"name\":\"Who\tX\"}]},\"albums\":{\"items\":[null]},\"playlists\":{\"items\":[null]}}";
      else if (what.StartsWith("GET /v1/me/player/devices")) r = "{\"devices\":[{\"id\":\"d1\",\"name\":\"PC\",\"type\":\"Computer\",\"is_active\":true,\"is_restricted\":false},{\"id\":null,\"name\":\"x\"}]}";
      else if (what.StartsWith("GET /v1/me/library/contains")) r = "[true]";
      else if (what.StartsWith("PUT /v1/me/player") || what.StartsWith("POST /v1/me/player/")) code = 204;
      else if (!what.Contains("/v1/me/library?")) code = 400;
      var bytes = Encoding.UTF8.GetBytes(r); var top = Encoding.ASCII.GetBytes("HTTP/1.1 " + code + " X\r\nContent-Type: application/json\r\n" + (code == 204 ? "" : "Content-Length: " + bytes.Length + "\r\n") + "Connection: close\r\n\r\n");
      s.Write(top, 0, top.Length); if (code != 204) s.Write(bytes, 0, bytes.Length); } }
  // The person's browser: follows the page's answer back to the app; first, a stranger knocks.
  public static string Opened; public static Action<string> Browser = u => { Opened = u; string back = null, state = null; foreach (var p in new Uri(u).Query.Substring(1).Split('&')) { var kv = p.Split('='); if (kv[0] == "redirect_uri") back = Uri.UnescapeDataString(kv[1]); if (kv[0] == "state") state = kv[1]; }
    ThreadPool.QueueUserWorkItem(o => { using (var w = new WebClient()) { try { w.DownloadString(back + "?code=bad&state=wrong"); } catch (WebException) { Log.Add("stranger refused"); } try { Log.Add(w.DownloadString(back + (Mode == "deny" ? "?error=access_denied&state=" : "?code=c1&state=") + state).Contains("<!doctype") ? "page shown" : "no page"); } catch (WebException e) { Log.Add("no page: " + e.Message); } } }); };
}
'@
$bad = 0; function Check($what, $ok) { if (-not $ok) { $script:bad++ }; '{0} {1}' -f $(if ($ok) { 'ok  ' } else { 'FAIL' }), $what }
function Fails($f) { try { & $f; '' } catch { $_.Exception.GetBaseException().Message } }
function New-Spotify([string]$u) { $T.GetConstructors()[0].Invoke([object[]]($u.PSObject.BaseObject, ([string]$dir).PSObject.BaseObject)) }
function Sent($p) { @([Fake]::Log | ? { $_ -like $p }).Count -gt 0 }
$dir = Join-Path $env:TEMP "vitra-spotify-test-$PID"; [Fake]::Start(); $url = "http://127.0.0.1:$([Fake]::Port)"
$T = $asm.GetType('Vitra.Music.Spotify'); $before = $T::ClientId
try {
    $T::ClientId = '0123456789abcdef0123456789abcdef'
    $s = (New-Spotify $url); $s.OpenBrowser = [Fake]::Browser
    Check 'starts signed out' (-not $s.SignedIn); Check 'asks to connect' ((Fails { $s.Queue().GetAwaiter().GetResult() }) -ne '')
    [Fake]::Mode = 'deny'; Check 'permission not given' ((Fails { $s.SignIn().GetAwaiter().GetResult() }) -ne '' -and -not $s.SignedIn)
    [Fake]::Mode = ''; $s.SignIn().GetAwaiter().GetResult(); Start-Sleep -Milliseconds 200
    Check 'signed in, with PKCE' ($s.SignedIn -and [Fake]::Opened -match 'code_challenge_method=S256' -and (Sent '*grant_type=authorization_code&code=c1*code_verifier=*')); Check 'another answer is refused' (Sent 'stranger refused')
    $file = [IO.File]::ReadAllText("$dir\spotify.bin"); Check 'kept encrypted' ($file -notmatch 'r1|0123456789abcdef')
    $q = $s.Queue().GetAwaiter().GetResult(); Check 'queue' ($q.Item1.Title -eq 'Song 0' -and $q.Item2.Count -eq 2 -and $q.Item2[0].Sub -eq 'A, B')
    Check 'playlists' (($s.Playlists(0).GetAwaiter().GetResult())[0].Title -eq 'List'); $p = $s.Playlist('p1', 0).GetAwaiter().GetResult(); Check 'playlist items, one gone' ($p.Item1.Count -eq 1 -and -not $p.Item2 -and $p.Item1[0].Title -eq 'Song 7')
    Check 'recent, without repeats' ($s.Recent().GetAwaiter().GetResult().Count -eq 1); Check 'search' ((($s.Search('a & b').GetAwaiter().GetResult())[0].Title -eq 'Song 9') -and (Sent '*q=a%20%26%20b*'))
    $d = $s.Devices().GetAwaiter().GetResult(); Check 'devices' ($d.Count -eq 1 -and $d[0].Active); Check 'liked' $s.Liked('spotify:track:0').GetAwaiter().GetResult()
    $s.Like('spotify:track:0', $false).Wait(); Check 'unlike' (Sent 'DELETE /v1/me/library[?]uris=spotify%3Atrack%3A0*'); $s.Enqueue('spotify:track:1').Wait(); Check 'add to the queue' (Sent 'POST /v1/me/player/queue[?]uri=*')
    $s.Play('spotify:track:1', 'spotify:playlist:p1').Wait(); Check 'play inside a playlist' (Sent 'PUT /v1/me/player/play*"context_uri":"spotify:playlist:p1","offset":{"uri":"spotify:track:1"}*'); $s.UseDevice('d1').Wait(); Check 'change device' (Sent 'PUT /v1/me/player {"device_ids":*d1*')
    # The island's side: a line in, lines out, by the same pipe it uses.
    $M = $asm.GetType('Vitra.Music.MusicService'); $pipe = "vitra-test-$PID"; $m = $M.GetConstructors()[0].Invoke([object[]]($s.PSObject.BaseObject, $pipe, "$dir\covers")); $m.Start()
    function Ask($line) { $c = New-Object IO.Pipes.NamedPipeClientStream '.', $pipe, 'InOut'; $c.Connect(3000); $b = [Text.Encoding]::UTF8.GetBytes("$line`n"); $c.Write($b, 0, $b.Length); $r = New-Object IO.StreamReader $c; $t = $r.ReadToEnd(); $c.Dispose(); $t }
    Check 'pipe: now' ((Ask 'now') -match "^now`tspotify:track:0`t1`tPC`t40`t1`t0"); $a = Ask 'queue'; Check 'pipe: queue' ($a -match "row`tplaying`t0`t" -and ([regex]::Matches($a, "row`tqueued`t")).Count -eq 2)
    $a = Ask 'playlists'; Check 'pipe: playlists, liked songs first, mine marked' ($a -match "^row`tliked`t" -and $a -match "row`tplaylist`tp1`t.*`tm`n"); $a = Ask "liked`t`t0"; Check 'pipe: liked songs, more to come' ($a -match 'Song 5' -and $a -match "more`t50")
    Check 'pipe: album' ((Ask "album`ta1") -match 'Song 4'); Check 'pipe: artist' ((Ask "artist`tr1") -match "row`talbum`ta1`t.*1999"); $a = Ask "search`ta & b"; Check 'pipe: search, tabs cleaned' ($a -match 'Song 9' -and $a -match "row`tartist`tr1`tspotify:artist:r1`tWho X`t")
    Check 'pipe: playlists not changed without permission' ((Ask "pick`tspotify:track:1") -match '^permit'); [void](Ask "jump`t2"); Check 'pipe: goes on in the queue' (@([Fake]::Log | ? { $_ -like 'POST /v1/me/player/next*' }).Count -eq 2)
    [void](Ask "songs`t0`tspotify:track:1`tspotify:track:2"); Check 'pipe: these songs' (Sent 'PUT /v1/me/player/play*{"uris":[[]"spotify:track:1","spotify:track:2"]}*')
    [void](Ask "volume`t140"); Check 'pipe: volume' (Sent 'PUT /v1/me/player/volume[?]volume_percent=100*'); [void](Ask "mix`tspotify:playlist:p1"); Check 'pipe: shuffled' (Sent 'PUT /v1/me/player/shuffle[?]state=true*')
    [Fake]::Grant = 'playlist-modify-private playlist-modify-public'; [Fake]::Mode = '401'; [void](Ask 'now'); Check 'pipe: can change playlists once allowed' ((Ask "pick`tx") -match "row`ttarget`tp1")
    [void](Ask "add`tp1`tspotify:track:1"); Check 'pipe: add to a playlist' (Sent 'POST /v1/playlists/p1/items {"uris":*spotify:track:1*'); [void](Ask "remove`tp1`tspotify:track:1"); Check 'pipe: take out of a playlist' (Sent 'DELETE /v1/playlists/p1/items {"items":*"uri":"spotify:track:1"*')
    # The queue in the person's order: nothing is cut, Spotify gets it where the song changes.
    $m.Plan.Watch = $false; function Songs($a) { ([regex]::Matches($a, "row`tqueued`t(\w+)") | % { $_.Groups[1].Value }) -join ',' }
    function Plays { @([Fake]::Log | ? { $_ -like 'PUT /v1/me/player/play *' }) }
    [Fake]::Ctx = 'spotify:playlist:p1'; [Fake]::Next = '1,2,3,4'; [void](Ask 'queue'); $n = (Plays).Count
    $a = Ask "order`t10`tspotify:track:0`tspotify:track:3`tspotify:track:1`tspotify:track:4"; Check 'queue: moved and taken out, said' ($a -match "^ok`t\w"); $a = Ask 'queue'
    Check 'queue: shown in the new order, the song playing untouched' ((Songs $a) -eq '3,1,4' -and $a -match '^plan' -and (Plays).Count -eq $n)
    [void](Ask "order`t9`tspotify:track:0`tspotify:track:1"); Check 'queue: a late change is ignored' ((Songs (Ask 'queue')) -eq '3,1,4')
    [Fake]::Now = '1'; [Fake]::Next = '2,3,4'; [void](Ask 'now'); Check 'queue: given when the song changes, with what comes after' ((Plays)[-1] -match '\{"uris":\["spotify:track:3","spotify:track:1","spotify:track:4"\]\}')
    [Fake]::Ctx = ''; [Fake]::Now = '3'; [Fake]::Next = '1,4,7'; $a = Ask 'queue'; Check 'queue: then it is Spotify''s own' ((Songs $a) -eq '1,4,7' -and $a -notmatch '^plan')
    [void](Ask "order`t11`tspotify:track:3`tspotify:track:4`tspotify:track:1"); [void](Ask 'next'); Check 'queue: again, and "next" follows it' ((Plays)[-1] -match '\{"uris":\["spotify:track:4","spotify:track:1"')
    [Fake]::Mixed = 'true'; [Fake]::Ctx = 'spotify:playlist:p1'; [Fake]::Now = '0'; [Fake]::Next = '1,2'; [void](Ask 'queue'); [void](Ask "order`t12`tspotify:track:0`tspotify:track:2`tspotify:track:1"); [void](Ask "jump`t2")
    Check 'queue: a song ahead in the new order, shuffle off' ((Plays)[-1] -match '\{"uris":\["spotify:track:1"' -and (Sent 'PUT /v1/me/player/shuffle[?]state=false*'))
    [Fake]::Mixed = 'false'; [Fake]::Next = '1,2'; [void](Ask "order`t13`tspotify:track:0`tspotify:track:2`tspotify:track:1"); $n = (Plays).Count; Start-Sleep -Milliseconds 2600; [Fake]::Ctx = 'spotify:album:x'; [Fake]::Now = '9'; [void](Ask 'now'); Check 'queue: something else started ends it' ((Plays).Count -eq $n -and -not $m.Plan.Active)
    [Fake]::Ctx = 'spotify:playlist:p1'; [Fake]::Mixed = 'true'; [Fake]::Now = '0'; [Fake]::Next = '1,2'; [void](Ask "order`t14`tspotify:track:0`tspotify:track:2"); [void](Ask 'next'); Start-Sleep -Milliseconds 2600; [Fake]::Ctx = ''; [Fake]::Now = '2'; [Fake]::Next = '2'
    [void]$m.Plan.Ending($s.Now().GetAwaiter().GetResult()).GetAwaiter().GetResult(); Check 'queue: at its end the playlist goes on, shuffled again' ((Plays)[-1] -match '"context_uri":"spotify:playlist:p1","offset":\{"uri":"spotify:track:7"' -and @([Fake]::Log | ? { $_ -like 'PUT /v1/me/player/shuffle*' })[-1] -like '*state=true*' -and -not $m.Plan.Active)
    [Fake]::Mixed = 'false'; [Fake]::Ctx = ''; [Fake]::Now = '0'; [Fake]::Next = '1,2'
    $V = $asm.GetType('Vitra.Music.Covers'); Check 'pictures only from Spotify' ($V::Trusted('https://i.scdn.co/image/a') -and -not $V::Trusted('http://i.scdn.co/a') -and -not $V::Trusted('https://evil.example/scdn.co') -and -not $V::Trusted('file:///c:/a'))
    [Fake]::Grant = ''; [Fake]::Mode = '401'; Check 'renews by itself' ($s.Queue().GetAwaiter().GetResult().Item2.Count -eq 2)
    [Fake]::Mode = '429'; Check 'says to wait' ((Fails { $s.Queue().GetAwaiter().GetResult() }) -match 'espera|wait'); [Fake]::Mode = 'nodevice'; Check 'says to open Spotify' ((Fails { $s.Play('spotify:track:1', $null).Wait() }) -match 'Spotify')
    [Fake]::Mode = 'rotate'; $n = (New-Spotify $url); Check 'still signed in after a restart' $n.SignedIn; [void]$n.Queue().GetAwaiter().GetResult(); [Fake]::Mode = ''; $n = (New-Spotify $url); [void]$n.Queue().GetAwaiter().GetResult(); Check 'uses the newest permission' (Sent "*refresh_token=r$([Fake]::Tokens - 1)*")
    [Fake]::Mode = 'expired'; $n = (New-Spotify $url); Check 'expired: asks to connect again' ((Fails { $n.Queue().GetAwaiter().GetResult() }) -ne '' -and -not $n.SignedIn -and -not (Test-Path "$dir\spotify.bin"))
    $off = (New-Spotify 'http://127.0.0.1:9'); $off.OpenBrowser = [Fake]::Browser; Check 'out of reach: says so' ((Fails { $off.SignIn().GetAwaiter().GetResult() }) -match 'Spotify')
    $S = $asm.GetType('Vitra.Music.Sessions'); $w = [string[]]('Some video - YouTube - Google Chrome', 'Tune | YouTube Music'); Check 'tells YouTube and YouTube Music apart' ($S::Service('Some video', $w) -eq 'YouTube' -and $S::Service('Tune', $w) -eq 'YouTube Music' -and $S::Service('Other', $w) -eq $null)
} finally { $T::ClientId = $before; Remove-Item $dir -Recurse -Force -ErrorAction SilentlyContinue }
"$bad failure(s)"; exit $bad
