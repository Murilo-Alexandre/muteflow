using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using MuteFlow.Interop;

namespace MuteFlow
{
    /// <summary>
    /// One floating widget: the glyph (no background) and its glass name capsule.
    /// Click the symbol to switch; click the capsule (or the symbol while "mixed") for the device panel.
    /// The window lives on the desktop layer: below every application window.
    /// </summary>
    public sealed class WidgetWindow : Window
    {
        readonly AppHost host;
        public readonly WidgetConfig Cfg;
        public readonly WidgetFace Face;
        GlyphView View { get { return Face.View; } }
        Capsule Pill { get { return Face.Pill; } }
        IntPtr hwnd;
        bool pinned, deskMode, pressed, dragging, sized;
        Native.POINT downCursor;
        Native.RECT downRect;
        ContextMenu menu;
        bool available = true;

        public IntPtr Handle { get { return hwnd; } }

        public WidgetWindow(AppHost host, WidgetConfig cfg)
        {
            this.host = host;
            Cfg = cfg;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            ShowActivated = false;
            SizeToContent = SizeToContent.WidthAndHeight;
            Title = "MuteFlow";
            Topmost = pinned = Vitra.Store.App("audio.top." + cfg.Id) == "1";
            UseLayoutRounding = true;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Ideal);

            var st = host.Audio.StateOf(cfg.Devices);
            Face = new WidgetFace(host.Config, st ?? GState.Muted);
            Content = Face;
            ApplyLook();
            if (st == null) { available = false; View.SetDim(true); }

            View.HitDisc.MouseEnter += delegate { if (!pressed) View.SetHover(true); };
            View.HitDisc.MouseLeave += delegate { if (!pressed) View.SetHover(false); };
            View.HitDisc.MouseLeftButtonDown += OnDown;
            Pill.MouseLeftButtonDown += OnDown;
            MouseMove += OnMove;
            MouseLeftButtonUp += OnUp;
            MouseRightButtonUp += OnRightUp;
            LostMouseCapture += delegate { if (pressed) { pressed = false; dragging = false; View.SetPress(false); } };

            SourceInitialized += OnSourceInitialized;
            SizeChanged += OnSizeChanged;
            Loaded += delegate { Intro(); };
        }

        public void ApplyLook()
        {
            Face.ApplyLook(host.Config, DisplayName(), IconFor());
        }

        public string DisplayName()
        {
            if (!string.IsNullOrWhiteSpace(Cfg.Name)) return Cfg.Name.Trim();
            if (Cfg.Devices.Count > 1) return "Áudio (Grupo)";
            var d = Cfg.Devices.Count == 1 ? host.Audio.Find(Cfg.Devices[0]) : null;
            return d == null ? "Áudio" : d.Name;
        }

        IconKind IconFor()
        {
            if (Cfg.Devices.Count > 1) return IconKind.Group;
            var d = Cfg.Devices.Count == 1 ? host.Audio.Find(Cfg.Devices[0]) : null;
            return d != null && d.Kind == DeviceKind.Headphones ? IconKind.Headphones : IconKind.Speaker;
        }

        /// <summary>Called whenever the audio state changes (from anywhere, including Windows itself).</summary>
        public void Sync(bool animate)
        {
            var st = host.Audio.StateOf(Cfg.Devices);
            bool avail = st != null;
            if (avail != available) { available = avail; View.SetDim(!avail); }
            Pill.Label = DisplayName();
            Pill.Icon = IconFor();
            Face.ShowState(st ?? GState.Muted, animate);
        }

        public void Refused() { View.Refused(); }

        void Intro()
        {
            Opacity = 0;
            Ui.Animate(this, OpacityProperty, 0, 1, 420, Ui.CubicOut, 0);
            var tt = new TranslateTransform(0, 6);
            Face.RenderTransform = tt;
            Ui.Animate(tt, TranslateTransform.YProperty, 6, 0, 700, SpringEase.Create(0.7, 1.3), 0);
        }

        // ================================================================== input

        void OnDown(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            Native.GetCursorPos(out downCursor);
            Native.GetWindowRect(hwnd, out downRect);
            pressed = true;
            dragging = false;
            CaptureMouse();
            if (sender == View.HitDisc) View.SetPress(true);
            pressSource = sender;
        }
        object pressSource;

        void OnMove(object sender, MouseEventArgs e)
        {
            if (!pressed) return;
            Native.POINT p;
            Native.GetCursorPos(out p);
            int dx = p.X - downCursor.X, dy = p.Y - downCursor.Y;
            if (!dragging && (Math.Abs(dx) > 4 || Math.Abs(dy) > 4))
            {
                dragging = true;
                View.SetPress(false);
                host.ClosePanel();
            }
            if (dragging)
                Native.SetWindowPos(hwnd, IntPtr.Zero, downRect.Left + dx, downRect.Top + dy, 0, 0,
                    Native.SWP_NOSIZE | Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
        }

        void OnUp(object sender, MouseButtonEventArgs e)
        {
            if (!pressed) return;
            bool wasDrag = dragging;
            pressed = false; dragging = false;
            ReleaseMouseCapture();
            View.SetPress(false);
            if (!View.HitDisc.IsMouseOver) View.SetHover(false);
            if (wasDrag) { ClampToScreen(true); return; }
            if (pressSource == Pill) { host.TogglePanel(this); return; }
            Activate_();
        }

        void Activate_()
        {
            var st = host.Audio.StateOf(Cfg.Devices);
            if (st == null) { View.Refused(); return; }
            if (st.Value == GState.Mixed) { host.TogglePanel(this); return; }
            host.ClosePanel();
            host.Audio.Set(Cfg.Devices, st.Value == GState.Muted);
        }

        void OnRightUp(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;
            if (menu == null) BuildMenu();
            try { startupItem.IsChecked = AutoStart.IsEnabled(); } catch { }
            topItem.IsChecked = Pinned;
            menu.PlacementTarget = this;
            menu.Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint;
            menu.IsOpen = true;
        }

        MenuItem startupItem, topItem;

        /// <summary>Above every window, not on the desktop.</summary>
        public bool Pinned
        {
            get { return pinned; }
            set
            {
                Vitra.Store.SetApp("audio.top." + Cfg.Id, value ? "1" : "0");
                pinned = value; deskMode = false;
                Topmost = value;
                SendToDesktopLayer();
            }
        }

        void BuildMenu()
        {
            menu = new ContextMenu();
            var panel = new MenuItem { Header = Vitra.Lang.Tr("Painel de dispositivos") };
            panel.Click += delegate { host.TogglePanel(this); };
            var settings = new MenuItem { Header = Vitra.Lang.Tr("Personalizar…") };
            settings.Click += delegate { host.ShowSettings(); };
            startupItem = new MenuItem { Header = Vitra.Lang.Tr("Iniciar com o Windows"), IsCheckable = true };
            startupItem.Click += delegate
            {
                try { AutoStart.Set(startupItem.IsChecked); }
                catch (Exception ex) { Log.Error("AutoStart", ex); startupItem.IsChecked = AutoStart.IsEnabled(); }
            };
            var sound = new MenuItem { Header = Vitra.Lang.Tr("Configurações de som do Windows") };
            sound.Click += delegate
            {
                try { Process.Start(new ProcessStartInfo("ms-settings:sound") { UseShellExecute = true }); }
                catch (Exception ex) { Log.Error("Open settings", ex); }
            };
            var center = new MenuItem { Header = Vitra.Lang.Tr("Central Vitra") };
            center.Click += delegate { host.ShowCentral(); };
            var quit = new MenuItem { Header = Vitra.Lang.Tr("Sair do MuteFlow") };
            quit.Click += delegate { host.Quit(); };
            var sep = (Style)Application.Current.FindResource("MenuSeparator");
            topItem = new MenuItem { Header = Vitra.Lang.T("Pin above everything", "Fixar acima de tudo"), IsCheckable = true };
            topItem.Click += delegate { Pinned = topItem.IsChecked; };
            menu.Items.Add(panel);
            menu.Items.Add(settings);
            menu.Items.Add(topItem);
            menu.Items.Add(new Separator { Style = sep });
            menu.Items.Add(startupItem);
            menu.Items.Add(sound);
            menu.Items.Add(new Separator { Style = sep });
            menu.Items.Add(center);
            menu.Items.Add(quit);
        }

        // ================================================================== window plumbing

        void OnSourceInitialized(object sender, EventArgs e)
        {
            hwnd = new WindowInteropHelper(this).Handle;
            long ex = Native.GetWindowLongPtr(hwnd, Native.GWL_EXSTYLE).ToInt64();
            ex = (ex | Native.WS_EX_TOOLWINDOW | Native.WS_EX_NOACTIVATE) & ~Native.WS_EX_APPWINDOW;
            Native.SetWindowLongPtr(hwnd, Native.GWL_EXSTYLE, new IntPtr(ex));
            var src = HwndSource.FromHwnd(hwnd);
            src.AddHook(WndProc);
            // Small surface: software rendering is cheaper than holding a Direct3D device for it.
            src.CompositionTarget.RenderMode = RenderMode.SoftwareOnly;
            // With AllowsTransparency + SizeToContent, Loaded/SizeChanged arrive before the handle exists:
            // place the window as soon as it has one (and its final size).
            Dispatcher.BeginInvoke(new Action(() => OnSizeChanged(null, null)), DispatcherPriority.Loaded);
        }

        void OnSizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (hwnd == IntPtr.Zero) return;
            Native.RECT r;
            if (!Native.GetWindowRect(hwnd, out r)) { Log.Info("GetWindowRect failed"); return; }
            int w = r.Right - r.Left;
            if (!sized)
            {
                sized = true;
                Log.Info(string.Format("Widget {0}: first layout {1}x{2} at {3},{4}; saved={5} ({6},{7})", Cfg.Id, w, r.Bottom - r.Top, r.Left, r.Top, Cfg.HasPosition, Cfg.X, Cfg.Y));
                if (Cfg.HasPosition) MoveTo(Cfg.X - w / 2, Cfg.Y);
                else PlaceDefault(w, r.Bottom - r.Top);
                ClampToScreen(false);
                SendToDesktopLayer();
                return;
            }
            // Keep the symbol where it was when the label or size changes: grow around the centre.
            if (Cfg.HasPosition) MoveTo(Cfg.X - w / 2, Cfg.Y);
            ClampToScreen(false);
        }

        void MoveTo(int x, int y)
        {
            Native.SetWindowPos(hwnd, IntPtr.Zero, x, y, 0, 0, Native.SWP_NOSIZE | Native.SWP_NOZORDER | Native.SWP_NOACTIVATE);
        }

        /// <summary>First run: bottom-right of the primary monitor, stacked left of earlier widgets.</summary>
        void PlaceDefault(int w, int h)
        {
            Native.RECT probe = new Native.RECT { Left = 0, Top = 0, Right = 1, Bottom = 1 };
            var mi = new Native.MONITORINFO { cbSize = Marshal.SizeOf(typeof(Native.MONITORINFO)) };
            if (!Native.GetMonitorInfo(Native.MonitorFromRect(ref probe, Native.MONITOR_DEFAULTTONEAREST), ref mi)) { Log.Info("PlaceDefault: GetMonitorInfo failed"); return; }
            int index = host.Config.Widgets.IndexOf(Cfg);
            int x = mi.rcWork.Right - w - 24 - index * (w + 8);
            int y = mi.rcWork.Bottom - h - 24;
            MoveTo(x, y);
            SavePosition();
            Log.Info(string.Format("PlaceDefault -> {0},{1} (work area {2},{3}-{4},{5})", x, y, mi.rcWork.Left, mi.rcWork.Top, mi.rcWork.Right, mi.rcWork.Bottom));
        }

        IntPtr WndProc(IntPtr h, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == Native.WM_WINDOWPOSCHANGING && !deskMode && !Pinned)
            {
                // Never rise above other applications: park just above the desktop.
                var pos = (Native.WINDOWPOS)Marshal.PtrToStructure(lParam, typeof(Native.WINDOWPOS));
                if ((pos.flags & Native.SWP_NOZORDER) == 0)
                {
                    pos.hwndInsertAfter = BackmostWindow();
                    Marshal.StructureToPtr(pos, lParam, false);
                }
            }
            else if (msg == Native.WM_MOUSEACTIVATE)
            {
                handled = true;
                return new IntPtr(Native.MA_NOACTIVATE);
            }
            else if (msg == Native.WM_DISPLAYCHANGE)
            {
                Dispatcher.BeginInvoke(new Action(() => ClampToScreen(true)), DispatcherPriority.Background);
            }
            return IntPtr.Zero;
        }

        IntPtr BackmostWindow()
        {
            IntPtr w = Native.GetWindow(hwnd, Native.GW_HWNDLAST);
            int guard = 0;
            while (w != IntPtr.Zero && guard++ < 4096)
            {
                if (w != hwnd && Native.IsWindowVisible(w) && !Native.IsDesktopShellWindow(w) && !host.IsWidget(w)) return w;
                w = Native.GetWindow(w, Native.GW_HWNDPREV);
            }
            return Native.HWND_TOP;
        }

        void SendToDesktopLayer()
        {
            Native.SetWindowPos(hwnd, Pinned ? Native.HWND_TOPMOST : Native.HWND_NOTOPMOST, 0, 0, 0, 0,
                Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE | Native.SWP_NOOWNERZORDER);
        }

        /// <summary>
        /// When the desktop itself is in front (Win+D, a click on the wallpaper) and nothing covers us,
        /// float above the desktop overlay; as soon as an application takes focus, drop back down.
        /// </summary>
        public void UpdateDeskMode(IntPtr fg)
        {
            if (hwnd == IntPtr.Zero || fg == IntPtr.Zero || fg == hwnd || Pinned) return;
            bool desk = Native.IsDesktopShellWindow(fg) && !AppWindowCoversUs();
            if (desk == deskMode) return;
            deskMode = desk;
            if (desk)
                Native.SetWindowPos(hwnd, Native.HWND_TOPMOST, 0, 0, 0, 0,
                    Native.SWP_NOMOVE | Native.SWP_NOSIZE | Native.SWP_NOACTIVATE | Native.SWP_NOOWNERZORDER);
            else
                SendToDesktopLayer();
        }

        bool AppWindowCoversUs()
        {
            Native.RECT me;
            if (!Native.GetWindowRect(hwnd, out me)) return true;
            uint myPid = (uint)Process.GetCurrentProcess().Id;
            IntPtr w = Native.GetTopWindow(IntPtr.Zero);
            int guard = 0;
            while (w != IntPtr.Zero && guard++ < 4096)
            {
                uint pid;
                Native.GetWindowThreadProcessId(w, out pid);
                if (pid != myPid && Native.IsWindowVisible(w) && !Native.IsIconic(w) && !Native.IsCloaked(w)
                    && (Native.GetWindowLongPtr(w, Native.GWL_EXSTYLE).ToInt64() & Native.WS_EX_TOPMOST) == 0
                    && !Native.IsDesktopShellWindow(w))
                {
                    Native.RECT r;
                    if (Native.GetWindowRect(w, out r) && r.Right > r.Left && r.Bottom > r.Top
                        && r.Left < me.Right && r.Right > me.Left && r.Top < me.Bottom && r.Bottom > me.Top)
                        return true;
                }
                w = Native.GetWindow(w, Native.GW_HWNDNEXT);
            }
            return false;
        }

        public Native.RECT ScreenRect()
        {
            Native.RECT r;
            Native.GetWindowRect(hwnd, out r);
            return r;
        }

        /// <summary>Rect of the glyph + capsule only (excluding the transparent glow margins), in physical px.</summary>
        public Native.RECT VisibleRect()
        {
            var r = ScreenRect();
            double px = (r.Right - r.Left) / Math.Max(1, ActualWidth);
            var m = Face.Margin;
            return new Native.RECT
            {
                Left = r.Left + (int)(m.Left * px), Right = r.Right - (int)(m.Right * px),
                Top = r.Top + (int)((m.Top + 3 * View.Unit) * px), Bottom = r.Bottom - (int)(m.Bottom * px)
            };
        }

        void ClampToScreen(bool save)
        {
            if (hwnd == IntPtr.Zero) return;
            Native.RECT r;
            if (!Native.GetWindowRect(hwnd, out r)) return;
            IntPtr mon = Native.MonitorFromRect(ref r, Native.MONITOR_DEFAULTTONEAREST);
            var mi = new Native.MONITORINFO { cbSize = Marshal.SizeOf(typeof(Native.MONITORINFO)) };
            if (!Native.GetMonitorInfo(mon, ref mi)) return;
            var wa = mi.rcWork;
            int w = r.Right - r.Left, h = r.Bottom - r.Top;
            int slack = (int)(12 * (w / Math.Max(1, ActualWidth))); // the glow margin may hang off-screen a little
            int nx = Math.Max(wa.Left - slack, Math.Min(wa.Right - w + slack, r.Left));
            int ny = Math.Max(wa.Top - slack, Math.Min(wa.Bottom - h + slack, r.Top));
            if (nx != r.Left || ny != r.Top) MoveTo(nx, ny);
            if (save || nx != r.Left || ny != r.Top) SavePosition();
        }

        void SavePosition()
        {
            Native.RECT r;
            if (!Native.GetWindowRect(hwnd, out r)) return;
            Cfg.X = r.Left + (r.Right - r.Left) / 2;
            Cfg.Y = r.Top;
            Cfg.HasPosition = true;
            host.Config.Save();
        }
    }
}

namespace MuteFlow
{
    /// <summary>What a widget looks like: the floating glyph and its capsule. Shared by the window and the offline renderer.</summary>
    public sealed class WidgetFace : StackPanel
    {
        public readonly GlyphView View;
        public readonly Capsule Pill = new Capsule();
        GState shown;

        public WidgetFace(Config c, GState state)
        {
            shown = state;
            View = new GlyphView(c.Size, c.BuildPalette(), c.AnimKind, state) { Speed = c.Speed, HorizontalAlignment = HorizontalAlignment.Center };
            Margin = new Thickness(18, 6, 18, 18);
            Children.Add(View);
            Children.Add(Pill);
        }

        public GState Shown { get { return shown; } }

        public void ApplyLook(Config c, string label, IconKind icon)
        {
            var pal = c.BuildPalette();
            View.SetUnit(c.Size);
            View.SetPalette(pal);
            View.SetAnim(c.AnimKind);
            View.Speed = c.Speed;
            double k = c.Size / 2.7;
            Pill.SetScale(Math.Max(0.8, Math.Min(1.25, k)));
            Pill.Margin = new Thickness(0, Math.Round(-2 * k), 0, 0);
            Pill.SetLook(pal.Glow, c.Style == "minimal" ? 0.85 : 0);
            Pill.Label = label;
            Pill.Icon = icon;
            Pill.SetStateColor(CapsuleColor(shown, pal), false);
        }

        public void ShowState(GState s, bool animate)
        {
            if (s == shown && View.State == s) return;
            shown = s;
            View.GoTo(s, animate);
            Pill.SetStateColor(CapsuleColor(s, View.Glyph.Pal), animate);
        }

        public static Color CapsuleColor(GState s, Palette pal)
        {
            // The active edge reads blue in the reference: the active colour pulled towards azure.
            if (s == GState.Active) return GlyphPainter.Lerp(pal.Active, StylePreset.Hex("#3B82FF"), 0.45);
            return pal.StateColor(s);
        }
    }
}
