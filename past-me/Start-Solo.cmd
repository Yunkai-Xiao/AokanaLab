@echo off
setlocal
cd /d "%~dp0"
title Afterimage
set "PORT=4261"
set "RUNTIME=node.exe"
if exist "%~dp0runtime\node.exe" set "RUNTIME=%~dp0runtime\node.exe"
if not exist "node_modules\babylonjs\babylon.js" (
  echo Missing dependencies. Run npm ci --ignore-scripts or use the Windows release.
  pause
  exit /b 1
)
echo Keep this window open while playing. Close it when finished.
echo Open http://localhost:4261 in your browser.
start "" /b powershell.exe -NoProfile -NonInteractive -Command "Start-Sleep -Seconds 1; Start-Process 'http://localhost:4261/'"
"%RUNTIME%" server.js --local
if errorlevel 1 pause


