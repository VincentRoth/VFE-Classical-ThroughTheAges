<#
.SYNOPSIS
    Generates About\Preview.png (630x330) of Through the Ages: space and planet, the VFE Classical senator,
    the mod name, a subtitle and an ascending ladder of eras. Reads the VFE Classical hero art from the workshop (read-only).
    ASCII only on purpose (Windows PowerShell 5.1).
#>
[CmdletBinding()]
param(
    [string]$Hero = 'C:\Program Files (x86)\Steam\steamapps\workshop\content\294100\2787850474\Textures\UI\HeroArt\NeronNeolithic.png',
    [string]$Out  = ''
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
if (-not $Out) { $Out = Join-Path $root 'About\Preview.png' }
$Title = 'Through the Ages'
$Sub   = 'Republics that follow your era'

Add-Type -AssemblyName System.Drawing
$W = 630; $H = 330
$gold = [System.Drawing.Color]::FromArgb(235, 204, 160, 70)
function New-Color($a, $r, $g, $b) { [System.Drawing.Color]::FromArgb($a, $r, $g, $b) }

$bmp = New-Object System.Drawing.Bitmap $W, $H
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = 'AntiAlias'; $g.InterpolationMode = 'HighQualityBicubic'; $g.TextRenderingHint = 'AntiAlias'

# Space, stars, planet limb.
$bg = New-Object System.Drawing.Drawing2D.LinearGradientBrush ((New-Object System.Drawing.Rectangle 0, 0, $W, $H)), (New-Color 255 5 7 18), (New-Color 255 26 18 36), 90
$g.FillRectangle($bg, 0, 0, $W, $H); $bg.Dispose()
$rng = New-Object System.Random 20261202
for ($i = 0; $i -lt 90; $i++) {
    $b = New-Object System.Drawing.SolidBrush (New-Color $rng.Next(70, 220) 255 255 245)
    $g.FillEllipse($b, $rng.Next(0, $W), $rng.Next(0, 230), $rng.Next(1, 3), $rng.Next(1, 3)); $b.Dispose()
}
$planet = New-Object System.Drawing.Drawing2D.GraphicsPath
$planet.AddEllipse(-160, 215, 950, 700)
$pgb = New-Object System.Drawing.Drawing2D.PathGradientBrush $planet
$pgb.CenterColor = New-Color 255 38 26 40; $pgb.SurroundColors = @((New-Color 255 16 12 26))
$pgb.FocusScales = New-Object System.Drawing.PointF 0.86, 0.86
$g.FillPath($pgb, $planet); $pgb.Dispose()
foreach ($rp in @(@(150, 2.5), @(55, 8))) {
    $pen = New-Object System.Drawing.Pen (New-Color $rp[0] 215 130 70), $rp[1]; $g.DrawPath($pen, $planet); $pen.Dispose()
}
$planet.Dispose()

# Senator on the right, left side darkened for the text.
$imgH = [System.Drawing.Image]::FromFile($Hero)
try { $g.DrawImage($imgH, (New-Object System.Drawing.Rectangle 300, (-10), ([int]($imgH.Width * 0.64)), ([int]($imgH.Height * 0.64)))) }
finally { $imgH.Dispose() }
$shade = New-Object System.Drawing.Drawing2D.LinearGradientBrush ((New-Object System.Drawing.Rectangle 0, 0, 400, $H)), (New-Color 235 4 6 14), (New-Color 0 4 6 14), 0
$g.FillRectangle($shade, 0, 0, 400, $H); $shade.Dispose()

# Text.
$fontName = 'Arial Rounded MT Bold'
if (-not ((New-Object System.Drawing.Text.InstalledFontCollection).Families | Where-Object { $_.Name -eq $fontName })) { $fontName = 'Arial' }
$family = New-Object System.Drawing.FontFamily $fontName
$bold = [int][System.Drawing.FontStyle]::Bold
function Draw-Text($text, $size, $x, $y, $width, $color, $outlinePx) {
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddString($text, $family, $bold, [single]$size, (New-Object System.Drawing.RectangleF $x, $y, $width, 200), (New-Object System.Drawing.StringFormat))
    if ($outlinePx -gt 0) {
        $pen = New-Object System.Drawing.Pen (New-Color 220 0 0 0), ([single]$outlinePx); $pen.LineJoin = 'Round'
        $g.DrawPath($pen, $path); $pen.Dispose()
    }
    $br = New-Object System.Drawing.SolidBrush $color; $g.FillPath($br, $path); $br.Dispose(); $path.Dispose()
}
$x0 = 34
$rule = New-Object System.Drawing.Pen $gold, 2
$g.DrawLine($rule, $x0, 40, $x0 + 26, 40)
Draw-Text 'VFE CLASSICAL' 13 ($x0 + 34) 30 260 $gold 0
$size = 40   # largest size that fits on two lines in 320 px
while ($size -gt 24) {
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddString($Title, $family, $bold, [single]$size, (New-Object System.Drawing.RectangleF 0, 0, 320, 400), (New-Object System.Drawing.StringFormat))
    $b = $path.GetBounds(); $path.Dispose()
    if ($b.Height -le ($size * 2.7) -and $b.Width -le 330) { break }
    $size -= 2
}
Draw-Text $Title $size $x0 58 330 ([System.Drawing.Color]::White) ($size / 6)
$titleBottom = 58 + $size * 2.6
$g.DrawLine($rule, $x0, [int]($titleBottom + 6), $x0 + 70, [int]($titleBottom + 6)); $rule.Dispose()
Draw-Text $Sub 15 $x0 ($titleBottom + 14) 330 (New-Color 235 220 216 205) 2

# Motif: four ascending steps, the era ladder.
$my = 262
for ($i = 0; $i -lt 4; $i++) {
    $sx = $x0 + $i * 40; $sh = 14 + $i * 11; $sy = $my + 44 - $sh
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $p.AddRectangle((New-Object System.Drawing.RectangleF $sx, $sy, 34, $sh))
    $br = New-Object System.Drawing.SolidBrush (New-Color 255 (60 + $i * 38) (80 + $i * 30) (110 + $i * 22)); $g.FillPath($br, $p); $br.Dispose()
    $pen = New-Object System.Drawing.Pen (New-Color (120 + $i * 45) 204 160 70), 1.5; $g.DrawPath($pen, $p); $pen.Dispose(); $p.Dispose()
}
$arrow = New-Object System.Drawing.Pen (New-Color 235 204 160 70), 2.5
$arrow.EndCap = 'ArrowAnchor'
$g.DrawLine($arrow, $x0 + 2, $my + 2, $x0 + 158, $my - 14); $arrow.Dispose()
$g.Dispose()
$dir = Split-Path $Out -Parent
if (-not (Test-Path $dir)) { New-Item -ItemType Directory $dir | Out-Null }
$bmp.Save($Out, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "Written: $Out"
