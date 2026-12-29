# Reinicia o MuteFlow pelo inicializador real (wscript -> powershell oculto) e confere posição restaurada.
$out = Join-Path $PSScriptRoot 'out'
$f = Join-Path $out 'restart.txt'
Remove-Item $f -ErrorAction SilentlyContinue
$ini = Join-Path $env:LOCALAPPDATA 'MuteFlow\settings.ini'
$before = (Get-Content $ini | Where-Object { $_ -match '^(X|Y)=' }) -join ' '
Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" | Where-Object { $_.CommandLine -like '*Vitra.ps1*' -and $_.CommandLine -notmatch '--(?!startup|music)' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force }
Start-Sleep 1
$t0 = Get-Date
Start-Process (Join-Path $env:WINDIR 'System32\wscript.exe') -ArgumentList ('"' + (Join-Path $env:LOCALAPPDATA 'Programs\Vitra\Vitra.vbs') + '"')
Add-Type @'
using System; using System.Runtime.InteropServices; using System.Text;
public static class R {
  public delegate bool P(IntPtr h, IntPtr l);
  [DllImport("user32.dll")] public static extern bool EnumWindows(P p, IntPtr l);
  [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
  [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L, T, R, B; }
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
}
'@
$found = $null
for ($i = 0; $i -lt 60 -and -not $found; $i++) {
    Start-Sleep -Milliseconds 100
    $proc = Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" | Where-Object { $_.CommandLine -like '*Vitra.ps1*' -and $_.CommandLine -notmatch '--(?!startup|music)' } | Select-Object -First 1
    if (-not $proc) { continue }
    $id = [uint32]$proc.ProcessId
    [R]::EnumWindows({ param($h, $l) $p = 0; [void][R]::GetWindowThreadProcessId($h, [ref]$p)
        if ($p -eq $id -and [R]::IsWindowVisible($h)) { $sb = New-Object Text.StringBuilder 64; [void][R]::GetWindowText($h, $sb, 64)
            if ($sb.ToString() -eq 'MuteFlow') { $r = New-Object R+RECT; [void][R]::GetWindowRect($h, [ref]$r); $script:found = $r } }
        $true }, [IntPtr]::Zero) | Out-Null
}
$ms = ((Get-Date) - $t0).TotalMilliseconds
"antes: $before" | Out-File $f -Encoding utf8
if ($found) { "janela visível após {0:N0} ms em [{1},{2} - {3},{4}] -> centro X={5} Y={2}" -f $ms, $found.L, $found.T, $found.R, $found.B, [int](($found.L + $found.R) / 2) | Out-File $f -Append -Encoding utf8 }
else { 'janela NÃO apareceu em 6 s' | Out-File $f -Append -Encoding utf8 }
Start-Sleep 3
$p = Get-Process -Id $proc.ProcessId
"memória após partida: WorkingSet {0:N1} MB, privada {1:N1} MB" -f ($p.WorkingSet64/1MB), ($p.PrivateMemorySize64/1MB) | Out-File $f -Append -Encoding utf8
$c0 = $p.TotalProcessorTime.TotalMilliseconds; Start-Sleep 20; $p.Refresh()
"CPU ociosa em 20 s: {0:N0} ms" -f ($p.TotalProcessorTime.TotalMilliseconds - $c0) | Out-File $f -Append -Encoding utf8
"janelas visíveis do conhost: " + [bool](Get-Process conhost -ErrorAction SilentlyContinue | Where-Object { $_.MainWindowHandle -ne 0 -and $_.Id -in (Get-CimInstance Win32_Process -Filter "ParentProcessId=$($proc.ProcessId)").ProcessId }) | Out-File $f -Append -Encoding utf8
'fim' | Out-File $f -Append
