# Testlarni yig'ib ishga tushiradi. Xato bo'lsa 0 dan boshqa kod qaytaradi.
. "$PSScriptRoot\common.ps1"
$out = Join-Path $root 'tests\bin'
New-Item -ItemType Directory -Force $out | Out-Null

& $csc $common /target:exe /main:NamozMonitor.Tests.TestRunner "/out:$out\Tests.exe" "$root\src\*.cs" "$root\tests\*.cs"
if ($LASTEXITCODE -ne 0) { throw "Testlarni yig'ishda xatolik" }

Copy-Item "$root\app.config" "$out\Tests.exe.config" -Force
& "$out\Tests.exe"
exit $LASTEXITCODE
