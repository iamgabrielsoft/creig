param(
    [string]$Version = "1.0.0",
    [string]$InnoSetupCompiler = "iscc.exe"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$issFile = Join-Path $repoRoot "installer/CreigPlay.iss"

Push-Location $repoRoot
try {
    & (Join-Path $PSScriptRoot "package-portable.ps1") -Runtime "win-x64" -Version $Version
    & $InnoSetupCompiler "/DAppVersion=$Version" $issFile
}
finally {
    Pop-Location
}
