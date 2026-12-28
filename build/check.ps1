$ErrorActionPreference='Stop'
dotnet publish Desktop -c Release -o ./build/app --no-restore
if($LASTEXITCODE){throw 'build'}
$proc=Start-Process ./build/app/bunnyH.exe -ArgumentList '--test' -PassThru -WindowStyle Hidden
if(!$proc.WaitForExit(60000)){throw 'timeout'}
Get-Content build/app/check.txt
if($proc.ExitCode){throw 'test'}
