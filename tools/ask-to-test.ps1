# Asks the person before a test that uses the mouse, the keyboard or the screen, and runs it only after a yes. For who develops Vitra.
#   ask-to-test.ps1 -What 'os cursores' -Minutes 3 -Test test.ps1 [-Restore back.ps1] [-Log result.txt]
# Nobody at the computer for a minute is a yes too, unless the answer was "wait". "Wait" leaves a small button in the corner, for when the person wants. ESC stops the test (a real one, not the tests' own).
# At the end, or when stopped, Vitra's settings and Windows' cursors are as they were, and a note says that the computer is free.
param([Parameter(Mandatory)][string]$What, [int]$Minutes = 3, [Parameter(Mandatory)][string]$Test, [string]$Restore, [string]$Log = "$env:TEMP\vitra-test.txt")
Add-Type -AssemblyName PresentationFramework, PresentationCore, WindowsBase
Add-Type @'
using System; using System.Runtime.InteropServices;
public static class Ask {
  delegate IntPtr Hook(int n, IntPtr w, IntPtr l);
  [DllImport("user32.dll")] static extern IntPtr SetWindowsHookEx(int id, Hook f, IntPtr m, uint t);
  [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr h);
  [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr h, int n, IntPtr w, IntPtr l);
  [DllImport("kernel32.dll", CharSet=CharSet.Unicode)] static extern IntPtr GetModuleHandle(string n);
  [DllImport("user32.dll")] static extern bool SystemParametersInfo(int a, int b, IntPtr c, int d);
  static Hook kept; static IntPtr h; public static bool Stopped;
  public static void Watch() { Stopped = false; kept = (n, w, l) => { if (n >= 0 && Marshal.ReadInt32(l) == 27 && (Marshal.ReadInt32(l, 8) & 0x10) == 0) Stopped = true; return CallNextHookEx(h, n, w, l); }; h = SetWindowsHookEx(13, kept, GetModuleHandle(null), 0); }
  [StructLayout(LayoutKind.Sequential)] struct In { public int Size; public uint Time; }
  [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref In i);
  public static double Idle() { var i = new In { Size = 8 }; GetLastInputInfo(ref i); return unchecked((uint)Environment.TickCount - i.Time) / 1000.0; }
  public static void End() { UnhookWindowsHookEx(h); }
  public static void Cursors() { SystemParametersInfo(0x57, 0, IntPtr.Zero, 0); }
}
'@
$trees = 'HKCU:\Software\Vitra', 'HKCU:\Control Panel\Cursors'
function State { $s = @{}; foreach ($t in $trees) { foreach ($k in @(Get-Item $t -ErrorAction SilentlyContinue) + @(Get-ChildItem $t -Recurse -ErrorAction SilentlyContinue)) { foreach ($n in $k.GetValueNames()) { $s["$($k.PSPath)|$n"] = @($k.GetValue($n, $null, 'DoNotExpandEnvironmentNames'), $k.GetValueKind($n)) } } }; $s }
function Key($p) { [Microsoft.Win32.Registry]::CurrentUser.CreateSubKey(($p -replace '^.*HKEY_CURRENT_USER\\', '')) }
function PutBack($was) {
    $now = State; $n = 0
    foreach ($x in $now.Keys) { if (-not $was.ContainsKey($x)) { $p, $v = $x -split '\|', 2; (Key $p).DeleteValue($v, $false); $n++ } }
    foreach ($x in $was.Keys) { if (-not $now.ContainsKey($x) -or "$($now[$x][0])" -cne "$($was[$x][0])") { $p, $v = $x -split '\|', 2; (Key $p).SetValue($v, $was[$x][0], $was[$x][1]); $n++ } }
    [Ask]::Cursors(); $n
}
function Say($t) { Add-Content $Log $t -Encoding UTF8 }
$script:answer = $null
function Card($text, $yes, $no, [switch]$Corner) {
    [xml]$x = @"
<Window xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation" WindowStyle="None" AllowsTransparency="True" Background="Transparent" Topmost="True" ShowInTaskbar="False" ShowActivated="False" SizeToContent="Height" Width="430" Title="Vitra: teste">
 <Border CornerRadius="16" Background="#F21B1D24" BorderBrush="#40FFFFFF" BorderThickness="1" Padding="22,18" Margin="12"><StackPanel>
  <TextBlock Text="Vitra" Foreground="#8FB8FF" FontFamily="Segoe UI Variable Display, Segoe UI" FontWeight="SemiBold" FontSize="13" Margin="0,0,0,8"/>
  <TextBlock Name="T" Foreground="#F2F4F8" FontFamily="Segoe UI Variable Text, Segoe UI" FontSize="15" TextWrapping="Wrap" LineHeight="22"/>
  <StackPanel Name="B" Orientation="Horizontal" HorizontalAlignment="Right" Margin="0,16,0,0"/>
 </StackPanel></Border></Window>
"@
    $w = [Windows.Markup.XamlReader]::Load((New-Object Xml.XmlNodeReader $x)); $w.FindName('T').Text = $text; $b = $w.FindName('B')
    foreach ($o in @(@($no, 'no', '#33FFFFFF', '#F2F4F8'), @($yes, 'yes', '#5B9BFF', '#0B1220'))) {
        if (-not $o[0]) { continue }
        $t = [Windows.Markup.XamlReader]::Parse("<Border xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' CornerRadius='9' Background='$($o[2])' Padding='16,8' Margin='8,0,0,0' Cursor='Hand'><TextBlock FontFamily='Segoe UI' FontSize='13' FontWeight='SemiBold' Foreground='$($o[3])'/></Border>")
        $t.Child.Text = $o[0]; $t.Tag = $o[1]; $t.add_MouseLeftButtonUp({ $script:answer = $this.Tag; [Windows.Window]::GetWindow($this).Close() }); [void]$b.Children.Add($t)
    }
    $a = [Windows.SystemParameters]::WorkArea
    $w.add_Loaded({ if ($Corner) { $this.Left = $a.Right - $this.ActualWidth - 8; $this.Top = $a.Bottom - $this.ActualHeight - 70 } else { $this.Left = $a.X + ($a.Width - $this.ActualWidth) / 2; $this.Top = $a.Y + ($a.Height - $this.ActualHeight) / 2 } }.GetNewClosure())
    $w
}
function Pump($ms) { $f = New-Object Windows.Threading.DispatcherFrame; $t = New-Object Windows.Threading.DispatcherTimer; $t.Interval = [TimeSpan]::FromMilliseconds($ms); $t.add_Tick({ $t.Stop(); $f.Continue = $false }.GetNewClosure()); $t.Start(); [Windows.Threading.Dispatcher]::PushFrame($f) }

Set-Content $Log 'perguntando' -Encoding UTF8
$ask = Card "Preciso utilizar seu computador por aproximadamente $Minutes minuto$(if ($Minutes -ne 1) { 's' }) para validar $What do Vitra. Podemos começar?`n`nVocê pode interromper com ESC a qualquer momento." 'Sim, pode começar' 'Aguarde um pouco'
$ask.Show(); while ($ask.IsVisible) { Pump 200; if ([Ask]::Idle() -ge 60) { $script:answer = 'yes'; $ask.Close() } }
if ($script:answer -ne 'yes') { Say 'aguarde'; $script:answer = $null; [void](Card "Teste em espera: $What. Quando puder, é só clicar." 'Pode começar agora' $null -Corner).ShowDialog() }
if ($script:answer -ne 'yes') { Say 'sem resposta'; Say 'FIM'; exit 3 }
Say 'aceito'; $was = State; $open = [bool](Get-CimInstance Win32_Process -Filter "name='powershell.exe'" | Where-Object CommandLine -match 'Vitra\\Vitra\.ps1'); [Ask]::Watch(); $out = "$Log.saida"
$note = Card "Testando $What. ESC interrompe." $null $null -Corner; $note.Show()
$p = Start-Process powershell.exe "-NoProfile -STA -ExecutionPolicy Bypass -File `"$Test`"" -PassThru -WindowStyle Hidden -RedirectStandardOutput $out -RedirectStandardError "$out.erro"
$null = $p.Handle; $until = (Get-Date).AddMinutes([Math]::Max(2 * $Minutes, 3))
while (-not $p.HasExited -and -not [Ask]::Stopped -and (Get-Date) -lt $until) { Pump 60 }
$how = if ($p.HasExited) { "terminou ($($p.ExitCode))" } elseif ([Ask]::Stopped) { 'interrompido com ESC' } else { 'passou do tempo' }
if (-not $p.HasExited) { taskkill.exe /T /F /PID $p.Id | Out-Null }
[Ask]::End(); $note.Close()
if ($Restore) { & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File $Restore | Out-Null }
$n = PutBack $was
# The files of the cursors in use may have gone with the test, or Vitra may have been closed for it: open again, it makes them.
function App { Get-CimInstance Win32_Process -Filter "name='powershell.exe'" | Where-Object CommandLine -match 'Vitra\\Vitra\.ps1' }
$root = (Get-ItemProperty 'HKCU:\Control Panel\Cursors').Arrow; $gone = $root -and -not (Test-Path ([Environment]::ExpandEnvironmentVariables($root)))
if ($open -and ($gone -or -not (App))) { App | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }; Start-Process wscript.exe "`"$env:ProgramFiles\Vitra\Vitra.vbs`" --startup"; Start-Sleep 12 }
$arrow = (Get-ItemProperty 'HKCU:\Control Panel\Cursors').Arrow; Say "seta em uso: $arrow $(if ($arrow) { Test-Path ([Environment]::ExpandEnvironmentVariables($arrow)) })"; Say $how; Say "valores devolvidos: $n"; foreach ($f in $out, "$out.erro") { if (Test-Path $f) { Say (Get-Content $f -Raw); Remove-Item $f } }; Say 'FIM'
$end = Card "Pronto: o teste d$What $(if ($how -like 'terminou*') { 'terminou' } else { 'foi interrompido' }), e tudo voltou a ser como estava. Você já pode usar o computador." 'Certo' $null -Corner
$end.Show(); for ($i = 0; $i -lt 200 -and $end.IsVisible; $i++) { Pump 100 }; if ($end.IsVisible) { $end.Close() }
