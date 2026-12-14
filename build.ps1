param([Parameter(Mandatory=$true)][string]$GameRoot, [switch]$VR)
$ErrorActionPreference='Stop'
$folder=if($VR){'KoikatuVR_Data'}else{'Koikatu_Data'}
$managed=Join-Path $GameRoot "$folder\Managed"
$core=Join-Path $GameRoot 'BepInEx\core'
$out=Join-Path $PSScriptRoot "bin\$folder"
New-Item -ItemType Directory -Force $out | Out-Null
$csc="$env:windir\Microsoft.NET\Framework\v4.0.30319\csc.exe"
& $csc /nologo /noconfig /nostdlib /target:library /optimize+ "/out:$out\FreeHToon.dll" "/r:$managed\mscorlib.dll" "/r:$managed\System.dll" "/r:$managed\System.Core.dll" "/r:$managed\UnityEngine.dll" "/r:$managed\Assembly-CSharp.dll" "/r:$core\BepInEx.dll" "$PSScriptRoot\FreeHToon.cs"
if($LASTEXITCODE){throw "Compilation failed ($LASTEXITCODE)"}
Get-FileHash "$out\FreeHToon.dll"
