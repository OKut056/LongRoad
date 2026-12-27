param([Parameter(Mandatory=$true)][string]$Game)
$ErrorActionPreference="Stop"
Set-Location $PSScriptRoot
$bin=Join-Path $Game "bin\Win64_Shipping_Client"
$mods=Join-Path $Game "Modules"
$h="$mods\Bannerlord.Harmony\bin\Win64_Shipping_Client\0Harmony.dll"
$md="$mods\Bannerlord.MBOptionScreen\bin\Win64_Shipping_Client\MCMv5.dll"
$fx="$env:windir\Microsoft.NET\Framework64\v4.0.30319"
$csc="$fx\csc.exe"
$refs=@($h,"$fx\netstandard.dll","$fx\System.ValueTuple.dll") + @(foreach($n in "CampaignSystem","Core","Library","MountAndBlade","ObjectSystem","SaveSystem","Localization"){"$bin\TaleWorlds.$n.dll"})
$argsRef=$refs | ForEach-Object {"/r:$_"}
$out="dist\LongRoad\bin\Win64_Shipping_Client"
New-Item -ItemType Directory -Force "$out\Optional" | Out-Null
Copy-Item module\* dist\LongRoad
Copy-Item README.md dist\LongRoad\README.txt
& $csc /nologo /target:library /optimize+ $argsRef "/out:$out\LongRoad.dll" src\LongRoad.cs src\Menu.cs src\Refund.cs
if($LASTEXITCODE){throw "Core build failed"}
& $csc /nologo /target:library /optimize+ $argsRef "/r:$out\LongRoad.dll" "/r:$md" "/out:$out\Optional\LongRoad.Menu.dll" src\Options.cs
if($LASTEXITCODE){throw "Menu build failed"}
New-Item -ItemType Directory -Force dist\checks | Out-Null
Copy-Item "$(Split-Path $h)\*.dll" dist\checks
& $csc /nologo /optimize+ "/r:$h" "/r:$fx\netstandard.dll" /out:dist\checks\Gameplay.exe src\LongRoad.cs src\Menu.cs src\Refund.cs tests\Gameplay.cs
if($LASTEXITCODE){throw "Test build failed"}
& .\dist\checks\Gameplay.exe
if($LASTEXITCODE){throw "Gameplay failed"}

& $csc /nologo "/r:$h" "/r:$fx\netstandard.dll" /out:dist\checks\Switch.exe tests\Switch.cs
if($LASTEXITCODE){throw "Test build failed"}
& .\dist\checks\Switch.exe (Resolve-Path $out).Path $bin
if($LASTEXITCODE){throw "No MCM test failed"}
& .\dist\checks\Switch.exe (Resolve-Path $out).Path $bin (Split-Path $md) "$mods\Bannerlord.ButterLib\bin\Win64_Shipping_Client"
if($LASTEXITCODE){throw "MCM test failed"}
Compress-Archive -Path dist\LongRoad -DestinationPath dist\LongRoad-1.3.0.zip -Force
