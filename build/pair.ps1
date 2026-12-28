param([string]$exe='./build/app/bunnyH.exe')
$ErrorActionPreference='Stop'
$server=Start-Process $exe -ArgumentList '--pair' -WindowStyle Hidden -PassThru
Start-Sleep -Milliseconds 750
$guest=Start-Process $exe -ArgumentList '--pair --guest' -WindowStyle Hidden -PassThru
$server.WaitForExit(30000)
$guest.WaitForExit(30000)
"Host $($server.Id) status $($server.ExitCode), guest $($guest.Id) status $($guest.ExitCode)"
if($guest.ExitCode -ne 0 -or $server.ExitCode -ne 0){throw 'pair failed'}
