param(
    [Parameter(Mandatory=$true)][string]$Managed,
    [string]$Harmony,
    [string]$HarmonyApi
)
$ErrorActionPreference='Stop'
$dest=Join-Path $PSScriptRoot 'dist'
New-Item -ItemType Directory -Path $dest -Force | Out-Null
$refs=@('Assembly-CSharp','ICities','UnityEngine','ColossalManaged','mscorlib','System','System.Core') | ForEach-Object { "/r:$Managed\$_.dll" }
$argsExtra=@()
$refs+=@("/r:$Harmony","/r:$HarmonyApi")
$files=(Get-ChildItem "$PSScriptRoot\src" -Filter '*.cs').FullName
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /target:library /codepage:65001 /nostdlib+ /noconfig /optimize+ @refs @argsExtra "/out:$dest\ProductionControl.dll" @files
if($LASTEXITCODE){throw "Build failed for ProductionControl"}
Copy-Item -LiteralPath $HarmonyApi -Destination "$dest\CitiesHarmony.API.dll" -Force


Copy-Item "$PSScriptRoot\NOTICE.txt" "$dest\NOTICE.txt" -Force
