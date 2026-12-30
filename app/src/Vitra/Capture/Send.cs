using System;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;
using MuteFlow;

namespace Vitra.Capture
{
    /// <summary>What was captured, to the paper or to the browser.</summary>
    static class Send
    {
        /// <summary>The picture that the Snipping Tool puts in the clipboard after `before`.</summary>
        public static void Fresh(uint before, Action<BitmapSource> then)
        {
            int left = 50; var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(80) };
            t.Tick += delegate
            {
                var picture = Win.GetClipboardSequenceNumber() != before ? Clip() : null; if (picture == null && --left > 0) return; t.Stop();
                if (picture != null) then(picture); else Log.Info("Capture: no picture came to the clipboard");
            };
            t.Start();
        }

        static BitmapSource Clip()
        {
            try
            {
                var d = Clipboard.GetDataObject(); if (d == null) return null; var png = d.GetData("PNG") as Stream; BitmapSource b = png != null ? BitmapFrame.Create(png, BitmapCreateOptions.None, BitmapCacheOption.OnLoad) : Clipboard.GetImage(); if (b == null) return null;
                b = new FormatConvertedBitmap(b, PixelFormats.Bgr24, null, 0); b.Freeze(); return b;
            }
            catch (Exception) { return null; } // somebody else has it open: again in a moment
        }

        static byte[] Png(BitmapSource b) { var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(b)); using (var m = new MemoryStream()) { e.Save(m); return m.ToArray(); } }

        // -------------------------------------------------------------- search

        /// <summary>A page of this computer that hands the picture to the engine, as its own site would. Nothing goes out before this.</summary>
        internal static string Page(string engine, byte[] png)
        {
            string to, field = "encoded_image", more = ""; string data = Convert.ToBase64String(png);
            if (engine == "bing") { to = "https://www.bing.com/images/search?view=detailv2&iss=sbiupload&FORM=SBIIDP&sbisrc=ImgPaste"; field = null; more = "<input type=hidden name=imageBin value=\"" + data + "\">"; }
            else if (engine == "yandex") { to = "https://yandex.com/images/search?rpt=imageview"; field = "upfile"; }
            else if (engine == "tineye") { to = "https://tineye.com/search"; field = "image"; }
            else to = "https://lens.google.com/v3/upload?ep=ccm&s=&st=" + (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds;
            return "<!doctype html><meta charset=utf-8><meta name=referrer content=no-referrer><title>Vitra</title><style>body{font:16px Segoe UI,sans-serif;background:#12141f;color:#eef;display:grid;place-items:center;height:90vh}</style><body><p>" + Lang.T("Opening the search…", "Abrindo a pesquisa…") +
                "</p><form id=f method=post enctype=multipart/form-data action=\"" + to + "\" hidden>" + more + (field == null ? "" : "<input id=i type=file name=" + field + ">") + "</form><script>" +
                (field == null ? "" : "var b=atob('" + data + "'),a=new Uint8Array(b.length);for(var n=0;n<b.length;n++)a[n]=b.charCodeAt(n);var d=new DataTransfer();d.items.add(new File([a],'image.png',{type:'image/png'}));document.getElementById('i').files=d.files;") + "document.getElementById('f').submit()</script>";
        }

        public static void Search(BitmapSource b)
        {
            // Engines refuse very big pictures, and see no better in them.
            double k = Math.Min(1, 1600.0 / Math.Max(b.PixelWidth, b.PixelHeight)); if (k < 1) b = new TransformedBitmap(b, new ScaleTransform(k, k));
            string folder = Path.Combine(Path.GetTempPath(), "Vitra"); Directory.CreateDirectory(folder); string page = Path.Combine(folder, "search-" + Guid.NewGuid().ToString("N") + ".html");
            foreach (var old in Directory.GetFiles(folder, "search-*.html")) try { File.Delete(old); } catch (IOException) { }
            File.WriteAllText(page, Page(Set.S("images.engine"), Png(b)), new UTF8Encoding(true)); Open(page);
            var t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(40) }; t.Tick += delegate { t.Stop(); try { File.Delete(page); } catch (IOException) { } }; t.Start(); // the picture doesn't stay behind
        }

        /// <summary>In the browser that opens the links, whatever opens .html files.</summary>
        static void Open(string page)
        {
            try
            {
                using (var u = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\Shell\Associations\UrlAssociations\https\UserChoice"))
                using (var c = Registry.ClassesRoot.OpenSubKey((u == null ? "" : u.GetValue("ProgId") as string) + @"\shell\open\command"))
                {
                    string line = c == null ? null : c.GetValue("") as string;
                    if (line != null && line.StartsWith("\"")) { int end = line.IndexOf('"', 1); string exe = line.Substring(1, end - 1); if (File.Exists(exe)) { Process.Start(new ProcessStartInfo(exe, "\"" + new Uri(page).AbsoluteUri + "\"") { UseShellExecute = false }); return; } }
                }
            }
            catch (Exception ex) { Log.Error("Capture: the browser", ex); }
            Process.Start(page);
        }

        // -------------------------------------------------------------- print

        public static void Print(BitmapSource b) { if (Set.S("images.printer") == "direct") ToPaper(b, null, 1, b.PixelWidth > b.PixelHeight, Set.S("images.fit") == "page", null); else new Sheet4(b).Show(); }

        /// <summary>Where the picture goes in the page, in hundredths of an inch.</summary>
        internal static System.Drawing.RectangleF Fit(System.Drawing.RectangleF page, double w, double h, bool grow)
        {
            double iw = w / 96 * 100, ih = h / 96 * 100, k = Math.Min(page.Width / iw, page.Height / ih); if (!grow) k = Math.Min(1, k); iw *= k; ih *= k;
            return new System.Drawing.RectangleF((float)(page.X + (page.Width - iw) / 2), (float)(page.Y + (grow ? (page.Height - ih) / 2 : 0)), (float)iw, (float)ih);
        }

        internal static bool ToPaper(BitmapSource b, string printer, int copies, bool wide, bool grow, string file)
        {
            try
            {
                using (var m = new MemoryStream(Png(b))) using (var image = System.Drawing.Image.FromStream(m)) using (var d = new PrintDocument())
                {
                    d.DocumentName = "Vitra"; if (printer != null) d.PrinterSettings.PrinterName = printer; if (!d.PrinterSettings.IsValid) throw new InvalidPrinterException(d.PrinterSettings);
                    if (file != null) { d.PrinterSettings.PrintToFile = true; d.PrinterSettings.PrintFileName = file; }
                    d.PrinterSettings.Copies = (short)Math.Max(1, copies); d.DefaultPageSettings.Landscape = wide; d.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40); d.PrintController = new StandardPrintController();
                    d.PrintPage += (s, e) => { e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic; e.Graphics.DrawImage(image, Fit(e.MarginBounds, b.PixelWidth, b.PixelHeight, grow)); e.HasMorePages = false; };
                    d.Print();
                }
                return true;
            }
            catch (Exception ex) { Log.Error("Capture: printing", ex); MessageBox.Show(Lang.T("Windows couldn't print: ", "O Windows não conseguiu imprimir: ") + ex.Message, "Vitra"); return false; }
        }
    }

    /// <summary>The preview, and the printer.</summary>
    sealed class Sheet4 : Window
    {
        readonly BitmapSource picture; readonly Canvas page = new Canvas { ClipToBounds = true, Background = Brushes.White }; readonly ListBox printers; bool wide, grow; int copies = 1;

        public Sheet4(BitmapSource b)
        {
            picture = b; wide = b.PixelWidth > b.PixelHeight; grow = Set.S("images.fit") == "page"; Title = Lang.T("Print", "Imprimir"); Icon = null; Width = 820; Height = 560; WindowStartupLocation = WindowStartupLocation.CenterScreen; Topmost = true; ResizeMode = ResizeMode.NoResize; WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; FontFamily = Theme.Font;
            var row = new Grid(); row.ColumnDefinitions.Add(new ColumnDefinition()); row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(290) });
            var frame = new Border { Child = page, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }; row.Children.Add(frame);
            var side = new StackPanel { Margin = new Thickness(22, 4, 4, 4) }; Grid.SetColumn(side, 1); row.Children.Add(side);
            side.Children.Add(Ui.Text(Title, 20, "#F5F8FF", FontWeights.SemiBold)); Label(side, Lang.T("Printer", "Impressora"));
            printers = new ListBox { Background = Theme.Brush("#22FFFFFF"), Foreground = Theme.Brush("#F5F8FF"), BorderThickness = new Thickness(0), Height = 150, Padding = new Thickness(4) }; ScrollViewer.SetHorizontalScrollBarVisibility(printers, ScrollBarVisibility.Disabled);
            string usual = new PrinterSettings().PrinterName; foreach (string p in PrinterSettings.InstalledPrinters) printers.Items.Add(p); printers.SelectedItem = usual; side.Children.Add(printers);
            Label(side, Lang.T("Page", "Página")); side.Children.Add(Pair(Lang.T("Portrait", "Retrato"), Lang.T("Landscape", "Paisagem"), wide, v => { wide = v; Draw(); }));
            Label(side, Lang.T("Size", "Tamanho")); side.Children.Add(Pair(Lang.T("Real", "Real"), Lang.T("Whole page", "Folha inteira"), grow, v => { grow = v; Draw(); }));
            var count = Ui.Text("1", 15, "#F5F8FF", FontWeights.SemiBold); count.Width = 34; count.TextAlignment = TextAlignment.Center; count.VerticalAlignment = VerticalAlignment.Center;
            var many = new StackPanel { Orientation = Orientation.Horizontal }; many.Children.Add(Small("–", () => { copies = Math.Max(1, copies - 1); count.Text = copies.ToString(); })); many.Children.Add(count); many.Children.Add(Small("+", () => { copies = Math.Min(99, copies + 1); count.Text = copies.ToString(); })); Label(side, Lang.T("Copies", "Cópias")); side.Children.Add(many);
            var end = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 16, 0, 0) };
            end.Children.Add(Text(Lang.T("Cancel", "Cancelar"), "#22FFFFFF", Close)); end.Children.Add(Text(Lang.T("Print", "Imprimir"), "#0A84FF", Go)); side.Children.Add(end);
            Border body; var glass = Ui.GlassSurface(row, 22, new Thickness(20), out body); glass.Margin = new Thickness(26); Content = glass; glass.MouseLeftButtonDown += delegate { try { DragMove(); } catch (InvalidOperationException) { } };
            KeyDown += (s, e) => { if (e.Key == Key.Escape) Close(); else if (e.Key == Key.Return) Go(); }; Draw(); Loaded += delegate { Activate(); };
        }

        static void Label(StackPanel p, string s) { var t = Ui.Text(s, 12, "#A9B4D0", FontWeights.Normal); t.Margin = new Thickness(2, 12, 0, 5); p.Children.Add(t); }
        static UIElement Small(string s, Action a) { var t = Ui.Text(s, 16, "#F5F8FF", FontWeights.SemiBold); t.HorizontalAlignment = HorizontalAlignment.Center; t.VerticalAlignment = VerticalAlignment.Center; var b = Ui.Button(t, Theme.Brush("#22FFFFFF"), Brushes.Transparent, a, new CornerRadius(9)); b.Width = b.Height = 30; return b; }
        static Border Text(string s, string color, Action a) { var b = Ui.Button(Ui.Text(s, 14, "#F5F8FF", FontWeights.SemiBold), Theme.Brush(color), Brushes.Transparent, a, new CornerRadius(11)); b.Padding = new Thickness(16, 8, 16, 9); b.Margin = new Thickness(8, 0, 0, 0); return b; }
        static UIElement Pair(string a, string b, bool second, Action<bool> set)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal }; Border x = null, y = null; Action<bool> show = v => { x.Background = Theme.Brush(v ? "#22FFFFFF" : "#0A84FF"); y.Background = Theme.Brush(v ? "#0A84FF" : "#22FFFFFF"); };
            x = Text(a, "#22FFFFFF", () => { show(false); set(false); }); y = Text(b, "#22FFFFFF", () => { show(true); set(true); }); x.Margin = new Thickness(0, 0, 6, 0); y.Margin = new Thickness(0); show(second); row.Children.Add(x); row.Children.Add(y); return row;
        }

        void Draw()
        {
            double w = wide ? 1169 : 827, h = wide ? 827 : 1169, k = Math.Min(400 / w, 420 / h); page.Width = w * k; page.Height = h * k; page.Children.Clear(); var r = Send.Fit(new System.Drawing.RectangleF(40, 40, (float)w - 80, (float)h - 80), picture.PixelWidth, picture.PixelHeight, grow);
            var i = new Image { Source = picture, Width = r.Width * k, Height = r.Height * k, Stretch = Stretch.Fill }; RenderOptions.SetBitmapScalingMode(i, BitmapScalingMode.HighQuality); Canvas.SetLeft(i, r.X * k); Canvas.SetTop(i, r.Y * k); page.Children.Add(i);
        }

        void Go() { string p = printers.SelectedItem as string; if (p == null) return; Hide(); Send.ToPaper(picture, p, copies, wide, grow, null); Close(); }
    }
}
