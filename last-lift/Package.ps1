$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
if(!(Select-String -Path Logs/build.log -SimpleMatch 'LAST LIFT BUILD OK' -Quiet)){throw "Rebuild first"}
Copy-Item -LiteralPath '试玩说明.txt' -Destination 'Builds/SeatLift/'
$zip='Builds/SeatLift-Windows-x64.zip'
Compress-Archive -Path 'Builds/SeatLift' -DestinationPath $zip -Force -CompressionLevel Fastest
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive=[System.IO.Compression.ZipFile]::OpenRead((Resolve-Path $zip).Path)
try{
 $files=Get-ChildItem -Path Builds/SeatLift -File -Recurse
 $index=@{}
 foreach($entry in $archive.Entries){$index[$entry.FullName.Replace('\','/')]=$entry}
 foreach($f in $files){
    $name=$f.FullName.Substring((Resolve-Path Builds).Path.Length+1).Replace('\','/')
    $entry=$index[$name]
    if(!$entry -or $entry.Length -ne $f.Length){throw "Missing or invalid file $name"}
    $stream=$entry.Open()
    try{
        if((Get-FileHash -InputStream $stream).Hash -ne (Get-FileHash -LiteralPath $f.FullName).Hash){throw "Mismatch $name"}
    }finally{$stream.Dispose()}
 }
 "Checked $($files.Count) files"
}finally{$archive.Dispose()}
Get-Item $zip|Select-Object FullName,Length
