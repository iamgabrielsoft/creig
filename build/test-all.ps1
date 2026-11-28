param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"
$env:DOTNET_ROLL_FORWARD = "Major"
$repoRoot = Split-Path -Parent $PSScriptRoot

$testProjects = @(
    "tests/CreigPlay.Core.Tests/CreigPlay.Core.Tests.csproj",
    "tests/CreigPlay.Lyrics.UnitTests/CreigPlay.Lyrics.UnitTests.csproj",
    "tests/CreigPlay.Playback.Tests/CreigPlay.Playback.Tests.csproj",
    "tests/CreigPlay.Storage.Tests/CreigPlay.Storage.Tests.csproj",
    "tests/CreigPlay.Presentation.Tests/CreigPlay.Presentation.Tests.csproj",
    "tests/CreigPlay.Localization.Tests/CreigPlay.Localization.Tests.csproj",
    "tests/CreigPlay.Integration.Tests/CreigPlay.Integration.Tests.csproj"
)

Push-Location $repoRoot
try {
    foreach ($project in $testProjects) {
        dotnet test $project --configuration $Configuration --verbosity minimal
    }
}
finally {
    Pop-Location
}
