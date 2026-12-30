using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace MuteFlow
{
    /// <summary>
    /// The floating symbol: the vector glyph plus two blurred bloom passes of the same strokes.
    /// No container is drawn; an invisible (alpha 1/255) disc only makes the area clickable on a layered window.
    /// </summary>
    public sealed class GlyphView : Grid
    {
        public readonly GlyphLayer Glyph = new GlyphLayer();
        readonly GlowLayer wide = new GlowLayer { Spread = 3.4, Strength = 0.7 };
        readonly GlowLayer tight = new GlowLayer { Spread = 1.9, Strength = 0.95 };
        readonly BlurEffect wideBlur = new BlurEffect { KernelType = KernelType.Gaussian, RenderingBias = RenderingBias.Performance };
        readonly BlurEffect tightBlur = new BlurEffect { KernelType = KernelType.Gaussian, RenderingBias = RenderingBias.Performance };
        readonly DropShadowEffect strokeShadow = new DropShadowEffect { Color = Color.FromRgb(4, 6, 20), Direction = 270, RenderingBias = RenderingBias.Performance };
        public readonly Ellipse HitDisc = new Ellipse { Fill = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0)) };
        public GState State { get; private set; }
        double unit;
        public double Speed = 1;

        public GlyphView(double unit, Palette pal, AnimKind anim, GState state)
        {
            wide.Source = Glyph; tight.Source = Glyph;
            Glyph.Glows.Add(wide); Glyph.Glows.Add(tight);
            wide.Effect = wideBlur; tight.Effect = tightBlur;
            // A soft dark shadow hugging the strokes keeps the white symbol legible on light wallpapers.
            // It follows the line art itself, so there is still no shape behind the icon.
            Glyph.Effect = strokeShadow;
            Glyph.IsHitTestVisible = false;
            Children.Add(HitDisc); Children.Add(wide); Children.Add(tight); Children.Add(Glyph);
            Glyph.Anim = anim;
            SetUnit(unit);
            SetPalette(pal);
            State = state;
            Motion.Snap(Glyph, state);
        }

        public double Unit { get { return unit; } }

        public void SetUnit(double u)
        {
            unit = u;
            Width = 34 * u; Height = 28 * u;
            Glyph.Unit = u;
            Glyph.Center = new Point(Width / 2, Height / 2);
            HitDisc.Width = HitDisc.Height = 22 * u;
            HitDisc.HorizontalAlignment = HorizontalAlignment.Center;
            HitDisc.VerticalAlignment = VerticalAlignment.Center;
            ApplyGlow();
            Glyph.Repaint();
        }

        public void SetPalette(Palette pal)
        {
            Glyph.Pal = pal;
            ApplyGlow();
            Glyph.Repaint();
        }

        void ApplyGlow()
        {
            double g = Glyph.Pal == null ? 1 : Glyph.Pal.Glow;
            wideBlur.Radius = unit * 2.6 * (0.65 + 0.35 * Math.Min(g, 2));
            tightBlur.Radius = unit * 0.85;
            strokeShadow.BlurRadius = unit * 2.4;
            strokeShadow.ShadowDepth = unit * 0.35;
            strokeShadow.Opacity = 0.5;
            wide.Strength = 0.62 * Math.Min(g, 2);
            tight.Strength = 0.55 + 0.35 * Math.Min(g, 1.5);
            var vis = g > 0.001 ? Visibility.Visible : Visibility.Collapsed;
            wide.Visibility = vis; tight.Visibility = vis;
        }

        public void SetAnim(AnimKind k)
        {
            if (Glyph.Anim == k) return;
            Glyph.Anim = k;
            Motion.Snap(Glyph, State);
            Glyph.Repaint();
        }

        public void GoTo(GState s, bool animate)
        {
            if (s == State && animate) return;
            State = s;
            if (animate) Motion.Transition(Glyph, s, Speed);
            else Motion.Snap(Glyph, s);
        }

        public void SetHover(bool on)
        {
            Ui.Animate(Glyph, GlyphLayer.HoverProperty, on ? 1 : 0, on ? 420 : 360, on ? (IEasingFunction)SpringEase.Create(0.55, 1.6) : Ui.CubicOut);
        }

        public void SetPress(bool on)
        {
            Ui.Animate(Glyph, GlyphLayer.PressProperty, on ? 1 : 0, on ? 110 : 520, on ? Ui.QuadOut : (IEasingFunction)SpringEase.Create(0.42, 1.9));
        }

        public void SetDim(bool dim)
        {
            Ui.Animate(Glyph, GlyphLayer.DimProperty, dim ? 1 : 0, 400, Ui.CubicOut);
        }

        /// <summary>A short horizontal shake: Windows refused the change.</summary>
        public void Refused()
        {
            var tt = RenderTransform as TranslateTransform;
            if (tt == null) { tt = new TranslateTransform(); RenderTransform = tt; }
            var a = new DoubleAnimationUsingKeyFrames { Duration = TimeSpan.FromMilliseconds(420) };
            double[] xs = { -5, 4.5, -3.5, 2.5, -1.2, 0 };
            for (int i = 0; i < xs.Length; i++)
                a.KeyFrames.Add(new EasingDoubleKeyFrame(xs[i] * unit / 2.7, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(70 * (i + 1))), Ui.SineInOut));
            tt.BeginAnimation(TranslateTransform.XProperty, a);
        }
    }

    public enum IconKind { Speaker, Headphones, Group }

    public static class Icons
    {
        // 16-unit boxes, drawn as rounded strokes.
        public static readonly Geometry Speaker = G("M2.2,6.1 L4.4,6.1 L7.4,3.3 Q8,2.8 8,3.6 L8,12.4 Q8,13.2 7.4,12.7 L4.4,9.9 L2.2,9.9 Z M10.6,5.6 A3.3,3.3 0 0 1 10.6,10.4 M12.4,3.9 A5.6,5.6 0 0 1 12.4,12.1");
        public static readonly Geometry Headphones = G("M2.6,11 L2.6,8.6 A5.4,5.4 0 0 1 13.4,8.6 L13.4,11 M2.6,9.8 L4.4,9.8 Q5.3,9.8 5.3,10.7 L5.3,12.4 Q5.3,13.3 4.4,13.3 L3.5,13.3 Q2.6,13.3 2.6,12.4 Z M13.4,9.8 L11.6,9.8 Q10.7,9.8 10.7,10.7 L10.7,12.4 Q10.7,13.3 11.6,13.3 L12.5,13.3 Q13.4,13.3 13.4,12.4 Z");
        public static readonly Geometry Group = G("M3.5,2.5 L3.5,13.5 M8,2.5 L8,13.5 M12.5,2.5 L12.5,13.5 M2,10 L5,10 M6.5,5 L9.5,5 M11,8.5 L14,8.5");
        public static readonly Geometry Gear = G("M12.39,6.63 L14.10,6.91 L14.10,9.09 L12.39,9.37 L12.07,10.14 L13.08,11.55 L11.55,13.08 L10.14,12.07 L9.37,12.39 L9.09,14.10 L6.91,14.10 L6.63,12.39 L5.86,12.07 L4.45,13.08 L2.92,11.55 L3.93,10.14 L3.61,9.37 L1.90,9.09 L1.90,6.91 L3.61,6.63 L3.93,5.86 L2.92,4.45 L4.45,2.92 L5.86,3.93 L6.63,3.61 L6.91,1.90 L9.09,1.90 L9.37,3.61 L10.14,3.93 L11.55,2.92 L13.08,4.45 L12.07,5.86 Z M8,5.9 A2.1,2.1 0 1 0 8.001,5.9 Z");
        public static readonly Geometry Close = G("M4,4 L12,12 M12,4 L4,12");
        public static readonly Geometry Plus = G("M8,3 L8,13 M3,8 L13,8");
        public static readonly Geometry Trash = G("M3,4.5 L13,4.5 M6.3,4.5 L6.3,3 L9.7,3 L9.7,4.5 M4.3,4.5 L5,13 L11,13 L11.7,4.5");

        static Geometry G(string d) { var g = Geometry.Parse(d); g.Freeze(); return g; }

        public static Geometry For(IconKind k)
        {
            return k == IconKind.Headphones ? Headphones : k == IconKind.Group ? Group : Speaker;
        }

        public static Path Make(Geometry g, Brush stroke, double size, double thickness)
        {
            return new Path
            {
                Data = g, Stroke = stroke, StrokeThickness = thickness, Width = size, Height = size, Stretch = Stretch.None,
                StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round,
                RenderTransform = new ScaleTransform(size / 16, size / 16), RenderTransformOrigin = new Point(0, 0),
                SnapsToDevicePixels = false
            };
        }
    }

    /// <summary>The glass name tag under the symbol: the label alone, centred; its edge light follows the state colour.</summary>
    public sealed class Capsule : Grid
    {
        readonly Border halo = new Border();
        readonly Border body = new Border();
        readonly Border sheen = new Border();
        readonly DropShadowEffect haloFx = new DropShadowEffect { ShadowDepth = 0, Opacity = 0.6, RenderingBias = RenderingBias.Performance };
        readonly GradientStop edgeA = new GradientStop(Colors.White, 0), edgeB = new GradientStop(Colors.White, 0.55), edgeC = new GradientStop(Colors.White, 1);
        readonly Path icon;
        readonly TextBlock text;
        readonly StackPanel content;
        double k = 1, glow = 1, neutral;
        Color stateColor = Colors.White;
        bool hover;

        public Capsule()
        {
            var edge = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
            edge.GradientStops.Add(edgeA); edge.GradientStops.Add(edgeB); edge.GradientStops.Add(edgeC);
            var bg = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
            bg.GradientStops.Add(new GradientStop(Color.FromArgb(0xC8, 0x22, 0x27, 0x38), 0));
            bg.GradientStops.Add(new GradientStop(Color.FromArgb(0xD4, 0x10, 0x13, 0x1E), 1));
            body.Background = bg;
            body.BorderBrush = edge;
            var sh = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
            sh.GradientStops.Add(new GradientStop(Color.FromArgb(0x24, 0xFF, 0xFF, 0xFF), 0));
            sh.GradientStops.Add(new GradientStop(Color.FromArgb(0x00, 0xFF, 0xFF, 0xFF), 0.55));
            sheen.Background = sh;
            sheen.IsHitTestVisible = false;
            halo.Background = Brushes.Black;
            halo.Effect = haloFx;
            halo.IsHitTestVisible = false;

            var fg = new SolidColorBrush(Color.FromRgb(0xEE, 0xF2, 0xFA));
            icon = Icons.Make(Icons.Speaker, fg, 14, 1.35);
            text = new TextBlock
            {
                Foreground = fg, FontFamily = Theme.Font, FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis
            };
            TextOptions.SetTextFormattingMode(text, TextFormattingMode.Ideal);
            content = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
            content.Children.Add(text);
            body.Child = content;

            Children.Add(halo); Children.Add(body); Children.Add(sheen);
            HorizontalAlignment = HorizontalAlignment.Center;
            Cursor = Cursors.Hand;
            MouseEnter += delegate { hover = true; ApplyEdge(true); };
            MouseLeave += delegate { hover = false; ApplyEdge(true); };
            SetScale(1);
        }

        public string Label { get { return text.Text; } set { text.Text = value; } }
        public IconKind Icon { set { icon.Data = Icons.For(value); } }

        public void SetScale(double scale)
        {
            k = scale;
            double h = Math.Round(27 * k);
            Height = h;
            MaxWidth = 230 * k;
            var cr = new CornerRadius(h / 2);
            halo.CornerRadius = body.CornerRadius = sheen.CornerRadius = cr;
            body.BorderThickness = new Thickness(1.1);
            sheen.Margin = new Thickness(1.2, 1.2, 1.2, h * 0.45);
            sheen.CornerRadius = new CornerRadius(h / 2, h / 2, 2, 2);
            halo.Margin = new Thickness(2);
            body.Padding = new Thickness(Math.Round(14 * k), 0, Math.Round(14 * k), 0);
            double isz = Math.Round(14 * k);
            icon.Width = icon.Height = isz;
            icon.RenderTransform = new ScaleTransform(isz / 16, isz / 16);
            icon.StrokeThickness = 1.35 * 16 / isz * Math.Max(0.85, k);
            icon.Margin = new Thickness(0, 0, Math.Round(6 * k), 0);
            text.FontSize = Math.Round(12.4 * k * 2) / 2;
            text.Margin = new Thickness(0, 0, 0, Math.Round(k));
        }

        /// <summary>glowAmount: 0..2 (style glow x user glow). neutralize: 0 = pure state colour edge, 1 = neutral grey edge.</summary>
        public void SetLook(double glowAmount, double neutralize)
        {
            glow = glowAmount; neutral = neutralize;
            ApplyEdge(false);
        }

        public void SetStateColor(Color c, bool animate)
        {
            stateColor = c;
            ApplyEdge(animate);
        }

        void ApplyEdge(bool animate)
        {
            var grey = Color.FromRgb(0x9A, 0xA3, 0xB5);
            Color c = GlyphPainter.Lerp(stateColor, grey, neutral);
            double boost = hover ? 1.25 : 1.0;
            Color a = GlyphPainter.WithA(GlyphPainter.Lerp(c, Colors.White, 0.18), Math.Min(1, 0.95 * boost));
            Color b = GlyphPainter.WithA(c, Math.Min(1, 0.55 * boost));
            Color e = GlyphPainter.WithA(GlyphPainter.Lerp(c, Color.FromRgb(0x8A, 0x5C, 0xFF), 0.25 * (1 - neutral)), Math.Min(1, 0.8 * boost));
            Color haloColor = c;
            double haloOpacity = Math.Min(0.95, 0.5 * glow * boost);
            double ms = animate ? 520 : 0;
            Ui.AnimateColor(edgeA, a, ms); Ui.AnimateColor(edgeB, b, ms); Ui.AnimateColor(edgeC, e, ms);
            if (animate) haloFx.BeginAnimation(DropShadowEffect.ColorProperty, new ColorAnimation(haloColor, TimeSpan.FromMilliseconds(ms)) { EasingFunction = Ui.CubicOut });
            else { haloFx.BeginAnimation(DropShadowEffect.ColorProperty, null); haloFx.Color = haloColor; }
            if (animate) haloFx.BeginAnimation(DropShadowEffect.OpacityProperty, new DoubleAnimation(haloOpacity, TimeSpan.FromMilliseconds(260)));
            else { haloFx.BeginAnimation(DropShadowEffect.OpacityProperty, null); haloFx.Opacity = haloOpacity; }
            haloFx.BlurRadius = 14 * k;
            halo.Visibility = glow > 0.01 ? Visibility.Visible : Visibility.Hidden;
        }
    }

    /// <summary>iOS-like switch. Knob on a spring, track colour interpolated.</summary>
    public sealed class Toggle : FrameworkElement
    {
        public static readonly DependencyProperty TProperty = DependencyProperty.Register("T", typeof(double), typeof(Toggle),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public static readonly DependencyProperty HoverProperty = DependencyProperty.Register("Hover", typeof(double), typeof(Toggle),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));
        public double T { get { return (double)GetValue(TProperty); } set { SetValue(TProperty, value); } }
        public double Hover { get { return (double)GetValue(HoverProperty); } set { SetValue(HoverProperty, value); } }

        public bool IsOn { get; private set; }
        public event Action<bool> Toggled;
        public Color OnA = StylePreset.Hex("#2F7BFF"), OnB = StylePreset.Hex("#3FA6FF");

        public Toggle()
        {
            Width = 46; Height = 28;
            Cursor = Cursors.Hand;
            MouseEnter += delegate { Ui.Animate(this, HoverProperty, 1, 180, Ui.CubicOut); };
            MouseLeave += delegate { Ui.Animate(this, HoverProperty, 0, 220, Ui.CubicOut); };
            MouseLeftButtonDown += (s, e) => { e.Handled = true; CaptureMouse(); };
            MouseLeftButtonUp += (s, e) =>
            {
                e.Handled = true;
                bool inside = IsMouseCaptured && new Rect(RenderSize).Contains(e.GetPosition(this));
                ReleaseMouseCapture();
                if (!inside) return;
                SetOn(!IsOn, true);
                var h = Toggled;
                if (h != null) h(IsOn);
            };
        }

        public void SetOn(bool on, bool animate)
        {
            IsOn = on;
            if (animate) Ui.Animate(this, TProperty, on ? 1 : 0, 520, SpringEase.Create(0.62, 1.7));
            else { BeginAnimation(TProperty, null); T = on ? 1 : 0; }
        }

        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight, r = h / 2;
            double t = T, tc = GlyphPainter.Clamp01(t);
            var off = Color.FromArgb(0x40, 0xFF, 0xFF, 0xFF);
            var track = new LinearGradientBrush(GlyphPainter.Lerp(off, OnA, tc), GlyphPainter.Lerp(off, OnB, tc), 0);
            track.Freeze();
            dc.DrawRoundedRectangle(track, null, new Rect(0, 0, w, h), r, r);
            if (tc > 0.01)
            {
                var hl = new SolidColorBrush(Color.FromArgb((byte)(40 * tc), 255, 255, 255)); hl.Freeze();
                dc.DrawRoundedRectangle(null, new Pen(hl, 1), new Rect(0.5, 0.5, w - 1, h - 1), r - 0.5, r - 0.5);
            }
            double kr = r - 2.5;
            double stretch = 2.5 * Hover;
            double x = r + (w - 2 * r) * t;
            var shadow = new SolidColorBrush(Color.FromArgb(0x50, 0, 0, 0)); shadow.Freeze();
            dc.DrawEllipse(shadow, null, new Point(x, r + 1.2), kr + 0.6, kr + 0.4);
            var knob = new SolidColorBrush(Color.FromRgb(0xFB, 0xFC, 0xFF)); knob.Freeze();
            dc.DrawRoundedRectangle(knob, null, new Rect(x - kr - stretch * (1 - tc), r - kr, 2 * kr + stretch, 2 * kr), kr, kr);
        }
    }

    public static class Ui
    {
        public static readonly IEasingFunction CubicOut = F(new CubicEase { EasingMode = EasingMode.EaseOut });
        public static readonly IEasingFunction CubicInOut = F(new CubicEase { EasingMode = EasingMode.EaseInOut });
        public static readonly IEasingFunction QuadOut = F(new QuadraticEase { EasingMode = EasingMode.EaseOut });
        public static readonly IEasingFunction QuadIn = F(new QuadraticEase { EasingMode = EasingMode.EaseIn });
        public static readonly IEasingFunction SineInOut = F(new SineEase { EasingMode = EasingMode.EaseInOut });
        public static readonly IEasingFunction ExpoOut = F(new ExponentialEase { EasingMode = EasingMode.EaseOut, Exponent = 5 });
        static IEasingFunction F(EasingFunctionBase e) { e.Freeze(); return e; }

        /// <summary>A computer that draws the window by the processor, or too slowly: things go straight to where they were
        /// going, so that each click is answered at once. Nothing else changes.</summary>
        public static bool Light = RenderCapability.Tier >> 16 == 0;
        static int slow;

        /// <summary>How a transition went: after three that were seen in jumps, no more of them.</summary>
        public static void Watch(int ms)
        {
            if (Light) return;
            int frames = 0; var clock = System.Diagnostics.Stopwatch.StartNew(); EventHandler tick = null;
            tick = delegate
            {
                frames++;
                if (clock.ElapsedMilliseconds < ms) return;
                CompositionTarget.Rendering -= tick;
                slow = clock.ElapsedMilliseconds / frames > 55 ? slow + 1 : 0;
                if (slow >= 3) { Light = true; Log.Info("Drawing is slow here (" + clock.ElapsedMilliseconds / frames + " ms a frame): no more transitions"); }
            };
            CompositionTarget.Rendering += tick;
        }

        static bool Straight(IAnimatable target, DependencyProperty dp, double to)
        {
            if (!Light) return false;
            target.BeginAnimation(dp, null); ((DependencyObject)target).SetValue(dp, to); return true;
        }

        public static void Animate(IAnimatable target, DependencyProperty dp, double to, double ms, IEasingFunction ease)
        {
            if (Straight(target, dp, to)) return;
            var a = new DoubleAnimation(to, TimeSpan.FromMilliseconds(ms)) { EasingFunction = ease };
            target.BeginAnimation(dp, a, HandoffBehavior.SnapshotAndReplace);
        }

        public static void Animate(IAnimatable target, DependencyProperty dp, double from, double to, double ms, IEasingFunction ease, double delayMs)
        {
            if (Straight(target, dp, to)) return;
            var a = new DoubleAnimation(from, to, TimeSpan.FromMilliseconds(ms)) { EasingFunction = ease, BeginTime = TimeSpan.FromMilliseconds(delayMs) };
            target.BeginAnimation(dp, a, HandoffBehavior.SnapshotAndReplace);
        }

        public static void AnimateColor(GradientStop stop, Color to, double ms)
        {
            if (ms <= 0) { stop.BeginAnimation(GradientStop.ColorProperty, null); stop.Color = to; return; }
            stop.BeginAnimation(GradientStop.ColorProperty, new ColorAnimation(to, TimeSpan.FromMilliseconds(ms)) { EasingFunction = CubicOut });
        }

        public static void AnimateColor(SolidColorBrush b, Color to, double ms)
        {
            if (ms <= 0) { b.BeginAnimation(SolidColorBrush.ColorProperty, null); b.Color = to; return; }
            b.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(to, TimeSpan.FromMilliseconds(ms)) { EasingFunction = CubicOut });
        }

        public static TextBlock Text(string s, double size, string color, FontWeight weight)
        {
            var t = new TextBlock { Text = Vitra.Lang.Tr(s), FontSize = size, Foreground = Theme.Brush(color), FontWeight = weight, FontFamily = Theme.Font };
            TextOptions.SetTextFormattingMode(t, TextFormattingMode.Ideal);
            return t;
        }

        /// <summary>A small floating glass surface, with room around it for its shadow.</summary>
        public static UIElement Glass(UIElement content, double radius, Thickness padding)
        {
            Border body;
            var g = GlassSurface(content, radius, padding, out body);
            g.Margin = new Thickness(26);
            return g;
        }

        /// <summary>Glass surface with the blue-to-violet edge light of the reference panel.</summary>
        public static Grid GlassSurface(UIElement content, double radius, Thickness padding, out Border bodyOut)
        {
            var root = new Grid();
            var glowBorder = new Border
            {
                CornerRadius = new CornerRadius(radius), Background = Brushes.Black, Margin = new Thickness(1),
                Effect = new DropShadowEffect { ShadowDepth = 0, BlurRadius = 34, Opacity = 0.55, Color = StylePreset.Hex("#5B5CFF"), RenderingBias = RenderingBias.Performance },
                IsHitTestVisible = false
            };
            var shadow = new Border
            {
                CornerRadius = new CornerRadius(radius), Background = Brushes.Black, Margin = new Thickness(6, 14, 6, -6),
                Effect = new BlurEffect { Radius = 30, RenderingBias = RenderingBias.Performance }, Opacity = 0.55, IsHitTestVisible = false
            };
            var bg = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0.35, 1) };
            bg.GradientStops.Add(new GradientStop(Color.FromArgb(0xF2, 0x1D, 0x22, 0x37), 0));
            bg.GradientStops.Add(new GradientStop(Color.FromArgb(0xF4, 0x12, 0x14, 0x24), 0.6));
            bg.GradientStops.Add(new GradientStop(Color.FromArgb(0xF6, 0x15, 0x11, 0x26), 1));
            var edge = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(1, 1) };
            edge.GradientStops.Add(new GradientStop(Color.FromArgb(0xE0, 0x4D, 0x9B, 0xFF), 0));
            edge.GradientStops.Add(new GradientStop(Color.FromArgb(0x55, 0x6A, 0x7C, 0xFF), 0.45));
            edge.GradientStops.Add(new GradientStop(Color.FromArgb(0xD0, 0x9A, 0x5C, 0xFF), 1));
            var body = new Border { CornerRadius = new CornerRadius(radius), Background = bg, BorderBrush = edge, BorderThickness = new Thickness(1.2), Padding = padding };
            var sheenBrush = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
            sheenBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0x16, 0xFF, 0xFF, 0xFF), 0));
            sheenBrush.GradientStops.Add(new GradientStop(Color.FromArgb(0x00, 0xFF, 0xFF, 0xFF), 1));
            var sheen = new Border
            {
                CornerRadius = new CornerRadius(radius, radius, 0, 0), Background = sheenBrush, Height = 90, VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(1.2), IsHitTestVisible = false
            };
            body.Child = content;
            root.Children.Add(shadow);
            root.Children.Add(glowBorder);
            root.Children.Add(body);
            root.Children.Add(sheen);
            bodyOut = body;
            return root;
        }

        /// <summary>Rounded glass button with hover/press feedback.</summary>
        public static Border Button(UIElement content, Brush bg, Brush border, Action click, CornerRadius radius)
        {
            var b = new Border
            {
                Background = bg, BorderBrush = border, BorderThickness = new Thickness(1), CornerRadius = radius, Cursor = Cursors.Hand,
                Child = content, RenderTransformOrigin = new Point(0.5, 0.5), RenderTransform = new ScaleTransform(1, 1)
            };
            var hl = new Border { CornerRadius = radius, Background = new SolidColorBrush(Color.FromArgb(0x16, 0xFF, 0xFF, 0xFF)), Opacity = 0, IsHitTestVisible = false };
            var inner = new Grid();
            b.Child = null;
            inner.Children.Add(hl);
            inner.Children.Add(content);
            b.Child = inner;
            var st = (ScaleTransform)b.RenderTransform;
            // Under the mouse the whole button lights up, its padding too.
            b.MouseEnter += delegate { var p = b.Padding; hl.Margin = new Thickness(-p.Left, -p.Top, -p.Right, -p.Bottom); Animate(hl, UIElement.OpacityProperty, 1, 160, CubicOut); };
            b.MouseLeave += delegate { Animate(hl, UIElement.OpacityProperty, 0, 220, CubicOut); Animate(st, ScaleTransform.ScaleXProperty, 1, 300, CubicOut); Animate(st, ScaleTransform.ScaleYProperty, 1, 300, CubicOut); };
            b.MouseLeftButtonDown += (s, e) => { e.Handled = true; Animate(st, ScaleTransform.ScaleXProperty, 0.965, 110, QuadOut); Animate(st, ScaleTransform.ScaleYProperty, 0.965, 110, QuadOut); };
            b.MouseLeftButtonUp += (s, e) =>
            {
                e.Handled = true;
                var spring = SpringEase.Create(0.45, 2.0);
                Animate(st, ScaleTransform.ScaleXProperty, 1, 480, spring); Animate(st, ScaleTransform.ScaleYProperty, 1, 480, spring);
                if (click != null) click();
            };
            return b;
        }
    }
}
