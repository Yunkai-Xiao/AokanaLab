@echo off
setlocal
pushd "%~dp0" || exit /b 1
set "player=Builds\Windows-Unity\Player\CoastalFlight.exe"
if exist "%player%" goto preview
set "editor=%UNITY_EDITOR%"
if not defined editor set "editor=%ProgramFiles%\Unity\Hub\Editor\6000.3.0f1\Editor\Unity.exe"
if not exist "%editor%" set "editor=%~dp0..\..\.aokana-toolchains\unity\6000.3.0f1\Editor\Unity.exe"
if not exist "%editor%" (
    echo Unity 6000.3.0f1 is required. Set UNITY_EDITOR to the full path of Unity.exe.
    goto failed
)
if not exist "Builds\Windows-Unity" mkdir "Builds\Windows-Unity"
echo Building the Unity player. The first project import may take several minutes.
start "" /wait "%editor%" -batchmode -quit -projectPath "%CD%" -buildTarget Win64 -executeMethod FC.UnityClient.Editor.PracticeProject.BuildWindows -logFile "%CD%\Builds\Windows-Unity\build.log"
if errorlevel 1 goto buildfailed
if not exist "%player%" goto buildfailed
:preview
set "preview=-asukaPreview"
if /i "%~1"=="motion" set "preview=-asukaMotion"
start "" "%player%" %preview% -screen-fullscreen 0 -screen-width 1280 -screen-height 720
popd
exit /b 0
:buildfailed
echo Build failed. See Builds\Windows-Unity\build.log. Check your Unity license in Unity Hub.
:failed
popd
pause
exit /b 1
