param(
    [Parameter(Mandatory)][string]$Apk,
    [Parameter(Mandatory)][string]$BuildTools
)
$ErrorActionPreference = 'Stop'
$path = (Resolve-Path -LiteralPath $Apk).ProviderPath
$hash = '4c322974852b2d2863a911f0eed1cca30a770a6e53463d085ea8a39f2a3969f7'
$signer = 'a21c785f6344dc018a2121dea59242f802029ed6faa490bc17211bdeb5ad7830'
if ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $hash) {
    throw 'APK SHA-256 differs from the tested offline.3 build.'
}
$aapt = Join-Path $BuildTools 'aapt.exe'
$apksigner = Join-Path $BuildTools 'apksigner.bat'
$cert = & $apksigner verify --verbose --print-certs $path
if ($LASTEXITCODE -ne 0 -or $cert -notcontains "Signer #1 certificate SHA-256 digest: $signer" -or
    $cert -notcontains 'Number of signers: 1') {
    throw 'APK signature or signer check failed.'
}
$permissions = & $aapt dump permissions $path
if ($LASTEXITCODE -ne 0 -or ($permissions -join '').Trim() -ne 'package: jp.colopl.nyankous.offline') {
    throw 'Unexpected package or requested permissions.'
}
$info = & $aapt dump badging $path
if ($LASTEXITCODE -ne 0 -or
    $info[0] -notmatch "^package: name='jp\.colopl\.nyankous\.offline' versionCode='40' versionName='2\.0\.1-offline\.3'" -or
    $info -notcontains "native-code: 'arm64-v8a'" -or $info -notcontains "sdkVersion:'25'" -or
    $info -notcontains "targetSdkVersion:'36'") {
    throw 'Unexpected version, SDK or ABI.'
}
'OK: offline.3 ARM64, matching APK, verified signature, expected package, no requested Android permissions.'
