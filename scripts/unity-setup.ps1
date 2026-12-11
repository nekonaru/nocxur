# Runs the Unity project setup (data assets, scenes, pipeline, player settings)
# in batchmode. Requires Unity 6000.3.30f1 from Unity Hub.
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$unity = 'C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe'
if (-not (Test-Path $unity)) { throw "Unity editor not found at $unity. Install it from Unity Hub first." }
$log = Join-Path $root 'analysis\unity-setup.log'
New-Item -ItemType Directory -Force (Split-Path $log -Parent) | Out-Null
& $unity -batchmode -nographics -projectPath (Join-Path $root 'unity') `
  -executeMethod Nocxur.EditorTools.ProjectSetup.RunFromCommandLine -logFile $log
if ($LASTEXITCODE -ne 0) { throw "Unity setup failed with exit code $LASTEXITCODE. See $log" }
Write-Host 'Unity setup complete.'
