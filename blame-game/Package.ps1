$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$dest = Join-Path $PSScriptRoot 'Builds/BlameGame-Night'
$node = (Get-Command node.exe).Source
if ((& $node -v) -ne 'v24.22.3') { throw 'Expected Node 24.22.3' }
# Stage https://raw.githubusercontent.com/nodejs/node/v24.22.3/LICENSE in Logs before packaging.
if ((Get-FileHash Logs/node-license.txt).Hash -ne '5888DBB9A1D2B18F2C3E6C5F6AF1B39DE658372B402A0577B002777F14C62ACE') { throw 'Check Node license' }
New-Item -ItemType Directory -Force "$dest/runtime","$dest/node_modules/babylonjs","$dest/node_modules/ws","$dest/public" | Out-Null
Copy-Item -LiteralPath $node -Destination "$dest/runtime/node.exe"
Copy-Item -LiteralPath Logs/node-license.txt -Destination "$dest/runtime/LICENSE.txt"
Copy-Item -Path public/* -Destination "$dest/public/"
Copy-Item -LiteralPath server.js,game.js,package.json,Start-LAN.cmd,Start-Solo.cmd,README.md,DESIGN.md,PLAYTEST.md -Destination $dest
Copy-Item -Path node_modules/ws/* -Recurse -Force -Destination "$dest/node_modules/ws/"
Copy-Item -LiteralPath node_modules/babylonjs/babylon.js,node_modules/babylonjs/license.md,node_modules/babylonjs/NOTICE.md -Destination "$dest/node_modules/babylonjs/"
Compress-Archive -Path $dest -DestinationPath "$PSScriptRoot/Builds/BlameGame-Night-Windows-x64.zip" -CompressionLevel Fastest -Force
Get-Item "$PSScriptRoot/Builds/BlameGame-Night-Windows-x64.zip" | Select-Object FullName,Length

