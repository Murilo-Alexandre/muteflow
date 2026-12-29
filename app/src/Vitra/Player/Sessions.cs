using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;
using MuteFlow;
using Windows.Media.Control;
using Player = Windows.Media.Control.GlobalSystemMediaTransportControlsSession;

namespace Vitra.Music
{
    /// <summary>Something playing, as Windows tells it: each app, and each browser tab that the browser reports apart.</summary>
    public sealed class Playing
    {
        public Player Session;
        public string App, Service, Title, Artist;
        public bool On, CanNext, CanPrevious, CanSeek;
        public double Position, Length;
        public BitmapSource Picture;
    }

    /// <summary>Windows' own asynchronous calls as tasks: this compiler doesn't match them with .NET's own bridge.</summary>
    static class Async
    {
        public static Task<T> Wait_<T>(this global::Windows.Foundation.IAsyncOperation<T> op)
        {
            var t = new TaskCompletionSource<T>();
            op.Completed = (o, how) =>
            {
                try { if (how == global::Windows.Foundation.AsyncStatus.Completed) t.TrySetResult(o.GetResults()); else t.TrySetException(o.ErrorCode ?? new OperationCanceledException()); }
                catch (Exception ex) { t.TrySetException(ex); }
            };
            return t.Task;
        }
    }

    public static class Sessions
    {
        static GlobalSystemMediaTransportControlsSessionManager manager;

        public static async Task<List<Playing>> Read()
        {
            var all = new List<Playing>();
            if (manager == null) manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync().Wait_();
            var windows = new Lazy<List<string>>(Titles);
            foreach (var s in manager.GetSessions())
            {
                try
                {
                    var p = new Playing { Session = s, App = Name(s.SourceAppUserModelId) };
                    var i = await s.TryGetMediaPropertiesAsync().Wait_();
                    if (i != null)
                    {
                        p.Title = i.Title; p.Artist = i.Artist;
                        if (i.Thumbnail != null) p.Picture = await Read(i.Thumbnail);
                    }
                    var b = s.GetPlaybackInfo();
                    p.On = b.PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
                    p.CanNext = b.Controls.IsNextEnabled; p.CanPrevious = b.Controls.IsPreviousEnabled; p.CanSeek = b.Controls.IsPlaybackPositionEnabled;
                    var t = s.GetTimelineProperties();
                    p.Length = (t.EndTime - t.StartTime).TotalSeconds;
                    p.Position = (t.Position - t.StartTime).TotalSeconds;
                    if (p.On && p.Length > 0) p.Position = Math.Min(p.Length, p.Position + Math.Max(0, (DateTimeOffset.Now - t.LastUpdatedTime).TotalSeconds));
                    p.Service = p.App == "Spotify" ? "Spotify" : Service(p.Title, windows.Value) ?? p.App;
                    all.Add(p);
                }
                catch (Exception ex) { Log.Error("A media session", ex); }
            }
            return all;
        }

        /// <summary>Milliseconds to the end of this song, if this computer's Spotify plays it now; -1 otherwise.</summary>
        public static async Task<int> SpotifyLeft(string title)
        {
            try
            {
                if (manager == null) manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync().Wait_();
                foreach (var s in manager.GetSessions().Where(x => Name(x.SourceAppUserModelId) == "Spotify"))
                {
                    if (s.GetPlaybackInfo().PlaybackStatus != GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing) continue;
                    var i = await s.TryGetMediaPropertiesAsync().Wait_(); var t = s.GetTimelineProperties();
                    if (i == null || i.Title != title || t.EndTime <= t.StartTime) continue;
                    return (int)Math.Max(0, (t.EndTime - t.Position - (DateTimeOffset.Now - t.LastUpdatedTime)).TotalMilliseconds);
                }
            }
            catch (Exception ex) { Log.Info("Spotify's place: " + ex.Message); }
            return -1;
        }

        static async Task<BitmapSource> Read(global::Windows.Storage.Streams.IRandomAccessStreamReference r)
        {
            try
            {
                using (var s = await r.OpenReadAsync().Wait_())
                {
                    if (s.Size == 0 || s.Size > 12 << 20) return null;
                    var bytes = new byte[(int)s.Size];
                    using (var d = new global::Windows.Storage.Streams.DataReader(s.GetInputStreamAt(0))) { await d.LoadAsync((uint)bytes.Length).Wait_(); d.ReadBytes(bytes); }
                    var b = new BitmapImage(); b.BeginInit(); b.CacheOption = BitmapCacheOption.OnLoad; b.DecodePixelWidth = 220; b.StreamSource = new MemoryStream(bytes); b.EndInit(); b.Freeze();
                    return b;
                }
            }
            catch (Exception) { return null; } // not a picture, or gone meanwhile
        }

        static string Name(string id)
        {
            string l = (id ?? "").ToLowerInvariant();
            foreach (var k in new[] { "spotify:Spotify", "chrome:Chrome", "msedge:Edge", "firefox:Firefox", "brave:Brave", "opera:Opera", "vivaldi:Vivaldi", "vlc:VLC", "zunemusic:Media Player", "itunes:iTunes", "applemusic:Apple Music", "deezer:Deezer", "tidal:TIDAL" })
                if (l.Contains(k.Split(':')[0])) return k.Split(':')[1];
            string n = (id ?? "").Split('!')[0].Split('\\').Last();
            return n.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) ? n.Substring(0, n.Length - 4) : n;
        }

        /// <summary>The site, when a window's title says it: the browser tells Windows only the song. A tab behind
        /// others has no window title, so it stays with the browser's name.</summary>
        public static string Service(string title, IEnumerable<string> windows)
        {
            if (string.IsNullOrEmpty(title)) return null;
            foreach (var w in windows)
            {
                if (w.IndexOf(title, StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (w.IndexOf("YouTube Music", StringComparison.OrdinalIgnoreCase) >= 0) return "YouTube Music";
                if (w.IndexOf("- YouTube", StringComparison.OrdinalIgnoreCase) >= 0) return "YouTube";
            }
            return null;
        }

        delegate bool Each(IntPtr h, IntPtr p);
        [DllImport("user32.dll")] static extern bool EnumWindows(Each f, IntPtr p);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
        static List<string> Titles()
        {
            var l = new List<string>(); var s = new StringBuilder(512);
            EnumWindows((h, p) => { if (IsWindowVisible(h) && GetWindowText(h, s, 512) > 0) l.Add(s.ToString()); return true; }, IntPtr.Zero);
            return l;
        }
    }
}
