# Run only after the Clean Plate source/actors are installed in a clean Unity Edit Mode, with a verified prior build.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
function Replace-Once([string]$t,[string]$old,[string]$new){if(([regex]::Matches($t,[regex]::Escape($old))).Count-ne 1){throw "Expected one source anchor: $old"};$t.Replace($old,$new)}
$incoming=@('CounterweightDeckDrive','WhiteCartRoadAuthoring','WhiteCartRoadSmokeTest')
foreach($s in $incoming){if(Test-Path -LiteralPath "Assets/Scripts/$s.cs"){throw "Refuse overwriting $s"}}
if(!(Test-Path -LiteralPath 'Assets/Scripts/CleanPlateScene.cs')){throw 'Install Clean Plate original story source before the actual road.'}
$chunks=@(Get-ChildItem Docs/WhiteCartRoadArt-*.b64|Sort Name);if($chunks.Count-ne 9){throw 'Wrong original art chunk count'}
$encoded=($chunks|%{[IO.File]::ReadAllText($_.FullName).Trim()})-join '';if($encoded.Length-ne 2640080){throw 'Wrong encoded image length'}
$bytes=[Convert]::FromBase64String($encoded);$sha=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','');if($sha-ne '6D5AA696D92641A895CC04282ABFF60AF599B0A27F6ABC08ACB6D6D3A0AB7443'){throw 'Original panorama SHA mismatch'}
$dest='Assets/Art/WhiteCartRoadBackdrop.png';if(Test-Path -LiteralPath $dest){throw 'Original road backdrop already present'}
$paths=@('Assets/Scripts/MovingPlatform2D.cs','Assets/Scripts/MarginLensReveal.cs','Assets/Scripts/RoomDoorwayPrompt.cs','Assets/Scripts/SceneMapOverlay.cs','Assets/Scripts/SyrupTerrainAuthoring.cs','Assets/Scripts/SceneMapSmokeTest.cs','Docs/Audit-FreshSaveProgression.ps1','Assets/Scripts/AdventureRegressionSuite.cs')
$updated=@{};foreach($p in $paths){$updated[$p]=[IO.File]::ReadAllText((Resolve-Path -LiteralPath $p))}
$p=$paths[0];$s=$updated[$p]
$s=Replace-Once $s '    public float speed = 2f;' @'
    public float speed = 2f;
    [Tooltip("Optional genuine two-deck counterweight governor. Null preserves existing platform behavior.")]
    public CounterweightDeckDrive pairedDrive;
'@
$s=Replace-Once $s '        CacheWaypointPositions();' @'
        if(pairedDrive!=null)
        {
            if(!pairedDrive.Ready||!pairedDrive.Owns(this)){Debug.LogError("Invalid counterweight platform assignment",this);return;}
            var start=pairedDrive.PositionFor(this);rb2d.position=start;transform.position=new Vector3(start.x,start.y,transform.position.z);return;
        }
        CacheWaypointPositions();
'@
$s=Replace-Once $s '        if (rb2d == null || speed <= 0f)' @'
        if(pairedDrive!=null)
        {
            if(rb2d==null||!pairedDrive.Ready||!pairedDrive.Owns(this))return;
            var previous=rb2d.position;var next=pairedDrive.PositionFor(this);rb2d.MovePosition(next);MovePassengers(next-previous);return;
        }
        if (rb2d == null || speed <= 0f)
'@
$updated[$p]=$s
$p=$paths[1];$s=$updated[$p]
$s=Replace-Once $s 'public static bool IsHiddenRoute(string item)=>item==SeamItem&&!PlayerData.HasInventoryItem(SeamItem);' 'public static bool IsHiddenRoute(string item)=>(item==SeamItem&&!PlayerData.HasInventoryItem(SeamItem))||((item=="WhiteCartRoadOpen"||item=="WhiteCartRoadReturn")&&!PlayerData.HasInventoryItem("WhiteCartRoadOpen"));'
$s=Replace-Once $s 'public static bool IsHiddenScene(string scene)=>scene=="ArchiveErasedAnnex"&&!PlayerData.HasInventoryItem(SeamItem);' 'public static bool IsHiddenScene(string scene)=>(scene=="ArchiveErasedAnnex"&&!PlayerData.HasInventoryItem(SeamItem))||(scene=="GarrisonWhiteCartRoad"&&!PlayerData.HasInventoryItem("WhiteCartRoadOpen"));'
$updated[$p]=$s
$p=$paths[2];$updated[$p]=Replace-Once $updated[$p] 'case "QuietAcreReturnPermit": return "Crossroads pedestrian gate";' @'
case "QuietAcreReturnPermit": return "Crossroads pedestrian gate";
               case "WhiteCartRoadOpen": return "Collector’s brass pull ring";
               case "WhiteCartRoadReturn": return "Freight Depot inspection hatch";
'@
$p=$paths[3];$s=$updated[$p];$s=Replace-Once $s 'case "GarrisonQuietAcre": return "Quiet Acre";' @'
case "GarrisonQuietAcre": return "Quiet Acre";
            case "GarrisonWhiteCartRoad": return "White Cart Road";
'@
$s=Replace-Once $s 'case "GarrisonQuietAcre": return 5;' @'
case "GarrisonQuietAcre": return 5;
                case "GarrisonWhiteCartRoad": return 6;
'@; $updated[$p]=$s
$p=$paths[4];$updated[$p]=Replace-Once $updated[$p] '"GarrisonBellFoundry","GarrisonQuietAcre"}' '"GarrisonBellFoundry","GarrisonQuietAcre","GarrisonWhiteCartRoad"}'
$p=$paths[5];$anchor='"Two earned Quiet Acre return directions and base ability Battlements entrance");';$updated[$p]=Replace-Once $updated[$p] $anchor ($anchor+@'

                    Check(graph.Connections.Count(c=>c.requiredInventoryItem=="WhiteCartRoadReturn")==2&&graph.Connections.Any(c=>c.fromScene=="GarrisonQuietAcre"&&c.toScene=="GarrisonWhiteCartRoad"&&c.requiredInventoryItem=="WhiteCartRoadOpen"),"White Cart Road has distinct hidden entry and reciprocal earned depot return");
'@)
$p=$paths[6];$s=$updated[$p];$anchor="RequireMarker 'GarrisonQuietAcre' 'grantedItem: QuietAcreReturnPermit'";$s=Replace-Once $s $anchor ($anchor+@'

RequireMarker 'GarrisonQuietAcre' 'grantedItem: WhiteCartRoadOpen'
RequireComponent 'GarrisonWhiteCartRoad' 'CounterweightDeckDrive'
RequireMarker 'GarrisonWhiteCartRoad' 'grantedItem: WhiteCartRoadReturn'
RequireMarker 'GarrisonWhiteCartRoad' 'requiredItem: FreightPermit'
RequireMarker 'GarrisonWhiteCartRoad' 'secondaryRequiredItem: Millhand'
AddRule 'GarrisonQuietAcre' 'WhiteCartRoadOpen' @('Millhand','clean-plate-road-seen','story-journal:clean-plate-under-road') 'Pull the exposed Collector ring'
AddRule 'GarrisonWhiteCartRoad' 'WhiteCartRoadReturn' @('Millhand','FreightPermit','WhiteCartRoadOpen') 'Release the actual Depot hatch only after its existing permit'
'@)
$s=Replace-Once $s "'story-journal:julian-grave-warrant'" "'story-journal:julian-grave-warrant','WhiteCartRoadOpen','WhiteCartRoadReturn'";$updated[$p]=$s
$p=$paths[7];$s=$updated[$p]
$s=Replace-Once $s '    static readonly Test[] QuietAcre={' @'
    static readonly Test[] WhiteCartRoad={
        new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test White Cart Road Entry and Lower Route","WHITE CART ENTRY LOWER RETURN SMOKE TEST",480),
        new Test("GarrisonWhiteCartRoad","Tools/Adventure QA/Smoke Test White Cart Paired Decks and Gallery","WHITE CART PAIRED GALLERY SMOKE TEST",480),
        new Test("GarrisonWhiteCartRoad","Tools/Adventure QA/Smoke Test White Cart Local Sword Combat","WHITE CART LOCAL COMBAT SMOKE TEST",150),
        new Test("GarrisonWhiteCartRoad","Tools/Adventure QA/Smoke Test White Cart West Trench Safe Rest","WHITE CART WEST TRENCH REST SMOKE TEST",150),
        new Test("GarrisonWhiteCartRoad","Tools/Adventure QA/Smoke Test White Cart East Trench Safe Rest","WHITE CART EAST TRENCH REST SMOKE TEST",150)
    };
    static readonly Test[] QuietAcre={
'@
$s=Replace-Once $s 'Get("Mode")=="quiet-acre"?QuietAcre:' 'Get("Mode")=="white-cart-road"?WhiteCartRoad:Get("Mode")=="quiet-acre"?QuietAcre:'
$s=Replace-Once $s '    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' @'
    [MenuItem("Tools/Adventure QA/Run Isolated White Cart Road Regression Suite")]
    static void StartWhiteCartRoad()=>Start("white-cart-road");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]
'@;$updated[$p]=$s
# Only now write the exact validated source changes and original panorama.
$backup=Join-Path 'Backups' ('WhiteCartRoad-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $backup|Out-Null
Copy-Item -LiteralPath ($paths+@('Assets/Scenes/GarrisonQuietAcre.unity','Assets/Scenes/Castle9.unity')) -Destination $backup
foreach($p in $paths){[IO.File]::WriteAllText((Resolve-Path -LiteralPath $p),$updated[$p],$utf)}
foreach($n in $incoming){Copy-Item -LiteralPath "Docs/$n.cs.stage" -Destination "Assets/Scripts/$n.cs"}
[IO.File]::WriteAllBytes((Join-Path (Get-Location) $dest),$bytes)
Write-Output "White Cart Road source and original art imported. Author in Unity only after Clean Plate actor authoring. Backup: $backup"
