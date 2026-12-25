# Execute only after the previous Bess checkpoint is verified and Unity is idle.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$files=@('Assets/Resources/ConversationCatalog.json','Assets/Scripts/StoryJournal.cs','Assets/Scripts/SceneMapOverlay.cs','Assets/Scripts/SceneMapSmokeTest.cs','Assets/Scripts/AdventureRegressionSuite.cs','Docs/Audit-FreshSaveProgression.ps1','Assets/Scenes/Castle2.unity','Assets/Scenes/CastleGarrisonBattlements.unity','ProjectSettings/EditorBuildSettings.asset')
$backup='Backups/QuietAcre-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
if(Test-Path Assets/Scripts/QuietAcreAuthoring.cs){throw 'Refuse overwrite of existing authoring'}
if(Test-Path Assets/Scenes/GarrisonQuietAcre.unity){throw 'Refuse overwrite of existing scene'}
New-Item -ItemType Directory $backup|Out-Null
Copy-Item $files -Destination $backup
function ReplaceExact($path,$old,$new){
    $p=(Resolve-Path -LiteralPath $path).Path;$s=[IO.File]::ReadAllText($p)
    if(!$s.Contains($old)){throw "Missing expected anchor in $path"}
    [IO.File]::WriteAllText($p,$s.Replace($old,$new),$utf)
}
$pieces=@(Get-ChildItem Docs/QuietAcreArt-*.b64|Sort Name)
if($pieces.Count-ne 8){throw 'Expected 8 image chunks'}
$b64=($pieces|ForEach-Object{[IO.File]::ReadAllText($_.FullName).Trim()})-join ''
if($b64.Length-ne 2366636){throw 'Unexpected original image length'}
$bytes=[Convert]::FromBase64String($b64);$sha=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
if($sha-ne '405FC0DD5396D96E45EEA33F290804E0FA9C2A56C97935ED5A63E5CCF0643EB5'){throw 'Unexpected original source image hash'}
$atlas=Join-Path (Get-Location) 'Assets/Art/QuietAcreBackdrop.png'
if(Test-Path -LiteralPath $atlas){throw 'Will not overwrite existing artwork'}
$p=(Resolve-Path Assets/Resources/ConversationCatalog.json).Path;$s=[IO.File]::ReadAllText($p);$before=$s|ConvertFrom-Json
$trackText=[IO.File]::ReadAllText((Resolve-Path Docs/QuietAcreTrack.json.stage)).Trim();$track=$trackText|ConvertFrom-Json
if($track.id-ne 'pip-quiet-acre' -or $track.beats[0].lines.Count-ne 6 -or @($before.tracks|Where-Object id -eq 'pip-quiet-acre').Count-ne 0){throw 'New track invalid or already present'}
$changed=$s.Insert($s.LastIndexOf(']'),","+[Environment]::NewLine+$trackText+[Environment]::NewLine)
$after=$changed|ConvertFrom-Json
if($after.tracks.Count-ne $before.tracks.Count+1){throw 'Incorrect track count'}
for($i=0;$i-lt $before.tracks.Count;$i++){if(($before.tracks[$i]|ConvertTo-Json -Depth 30 -Compress)-cne ($after.tracks[$i]|ConvertTo-Json -Depth 30 -Compress)){throw 'Prior track altered'}}
[IO.File]::WriteAllText($p,$changed,$utf)
[IO.File]::WriteAllBytes($atlas,$bytes)
ReplaceExact 'Assets/Scripts/StoryJournal.cs' 'when Bess removed a brick, someone on the other side put it back.")' 'when Bess removed a brick, someone on the other side put it back."),
        new Entry("quiet-acre-missing-fallen","The empty field","Quiet Acre","Pip remembers two fallen Pancakes and can point out an arrow, but the battlefield has been cleared. There is no trace of the soldier at the end of it.")'
ReplaceExact 'Assets/Scripts/SceneMapOverlay.cs' 'case "GarrisonBellFoundry": return "Bell Foundry";' 'case "GarrisonBellFoundry": return "Bell Foundry";
            case "GarrisonQuietAcre": return "Quiet Acre";'
ReplaceExact 'Assets/Scripts/SceneMapOverlay.cs' 'case "CastleGarrisonBattlements": return 4;' 'case "CastleGarrisonBattlements": return 4;
                case "GarrisonQuietAcre": return 5;'
ReplaceExact 'Assets/Scripts/SceneMapSmokeTest.cs' 'GetReachableSceneNames().Count==6&&WorldRegionCatalog.RegionFor("Castle7")==WorldRegionCatalog.Syrupworks,"Six Garrison rooms and distinct legacy Intake region");' 'GetReachableSceneNames().Count==7&&WorldRegionCatalog.RegionFor("Castle7")==WorldRegionCatalog.Syrupworks,"Seven Garrison rooms and distinct legacy Intake region");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem=="QuietAcreReturnPermit")==2&&graph.Connections.Any(c=>c.fromScene=="CastleGarrisonBattlements"&&c.toScene=="GarrisonQuietAcre"&&string.IsNullOrEmpty(c.requiredInventoryItem)),"Two earned Quiet Acre return directions and base ability Battlements entrance");'
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "AddConversation 'Castle6' 'king-contract' 'the-employer'" "AddConversation 'Castle6' 'king-contract' 'the-employer'
AddConversation 'GarrisonQuietAcre' 'pip-quiet-acre' 'the-quiet-acre'
RequireMarker 'GarrisonQuietAcre' 'grantedItem: QuietAcreReturnPermit'
AddRule 'GarrisonQuietAcre' 'QuietAcreReturnPermit' @() 'Release genuine pedestrian gate lever without an ability'"
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "'conversation:miller-equipment:miller-wrapper:complete')" "'conversation:miller-equipment:miller-wrapper:complete','QuietAcreReturnPermit','conversation:pip-quiet-acre:the-quiet-acre:complete','story-journal:quiet-acre-missing-fallen')"
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'static readonly Test[] OpeningNarrative={' 'static readonly Test[] QuietAcre={
        new Test("CastleGarrisonBattlements","Tools/Adventure QA/Smoke Test Quiet Acre Low Route and Story","QUIET ACRE LOW STORY RETURN SMOKE TEST",475),
        new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Quiet Acre High Lookout","QUIET ACRE HIGH LOOKOUT SMOKE TEST",475),
        new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Quiet Acre Local Combat","QUIET ACRE LOCAL COMBAT SMOKE TEST",150)
    };
    static readonly Test[] OpeningNarrative={'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'Get("Mode")=="archive"?Archive:Core;' 'Get("Mode")=="archive"?Archive:Get("Mode")=="quiet-acre"?QuietAcre:Core;'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' '[MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' '[MenuItem("Tools/Adventure QA/Run Isolated Quiet Acre Regression Suite")]
    static void StartQuietAcre()=>Start("quiet-acre");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]'
Copy-Item Docs/QuietAcreAuthoring.cs.stage Assets/Scripts/QuietAcreAuthoring.cs
Copy-Item Docs/QuietAcreSmokeTest.cs.stage Assets/Scripts/QuietAcreSmokeTest.cs
Write-Output "Staged original Quiet Acre room authoring imported; backed up $backup"

