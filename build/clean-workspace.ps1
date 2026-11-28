$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $PSScriptRoot

$targets = @("bin", "obj", "dist", "TestResults")

Get-ChildItem -Path $repoRoot -Directory -Recurse -Force |
    Where-Object { $targets -contains $_.Name -and $_.FullName -notlike "*\.git\*" } |
    ForEach-Object {
        Remove-Item -Recurse -Force $_.FullName
        Write-Output "Removed $($_.FullName)"
    }
