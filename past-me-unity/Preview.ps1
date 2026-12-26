$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force -Path Builds,Logs | Out-Null
$compiler="$env:windir/Microsoft.NET/Framework64/v4.0.30319/csc.exe"
& $compiler /nologo /target:winexe /optimize+ /out:Builds\Afterimage-Preview.exe /resource:Assets\Resources\Vault.png,Vault /r:System.Drawing.dll /r:System.Windows.Forms.dll Assets\Heist.cs Assets\Session.cs Assets\Table.cs Preview\Windows.cs
if($LASTEXITCODE){throw 'Preview compile failed'}
$p=Start-Process -FilePath "$PWD/Builds/Afterimage-Preview.exe" -ArgumentList '--check' -WindowStyle Hidden -Wait -PassThru
if($p.ExitCode){throw "Preview check failed $($p.ExitCode)"}
Get-Content Logs/Preview.txt
