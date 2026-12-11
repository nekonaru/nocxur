# Runs the Unity EditMode tests in batchmode and prints the result summary.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
if (-not (Test-Path $unity)) { throw "Unity editor not found at $unity. Install it from Unity Hub first." }
$builds = Join-Path $root 'Builds'
New-Item -ItemType Directory -Force $builds | Out-Null
$log = Join-Path $builds 'unity-test.log'
$results = Join-Path $builds 'test-results.xml'
& $unity -batchmode -nographics -projectPath (Join-Path $root 'unity') `
  -runTests -testPlatform EditMode -testResults $results -logFile $log
if ($LASTEXITCODE -ne 0) { throw "Unity tests failed with exit code $LASTEXITCODE. See $log and $results" }
Write-Host 'Unity EditMode tests passed.'
