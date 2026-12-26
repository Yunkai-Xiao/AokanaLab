$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force -Path Logs | Out-Null
$editor='C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Unity.exe'
$p=Start-Process -FilePath $editor -ArgumentList "-batchmode -quit -nographics -projectPath `"$PWD`" -executeMethod LiftBuild.Windows -logFile `"$PWD\Logs\build.log`"" -PassThru -WindowStyle Hidden -Wait
if($p.ExitCode -or !(Select-String -Path Logs/build.log -SimpleMatch 'LAST LIFT BUILD OK' -Quiet)){
 Select-String -Path Logs/build.log -Pattern 'error CS|Shader error|Exception|Error building Player|License found'|Select-Object -Last 12
 throw "Unity build failed, exit $($p.ExitCode)"
}
Select-String -Path Logs/build.log -Pattern 'LAST LIFT BUILD OK|Build completed|Shader error'
