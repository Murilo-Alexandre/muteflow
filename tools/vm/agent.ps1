# Inside the test's Windows: runs what tools/vm/run.py asks, as the person (not elevated) or as an administrator, and sends back what it said.
param([switch]$Install, [string]$Who)
$ProgressPreference = 'SilentlyContinue'; $host1 = 'http://10.0.2.2:8000'
if ($Install) {
    # Consoles in Windows' own window, that is really hidden: in Windows Terminal it has a button in the taskbar, that may ask for attention and keep a hidden taskbar open.
    foreach ($n in 'DelegationConsole', 'DelegationTerminal') { reg.exe add 'HKCU\Console\%%Startup' /v $n /t REG_SZ /d '{B23D10C0-E52E-411E-9D5B-C09FDF709C7D}' /f | Out-Null }
    foreach ($w in 'person', 'admin') {
        $a = New-ScheduledTaskAction -Execute powershell.exe -Argument "-NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File C:\agent.ps1 -Who $w"
        $p = New-ScheduledTaskPrincipal -UserId "$env:COMPUTERNAME\Person" -LogonType Interactive -RunLevel $(if ($w -eq 'admin') { 'Highest' } else { 'Limited' })
        $s = New-ScheduledTaskSettingsSet -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -ExecutionTimeLimit 0
        Register-ScheduledTask "test-$w" -Action $a -Trigger (New-ScheduledTaskTrigger -AtLogOn) -Principal $p -Settings $s -Force | Out-Null; Start-ScheduledTask "test-$w"
    }
    powercfg /change monitor-timeout-ac 0; powercfg /change standby-timeout-ac 0
    exit
}
Invoke-WebRequest "$host1/hello/$Who" -UseBasicParsing | Out-Null
for (;;) {
    try { $r = Invoke-WebRequest "$host1/job/$Who" -UseBasicParsing -TimeoutSec 30 } catch { Start-Sleep 1; continue }
    if ($r.StatusCode -ne 200) { Start-Sleep -Milliseconds 700; continue }
    $f = "$env:TEMP\job-$Who.ps1"; [IO.File]::WriteAllText($f, [Text.Encoding]::UTF8.GetString($r.RawContentStream.ToArray()), (New-Object Text.UTF8Encoding $true))
    $o = & powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File $f 2>&1 | Out-String
    $body = [Text.Encoding]::UTF8.GetBytes("$LASTEXITCODE`n$o")
    for ($i = 0; $i -lt 20; $i++) { try { Invoke-WebRequest "$host1/done/$Who" -Method Post -Body $body -UseBasicParsing | Out-Null; break } catch { Start-Sleep 1 } }
}
