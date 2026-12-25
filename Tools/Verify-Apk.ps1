param(
    [Parameter(Mandatory)][string]$Apk,
    [Parameter(Mandatory)][string]$BuildTools
)
$ErrorActionPreference = 'Stop'
$path = (Resolve-Path -LiteralPath $Apk).ProviderPath
$hash = '5c4b63bfc12388af3d9f6994376ffca5b58142d44683ad7de66b1581d73b4cf4'
$signer = 'a21c785f6344dc018a2121dea59242f802029ed6faa490bc17211bdeb5ad7830'
if ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $hash) {
    throw 'APK SHA-256 differs from the tested build.'
}
$aapt = Join-Path $BuildTools 'aapt.exe'
$apksigner = Join-Path $BuildTools 'apksigner.bat'
$cert = & $apksigner verify --verbose --print-certs $path
if ($LASTEXITCODE -ne 0 -or $cert -notcontains "Signer #1 certificate SHA-256 digest: $signer") {
    throw 'APK signature or signer check failed.'
}
$permissions = & $aapt dump permissions $path
if ($LASTEXITCODE -ne 0 -or ($permissions -join '').Trim() -ne 'package: jp.colopl.nyankous.offline') {
    throw 'Unexpected package or requested permissions.'
}
'OK: matching APK, verified signature, expected package, no requested Android permissions.'

