# Generate package tile PNGs from icon.svg using resvg.
# Produces Windows asset scale variants (scale-100/200/400) and targetsize variants.
# Requires resvg (https://github.com/linebender/resvg).
# Run from the repo root: pwsh -File scripts/Generate-Assets.ps1

$ErrorActionPreference = 'Stop'

$root = Split-Path -Parent $PSScriptRoot
$svg = Join-Path $root 'icon.svg'
$out = Join-Path $root 'UnityExtension\Assets'

New-Item -ItemType Directory -Force -Path $out | Out-Null

# (baseName, baseWidth, baseHeight, extraSuffix)
# scale-100 = 1x, scale-200 = 2x, scale-400 = 4x
$tiles = @(
    @{ Name = 'StoreLogo';         Width = 50;  Height = 50 },
    @{ Name = 'Square44x44Logo';   Width = 44;  Height = 44 },
    @{ Name = 'Square150x150Logo'; Width = 150; Height = 150 },
    @{ Name = 'Wide310x150Logo';   Width = 310; Height = 150 },
    @{ Name = 'SmallTile';         Width = 71;  Height = 71 },
    @{ Name = 'LargeTile';         Width = 310; Height = 310 },
    @{ Name = 'SplashScreen';      Width = 620; Height = 300 }
)

foreach ($tile in $tiles) {
    foreach ($scale in @(@{ Suffix = 'scale-100'; Factor = 1 },
                          @{ Suffix = 'scale-200'; Factor = 2 },
                          @{ Suffix = 'scale-400'; Factor = 4 })) {
        $w = $tile.Width * $scale.Factor
        $h = $tile.Height * $scale.Factor
        $target = Join-Path $out "$($tile.Name).$($scale.Suffix).png"
        & resvg -w $w -h $h $svg $target
        if ($LASTEXITCODE -ne 0) { throw "resvg failed for $($tile.Name).$($scale.Suffix).png" }
        Write-Output "wrote $($tile.Name).$($scale.Suffix).png ${w}x${h}"
    }
}

# Square44x44Logo targetsize variants (unplated and lightunplated altforms)
$targetSizes = @(16, 48, 256)
foreach ($size in $targetSizes) {
    foreach ($altform in @('unplated', 'lightunplated')) {
        $target = Join-Path $out "Square44x44Logo.altform-${altform}_targetsize-$size.png"
        & resvg -w $size -h $size $svg $target
        if ($LASTEXITCODE -ne 0) { throw "resvg failed for $altform targetsize-$size" }
        Write-Output "wrote Square44x44Logo.altform-${altform}_targetsize-$size.png ${size}x${size}"
    }
    $target = Join-Path $out "Square44x44Logo.targetsize-$size.png"
    & resvg -w $size -h $size $svg $target
    if ($LASTEXITCODE -ne 0) { throw "resvg failed for targetsize-$size" }
    Write-Output "wrote Square44x44Logo.targetsize-$size.png ${size}x${size}"
}

# Special 24px unplated variant
$target = Join-Path $out 'Square44x44Logo.targetsize-24_altform-unplated.png'
& resvg -w 24 -h 24 $svg $target
if ($LASTEXITCODE -ne 0) { throw 'resvg failed for targetsize-24_altform-unplated' }
Write-Output 'wrote Square44x44Logo.targetsize-24_altform-unplated.png 24x24'

# LockScreenLogo scale-200 only
$target = Join-Path $out 'LockScreenLogo.scale-200.png'
& resvg -w 48 -h 48 $svg $target
if ($LASTEXITCODE -ne 0) { throw 'resvg failed for LockScreenLogo.scale-200' }
Write-Output 'wrote LockScreenLogo.scale-200.png 48x48'
