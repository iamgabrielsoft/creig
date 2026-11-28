param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [string]$ResultsDirectory = "artifacts/coverage"
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot

Push-Location $repoRoot
try {
    New-Item -ItemType Directory -Force -Path $ResultsDirectory | Out-Null
    dotnet test CreigPlay.sln `
        --configuration $Configuration `
        --settings coverlet.runsettings `
        --results-directory $ResultsDirectory
}
finally {
    Pop-Location
}
