param(
    [ValidateSet("win-x64", "win-arm64")]
    [string]$Runtime = "win-x64",
    [string]$Version = "1.0.0"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$publishDir = Join-Path $repoRoot "dist/publish-$Runtime"
$archivePath = Join-Path $repoRoot "dist/CreigPlay-$Version-$Runtime-portable.zip"

Push-Location $repoRoot
try {
    New-Item -ItemType Directory -Force -Path (Join-Path $repoRoot "dist") | Out-Null
    if (Test-Path $publishDir) {
        Remove-Item -Recurse -Force $publishDir
    }

    dotnet publish src/CreigPlay/CreigPlay.csproj `
        --configuration Release `
        --runtime $Runtime `
        --self-contained true `
        -p:PublishSingleFile=true `
        -p:IncludeNativeLibrariesForSelfExtract=true `
        --output $publishDir

    if (Test-Path $archivePath) {
        Remove-Item -Force $archivePath
    }

    Compress-Archive -Path "$publishDir\*" -DestinationPath $archivePath
    Write-Output "Created portable archive: $archivePath"
}
finally {
    Pop-Location
}
