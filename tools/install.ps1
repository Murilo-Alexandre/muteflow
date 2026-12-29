# Vitra: the same installation as Vitra-Setup.exe, for computers where Windows refuses programs without a
# publisher's certificate (Smart App Control). It downloads the newest package, checks its signature and opens the installer.
param([switch]$Quiet, [string]$From = 'https://github.com/Murilo-Alexandre/muteflow/releases/latest/download/')
$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue'
[Net.ServicePointManager]::SecurityProtocol = 'Tls12'
$dir = Join-Path $env:TEMP "Vitra-$([Guid]::NewGuid().ToString('N').Substring(0, 8))"; New-Item -ItemType Directory $dir | Out-Null
try {
    $web = New-Object Net.WebClient
    foreach ($f in 'vitra-update.json', 'vitra-update.json.sig') { $web.DownloadFile("$From$f", "$dir\$f") }
    $rsa = New-Object Security.Cryptography.RSACryptoServiceProvider; $rsa.PersistKeyInCsp = $false
    $rsa.FromXmlString('{PUBLIC-KEY}')
    if (-not $rsa.VerifyData([IO.File]::ReadAllBytes("$dir\vitra-update.json"), [Security.Cryptography.SHA256]::Create(), [IO.File]::ReadAllBytes("$dir\vitra-update.json.sig"))) { throw 'This package is not signed by Vitra.' }
    $info = [IO.File]::ReadAllText("$dir\vitra-update.json") | ConvertFrom-Json
    Write-Host "Vitra $($info.version)..."
    $web.DownloadFile("$From$($info.file)", "$dir\$($info.file)")
    if ((Get-FileHash "$dir\$($info.file)").Hash -ne $info.sha256) { throw 'The downloaded file is damaged.' }
    Expand-Archive "$dir\$($info.file)" "$dir\app"
    $more = @(if ($Quiet) { '--quiet' })
    & "$env:WINDIR\System32\WindowsPowerShell\v1.0\powershell.exe" -NoProfile -STA -ExecutionPolicy Bypass -File "$dir\app\Vitra.ps1" --install $dir @more
    if ($LASTEXITCODE -eq 1) { throw 'Vitra was not installed.' }
}
finally { Remove-Item $dir -Recurse -Force -ErrorAction SilentlyContinue }
