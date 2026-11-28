param(
    [string]$Directory = "dist",
    [string]$OutputFile = "SHA256SUMS.txt"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $Directory)) {
    throw "Artifact directory not found: $Directory"
}

$outputPath = Join-Path $Directory $OutputFile
$files = Get-ChildItem -Path $Directory -File |
    Where-Object { $_.Name -ne $OutputFile } |
    Sort-Object Name

$lines = foreach ($file in $files) {
    $hash = (Get-FileHash -Path $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
    "$hash  $($file.Name)"
}

Set-Content -Path $outputPath -Value $lines
Write-Output "Wrote $($lines.Count) SHA-256 entries to $outputPath"
