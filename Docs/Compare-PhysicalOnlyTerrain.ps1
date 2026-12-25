param(
    [Parameter(Mandatory=$true)][string]$BeforeDirectory,
    [Parameter(Mandatory=$true)][string[]]$SceneNames
)
# For a REAPPLIED palette: existing visual Tilemaps are deliberately allowed to
# change. Every original physical Tilemap and Collider/Rigidbody must stay exact.
$ErrorActionPreference='Stop'
$project=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$backupRoot=(Resolve-Path -LiteralPath (Join-Path $project 'Backups')).Path
$base=if([IO.Path]::IsPathRooted($BeforeDirectory)){(Resolve-Path -LiteralPath $BeforeDirectory).Path}else{(Resolve-Path -LiteralPath (Join-Path $project $BeforeDirectory)).Path}
if(!$base.StartsWith($backupRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'BeforeDirectory must be a named project backup.'}
$sceneRoot=(Resolve-Path -LiteralPath (Join-Path $project 'Assets/Scenes')).Path
function Blocks([string]$serialized,[string]$types){
 $records=@{};$pattern='(?ms)^--- !u!\d+ &(-?\d+)\n(?:'+$types+'):\n.*?(?=^--- !u!|\z)'
 foreach($m in [regex]::Matches($serialized,$pattern)){$records[$m.Groups[1].Value]=$m.Value.TrimEnd()}
 return $records
}
function PhysicalMaps([string]$serialized){
 $colliders=Blocks $serialized 'TilemapCollider2D'
 $objects=@($colliders.Values|%{[regex]::Match($_,'m_GameObject: \{fileID: (-?\d+)\}').Groups[1].Value})
 $all=Blocks $serialized 'Tilemap';$physical=@{}
 foreach($id in $all.Keys){$o=[regex]::Match($all[$id],'m_GameObject: \{fileID: (-?\d+)\}').Groups[1].Value;if($o -in $objects){$physical[$id]=$all[$id]}}
 return $physical
}
function Diff($a,$b){@($a.Keys|Where-Object{!$b.ContainsKey($_)-or ![string]::Equals($a[$_],$b[$_],[StringComparison]::Ordinal)})+@($b.Keys|Where-Object{!$a.ContainsKey($_)})}
$physics=0;$maps=0
foreach($name in $SceneNames){
 if($name -cnotmatch '^[A-Za-z0-9_-]+$'){throw "Invalid scene $name"}
 $old=(Resolve-Path -LiteralPath (Join-Path $base "$name.unity")).Path;$new=(Resolve-Path -LiteralPath (Join-Path $sceneRoot "$name.unity")).Path
 if(!$old.StartsWith($base+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or !$new.StartsWith($sceneRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unexpected resolved path.'}
 $a=[IO.File]::ReadAllText($old).Replace([string][char]13,'');$b=[IO.File]::ReadAllText($new).Replace([string][char]13,'')
 $ap=Blocks $a '\w+Collider2D|Rigidbody2D';$bp=Blocks $b '\w+Collider2D|Rigidbody2D';$at=PhysicalMaps $a;$bt=PhysicalMaps $b
 if($ap.Count-lt 1-or $at.Count-lt 1){throw "No original physical terrain found in $name"}
 $changedP=@(Diff $ap $bp);$changedT=@(Diff $at $bt)
 if($changedP.Count-or $changedT.Count){throw "$name physics changed IDs: $($changedP -join ','); physical Tilemaps changed IDs: $($changedT -join ',')"}
 "PASS $($name): $($ap.Count) exact physics records, $($at.Count) exact physical Tilemap(s), visual-only maps may be updated."
 $physics+=$ap.Count;$maps+=$at.Count
}
"PHYSICAL TERRAIN COMPARISON PASSED: $($SceneNames.Count) scenes, $physics exact original physics records, $maps exact physical Tilemap records."
