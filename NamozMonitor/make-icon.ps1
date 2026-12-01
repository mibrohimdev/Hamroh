# Generates app.ico from src\UI\Branding\AppIcon.cs. Run only when the icon changes.
$ErrorActionPreference = 'Stop'
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition (
    (Get-Content "$PSScriptRoot\src\UI\Branding\AppIcon.cs" -Raw -Encoding UTF8) -replace 'static class AppIcon', 'public static class AppIcon' `
        -replace 'internal static Bitmap Draw', 'public static Bitmap Draw')

$sizes = 16, 20, 24, 32, 40, 48, 64, 128, 256
$images = foreach ($size in $sizes) {
    $bmp = [NamozMonitor.UI.Branding.AppIcon]::Draw($size)
    $png = New-Object IO.MemoryStream
    $bmp.Save($png, [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
    , $png.ToArray()
}

# ICO: header, a 16-byte entry per size, then the PNG data
$ico = New-Object IO.MemoryStream
$w = New-Object IO.BinaryWriter $ico
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $side = [byte]($sizes[$i] % 256)  # a size of 256 is written as 0
    $w.Write($side); $w.Write($side); $w.Write([byte]0); $w.Write([byte]0)
    $w.Write([uint16]1); $w.Write([uint16]32)
    $w.Write([uint32]$images[$i].Length); $w.Write([uint32]$offset)
    $offset += $images[$i].Length
}
foreach ($image in $images) { $w.Write([byte[]]$image) }
$w.Flush()
[IO.File]::WriteAllBytes("$PSScriptRoot\app.ico", $ico.ToArray())
Write-Host "Tayyor: $PSScriptRoot\app.ico"
