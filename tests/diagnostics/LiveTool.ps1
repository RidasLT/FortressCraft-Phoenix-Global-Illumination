# Offline test of Live.ps1 against the production LiveSession class (EyeTests "serve" mode). No game is involved.
param([Parameter(Mandatory)][string]$Work,[string]$Tests="$PSScriptRoot/../../build/bin/EyeTests/Release/net10.0/EyeTests.dll")
$ErrorActionPreference='Stop'; Add-Type -AssemblyName System.Drawing
New-Item -ItemType Directory $Work | Out-Null; $Work=(Resolve-Path $Work).Path; $live="$Work\live"; New-Item -ItemType Directory $live | Out-Null
$script:n=0;$script:bad=0
function Check($ok,$name,$detail=''){ if($ok){$script:n++;"PASS $name  $detail"}else{$script:bad++;"FAIL $name  $detail"} }
function Srgb([double]$l){[int][Math]::Round(255*$(if($l -le .0031308){12.92*$l}else{1.055*[Math]::Pow($l,1/2.4)-.055}))}
# Light that falls by 5 EV from left to right; the second picture is 1.5 EV brighter. Bottom tenth is black.
function Ramp($file,$gain){ $m=[Drawing.Bitmap]::new(320,180); $g=[Drawing.Graphics]::FromImage($m); $g.Clear('Black')
  for($x=0;$x -lt 320;$x++){$c=Srgb ($gain*[Math]::Pow(2,-5*($x+.5)/320)); $b=[Drawing.SolidBrush]::new([Drawing.Color]::FromArgb($c,$c,$c));$g.FillRectangle($b,$x,0,1,162);$b.Dispose()}
  $g.Dispose();$m.Save($file,'Png');$m.Dispose() }
Ramp "$Work\a.png" .25; Ramp "$Work\b.png" (.25*[Math]::Pow(2,1.5))
$tool="$PSScriptRoot/../../tools/PhoenixLive/Live.ps1"
function L { $o=& $tool @args -Folder $live 2>&1 | Out-String; $o }
function Fails($text,[scriptblock]$b){ try{$null=& $b;$false}catch{"$_" -match $text} }
Check ((L status) -match 'No session') 'status without a session'
Check (Fails 'No live session' {& $tool set gi.intensity=15 -Folder $live}) 'commands need a session'
$p=Start-Process dotnet -ArgumentList "`"$Tests`"",'serve',"`"$live`"","`"$Work\a.png`"","`"$Work\b.png`"",'60' -PassThru -WindowStyle Hidden
try{
 for($i=0;$i -lt 100 -and -not((Test-Path "$live\state.txt"));$i++){Start-Sleep -Milliseconds 100}
 Check ((L status) -match 'gi.intensity=80') 'status shows the values'
 Check ((L set gi.intensity=15) -match 'gi.intensity = 15') 'set'
 Check (Fails 'needs 0..80' {& $tool set gi.intensity=99 -Folder $live}) 'an out of range value is refused with the reason'
 Check (Fails 'unknown parameter' {& $tool set sun.intensity=1 -Folder $live}) 'an unlisted parameter is refused'
 $null=L restore; Check ((L status) -match 'gi.intensity=80') 'restore'
 $o=L compare gi.intensity=15 -Label B -Wait 1 -Undo -Line 0,0.5,1,0.5
 Check ((L status) -match 'held=0' -and (Get-Content "$live\session-*\trace.csv" -Raw) -match '# hold 11' -and (Get-Content "$live\session-*\trace.csv" -Raw) -match '# movement free: done') 'compare locks the movement and frees it when it is done'
 Check ($o -match 'B-before.png' -and $o -match 'B-after.png' -and $o -match 'mean x2\.8[0-9]') 'compare: two pictures, brightness ratio 2^1.5 = 2.83' (($o -split "`n") -match 'second').Trim()
 Check (([regex]::Matches($o,'to end 4\.(6|7)\d EV, falling steps 15/15')).Count -eq 2) 'line profile: 5 EV ramp measured as 5*15/16 = 4.69 EV in both pictures' (($o -split "`n") -match 'falloff' -join ' ').Trim()
 Check ($o -match 'black=10\.' ) 'black share 10 %'
 Check ((L status) -match 'gi.intensity=80') 'compare -Undo returns the value'
 Check ((L mark enter) -match 'ok') 'mark'
 Start-Sleep 5
 $null=L mark leave; $t=L trace
 # The trace has one row per 0.1 s: the first row after the mark may already have moved by up to 0.15 EV.
 Check ($t -match 'mark enter\s+[\d.]+s\s+EV -5\.[01]\d -> -[67]\.\d\d.*10%\.\.90%') 'trace summary shows the exposure change between marks' (($t -split "`n") -match 'mark enter').Trim()
 # 0.1.4 messages, answers, Stay Still and the state query.
 Check ((L say 'Prašau sustoti ir nejudinti kameros.' -Kind action) -match 'shown' -and (L status) -match 'message=\d+\|action') 'say'
 Check ((L clear) -match 'removed' -and (L status) -match 'message=none') 'clear'
 Check (Fails 'character not allowed' {& $tool say '<b>x</b>' -Folder $live}) 'markup is refused'
 [IO.File]::WriteAllText("$live\press.txt",'2'); $o=L ask 'Ar pasiruošei?' -Options 'Pasiruošęs','Dar ne' -Timeout 20
 Check ($o.Trim() -eq 'answer=2|Dar ne' -and (L status) -match 'request=\d+\|answered') 'ask returns the real choice, with Lithuanian letters' $o.Trim()
 $w=[Diagnostics.Stopwatch]::StartNew(); Check ((Fails 'No answer: expired\. This is not an approval' {& $tool ask 'Ar?' -Options 'Taip','Ne' -Timeout 10 -Folder $live}) -and $w.Elapsed.TotalSeconds -lt 14) 'a timeout is an error, not a yes'
 Check ((L still on) -match 'still=1\|agent  Camera & Movement Locked' -and (L still off) -match 'still=0  Movement Allowed') 'Stay Still on and off'
 # 0.1.5 the word on the strip.
 Check ((L status) -match 'phase=LIVE ACTIVE' -and (L test begin) -match 'phase=TEST RUNNING' -and (L status) -match 'phase=TEST RUNNING' -and (L test done) -match 'phase=TEST COMPLETED') 'test begin, test done'
 Check (Fails 'no test is running' {& $tool test done -Folder $live}) 'a test that has not begun cannot be completed'
 $null=L test begin; Check ((L test cancel) -match 'phase=LIVE ACTIVE') 'test cancel'
 $null=L say 'Palauk.' -Kind action; $p1=(L status) -match 'phase=WAITING FOR OWNER'; $null=L clear; $null=L still on; $p2=(L status) -match 'phase=STAY STILL'; $null=L still off; Check ($p1 -and $p2 -and (L status) -match 'phase=LIVE ACTIVE') 'waiting for the owner and Stay Still are told apart'
 $mods="$Work\mods"; $r=L ready -Mods $mods; Check ($r -match 'installed=not installed' -and $r -match 'loaded=9\.9\.9-d1' -and $r -match 'world=ready' -and $r -match 'live=active' -and $r -match 'session=session-test' -and $r -match 'phase=LIVE ACTIVE' -and $r -match 'binary=unknown' -and $r -match 'ready=yes') 'ready: session, version and world, a missing installation is said'
 New-Item -ItemType Directory "$mods\1" | Out-Null; Copy-Item $Tests "$mods\1\plugin_InferSSD.PhoenixGlobalIllumination.dll"; '<d>Version 0.1.4-d1 (testing).</d>' | Set-Content "$mods\1\mod.config"
 $r=L ready -Mods $mods; Check ($r -match 'installed=0\.1\.4-d1' -and $r -match 'NOT the installed file') 'ready: a loaded mod that is not the installed file is noticed'
 $o=L finish 'Visi testai baigti. Gali išjungti žaidimą.' -Wait 2; Check ($o -match 'stopped: stopped: stop command' -and (L status) -match 'message=none') 'finish: last message, then a safe end'
 $r=L ready -Mods $mods; Check ($r -match 'ready=no: ' -and $r -match 'session=none' -and $r -match 'phase=unknown' -and $r -match 'still=unknown') 'ready: no session, nothing is invented' (($r -split "`n") -match 'ready=').Trim()
 Check (Fails 'No live session' {& $tool say x -Folder $live}) 'no message after the end'
 if(-not $p.HasExited){$p.WaitForExit(5000)|Out-Null}
 $r=L ready -Mods $mods; Check ($r -match 'loaded=unknown' -and $r -match 'world=unknown' -and $r -match 'ready=no: the mod is not running') 'ready: the process is gone, its old file is not believed' (($r -split "`n") -match 'ready=').Trim()
 Remove-Item "$live\state.txt"
 $p=Start-Process dotnet -ArgumentList "`"$Tests`"",'serve',"`"$live`"","`"$Work\a.png`"","`"$Work\b.png`"",'60' -PassThru -WindowStyle Hidden
 for($i=0;$i -lt 100 -and -not((Test-Path "$live\state.txt"));$i++){Start-Sleep -Milliseconds 100}
 $null=L set gi.intensity=30; $o=L stop
 Check ($o -match 'stopped: stopped: STOP file' -and (L status) -match 'gi.intensity=80' -and -not (Test-Path "$live\STOP")) 'stop restores and is confirmed'
 Check (Fails 'No live session' {& $tool shot x -Folder $live}) 'nothing is accepted after stop'
 # 0.1.5 the last message asks the owner to close the game, and the owner does so before its time is over.
 if(-not $p.HasExited){$p.WaitForExit(5000)|Out-Null}; Remove-Item "$live\state.txt"
 $p=Start-Process dotnet -ArgumentList "`"$Tests`"",'serve',"`"$live`"","`"$Work\a.png`"","`"$Work\b.png`"",'60' -PassThru -WindowStyle Hidden
 for($i=0;$i -lt 100 -and -not((Test-Path "$live\state.txt"));$i++){Start-Sleep -Milliseconds 100}
 $null=L set gi.intensity=30; [IO.File]::WriteAllText("$live\press.txt",'x'); $w=[Diagnostics.Stopwatch]::StartNew(); $o=L finish 'Visi testai baigti. Gali išjungti žaidimą.' -Wait 20
 Check ($o.Trim() -eq 'stopped: stopped: game/camera gate' -and $w.Elapsed.TotalSeconds -lt 10 -and (L status) -match 'gi.intensity=80' -and (L status) -match 'message=none') 'finish: an owner who leaves the world first ends it as well, with the starting values' $o.Trim()
}finally{ if(-not $p.HasExited){$p.Kill()} }
"TOTAL pass=$n fail=$bad"; if($bad){exit 1}
