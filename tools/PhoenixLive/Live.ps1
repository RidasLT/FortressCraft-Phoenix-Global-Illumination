<#
Phoenix Live Tuning, PC side. Reads and writes text files in one local folder. It has no network access, sends no
keys or mouse input, and sees only pictures that the game makes of its own frame.
The owner starts a session in the game: NumPad * > Diagnostics > Live Tuning ON, then close the menu.
In the game: NUM * opens the menu and pauses the session, NUM 0 releases the player, NUM 1-3 answer, NUM . closes a message.
The strip above the hotbar says what the session is doing; "ready" and "status" give the same word as phase=.

  ./Live.ps1 ready                              what is installed, loaded and running; last line ready=yes or ready=no: why
  ./Live.ps1 say 'Palauk kitos užduoties.' [-Kind info|action|success|critical]
  ./Live.ps1 ask 'Ar pasiruošei?' -Options 'Pasiruošęs','Dar ne' [-Timeout 120]    prints answer=<number>|<option>.
                                                No answer (timeout, closed, replaced, session ended) is an error, never a yes.
  ./Live.ps1 clear                              removes the message
  ./Live.ps1 still on | off                     Stay Still
  ./Live.ps1 test begin | done | cancel         TEST RUNNING and TEST COMPLETED on the strip, for a test of several commands.
                                                "done" is refused when the owner has interrupted that test.
  ./Live.ps1 finish 'Visi testai baigti.' [-Wait 15]    last message, then the session ends and restores the starting values

  ./Live.ps1 status
  ./Live.ps1 set gi.intensity=15 eye.boost=20
  ./Live.ps1 shot A-lit
  ./Live.ps1 compare eye.enabled=1 -Label B-eye -Wait 4 [-Undo] [-Free] [-Say text]   picture, change, wait, picture, measure
                                                The player stands still until it is done; -Free leaves movement on.
  ./Live.ps1 mark enter-cave
  ./Live.ps1 trace [-Session <folder>]          exposure and GPU time between the marks
  ./Live.ps1 measure a.png [b.png] [-Region x0,y0,x1,y1] [-Line x0,y0,x1,y1]     positions 0..1 from the top left
  ./Live.ps1 restore                            starting values, session goes on
  ./Live.ps1 stop                               STOP file: starting values, session ends
  -Lang en                                      English words beside the keys on the card (default lt)
#>
[CmdletBinding(PositionalBinding=$false)]
param([Parameter(Mandatory,Position=0)][ValidateSet('ready','say','ask','clear','still','test','finish','status','set','shot','compare','mark','trace','measure','restore','stop')][string]$Do,
 [Parameter(Position=1,ValueFromRemainingArguments)][string[]]$Items=@(),
 [string]$Label='compare',[double]$Wait=3,[switch]$Undo,[switch]$Free,[string]$Session,[double[]]$Region,[double[]]$Line,
 [ValidateSet('info','action','success','critical')][string]$Kind='info',[string[]]$Options=@(),[int]$Timeout=120,[string]$Say,[string]$From='CLAUDE',[ValidateSet('lt','en')][string]$Lang='lt',
 [string]$Mods="$env:LOCALAPPDATA\ProjectorGames\FortressCraftPhoenix\Mods\InferSSD.PhoenixGlobalIllumination",
 [string]$Folder="$env:USERPROFILE\AppData\LocalLow\ProjectorGames\FortressCraftPhoenix\PhoenixGlobalIllumination\live")
$ErrorActionPreference='Stop'
$inv=[Globalization.CultureInfo]::InvariantCulture
if(-not ('PhoenixLive.Meter' -as [type])){Add-Type -TypeDefinition @'
using System;
namespace PhoenixLive { public static class Meter {
 static readonly double[] Lin=Make();
 static double[] Make(){var t=new double[256];for(int i=0;i<256;i++){double v=i/255.0;t[i]=v<=.04045?v/12.92:Math.Pow((v+.055)/1.055,2.4);}return t;}
 // Rec.709 luminance of the finished picture (after exposure and tone mapping), 0..1. bgr rows, 4 bytes per pixel.
 public static double[] Luminance(byte[] p,int w,int h,int stride){var y=new double[w*h];for(int j=0;j<h;j++)for(int i=0;i<w;i++){int o=j*stride+4*i;y[j*w+i]=.0722*Lin[p[o]]+.7152*Lin[p[o+1]]+.2126*Lin[p[o+2]];}return y;}
 // mean, p5, p50, p95, share below 0.002, share above 0.95, mean relative step between neighbouring 1/64 cells
 public static double[] Stats(double[] y,int w,int h,double[] r){
  int x0=(int)(r[0]*w),y0=(int)(r[1]*h),x1=Math.Max(x0+1,(int)(r[2]*w)),y1=Math.Max(y0+1,(int)(r[3]*h));int n=(x1-x0)*(y1-y0),k=0;var s=new double[n];double sum=0;int lo=0,hi=0;
  for(int j=y0;j<y1;j++)for(int i=x0;i<x1;i++){double v=y[j*w+i];s[k++]=v;sum+=v;if(v<.002)lo++;if(v>.95)hi++;}
  Array.Sort(s);int g=16;double step=0;int c=0;var m=new double[g,g];
  for(int a=0;a<g;a++)for(int b=0;b<g;b++){double t=0;int q=0;for(int j=y0+(y1-y0)*a/g;j<y0+(y1-y0)*(a+1)/g;j++)for(int i=x0+(x1-x0)*b/g;i<x0+(x1-x0)*(b+1)/g;i++){t+=y[j*w+i];q++;}m[a,b]=q>0?t/q:0;}
  for(int a=0;a<g;a++)for(int b=0;b+1<g;b++){double u=m[a,b]+.002,v=m[a,b+1]+.002;step+=Math.Abs(Math.Log(u/v,2));u=m[b,a]+.002;v=m[b+1,a]+.002;step+=Math.Abs(Math.Log(u/v,2));c+=2;}
  return new[]{sum/n,s[(int)(.05*(n-1))],s[(int)(.5*(n-1))],s[(int)(.95*(n-1))],(double)lo/n,(double)hi/n,step/c};}
 // 16 averages along a line, each over a band 2 % of the height wide
 public static double[] Profile(double[] y,int w,int h,double[] l){var o=new double[16];int half=Math.Max(1,h/100);
  double dx=(l[2]-l[0])*w,dy=(l[3]-l[1])*h,len=Math.Sqrt(dx*dx+dy*dy);double nx=-dy/len,ny=dx/len;
  for(int k=0;k<16;k++){double t=0;int q=0;for(int a=0;a<24;a++)for(int b=-half;b<=half;b++){double f=(k+(a+.5)/24)/16;int i=(int)(l[0]*w+dx*f+nx*b),j=(int)(l[1]*h+dy*f+ny*b);if(i>=0&&j>=0&&i<w&&j<h){t+=y[j*w+i];q++;}}o[k]=q>0?t/q:0;}return o;}
}}
'@}
function State {
  # The game replaces the file twice a second, so for a moment it may be missing or incomplete.
  $f="$Folder\state.txt"; $t=''; $at=[datetime]::MinValue
  for($i=0;$i -lt 20;$i++){ if($i -ge 5 -and -not (Test-Path $f)){return $null}; try{$t=[IO.File]::ReadAllText($f);$at=[IO.File]::GetLastWriteTime($f)}catch{$t=''}; if($t -match '(?m)^end=1' -and $at.Year -gt 2000){break}; Start-Sleep -Milliseconds 50 }
  $h=[ordered]@{}; foreach($l in $t -split "`n"){$k,$v=$l.Trim() -split '=',2; if($k){$h[$k]=$v}}
  $h.age=((Get-Date)-$at).TotalSeconds; $h }
function Alive { $s=State; if(-not $s -or $s.active -ne '1' -or $s.age -gt 3){throw 'No live session. In the game: Diagnostics > Live Tuning ON, then close the menu with NUM * (or switch windows).'}; $s }
function Send([string[]]$Lines,[double]$Seconds=5) {
  $a=Alive; $id=(Get-Date).ToString('HHmmssfff',$inv); $c="$Folder\command.txt"
  if(Test-Path $c){throw 'The previous command has not been read yet.'}
  [IO.File]::WriteAllText("$c.tmp","id=$id`nsession=$($a.session)`nfrom=$From`nlang=$Lang`n"+($Lines -join "`n")+"`n"); [IO.File]::Move("$c.tmp",$c)
  $end=(Get-Date).AddSeconds($Seconds+5)
  while((Get-Date) -lt $end){ Start-Sleep -Milliseconds 100; $s=State
    if(-not $s -or $s.end -ne '1'){continue} # the game was just replacing the file
    if($s.id -eq $id -and $s.result -ne 'running'){ if($s.result -ne 'done'){throw "Game answered: $($s.result)"}; return $s }
    if($s.active -ne '1'){throw "Session ended: $($s.result)"} }
  throw 'No answer from the game in time.' }
# What is known for sure. The file mod.txt counts only while the process that wrote it is still the same one.
function Ready {
  $o=[ordered]@{game='not running';installed='not installed';loaded='unknown';world='unknown';enabled='unknown';live='unknown';session='none';phase='unknown';paused='unknown';still='unknown';lock='unknown';command='unknown';message='unknown';request='unknown';answer='unknown';last='unknown'}
  $d=Get-ChildItem $Mods -Directory -ErrorAction SilentlyContinue|Where-Object Name -match '^\d+$'|Sort-Object {[int]$_.Name}|Select-Object -Last 1
  $dll=if($d){"$($d.FullName)\plugin_InferSSD.PhoenixGlobalIllumination.dll"}; $mvid=$null
  if($dll -and (Test-Path $dll)){
    $f=[IO.File]::Open($dll,'Open','Read','ReadWrite,Delete')
    try{ $pe=[Reflection.PortableExecutable.PEReader]::new($f); $r=[Reflection.Metadata.PEReaderExtensions]::GetMetadataReader($pe); $mvid=$r.GetGuid($r.GetModuleDefinition().Mvid).ToString('N') }finally{$f.Dispose()}
    $o.installed=if((Get-Content "$($d.FullName)\mod.config" -Raw -ErrorAction SilentlyContinue) -match 'Version (\d[\w.-]*) '){$Matches[1]}else{'unknown version'} }
  $h=@{}; $file="$Folder\mod.txt"; if(Test-Path $file){foreach($l in Get-Content $file){$k,$v=$l -split '=',2;$h[$k]=$v}}
  $p=if($h.pid){Get-Process -Id ([int]$h.pid) -ErrorAction SilentlyContinue}
  if($p -and $h.end -eq '1' -and $p.StartTime -le (Get-Item $file).LastWriteTime){
    $o.game="running (process $($h.pid))"; $o.loaded=$h.version; $o.world=$h.world; $o.enabled=$h.enabled; $o.live=$h.live }
  elseif(Get-Process -Name 'FortressCraft*' -ErrorAction SilentlyContinue){$o.game='running, this mod has not reported'}
  $s=State
  if($s -and $s.active -eq '1' -and $s.age -le 3 -and $o.live -in 'active','paused'){
    $o.session=$s.session; foreach($k in 'phase','paused','still','lock','message','request','answer'){$o[$k]=$s[$k]}; $o.command=if($s.result -eq 'running'){'running'}else{'none'} }
  if($s){$o.last=$s.result}
  $same=$h.build -and $h.build -eq $mvid
  $why=if($o.loaded -eq 'unknown'){"the mod is not running ($($o.game))"}elseif($o.world -ne 'ready'){"world $($o.world)"}elseif($o.enabled -ne '1'){'Mod Enabled is OFF'}
    elseif($o.live -notin 'active','paused'){'Live Tuning is '+$o.live}elseif($o.session -eq 'none'){'the session does not answer'}elseif($o.live -eq 'paused'){'the menu is open'}
  if($o.loaded -ne 'unknown'){$o.binary=if(-not $mvid){'unknown'}elseif($same){'the loaded mod is the installed file'}else{'the loaded mod is NOT the installed file: restart the game'}}
  $o.ready=if($why){"no: $why"}else{'yes'}; $o }
function Picture([string]$Path) { # the game writes the file a moment after the frame
  for($i=0;$i -lt 150;$i++){ if(Test-Path $Path){ try{ $b=[IO.File]::ReadAllBytes($Path); if($b.Length -gt 60 -and $b[-1] -eq 0x82 -and $b[-2] -eq 0x60 -and $b[-3] -eq 0x42 -and $b[-4] -eq 0xAE){return $Path} }catch{} }; Start-Sleep -Milliseconds 100 }
  throw "Picture not finished: $Path" }
function Load([string]$Path) {
  Add-Type -AssemblyName System.Drawing
  $m=[Drawing.Bitmap]::new((Resolve-Path $Path).Path)
  try{ $d=$m.LockBits([Drawing.Rectangle]::new(0,0,$m.Width,$m.Height),'ReadOnly','Format32bppRgb'); $p=[byte[]]::new($d.Stride*$m.Height)
    [Runtime.InteropServices.Marshal]::Copy($d.Scan0,$p,0,$p.Length); $m.UnlockBits($d)
    @{w=$m.Width;h=$m.Height;y=[PhoenixLive.Meter]::Luminance($p,$m.Width,$m.Height,$d.Stride)} }finally{$m.Dispose()} }
function F($v,$n=4){([double]$v).ToString("F$n",$inv)}
function Measure-Picture([string[]]$Paths) {
  $r=if($Region){$Region}else{0,0,1,1}; $all=@()
  foreach($p in $Paths){ $i=Load $p; $s=[PhoenixLive.Meter]::Stats($i.y,$i.w,$i.h,$r); $all+=,$s
    "$(Split-Path $p -Leaf)  $($i.w)x$($i.h)  mean=$(F $s[0]) p5=$(F $s[1]) p50=$(F $s[2]) p95=$(F $s[3]) black=$(F (100*$s[4]) 1)% clipped=$(F (100*$s[5]) 1)% contrast=$(F $s[6] 3)EV/cell"
    if($Line){ $q=[PhoenixLive.Meter]::Profile($i.y,$i.w,$i.h,$Line); $down=0; for($k=1;$k -lt 16;$k++){if($q[$k] -le $q[$k-1]*1.02){$down++}}
      "  line: $(($q|ForEach-Object{F $_}) -join ' ')"
      "  falloff start to end $(F ([Math]::Log2(($q[0]+1e-5)/($q[15]+1e-5))) 2) EV, falling steps $down/15" } }
  if($all.Count -eq 2){"second / first: mean x$(F ($all[1][0]/[Math]::Max($all[0][0],1e-6)) 2), median x$(F ($all[1][2]/[Math]::Max($all[0][2],1e-6)) 2), contrast x$(F ($all[1][6]/[Math]::Max($all[0][6],1e-6)) 2)"} }
function Summary([string]$Dir) {
  $rows=Get-Content "$Dir\trace.csv" | Select-Object -Skip 1; $name='start'; $part=[Collections.Generic.List[object]]::new()
  function Out-Part { $e=@($part|Where-Object ev -ne $null); if($e.Count -lt 2){return}
    $a=$e[0];$b=$e[-1];$d=$b.ev-$a.ev; $t='steady'
    if([Math]::Abs($d) -gt .3){ $x=$e|Where-Object {[Math]::Abs($_.ev-$a.ev) -ge .1*[Math]::Abs($d)}|Select-Object -First 1; $y=$e|Where-Object {[Math]::Abs($_.ev-$a.ev) -ge .9*[Math]::Abs($d)}|Select-Object -First 1; $t="10%..90% $(F ($y.t-$x.t) 2)s" }
    $g=$part|Where-Object gpu -gt 0|Measure-Object gpu -Average
    "{0,-34} {1,6}s  EV {2} -> {3} (min {4}, max {5})  {6}  GPU {7} ms" -f $name,(F ($part[-1].t-$part[0].t) 1),(F $a.ev 2),(F $b.ev 2),(F ($e.ev|Measure-Object -Minimum).Minimum 2),(F ($e.ev|Measure-Object -Maximum).Maximum 2),$t,$(if($g.Count){F $g.Average 2}else{'-'}) }
  foreach($l in $rows){ if($l.StartsWith('# ')){Out-Part;$part.Clear();$name=$l.Substring(2);continue}
    $c=$l -split ','; if($c.Count -lt 5){continue}
    $part.Add([pscustomobject]@{t=[double]::Parse($c[0],$inv);ev=$(if($c[2]){[double]::Parse($c[2],$inv)}else{$null});gpu=[double]::Parse($c[4],$inv)}) }
  Out-Part }
function SessionDir { if($Session){return (Resolve-Path $Session).Path}; $d=Get-ChildItem $Folder -Directory -Filter 'session-*' -ErrorAction SilentlyContinue|Sort-Object Name|Select-Object -Last 1; if(-not $d){throw 'No recorded session.'}; $d.FullName }
function Shots($s,[int]$Count) { Get-ChildItem "$Folder\$($s.session)" -Filter '*.txt'|Where-Object Name -match '^\d{3}-'|Sort-Object Name|Select-Object -Last $Count|ForEach-Object {Picture ($_.FullName -replace '\.txt$','.png')} }

switch($Do){
 'ready'   { (Ready).GetEnumerator()|ForEach-Object{"$($_.Key)=$($_.Value)"} }
 'say'     { $null=Send @("say $Kind|$($Items -join ' ')"); 'shown' }
 'clear'   { $null=Send @('clear'); 'removed' }
 'still'   { if($Items.Count -ne 1 -or $Items[0] -notin 'on','off'){throw 'still on | off'}; $s=Send @("still $([int]($Items[0] -eq 'on'))"); Start-Sleep -Milliseconds 600; "still=$((State).still)  $((State).lock)" }
 'test'    { if($Items.Count -ne 1 -or $Items[0] -notin 'begin','done','cancel'){throw 'test begin | done | cancel'}; "phase=$((Send @("test $($Items[0])")).phase)" }
 'ask'     { if(-not $Options){throw 'ask text -Options a,b'}
             $s=Send @("ask $Timeout|$($Items -join ' ')|"+($Options -join '|')); $q=($s.request -split '\|')[0]; $session=$s.session; $end=(Get-Date).AddSeconds($Timeout+10); $ping=(Get-Date).AddSeconds(45)
             while($true){ Start-Sleep -Milliseconds 200; $s=State; if(-not $s -or $s.end -ne '1'){continue}
               $n,$how=$s.request -split '\|'
               if($s.session -ne $session -or $n -ne $q){throw 'No answer: another question or session took its place. This is not an approval.'}
               if($how -eq 'answered'){break}
               if($how -ne 'pending' -or $s.active -ne '1' -or $s.age -gt 5 -or (Get-Date) -gt $end){throw "No answer: $(if($how -ne 'pending'){$how}else{'the game does not respond'}). This is not an approval."}
               if((Get-Date) -gt $ping){$ping=(Get-Date).AddSeconds(45);try{$null=Send @('ping')}catch{}} }
             $null=Send @("got $q"); "answer=$(($s.answer -split '\|',2)[1])" }
 'finish'  { $t=if($PSBoundParameters.ContainsKey('Wait')){$Wait}else{15}
             try{$null=Send @("say success|$($Items -join ' ')","wait $($t.ToString($inv))",'stop') ($t+3)}catch{if("$_" -notmatch 'stopped: '){throw}} # an owner who leaves the world meanwhile has ended it as well
             "stopped: $((State).result)" }
 'status'  { $s=State; if(-not $s){'No session has run yet.'}else{ $s.age=F $s.age 1; $s.GetEnumerator()|Where-Object Key -ne 'end'|ForEach-Object{"$($_.Key)=$($_.Value)"} } }
 'set'     { if(-not $Items){throw 'set key=value ...'}; $s=Send ($Items|ForEach-Object{"set $_"}); foreach($i in $Items){$k=($i -split '=')[0];"$k = $($s[$k])"} }
 'shot'    { $s=Send (@($(if($Say){"say info|$Say"}))+@("shot $($Items[0])")); Shots $s 1 }
 'mark'    { $null=Send @("mark $($Items[0])"); 'ok' }
 'compare' { if(-not $Items){throw 'compare key=value ... -Label name'}
             $w=$Wait.ToString($inv); $lock=if($Free){@()}else{@("hold $([Math]::Min(120,$Wait+10).ToString($inv))")}
             $s=Send (@($(if($Say){"say info|$Say"}))+@($lock)+@("shot $Label-before")+($Items|ForEach-Object{"set $_"})+@("wait $w","shot $Label-after")) ($Wait+3)
             $p=@(Shots $s 2); $p; Measure-Picture $p
             if($Undo){ $b=Get-Content ($p[0] -replace '\.png$','.txt'); $back=foreach($i in $Items){$k=($i -split '=')[0]; "set $k="+(($b|Where-Object{$_.StartsWith("$k=")}) -replace '^[^=]+=(-?\d+).*','$1')}
               $back=@($back); [array]::Reverse($back); $null=Send $back; 'previous values set again' } }
 'measure' { Measure-Picture $Items }
 'trace'   { $d=SessionDir; $d; Summary $d }
 'restore' { $null=Send @('restore'); 'starting values restored' }
 'stop'    { if(-not(Test-Path $Folder)){throw 'No live folder.'}; [IO.File]::WriteAllText("$Folder\STOP",''); $end=(Get-Date).AddSeconds(5)
             do{Start-Sleep -Milliseconds 100;$s=State}while($s -and $s.active -eq '1' -and (Get-Date) -lt $end)
             if($s -and $s.active -eq '1'){throw 'The game did not confirm STOP. Press NUM * in the game.'}; Remove-Item "$Folder\STOP" -ErrorAction SilentlyContinue; "stopped: $($s.result)" }
}
