param(
    [string]$ChecksumsFile = "dist/SHA256SUMS.txt"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path $ChecksumsFile)) {
    throw "Checksums file not found: $ChecksumsFile"
}

$baseDir = Split-Path -Parent $ChecksumsFile
$lines = Get-Content -Path $ChecksumsFile | Where-Object { -not [string]::IsNullOrWhiteSpace($_) }

foreach ($line in $lines) {
    $parts = $line -split "\s+", 2
    $expectedHash = $parts[0].Trim().ToUpperInvariant()
    $relativeName = $parts[1].Trim().TrimStart("*")
    $targetFile = Join-Path $baseDir $relativeName

    if (-not (Test-Path $targetFile)) {
        throw "Missing artifact listed in checksums: $targetFile"
    }

    $actualHash = (Get-FileHash -Path $targetFile -Algorithm SHA256).Hash.ToUpperInvariant()
    if ($actualHash -ne $expectedHash) {
        throw "Checksum mismatch for ${relativeName}: expected $expectedHash, got $actualHash"
    }
}

Write-Output "Verified $($lines.Count) artifacts against $ChecksumsFile"
