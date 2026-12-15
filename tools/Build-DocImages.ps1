param([string]$Icons = (Join-Path $PSScriptRoot '..\icons'), [string]$Out = (Join-Path $PSScriptRoot '..\docs\images'))

# Builds the user manual pictures from the tile previews exported by the Debug build.
Add-Type -AssemblyName System.Drawing
New-Item -ItemType Directory -Force $Out | Out-Null

$tile = 90; $gap = 10; $pad = 16; $radius = 14
$frame = [Drawing.Color]::FromArgb(36, 37, 41)

function New-RoundedPath([float]$x, [float]$y, [float]$w, [float]$h, [float]$r) {
    $p = New-Object Drawing.Drawing2D.GraphicsPath
    $p.AddArc($x, $y, 2 * $r, 2 * $r, 180, 90)
    $p.AddArc($x + $w - 2 * $r, $y, 2 * $r, 2 * $r, 270, 90)
    $p.AddArc($x + $w - 2 * $r, $y + $h - 2 * $r, 2 * $r, 2 * $r, 0, 90)
    $p.AddArc($x, $y + $h - 2 * $r, 2 * $r, 2 * $r, 90, 90)
    $p.CloseFigure()
    return $p
}

function Draw-Tile($g, [string]$name, [int]$x, [int]$y) {
    $img = [Drawing.Image]::FromFile((Join-Path $Icons "$name.png"))
    $path = New-RoundedPath $x $y $tile $tile 10
    $g.SetClip($path)
    $g.DrawImage($img, $x, $y, $tile, $tile)
    $g.ResetClip()
    $img.Dispose(); $path.Dispose()
}

# A 3x3 keypad face showing the 9 given tiles.
function Save-Keypad([string[]]$names, [string]$file) {
    $size = 2 * $pad + 3 * $tile + 2 * $gap
    $bmp = New-Object Drawing.Bitmap $size, $size
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'; $g.InterpolationMode = 'HighQualityBicubic'
    $g.Clear([Drawing.Color]::Transparent)
    $body = New-RoundedPath 0 0 ($size - 1) ($size - 1) $radius
    $brush = New-Object Drawing.SolidBrush $frame
    $g.FillPath($brush, $body)
    for ($i = 0; $i -lt 9; $i++) {
        Draw-Tile $g $names[$i] ($pad + ($i % 3) * ($tile + $gap)) ($pad + [math]::Floor($i / 3) * ($tile + $gap))
    }
    $bmp.Save((Join-Path $Out $file), [Drawing.Imaging.ImageFormat]::Png)
    $brush.Dispose(); $body.Dispose(); $g.Dispose(); $bmp.Dispose()
}

# One tile on its own, with rounded corners.
function Save-Tile([string]$name, [string]$file) {
    $bmp = New-Object Drawing.Bitmap $tile, $tile
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'; $g.InterpolationMode = 'HighQualityBicubic'
    $g.Clear([Drawing.Color]::Transparent)
    Draw-Tile $g $name 0 0
    $bmp.Save((Join-Path $Out $file), [Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose(); $bmp.Dispose()
}

Save-Keypad (0..8 | ForEach-Object { "menu-$_" }) 'menu.png'
foreach ($state in 'playing', 'won', 'lost') { Save-Keypad (0..8 | ForEach-Object { "$state-cell$_" }) "board-$state.png" }

$tiles = [ordered]@{
    'launch-key'                 = 'key-launch.png'
    'menu-0'                     = 'key-play.png'
    'menu-difficulty-easy'       = 'key-difficulty-easy.png'
    'menu-1'                     = 'key-difficulty-medium.png'
    'menu-difficulty-unbeatable' = 'key-difficulty-unbeatable.png'
    'menu-2'                     = 'key-first-alternate.png'
    'menu-first-player'          = 'key-first-player.png'
    'menu-first-computer'        = 'key-first-computer.png'
    'menu-3'                     = 'key-score-wins.png'
    'menu-4'                     = 'key-score-losses.png'
    'menu-5'                     = 'key-score-draws.png'
    'menu-6'                     = 'key-reset.png'
    'menu-reset-confirm'         = 'key-reset-confirm.png'
    'menu-8'                     = 'key-quit.png'
}
foreach ($k in $tiles.Keys) { Save-Tile $k $tiles[$k] }

Get-ChildItem $Out | ForEach-Object { '{0,-32} {1,6} o' -f $_.Name, $_.Length }
