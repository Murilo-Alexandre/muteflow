# Makes the pair of keys that signs Vitra's packages: the public one goes in the app, the private one only where -Private says.
# Changing it stops the updates of whoever already has Vitra: they would have to run the new installer once.
param([Parameter(Mandatory)][string]$Private, [Parameter(Mandatory)][string]$Public)
$ErrorActionPreference = 'Stop'
if (Test-Path $Public) { throw "There is already a key: $Public" }
$rsa = New-Object Security.Cryptography.RSACryptoServiceProvider 3072; $rsa.PersistKeyInCsp = $false
[IO.File]::WriteAllText($Private, $rsa.ToXmlString($true)); [IO.File]::WriteAllText($Public, $rsa.ToXmlString($false))
"OK -> $Public"
