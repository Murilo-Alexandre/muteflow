# Checks the player's Spotify part against a small server on this computer that answers like Spotify's documentation.
# Nothing is sent to Spotify and no account is needed.
$ErrorActionPreference = 'Stop'
$env:VITRA_HOME = Join-Path $PSScriptRoot '..\bin'
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Join-Path $env:VITRA_HOME 'Vitra.dll')))
Add-Type -TypeDefinition @'
using System; using System.Collections.Generic; using System.IO; using System.Net; using System.Net.Sockets; using System.Text; using System.Threading;
public static class Fake {
  public static List<string> Log = new List<string>(); public static int Port; public static string Mode = ""; public static int Tokens;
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
      if (path == "/api/token") { Tokens++; if (Mode == "expired") { code = 400; r = "{\"error\":\"invalid_grant\"}"; } else r = "{\"access_token\":\"t" + Tokens + "\",\"expires_in\":3600" + (Tokens == 1 || Mode == "rotate" ? ",\"refresh_token\":\"r" + Tokens + "\"" : "") + "}"; }
      else if (auth != "Bearer t" + Tokens || Mode == "401") { code = 401; if (Mode == "401") Mode = ""; r = "{\"error\":{\"status\":401,\"message\":\"The access token expired\"}}"; }
      else if (Mode == "429") { code = 429; r = "{\"error\":{\"status\":429}}"; }
      else if (Mode == "nodevice") { code = 404; r = "{\"error\":{\"status\":404,\"reason\":\"NO_ACTIVE_DEVICE\"}}"; }
      else if (what.StartsWith("GET /v1/me/player/queue")) r = "{\"currently_playing\":" + song.Replace("NN", "0") + ",\"queue\":[" + song.Replace("NN", "1") + "," + song.Replace("NN", "2") + "]}";
      else if (what.StartsWith("GET /v1/me/playlists")) r = "{\"items\":[null,{\"id\":\"p1\",\"uri\":\"spotify:playlist:p1\",\"name\":\"List\",\"images\":null,\"owner\":{\"display_name\":\"me\"}}]}";
      else if (what.StartsWith("GET /v1/playlists/p1/items")) r = "{\"items\":[{\"item\":" + song.Replace("NN", "7") + "},{\"item\":null}]}";
      else if (what.StartsWith("GET /v1/me/player/recently-played")) r = "{\"items\":[{\"track\":" + song.Replace("NN", "8") + "},{\"track\":" + song.Replace("NN", "8") + "}]}";
      else if (what.StartsWith("GET /v1/search")) r = "{\"tracks\":{\"items\":[" + song.Replace("NN", "9") + "]}}";
      else if (what.StartsWith("GET /v1/me/player/devices")) r = "{\"devices\":[{\"id\":\"d1\",\"name\":\"PC\",\"type\":\"Computer\",\"is_active\":true,\"is_restricted\":false},{\"id\":null,\"name\":\"x\"}]}";
      else if (what.StartsWith("GET /v1/me/library/contains")) r = "[true]";
      else if (what.StartsWith("PUT /v1/me/player") || what.StartsWith("POST /v1/me/player/queue")) code = 204;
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
    Check 'playlists' (($s.Playlists(0).GetAwaiter().GetResult())[0].Title -eq 'List'); $p = $s.Playlist('p1', 0).GetAwaiter().GetResult(); Check 'playlist items, one gone' ($p.Count -eq 1 -and $p[0].Title -eq 'Song 7')
    Check 'recent, without repeats' ($s.Recent().GetAwaiter().GetResult().Count -eq 1); Check 'search' ((($s.Search('a & b').GetAwaiter().GetResult())[0].Title -eq 'Song 9') -and (Sent '*q=a%20%26%20b*'))
    $d = $s.Devices().GetAwaiter().GetResult(); Check 'devices' ($d.Count -eq 1 -and $d[0].Active); Check 'liked' $s.Liked('spotify:track:0').GetAwaiter().GetResult()
    $s.Like('spotify:track:0', $false).Wait(); Check 'unlike' (Sent 'DELETE /v1/me/library[?]uris=spotify%3Atrack%3A0*'); $s.Enqueue('spotify:track:1').Wait(); Check 'add to the queue' (Sent 'POST /v1/me/player/queue[?]uri=*')
    $s.Play('spotify:track:1', 'spotify:playlist:p1').Wait(); Check 'play inside a playlist' (Sent 'PUT /v1/me/player/play*"context_uri":"spotify:playlist:p1","offset":{"uri":"spotify:track:1"}*'); $s.UseDevice('d1').Wait(); Check 'change device' (Sent 'PUT /v1/me/player {"device_ids":*d1*')
    [Fake]::Mode = '401'; Check 'renews by itself' ($s.Queue().GetAwaiter().GetResult().Item2.Count -eq 2)
    [Fake]::Mode = '429'; Check 'says to wait' ((Fails { $s.Queue().GetAwaiter().GetResult() }) -match 'espera|wait'); [Fake]::Mode = 'nodevice'; Check 'says to open Spotify' ((Fails { $s.Play('spotify:track:1', $null).Wait() }) -match 'Spotify')
    [Fake]::Mode = 'rotate'; $n = (New-Spotify $url); Check 'still signed in after a restart' $n.SignedIn; [void]$n.Queue().GetAwaiter().GetResult(); [Fake]::Mode = ''; $n = (New-Spotify $url); [void]$n.Queue().GetAwaiter().GetResult(); Check 'uses the newest permission' (Sent "*refresh_token=r$([Fake]::Tokens - 1)*")
    [Fake]::Mode = 'expired'; $n = (New-Spotify $url); Check 'expired: asks to connect again' ((Fails { $n.Queue().GetAwaiter().GetResult() }) -ne '' -and -not $n.SignedIn -and -not (Test-Path "$dir\spotify.bin"))
    $off = (New-Spotify 'http://127.0.0.1:9'); $off.OpenBrowser = [Fake]::Browser; Check 'out of reach: says so' ((Fails { $off.SignIn().GetAwaiter().GetResult() }) -match 'Spotify')
    $S = $asm.GetType('Vitra.Music.Sessions'); $w = [string[]]('Some video - YouTube - Google Chrome', 'Tune | YouTube Music'); Check 'tells YouTube and YouTube Music apart' ($S::Service('Some video', $w) -eq 'YouTube' -and $S::Service('Tune', $w) -eq 'YouTube Music' -and $S::Service('Other', $w) -eq $null)
} finally { $T::ClientId = $before; Remove-Item $dir -Recurse -Force -ErrorAction SilentlyContinue }
"$bad failure(s)"; exit $bad
