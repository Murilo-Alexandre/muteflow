using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Microsoft.Win32;
using MuteFlow.Interop;

namespace MuteFlow
{
    /// <summary>Damped-spring easing, defined directly as an ease-out curve.</summary>
    public sealed class SpringEase : EasingFunctionBase
    {
        public static readonly DependencyProperty DampingProperty =
            DependencyProperty.Register("Damping", typeof(double), typeof(SpringEase), new PropertyMetadata(0.6));
        public static readonly DependencyProperty FrequencyProperty =
            DependencyProperty.Register("Frequency", typeof(double), typeof(SpringEase), new PropertyMetadata(1.6));

        public double Damping { get { return (double)GetValue(DampingProperty); } set { SetValue(DampingProperty, value); } }
        public double Frequency { get { return (double)GetValue(FrequencyProperty); } set { SetValue(FrequencyProperty, value); } }

        public SpringEase() { EasingMode = EasingMode.EaseIn; } // EaseIn == use the curve as written below

        public static SpringEase Create(double damping, double frequency)
        {
            var e = new SpringEase { Damping = damping, Frequency = frequency };
            e.Freeze();
            return e;
        }

        protected override double EaseInCore(double t)
        {
            if (t >= 1) return 1;
            double z = Damping, w = 2 * Math.PI * Frequency;
            double wd = w * Math.Sqrt(1 - z * z);
            return 1 - Math.Exp(-z * w * t) * (Math.Cos(wd * t) + (z * w / wd) * Math.Sin(wd * t));
        }

        protected override Freezable CreateInstanceCore() { return new SpringEase(); }
    }

    public sealed class WidgetConfig
    {
        public string Id;
        public string Name;
        public List<string> Devices = new List<string>();
        public bool HasPosition;
        public int X, Y; // physical px: X = horizontal centre of the window, Y = top
    }

    /// <summary>Everything the user can change. Stored as a small INI file in %LOCALAPPDATA%\MuteFlow.</summary>
    public sealed class Config
    {
        public string Style = "liquid";
        public string Anim = "fluxo";
        public double Size = 2.7;     // DIPs per glyph unit
        public double Glow = 1.0;     // multiplier on the style's glow
        public double Speed = 1.0;    // animation speed multiplier
        public string SpeakerColor, ActiveColor, MixedColor, MutedColor; // null = style default
        public List<string> HiddenDevices = new List<string>();
        public List<WidgetConfig> Widgets = new List<WidgetConfig>();

        public static string Dir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MuteFlow"); }
        }

        public static bool Exists { get { return File.Exists(FilePath); } }
        static string FilePath { get { return Path.Combine(Dir, "settings.ini"); } }

        public Palette BuildPalette()
        {
            var p = StylePreset.Get(Style);
            var pal = new Palette
            {
                Speaker = p.Speaker, Active = p.Active, Mixed = p.Mixed, Muted = p.Muted,
                Stroke = p.Stroke, Glow = p.Glow * Glow, SpeakerGlow = p.SpeakerGlow * Glow
            };
            Color c;
            if (StylePreset.TryHex(SpeakerColor, out c)) pal.Speaker = c;
            if (StylePreset.TryHex(ActiveColor, out c)) pal.Active = c;
            if (StylePreset.TryHex(MixedColor, out c)) pal.Mixed = c;
            if (StylePreset.TryHex(MutedColor, out c)) pal.Muted = c;
            return pal;
        }

        public AnimKind AnimKind { get { return AnimInfo.Get(Anim).Kind; } }

        /// <summary>The look alone, for a profile: no devices, names or places.</summary>
        public Dictionary<string, string> Look()
        {
            var ci = CultureInfo.InvariantCulture;
            return new Dictionary<string, string>
            {
                { "Style", Style }, { "Anim", Anim }, { "Size", Size.ToString("0.###", ci) }, { "Glow", Glow.ToString("0.###", ci) }, { "Speed", Speed.ToString("0.###", ci) },
                { "SpeakerColor", SpeakerColor ?? "" }, { "ActiveColor", ActiveColor ?? "" }, { "MixedColor", MixedColor ?? "" }, { "MutedColor", MutedColor ?? "" },
            };
        }

        public void SetLook(Dictionary<string, string> look) { foreach (var v in look) if (v.Key != "Hidden") ReadGlobal(v.Key, v.Value); }

        public static Config Load()
        {
            var cfg = new Config();
            try
            {
                if (!File.Exists(FilePath)) return cfg;
                WidgetConfig cur = null;
                foreach (var raw in File.ReadAllLines(FilePath, Encoding.UTF8))
                {
                    string line = raw.Trim();
                    if (line.Length == 0 || line[0] == ';') continue;
                    if (line == "[widget]") { cur = new WidgetConfig(); cfg.Widgets.Add(cur); continue; }
                    if (line.StartsWith("[")) { cur = null; continue; }
                    int i = line.IndexOf('=');
                    if (i <= 0) continue;
                    string k = line.Substring(0, i).Trim(), v = line.Substring(i + 1).Trim();
                    if (cur != null) cfg.ReadWidget(cur, k, v); else cfg.ReadGlobal(k, v);
                }
                cfg.Widgets.RemoveAll(w => string.IsNullOrEmpty(w.Id));
            }
            catch (Exception ex) { Log.Error("Loading settings", ex); }
            return cfg;
        }

        static double D(string v, double def, double min, double max)
        {
            double d;
            if (!double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out d)) return def;
            return Math.Max(min, Math.Min(max, d));
        }

        static List<string> L(string v)
        {
            return v.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
        }

        void ReadGlobal(string k, string v)
        {
            switch (k.ToLowerInvariant())
            {
                case "style": Style = StylePreset.Get(v).Key; break;
                case "anim": Anim = AnimInfo.Get(v).Key; break;
                case "size": Size = D(v, 2.7, 1.9, 3.8); break;
                case "glow": Glow = D(v, 1, 0, 2); break;
                case "speed": Speed = D(v, 1, 0.5, 1.8); break;
                case "speakercolor": SpeakerColor = v.Length > 0 ? v : null; break;
                case "activecolor": ActiveColor = v.Length > 0 ? v : null; break;
                case "mixedcolor": MixedColor = v.Length > 0 ? v : null; break;
                case "mutedcolor": MutedColor = v.Length > 0 ? v : null; break;
                case "hidden": HiddenDevices = L(v); break;
            }
        }

        void ReadWidget(WidgetConfig w, string k, string v)
        {
            int n;
            switch (k.ToLowerInvariant())
            {
                case "id": w.Id = v; break;
                case "name": w.Name = v; break;
                case "devices": w.Devices = L(v); break;
                case "x": if (int.TryParse(v, out n)) { w.X = n; w.HasPosition = true; } break;
                case "y": if (int.TryParse(v, out n)) w.Y = n; break;
            }
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Dir);
                var ci = CultureInfo.InvariantCulture;
                var sb = new StringBuilder();
                sb.AppendLine("; MuteFlow - aparência, widgets e dispositivos (posições em pixels físicos)");
                sb.AppendLine("[global]");
                sb.AppendLine("Style=" + Style);
                sb.AppendLine("Anim=" + Anim);
                sb.AppendLine("Size=" + Size.ToString("0.###", ci));
                sb.AppendLine("Glow=" + Glow.ToString("0.###", ci));
                sb.AppendLine("Speed=" + Speed.ToString("0.###", ci));
                sb.AppendLine("SpeakerColor=" + (SpeakerColor ?? ""));
                sb.AppendLine("ActiveColor=" + (ActiveColor ?? ""));
                sb.AppendLine("MixedColor=" + (MixedColor ?? ""));
                sb.AppendLine("MutedColor=" + (MutedColor ?? ""));
                sb.AppendLine("Hidden=" + string.Join("|", HiddenDevices));
                foreach (var w in Widgets)
                {
                    sb.AppendLine();
                    sb.AppendLine("[widget]");
                    sb.AppendLine("Id=" + w.Id);
                    sb.AppendLine("Name=" + (w.Name ?? "").Replace("\r", " ").Replace("\n", " "));
                    sb.AppendLine("Devices=" + string.Join("|", w.Devices));
                    if (w.HasPosition) { sb.AppendLine("X=" + w.X); sb.AppendLine("Y=" + w.Y); }
                }
                string tmp = FilePath + ".tmp";
                File.WriteAllText(tmp, sb.ToString(), new UTF8Encoding(false));
                if (File.Exists(FilePath)) File.Replace(tmp, FilePath, null);
                else File.Move(tmp, FilePath);
            }
            catch (Exception ex) { Log.Error("Saving settings", ex); }
        }
    }

    public static class Log
    {
        static readonly object Gate = new object();
        /// <summary>Another place for it: the installation's own (null: the user's).</summary>
        public static string Folder;

        public static void Info(string message) { Write("INFO ", message); }

        public static void Error(string context, Exception ex)
        {
            Write("ERROR", context + ": " + (ex == null ? "(null)" : ex.ToString()));
        }

        static void Write(string level, string message)
        {
            try
            {
                lock (Gate)
                {
                    string at = Folder ?? Config.Dir;
                    Directory.CreateDirectory(at);
                    string path = Path.Combine(at, Folder == null ? "MuteFlow.log" : "setup.log");
                    var fi = new FileInfo(path);
                    if (fi.Exists && fi.Length > 256 * 1024) fi.Delete();
                    File.AppendAllText(path, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + " " + level + " " + message + Environment.NewLine, Encoding.UTF8);
                }
            }
            catch { }
        }
    }

    public static class AutoStart
    {
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        const string ValueName = "Vitra";

        /// <summary>
        /// What Windows runs at sign-in: the app's own .exe, or, for the local build that Vitra.ps1
        /// hosts (it sets VITRA_HOME), the silent launcher wscript.exe "...\Vitra.vbs".
        /// </summary>
        public static string Command
        {
            get
            {
                string home = Environment.GetEnvironmentVariable("VITRA_ROOT") ?? Environment.GetEnvironmentVariable("VITRA_HOME");
                if (!string.IsNullOrEmpty(home))
                    return "wscript.exe \"" + Path.Combine(home, "Vitra.vbs") + "\" --startup";
                var entry = System.Reflection.Assembly.GetEntryAssembly();
                return "\"" + (entry != null ? entry.Location : System.Diagnostics.Process.GetCurrentProcess().MainModule.FileName) + "\"";
            }
        }

        public static bool IsEnabled()
        {
            using (var k = Registry.CurrentUser.OpenSubKey(RunKey))
                return k != null && k.GetValue(ValueName) != null;
        }

        public static void Set(bool enabled)
        {
            using (var k = Registry.CurrentUser.CreateSubKey(RunKey))
            {
                if (enabled) k.SetValue(ValueName, Command);
                else k.DeleteValue(ValueName, false);
            }
        }
    }

    public static class Display
    {
        public static int RefreshRate()
        {
            try
            {
                IntPtr dc = Native.GetDC(IntPtr.Zero);
                int hz = Native.GetDeviceCaps(dc, 116 /* VREFRESH */);
                Native.ReleaseDC(IntPtr.Zero, dc);
                if (hz < 60) return 60;
                return hz > 165 ? 165 : hz;
            }
            catch { return 60; }
        }
    }

    /// <summary>Shared look: dark glass menus, sliders, text boxes and scrollbars.</summary>
    public static class Theme
    {
        public static readonly FontFamily Font = new FontFamily("Segoe UI Variable Text, Segoe UI");
        public static readonly FontFamily DisplayFont = new FontFamily("Segoe UI Variable Display, Segoe UI");

        const string Xaml = @"
<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                    xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
  <Style TargetType='ContextMenu'>
    <Setter Property='OverridesDefaultStyle' Value='True'/>
    <Setter Property='SnapsToDevicePixels' Value='True'/>
    <Setter Property='HasDropShadow' Value='False'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ContextMenu'>
          <Border Margin='12' Padding='6' CornerRadius='14' Background='#F0141826' BorderThickness='1'>
            <Border.BorderBrush>
              <LinearGradientBrush StartPoint='0,0' EndPoint='1,1'>
                <GradientStop Color='#704D8DFF' Offset='0'/>
                <GradientStop Color='#609A5CFF' Offset='1'/>
              </LinearGradientBrush>
            </Border.BorderBrush>
            <Border.Effect>
              <DropShadowEffect BlurRadius='22' ShadowDepth='5' Direction='270' Opacity='0.5' Color='Black'/>
            </Border.Effect>
            <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Cycle'/>
          </Border>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style TargetType='MenuItem'>
    <Setter Property='OverridesDefaultStyle' Value='True'/>
    <Setter Property='Foreground' Value='#EEF1F7'/>
    <Setter Property='FontFamily' Value='Segoe UI Variable Text, Segoe UI'/>
    <Setter Property='FontSize' Value='12.5'/>
    <Setter Property='TextOptions.TextFormattingMode' Value='Display'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='MenuItem'>
          <Border x:Name='Bd' CornerRadius='8' Padding='8,7,18,7' Background='Transparent' MinWidth='200'>
            <Grid>
              <Grid.ColumnDefinitions>
                <ColumnDefinition Width='24'/>
                <ColumnDefinition Width='*'/>
              </Grid.ColumnDefinitions>
              <Path x:Name='Check' Data='M1,5 L4.5,8.5 L11,1.5' Stroke='#5CC8FF' StrokeThickness='1.8'
                    StrokeStartLineCap='Round' StrokeEndLineCap='Round' StrokeLineJoin='Round'
                    VerticalAlignment='Center' HorizontalAlignment='Left' Margin='2,0,0,0' Visibility='Hidden'/>
              <ContentPresenter Grid.Column='1' ContentSource='Header' RecognizesAccessKey='True' VerticalAlignment='Center'/>
            </Grid>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsHighlighted' Value='True'>
              <Setter TargetName='Bd' Property='Background' Value='#1FFFFFFF'/>
            </Trigger>
            <Trigger Property='IsChecked' Value='True'>
              <Setter TargetName='Check' Property='Visibility' Value='Visible'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
              <Setter Property='Foreground' Value='#7FEEF0F4'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style x:Key='MenuSeparator' TargetType='Separator'>
    <Setter Property='OverridesDefaultStyle' Value='True'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='Separator'>
          <Border Height='1' Margin='10,4' Background='#1FFFFFFF'/>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style x:Key='GlassThumb' TargetType='Thumb'>
    <Setter Property='OverridesDefaultStyle' Value='True'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='Thumb'>
          <Grid Width='18' Height='18'>
            <Ellipse Fill='#55000000' Margin='0,2,0,-2'>
              <Ellipse.Effect><BlurEffect Radius='3'/></Ellipse.Effect>
            </Ellipse>
            <Ellipse Fill='#FFF7F9FF' Stroke='#40FFFFFF' StrokeThickness='1'/>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style x:Key='TrackButton' TargetType='RepeatButton'>
    <Setter Property='OverridesDefaultStyle' Value='True'/>
    <Setter Property='Focusable' Value='False'/>
    <Setter Property='IsTabStop' Value='False'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='RepeatButton'>
          <Border Background='Transparent'/>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style TargetType='Slider'>
    <Setter Property='OverridesDefaultStyle' Value='True'/>
    <Setter Property='Height' Value='26'/>
    <Setter Property='IsMoveToPointEnabled' Value='True'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='Slider'>
          <Grid VerticalAlignment='Center'>
            <Border Height='4' CornerRadius='2' Background='#26FFFFFF'/>
            <Track x:Name='PART_Track'>
              <Track.DecreaseRepeatButton>
                <RepeatButton Command='Slider.DecreaseLarge' Style='{StaticResource TrackButton}'>
                  <RepeatButton.Template>
                    <ControlTemplate TargetType='RepeatButton'>
                      <Border Height='4' CornerRadius='2' VerticalAlignment='Center'>
                        <Border.Background>
                          <LinearGradientBrush StartPoint='0,0' EndPoint='1,0'>
                            <GradientStop Color='#3B7BFF' Offset='0'/>
                            <GradientStop Color='#2BD6FF' Offset='1'/>
                          </LinearGradientBrush>
                        </Border.Background>
                      </Border>
                    </ControlTemplate>
                  </RepeatButton.Template>
                </RepeatButton>
              </Track.DecreaseRepeatButton>
              <Track.IncreaseRepeatButton>
                <RepeatButton Command='Slider.IncreaseLarge' Style='{StaticResource TrackButton}'/>
              </Track.IncreaseRepeatButton>
              <Track.Thumb><Thumb Style='{StaticResource GlassThumb}'/></Track.Thumb>
            </Track>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style TargetType='TextBox'>
    <Setter Property='OverridesDefaultStyle' Value='True'/>
    <Setter Property='Foreground' Value='#F2F5FA'/>
    <Setter Property='CaretBrush' Value='#2BD6FF'/>
    <Setter Property='SelectionBrush' Value='#3B7BFF'/>
    <Setter Property='FontFamily' Value='Segoe UI Variable Text, Segoe UI'/>
    <Setter Property='FontSize' Value='13'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='TextBox'>
          <Border x:Name='Bd' CornerRadius='10' Background='#14FFFFFF' BorderBrush='#22FFFFFF' BorderThickness='1' Padding='10,6'>
            <ScrollViewer x:Name='PART_ContentHost' VerticalAlignment='Center'/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsKeyboardFocused' Value='True'>
              <Setter TargetName='Bd' Property='BorderBrush' Value='#AA3B9BFF'/>
              <Setter TargetName='Bd' Property='Background' Value='#1CFFFFFF'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
  <Style TargetType='ScrollBar'>
    <Setter Property='OverridesDefaultStyle' Value='True'/>
    <Setter Property='Width' Value='8'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ScrollBar'>
          <Track x:Name='PART_Track' IsDirectionReversed='True'>
            <Track.Thumb>
              <Thumb>
                <Thumb.Template>
                  <ControlTemplate TargetType='Thumb'>
                    <Border CornerRadius='3' Margin='2,0' Background='#33FFFFFF'/>
                  </ControlTemplate>
                </Thumb.Template>
              </Thumb>
            </Track.Thumb>
          </Track>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>
</ResourceDictionary>";

        public static void Install(Application app)
        {
            app.Resources.MergedDictionaries.Add((ResourceDictionary)XamlReader.Parse(Xaml));
        }

        public static SolidColorBrush Brush(string hex)
        {
            var b = new SolidColorBrush(StylePreset.Hex(hex)); b.Freeze(); return b;
        }
    }
}
