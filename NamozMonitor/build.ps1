# Builds with the C# compiler that ships with Windows - nothing to install.
. "$PSScriptRoot\common.ps1"
$out = Join-Path $root 'dist'
New-Item -ItemType Directory -Force $out | Out-Null

& $csc $common /target:winexe /optimize+ "/out:$out\NamozMonitor.exe" "/win32manifest:$root\app.manifest" "/win32icon:$root\app.ico" "/recurse:$root\src\*.cs"
if ($LASTEXITCODE -ne 0) { throw "Yig'ishda xatolik" }

Copy-Item "$root\app.config" "$out\NamozMonitor.exe.config" -Force
Write-Host "Tayyor: $out\NamozMonitor.exe"
