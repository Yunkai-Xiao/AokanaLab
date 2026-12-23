@echo off
setlocal
cd /d "%~dp0"
title Blame Game - Depot 07
set "PORT=4180"
set "RUNTIME=node.exe"
if exist "%~dp0runtime\node.exe" set "RUNTIME=%~dp0runtime\node.exe"
if not exist "node_modules\babylonjs\babylon.js" (
  echo Missing dependencies. Run npm ci --ignore-scripts or use the Windows release.
  pause
  exit /b 1
)
echo Keep this window open while playing. Close it when finished.
echo Open http://localhost:4180 in your browser.
start "" /b powershell.exe -NoProfile -NonInteractive -Command "Start-Sleep -Seconds 1; Start-Process 'http://localhost:4180/'"
"%RUNTIME%" server.js
if errorlevel 1 pause
