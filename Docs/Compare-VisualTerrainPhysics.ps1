param(
    [Parameter(Mandatory=$true)][string]$BeforeDirectory,
    [Parameter(Mandatory=$true)][string[]]$SceneNames,
    [ValidateRange(0,1)][int]$ExpectedAdditionalVisualMaps=1,
    [string[]]$ExpectedAdditionalPhysicsIds=@()
)
$ErrorActionPreference='Stop'
$project=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$backupRoot=(Resolve-Path -LiteralPath (Join-Path $project 'Backups')).Path
$base=if([IO.Path]::IsPathRooted($BeforeDirectory)){(Resolve-Path -LiteralPath $BeforeDirectory).Path}else{(Resolve-Path -LiteralPath (Join-Path $project $BeforeDirectory)).Path}
if(!$base.StartsWith($backupRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Comparison must read a named project backup directory.'}
$sceneRoot=(Resolve-Path -LiteralPath (Join-Path $project 'Assets/Scenes')).Path
function Blocks([string]$Path,[string]$Types){
    $serialized=[IO.File]::ReadAllText($Path).Replace("`r`n","`n")
    $records=@{}
    $pattern='(?ms)^--- !u!\d+ &(-?\d+)\n(?:'+$Types+'):\n.*?(?=^--- !u!|\z)'
    foreach($m in [regex]::Matches($serialized,$pattern)){$records[$m.Groups[1].Value]=$m.Value.TrimEnd()}
    return $records
}
function Changes($Before,$After){
    return @($Before.Keys|Where-Object{!$After.ContainsKey($_)-or ![string]::Equals($Before[$_],$After[$_],[StringComparison]::Ordinal)})
}
function Additions($Before,$After){return @($After.Keys|Where-Object{!$Before.ContainsKey($_)})}
$failures=0
$physicsTotal=0
foreach($n in $SceneNames){
    if($n -cnotmatch '^[A-Za-z0-9_-]+$'){throw "Invalid scene name: $n"}
    $old=(Resolve-Path -LiteralPath (Join-Path $base "$n.unity")).Path
    $new=(Resolve-Path -LiteralPath (Join-Path $sceneRoot "$n.unity")).Path
    if(!$old.StartsWith($base+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)-or !$new.StartsWith($sceneRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unexpected resolved path.'}
    $a=Blocks $old '\w+Collider2D|Rigidbody2D'
    $b=Blocks $new '\w+Collider2D|Rigidbody2D'
    $at=Blocks $old 'Tilemap';$bt=Blocks $new 'Tilemap'
    $physicsChanges=@(Changes $a $b);$physicsAdded=@(Additions $a $b);$tilesChanged=@(Changes $at $bt);$tilesAdded=@(Additions $at $bt)
    if($a.Count-lt 1-or $at.Count-lt 1){throw "No original physics or tilemap records in $n"}
    $allowed=(@($ExpectedAdditionalPhysicsIds|Sort-Object) -join ',') -ceq (@($physicsAdded|Sort-Object) -join ',')
    $passed=($physicsChanges.Count-eq 0-and $allowed-and $tilesChanged.Count-eq 0-and $tilesAdded.Count-eq $ExpectedAdditionalVisualMaps)
    if(!$passed){$failures++;Write-Host ("FAIL: "+$n+" changed physics IDs="+($physicsChanges-join ',')+" new physics IDs="+($physicsAdded-join ',')+" changed tilemap IDs="+($tilesChanged-join ',')+" new tilemap IDs="+($tilesAdded-join ','))}
    else{Write-Host ("PASS: "+$n+" "+$a.Count+" exact physics records; "+$at.Count+" exact original tilemaps; "+$tilesAdded.Count+" new visual map(s); "+$physicsAdded.Count+" explicitly expected new physics record(s).");$physicsTotal+=$a.Count}
}
if($failures-ne 0){throw "$failures scene comparison(s) failed."}
Write-Host "VISUAL TERRAIN PHYSICS COMPARISON PASSED: $($SceneNames.Count) scenes, $physicsTotal exact physics records."
