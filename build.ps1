$ErrorActionPreference = "Stop"

$modName = "WormBorder"

$projectDir = Split-Path -Parent $MyInvocation.MyCommand.Path

# Detect game root: if inside mods_src/<mod>/, go up 2 levels; otherwise use STS2_GAME_DIR env var
$gameDir = $env:STS2_GAME_DIR
if (-not $gameDir) {
  $candidate = (Resolve-Path (Join-Path $projectDir "..\..\") -ErrorAction SilentlyContinue).Path
  if ($candidate -and (Test-Path (Join-Path $candidate "data_sts2_windows_x86_64"))) {
    $gameDir = $candidate
  }
}
if (-not $gameDir) {
  throw "Cannot find STS2 game directory. Set STS2_GAME_DIR or place this project under <STS2>/mods_src/"
}

# If mod_build_common.ps1 is available, use full pipeline; otherwise do minimal build
$commonScript = Join-Path $gameDir "_tools\mod_build_common.ps1"
if (Test-Path $commonScript) {
  . $commonScript

  $project = Join-Path $projectDir "$modName.csproj"
  $outputDir = Join-Path $gameDir "mods\$modName"
  $buildDir = Join-Path $projectDir "bin\Release\net9.0"
  $pckRoot = Join-Path $outputDir "_pck_src"
  $assetSourceDir = Join-Path $projectDir "assets"
  $pckPath = Join-Path $outputDir "$modName.pck"

  Ensure-Dir $outputDir
  Ensure-Dir $pckRoot

  Write-Host "Building $modName..."
  dotnet build $project -c Release "-p:STS2GameDir=$gameDir"
  if ($LASTEXITCODE -ne 0) { throw "dotnet build failed with exit code $LASTEXITCODE" }

  Copy-Item (Join-Path $buildDir "*") $outputDir -Recurse -Force

  if (Test-Path $assetSourceDir) {
    Copy-Item (Join-Path $assetSourceDir "*") $pckRoot -Recurse -Force -ErrorAction SilentlyContinue
  }
  Copy-Item (Join-Path $projectDir "mod_manifest.json") (Join-Path $outputDir "$modName.json") -Force
  Copy-Item (Join-Path $projectDir "mod_manifest.json") (Join-Path $pckRoot "mod_manifest.json") -Force

  Import-GodotTextures -PckRoot $pckRoot -ModName $modName -RepoRoot $gameDir
  Build-ModPck -PckRoot $pckRoot -PckPath $pckPath -RepoRoot $gameDir
  Package-ModZips -OutputDir $outputDir -ModName $modName -PckPath $pckPath -RepoRoot $gameDir -ProjectDir $projectDir
} else {
  # Minimal standalone build — just compile the DLL
  Write-Host "Building $modName (standalone)..."
  $project = Join-Path $projectDir "$modName.csproj"
  $outputDir = Join-Path $gameDir "mods\$modName"

  dotnet build $project -c Release "-p:STS2GameDir=$gameDir"
  if ($LASTEXITCODE -ne 0) { throw "dotnet build failed with exit code $LASTEXITCODE" }

  if (-not (Test-Path $outputDir)) { New-Item $outputDir -ItemType Directory | Out-Null }
  Copy-Item (Join-Path $projectDir "bin\Release\net9.0\$modName.dll") $outputDir -Force
  Copy-Item (Join-Path $projectDir "mod_manifest.json") (Join-Path $outputDir "$modName.json") -Force

  Write-Host "`nBuild complete (standalone):"
  Write-Host "  DLL: $outputDir\$modName.dll"
  Write-Host "  Note: No PCK generated. Place asset PCK manually if needed."
}
