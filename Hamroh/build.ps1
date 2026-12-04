# Builds with the C# compiler that ships with Windows - nothing to install.
. "$PSScriptRoot\common.ps1"
$out = Join-Path $root 'dist'
New-Item -ItemType Directory -Force $out | Out-Null

& $csc $common /target:winexe /optimize+ "/out:$out\Hamroh.exe" "/win32manifest:$root\app.manifest" "/win32icon:$root\app.ico" "/recurse:$root\src\*.cs"
if ($LASTEXITCODE -ne 0) { throw "Yig'ishda xatolik" }

Copy-Item "$root\app.config" "$out\Hamroh.exe.config" -Force

# The firewall helper runs elevated, so it is built from only the files it needs. It has no
# .config file, which could change how an elevated program loads
$helper = @(
    "$root\helper\Program.cs",
    "$root\src\Core\Network\Block.cs", "$root\src\Core\Network\BlockDirection.cs",
    "$root\src\Core\Network\BlockPolicy.cs", "$root\src\Core\Network\BlockRefusal.cs",
    "$root\src\Core\Network\FirewallCommand.cs", "$root\src\Core\Network\IFirewall.cs",
    "$root\src\Core\Network\IpScope.cs",
    "$root\src\Infrastructure\Network\LocalNetwork.cs", "$root\src\Infrastructure\Network\WindowsFirewall.cs"
)
$helperRefs = @("$fx\System.dll", "$fx\System.Core.dll", "$fx\Microsoft.CSharp.dll") | ForEach-Object { "/reference:$_" }
& $csc /nologo /platform:x64 /utf8output /codepage:65001 /target:winexe /optimize+ $helperRefs "/out:$out\Hamroh.Firewall.exe" "/win32manifest:$root\helper\app.manifest" "/win32icon:$root\app.ico" $helper
if ($LASTEXITCODE -ne 0) { throw "Yordamchi dasturni yig'ishda xatolik" }
# The traffic helper also runs elevated and is built the same way
$traffic = @(
    "$root\helper\traffic\Program.cs",
    "$root\src\Core\Network\ByteCounts.cs", "$root\src\Core\Network\Connection.cs",
    "$root\src\Core\Network\ConnectionDirection.cs", "$root\src\Core\Network\ConnectionState.cs",
    "$root\src\Core\Network\ConnectionView.cs", "$root\src\Core\Network\IpScope.cs",
    "$root\src\Infrastructure\Network\ConnectionReader.cs", "$root\src\Infrastructure\Network\TcpByteMeter.cs"
)
& $csc /nologo /platform:x64 /utf8output /codepage:65001 /target:winexe /optimize+ $helperRefs "/out:$out\Hamroh.Traffic.exe" "/win32manifest:$root\helper\traffic\app.manifest" "/win32icon:$root\app.ico" $traffic
if ($LASTEXITCODE -ne 0) { throw "Yordamchi dasturni yig'ishda xatolik" }
Write-Host "Tayyor: $out\Hamroh.exe"
