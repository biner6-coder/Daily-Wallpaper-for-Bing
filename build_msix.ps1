param(
    [string]$IdentityName = "",
    [string]$Publisher = "",
    [string]$PublisherDisplayName = "",
    [string]$DisplayName = "",
    [string]$Version = ""
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $repoRoot

$configPath = Join-Path $repoRoot "packaging\msix\store_identity.json"
$cfg = Get-Content $configPath -Raw -Encoding UTF8 | ConvertFrom-Json

if ([string]::IsNullOrWhiteSpace($IdentityName))         { $IdentityName = $cfg.IdentityName }
if ([string]::IsNullOrWhiteSpace($Publisher))            { $Publisher = $cfg.Publisher }
if ([string]::IsNullOrWhiteSpace($PublisherDisplayName)) { $PublisherDisplayName = $cfg.PublisherDisplayName }
if ([string]::IsNullOrWhiteSpace($DisplayName))          { $DisplayName = $cfg.DisplayName }
if ([string]::IsNullOrWhiteSpace($Version))              { $Version = $cfg.Version }

Write-Host "=== [1/4] Running Store Compliance & Unit Tests ==="
dotnet run --project "tests\DailyWallpaperForBing.Tests\DailyWallpaperForBing.Tests.csproj" -c Release
if ($LASTEXITCODE -ne 0) { throw "Automated tests failed!" }

# Locate makeappx.exe from Windows 10/11 SDK
$sdkBins = Get-ChildItem -Path "C:\Program Files (x86)\Windows Kits\10\bin" -Filter "makeappx.exe" -Recurse -ErrorAction SilentlyContinue |
    Where-Object { $_.FullName -match "\\x64\\makeappx\.exe$" } |
    Sort-Object FullName -Descending

if (-not $sdkBins -or $sdkBins.Count -eq 0) {
    throw "makeappx.exe not found. Please install Windows 10/11 SDK locally or run the GitHub Actions 'Build Microsoft Store MSIX' workflow."
}
$makeAppx = $sdkBins[0].FullName
Write-Host "Using MakeAppx: $makeAppx"

$stagingRoot = Join-Path $repoRoot ".msix_staging"
$bundleDir   = Join-Path $stagingRoot "bundle_input"
$distDir     = Join-Path $repoRoot "dist"

if (Test-Path $stagingRoot) { Remove-Item -Recurse -Force $stagingRoot }
New-Item -ItemType Directory -Force -Path $bundleDir | Out-Null
New-Item -ItemType Directory -Force -Path $distDir | Out-Null

$manifestTemplate = Get-Content (Join-Path $repoRoot "packaging\msix\AppxManifest.template.xml") -Raw -Encoding UTF8
$visualAssetsSrc  = Join-Path $repoRoot "packaging\msix\Assets"

function Escape-Xml([string]$s) {
    return [System.Security.SecurityElement]::Escape($s)
}

$archMatrix = @(
    @{ Rid = "win-x64";   AppxArch = "x64"   },
    @{ Rid = "win-arm64"; AppxArch = "arm64" }
)

foreach ($entry in $archMatrix) {
    $rid = $entry.Rid
    $arch = $entry.AppxArch
    $stageDir = Join-Path $stagingRoot "pkg_$arch"

    Write-Host "=== [2/4] Publishing self-contained $rid binaries ==="
    dotnet publish "src\DailyWallpaperForBing\DailyWallpaperForBing.csproj" `
        -c Release `
        -r $rid `
        --self-contained true `
        -p:PublishSingleFile=false `
        -p:DebugType=none `
        -p:DebugSymbols=false `
        -o $stageDir
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed for $rid" }

    # Copy MSIX Visual Assets
    $stageAssets = Join-Path $stageDir "Assets"
    New-Item -ItemType Directory -Force -Path $stageAssets | Out-Null
    Copy-Item -Path (Join-Path $visualAssetsSrc "*.png") -Destination $stageAssets -Force

    # Render AppxManifest.xml
    $manifestXml = $manifestTemplate `
        -replace "__IDENTITY_NAME__",          (Escape-Xml $IdentityName) `
        -replace "__PUBLISHER__",              (Escape-Xml $Publisher) `
        -replace "__PUBLISHER_DISPLAY_NAME__", (Escape-Xml $PublisherDisplayName) `
        -replace "__DISPLAY_NAME__",           (Escape-Xml $DisplayName) `
        -replace "__VERSION__",                (Escape-Xml $Version) `
        -replace "__ARCH__",                   $arch

    $utf8NoBom = New-Object System.Text.UTF8Encoding($false)
    [System.IO.File]::WriteAllText((Join-Path $stageDir "AppxManifest.xml"), $manifestXml, $utf8NoBom)

    $outMsix = Join-Path $distDir "DailyWallpaperForBing_${Version}_${arch}.msix"
    if (Test-Path $outMsix) { Remove-Item -Force $outMsix }

    Write-Host "=== [3/4] Packaging $outMsix ==="
    & $makeAppx pack /d $stageDir /p $outMsix /o /nv
    if ($LASTEXITCODE -ne 0) { throw "makeappx pack failed for $arch" }

    Copy-Item -Path $outMsix -Destination (Join-Path $bundleDir "DailyWallpaperForBing_${Version}_${arch}.msix") -Force
}

$outBundle = Join-Path $distDir "DailyWallpaperForBing_${Version}_x64_arm64.msixbundle"
if (Test-Path $outBundle) { Remove-Item -Force $outBundle }

Write-Host "=== [4/4] Creating unified x64 + arm64 Store bundle: $outBundle ==="
& $makeAppx bundle /d $bundleDir /p $outBundle /bv $Version /o
if ($LASTEXITCODE -ne 0) { throw "makeappx bundle failed" }

Remove-Item -Recurse -Force $stagingRoot
Get-ChildItem $distDir -Filter "*.msix*" | Select-Object Name, @{Name="SizeMB";Expression={[Math]::Round($_.Length / 1MB, 2)}}
