param([Parameter(Mandatory=$true)][string]$RunId,[string]$RetestRunId,[switch]$WriteReport)
$ErrorActionPreference='Stop'
if($RunId -notmatch '^\d{8}-\d{6}-live-arrival-(?:candidates|retest)-[0-9a-f]+$'){throw 'Use the exact isolated candidate audit run ID.'}
if($RetestRunId -and $RetestRunId -notmatch '^\d{8}-\d{6}-live-arrival-retest-[0-9a-f]+$'){throw 'Use the exact selected retest run ID.'}
Set-Location -LiteralPath $PSScriptRoot
$runs=@($RunId);if($RetestRunId){$runs+=$RetestRunId}
$files=foreach($run in $runs){Get-ChildItem -LiteralPath . -File -Filter "QA-LiveArrivalCandidates-$run-*.md" | Sort-Object Name}
$rows=foreach($f in $files){$scene=($f.BaseName -replace '^QA-LiveArrivalCandidates-\d{8}-\d{6}-live-arrival-(?:candidates|retest)-[0-9a-f]+-','');foreach($line in (Get-Content -LiteralPath $f.FullName)){
 if($line -match '^- UNRESOLVED (?<kind>rest|entry) (?<name>.*?)(?: \(|: |$)'){[pscustomobject]@{Scene=$scene;Marker=$Matches.name;Kind=$Matches.kind;Category='Unresolved';HP='';Death='';Distance='';Evidence=$line};continue}
 if($line -match '^- (?<status>CLEAR|REVIEW) (?<kind>rest|entry) (?<name>.*?): authored \((?<ax>-?\d+\.\d+), (?<ay>-?\d+\.\d+), .*?\); actual start \((?<sx>-?\d+\.\d+), (?<sy>-?\d+\.\d+), .*?\); HP low (?<hp>\d+)/(?<max>\d+); death (?<death>True|False); max displacement (?<dist>\d+\.\d+);'){
  $m=$Matches;$x=[double]$m.ax;$y=[double]$m.ay;$sx=[double]$m.sx;$sy=[double]$m.sy;$hp=[int]$m.hp;$max=[int]$m.max;$d=[double]$m.dist
  $category=if([Math]::Abs($x-$sx) -gt 1.1 -or [Math]::Abs($y-$sy) -gt 1.5){'Wrong start - retest'}elseif($m.death -eq 'True' -or $hp -lt $max){'Actual HP loss'}elseif($m.status -eq 'CLEAR'){'Clear'}else{'Displacement - review geometry'}
  [pscustomobject]@{Scene=$scene;Marker=$m.name;Kind=$m.kind;Category=$category;HP="$hp/$max";Death=$m.death;Distance=$d;Evidence=$line}
 }
}}
if($RetestRunId){$rows=@($rows|Group-Object { $_.Scene+'|'+$_.Kind+'|'+$_.Marker }|%{$_.Group|Select-Object -Last 1})}
$counts=$rows|Group Category|Sort Name|Select Name,Count
Write-Output "Audit $RunId$(if($RetestRunId){' + '+$RetestRunId}) : $($files.Count) room reports; $($rows.Count) distinct markers recorded."
$counts|Format-Table -AutoSize|Out-String|Write-Output
$rows|Where-Object Category -ne 'Clear'|Sort Category,Scene,Marker|Select Scene,Marker,Kind,Category,HP,Death,Distance|Format-Table -AutoSize|Out-String|Write-Output
if($WriteReport){$p="QA-LiveArrivalSummary-$RunId$(if($RetestRunId){'-plus-retest'}).md";$s=@("# Live enemy-on arrival evidence summary",'',"Run $RunId$(if($RetestRunId){' plus selected retest '+$RetestRunId}); $($files.Count) room reports and $($rows.Count) distinct recorded markers.",'','Direct base-kit fixtures are an initial physical safety check, not a continuous campaign certification. Actual HP loss is counted only when the start matched the intended saved marker. Wrong-start cases require a corrected, anchored death/reload fixture; movement displacement without damage requires actual cover/platform diagnosis. No enemy or checkpoint edits are implied by this report.','')
 foreach($g in $counts){$s+="- $($g.Name): $($g.Count)"}
 foreach($cat in @('Actual HP loss','Wrong start - retest','Displacement - review geometry','Unresolved','Clear')){$s+=@('',"## $cat",'');foreach($r in ($rows|Where-Object Category -eq $cat|Sort Scene,Marker)){$s+="- $($r.Scene) — $($r.Evidence.Substring(2))"}}
 [IO.File]::WriteAllLines((Join-Path $PWD $p),$s,[Text.UTF8Encoding]::new($false));Write-Output "Saved $p"
}
