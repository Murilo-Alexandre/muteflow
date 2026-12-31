# Makes a release in dist\<version>: Vitra-Setup.exe, the package that the updater downloads, its signed description
# and install.ps1. The mods must be built (tools/build-mod.sh). The private key comes from VITRA_SIGNING_KEY.
param([switch]$Test, [string]$PublicKey, [string]$Version, [string]$Out, [switch]$Broken)
$ErrorActionPreference = 'Stop'
$repo = Split-Path $PSScriptRoot
if (-not $env:VITRA_SIGNING_KEY) { throw 'VITRA_SIGNING_KEY is missing: the package would be refused.' }
if (-not $PublicKey) { $PublicKey = "$repo\app\assets\public-key.xml" }
$b = & "$repo\app\build.ps1" -Test:$Test -PublicKey $PublicKey -Version $Version | Select-Object -Last 1
$v = $b.Version; if (-not $Out) { $Out = "$repo\dist\$v" }
$stage = "$repo\build\stage-$v"
foreach ($d in $stage, $Out) { if (Test-Path $d) { Remove-Item $d -Recurse -Force }; New-Item -ItemType Directory $d | Out-Null }

# The package: the app, the mods already compiled and their code, and the licenses.
Copy-Item "$repo\app\bin\*" $stage -Recurse
New-Item -ItemType Directory "$stage\mods" | Out-Null
foreach ($m in 'dock', 'island', 'animations', 'glass', 'start', 'center', 'capture') {
    foreach ($f in Get-ChildItem "$repo\build\vitra-$m.*.dll") {
        if ($f.LastWriteTime -lt (Get-Item "$repo\mods\vitra-$m.wh.cpp").LastWriteTime -and -not $env:CI) { throw "$($f.Name) is older than its code: build it again." }
        Copy-Item $f.FullName "$stage\mods"
    }
    Copy-Item "$repo\mods\vitra-$m.wh.cpp" "$stage\mods"
}
if ($Test) {
    # Each test version has other mods (a few bytes at the end, that Windows ignores), and one of them doesn't start.
    foreach ($f in Get-ChildItem "$stage\mods\*.dll") { $w = [IO.File]::Open($f.FullName, 'Append'); $x = [Text.Encoding]::ASCII.GetBytes($v); $w.Write($x, 0, $x.Length); $w.Dispose() }
    if ($Broken) { [IO.File]::WriteAllText("$stage\Vitra.dll", 'broken') }
}
& python "$PSScriptRoot\mods-json.py" "$stage\mods"; if ($LASTEXITCODE) { throw 'mods.json' }
Copy-Item "$repo\LICENSE", "$repo\CREDITS.md", "$repo\tools\windhawk.json" $stage
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = "$Out\Vitra-$v.zip"
[IO.Compression.ZipFile]::CreateFromDirectory($stage, $zip, 'Optimal', $false)

# What it is, what is new and which Windhawk it needs, signed.
$utf8 = New-Object Text.UTF8Encoding $false
$notes = @{}
foreach ($l in 'en', 'pt-BR') {
    $f = "$repo\notes\$v.$l.md"
    if (Test-Path $f) { $notes[$l] = [IO.File]::ReadAllText($f, $utf8) } elseif ($Test) { $notes[$l] = 'Test' } else { throw "Missing: notes\$v.$l.md" }
}
$info = [ordered]@{
    version = $v; date = (Get-Date).ToUniversalTime().ToString('yyyy-MM-dd'); file = "Vitra-$v.zip"; size = (Get-Item $zip).Length
    sha256 = (Get-FileHash $zip).Hash.ToLower(); notes = $notes; windhawk = Get-Content "$repo\tools\windhawk.json" -Raw | ConvertFrom-Json
}
$data = $utf8.GetBytes(($info | ConvertTo-Json -Depth 5))
$rsa = New-Object Security.Cryptography.RSACryptoServiceProvider; $rsa.PersistKeyInCsp = $false; $rsa.FromXmlString($env:VITRA_SIGNING_KEY)
$sig = $rsa.SignData($data, [Security.Cryptography.SHA256]::Create())
$check = New-Object Security.Cryptography.RSACryptoServiceProvider; $check.PersistKeyInCsp = $false; $check.FromXmlString([IO.File]::ReadAllText($PublicKey))
if (-not $check.VerifyData($data, [Security.Cryptography.SHA256]::Create(), $sig)) { throw 'The private key is not the pair of the public one.' }
[IO.File]::WriteAllBytes("$Out\vitra-update.json", $data); [IO.File]::WriteAllBytes("$Out\vitra-update.json.sig", $sig)

# The installer: the same code as the app, with the package inside.
$more = '/target:winexe', '/platform:x64', '/main:Vitra.Setup.SetupExe', "/win32icon:$($b.Icon)", "/win32manifest:$repo\app\app.manifest",
    "/resource:$zip,Vitra-$v.zip", "/resource:$Out\vitra-update.json,vitra-update.json", "/resource:$Out\vitra-update.json.sig,vitra-update.json.sig", "/out:$Out\Vitra-Setup.exe"
$rest = $b.Arguments
& $b.Csc @more @rest; if ($LASTEXITCODE) { throw "csc: $LASTEXITCODE" }
$script = [IO.File]::ReadAllText("$PSScriptRoot\install.ps1").Replace('{PUBLIC-KEY}', [IO.File]::ReadAllText($PublicKey).Trim())
[IO.File]::WriteAllText("$Out\install.ps1", $script, $utf8)
Remove-Item $stage -Recurse -Force
Get-ChildItem $Out | ForEach-Object { '{0,-24} {1,9:n0} KB  {2}' -f $_.Name, ($_.Length / 1KB), (Get-FileHash $_.FullName).Hash.ToLower() }
