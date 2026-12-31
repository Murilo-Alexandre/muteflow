using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using MuteFlow.Interop;

namespace MuteFlow
{
    /// <summary>Owns the config, the audio hub and every window; keeps them all in step.</summary>
    public sealed class AppHost
    {
        public readonly Config Config;
        public readonly AudioHub Audio;
        readonly Application app;
        readonly List<WidgetWindow> widgets = new List<WidgetWindow>();
        PanelWindow panel;
        SettingsWindow settings;
        IntPtr fgHook;
        Native.WinEventDelegate fgProc;
        readonly DispatcherTimer reconcile;

        public AppHost(Application app, Config config, AudioHub audio)
        {
            this.app = app;
            Config = config;
            Audio = audio;
            reconcile = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
            // Windows tells of every change; this is only for one that it didn't. Where reading them is slow, seldom.
            int turn = 0; bool slow = false;
            reconcile.Tick += delegate { if (slow && ++turn % 12 != 0) return; var clock = System.Diagnostics.Stopwatch.StartNew(); Audio.Refresh(); slow = clock.ElapsedMilliseconds > 40; };
        }

        public IEnumerable<WidgetWindow> Widgets { get { return widgets; } }

        public void Start()
        {
            if (Config.Widgets.Count == 0)
            {
                string id = Audio.DefaultSpeakerId();
                var w = new WidgetConfig { Id = NewId(), Name = Vitra.Lang.T("Speakers", "Alto-falantes") };
                if (id != null) w.Devices.Add(id);
                Config.Widgets.Add(w);
                Config.Save();
                Log.Info("First run: widget for " + (id ?? "(speakers not found)"));
            }
            if (AudioOn) SetAudioWindows(true);
            if (BrightnessOn) OpenBrightness();
            StartCursors();
            Capture = new Vitra.Capture.Host();
            // Another program with the same pipe name can only be this one.
            new Vitra.Music.MusicService(Vitra.Music.Spotify.Shared).Start();

            Audio.Updated += OnAudioUpdated;
            Audio.Failed += ids =>
            {
                Log.Info("Windows refused: " + string.Join(", ", ids));
                foreach (var w in widgets) if (w.Cfg.Devices.Intersect(ids, StringComparer.OrdinalIgnoreCase).Any()) w.Refused();
            };

            fgProc = (h, e, fg, o, c, t, tm) => { foreach (var w in widgets) w.UpdateDeskMode(fg); if (notes != null) notes.Front(fg); };
            if (Vitra.NotePin.On) notes = new Vitra.NotePin();
            fgHook = Native.SetWinEventHook(Native.EVENT_SYSTEM_FOREGROUND, Native.EVENT_SYSTEM_FOREGROUND, IntPtr.Zero, fgProc, 0, 0,
                Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS);
            reconcile.Start();
        }

        // ------------------------------------------------------------------ Vitra: which widgets are on, and the center

        Vitra.CentralWindow central;
        Vitra.BrightnessService brightness;
        Vitra.BrightnessWidget brightnessWidget;
        Vitra.NotePin notes;

        /// <summary>Notepad's pin (see NotePin).</summary>
        public void SetNotes(bool on)
        {
            Vitra.Store.SetApp("notes.pin", on ? "1" : "0");
            if (notes != null) notes.Dispose();
            notes = on ? new Vitra.NotePin() : null;
        }

        public bool AudioTop { get { return Config.Widgets.Count > 0 && Config.Widgets.All(w => Vitra.Store.App("audio.top." + w.Id) == "1"); } }

        public void SetAudioTop(bool on)
        {
            foreach (var w in Config.Widgets) Vitra.Store.SetApp("audio.top." + w.Id, on ? "1" : "0");
            foreach (var w in widgets) w.Pinned = on;
        }

        public bool AudioOn { get { return Vitra.Store.App("audio") != "0"; } }
        public bool BrightnessOn { get { return Vitra.Store.App("brightness") == "1"; } }

        /// <summary>The island started it, for Spotify's pages.</summary>
        public bool KeepMusic;

        /// <summary>Something here still has work to do when the center closes.</summary>
        public bool Needed { get { return KeepMusic || AudioOn || Vitra.NotePin.On || BrightnessOn || Vitra.Store.Get("Cursors").Enabled || Vitra.Capture.Host.There; } }

        /// <summary>Printing, searching and drawing for the Snipping Tool.</summary>
        internal Vitra.Capture.Host Capture;

        public Vitra.Pointers.Engine Cursors;

        void StartCursors()
        {
            bool had = Vitra.Store.Known; Vitra.Store.Load(); Vitra.Store.Begin(had);
            var m = Vitra.Store.Get("Cursors");
            Cursors = new Vitra.Pointers.Engine(m);
            if (m.Enabled) Cursors.Apply();
        }

        public void SetAudio(bool on) { Vitra.Store.SetApp("audio", on ? "1" : "0"); SetAudioWindows(on); }

        void SetAudioWindows(bool on)
        {
            if (on && widgets.Count == 0) { Log.Info("Opening " + Config.Widgets.Count + " widget(s)"); foreach (var w in Config.Widgets) Open(w); }
            if (!on) { ClosePanel(); foreach (var w in widgets.ToList()) w.Close(); widgets.Clear(); }
        }

        public void SetBrightness(bool on)
        {
            Vitra.Store.SetApp("brightness", on ? "1" : "0");
            if (on) OpenBrightness(); else CloseBrightness();
        }

        public void RestartBrightness() { if (BrightnessOn) { CloseBrightness(); OpenBrightness(); } }

        void OpenBrightness()
        {
            if (brightnessWidget != null) return;
            brightness = new Vitra.BrightnessService();
            brightnessWidget = new Vitra.BrightnessWidget(brightness, w =>
            {
                var menu = new System.Windows.Controls.ContextMenu();
                var open = new System.Windows.Controls.MenuItem { Header = Vitra.Lang.Tr("Central Vitra") };
                open.Click += delegate { ShowCentral("widgets"); };
                var off = new System.Windows.Controls.MenuItem { Header = Vitra.Lang.T("Turn this widget off", "Desligar este widget") };
                off.Click += delegate { SetBrightness(false); };
                var top = new System.Windows.Controls.MenuItem { Header = Vitra.Lang.T("Pin above everything", "Fixar acima de tudo"), IsCheckable = true, IsChecked = Vitra.Store.App("brightness.top") == "1" };
                top.Click += delegate { Vitra.Store.SetApp("brightness.top", top.IsChecked ? "1" : "0"); ((Window)w).Topmost = top.IsChecked; };
                menu.Items.Add(open); menu.Items.Add(top); menu.Items.Add(off);
                ((System.Windows.FrameworkElement)w).ContextMenu = menu;
            });
            brightnessWidget.Show();
        }

        void CloseBrightness()
        {
            if (brightnessWidget != null) brightnessWidget.Close();
            if (brightness != null) brightness.Dispose();
            brightnessWidget = null; brightness = null;
        }

        public void ShowCentral(string page = null)
        {
            if (central == null)
            {
                central = new Vitra.CentralWindow(this);
                central.Closed += delegate { central = null; if (!Needed && player == null) Quit(); };
                Vitra.TitleBar.ShowSharp(central);
            }
            if (page != null) central.Go(page);
            if (central.WindowState == WindowState.Minimized) central.WindowState = WindowState.Normal;
            central.Activate();
        }

        Vitra.Music.PlayerWindow player;

        /// <summary>The island's advanced player: a second time, it closes.</summary>
        public void ShowPlayer()
        {
            if (player != null) { player.Close(); return; }
            player = new Vitra.Music.PlayerWindow(this);
            player.Closed += delegate { player = null; if (!Needed && central == null) Quit(); };
            player.Show(); player.Activate();
        }

        public static string NewId() { return "w" + Guid.NewGuid().ToString("N").Substring(0, 8); }

        void OnAudioUpdated()
        {
            foreach (var w in widgets) w.Sync(true);
            if (panel != null && panel.IsVisible) panel.Sync(true);
            if (settings != null) settings.OnDevicesChanged();
        }

        WidgetWindow Open(WidgetConfig cfg)
        {
            var w = new WidgetWindow(this, cfg);
            widgets.Add(w);
            w.Show();
            return w;
        }

        public void AddWidget(WidgetConfig cfg)
        {
            Config.Widgets.Add(cfg);
            Config.Save();
            Open(cfg);
        }

        public void RemoveWidget(WidgetConfig cfg)
        {
            var w = widgets.FirstOrDefault(x => x.Cfg == cfg);
            Config.Widgets.Remove(cfg);
            Config.Save();
            if (w != null)
            {
                widgets.Remove(w);
                if (panel != null && panel.IsAnchoredTo(w)) panel.Hide_();
                w.Close();
            }
        }

        public void WidgetChanged(WidgetConfig cfg)
        {
            Config.Save();
            var w = widgets.FirstOrDefault(x => x.Cfg == cfg);
            if (w != null) { w.ApplyLook(); w.Sync(true); }
        }

        public void ApplyLook()
        {
            Config.Save();
            foreach (var w in widgets) w.ApplyLook();
            if (panel != null) panel.ApplyLook();
        }

        public bool IsWidget(IntPtr h) { return widgets.Any(w => w.Handle == h); }

        public void TogglePanel(WidgetWindow from)
        {
            if (panel == null) panel = new PanelWindow(this);
            if (panel.IsAnchoredTo(from)) { panel.Hide_(); return; }
            panel.ShowFor(from);
        }

        public void ClosePanel() { if (panel != null) panel.Hide_(); }

        public void ShowSettings()
        {
            if (settings == null)
            {
                settings = new SettingsWindow(this);
                settings.Closed += delegate { settings = null; };
                settings.Show();
            }
            if (settings.WindowState == WindowState.Minimized) settings.WindowState = WindowState.Normal;
            settings.Activate();
        }

        /// <summary>The version that was just installed takes this one's place.</summary>
        bool due;

        public void Restart(bool center)
        {
            string root = Environment.GetEnvironmentVariable("VITRA_ROOT");
            if (root == null) return;
            if (!center && central != null && central.IsActive)
            {
                // In use: as soon as the person looks at something else.
                if (!due) { due = true; central.Deactivated += delegate { app.Dispatcher.BeginInvoke(new Action(() => Restart(false))); }; }
                return;
            }
            System.Diagnostics.Process.Start("wscript.exe", "\"" + System.IO.Path.Combine(root, "Vitra.vbs") + "\" --updated" + (center || central != null ? " --center" : "") + (KeepMusic ? " --music" : ""));
            Quit();
        }

        public void Quit()
        {
            reconcile.Stop();
            if (notes != null) notes.Dispose();
            if (Cursors != null) Cursors.Dispose();
            if (fgHook != IntPtr.Zero) Native.UnhookWinEvent(fgHook);
            app.Shutdown();
        }
    }
}
