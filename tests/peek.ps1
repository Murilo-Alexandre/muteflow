# Copia o log e a configuração do MuteFlow instalado para tests\out (leitura de diagnóstico).
$out = Join-Path $PSScriptRoot 'out'
Copy-Item (Join-Path $env:LOCALAPPDATA 'MuteFlow\MuteFlow.log') (Join-Path $out 'app.log') -Force
Copy-Item (Join-Path $env:LOCALAPPDATA 'MuteFlow\settings.ini') (Join-Path $out 'app.ini') -Force
$a = Get-FileHash 'C:\dev\muteflow\bin\MuteFlow.dll'; $b = Get-FileHash (Join-Path $env:LOCALAPPDATA 'Programs\MuteFlow\MuteFlow.dll')
$bytes = [IO.File]::ReadAllBytes((Join-Path $env:LOCALAPPDATA 'Programs\MuteFlow\MuteFlow.dll'))
$hit = ([Text.Encoding]::Unicode.GetString($bytes).Contains('first layout')) -or ([Text.Encoding]::Unicode.GetString($bytes, 1, $bytes.Length - 1).Contains('first layout'))
"bin={0} inst={1} igual={2} temLog={3}" -f $a.Hash.Substring(0,12), $b.Hash.Substring(0,12), ($a.Hash -eq $b.Hash), $hit | Out-File (Join-Path $out 'peek.txt') -Encoding utf8
Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" | Where-Object { $_.CommandLine -like '*MuteFlow*' } | ForEach-Object { "{0} {1:HH:mm:ss} {2}" -f $_.ProcessId, $_.CreationDate, $_.CommandLine } | Out-File (Join-Path $out 'peek.txt') -Append -Encoding utf8
