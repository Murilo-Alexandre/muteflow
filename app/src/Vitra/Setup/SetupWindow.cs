using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shell;
using MuteFlow;

namespace Vitra.Setup
{
    /// <summary>The installer's window, and the uninstaller's.</summary>
    sealed class SetupWindow : Window
    {
        const string Ink = "#F4F7FD", Soft = "#A3ACC2";
        readonly bool remove; readonly Grid page = new Grid(); bool busy; int result = 2;

        public static int Open(bool remove)
        {
            Identity.Process();
            var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown }; Theme.Install(app);
            var w = new SetupWindow(remove);
            w.Closed += delegate { app.Shutdown(); };
            w.Show(); w.Activate(); app.Run();
            return w.result;
        }

        [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int n);

        internal SetupWindow(bool remove)
        {
            this.remove = remove;
            Title = "Vitra"; Width = 600; SizeToContent = SizeToContent.Height; WindowStartupLocation = WindowStartupLocation.CenterScreen; ResizeMode = ResizeMode.CanMinimize;
            WindowStyle = WindowStyle.None; FontFamily = Theme.Font; UseLayoutRounding = true;
            var g = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0.6, 1) };
            g.GradientStops.Add(new GradientStop(StylePreset.Hex("#1B2140"), 0)); g.GradientStops.Add(new GradientStop(StylePreset.Hex("#11131F"), 1)); Background = g;
            WindowChrome.SetWindowChrome(this, new WindowChrome { CaptionHeight = 0, GlassFrameThickness = new Thickness(0, 0, 0, 1), ResizeBorderThickness = new Thickness(0), CornerRadius = new CornerRadius(0), UseAeroCaptionButtons = false });
            Icon = CentralWindow.LogoImage(64);
            SourceInitialized += delegate { int on = 1, round = 2; var h = new WindowInteropHelper(this).Handle; DwmSetWindowAttribute(h, 20, ref on, 4); DwmSetWindowAttribute(h, 33, ref round, 4); };
            Closing += (s, e) => e.Cancel = busy;
            MouseLeftButtonDown += (s, e) => { try { DragMove(); } catch (InvalidOperationException) { } };
            var root = new DockPanel { Margin = new Thickness(34, 26, 34, 28) };
            var brand = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 22) };
            brand.Children.Add(new Logo { Width = 58, Height = 58 });
            var words = new StackPanel { Margin = new Thickness(16, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center };
            var name = Ui.Text("Vitra", 28, Ink, FontWeights.SemiBold); name.FontFamily = Theme.DisplayFont;
            words.Children.Add(name); words.Children.Add(Ui.Text("Windows, reimagined.  ·  " + Where.Mine, 12.5, Soft, FontWeights.Normal)); brand.Children.Add(words);
            DockPanel.SetDock(brand, Dock.Top); root.Children.Add(brand); root.Children.Add(page);
            Content = root;
            Store.Load();
            if (remove) AskRemove(); else Welcome();
        }

        static TextBlock Say(string text, double size, string color, double under)
        {
            var t = Ui.Text(text, size, color, FontWeights.Normal); t.TextWrapping = TextWrapping.Wrap; t.LineHeight = size * 1.5; t.Margin = new Thickness(0, 0, 0, under); return t;
        }

        void Show(UIElement e) { page.Children.Clear(); page.Children.Add(e); Ui.Animate(page, OpacityProperty, 0, 1, 180, Ui.CubicOut, 0); }

        static StackPanel Buttons(params UIElement[] all)
        {
            var b = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 18, -8, 0) };
            foreach (var x in all) b.Children.Add(x); return b;
        }

        sealed class Choice { public bool On; public UIElement View; }

        static Choice Pick(string label, string hint, bool on)
        {
            var c = new Choice { On = on }; var line = CentralWindow.Line(label, hint, CentralWindow.Switch(on, v => c.On = v)); line.Margin = new Thickness(0, 5, 0, 5); c.View = line; return c;
        }

        static Border Box(IEnumerable<Choice> all)
        {
            var sp = new StackPanel(); foreach (var c in all) sp.Children.Add(c.View);
            var b = CentralWindow.Card(sp); b.Margin = new Thickness(0, 0, 0, 9); return b;
        }

        // ------------------------------------------------------------------ in

        void Welcome()
        {
            var had = Where.Installed; var sp = new StackPanel();
            string text = had == null ? Lang.T("Choose what to turn on. Everything can be changed later in the Vitra center.", "Escolha o que ligar. Tudo pode ser mudado depois na Central Vitra.")
                : had < Where.Mine ? string.Format(Lang.T("Version {0} is installed. Everything that you set stays as it is.", "A versão {0} está instalada. Tudo o que você configurou continua como está."), had)
                : Lang.T("This version is already installed. Installing it again repairs it, and keeps what you set.", "Esta versão já está instalada. Instalar de novo a repara, e mantém o que você configurou.");
            sp.Children.Add(Say(text, 13.5, Soft, 14));
            var parts = new[] { "Dock", "Island", "Start", "Center", "Animations", "Glass", "Capture" }.Select(x => Store.Get(x)).ToDictionary(m => m, m => Pick(m.Name.ToString(), m.Hint.ToString(), m.Enabled));
            sp.Children.Add(Box(parts.Values));
            var start = Pick(Lang.T("Start with Windows", "Iniciar com o Windows"), null, UserPart.StartsWithWindows);
            var auto = Pick(Lang.T("Update by itself", "Atualizar automaticamente"), null, Updates.Auto);
            var desk = Pick(Lang.T("Shortcut on the desktop", "Atalho na área de trabalho"), null, false);
            sp.Children.Add(Box(new[] { start, auto, desk }));
            var rivals = Windhawk.Rivals(); Choice pause = null;
            if (rivals.Count > 0)
            {
                pause = Pick(Lang.T("Pause the mods that do the same", "Pausar os mods que fazem o mesmo"), string.Join(", ", rivals.Select(x => x.Replace("local@", ""))) + Lang.T(". They come back if Vitra is removed", ". Eles voltam se o Vitra for removido"), true);
                sp.Children.Add(Box(new[] { pause }));
            }
            if (!Windhawk.Ready) sp.Children.Add(Say(Lang.T("Windhawk, the free engine that the taskbar, the island and the windows' effects run on, will be downloaded from its official page and installed.", "O Windhawk, o motor gratuito que faz a barra, a ilha e os efeitos das janelas funcionarem, será baixado da página oficial e instalado."), 12, Soft, 0));
            sp.Children.Add(Buttons(CentralWindow.Push(Lang.T("Cancel", "Cancelar"), Close), CentralWindow.Push(had == null ? Lang.T("Install", "Instalar") : had < Where.Mine ? Lang.T("Update", "Atualizar") : Lang.T("Repair", "Reparar"), () =>
            {
                foreach (var p in parts) if (p.Key.Enabled != p.Value.On) p.Key.Enabled = p.Value.On;
                if (Updates.Auto != auto.On) Updates.Auto = auto.On;
                Work(Lang.T("Installing", "Instalando"), step => Flow.Install(pause != null && pause.On, start.On, desk.On, true, true, step),
                    Lang.T("Vitra is ready", "O Vitra está pronto"), Lang.T("The center opens in a moment. On the first time, the taskbar may take a minute to appear, while Windhawk gets to know this Windows.", "A Central abre em instantes. Na primeira vez, a barra pode levar um minuto para aparecer, enquanto o Windhawk conhece este Windows."), Welcome);
            }, true)));
            Show(sp);
        }

        // ------------------------------------------------------------------ out

        void AskRemove()
        {
            var sp = new StackPanel();
            sp.Children.Add(Say(Lang.T("Remove Vitra? The taskbar, the windows, the cursors and the sound outputs go back to being Windows' own.", "Remover o Vitra? A barra de tarefas, as janelas, os cursores e as saídas de som voltam a ser as do Windows."), 13.5, Soft, 14));
            var every = Pick(Lang.T("Remove everything, without a trace", "Remover tudo, sem deixar vestígios"), Lang.T("Also deletes the settings, the profiles and the imported cursors, and gives back the Windows options that Vitra changed. It can't be undone. Off, they are kept for the next time",
                "Também apaga as configurações, os perfis e os cursores importados, e devolve as opções do Windows que o Vitra mudou. Não dá para desfazer. Desligado, ficam guardados para a próxima vez"), false);
            var all = new List<Choice> { every }; Choice hawk = null;
            if (Windhawk.Ours) all.Add(hawk = Pick(Lang.T("Remove Windhawk too", "Remover também o Windhawk"), Lang.T("Vitra installed it, and no other mod uses it", "O Vitra o instalou, e nenhum outro mod o usa"), true));
            sp.Children.Add(Box(all));
            sp.Children.Add(Buttons(CentralWindow.Push(Lang.T("Cancel", "Cancelar"), Close), CentralWindow.Push(Lang.T("Remove", "Remover"), () =>
                Work(Lang.T("Removing", "Removendo"), step => Flow.Uninstall(!every.On, hawk != null && (hawk.On || every.On), step), Lang.T("Vitra was removed", "O Vitra foi removido"), Lang.T("Windows is as it was before.", "O Windows está como era antes."), AskRemove), true)));
            Show(sp);
        }

        // ------------------------------------------------------------------ meanwhile, and the end

        void Work(string title, Func<Action<Progress.State>, string> what, string done, string after, Action again)
        {
            busy = true;
            var sp = new StackPanel { MinHeight = 150 };
            var t = Say(title, 17, Ink, 6); var s = Say(Lang.T("Windows will ask for your permission.", "O Windows vai pedir sua permissão."), 13, Soft, 18);
            var fill = new Border { CornerRadius = new CornerRadius(3), Background = new LinearGradientBrush(StylePreset.Hex("#2BD6FF"), StylePreset.Hex("#8B6BFF"), 0), HorizontalAlignment = HorizontalAlignment.Left, Width = 0 };
            var bar = new Border { Height = 6, CornerRadius = new CornerRadius(3), Background = Theme.Brush("#1CFFFFFF"), Child = fill };
            sp.Children.Add(t); sp.Children.Add(s); sp.Children.Add(bar); Show(sp);
            ThreadPool.QueueUserWorkItem(delegate
            {
                string bad;
                try { bad = what(p => Dispatcher.BeginInvoke(new Action(() => { s.Text = p.Text; Ui.Animate(fill, WidthProperty, bar.ActualWidth * p.Percent / 100, 400, Ui.CubicOut); }))); }
                catch (Exception ex) { Log.Error("Setup", ex); bad = ex.Message; }
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    busy = false; result = bad == null ? 0 : 1;
                    var end = new StackPanel { MinHeight = 150 };
                    // Said as it is, and not "ready" with nothing on the screen.
                    if (bad == null && Where.Value("NotLoaded") != null)
                    {
                        done = Lang.T("Restart the computer to finish", "Reinicie o computador para terminar");
                        after = Lang.T("Vitra is installed, but Windows hasn't started every part yet. If something is still missing after that, press Repair in Vitra.", "O Vitra está instalado, mas o Windows ainda não iniciou todas as partes. Se algo ainda faltar depois disso, aperte Reparar na Central Vitra.");
                    }
                    end.Children.Add(Say(bad == null ? done : Lang.T("It didn't work", "Não deu certo"), 17, Ink, 6)); end.Children.Add(Say(bad ?? after, 13, Soft, 6));
                    end.Children.Add(bad == null ? Buttons(CentralWindow.Push(Lang.T("Close", "Fechar"), Close, true)) : Buttons(CentralWindow.Push(Lang.T("Close", "Fechar"), Close), CentralWindow.Push(Lang.T("Try again", "Tentar de novo"), again, true)));
                    Show(end);
                }));
            });
        }
    }
}
