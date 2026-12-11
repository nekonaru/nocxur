# Builds the Android APK in batchmode. Set NOCXUR_DEV_BUILD=1 for a development build.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
if (-not (Test-Path $unity)) { throw "Unity editor not found at $unity. Install it from Unity Hub first." }
$builds = Join-Path $root 'Builds'
New-Item -ItemType Directory -Force $builds | Out-Null
$log = Join-Path $builds 'unity-build.log'
& $unity -batchmode -nographics -projectPath (Join-Path $root 'unity') `
  -executeMethod Nocxur.EditorTools.BuildTool.BuildAndroid -logFile $log
if ($LASTEXITCODE -ne 0) { throw "Unity Android build failed with exit code $LASTEXITCODE. See $log" }
Write-Host "APK ready at $(Join-Path $builds 'Nocxur.apk')"
