using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Threading;
using MuteFlow;

namespace Vitra.Capture
{
    /// <summary>What the Snipping Tool says of itself (see mods/vitra-capture.wh.cpp).</summary>
    [StructLayout(LayoutKind.Sequential)]
    struct Said { public int Size, Turn, State, Seconds; public long Stamp; public int Mic, Sound; public Win.Box Region; public int Annotate, Window, Pid, Ask, AskSeq; }

    /// <summary>Waits for the Snipping Tool, without doing anything until it calls. While it records, the panel and the tools exist; then they are gone.</summary>
    sealed class Host : IDisposable
    {
        const int Changed = 1, Print = 2, Search = 3, PanelAsk = 4, Remember = 5; public const int Pause = 1, Stop = 2, Mic = 3, Sound = 4, Discard = 5;
        readonly HwndSource ear; readonly uint message = Win.RegisterWindowMessage("Vitra.Capture"); Session session; readonly DispatcherTimer watch = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        public Said Last; public Session Now { get { return session; } }

        public Host()
        {
            ear = new HwndSource(new HwndSourceParameters("Vitra.Capture.Host") { WindowStyle = unchecked((int)0x80000000), ExtendedWindowStyle = Win.Tool | Win.NoActivate, Width = 0, Height = 0 }); ear.AddHook(Hear); Win.ChangeWindowMessageFilterEx(ear.Handle, message, 1, IntPtr.Zero);
            watch.Tick += delegate { Look(); }; Look(true);
        }

        /// <summary>For the tests: a recording that only the app believes in.</summary>
        public Host(Said said) : this() { Last = said; Begin(); }

        public void Dispose() { watch.Stop(); End(); ear.Dispose(); }

        static bool Read(out Said s)
        {
            s = new Said();
            try { using (var f = MemoryMappedFile.OpenExisting(@"Local\VitraCapture", MemoryMappedFileRights.ReadWrite)) using (var v = f.CreateViewAccessor(0, Marshal.SizeOf(typeof(Said)))) { v.Read(0, out s); if (s.Ask != 0) v.Write((long)Marshal.OffsetOf(typeof(Said), "Ask"), 0); return s.Size >= Marshal.SizeOf(typeof(Said)); } }
            catch (FileNotFoundException) { return false; }
        }

        IntPtr Hear(IntPtr h, int m, IntPtr w, IntPtr l, ref bool done)
        {
            if ((uint)m != message) return IntPtr.Zero; done = true; Set.Forget();
            if (w.ToInt32() == Print || w.ToInt32() == Search) Take(w.ToInt32(), (uint)l.ToInt64());
            else if (w.ToInt32() == PanelAsk) { if (session != null) session.Panel.Call(); }
            else Look();
            return new IntPtr(1);
        }

        static void Take(int what, uint before) { Capture.Send.Fresh(before, b => { if (what == Print) Capture.Send.Print(b); else Capture.Send.Search(b); }); }

        void Look(bool first = false)
        {
            Said s; bool there = Read(out s); if (!there) s.State = 0; if (there && s.Ask != 0 && first) Take(s.Ask, (uint)s.AskSeq);
            if (there && s.State >= 2) try { using (Process.GetProcessById(s.Pid)) { } } catch (ArgumentException) { s.State = 0; } // it closed without saying so
            Last = s; bool on = s.State >= 2 && s.Annotate != 0 && Store.Get("Capture").Enabled;
            if (on && session == null && s.Region.W > 0) Begin(); else if (!on && session != null) End();
            if (session != null) session.Update(s); watch.IsEnabled = session != null;
        }

        void Begin() { Win.Pixels(); try { session = new Session(this, Last); } catch (Exception ex) { Log.Error("Capture: the panel", ex); End(); } }
        void End() { if (session != null) session.Dispose(); session = null; }

        public void Order(int what) { if (Last.Window != 0) Win.PostMessage(new IntPtr(Last.Window), message, new IntPtr(what), IntPtr.Zero); }
        public static bool There { get { return Store.Get("Capture").Enabled && Store.Get("Capture").IsInstalled; } }
    }

    /// <summary>A window that also stays on top, when it is clicked or opens, goes over what is hidden here. It is put back under at once, by a thread that does nothing else.</summary>
    sealed class Guard : IDisposable
    {
        public volatile IntPtr[] Mine = new IntPtr[0]; readonly Func<Win.Box> region; readonly Win.Happened call; Dispatcher mine; int times; double since; readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();
        public Guard(Func<Win.Box> region)
        {
            this.region = region; call = Hear; var ready = new System.Threading.ManualResetEvent(false);
            var t = new System.Threading.Thread(() =>
            {
                Win.Pixels(); mine = Dispatcher.CurrentDispatcher; var hooks = new[] { Win.SetWinEventHook(3, 3, IntPtr.Zero, call, 0, 0, 0), Win.SetWinEventHook(0x8002, 0x8002, IntPtr.Zero, call, 0, 0, 0), Win.SetWinEventHook(0x8004, 0x8004, IntPtr.Zero, call, 0, 0, 0) };
                ready.Set(); Dispatcher.Run(); foreach (var h in hooks) Win.UnhookWinEvent(h);
            }) { IsBackground = true, Name = "Hidden regions on top", Priority = System.Threading.ThreadPriority.Highest };
            t.Start(); ready.WaitOne(3000);
        }
        public void Dispose() { Mine = new IntPtr[0]; if (mine != null) mine.BeginInvokeShutdown(DispatcherPriority.Send); }

        void Hear(IntPtr hook, uint what, IntPtr h, int part, int child, uint thread, uint time)
        {
            var all = Mine; if ((part != 0 && part != -4) || all.Length == 0) return;
            // (Somebody who insists as much: a few times, and then only at the session's own tick.)
            if (clock.Elapsed.TotalSeconds - since > 1.5) { since = clock.Elapsed.TotalSeconds; times = 0; } if (times > 40) return;
            var r = region(); int left = all.Length;
            for (var w = Win.GetTopWindow(IntPtr.Zero); w != IntPtr.Zero && left > 0; w = Win.GetWindow(w, 2))
            {
                if (Array.IndexOf(all, w) >= 0) { left--; continue; }
                Win.Box b; if ((Win.GetWindowLong(w, -20) & 8) == 0) break; if (!Win.IsWindowVisible(w) || !Win.GetWindowRect(w, out b) || b.R <= r.L || b.L >= r.R || b.B <= r.T || b.T >= r.B) continue;
                times++; var set = Win.BeginDeferWindowPos(all.Length); var after = Win.Top; foreach (var x in all) { if (set == IntPtr.Zero) return; set = Win.DeferWindowPos(set, x, after, 0, 0, 0, 0, Win.KeepSize | Win.KeepPlace | Win.Quiet); after = x; }
                if (set != IntPtr.Zero) Win.EndDeferWindowPos(set); return;
            }
        }
    }

    /// <summary>One recording.</summary>
    sealed class Session : IDisposable
    {
        public readonly Host Host; public readonly Board Board; public readonly Lights Lights; public readonly Zoom Zoom; public readonly Covers Covers; public readonly Panel Panel; readonly Shortcuts keys; readonly Action again; readonly DispatcherTimer front;
        public Said State;

        public Session(Host host, Said s)
        {
            Host = host; State = s; Board = new Board(s.Region); guard = new Guard(() => Board.Region); Covers = new Covers(Board, Own) { Order = Order }; Covers.Again(); Zoom = new Zoom(Board, Own, Order);
            keys = new Shortcuts(this); Lights = new Lights(Board, keys.Texts); Panel = new Panel(this); Panel.Show(); Order();
            again = () => { Set.Forget(); Covers.Again(); Lights.Refresh(); Panel.Redo(); }; Set.M.Changed += again;
            front = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) }; front.Tick += delegate { Order(); }; front.Start();
            string start = Set.S("record.start"); Tool last; if (start == "pen") Board.Tool = Tool.Pen; else if (start == "last" && Enum.TryParse(Store.App("capture.tool") ?? "", out last)) Board.Tool = last;
        }

        /// <summary>The windows that no magnifier shows: what is only for who records, and what it draws itself.</summary>
        IntPtr[] Own() { return new[] { Panel == null ? IntPtr.Zero : Panel.Handle, Board.Guide.Handle, Board.Ink.Handle, Zoom == null ? IntPtr.Zero : Zoom.Handle }.Concat(Covers == null ? new IntPtr[0] : Covers.Eyes).Where(h => h != IntPtr.Zero).ToArray(); }

        readonly Guard guard;

        /// <summary>From the top: the panel, the guides, the drawings, the zoom, the hidden regions.</summary>
        void Order()
        {
            var all = new List<IntPtr>(); if (Panel != null) { all.Add(Panel.Handle); } all.Add(Board.Guide.Handle); all.Add(Board.Ink.Handle); if (Zoom != null) all.Add(Zoom.Handle); all.AddRange(Covers.Handles);
            guard.Mine = all.Where(x => x != IntPtr.Zero && Win.IsWindowVisible(x)).ToArray(); var after = Win.Top; foreach (var h in all.Where(x => x != IntPtr.Zero)) { Win.SetWindowPos(h, after, 0, 0, 0, 0, Win.KeepSize | Win.KeepPlace | Win.Quiet); after = h; } if (Zoom != null) Zoom.Filter();
        }

        public void Update(Said s) { State = s; if (!s.Region.Equals(Board.Region)) { Board.Follow(s.Region); Covers.Follow(); } Panel.Clock(); }

        public void Use(Tool t) { Board.Tool = Board.Tool == t && t != Tool.Use ? Tool.Use : t; if (Board.Tool != Tool.Use) { Store.SetApp("capture.tool", Board.Tool.ToString()); } }
        public void Toggle() { Tool last; if (Board.Tool != Tool.Use) Board.Tool = Tool.Use; else Board.Tool = Enum.TryParse(Store.App("capture.tool") ?? "", out last) && last != Tool.Use && last != Tool.Dropper ? last : Tool.Pen; }

        public void Do(string what)
        {
            switch (what)
            {
                case "toggle": Toggle(); break; case "pen": Use(Tool.Pen); break; case "marker": Use(Tool.Marker); break; case "arrow": Use(Tool.Arrow); break; case "rect": Use(Tool.Rect); break; case "text": Use(Tool.Text); break; case "step": Use(Tool.Step); break;
                case "laser": Lights.Laser = !Lights.Laser; break; case "zoom": Zoom.On = !Zoom.On; break; case "focus": if (Board.Focused) { Board.Unfocus(); if (Board.Tool == Tool.Focus) Board.Tool = Tool.Use; } else Use(Tool.Focus); break;
                case "hide": Board.Hidden = !Board.Hidden; break; case "undo": Board.Undo(); break; case "redo": Board.Redo(); break; case "clear": Board.Clear(); break; case "delete": Board.Delete(); break; case "use": Board.Tool = Tool.Use; break;
                case "uncover": Covers.Clear(); break; case "panel": Panel.Fold(); break; case "pause": Host.Order(Host.Pause); break; case "stop": Host.Order(Host.Stop); break; case "mic": Host.Order(Host.Mic); break;
            }
            Panel.Redo();
        }

        public void Dispose() { guard.Dispose(); front.Stop(); Set.M.Changed -= again; keys.Dispose(); Lights.Dispose(); Zoom.Dispose(); Covers.Dispose(); if (Panel != null) Panel.Leave(); Board.Dispose(); }
    }

    /// <summary>The keys that work in any program, only while something is being recorded.</summary>
    sealed class Shortcuts : IDisposable
    {
        static readonly string[] names = { "toggle", "pen", "marker", "arrow", "rect", "text", "step", "laser", "focus", "zoom", "hide", "undo", "clear", "panel", "pause" };
        readonly HwndSource ear; readonly List<string> on = new List<string>(); readonly List<int> ids = new List<int>(); public readonly List<string> Texts = new List<string>(); readonly Session session; bool extra;

        public Shortcuts(Session s)
        {
            session = s; ear = new HwndSource(new HwndSourceParameters("Vitra.Capture.Shortcuts") { ParentWindow = new IntPtr(-3), WindowStyle = 0 }); ear.AddHook(Hear);
            foreach (var n in names) { string t = Set.S("keysof." + n); uint mods, key; if (!Parse(t, out mods, out key)) continue; if (Win.RegisterHotKey(ear.Handle, on.Count + 1, mods | 0x4000, key)) { on.Add(n); ids.Add(on.Count); Texts.Add(t); } else Log.Info("Capture: another program has " + t); }
            s.Board.Changed += Extra;
        }

        /// <summary>Esc, only while drawing; Delete, only with something selected: the rest of the time they are of who is using the computer.</summary>
        void Extra()
        {
            bool draw = session.Board.Tool != Tool.Use && !session.Board.Writing, some = session.Board.Selected != null;
            if (draw != extra) { extra = draw; if (draw) Win.RegisterHotKey(ear.Handle, 101, 0x4000, 0x1B); else Win.UnregisterHotKey(ear.Handle, 101); }
            if (some != deleting) { deleting = some; if (some) Win.RegisterHotKey(ear.Handle, 102, 0x4000, 0x2E); else Win.UnregisterHotKey(ear.Handle, 102); }
        }
        bool deleting;

        internal static bool Parse(string s, out uint mods, out uint key)
        {
            mods = key = 0; if (string.IsNullOrWhiteSpace(s)) return false;
            foreach (var raw in s.Split('+'))
            {
                string p = raw.Trim().ToLowerInvariant(); if (p == "alt") mods |= 1; else if (p == "ctrl" || p == "control") mods |= 2; else if (p == "shift") mods |= 4; else if (p == "win") mods |= 8; else if (p == "space") key = 0x20;
                else if (p.Length == 1 && (p[0] >= 'a' && p[0] <= 'z' || p[0] >= '0' && p[0] <= '9')) key = char.ToUpperInvariant(p[0]); else { int f; if (p.Length > 1 && p[0] == 'f' && int.TryParse(p.Substring(1), out f) && f >= 1 && f <= 24) key = (uint)(0x6F + f); else return false; }
            }
            return key != 0 && (mods != 0 || key >= 0x70); // (a letter alone would be taken from everything)
        }

        IntPtr Hear(IntPtr h, int m, IntPtr w, IntPtr l, ref bool done)
        {
            if (m != 0x312) return IntPtr.Zero; done = true; int i = w.ToInt32(); if (i == 101) session.Do("use"); else if (i == 102) session.Do("delete"); else if (i >= 1 && i <= on.Count) session.Do(on[i - 1]); return IntPtr.Zero;
        }
        public void Dispose() { session.Board.Changed -= Extra; foreach (var i in ids) Win.UnregisterHotKey(ear.Handle, i); Win.UnregisterHotKey(ear.Handle, 101); Win.UnregisterHotKey(ear.Handle, 102); ear.Dispose(); }
    }
}
