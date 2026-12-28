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
            reconcile.Tick += delegate { Audio.Refresh(); };
        }

        public IEnumerable<WidgetWindow> Widgets { get { return widgets; } }

        public void Start()
        {
            if (Config.Widgets.Count == 0)
            {
                string id = Audio.DefaultSpeakerId();
                var w = new WidgetConfig { Id = NewId(), Name = "Alto-falantes" };
                if (id != null) w.Devices.Add(id);
                Config.Widgets.Add(w);
                Config.Save();
                Log.Info("First run: widget for " + (id ?? "(speakers not found)"));
            }
            Log.Info("Opening " + Config.Widgets.Count + " widget(s)");
            foreach (var w in Config.Widgets) Open(w);

            Audio.Updated += OnAudioUpdated;
            Audio.Failed += ids =>
            {
                Log.Info("Windows refused: " + string.Join(", ", ids));
                foreach (var w in widgets) if (w.Cfg.Devices.Intersect(ids, StringComparer.OrdinalIgnoreCase).Any()) w.Refused();
            };

            fgProc = (h, e, fg, o, c, t, tm) => { foreach (var w in widgets) w.UpdateDeskMode(fg); };
            fgHook = Native.SetWinEventHook(Native.EVENT_SYSTEM_FOREGROUND, Native.EVENT_SYSTEM_FOREGROUND, IntPtr.Zero, fgProc, 0, 0,
                Native.WINEVENT_OUTOFCONTEXT | Native.WINEVENT_SKIPOWNPROCESS);
            reconcile.Start();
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

        public void Quit()
        {
            reconcile.Stop();
            if (fgHook != IntPtr.Zero) Native.UnhookWinEvent(fgHook);
            app.Shutdown();
        }
    }
}
