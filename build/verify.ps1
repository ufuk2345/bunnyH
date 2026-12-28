$ErrorActionPreference='Stop'
Set-Location (Split-Path $PSScriptRoot)
Copy-Item OYNA.txt build/app/OYNA.txt -Force
& "$env:USERPROFILE\AppData\Local\Programs\Inno Setup 6\ISCC.exe" /Q BunnyH.iss
if($LASTEXITCODE){throw 'ISCC'}
$folder=Join-Path $PWD ('build\verify-'+[guid]::NewGuid().ToString('N'))
$installer='.\Release\bunnyH-Setup-1.6.2-x64.exe'
$proc=Start-Process $installer -ArgumentList ('/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /VERIFYFILES=1 /DIR="'+$folder+'"') -WindowStyle Hidden -PassThru
if(!$proc.WaitForExit(60000) -or $proc.ExitCode){throw 'setup verification failed'}
$shortcut=(New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path $folder 'TestShortcut.lnk'))
$shortcut.IconLocation
if($shortcut.IconLocation.Split(',')[0].Trim('"') -ne (Join-Path $folder 'logo-1.6.2.ico') -or $shortcut.TargetPath -ne (Join-Path $folder 'bunnyH.exe')){throw 'Shortcut mismatch'}
if((Get-FileHash "$folder\logo-1.6.2.ico").Hash -ne (Get-FileHash Desktop/bunnyH.ico).Hash){throw 'Icon mismatch'}
foreach($file in 'bunnyH.exe','bunnyH.dll','Data\arena.bin','OYNA.txt'){
 if((Get-FileHash "$folder\$file").Hash -ne (Get-FileHash "build\app\$file").Hash){throw $file}
}
$proc=Start-Process "$folder\bunnyH.exe" -ArgumentList '--test' -PassThru -WindowStyle Hidden
if(!$proc.WaitForExit(60000) -or $proc.ExitCode){Get-Content "$folder\check.txt";throw 'installed test'}
Get-Content "$folder\check.txt"
New-Item -ItemType Directory -Force USB_Paket | Out-Null
Get-ChildItem build/app -Exclude *.png,*.pdb,check.txt,perf.txt | Copy-Item -Destination USB_Paket -Recurse -Force
foreach($file in 'bunnyH.exe','bunnyH.dll','Data\arena.bin','OYNA.txt'){
 if((Get-FileHash "USB_Paket\$file").Hash -ne (Get-FileHash "build\app\$file").Hash){throw $file}
}
& ./build/pair.ps1 "$folder\bunnyH.exe"
Copy-Item build/app/browser.png Sunucular.png
Copy-Item build/app/host.png OdaKur.png
Copy-Item build/app/pause.png Duraklat.png
Copy-Item build/app/settings.png Ayarlar.png
Copy-Item build/app/device10.png Tuzak.png
Copy-Item build/app/device7.png Kapi.png
Copy-Item build/app/phoenix.png Phoenix.png
Copy-Item build/app/preview.png Menu.png
Copy-Item build/app/race.png Oyun.png
Copy-Item build/app/ramp.png Kanyon.png
Copy-Item build/app/map3.png Sarnic.png
Copy-Item build/app/map4.png Neon.png
Copy-Item build/app/map6.png Fabrika.png
Copy-Item build/app/inventory.png Envanter.png
Get-Item $installer | Select-Object Name,Length
Copy-Item build/app/map0.png Avlu.png
Copy-Item build/app/map1.png DarGecit.png
Copy-Item build/app/map5.png Adalar.png
Copy-Item build/app/map7.png Lav.png

