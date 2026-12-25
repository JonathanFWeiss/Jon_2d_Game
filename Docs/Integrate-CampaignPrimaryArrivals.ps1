$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$path='Assets/Scripts/ArrivalVisualSmokeTest.cs'
$source=[IO.File]::ReadAllText((Resolve-Path $path))
$map=[IO.File]::ReadAllText((Resolve-Path 'Docs/CampaignPrimaryArrivalMap.cs.stage')).TrimEnd()
$pair=[regex]::Matches($map,'(?m)^\s*"([A-Za-z0-9]+)"=>"([A-Za-z0-9]+)",\s*$')
$g=Get-Content Assets/Resources/SceneNetworkMap.json -Raw|ConvertFrom-Json
if($g.startSceneName-ne 'CastleStart' -or $pair.Count-ne 69){throw 'Campaign or staged mapping changed'}
$seen=[Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
foreach($m in $pair){
    $room=$m.Groups[1].Value;$from=$m.Groups[2].Value
    if(!$seen.Add($room)-or !@($g.connections|Where-Object {$_.fromScene-ceq $from-and $_.toScene-ceq $room}).Count){throw "No unique real primary edge: $from -> $room"}
    $serialized=Get-Content "Assets/Scenes/$room.unity" -Raw
    if($serialized-notmatch ('(?m)^  entryId: '+[regex]::Escape($from+'to'+$room)+'\s*$')){throw "Missing actual entry: $from -> $room"}
}
$rooms=@($g.connections.toScene|Sort-Object -Unique)
if($rooms.Count-ne 70-or @($rooms|Where-Object {$_-ne 'CastleStart'-and !$seen.Contains($_)}).Count){throw 'Primary mapping incomplete'}
$pattern='(?ms)(        string preferred=sceneName switch\r?\n        \{\r?\n).*?(\r?\n        \};)'
if(([regex]::Matches($source,$pattern)).Count-ne 1){throw 'Expected one source switch'}
$source=[regex]::Replace($source,$pattern,{param($m)$m.Groups[1].Value+$map+$m.Groups[2].Value})
function ReplaceOne($s,$a,$b){if(([regex]::Matches($s,[regex]::Escape($a))).Count-ne 1){throw "Exact source anchor not found: $a"};$s.Replace($a,$b)}
$source=ReplaceOne $source 'entryId=expected;selectionReason="Documented primary "+(sceneName=="GarrisonEastMillRoof"?"East Mill":sceneName=="GarrisonWhiteCartRoad"?"White Cart":sceneName.StartsWith("Export",StringComparison.Ordinal)?"Export":"Siege")+" route";' 'entryId=expected;selectionReason="Documented primary route from "+preferred;'
$source=ReplaceOne $source '        else foreach(var c in incoming)' '        else if(sceneName!="CastleStart")foreach(var c in incoming)'
$source=ReplaceOne $source 'if(string.IsNullOrEmpty(entryId)&&incoming.Length>0&&entries.Length>0)' 'if(sceneName!="CastleStart"&&string.IsNullOrEmpty(entryId)&&incoming.Length>0&&entries.Length>0)'
$source=ReplaceOne $source 'if(string.IsNullOrEmpty(entryId))selectionReason="Authored default scene start";' 'if(string.IsNullOrEmpty(entryId))selectionReason=sceneName=="CastleStart"?"Actual authored new-game start":"Authored default scene start";'
$backup='Backups/CampaignPrimaryArrivals-'+(Get-Date -Format yyyyMMdd-HHmmss)
New-Item -ItemType Directory $backup|Out-Null
Copy-Item -LiteralPath $path -Destination $backup
[IO.File]::WriteAllText((Resolve-Path $path),$source)
Write-Output "All 69 actual primary entry IDs validated, first CastleStart uses authored start. Backed up $backup"