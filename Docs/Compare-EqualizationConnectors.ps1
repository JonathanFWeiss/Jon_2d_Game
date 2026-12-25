param([Parameter(Mandatory=$true)][string]$BeforeDirectory)
$ErrorActionPreference='Stop'
$project=(Resolve-Path -LiteralPath (Join-Path $PSScriptRoot '..')).Path
$backupRoot=(Resolve-Path -LiteralPath (Join-Path $project 'Backups')).Path
$base=if([IO.Path]::IsPathRooted($BeforeDirectory)){(Resolve-Path -LiteralPath $BeforeDirectory).Path}else{(Resolve-Path -LiteralPath (Join-Path $project $BeforeDirectory)).Path}
if(!$base.StartsWith($backupRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'BeforeDirectory must be a project backup.'}
function PhysicalTileCells([string]$path){
 $s=[IO.File]::ReadAllText($path).Replace([string][char]13,'')
 $records=@()
 foreach($m in [regex]::Matches($s,'(?ms)^--- !u!1839735485 &(-?\d+)\nTilemap:\n.*?(?=^--- !u!|\z)')){
  $game=[regex]::Match($m.Value,'m_GameObject: \{fileID: (-?\d+)\}').Groups[1].Value
  $go=[regex]::Match($s,('(?ms)^--- !u!1 &'+$game+'\nGameObject:\n.*?(?=^--- !u!|\z)')).Value
  if($go -match '(?m)^  m_Name: Tilemap$'){$records+=$m.Value}
 }
 if($records.Count-ne 1){throw "Expected a single physical Tilemap: $path"}
 $r=$records[0]
 $assetBlock=[regex]::Match($r,'(?ms)^  m_TileAssetArray:.*?(?=^  m_TileSpriteArray:)').Value
 $guids=@([regex]::Matches($assetBlock,'m_Data: \{fileID: 11400000, guid: (\w+), type: 2\}')|%{$_.Groups[1].Value})
 if($guids.Count-ne 2-or @($guids|Where-Object {$_ -notin @('ea1abe9a3c442444b96e3dacd5c50a9a','7555a7be5100f934d9cbaefd95e73b8a')}).Count){throw 'Unexpected original source tile type.'}
 $cells=@{}
 foreach($m in [regex]::Matches($r,'(?ms)^  - first: \{x: (-?\d+), y: (-?\d+), z: 0\}\n    second:\n.*?(?=^  - first:|^  m_\w+:|\z)')){
  $x=[int]$m.Groups[1].Value;$y=[int]$m.Groups[2].Value
  $i=[int][regex]::Match($m.Value,'m_TileIndex: (\d+)').Groups[1].Value
  $matrix=[regex]::Match($m.Value,'m_TileMatrixIndex: (\d+)').Groups[1].Value;$color=[regex]::Match($m.Value,'m_TileColorIndex: (\d+)').Groups[1].Value;$flags=[regex]::Match($m.Value,'m_AllTileFlags: (\d+)').Groups[1].Value
  $cells["$x,$y"]="$($guids[$i])|$matrix|$color|$flags"
 }
 if($cells.Count-lt 100){throw "Unexpected sparse physical map $path"}
 return $cells
}
foreach($scene in 'SyrupworksDecantingGallery','SyrupworksRailhead'){
 $old=PhysicalTileCells (Join-Path $base "$scene.unity");$new=PhysicalTileCells (Join-Path $project "Assets/Scenes/$scene.unity")
 $changes=@((@($old.Keys)+@($new.Keys)|Sort -Unique)|Where-Object{!$old.ContainsKey($_)-or !$new.ContainsKey($_)-or $old[$_] -cne $new[$_]})
 $outside=foreach($key in $changes){$xy=$key.Split(',');$x=[int]$xy[0];$y=[int]$xy[1];$allowed=if($scene-eq 'SyrupworksDecantingGallery'){$x-ge 42-and $x-le 56-and $y-ge 26-and $y-le 39}else{$x-ge 16-and $x-le 30-and $y-ge 0-and $y-le 18};if(!$allowed){$key}}
 if(@($outside).Count){throw "$scene modified physical tiles outside its allowed extension: $($outside -join ' ')"}
 "PASS $($scene): $($old.Count) -> $($new.Count) physical cells; $($changes.Count) changed only within the documented connector extension. All existing outside cells retain actual tile GUID, matrix/color index and tile flags."
}
