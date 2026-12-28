using System;
using System.Windows;
using System.Windows.Media;

namespace Vitra
{
    /// <summary>The mark: two panes of glass meeting in a V, brighter where they overlap. The same drawing as assets/vitra.svg.</summary>
    public sealed class Logo : FrameworkElement
    {
        static Color C(uint v) { return Color.FromArgb((byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v); }

        static Brush Pane(uint a, uint b, Point from, Point to)
        {
            var g = new LinearGradientBrush(C(a), C(b), from, to) { MappingMode = BrushMappingMode.Absolute };
            g.Freeze();
            return g;
        }

        static void Bar(DrawingContext dc, Brush fill, double width, Point a, Point b)
        {
            var p = new Pen(fill, width) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
            p.Freeze();
            dc.DrawLine(p, a, b);
        }

        public static void Draw(DrawingContext dc, double size)
        {
            dc.PushTransform(new ScaleTransform(size / 256, size / 256));
            Point left = new Point(66, 62), right = new Point(190, 62), foot = new Point(128, 194);
            Bar(dc, Pane(0xFF2BD6FF, 0xFF3B6BFF, left, foot), 64, left, foot);
            Bar(dc, Pane(0xE6B98CFF, 0xCC5B5CFF, right, foot), 64, right, foot);
            // The light on each pane's edge.
            Bar(dc, Pane(0xE6FFFFFF, 0x00FFFFFF, new Point(48, 52), new Point(92, 150)), 5, new Point(45, 71), new Point(84, 154));
            Bar(dc, Pane(0xF2FFFFFF, 0x00FFFFFF, new Point(172, 46), new Point(140, 130)), 5, new Point(168, 52), new Point(131, 131));
            dc.Pop();
        }

        protected override void OnRender(DrawingContext dc) { Draw(dc, Math.Min(ActualWidth, ActualHeight)); }
    }
}
