# All offline suites except the long GPU scenes (shaders/RunGi.ps1). Independent suites run at the same time. About 2 minutes.
# Usage: pwsh -NoProfile -File tests/Run-Tests.ps1 -Out logs/<date>-<task>/tests
#   -Edition Public tests the Steam Workshop build instead. It leaves out Live Tuning (not in that build) and the exposure tests:
#   src/exposure has no edition switch, and the share suite compares the code of the Public DLL with the approved Development DLL.
param([Parameter(Mandatory)][string]$Out,[ValidateSet('Development','Public')][string]$Edition='Development')
$ErrorActionPreference='Stop'
New-Item -ItemType Directory $Out | Out-Null
$o=(Resolve-Path $Out).Path; $t=$PSScriptRoot; $root=(Resolve-Path "$t/..").Path; $b="$root/build/bin"; $k="$root/build/tests"
New-Item -ItemType Directory -Force $k | Out-Null
$public=$Edition -eq 'Public'; $x=if($public){'-Public'}else{''}; $p="-p:Edition=$Edition"
# 0.1.3: one byte that is not UTF-8 makes the compiler read the whole file in another encoding (garbled dashes in the menu).
$utf=[Text.UTF8Encoding]::new($false,$true)
$enc=Get-ChildItem "$root/src","$root/tests","$root/tools" -Recurse -Include *.cs,*.hlsl,*.ps1,*.config | Where-Object FullName -notmatch '\\(bin|obj|Library)\\' | ForEach-Object { $f=$_; try{$null=$utf.GetString([IO.File]::ReadAllBytes($f.FullName))}catch{"FAIL not UTF-8: $($f.FullName)"} }
@($enc)+"TOTAL fail=$(@($enc).Count)" | Set-Content "$o/encoding.txt"
dotnet build "$root/src" -c Release --no-incremental $p *> "$o/plugin-build.txt"; if($LASTEXITCODE){throw 'plugin build'}
$dll="$b/PhoenixGlobalIllumination$x/Release/netstandard2.1/InferSSD.PhoenixGlobalIllumination.dll"
# The Unity kernels for the exposure tests are compiled once, then reused.
@('Exposure','eye-kit','ExposureGpu.exe'),@('Lut','lut-kit','LutGpu.exe') | Where-Object {-not $public -and -not (Test-Path "$k/$($_[1])/$($_[2])")} | ForEach-Object -Parallel {
  & "$using:t/EyeTests/Gpu/$($_[0]).ps1" -Out "$using:k/$($_[1])" *> "$using:o/$($_[1])-build.txt" }
foreach($n in 'eye-kit/ExposureGpu.exe','lut-kit/LutGpu.exe'){if(-not $public -and -not (Test-Path "$k/$n")){throw "missing $n"}}
$suites=if($public){'module','share','world'}else{'module','share','world','eye'}
$suites | ForEach-Object -Parallel {
  $n=$_; $t=$using:t; $o=$using:o; $b=$using:b; $f="$o/$n.txt"; $x=$using:x; $p=$using:p; $texts="$using:k/texts$x.txt"
  switch($n){
    'module' { dotnet build "$t/ModuleTests" -c Release $p *> "$o/module-build.txt"; dotnet "$b/ModuleTests$x/Release/net10.0/ModuleTests.dll" *> $f }
    'share'  { dotnet build "$t/ShareTests" -c Release $p *> "$o/share-build.txt"; dotnet "$b/ShareTests$x/Release/net10.0/ShareTests.dll" $texts $using:dll *> $f
               pwsh -NoProfile -File "$t/ShareTests/Layout.ps1" -Texts $texts *> "$o/layout.txt" }
    'world'  { pwsh -NoProfile -File "$t/world/CheckWorld.ps1" *> $f }
    'eye'    { & "$t/EyeTests/Run.ps1" -Kit "$using:k/eye-kit" -Lut "$using:k/lut-kit" -Out "$o/eye" *> $f }
  } } -ThrottleLimit 4
if(-not $public){$w="$k/livetool-$(Get-Date -Format HHmmssfff)"; & "$t/diagnostics/LiveTool.ps1" -Work $w *> "$o/livetool.txt"}
$all=if($public){'encoding','module','world','share','layout'}else{'encoding','module','world','share','layout','eye','livetool'}
$sum=@("edition : $Edition"; foreach($n in $all){ "$n : $((Get-Content "$o/$n.txt" | Select-String '^TOTAL|^PASS \d+ ' | Select-Object -Last 1))" })
$bad=@(Get-ChildItem $o -Recurse -Filter *.txt | Select-String '^FAIL |Unhandled exception|: error [A-Z]+\d+').Count # a suite that does not compile would run its old build
$sum+="build : $((Get-Content "$o/plugin-build.txt" | Select-String 'Warning\(s\)|Error\(s\)') -join ' ')"
$sum+="dll : $((Get-FileHash $dll).Hash)"
$sum+="FAILURES $bad"; $sum | Set-Content "$o/SUMMARY.txt"; $sum; if($bad -or @($sum -match ' : $').Count){exit 1}
