using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using MuteFlow;

namespace Vitra
{
    public sealed class Screen
    {
        public string Name;
        public int Percent = -1;  // -1: it doesn't say
        internal bool Internal;
        internal string Device;
        internal int Min, Max = 100, Wanted = -1;
    }

    /// <summary>
    /// The brightness of each monitor: the laptop's through WMI, the others through DDC/CI. One
    /// thread does all the talking, one call at a time, as monitors answer slowly.
    /// </summary>
    public sealed class BrightnessService : IDisposable
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct Physical { public IntPtr Handle; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Name; }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct Info { public int Size, L, T, R, B, WL, WT, WR, WB, Flags; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Device; }
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        struct DisplayDevice
        {
            public int Size; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Name; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Text;
            public int Flags; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Id; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Key;
        }
        delegate bool MonitorProc(IntPtr m, IntPtr dc, IntPtr r, IntPtr p);
        [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr clip, MonitorProc f, IntPtr p);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool GetMonitorInfo(IntPtr m, ref Info i);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool EnumDisplayDevices(string d, int i, ref DisplayDevice o, int f);
        [DllImport("dxva2.dll")] static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr m, out int n);
        [DllImport("dxva2.dll", CharSet = CharSet.Unicode)] static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr m, int n, [Out] Physical[] p);
        [DllImport("dxva2.dll")] static extern bool DestroyPhysicalMonitor(IntPtr h);
        [DllImport("dxva2.dll")] static extern bool GetMonitorBrightness(IntPtr h, out int min, out int now, out int max);
        [DllImport("dxva2.dll")] static extern bool SetMonitorBrightness(IntPtr h, int v);

        readonly object gate = new object();
        readonly AutoResetEvent wake = new AutoResetEvent(false);
        readonly Thread thread;
        List<Screen> screens = new List<Screen>();
        bool read = true, stop;
        public event Action Changed; // on the service's thread

        // Some monitors' drivers bring Windows down in these calls: a file left behind says so.
        static string Guard { get { return Path.Combine(Path.GetDirectoryName(Store.Folder), "brightness.busy"); } }
        public static bool Blocked { get; private set; }

        public BrightnessService()
        {
            try { Blocked = File.Exists(Guard) && Environment.TickCount > 0 && File.GetLastWriteTime(Guard) < DateTime.Now.AddMilliseconds(-Environment.TickCount); } catch { }
            thread = new Thread(Work) { IsBackground = true, Name = "Brightness", Priority = ThreadPriority.BelowNormal };
            thread.Start();
        }

        public static void Allow() { try { File.Delete(Guard); } catch { } Blocked = false; }

        public List<Screen> Screens { get { lock (gate) return screens.ToList(); } }
        public void Refresh() { lock (gate) read = true; wake.Set(); }

        public void Set(Screen s, int percent)
        {
            lock (gate) { s.Percent = s.Wanted = Math.Max(0, Math.Min(100, percent)); }
            wake.Set();
        }

        public void Dispose() { stop = true; wake.Set(); }

        void Work()
        {
            while (!stop)
            {
                bool again; List<Screen> todo;
                lock (gate) { again = read; read = false; todo = screens.Where(s => s.Wanted >= 0).ToList(); }
                try
                {
                    if (again) { var found = Find(); lock (gate) screens = found; Tell(); }
                    foreach (var s in todo)
                    {
                        int v;
                        lock (gate) { v = s.Wanted; s.Wanted = -1; }
                        if (v >= 0) Put(s, v);
                    }
                }
                catch (Exception ex) { Log.Error("Brightness", ex); }
                if (todo.Count == 0 && !again) wake.WaitOne();
            }
        }

        void Tell() { var h = Changed; if (h != null) h(); }

        static T Guarded<T>(Func<T> call)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Guard));
            File.WriteAllText(Guard, "");
            try { return call(); } finally { File.Delete(Guard); }
        }

        List<Screen> Find()
        {
            var all = new List<Screen>();
            try
            {
                using (var q = new ManagementObjectSearcher(@"root\wmi", "SELECT CurrentBrightness FROM WmiMonitorBrightness WHERE Active=TRUE"))
                    foreach (ManagementObject o in q.Get())
                        all.Add(new Screen { Internal = true, Name = Lang.T("This computer's screen", "Tela deste computador"), Percent = Convert.ToInt32(o["CurrentBrightness"]) });
            }
            catch (ManagementException) { } // no screen of its own
            if (Blocked) return all;
            Each((device, p) =>
            {
                int min, now, max;
                bool ok = GetMonitorBrightness(p.Handle, out min, out now, out max);
                if (!ok || max <= min) return;
                all.Add(new Screen { Device = device + "|" + p.Name, Name = NameOf(device, p.Name), Min = min, Max = max, Percent = (int)Math.Round((now - min) * 100.0 / (max - min)) });
            });
            // Two of the same model: numbered.
            foreach (var g in all.GroupBy(s => s.Name).Where(g => g.Count() > 1).ToList()) { int i = 1; foreach (var s in g.ToList()) s.Name += " " + i++; }
            return all;
        }

        static string NameOf(string device, string fallback)
        {
            var d = new DisplayDevice { Size = Marshal.SizeOf(typeof(DisplayDevice)) };
            string n = EnumDisplayDevices(device, 0, ref d, 0) ? d.Text : fallback;
            if (string.IsNullOrEmpty(n) || n.IndexOf("PnP", StringComparison.OrdinalIgnoreCase) >= 0) n = "Monitor " + device.TrimStart('\\', '.').Replace("DISPLAY", "");
            return n;
        }

        static void Each(Action<string, Physical> f)
        {
            Guarded(() =>
            {
                EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (m, dc, r, x) =>
                {
                    var i = new Info { Size = Marshal.SizeOf(typeof(Info)) };
                    int n;
                    if (!GetMonitorInfo(m, ref i) || !GetNumberOfPhysicalMonitorsFromHMONITOR(m, out n) || n == 0) return true;
                    var p = new Physical[n];
                    if (!GetPhysicalMonitorsFromHMONITOR(m, n, p)) return true;
                    foreach (var one in p) { try { f(i.Device, one); } finally { DestroyPhysicalMonitor(one.Handle); } }
                    return true;
                }, IntPtr.Zero);
                return 0;
            });
        }

        void Put(Screen s, int percent)
        {
            if (s.Internal)
            {
                using (var q = new ManagementObjectSearcher(@"root\wmi", "SELECT * FROM WmiMonitorBrightnessMethods WHERE Active=TRUE"))
                    foreach (ManagementObject o in q.Get()) o.InvokeMethod("WmiSetBrightness", new object[] { (uint)1, (byte)percent });
                return;
            }
            Each((device, p) => { if (device + "|" + p.Name == s.Device) SetMonitorBrightness(p.Handle, s.Min + (int)Math.Round((s.Max - s.Min) * percent / 100.0)); });
        }
    }

    /// <summary>The floating widget: a sun with the brightness; a click opens a slider for each monitor, the wheel changes them all.</summary>
    public sealed class BrightnessWidget : Window
    {
        readonly BrightnessService service;
        readonly StackPanel rows = new StackPanel { Margin = new Thickness(0, 8, 0, 0), Visibility = Visibility.Collapsed };
        readonly TextBlock value = Ui.Text("", 13, "#F2F5FB", FontWeights.SemiBold);
        readonly List<Action> sync = new List<Action>();
        bool loading;

        public BrightnessWidget(BrightnessService service, Action<UIElement> menu)
        {
            this.service = service;
            Title = Lang.T("Vitra — Brightness", "Vitra — Brilho");
            WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false; ShowActivated = false; SizeToContent = SizeToContent.WidthAndHeight; FontFamily = Theme.Font;
            Topmost = Store.App("brightness.top") == "1";
            var head = new StackPanel { Orientation = Orientation.Horizontal, Cursor = Cursors.Hand, Background = Brushes.Transparent };
            var sun = Icons.Make(Sun, Theme.Brush("#FFC861"), 20, 1.5);
            head.Children.Add(sun);
            value.Margin = new Thickness(9, 0, 2, 0); value.VerticalAlignment = VerticalAlignment.Center;
            head.Children.Add(value);
            var body = new StackPanel();
            body.Children.Add(head); body.Children.Add(rows);
            Content = Ui.Glass(body, 20, new Thickness(14, 9, 14, 9));
            menu(this);

            Point down = new Point(); bool moved = false;
            head.MouseLeftButtonDown += (s, e) =>
            {
                down = new Point(Left, Top);
                try { DragMove(); } catch (InvalidOperationException) { }
                moved = Math.Abs(Left - down.X) + Math.Abs(Top - down.Y) > 2;
                if (moved) { Store.SetApp("brightness.x", Left.ToString(CultureInfo.InvariantCulture)); Store.SetApp("brightness.y", Top.ToString(CultureInfo.InvariantCulture)); }
                else { rows.Visibility = rows.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible; if (rows.Visibility == Visibility.Visible) service.Refresh(); }
            };
            MouseWheel += (s, e) =>
            {
                foreach (var x in service.Screens) if (x.Percent >= 0) service.Set(x, x.Percent + (e.Delta > 0 ? 5 : -5));
                foreach (var f in sync) f();
            };
            double left, top;
            var ci = CultureInfo.InvariantCulture;
            bool known = double.TryParse(Store.App("brightness.x"), NumberStyles.Float, ci, out left) & double.TryParse(Store.App("brightness.y"), NumberStyles.Float, ci, out top);
            WindowStartupLocation = WindowStartupLocation.Manual;
            var area = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop, SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
            if (!known || !area.Contains(new Point(left + 20, top + 20))) { left = SystemParameters.WorkArea.Right - 150; top = SystemParameters.WorkArea.Bottom - 190; }
            Left = left; Top = top;
            Action build = () => Dispatcher.BeginInvoke(new Action(Build));
            service.Changed += build;
            Closed += delegate { service.Changed -= build; };
            SourceInitialized += delegate { NoActivate(new WindowInteropHelper(this).Handle); };
            Build();
        }

        static readonly Geometry Sun = Geometry.Parse("M8,5 A3,3 0 1 0 8.001,5 Z M8,1.2 L8,2.6 M8,13.4 L8,14.8 M1.2,8 L2.6,8 M13.4,8 L14.8,8 M3.2,3.2 L4.2,4.2 M11.8,11.8 L12.8,12.8 M12.8,3.2 L11.8,4.2 M4.2,11.8 L3.2,12.8");
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
        static void NoActivate(IntPtr h) { SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x08000000 | 0x80); }

        void Build()
        {
            var all = service.Screens;
            sync.Clear(); rows.Children.Clear();
            sync.Add(() =>
            {
                var known = all.Where(s => s.Percent >= 0).ToList();
                value.Text = known.Count == 0 ? "—" : string.Join(" · ", known.Select(s => s.Percent + "%"));
            });
            if (all.Count == 0) rows.Children.Add(Ui.Text(Lang.T("No monitor here lets its brightness be changed.", "Nenhum monitor daqui permite mudar o brilho."), 12, "#9BA4BA", FontWeights.Normal));
            foreach (var one in all)
            {
                var s = one;
                var name = Ui.Text(s.Name, 12, "#C9D1E2", FontWeights.Normal);
                name.MaxWidth = 210; name.TextTrimming = TextTrimming.CharacterEllipsis; name.HorizontalAlignment = HorizontalAlignment.Left; name.Margin = new Thickness(0, 4, 0, 0);
                var slider = new Slider { Minimum = 0, Maximum = 100, Width = 210, SmallChange = 1, LargeChange = 10 };
                slider.ValueChanged += (o, e) => { if (!loading) { service.Set(s, (int)Math.Round(e.NewValue)); sync[0](); } };
                sync.Add(() => { loading = true; slider.Value = Math.Max(0, s.Percent); loading = false; });
                rows.Children.Add(name); rows.Children.Add(slider);
            }
            foreach (var f in sync) f();
        }
    }
}
