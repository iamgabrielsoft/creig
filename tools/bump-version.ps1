param(
    [Parameter(Mandatory = $true)]
    [ValidatePattern("^\d+\.\d+\.\d+$")]
    [string]$Version
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot
$appProject = Join-Path $repoRoot "src/CreigPlay/CreigPlay.csproj"

$content = Get-Content -Path $appProject -Raw
$content = [regex]::Replace($content, "<Version>[^<]+</Version>", "<Version>$Version</Version>")
$content = [regex]::Replace($content, "<AssemblyVersion>[^<]+</AssemblyVersion>", "<AssemblyVersion>$Version.0</AssemblyVersion>")
$content = [regex]::Replace($content, "<FileVersion>[^<]+</FileVersion>", "<FileVersion>$Version.0</FileVersion>")

Set-Content -Path $appProject -Value $content -NoNewline
Write-Output "Updated CreigPlay.csproj to version $Version"
