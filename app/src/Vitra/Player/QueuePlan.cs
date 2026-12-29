using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MuteFlow;

namespace Vitra.Music
{
    /// <summary>
    /// The queue in the person's own order. Spotify's API shows the queue and adds to it, but can't move or take out a song.
    /// So the order is kept here, and given to Spotify as "play these" where one song gives way to the next: the one
    /// playing is never cut. What Spotify would play after them (the rest of the playlist or album) goes along, when it
    /// can be read; at the end the playlist itself goes on from there, shuffled again if it was.
    /// Playing something else, here or on another device, ends it.
    /// </summary>
    public sealed class QueuePlan
    {
        const int Most = 100, Soon = 2400;
        readonly Spotify spotify;
        readonly SemaphoreSlim one = new SemaphoreSlim(1);
        List<Entry> songs = new List<Entry>();      // the order wanted, after the song playing
        List<Entry> own = new List<Entry>();        // what Spotify itself would play, in its order
        List<Entry> rest = new List<Entry>();       // of the same playlist or album, after them
        List<Entry> sent = new List<Entry>();       // the last order given: Spotify calls it no playlist
        Dictionary<string, Entry> known = new Dictionary<string, Entry>();
        Entry anchor, mark; string context, home; bool homeShuffled, markPlayed; bool given, shuffled; long last; int turn; DateTime settling;
        /// <summary>For the tests: they take the steps themselves.</summary>
        public bool Watch = true;

        /// <summary>Spotify may play a song under another address than the one asked for (another release of it).</summary>
        static bool Same(Entry a, Entry b) { return a != null && b != null && (a.Uri == b.Uri || (a.Title == b.Title && a.Sub == b.Sub)); }

        public QueuePlan(Spotify spotify) { this.spotify = spotify; }
        public bool Active { get; private set; }
        /// <summary>Spotify hasn't been told yet.</summary>
        public bool Waiting { get { return Active && !given; } }

        /// <summary>Something is to be given at this song's end: the order, or the playlist after its last song.</summary>
        bool Due { get { return Active && (!given || (songs.Count == 0 && home != null)); } }

        public void Clear() { Active = false; turn++; }

        async Task<T> Alone<T>(Func<Task<T>> what) { await one.WaitAsync(); try { return await what(); } finally { one.Release(); } }

        /// <summary>The queue to show: this order while Spotify doesn't have it.</summary>
        public Task<Tuple<Entry, List<Entry>>> Show()
        {
            return Alone(async () =>
            {
                var q = await spotify.Queue();
                foreach (var e in q.Item2) known[e.Uri] = e;
                if (Waiting && q.Item1 != null && !Same(q.Item1, anchor)) await Step(await spotify.Now());
                return Waiting ? Tuple.Create(q.Item1, songs.ToList()) : q;
            });
        }

        /// <summary>`when` grows with each change: one that arrives late doesn't undo a newer one. True when it starts to wait for the next song.</summary>
        public Task<bool> Set(long when, string playing, string[] uris)
        {
            return Alone(async () =>
            {
                if (when <= last) return false;
                last = when;
                bool first = !Waiting;
                var now = await spotify.Now();
                if (now.Song == null) throw new SpotifyException(Lang.T("Nothing is playing on Spotify.", "Nada está tocando no Spotify."));
                if (first)
                {
                    var q = await spotify.Queue();
                    foreach (var e in q.Item2) known[e.Uri] = e;
                    own = q.Item2.ToList();
                }
                var l = uris.Where(known.ContainsKey).Select(u => known[u]).ToList();
                // The song changed while the row was being dragged.
                int at = now.Song.Uri == playing ? -1 : l.FindIndex(e => Same(e, now.Song));
                songs = l.Skip(at + 1).ToList(); anchor = now.Song; given = false; Active = true;
                if (first)
                {
                    int mine = ++turn;
                    var seen = own.Concat(new[] { anchor }).Select(e => e.Uri).ToList();
                    context = now.Context; shuffled = now.Shuffle;
                    if (context != null) { home = context; homeShuffled = now.Shuffle; mark = own.LastOrDefault(); rest = new List<Entry>(); }
                    // An order over the last one: what came after it still does.
                    else if (sent.Any(e => seen.Contains(e.Uri))) rest = sent.Skip(sent.FindLastIndex(e => seen.Contains(e.Uri)) + 1).ToList();
                    else { home = null; rest = new List<Entry>(); }
                    var after = context == null ? Task.FromResult(0) : Rest(context, seen, shuffled, mine);
                    if (Watch) { var watching = Task.Run(() => Follow(mine)); } else await after;
                }
                return first;
            });
        }

        /// <summary>Added by its button: comes right after the song playing, as Spotify does.</summary>
        public Task<bool> Enqueue(string uri)
        {
            return Alone(async () =>
            {
                await spotify.Enqueue(uri);
                if (!Waiting) return true;
                Entry e;
                if (!known.TryGetValue(uri, out e)) { await Task.Delay(300); e = (await spotify.Queue()).Item2.FirstOrDefault(x => x.Uri == uri); }
                if (e != null) { known[uri] = e; songs.Insert(0, e); own.Insert(0, e); }
                return true;
            });
        }

        /// <summary>To the next song, or some songs ahead, of this order. False when there is none: Spotify's own is used.</summary>
        public Task<bool> Go(int ahead)
        {
            return Alone(async () =>
            {
                if (!Waiting || songs.Count < ahead) return false;
                songs.RemoveRange(0, ahead - 1);
                await Give(shuffled);
                return true;
            });
        }

        async Task Give(bool shuffle)
        {
            var all = songs.Concat(rest).ToList();
            if (home != null)
            {
                // The playlist goes on from its last song here, which is then not played twice.
                markPlayed = all.Count < 2 || mark == null || !Same(all[all.Count - 1], mark);
                if (!markPlayed) all.RemoveAt(all.Count - 1);
            }
            all = all.Take(Most).ToList();
            if (all.Count == 0) { await Home(); return; }
            // (Shuffled, Spotify would mix this order too.)
            if (shuffle) { await spotify.Shuffle(false); shuffled = false; }
            await spotify.PlayNow(all.Select(e => e.Uri).ToArray());
            sent = all; given = true; anchor = all[0]; context = null; settling = DateTime.UtcNow.AddSeconds(2.5);
            songs = all.Skip(1).ToList();
            if (songs.Count == 0 && home == null) Clear();
        }

        /// <summary>Back to the playlist, after this order.</summary>
        async Task Home()
        {
            string to = home; var from = mark; bool past = markPlayed;
            Clear(); home = null;
            if (to == null || from == null) return;
            if (homeShuffled) await spotify.Shuffle(true);
            await spotify.PlayNow(to, from.Uri);
            if (past) await spotify.Jump(1);
        }

        /// <summary>What Spotify plays now, against what should.</summary>
        async Task Step(NowPlaying now)
        {
            if (!Active || now.Song == null || Same(now.Song, anchor) || DateTime.UtcNow < settling) return;
            if (now.Context != context) { Clear(); return; }                 // something else was started
            if (songs.Count > 0 && Same(songs[0], now.Song))
            {
                anchor = now.Song; songs.RemoveAt(0);
                int mine = own.FindIndex(e => Same(e, now.Song)); if (mine >= 0) own.RemoveRange(0, mine + 1);
                if (songs.Count == 0 && given && home == null) Clear();
                return;
            }
            // Spotify's own next one (or some presses of "next"), or a song chosen by hand.
            int place = own.FindIndex(e => Same(e, now.Song));
            if (given) { int to = songs.FindIndex(e => Same(e, now.Song)); if (to >= 0) { anchor = now.Song; songs.RemoveRange(0, to + 1); if (songs.Count == 0 && home == null) Clear(); return; } }
            if (place < 0 || (!given && place > 2)) { Clear(); return; }
            own.RemoveRange(0, place + 1);
            await Give(now.Shuffle);
        }

        public Task<bool> Check(NowPlaying now) { return Alone(async () => { await Step(now); return Active; }); }

        /// <summary>The song is ending: the next one is given now, unless Spotify's is the same.</summary>
        public Task<bool> Ending(NowPlaying now)
        {
            return Alone(async () =>
            {
                if (!Due || now.Song == null || !Same(now.Song, anchor) || now.Repeat == "track") return false;
                if (given) { await Home(); return true; }
                if (songs.Count > 0 && own.Count > 0 && Same(songs[0], own[0])) return false;
                await Give(now.Shuffle);
                return true;
            });
        }

        async Task Follow(int mine)
        {
            for (int failed = 0, idle = 0; Active && turn == mine && failed < 6 && idle < 400;)
            {
                int wait = 3000;
                try
                {
                    var trip = Stopwatch.StartNew(); var now = await spotify.Now(); int took = (int)trip.ElapsedMilliseconds;
                    if (!await Check(now)) break;
                    failed = 0; idle = now.Playing ? 0 : idle + 1;
                    int left = now.Duration - now.Progress - took / 2;
                    int here = !Due || now.Song == null ? -1 : await Sessions.SpotifyLeft(now.Song.Title);
                    if (here >= 0)
                    {
                        // Playing on this computer: Windows knows the place exactly (Spotify's answers can be seconds behind),
                        // and Spotify is asked much less.
                        int lead = Math.Min(900, 200 + took); var watch = Stopwatch.StartNew();
                        while (turn == mine && here > lead && watch.ElapsedMilliseconds < 12000)
                        {
                            await Task.Delay(Math.Max(30, Math.Min(400, here - lead)));
                            here = await Sessions.SpotifyLeft(now.Song.Title);
                        }
                        if (turn == mine && here >= 0 && here <= lead) { await Ending(now); wait = 2600; } else wait = 50;
                    }
                    else if (!Due) wait = now.Playing ? Math.Max(1500, Math.Min(45000, left + 800)) : 20000;
                    else if (now.Playing && now.Song != null && now.Duration > 0)
                    {
                        if (left <= Soon)
                        {
                            // (The asking takes its time too.)
                            await Task.Delay(Math.Max(0, left - Math.Min(900, 150 + took)));
                            if (turn == mine) await Ending(now);
                            wait = 2600;
                        }
                        else wait = Math.Min(3000, Math.Max(150, left - Soon + 300));
                    }
                }
                catch (SpotifyException ex) { failed++; wait = 5000 * failed; Log.Info("Queue: " + ex.Message); }
                catch (Exception ex) { Log.Error("Queue", ex); break; }
                await Task.Delay(wait);
            }
            if (turn == mine) Clear();
        }

        /// <summary>The songs of the playlist, album or liked songs that would come after the queue shown.</summary>
        async Task Rest(string from, List<string> seen, bool mixed, int mine)
        {
            try
            {
                var p = (from ?? "").Split(':'); var all = new List<Entry>();
                string kind = p.Length > 1 ? p[1] : "", id = p.Length > 2 ? p[2] : ""; bool liked = p.Contains("collection");
                if (kind == "album") all = await spotify.Album(id);
                else if (kind == "playlist" || liked)
                    for (int page = 0; page < 8 && turn <= mine; page++)
                    {
                        var r = liked ? await spotify.LikedSongs(page * 50) : await spotify.Playlist(id, page * 50);
                        all.AddRange(r.Item1);
                        // In order: enough once the songs after the last one shown are there.
                        if (!r.Item2 || (!mixed && all.Any(e => seen.Contains(e.Uri)) && After(all, seen).Count >= Most)) break;
                    }
                var l = mixed ? Mix(all) : After(all, seen);
                var next = l.Where(e => !seen.Contains(e.Uri) && e.Uri.StartsWith("spotify:")).GroupBy(e => e.Uri).Select(g => g.First()).Take(Most).ToList();
                if (turn == mine && next.Count > 0) { rest = next; mark = next[next.Count - 1]; }
            }
            catch (SpotifyException ex) { Log.Info("Queue's rest: " + ex.Message); } // not a list of theirs: only the songs shown
        }

        static List<Entry> After(List<Entry> all, List<string> seen) { return all.Skip(all.FindLastIndex(e => seen.Contains(e.Uri)) + 1).ToList(); }
        static List<Entry> Mix(List<Entry> l) { var r = new Random(); return l.OrderBy(x => r.Next()).ToList(); }
    }
}
