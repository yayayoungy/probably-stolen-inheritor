# Generates the mod's pixel-art perk icon and preview image.
# Usage: powershell -NoProfile -ExecutionPolicy Bypass -File make_art.ps1
# NOTE: Keep this file saved as UTF-8 with BOM (Windows PowerShell 5.1 needs the BOM for the Chinese text below).
Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'

$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$pkg  = Join-Path (Split-Path -Parent $here) 'package'
$texDir = Join-Path $pkg 'Textures\Items'
New-Item -ItemType Directory -Force -Path $texDir | Out-Null

# ---- 32x32 white pixel art (the game tints perk icons by type) -------------------------------
$N = 32
$g = New-Object 'bool[,]' $N, $N
function SetRect($x, $y, $w, $h, $value) {
    for ($iy = $y; $iy -lt $y + $h; $iy++) {
        for ($ix = $x; $ix -lt $x + $w; $ix++) {
            if ($ix -ge 0 -and $ix -lt $N -and $iy -ge 0 -and $iy -lt $N) { $g[$ix, $iy] = $value }
        }
    }
}

# Strap (with two buckle slots)
SetRect 2 8 28 3 $true
SetRect 7 8 2 3 $false
SetRect 23 8 2 3 $false
# Pouch body with rounded corners
SetRect 6 11 20 15 $true
SetRect 6 11 1 1 $false; SetRect 25 11 1 1 $false; SetRect 6 25 1 1 $false; SetRect 25 25 1 1 $false
SetRect 7 11 1 1 $false; SetRect 24 11 1 1 $false; SetRect 7 25 1 1 $false; SetRect 24 25 1 1 $false
# Zipper slit, pull tab and its hole
SetRect 8 16 16 1 $false
SetRect 20 16 2 4 $true
SetRect 21 17 1 1 $false
# Lower pocket seam
SetRect 9 22 14 1 $false
SetRect 9 22 1 1 $false; SetRect 22 22 1 1 $false

$icon = New-Object System.Drawing.Bitmap $N, $N, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
for ($y = 0; $y -lt $N; $y++) {
    for ($x = 0; $x -lt $N; $x++) {
        if ($g[$x, $y]) {
            $icon.SetPixel($x, $y, [System.Drawing.Color]::FromArgb(255, 255, 255, 255))
        } else {
            $icon.SetPixel($x, $y, [System.Drawing.Color]::FromArgb(0, 255, 255, 255))
        }
    }
}
$iconPath = Join-Path $texDir 'pouch_perk_icon.png'
$icon.Save($iconPath, [System.Drawing.Imaging.ImageFormat]::Png)

# ---- 512x512 preview -------------------------------------------------------------------------
$W = 512; $H = 512
$bmp = New-Object System.Drawing.Bitmap $W, $H
$gr  = [System.Drawing.Graphics]::FromImage($bmp)
$gr.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::None
$gr.TextRenderingHint = [System.Drawing.Text.TextRenderingHint]::AntiAliasGridFit
$rect = New-Object System.Drawing.Rectangle 0, 0, $W, $H
$bg = New-Object System.Drawing.Drawing2D.LinearGradientBrush $rect, ([System.Drawing.Color]::FromArgb(255, 9, 14, 34)), ([System.Drawing.Color]::FromArgb(255, 38, 22, 74)), 55.0
$gr.FillRectangle($bg, $rect)

# stars
$rng = New-Object System.Random 20261227
for ($i = 0; $i -lt 170; $i++) {
    $sx = $rng.Next(0, $W); $sy = $rng.Next(0, $H)
    $r  = $rng.Next(1, 4)
    $a  = $rng.Next(50, 200)
    $col = if ($rng.Next(0, 5) -eq 0) { [System.Drawing.Color]::FromArgb($a, 160, 210, 255) } else { [System.Drawing.Color]::FromArgb($a, 255, 255, 255) }
    $b = New-Object System.Drawing.SolidBrush $col
    $gr.FillRectangle($b, $sx, $sy, $r, $r)
    $b.Dispose()
}

# glow behind the pouch
$glowPath = New-Object System.Drawing.Drawing2D.GraphicsPath
$glowPath.AddEllipse(86, 36, 340, 320)
$pgb = New-Object System.Drawing.Drawing2D.PathGradientBrush $glowPath
$pgb.CenterColor = [System.Drawing.Color]::FromArgb(105, 96, 200, 255)
$pgb.SurroundColors = @([System.Drawing.Color]::FromArgb(0, 96, 200, 255))
$gr.FillEllipse($pgb, 86, 36, 340, 320)

# big pixel pouch (11x scale = 352px wide)
$scale = 11
$ox = 80; $oy = 30
$bodyBrush  = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 246, 238, 212))
$shadeBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 214, 194, 154))
$tabBrush   = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 255, 196, 92))
for ($y = 0; $y -lt $N; $y++) {
    for ($x = 0; $x -lt $N; $x++) {
        if (-not $g[$x, $y]) { continue }
        $brush = $bodyBrush
        if ($y -ge 22) { $brush = $shadeBrush }
        if ($y -ge 16 -and $y -le 19 -and $x -ge 20 -and $x -le 21) { $brush = $tabBrush }
        $gr.FillRectangle($brush, $ox + $x * $scale, $oy + $y * $scale, $scale, $scale)
    }
}

# frame
$framePen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromArgb(120, 120, 200, 255)), 2
$gr.DrawRectangle($framePen, 8, 8, $W - 17, $H - 17)

# texts
$fmt = New-Object System.Drawing.StringFormat
$fmt.Alignment = [System.Drawing.StringAlignment]::Center
$titleFont = New-Object System.Drawing.Font 'Microsoft YaHei', 42, ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
$subFont   = New-Object System.Drawing.Font 'Segoe UI', 15, ([System.Drawing.FontStyle]::Regular), ([System.Drawing.GraphicsUnit]::Pixel)
$tagFont   = New-Object System.Drawing.Font 'Microsoft YaHei', 19, ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
$white  = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 245, 248, 255))
$cyan   = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 140, 225, 255))
$gold   = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(255, 255, 214, 120))
$shadow = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(180, 5, 8, 20))

$titleEnFont = New-Object System.Drawing.Font 'Segoe UI', 30, ([System.Drawing.FontStyle]::Bold), ([System.Drawing.GraphicsUnit]::Pixel)
$gr.DrawString('继承者', $titleFont, $shadow, (New-Object System.Drawing.RectangleF 2, 362, $W, 58), $fmt)
$gr.DrawString('继承者', $titleFont, $white,  (New-Object System.Drawing.RectangleF 0, 360, $W, 58), $fmt)
$gr.DrawString('Inheritor', $titleEnFont, $shadow, (New-Object System.Drawing.RectangleF 2, 409, $W, 40), $fmt)
$gr.DrawString('Inheritor', $titleEnFont, $white,  (New-Object System.Drawing.RectangleF 0, 407, $W, 40), $fmt)
$gr.DrawString('DEEP SPACE PAWNSHOP  ·  INHERITOR', $subFont, $cyan, (New-Object System.Drawing.RectangleF 0, 452, $W, 24), $fmt)
$gr.DrawString('3 × 3    ·    2 特征点 / 2 PERK POINTS', $tagFont, $gold, (New-Object System.Drawing.RectangleF 0, 480, $W, 26), $fmt)

$previewPath = Join-Path $pkg 'preview.png'
$bmp.Save($previewPath, [System.Drawing.Imaging.ImageFormat]::Png)

$gr.Dispose(); $bmp.Dispose(); $icon.Dispose()
Write-Output "Wrote $iconPath"
Write-Output "Wrote $previewPath"
