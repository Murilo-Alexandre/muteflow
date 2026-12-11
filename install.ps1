# Instala o MuteFlow só para o usuário atual (sem administrador):
#   app      -> %LOCALAPPDATA%\Programs\MuteFlow\MuteFlow.exe
#   config   -> %LOCALAPPDATA%\MuteFlow (criada pelo app)
#   início   -> HKCU\...\Run, atalho no Menu Iniciar e entrada em "Aplicativos instalados"
# Funciona tanto ao lado do MuteFlow.exe (pacote da release) quanto na raiz do código-fonte (usa bin\).
param([switch]$NoStart)
$ErrorActionPreference = 'Stop'
$src = Join-Path $PSScriptRoot 'MuteFlow.exe'
if (-not (Test-Path $src)) {
    $src = Join-Path $PSScriptRoot 'bin\MuteFlow.exe'
    if (-not (Test-Path $src)) { & (Join-Path $PSScriptRoot 'build.ps1') }
}

$dest = Join-Path $env:LOCALAPPDATA 'Programs\MuteFlow'
$exe  = Join-Path $dest 'MuteFlow.exe'

Get-Process MuteFlow -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 400
New-Item -ItemType Directory -Force $dest | Out-Null
Copy-Item $src $dest -Force
Copy-Item (Join-Path $PSScriptRoot 'uninstall.ps1') $dest -Force

Set-ItemProperty 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run' -Name 'MuteFlow' -Value "`"$exe`""

$sh = New-Object -ComObject WScript.Shell
$s = $sh.CreateShortcut((Join-Path ([Environment]::GetFolderPath('Programs')) 'MuteFlow.lnk'))
$s.TargetPath = $exe
$s.WorkingDirectory = $dest
$s.Description = 'MuteFlow: permitir / não permitir saídas de áudio'
$s.Save()

$u = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\MuteFlow'
New-Item $u -Force | Out-Null
$props = @{
    DisplayName     = 'MuteFlow'
    DisplayIcon     = $exe
    DisplayVersion  = (Get-Item $exe).VersionInfo.ProductVersion
    Publisher       = 'MuteFlow'
    InstallLocation = $dest
    UninstallString = "powershell.exe -NoProfile -ExecutionPolicy Bypass -WindowStyle Hidden -File `"$dest\uninstall.ps1`""
}
foreach ($k in $props.Keys) { Set-ItemProperty $u -Name $k -Value $props[$k] }
Set-ItemProperty $u -Name NoModify -Value 1 -Type DWord
Set-ItemProperty $u -Name NoRepair -Value 1 -Type DWord
Set-ItemProperty $u -Name EstimatedSize -Value ([int]((Get-Item $exe).Length / 1KB) + 1) -Type DWord

if (-not $NoStart) { Start-Process $exe -WorkingDirectory $dest }
Write-Host "MuteFlow instalado em $dest"
