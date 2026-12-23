# Builds the NocxurWeb APK: the exact web build hosted in a WebView.
# Manual aapt2 + javac + d8 + zipalign + apksigner pipeline, no Gradle.
#
# Requires:
#   ANDROID_SDK_ROOT  Android SDK with build-tools and a platform android.jar
#   JAVA_HOME         JDK 17
# Optional:
#   NOCXUR_KEYSTORE   keystore for signing (a debug keystore is generated in TEMP otherwise)
#
# Output: Builds/NocxurWeb.apk

$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
if (-not $env:ANDROID_SDK_ROOT) { throw 'ANDROID_SDK_ROOT is not set' }
if (-not $env:JAVA_HOME) { throw 'JAVA_HOME is not set' }
$sdk = $env:ANDROID_SDK_ROOT
$jdk = $env:JAVA_HOME
$bt = Get-ChildItem (Join-Path $sdk 'build-tools') -Directory | Sort-Object { [version]$_.Name } | Select-Object -Last 1
$platform = Get-ChildItem (Join-Path $sdk 'platforms') -Directory | Sort-Object Name | Select-Object -Last 1
$jar = Join-Path $platform.FullName 'android.jar'
if (-not (Test-Path $jar)) { throw 'android.jar not found under ' + $platform.FullName }
$btPath = $bt.FullName
$out = Join-Path $root 'Builds\web'
Remove-Item $out -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Path $out | Out-Null

# Stage the exact web build.
$www = Join-Path $out 'assets\www'
New-Item -ItemType Directory -Path $www -Force | Out-Null
Copy-Item (Join-Path $root 'index.html') $www
Copy-Item (Join-Path $root 'style.css') $www
Copy-Item (Join-Path $root 'src') (Join-Path $www 'src') -Recurse
Copy-Item (Join-Path $root 'assets') (Join-Path $www 'assets') -Recurse

# Version from the web tag so the APK matches the site.
$version = ([regex]::Match((Get-Content (Join-Path $root 'index.html') -Raw), 'v(\d+\.\d+\.\d+)').Groups[1].Value)
$manifest = Get-Content (Join-Path $root 'android-web\AndroidManifest.xml') -Raw
$manifest = $manifest -replace 'android:versionName="[^"]+"', "android:versionName=`"$version`""
[System.IO.File]::WriteAllText((Join-Path $out 'AndroidManifest.xml'), $manifest, (New-Object System.Text.UTF8Encoding($false)))
Write-Output "version: $version"

# Resources and assets.
& (Join-Path $btPath 'aapt2.exe') compile --dir (Join-Path $root 'android-web\res') -o (Join-Path $out 'res.zip')
& (Join-Path $btPath 'aapt2.exe') link -o (Join-Path $out 'base.apk') -I $jar --manifest (Join-Path $out 'AndroidManifest.xml') -A (Join-Path $out 'assets') --java (Join-Path $out 'gen') (Join-Path $out 'res.zip')
if ($LASTEXITCODE -ne 0) { throw 'aapt2 link failed' }

# Java to dex.
& (Join-Path $jdk 'bin\javac.exe') -source 8 -target 8 -bootclasspath $jar -d (Join-Path $out 'classes') (Join-Path $root 'android-web\src\com\nekonaru\nocxurweb\MainActivity.java') (Join-Path $out 'gen\com\nekonaru\nocxurweb\R.java')
if ($LASTEXITCODE -ne 0) { throw 'javac failed' }
$classes = Get-ChildItem (Join-Path $out 'classes') -Recurse -Filter *.class | ForEach-Object { $_.FullName }
New-Item -ItemType Directory -Path (Join-Path $out 'dex') -Force | Out-Null
& (Join-Path $btPath 'd8.bat') --lib $jar --min-api 25 --output (Join-Path $out 'dex') $classes
if ($LASTEXITCODE -ne 0) { throw 'd8 failed' }

# Add the dex to the resource APK.
Copy-Item (Join-Path $out 'base.apk') (Join-Path $out 'unaligned.apk')
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = [System.IO.Compression.ZipFile]::Open((Join-Path $out 'unaligned.apk'), 'Update')
[System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $out 'dex\classes.dex'), 'classes.dex') | Out-Null
$zip.Dispose()

# Align and sign.
& (Join-Path $btPath 'zipalign.exe') -f 4 (Join-Path $out 'unaligned.apk') (Join-Path $out 'aligned.apk')
if ($LASTEXITCODE -ne 0) { throw 'zipalign failed' }
$ks = $env:NOCXUR_KEYSTORE
if (-not $ks) { $ks = Join-Path $env:TEMP 'nocxur-debug.keystore' }
if (-not (Test-Path $ks)) {
  & (Join-Path $jdk 'bin\keytool.exe') -genkeypair -keystore $ks -alias androiddebugkey -storepass android -keypass android -dname "CN=Android Debug,O=Android,C=US" -keyalg RSA -keysize 2048 -validity 10000
  if ($LASTEXITCODE -ne 0) { throw 'keytool failed' }
}
$apk = Join-Path $root 'Builds\NocxurWeb.apk'
& (Join-Path $btPath 'apksigner.bat') sign --ks $ks --ks-pass pass:android --key-pass pass:android --out $apk (Join-Path $out 'aligned.apk')
if ($LASTEXITCODE -ne 0) { throw 'apksigner sign failed' }
& (Join-Path $btPath 'apksigner.bat') verify $apk
& (Join-Path $btPath 'aapt.exe') dump badging $apk | Select-Object -First 1
Get-Item $apk | Select-Object Length, LastWriteTime
(Get-FileHash $apk -Algorithm SHA256).Hash
