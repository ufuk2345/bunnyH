Add-Type -AssemblyName System.Drawing
Add-Type @"
using System;
using System.Runtime.InteropServices;
public static class CheckIcon {
 [DllImport("user32.dll",CharSet=CharSet.Unicode)]public static extern uint PrivateExtractIcons(string file,int index,int width,int height,IntPtr[] icons,uint[] ids,uint count,uint flags);
 [DllImport("user32.dll")]public static extern bool DestroyIcon(IntPtr h);
}
"@
$targets=@('Desktop\bunnyH.ico','USB_Paket\bunnyH.exe','Release\bunnyH-Setup-1.6.2-x64.exe',"$env:USERPROFILE\AppData\Local\Programs\bunnyH\bunnyH.exe")
$i=0
foreach($file in $targets){
 $i++
 if(!(Test-Path -LiteralPath $file)){continue}
 $path=(Resolve-Path -LiteralPath $file).Path
 $h=[IntPtr[]]::new(1)
 $n=[CheckIcon]::PrivateExtractIcons($path,0,256,256,$h,$null,1,0)
 if($h[0] -eq 0){Write-Output "missing $file";continue}
 $icon=[Drawing.Icon]::FromHandle($h[0])
 $bitmap=$icon.ToBitmap()
 $png=Join-Path $PWD "build\icon-$i.png"
 $bitmap.Save($png,[Drawing.Imaging.ImageFormat]::Png)
 Write-Output "$file $((Get-Item $path).VersionInfo.FileVersion) $((Get-FileHash $png).Hash.Substring(0,14))"
 $bitmap.Dispose();[void][CheckIcon]::DestroyIcon($h[0])
}
