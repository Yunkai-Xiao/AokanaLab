$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force Logs | Out-Null
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /out:Logs\Check.exe Assets\Brawl.cs Assets\Body.cs Tests\Play.cs
if($LASTEXITCODE){throw "compile"}
& .\Logs\Check.exe
if($LASTEXITCODE){throw "checks"}
