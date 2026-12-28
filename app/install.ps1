# Instala o MuteFlow só para o usuário atual (sem administrador) e remove o antigo SpeakerToggle.
#   app      -> %LOCALAPPDATA%\Programs\MuteFlow   (MuteFlow.dll + inicializadores)
#   config   -> %LOCALAPPDATA%\MuteFlow             (settings.ini e log, criados pelo app)
#   início   -> HKCU\...\Run, atalho no Menu Iniciar e entrada em "Aplicativos instalados"
# Execução local com o Smart App Control ativo: wscript (sem console) -> powershell oculto -> DLL em memória.
param([switch]$NoStart)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
& (Join-Path $root 'build.ps1') | Out-Null

$dest = Join-Path $env:LOCALAPPDATA 'Programs\MuteFlow'
$run  = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
$progs = [Environment]::GetFolderPath('Programs')

function Stop-MuteFlow {
    Get-CimInstance Win32_Process -Filter "Name='powershell.exe'" |
        Where-Object { $_.CommandLine -like '*MuteFlow.ps1*' -and $_.CommandLine -notlike '*--*' } |
        ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
}

# 1) Remove o app antigo (SpeakerToggle), mantendo os alto-falantes como estão.
Get-Process SpeakerToggle -ErrorAction SilentlyContinue | Stop-Process -Force
Remove-ItemProperty $run -Name 'SpeakerToggle' -ErrorAction SilentlyContinue
Remove-Item 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\SpeakerToggle' -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item (Join-Path $progs 'SpeakerToggle.lnk') -Force -ErrorAction SilentlyContinue
Remove-Item (Join-Path $env:LOCALAPPDATA 'Programs\SpeakerToggle') -Recurse -Force -ErrorAction SilentlyContinue
Remove-Item (Join-Path $env:LOCALAPPDATA 'SpeakerToggle') -Recurse -Force -ErrorAction SilentlyContinue

# 2) Copia o MuteFlow.
Stop-MuteFlow
Start-Sleep -Milliseconds 400
New-Item -ItemType Directory -Force $dest | Out-Null
Copy-Item (Join-Path $root 'bin\*') $dest -Force
Copy-Item (Join-Path $root 'assets\MuteFlow.ico') $dest -Force
Copy-Item (Join-Path $root 'uninstall.ps1') $dest -Force
$vbs = Join-Path $dest 'MuteFlow.vbs'
$launch = "wscript.exe `"$vbs`""

# 3) Iniciar com o Windows (sem console).
Set-ItemProperty $run -Name 'MuteFlow' -Value $launch

# 4) Atalho no Menu Iniciar, com o ícone do app.
$sh = New-Object -ComObject WScript.Shell
$s = $sh.CreateShortcut((Join-Path $progs 'MuteFlow.lnk'))
$s.TargetPath = Join-Path $env:WINDIR 'System32\wscript.exe'
$s.Arguments = "`"$vbs`""
$s.WorkingDirectory = $dest
$s.IconLocation = (Join-Path $dest 'MuteFlow.ico') + ',0'
$s.Description = 'MuteFlow: permitir / não permitir saídas de áudio'
$s.Save()

# 5) Configurações > Aplicativos > Aplicativos instalados
$u = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\MuteFlow'
New-Item $u -Force | Out-Null
$props = @{
    DisplayName     = 'MuteFlow'
    DisplayIcon     = (Join-Path $dest 'MuteFlow.ico')
    DisplayVersion  = '2.0.0'
    Publisher       = 'MuteFlow'
    InstallLocation = $dest
    UninstallString = "powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$dest\uninstall.ps1`""
}
foreach ($k in $props.Keys) { Set-ItemProperty $u -Name $k -Value $props[$k] }
Set-ItemProperty $u -Name NoModify -Value 1 -Type DWord
Set-ItemProperty $u -Name NoRepair -Value 1 -Type DWord
Set-ItemProperty $u -Name EstimatedSize -Value ([int]((Get-ChildItem $dest | Measure-Object Length -Sum).Sum / 1KB) + 1) -Type DWord

if (-not $NoStart) { Start-Process (Join-Path $env:WINDIR 'System32\wscript.exe') -ArgumentList "`"$vbs`"" }
Write-Host "MuteFlow instalado em $dest"
