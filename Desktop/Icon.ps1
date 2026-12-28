$ErrorActionPreference='Stop'
Add-Type -AssemblyName PresentationCore
$img=[Windows.Media.Imaging.BitmapFrame]::Create([Uri](Resolve-Path "$PSScriptRoot\..\logo.webp").Path)
$sizes=16,20,24,32,40,48,64,96,128,256
$out=[IO.BinaryWriter]::new([IO.File]::Create("$PSScriptRoot\bunnyH.ico"))
try{
$out.Write([int]65536)
$out.Write([int16]$sizes.Length)
$offset=6+16*$sizes.Length
$images=[Collections.Generic.List[byte[]]]::new()
foreach($n in $sizes){
 $scaled=[Windows.Media.Imaging.TransformedBitmap]::new($img,[Windows.Media.ScaleTransform]::new($n/$img.PixelWidth,$n/$img.PixelHeight))
 $png=[Windows.Media.Imaging.PngBitmapEncoder]::new()
 $png.Frames.Add([Windows.Media.Imaging.BitmapFrame]::Create($scaled))
 $stream=[IO.MemoryStream]::new()
 $png.Save($stream)
 $images.Add($stream.ToArray())
 $out.Write([int](($n%256)*257))
 $out.Write([int16]1)
 $out.Write([int16]32)
 $out.Write([int]$stream.Length)
 $out.Write([int]$offset)
 $offset+=$stream.Length
 $stream.Dispose()
}
foreach($bytes in $images){$out.Write($bytes)}
}finally{$out.Dispose()}
