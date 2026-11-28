param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot

Push-Location $repoRoot
try {
    dotnet restore CreigPlay.sln
    dotnet build CreigPlay.sln --configuration $Configuration --no-restore
}
finally {
    Pop-Location
}
