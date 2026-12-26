$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
New-Item -ItemType Directory -Force -Path Logs | Out-Null
$u="C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Data"
$sdk="$u\DotNetSdk"
$csc=(Get-Item "$sdk\sdk\*\Roslyn\bincore\csc.dll").FullName
$modules="$u\Managed\UnityEngine"
$libs=@('CoreModule','ScriptingModule','IMGUIModule','TextRenderingModule','AudioModule','InputLegacyModule') | ForEach-Object { "-r:$modules\UnityEngine.$_.dll" }
$libs+="-r:$u\NetStandard\ref\2.1.0\netstandard.dll"
& "$sdk\dotnet.exe" $csc -nologo -nostdlib -target:library -out:Logs/Runtime.dll @libs Assets/Heist.cs Assets/Session.cs Assets/Table.cs Assets/VaultTable.cs
if($LASTEXITCODE){throw 'Unity runtime API check failed'}
& "$sdk\dotnet.exe" $csc -nologo -nostdlib -target:library -out:Logs/Editor.dll @libs "-r:$modules\UnityEditor.CoreModule.dll" -r:Logs/Runtime.dll Assets/Editor/BuildAfterimage.cs
if($LASTEXITCODE){throw 'Unity Editor API check failed'}
'Runtime and build scripts compiled against Unity 6000.6.9f1'
& "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /optimize+ /out:Logs\Checks.exe Assets\Heist.cs Assets\Table.cs Assets\Session.cs Tests\Checks.cs
if($LASTEXITCODE){throw 'Tests did not compile'}
& .\Logs\Checks.exe
if($LASTEXITCODE){throw 'Checks failed'}
