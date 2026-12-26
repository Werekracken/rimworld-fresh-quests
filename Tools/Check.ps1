<#
.SYNOPSIS
  Runs every check: formatting, analyzers (warnings fail), the mod build, and the tests.

.DESCRIPTION
  Run this before committing. GitHub CI runs the same checks except the mod build and its style
  analyzers.

.EXAMPLE
  powershell -ExecutionPolicy Bypass -File ./Tools/Check.ps1
  powershell -ExecutionPolicy Bypass -File ./Tools/Check.ps1 -Fix    # apply formatting fixes instead of only reporting them
#>
param([switch] $Fix)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$projects = @(
    'Source/FreshQuests/FreshQuests.csproj',
    'Tests/FreshQuests.Tests/FreshQuests.Tests.csproj'
)

function Invoke-Step([string] $name, [scriptblock] $action) {
    Write-Host "== $name" -ForegroundColor Cyan
    & $action
    if ($LASTEXITCODE -ne 0) { throw "$name failed." }
}

Push-Location $root
$previousCi = $env:CI
try {
    # Treat every warning as an error, the same as on CI.
    $env:CI = 'true'
    foreach ($project in $projects) {
        if ($Fix) {
            Invoke-Step "Format $project" { dotnet format $project }
        }
        else {
            Invoke-Step "Check formatting of $project" { dotnet format $project --verify-no-changes }
        }
    }
    Invoke-Step 'Build the mod' { dotnet build $projects[0] -c Release -nologo }
    Invoke-Step 'Run the unit tests' { dotnet test $projects[1] -c Release -nologo }
    Write-Host 'All checks passed.' -ForegroundColor Green
}
finally {
    $env:CI = $previousCi
    Pop-Location
}
