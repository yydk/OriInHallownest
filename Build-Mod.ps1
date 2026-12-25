# Windows PowerShell 5.1 or PowerShell 7. Place the output in a separate game copy for development.
[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$GameDirectory)
$ErrorActionPreference='Stop'
$game=(Resolve-Path -LiteralPath $GameDirectory).ProviderPath
$managed=Join-Path $game 'hollow_knight_Data\Managed'
$flag=Join-Path $game 'OriInHallownest.install'
if(!(Test-Path -LiteralPath $flag) -or (Get-Content -LiteralPath $flag -Raw) -ne 'OriHallownest/0.9.22/Steam/x64'){throw "Use a 0.9.22 Game folder with the Steam Modding API installed."}
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$src=Join-Path $PSScriptRoot 'src\Mod'
$files=Get-ChildItem -LiteralPath $src -File -Filter '*.cs' | Sort-Object Name
$out=Join-Path $PSScriptRoot ('out\'+[DateTime]::Now.ToString('yyyyMMdd-HHmmss-fff'))
$relative='hollow_knight_Data\Managed\Mods\OriInHallownest\OriInHallownest.dll'
$dll=Join-Path $out $relative
New-Item -Path (Split-Path -Path $dll -Parent) -ItemType Directory |Out-Null
$flags=@('/nologo','/noconfig','/nostdlib+','/optimize+','/target:library','/utf8output','/codepage:65001',('/out:'+$dll))
foreach($ref in Get-Content -LiteralPath (Join-Path $PSScriptRoot 'src\references.txt')){
 if($ref -notmatch '^[a-zA-Z0-9._-]+$'){throw 'Invalid assembly name.'}
 $flags+='/r:'+(Join-Path $managed ($ref+'.dll'))
}
& $compiler @flags $files.FullName
if($LASTEXITCODE -ne 0){throw 'Build failed'}
$sha=(Get-FileHash -Algorithm SHA256 -LiteralPath $dll).Hash.ToLowerInvariant()
# The launcher and installation receipt both record the mod fingerprint.
foreach($name in @('launch.tsv','installation.tsv')){
 $found=$false
 $lines=foreach($line in [System.IO.File]::ReadAllLines((Join-Path $game $name))){
  $v=$line.Split([char]9)
  if($v.Length -eq 4 -and $v[1] -eq "launch.tsv"){
   $launch=Join-Path $out "launch.tsv"
   $v[2]=[string](Get-Item -LiteralPath $launch).Length
   $v[3]=(Get-FileHash -Algorithm SHA256 -LiteralPath $launch).Hash.ToLowerInvariant()
  }
  if($v.Length -eq 2 -and $v[0] -eq $relative){$v[1]=$sha; $found=$true}
  if($v.Length -eq 4 -and $v[1] -eq $relative){$v[2]=[string](Get-Item -LiteralPath $dll).Length; $v[3]=$sha; $found=$true}
  $v -join [char]9
 }
 if(!$found){throw "Missing mod record in $name"}
 [System.IO.File]::WriteAllLines((Join-Path $out $name),[string[]]$lines,[System.Text.UTF8Encoding]::new($false))
}
Write-Output "Developer overlay ready in $out"
Write-Output "The input game has not been changed."
