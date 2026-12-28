$ErrorActionPreference='Stop'
$proc=Start-Process node -ArgumentList 'server.js' -WindowStyle Hidden -PassThru
try {
Start-Sleep -Milliseconds 600
$url='http://127.0.0.1:47880/'
(Invoke-WebRequest $url).StatusCode
foreach($i in 1,2){(Invoke-WebRequest ($url+'sync') -Method POST -ContentType application/json -Body ('{"name":"test","id":"'+$i+'","map":0,"x":0,"y":0,"z":0,"stage":0,"speed":0,"yaw":0,"best":0,"time":0}')).Content}
$edge='C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'
$profile=Join-Path $env:TEMP ('bh-'+[guid]::NewGuid())
$arguments=@('--headless=new','--no-first-run','--disable-extensions','--use-angle=swiftshader','--enable-unsafe-swiftshader','--window-size=1000,640','--virtual-time-budget=4000',"--screenshot=$env:TEMP\bh-check.png",('--user-data-dir="'+$profile+'"'),$url)
$test=Start-Process $edge -ArgumentList $arguments -WindowStyle Hidden -PassThru -RedirectStandardError edge.log
if(!$test.WaitForExit(20000)){Stop-Process -Id $test.Id}
Get-Content edge.log -Tail 5
} finally {if(!$proc.HasExited){Stop-Process -Id $proc.Id}}


