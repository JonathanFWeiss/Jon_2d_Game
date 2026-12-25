# Offline developer atlas built only from already-baked project geometry/audit.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$foot=Get-Content -LiteralPath Assets/Resources/RoomFootprints.json -Raw|ConvertFrom-Json
$network=Get-Content -LiteralPath Assets/Resources/SceneNetworkMap.json -Raw|ConvertFrom-Json
$audit=Get-Content -LiteralPath Docs/ROOM_GAMEPLAY_AUDIT.md
$source=Get-Content -LiteralPath Assets/Scripts/SceneMapOverlay.cs -Raw
$names=@{}
foreach($m in [regex]::Matches($source,'case "([^"]+)": return "([^"]+)";')){$names[$m.Groups[1].Value]=$m.Groups[2].Value}
$details=@{}
foreach($line in $audit){
 if($line -notmatch '^\| ' -or $line -match '^\| (Area|---)'){continue}
 $p=@(($line.Trim('|') -split '\|')|%{$_.Trim()})
 if($p.Count-ne 13){continue}
 $match=[regex]::Match($p[6],'^(\d+) \((\d+)\)$');if(!$match.Success){continue}
 $details[$p[1]]=@{region=$p[0];kind=$p[2];screens=[double]$p[4];topRuns=[int]$p[5];enemies=[int]$match.Groups[1].Value;activeEnemies=[int]$match.Groups[2].Value;gauntlet=[int]$p[7];checkpoints=[int]$p[8];movers=[int]$p[9];doors=[int]$p[10];coinComponents=[int]$p[11];review=$p[12]}
}
$seen=@{};$rooms=foreach($r in $foot.rooms){
 $n=$names[$r.scene];if(!$n){throw "No display name for $($r.scene)"}
 $a=$details[$n];if(!$a){throw "No gameplay audit row for $n"}
 if($seen.ContainsKey($r.scene)){throw "Duplicate room $($r.scene)"};$seen[$r.scene]=$true
 $r|Add-Member -NotePropertyName name -NotePropertyValue $n
 $r|Add-Member -NotePropertyName region -NotePropertyValue $a.region
 $r|Add-Member -NotePropertyName audit -NotePropertyValue $a
 $r
}
foreach($c in $network.connections){if(!$seen.ContainsKey($c.fromScene)-or !$seen.ContainsKey($c.toScene)){throw "Graph and footprints differ: $($c.fromScene) -> $($c.toScene)"}}
$packet=@{rooms=@($rooms);connections=@($network.connections);generated="Generated locally $(Get-Date -Format 'yyyy-MM-dd HH:mm')";auditDate=($audit|Where-Object{$_ -like 'Generated from enabled reachable*'}|Select -First 1)}
$json=($packet|ConvertTo-Json -Depth 24 -Compress).Replace('<','\u003c')
$template=Get-Content -LiteralPath Docs/WorldAtlas.template.html -Raw
if(([regex]::Matches($template,'__ATLAS_JSON__')).Count-ne 1){throw 'Atlas missing unique data slot'}
$html=$template.Replace('__ATLAS_JSON__',$json)
[IO.File]::WriteAllText((Join-Path (Get-Location) 'Docs/WorldAtlas.html'),$html,[Text.UTF8Encoding]::new($false))
"World atlas: $($rooms.Count) rooms, $($network.connections.Count) links, $($html.Length) characters. Docs/WorldAtlas.html"
