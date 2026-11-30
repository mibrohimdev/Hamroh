# Windows ichidagi C# kompilyatori bilan yig'adi - hech narsa o'rnatish shart emas.
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$fx = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$winmd = "$env:WINDIR\System32\WinMetadata"
$out = Join-Path $root 'dist'
New-Item -ItemType Directory -Force $out | Out-Null

$refs = @(
    "$fx\WPF\PresentationFramework.dll", "$fx\WPF\PresentationCore.dll", "$fx\WPF\WindowsBase.dll",
    "$fx\System.Xaml.dll", "$fx\System.dll", "$fx\System.Core.dll", "$fx\System.Drawing.dll",
    "$fx\System.Windows.Forms.dll", "$fx\System.Runtime.dll", "$fx\System.Runtime.WindowsRuntime.dll",
    "$winmd\Windows.Foundation.winmd", "$winmd\Windows.Data.winmd", "$winmd\Windows.UI.winmd"
) | ForEach-Object { "/reference:$_" }

& "$fx\csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /utf8output /codepage:65001 `
    "/out:$out\NamozMonitor.exe" "/win32manifest:$root\app.manifest" `
    "/resource:$root\src\MainWindow.xaml,MainWindow.xaml" $refs "$root\src\*.cs"
if ($LASTEXITCODE -ne 0) { throw "Yig'ishda xatolik" }

Copy-Item "$root\app.config" "$out\NamozMonitor.exe.config" -Force
Write-Host "Tayyor: $out\NamozMonitor.exe"
