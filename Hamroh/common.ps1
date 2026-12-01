# Compiler settings shared by build.ps1 and test.ps1.
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$fx = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$winmd = "$env:WINDIR\System32\WinMetadata"
$csc = "$fx\csc.exe"

$refs = @(
    "$fx\WPF\PresentationFramework.dll", "$fx\WPF\PresentationCore.dll", "$fx\WPF\WindowsBase.dll",
    "$fx\System.Xaml.dll", "$fx\System.dll", "$fx\System.Core.dll", "$fx\System.Drawing.dll",
    "$fx\WPF\UIAutomationClient.dll", "$fx\WPF\UIAutomationTypes.dll",
    "$fx\Microsoft.CSharp.dll", "$fx\System.Management.dll", "$fx\System.Windows.Forms.dll","$fx\System.Runtime.dll", "$fx\System.Runtime.WindowsRuntime.dll",
    "$fx\System.Runtime.InteropServices.WindowsRuntime.dll",
    "$winmd\Windows.Foundation.winmd", "$winmd\Windows.Data.winmd", "$winmd\Windows.UI.winmd"
) | ForEach-Object { "/reference:$_" }

# Every XAML file under src is embedded in the executable under its file name
$xaml = Get-ChildItem "$root\src" -Recurse -Filter *.xaml |
    ForEach-Object { "/resource:$($_.FullName),$($_.Name)" }

$common = @('/nologo', '/platform:x64', '/utf8output', '/codepage:65001') + $xaml + $refs
