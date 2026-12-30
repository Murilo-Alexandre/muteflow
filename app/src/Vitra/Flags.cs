using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Vitra
{
    /// <summary>The flag beside a language, drawn here: Windows has no pictures of flags among its characters.</summary>
    public sealed class Flag : FrameworkElement
    {
        readonly string code;
        public Flag(string code) { this.code = code; Width = 21; Height = 15; VerticalAlignment = VerticalAlignment.Center; }

        static Brush B(string c) { return MuteFlow.Theme.Brush(c); }

        protected override void OnRender(DrawingContext d)
        {
            var all = new Rect(0, 0, 21, 15);
            d.PushClip(new RectangleGeometry(all, 3, 3));
            switch (code)
            {
                case "pt-BR":
                    d.DrawRectangle(B("#009C3B"), null, all);
                    d.DrawGeometry(B("#FFDF00"), null, Geometry.Parse("M10.5,1.8 L19,7.5 L10.5,13.2 L2,7.5 Z"));
                    d.DrawEllipse(B("#002776"), null, new Point(10.5, 7.5), 3.3, 3.3);
                    d.DrawGeometry(null, new Pen(Brushes.White, 0.7), Geometry.Parse("M7.4,6.7 Q10.6,6 13.5,8.8")); break;
                case "pt-PT":
                    d.DrawRectangle(B("#D80027"), null, all); d.DrawRectangle(B("#046A38"), null, new Rect(0, 0, 8.4, 15));
                    d.DrawEllipse(B("#FFE000"), null, new Point(8.4, 7.5), 3.2, 3.2);
                    d.DrawGeometry(B("#D80027"), new Pen(Brushes.White, 0.7), Geometry.Parse("M6.9,5.9 L9.9,5.9 L9.9,7.8 A1.5,1.5 0 0 1 6.9,7.8 Z")); break;
                case "en":
                    for (int i = 0; i < 13; i++) d.DrawRectangle(i % 2 == 0 ? B("#C8233B") : Brushes.White, null, new Rect(0, i * 15 / 13.0, 21, 15 / 13.0 + 0.05));
                    d.DrawRectangle(B("#3C3B6E"), null, new Rect(0, 0, 9.4, 8.1));
                    for (int y = 0; y < 4; y++) for (int x = 0; x < 5; x++) d.DrawEllipse(Brushes.White, null, new Point(1.1 + x * 1.8, 1.1 + y * 1.95), 0.42, 0.42);
                    break;
                case "es":
                    d.DrawRectangle(B("#C60B1E"), null, all); d.DrawRectangle(B("#FFC400"), null, new Rect(0, 3.75, 21, 7.5));
                    d.DrawRoundedRectangle(B("#AD1519"), null, new Rect(5, 5.7, 3, 3.8), 0.9, 0.9); break;
                case "fr": Bars(d, false, "#0055A4", "#FFFFFF", "#EF4135"); break;
                case "it": Bars(d, false, "#009246", "#FFFFFF", "#CE2B37"); break;
                case "de": Bars(d, true, "#111111", "#DD0000", "#FFCE00"); break;
                case "ru": Bars(d, true, "#FFFFFF", "#0039A6", "#D52B1E"); break;
                case "zh-CN":
                    d.DrawRectangle(B("#DE2910"), null, all); Star(d, 4.6, 5, 2.7, -90);
                    Star(d, 9, 2, 0.95, -60); Star(d, 10.7, 3.9, 0.95, -80); Star(d, 10.7, 6.5, 0.95, -90); Star(d, 9, 8.3, 0.95, -60); break;
                case "ja": d.DrawRectangle(Brushes.White, null, all); d.DrawEllipse(B("#BC002D"), null, new Point(10.5, 7.5), 4.4, 4.4); break;
                case "ko":
                    d.DrawRectangle(Brushes.White, null, all);
                    d.PushTransform(new RotateTransform(33.7, 10.5, 7.5));
                    d.DrawEllipse(B("#0047A0"), null, new Point(10.5, 7.5), 3.7, 3.7);
                    d.DrawGeometry(B("#CD2E3A"), null, Geometry.Parse("M6.8,7.5 A3.7,3.7 0 0 1 14.2,7.5 A1.85,1.85 0 0 1 10.5,7.5 A1.85,1.85 0 0 0 6.8,7.5 Z"));
                    d.Pop();
                    foreach (var s in new[] { 1, -1 })
                        foreach (var x in new[] { 3.6, 17.4 })
                        {
                            double y = (x < 10) == (s > 0) ? 3.4 : 11.6;
                            d.PushTransform(new RotateTransform((x < 10) == (y < 7) ? -56.3 : 56.3, x, y));
                            for (int i = -1; i < 2; i++) d.DrawRectangle(B("#111111"), null, new Rect(x - 1.7, y + i * 1.05 - 0.33, 3.4, 0.66));
                            d.Pop();
                        }
                    break;
            }
            d.Pop();
            d.DrawRoundedRectangle(null, new Pen(B("#38FFFFFF"), 1), new Rect(0.5, 0.5, 20, 14), 2.6, 2.6);
        }

        static void Bars(DrawingContext d, bool down, params string[] c)
        {
            for (int i = 0; i < 3; i++) d.DrawRectangle(B(c[i]), null, down ? new Rect(0, i * 5, 21, 5) : new Rect(i * 7, 0, 7, 15));
        }

        static void Star(DrawingContext d, double x, double y, double r, double turn)
        {
            var p = Enumerable.Range(0, 10).Select(i => { double a = (turn + i * 36) * Math.PI / 180, q = i % 2 == 0 ? r : r * 0.4; return string.Format(CultureInfo.InvariantCulture, "{0:0.##},{1:0.##}", x + q * Math.Cos(a), y + q * Math.Sin(a)); });
            d.DrawGeometry(B("#FFDE00"), null, Geometry.Parse("M" + string.Join(" L", p) + " Z"));
        }
    }
}
