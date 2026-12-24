param([string]$Folder="Capture",[switch]$Demo)
$mode=if($Demo){"-demo"}else{""}
$style=if($Demo){"Normal"}else{"Hidden"}
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force -Path "Logs/$Folder" | Out-Null
$p=Start-Process -FilePath "$PWD\Builds\SeatLift\LastLift.exe" -ArgumentList "$mode -screen-fullscreen 0 -screen-width 1440 -screen-height 810 -force-d3d11 -liftCheck `"$PWD\Logs\$Folder`" -logFile `"$PWD\Logs\$Folder\game.log`"" -WindowStyle $style -PassThru
$p.Id
if($Demo){return}
if(!$p.WaitForExit(115000)){throw "Player is still running"}
Select-String "Logs/$Folder/game.log" -Pattern 'LIFT|Exception|ERROR' |Select-Object -Last 15
if($p.ExitCode -or !(Select-String "Logs/$Folder/game.log" -Pattern 'LIFT PLAYER PASS' -Quiet)){throw "Player failed"}
