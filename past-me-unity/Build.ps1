$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force -Path Logs | Out-Null
$editor="C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Unity.exe"
$p=Start-Process -FilePath $editor -ArgumentList "-batchmode -quit -nographics -projectPath `"$PWD`" -executeMethod BuildAfterimage.Windows -logFile `"$PWD\Logs\Unity.log`"" -PassThru -WindowStyle Hidden -Wait
if($p.ExitCode -or !(Select-String -Path Logs/Unity.log -SimpleMatch 'AFTERIMAGE BUILD OK' -Quiet)){
 Get-Content Logs/Unity.log -Tail 12
 throw "Unity build failed, exit $($p.ExitCode)"
}
Compress-Archive -Path Builds/Unity -DestinationPath Builds/Afterimage-Unity.zip -Force
