<#
.SYNOPSIS
    Builds the pure .NET Hotelium libraries (netstandard2.1) and syncs DLLs/PDBs/XML
    plus config/balance.json into Unity/Assets/.
.DESCRIPTION
    Excludes Unity-provided assemblies (e.g., Newtonsoft.Json from com.unity.nuget.newtonsoft-json)
    to prevent duplicate-type compilation errors in Unity.
#>
[CmdletBinding()]
param(
    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",
    [string]$DotnetPath = "C:\Program Files\dotnet\dotnet.exe",
    [switch]$NoRestore,
    [switch]$SkipBuild,
    [switch]$DryRun
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

$RepoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$PluginsTarget = Join-Path $RepoRoot "Unity\Assets\Plugins\Hotelium"
$ConfigSource = Join-Path $RepoRoot "config\balance.json"
$ConfigTargetDir = Join-Path $RepoRoot "Unity\Assets\StreamingAssets\Config"

$SrcProjects = @(
    "Hotelium.Domain",
    "Hotelium.Simulation",
    "Hotelium.Application",
    "Hotelium.Infrastructure.Apaleo",
    "Hotelium.Infrastructure.Persistence"
)

# Assemblies supplied by Unity / com.unity.nuget.newtonsoft-json that must never be copied.
$ExcludedAssemblies = @(
    "Newtonsoft.Json.dll",
    "Newtonsoft.Json.pdb",
    "Newtonsoft.Json.xml"
)

if (-not (Test-Path $DotnetPath)) {
    $resolved = Get-Command "dotnet" -ErrorAction SilentlyContinue
    if ($null -eq $resolved) {
        throw "Could not find dotnet SDK at '$DotnetPath' or on PATH."
    }
    $DotnetPath = $resolved.Source
}

if (-not $SkipBuild) {
    foreach ($proj in $SrcProjects) {
        $csprojPath = Join-Path $RepoRoot "src\$proj\$proj.csproj"
        $buildArgs = @("build", $csprojPath, "-c", $Configuration)
        if ($NoRestore) {
            $buildArgs += "--no-restore"
        }

        if ($DryRun) {
            Write-Host "[DryRun] $DotnetPath $($buildArgs -join ' ')"
        }
        else {
            Write-Host "Building $proj ($Configuration)..."
            & $DotnetPath @buildArgs
            if ($LASTEXITCODE -ne 0) {
                throw "Build failed for $proj with exit code $LASTEXITCODE."
            }
        }
    }
}

if (-not $DryRun) {
    New-Item -ItemType Directory -Force -Path $PluginsTarget | Out-Null
}
else {
    Write-Host "[DryRun] Ensure directory: $PluginsTarget"
}

foreach ($proj in $SrcProjects) {
    $outDir = Join-Path $RepoRoot "src\$proj\bin\$Configuration\netstandard2.1"
    foreach ($ext in @(".dll", ".pdb", ".xml")) {
        $fileName = "$proj$ext"
        if ($ExcludedAssemblies -contains $fileName) {
            continue
        }

        $sourceFile = Join-Path $outDir $fileName
        $destFile = Join-Path $PluginsTarget $fileName

        if ($DryRun) {
            Write-Host "[DryRun] Copy $sourceFile -> $destFile"
        }
        elseif (Test-Path $sourceFile) {
            Copy-Item -Path $sourceFile -Destination $destFile -Force
            Write-Host "Synced $fileName"
        }
        elseif ($ext -eq ".dll") {
            throw "Expected assembly not found: $sourceFile"
        }
    }
}

# Sync external balance config if present.
if (Test-Path $ConfigSource) {
    $configDest = Join-Path $ConfigTargetDir "balance.json"
    if ($DryRun) {
        Write-Host "[DryRun] Ensure directory: $ConfigTargetDir"
        Write-Host "[DryRun] Copy $ConfigSource -> $configDest"
    }
    else {
        New-Item -ItemType Directory -Force -Path $ConfigTargetDir | Out-Null
        Copy-Item -Path $ConfigSource -Destination $configDest -Force
        Write-Host "Synced config/balance.json -> Unity/Assets/StreamingAssets/Config/balance.json"
    }
}
else {
    Write-Host "Skipping config/balance.json (not present yet; authored in WP-05)."
}

Write-Host "Unity library sync complete."
