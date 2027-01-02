param(
  [switch]$Preview,
  [string]$root = (Join-Path $PSScriptRoot '../Assets'),
  [string]$out = (Join-Path $root 'Graphics/NonChangeable')
)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$N=864; $cx=432.0; $cy=1075.0; $R0=525.0

function New-CanvasGraphics($canvas) {
  $canvasGraphics=[Drawing.Graphics]::FromImage($canvas)
  $canvasGraphics.SmoothingMode='AntiAlias'
  $canvasGraphics.InterpolationMode='HighQualityBicubic'
  $canvasGraphics.PixelOffsetMode='HighQuality'
  return $canvasGraphics
}

function Save-IconLayer($picture,$file,[int]$crop=0,[bool]$circle=$false) {
  $dest=[Drawing.Bitmap]::new(432,432)
  $painter=New-CanvasGraphics $dest
  if ($circle) {
    $mask=[Drawing.Drawing2D.GraphicsPath]::new()
    $mask.AddEllipse(0,0,432,432)
    $painter.SetClip($mask)
    $mask.Dispose()
  }
  $painter.DrawImage($picture,[Drawing.Rectangle]::new(0,0,432,432),$crop,$crop,($N-2*$crop),($N-2*$crop),[Drawing.GraphicsUnit]::Pixel)
  $painter.Dispose()
  $dest.Save((Join-Path $out $file),[Drawing.Imaging.ImageFormat]::Png)
  $dest.Dispose()
}

$background=[Drawing.Bitmap]::new($N,$N)
$g=New-CanvasGraphics $background
function C($h){ [System.Drawing.ColorTranslator]::FromHtml($h) }
function Brush($h){ New-Object System.Drawing.SolidBrush (C $h) }
$sky = New-Object System.Drawing.Drawing2D.LinearGradientBrush (New-Object System.Drawing.Point 0,0),(New-Object System.Drawing.Point 0,$N),(C '#070a2c'),(C '#5aa9e6')
$blend = New-Object System.Drawing.Drawing2D.ColorBlend 4; $blend.Colors=@((C '#05061f'),(C '#101a66'),(C '#2f7fd6'),(C '#8fd3f7')); $blend.Positions=@(0.0,0.22,0.5,1.0); $sky.InterpolationColors=$blend
$g.FillRectangle($sky,0,0,$N,$N)
$rnd = New-Object System.Random 7
for($i=0;$i -lt 90;$i++){ $s=$rnd.Next(3,8); $a=$rnd.Next(120,255); $g.FillRectangle((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb($a,255,255,255))),$rnd.Next(0,$N),$rnd.Next(0,430),$s,$s) }
function Draw($path,[double]$x,[double]$y,[double]$h,[double]$rot,[double]$dim=0,[string]$sprite=""){
  $im=[System.Drawing.Bitmap]::FromFile("$root\$path.png")
  if ($sprite) {
    $meta=Get-Content -Raw -LiteralPath "$root\$path.png.meta"
    $pattern="name: $sprite\s+rect:\s+serializedVersion: \d+\s+x: (\d+)\s+y: (\d+)\s+width: (\d+)\s+height: (\d+)"
    if ($meta -notmatch $pattern) { throw "Missing sprite $sprite in $path" }
    $rect=[Drawing.Rectangle]::new([int]$Matches[1], ($im.Height-[int]$Matches[2]-[int]$Matches[4]), [int]$Matches[3], [int]$Matches[4])
    $sheet=$im
    $im=$sheet.Clone($rect, $sheet.PixelFormat)
    $sheet.Dispose()
  }
  $w=$h*$im.Width/$im.Height
  $st=$g.Save(); $g.TranslateTransform($x,$y); $g.RotateTransform($rot)
  $m=New-Object System.Drawing.Imaging.ColorMatrix; $k=1-$dim
  $m.Matrix00=$k;$m.Matrix11=$k;$m.Matrix22=$k;$m.Matrix40=.16*$dim;$m.Matrix41=.36*$dim;$m.Matrix42=.68*$dim
  $ia=New-Object System.Drawing.Imaging.ImageAttributes; $ia.SetColorMatrix($m)
  $p=@((New-Object System.Drawing.PointF (-$w/2),(-$h)),(New-Object System.Drawing.PointF ($w/2),(-$h)),(New-Object System.Drawing.PointF (-$w/2),0))
  $g.DrawImage($im,[System.Drawing.PointF[]]$p,(New-Object System.Drawing.RectangleF 0,0,$im.Width,$im.Height),[System.Drawing.GraphicsUnit]::Pixel,$ia)
  $g.Restore($st); $im.Dispose(); $ia.Dispose() }
# on the planet: degrees from the top, and the radius of the layer
function Stand($path,[double]$deg,[double]$h,[double]$r,[double]$dim=0,[double]$up=0){ $a=$deg*[math]::PI/180; Draw $path ($cx+($r+$up)*[math]::Sin($a)) ($cy-($r+$up)*[math]::Cos($a)) $h $deg $dim }
function Disc([double]$r,$col){ $g.FillEllipse((Brush $col),[single]($cx-$r),[single]($cy-$r),[single](2*$r),[single](2*$r)) }
function Draw-Cloud($x,$y,$size) {
  $old=$g.Save()
  $g.TranslateTransform($x,$y)
  $g.ScaleTransform($size,$size)
  foreach ($patch in @(@(0,20,106,12),@(12,13,82,23),@(26,5,39,30),@(36,0,18,10),@(65,9,16,20),@(94,24,20,8))) {
    $g.FillRectangle((Brush '#9db9dd'),[int]$patch[0],[int]$patch[1],[int]$patch[2],[int]$patch[3])
  }
  $g.FillRectangle((Brush '#d4ecff'),0,20,105,6)
  $g.FillRectangle((Brush '#d4ecff'),12,13,82,15)
  $g.FillRectangle((Brush '#d4ecff'),26,5,39,18)
  $g.FillRectangle((Brush '#d4ecff'),36,0,18,10)
  $g.FillRectangle((Brush '#d4ecff'),65,9,16,12)
  $g.FillRectangle((Brush '#ffffff'),19,13,16,6)
  $g.FillRectangle((Brush '#ffffff'),26,5,32,8)
  $g.FillRectangle((Brush '#ffffff'),36,0,18,8)
  $g.FillRectangle((Brush '#ffffff'),65,9,16,5)
  $g.Restore($old)
}
$glow=[Drawing.Drawing2D.GraphicsPath]::new()
$glow.AddEllipse(74,54,600,820)
$light=[Drawing.Drawing2D.PathGradientBrush]::new($glow)
$light.CenterColor=[Drawing.Color]::FromArgb(247,255,124,80)
$light.SurroundColors=[Drawing.Color[]]@([Drawing.Color]::Transparent)
$g.FillPath($light,$glow)
$light.Dispose()
$glow.Dispose()
Draw-Cloud 184 285 .84
Draw-Cloud 322 203 .68
Draw-Cloud 530 318 .86
Draw 'Graphics\Planet\Moon_02' 511 279 102 0
Draw 'Resources\SiloParts\RocketLaunch' 664 360 130 -38
$g.Dispose()
$sky.Dispose()
Save-IconLayer $background 'icon_01_background.png'

$foreground=[Drawing.Bitmap]::new($N,$N)
$g=New-CanvasGraphics $foreground
function Draw-Planet {
  Disc ($R0+14) '#41cc76'
  Disc ($R0+9) '#fbebc5'
  Disc ($R0+4) '#223251'
  Disc $R0 '#475573'
  Disc ($R0-24) '#233452'
  Disc ($R0-28) '#ffe5ae'
  Disc ($R0-33) '#05bf50'
  for ($deg=-40;$deg -lt 40;$deg+=4) {
    $mark=[Drawing.Pen]::new((C '#ffde79'),4)
    $r=$R0-12
    $g.DrawArc($mark,[single]($cx-$r),[single]($cy-$r),[single](2*$r),[single](2*$r),[single](270+$deg),2.3)
    $mark.Dispose()
  }
  $state=$g.Save()
  $land=[Drawing.Drawing2D.GraphicsPath]::new()
  $r=$R0-40
  $land.AddEllipse([single]($cx-$r),[single]($cy-$r),[single](2*$r),[single](2*$r))
  $g.SetClip($land)
  $g.FillRectangle((Brush '#06af46'),0,648,864,240)
  $g.FillRectangle((Brush '#00933c'),320,616,99,67)
  $g.FillRectangle((Brush '#00933c'),468,580,172,78)
  $g.FillRectangle((Brush '#008738'),230,690,120,110)
  $g.FillRectangle((Brush '#03ce57'),348,668,52,61)
  $g.FillRectangle((Brush '#02c655'),560,679,124,134)
  $g.FillRectangle((Brush '#f7d06f'),466,634,72,48)
  $g.FillRectangle((Brush '#f7d06f'),344,700,110,52)
  foreach ($row in @(@(422,603,42,19),@(400,622,64,22),@(400,644,89,27),@(378,671,111,39),@(357,710,167,42),@(324,752,180,118))) {
    $g.FillRectangle((Brush '#84d8ff'),[int]$row[0],[int]$row[1],[int]$row[2],[int]$row[3])
    $g.FillRectangle((Brush '#59b8f5'),[int]($row[0]+10),[int]$row[1],[int]($row[2]-22),[int]$row[3])
  }
  $g.FillRectangle((Brush '#3995e0'),407,660,54,50)
  $g.FillRectangle((Brush '#3995e0'),385,710,106,80)
  $g.FillRectangle((Brush '#b5e7ff'),416,648,26,6)
  $g.FillRectangle((Brush '#b5e7ff'),405,690,41,6)
  $g.Restore($state)
  $land.Dispose()
}
$r=$R0+39
Disc $r '#327965'
Stand 'Graphics\Nature\Mountain_Green_03' -21 140 $r .24
Stand 'Graphics\Nature\Mountain_01' 16 151 $r .25
Stand 'Resources\HomeFronts\Tower_Small_5' -11 228 $r .17
Stand 'Graphics\Blockwork\Highrise3' -2 272 $r .10
Stand 'Graphics\Blockwork\Apartment4' 7 211 $r .13

$r=$R0+22
Disc $r '#24ad52'
Stand 'Graphics\Nature\Tree_Pine_01' -24 104 $r
Stand 'Graphics\Blockwork\CountryHouse' -16.7 147 $r
Stand 'Resources\Signs\Mounted\Resort' -16.7 27 $r 0 59
Stand 'Graphics\Blockwork\FireStationSmall' -4 171 $r
Stand 'Resources\Signs\Mounted\Fire' -4 31 $r 0 55
Stand 'Graphics\Blockwork\BeachHotel' 22 148 $r
Stand 'Resources\Signs\Mounted\Resort' 22 23 $r 0 52

Draw-Planet
$r=$R0+13
Stand 'Graphics\Nature\Tree_Round_01' -11 72 $r
Stand 'Graphics\Nature\Tree_Pine_01' 4 76 $r
Stand 'Resources\ShopFronts\Doughnuts_Medium' 12.5 104 $r
Stand 'Resources\Signs\Billboard\Shop' 8.2 42 $r 0 77
Stand 'Resources\ShopSigns\Bakery' 14.5 82 $r 0 77
Draw 'Resources\Graphics\BlockZilla\Blockzilla_02' 260 793 326 10
Draw 'Graphics\NonChangeable\SpecialCitizens' 562 787 311 -10 0 'Blockman_001'
$g.Dispose()
Save-IconLayer $foreground 'icon_01_adaptive.png'

$g=New-CanvasGraphics $background
$g.DrawImageUnscaled($foreground,0,0)
$g.Dispose()
# Android masks the centre 72 of 108 dp. Full-size legacy icons need that crop baked in.
Save-IconLayer $background 'icon_01.png' 144
if ($Preview) { Save-IconLayer $background 'icon_01_round.png' 144 $true }
$foreground.Dispose()
$background.Dispose()
