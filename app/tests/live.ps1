# Validação ao vivo do MuteFlow instalado. Escreve tests\out\live.txt e capturas em tests\out\live\.
#   -Step info      processo, memória, CPU ociosa, registro, atalho, settings, log
#   -Step shot      captura da região do widget (e do painel, se aberto)
#   -Step external  muda os alto-falantes por fora do app (--set off/on) e filma a transição
#   -Step click     clica no símbolo (alternância real) e confere o estado
#   -Step panel     clica na cápsula, captura o painel, fecha com Esc
#   -Step drag      arrasta o widget 80 px e confere a posição salva
# Só clica se o ponto alvo pertencer de fato à janela do MuteFlow (nada coberto por outros apps).
param([string]$Step = 'info', [int]$Dx = -80, [int]$Dy = 0)
$ErrorActionPreference = 'Stop'
$out = Join-Path $PSScriptRoot 'out'
$shots = Join-Path $out 'live'
New-Item -ItemType Directory -Force $out, $shots | Out-Null
$log = Join-Path $out 'live.txt'
function W($s) { Add-Content $log ("[{0:HH:mm:ss.fff}] {1}" -f (Get-Date), $s) -Encoding utf8 }

Add-Type -AssemblyName System.Drawing, System.Windows.Forms
Add-Type @'
using System; using System.Runtime.InteropServices; using System.Text;
public static class U {
  public delegate bool EnumProc(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] public static extern bool EnumWindows(EnumProc p, IntPtr l);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
  [StructLayout(LayoutKind.Sequential)] public struct POINT { public int X, Y; }
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(POINT p);
  [DllImport("user32.dll")] public static extern IntPtr GetAncestor(IntPtr h, uint f);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern bool GetCursorPos(out POINT p);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, int x, int y, uint d, UIntPtr e);
  [DllImport("user32.dll")] public static extern void keybd_event(byte vk, byte sc, uint f, UIntPtr e);
}
'@

$proc = Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" | Where-Object { $_.CommandLine -like '*Vitra.ps1*' -and $_.CommandLine -notmatch '--(?!startup|music)' } | Select-Object -First 1
if (-not $proc) { W 'MuteFlow NÃO está rodando'; exit 1 }
$appPid = [uint32]$proc.ProcessId

function Get-Windows {
    $list = New-Object System.Collections.ArrayList
    [U]::EnumWindows({ param($h, $l)
        $p = 0; [void][U]::GetWindowThreadProcessId($h, [ref]$p)
        if ($p -eq $appPid -and [U]::IsWindowVisible($h)) {
            $sb = New-Object System.Text.StringBuilder 256; [void][U]::GetWindowText($h, $sb, 256)
            $r = New-Object U+RECT; [void][U]::GetWindowRect($h, [ref]$r)
            [void]$list.Add([pscustomobject]@{ H = $h; Title = $sb.ToString(); L = $r.L; T = $r.T; R = $r.R; B = $r.B })
        }
        $true }, [IntPtr]::Zero) | Out-Null
    $list
}
function Widget { Get-Windows | Where-Object { $_.Title -eq 'MuteFlow' } | Select-Object -First 1 }
function Ours([int]$x, [int]$y) {
    $pt = New-Object U+POINT; $pt.X = $x; $pt.Y = $y
    $h = [U]::GetAncestor([U]::WindowFromPoint($pt), 2)
    $p = 0; [void][U]::GetWindowThreadProcessId($h, [ref]$p)
    return $p -eq $appPid
}
function Shot([string]$name, [int]$l, [int]$t, [int]$r, [int]$b) {
    $bmp = New-Object System.Drawing.Bitmap ($r - $l), ($b - $t)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($l, $t, 0, 0, $bmp.Size)
    $bmp.Save((Join-Path $shots "$name.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $bmp.Dispose()
}
function Click([int]$x, [int]$y) {
    $old = New-Object U+POINT; [void][U]::GetCursorPos([ref]$old)
    [void][U]::SetCursorPos($x, $y); Start-Sleep -Milliseconds 120
    [U]::mouse_event(2, 0, 0, 0, [UIntPtr]::Zero); Start-Sleep -Milliseconds 70
    [U]::mouse_event(4, 0, 0, 0, [UIntPtr]::Zero); Start-Sleep -Milliseconds 80
    [void][U]::SetCursorPos($old.X, $old.Y)
}
function State { $f = Join-Path $out 'diag_live.txt'; & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File (Join-Path $env:LOCALAPPDATA 'Programs\Vitra\Vitra.ps1') --diag $f; (Get-Content $f | Where-Object { $_ -like 'widget*' }) -join ' ; ' }
$launcher = Join-Path $env:LOCALAPPDATA 'Programs\Vitra\Vitra.ps1'

$w = Widget
if (-not $w) { W 'Janela do widget não encontrada'; exit 1 }
$cx = [int](($w.L + $w.R) / 2)
$scale = 1.0  # monitores a 100%
$glyphY = $w.T + [int]((6 + 28 * 2.7 / 2) * $scale)
$capsY  = $w.B - [int]((18 + 13) * $scale)

switch ($Step) {
'info' {
    $p = Get-Process -Id $appPid
    $c0 = $p.TotalProcessorTime.TotalMilliseconds; Start-Sleep 10; $p.Refresh()
    W ("processo powershell PID {0} | início {1:HH:mm:ss} | WorkingSet {2:N1} MB | Privada {3:N1} MB | CPU ociosa em 10 s: {4:N0} ms | threads {5}" -f $appPid, $p.StartTime, ($p.WorkingSet64/1MB), ($p.PrivateMemorySize64/1MB), ($p.TotalProcessorTime.TotalMilliseconds - $c0), $p.Threads.Count)
    W ("linha de comando: " + $proc.CommandLine)
    $parent = Get-CimInstance Win32_Process -Filter ("ProcessId=" + $proc.ParentProcessId) -ErrorAction SilentlyContinue
    W ("processo pai: " + $(if ($parent) { $parent.Name } else { '(encerrado — wscript já saiu)' }))
    W ("conhost anexado: " + [bool](Get-CimInstance Win32_Process -Filter "Name='conhost.exe' AND ParentProcessId=$appPid"))
    foreach ($x in Get-Windows) { W ("janela '{0}' [{1},{2} - {3},{4}]" -f $x.Title, $x.L, $x.T, $x.R, $x.B) }
    W ("Run: " + (Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run').MuteFlow)
    W ("Run antigo SpeakerToggle: " + [bool]((Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run').SpeakerToggle))
    W ("Uninstall: " + (Get-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\MuteFlow' -ErrorAction SilentlyContinue).DisplayName)
    W ("Atalho: " + (Test-Path (Join-Path ([Environment]::GetFolderPath('Programs')) 'MuteFlow.lnk')))
    W ("settings.ini:`n" + (Get-Content (Join-Path $env:LOCALAPPDATA 'MuteFlow\settings.ini') -Raw))
    W ("log:`n" + ((Get-Content (Join-Path $env:LOCALAPPDATA 'MuteFlow\MuteFlow.log') -Tail 12) -join "`n"))
    $pt = New-Object U+POINT; $pt.X = $cx; $pt.Y = $glyphY
    $top = [U]::GetAncestor([U]::WindowFromPoint($pt), 2)
    $tp = 0; [void][U]::GetWindowThreadProcessId($top, [ref]$tp)
    $sb = New-Object System.Text.StringBuilder 256; [void][U]::GetWindowText($top, $sb, 256)
    $tr = New-Object U+RECT; [void][U]::GetWindowRect($top, [ref]$tr)
    W ("sobre o símbolo está: processo {0} '{1}' [{2},{3} - {4},{5}]" -f (Get-Process -Id $tp).ProcessName, $sb, $tr.L, $tr.T, $tr.R, $tr.B)
    W ("widget visível no centro do símbolo: " + (Ours $cx $glyphY) + " | na cápsula: " + (Ours $cx $capsY))
    W ("estado: " + (State))
}
'shot' { Shot ('widget_' + (Get-Date -f HHmmss)) ($w.L - 40) ($w.T - 20) ($w.R + 40) ($w.B + 20); W 'captura feita' }
'external' {
    $pad = 30
    foreach ($v in 'off', 'on') {
        $job = Start-Job -ScriptBlock { param($l, $v) & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File $l --set $v } -ArgumentList $launcher, $v
        $t0 = Get-Date
        for ($i = 0; $i -lt 22; $i++) { Shot ("ext_{0}_{1:D2}" -f $v, $i) ($w.L - $pad) ($w.T) ($w.R + $pad) ($w.B); Start-Sleep -Milliseconds 45 }
        Wait-Job $job | Out-Null; Remove-Job $job
        Start-Sleep -Milliseconds 900
        Shot ("ext_{0}_final" -f $v) ($w.L - $pad) ($w.T) ($w.R + $pad) ($w.B)
        W ("externo --set {0}: {1}" -f $v, (State))
    }
    W ("log:`n" + ((Get-Content (Join-Path $env:LOCALAPPDATA 'MuteFlow\MuteFlow.log') -Tail 6) -join "`n"))
}
'click' {
    if (-not (Ours $cx $glyphY)) { W 'símbolo coberto por outra janela: clique NÃO executado'; exit 2 }
    W ("antes: " + (State))
    Click $cx $glyphY
    for ($i = 0; $i -lt 18; $i++) { Shot ("click_{0:D2}" -f $i) ($w.L - 30) $w.T ($w.R + 30) $w.B; Start-Sleep -Milliseconds 45 }
    Start-Sleep -Milliseconds 800
    W ("depois do 1º clique: " + (State))
    Click $cx $glyphY
    Start-Sleep -Milliseconds 1500
    W ("depois do 2º clique: " + (State))
}
'panel' {
    if (-not (Ours $cx $capsY)) { W 'cápsula coberta por outra janela: clique NÃO executado'; exit 2 }
    $t0 = Get-Date
    Click $cx $capsY
    $rl = [Math]::Max(0, $w.R - 470); $rt = [Math]::Max(0, $w.T - 620)
    for ($i = 0; $i -lt 14; $i++) { Shot ("panel_open_{0:D2}" -f $i) $rl $rt ($w.R + 10) $w.B; Start-Sleep -Milliseconds 40 }
    Start-Sleep -Milliseconds 400
    $p = Get-Windows | Where-Object { $_.Title -like 'MuteFlow ?*' } | Select-Object -First 1
    if (-not $p) { W 'painel NÃO abriu'; exit 3 }
    W ("painel [{0},{1} - {2},{3}] widget [{4},{5} - {6},{7}]" -f $p.L, $p.T, $p.R, $p.B, $w.L, $w.T, $w.R, $w.B)
    Shot 'panel_open' ([Math]::Min($p.L, $w.L)) ([Math]::Min($p.T, $w.T)) ([Math]::Max($p.R, $w.R)) ([Math]::Max($p.B, $w.B))
    # Liga/desliga pela linha do painel (alternância real pelo toggle) e volta.
    Click ($p.R - 40 - 40) ($p.T + 40 + 118)
    Start-Sleep -Milliseconds 700
    Shot 'panel_toggled' ([Math]::Min($p.L, $w.L)) ([Math]::Min($p.T, $w.T)) ([Math]::Max($p.R, $w.R)) ([Math]::Max($p.B, $w.B))
    W ("após toggle no painel: " + (State))
    Click ($p.R - 40 - 40) ($p.T + 40 + 118)
    Start-Sleep -Milliseconds 900
    W ("após 2º toggle no painel: " + (State))
    [U]::keybd_event(0x1B, 0, 0, [UIntPtr]::Zero); [U]::keybd_event(0x1B, 0, 2, [UIntPtr]::Zero)
    Start-Sleep -Milliseconds 500
    W ("painel fechado com Esc: " + (-not (Get-Windows | Where-Object { $_.Title -like 'MuteFlow ?*' })))
}
'drag' {
    if (-not (Ours $cx $glyphY)) { W 'símbolo coberto: arrasto NÃO executado'; exit 2 }
    $old = New-Object U+POINT; [void][U]::GetCursorPos([ref]$old)
    [void][U]::SetCursorPos($cx, $glyphY); Start-Sleep -Milliseconds 120
    [U]::mouse_event(2, 0, 0, 0, [UIntPtr]::Zero)
    for ($i = 1; $i -le 16; $i++) { [void][U]::SetCursorPos($cx + [int]($Dx * $i / 16), $glyphY + [int]($Dy * $i / 16)); Start-Sleep -Milliseconds 16 }
    [U]::mouse_event(4, 0, 0, 0, [UIntPtr]::Zero); Start-Sleep -Milliseconds 300
    [void][U]::SetCursorPos($old.X, $old.Y)
    $n = Widget
    W ("arrasto {0},{1}: janela de [{2},{3}] para [{4},{5}]" -f $Dx, $Dy, $w.L, $w.T, $n.L, $n.T)
    W ("settings.ini: " + ((Get-Content (Join-Path $env:LOCALAPPDATA 'MuteFlow\settings.ini') | Where-Object { $_ -match '^(X|Y)=' }) -join ' '))
}
}
