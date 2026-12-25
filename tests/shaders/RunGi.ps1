# GI regression: kernels, reference, 21 acceptance scenes and root-cause diagnostics on the local GPU. About 15 minutes.
# Scenes run as separate processes, 6 at a time. Scenes 11 and 13 report GPU milliseconds, so they run alone afterwards.
# baseline/<version>: compiled kernels of earlier versions. The scenes compare against 0.3.8 to 0.3.12; 0.3.13 is the current contract.
# The kernels must stay byte-identical to 0.3.13 while the shipped shader bundle is unchanged.
param([Parameter(Mandatory)][string]$Out)
$ErrorActionPreference='Stop'
New-Item -ItemType Directory $Out | Out-Null
$final=(Resolve-Path $Out).Path; $root=(Resolve-Path "$PSScriptRoot/../..").Path; $dx="$final/shaders"; $base="$PSScriptRoot/baseline"
Set-Location "$root/src/shaders"
& "$PSScriptRoot/Shaders.ps1" -Out $dx *> "$final/shaders-console.txt"
$files=Get-ChildItem $dx -Filter *.dxbc
$diff=@($files | Where-Object {(Get-FileHash $_).Hash -ne (Get-FileHash "$base/0.3.13/$($_.Name)").Hash})
"dxbc files $($files.Count) of $(@(Get-ChildItem "$base/0.3.13" -Filter *.dxbc).Count), different from 0.3.13: $($diff.Count)" | Set-Content "$final/dxbc-compare.txt"
dotnet build "$PSScriptRoot/Acceptance" -c Release --no-incremental *> "$final/acceptance-build.txt"; if($LASTEXITCODE){throw 'acceptance build'}
dotnet build "$PSScriptRoot/../diagnostics/Diagnose" -c Release --no-incremental *> "$final/diagnose-build.txt"; if($LASTEXITCODE){throw 'diagnose build'}
$exe="$root/build/tests/GpuHarness/GpuHarness.exe"
$acc="$root/build/bin/Acceptance/Release/net10.0/Acceptance.dll"
$prev=@('0.3.8','0.3.9','0.3.11','0.3.12' | ForEach-Object {"$base/$_"})
$jobs=1..21 | Where-Object {$_ -notin 11,13} | ForEach-Object -Parallel { $n=$_
  $o="$using:final/acceptance/s$n"; $w="$using:final/work/s$n"
  New-Item -ItemType Directory -Force $o,$w | Out-Null
  $psi=[Diagnostics.ProcessStartInfo]::new('dotnet'); foreach($a in @($using:acc,$using:exe,$using:dx,$w,$o)+$using:prev){$psi.ArgumentList.Add($a)}
  $psi.Environment['PHX_ACCEPTANCE_ONLY']="$n"; $psi.RedirectStandardOutput=$true; $psi.WorkingDirectory="$using:root/src/shaders"
  $x=[Diagnostics.Process]::Start($psi); $t=$x.StandardOutput.ReadToEnd(); $x.WaitForExit(); $t | Set-Content "$o/console.txt"
  "section $n exit=$($x.ExitCode)" } -ThrottleLimit 6
foreach($n in 11,13){ $env:PHX_ACCEPTANCE_ONLY="$n"; $o="$final/acceptance/s$n"; $w="$final/work/s$n"; New-Item -ItemType Directory -Force $o,$w | Out-Null
  dotnet $acc $exe $dx $w $o @prev *> "$o/console.txt"; $jobs+="section $n exit=$LASTEXITCODE" }
$env:PHX_ACCEPTANCE_ONLY=$null
New-Item -ItemType Directory -Force "$final/work/diag" | Out-Null
dotnet "$root/build/bin/Diagnose/Release/net10.0/Diagnose.dll" $exe $dx "$final/work/diag" "$final/diagnose.txt" *> "$final/diagnose-console.txt"; $jobs+="diagnose exit=$LASTEXITCODE"
$all=Get-ChildItem "$final/acceptance" -Recurse -Filter console.txt | ForEach-Object {Get-Content $_}
$jobs+="ACCEPTANCE pass=$(@($all -match '^PASS ').Count) fail=$(@($all -match '^FAIL ').Count)"
$jobs+="DIAGNOSE "+(Get-Content "$final/diagnose-console.txt" | Select-String '^TOTAL')
$jobs+="SHADERS "+(Get-Content "$final/shaders-console.txt" | Select-String 'reference: ')
$jobs+="SHADERS pass=$(@((Get-Content "$final/shaders-console.txt") -match '^PASS ').Count) fail=$(@((Get-Content "$final/shaders-console.txt") -match '^FAIL ').Count)"
$jobs+="DXBC "+(Get-Content "$final/dxbc-compare.txt")
Remove-Item -Recurse -Force "$final/work"
$jobs | Set-Content "$final/SUMMARY.txt"; $jobs
