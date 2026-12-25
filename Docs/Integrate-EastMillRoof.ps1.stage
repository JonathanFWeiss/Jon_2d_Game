# Planned original manuscript room. Run only after White Cart Road is verified,
# in clean Edit Mode; do not run without staged actual duel/watch tests.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
function Replace-Once([string]$text,[string]$old,[string]$new){if(([regex]::Matches($text,[regex]::Escape($old))).Count-ne 1){throw "Expected exact unique source: $old"};$text.Replace($old,$new)}
$art=@(
 @{prefix='EastMillRoofArt';count=11;length=3131336;hash='94D35F9DB125B5A685BBDFEB72C13048390367ACB59EC1A1548AAB1CD3DFBA6D';path='Assets/Art/EastMillRoofBackdrop.png'},
 @{prefix='BrindleWatchArt';count=7;length=1949552;hash='4ED5A3D97B6C39E54E5456268525C8B937164F94B6CA132FC6CE6FFA24517BD1';path='Assets/Art/BrindleWatch.png'}
)
foreach($a in $art){if(Test-Path -LiteralPath $a.path){throw "Asset already present: $($a.path)"};$parts=@(Get-ChildItem ("Docs/"+$a.prefix+"-*.b64")|Sort Name);if($parts.Count-ne $a.count){throw 'Original image chunk count changed'};$b64=($parts|%{[IO.File]::ReadAllText($_.FullName).Trim()})-join '';if($b64.Length-ne $a.length){throw 'Original image length changed'};$bytes=[Convert]::FromBase64String($b64);$hash=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','');if($hash-ne $a.hash){throw 'Original image hash mismatch'};$a.bytes=$bytes}
$incoming=@('BrindleDropCaptain','BrindleChalkTile','BrindleRoofWatchState','EastMillRoofAuthoring','EastMillRoofSmokeTest')
foreach($n in $incoming){if(Test-Path -LiteralPath "Assets/Scripts/$n.cs"){throw "Refuse overwriting $n"};if(!(Test-Path -LiteralPath "Docs/$n.cs.stage")){throw "Missing planned stage $n"}}
$paths=@('Assets/Resources/ConversationCatalog.json','Assets/Scripts/StoryJournal.cs','Assets/Scripts/BestiaryCatalog.cs','Assets/Scripts/BestiaryPortraitAuthoring.cs','Assets/Scripts/RoomDoorwayPrompt.cs','Assets/Scripts/SceneMapOverlay.cs','Assets/Scripts/SyrupTerrainAuthoring.cs','Docs/Audit-FreshSaveProgression.ps1','Assets/Scripts/AdventureRegressionSuite.cs')
$u=@{};foreach($p in $paths){$u[$p]=[IO.File]::ReadAllText((Resolve-Path -LiteralPath $p))}
$p=$paths[0];$s=$u[$p];$prior=$s|ConvertFrom-Json;$raw=(Get-Content Docs/BrindleRoofTracks.json.stage -Raw).Trim();$tracks=@($raw|ConvertFrom-Json);if($tracks.Count-ne 2-or $tracks[0].id-ne 'brindle-roof-duel'-or $tracks[1].id-ne 'brindle-roof-watch'){throw 'Unexpected source track identities'}
foreach($t in $tracks){if(@($prior.tracks|Where id -eq $t.id).Count){throw 'Already has original Brindle roof track'}}
$s=$s.Insert($s.LastIndexOf(']'),","+[Environment]::NewLine+$raw.Substring(1,$raw.Length-2)+[Environment]::NewLine);$after=$s|ConvertFrom-Json;if($after.tracks.Count-ne $prior.tracks.Count+2){throw 'Unexpected original dialogue track count'}
for($i=0;$i-lt $prior.tracks.Count;$i++){if(($prior.tracks[$i]|ConvertTo-Json -Depth 30 -Compress)-cne ($after.tracks[$i]|ConvertTo-Json -Depth 30 -Compress)){throw "Prior dialogue changed: $($prior.tracks[$i].id)"}};$u[$p]=$s
$p=$paths[1];$u[$p]=Replace-Once $u[$p] 'new Entry("quiet-acre-missing-fallen",' @'
new Entry("brindle-watch-timetable","Both sides of the watch","East Mill Roof","The captain’s watch carries a timetable with the same East Mill appointment on both sides. He asked Robin to clear his landing and kept count of his thirteen men."),
        new Entry("quiet-acre-missing-fallen",
'@
$p=$paths[2];$s=$u[$p];$s=Replace-Once $s '    public const string DecanterId="syrupworks-decanter";' @'
    public const string DecanterId="syrupworks-decanter";
    public const string BrindleRoofId="brindle-drop-captain";
'@
$s=Replace-Once $s '        new BestiarySpecies(DecanterId,' @'
        new BestiarySpecies(BrindleRoofId,"Captain Brindle","Donut Garrison | major duel","The captain has reserved precisely one patch of the East Mill roof. A chalk cross and its shadow announce where he will fall. Move the loose chalk before the mark locks, clear the landing, then strike his exposed guard. He keeps count of his men and yields rather than die here.",true),
        new BestiarySpecies(DecanterId,
'@
$s=Replace-Once $s '{typeof(SyrupworksDecanter),DecanterId}' '{typeof(SyrupworksDecanter),DecanterId},{typeof(BrindleDropCaptain),BrindleRoofId}'
$s=Replace-Once $s '        if(species.Id==DecanterId)return SyrupworksDecanter.CompletionKey;' @'
        if(species.Id==DecanterId)return SyrupworksDecanter.CompletionKey;
        if(species.Id==BrindleRoofId)return BrindleDropCaptain.CompletionKey;
'@;$u[$p]=$s
$p=$paths[3];$u[$p]=Replace-Once $u[$p] '(BestiaryCatalog.DecanterId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SyrupworksDecanter.png"))' @'
(BestiaryCatalog.DecanterId,AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SyrupworksDecanter.png")),
            (BestiaryCatalog.BrindleRoofId,AssetDatabase.LoadAllAssetsAtPath("Assets/Art/LateStoryCharacters.png").OfType<Sprite>().SingleOrDefault(s=>s.name=="CaptainBrindle"))
'@
$p=$paths[4];$u[$p]=Replace-Once $u[$p] 'case "WhiteCartRoadReturn": return "Freight Depot inspection hatch";' @'
case "WhiteCartRoadReturn": return "Freight Depot inspection hatch";
               case "BrindleRoofReturn": return "Brindle's watch and roof gate";
'@
$p=$paths[5];$s=$u[$p];$s=Replace-Once $s 'case "GarrisonWhiteCartRoad": return "White Cart Road";' @'
case "GarrisonWhiteCartRoad": return "White Cart Road";
            case "GarrisonEastMillRoof": return "East Mill Roof";
'@
$s=Replace-Once $s 'case "GarrisonWhiteCartRoad": return 6;' @'
case "GarrisonWhiteCartRoad": return 6;
                case "GarrisonEastMillRoof": return 7;
'@;$u[$p]=$s
$p=$paths[6];$u[$p]=Replace-Once $u[$p] '"GarrisonQuietAcre","GarrisonWhiteCartRoad"}' '"GarrisonQuietAcre","GarrisonWhiteCartRoad","GarrisonEastMillRoof"}'
$p=$paths[7];$s=$u[$p];$anchor="AddRule 'GarrisonWhiteCartRoad' 'WhiteCartRoadReturn'";if(([regex]::Matches($s,[regex]::Escape($anchor))).Count-ne 1){throw 'White Cart model must exist first'}
$line=[regex]::Match($s,"(?m)^AddRule 'GarrisonWhiteCartRoad' 'WhiteCartRoadReturn'[^\r\n]*").Value;$s=Replace-Once $s $line ($line+@'

RequireComponent 'GarrisonEastMillRoof' 'BrindleDropCaptain'
RequireComponent 'GarrisonEastMillRoof' 'BrindleChalkTile'
RequireComponent 'GarrisonEastMillRoof' 'BrindleRoofWatchState'
RequireMarker 'GarrisonEastMillRoof' 'grantedItem: BrindleRoofReturn'
AddConversation 'GarrisonEastMillRoof' 'brindle-roof-duel' 'first-chalk'
AddRule 'GarrisonEastMillRoof' 'BrindleRoofDuel' @('brindle-duel-intro') 'Win the actual committed-mark duel, captain yields alive'
AddConversation 'GarrisonEastMillRoof' 'brindle-roof-duel' 'yield'
AddConversation 'GarrisonEastMillRoof' 'brindle-roof-watch' 'terms-of-surrender'
AddRule 'GarrisonEastMillRoof' 'BrindleRoofReturn' @('Millhand','BrindleRoofDuel','story-journal:brindle-watch-timetable') 'Unbolt the independent roof return after the watch exchange'
'@)
$s=Replace-Once $s "'WhiteCartRoadOpen','WhiteCartRoadReturn'" "'WhiteCartRoadOpen','WhiteCartRoadReturn','conversation:brindle-roof-duel:first-chalk:complete','brindle-duel-intro','BrindleRoofDuel','conversation:brindle-roof-duel:yield:complete','brindle-roof-yield-heard','conversation:brindle-roof-watch:terms-of-surrender:complete','brindle-watch-returned','story-journal:brindle-watch-timetable','BrindleRoofReturn'";$u[$p]=$s
$p=$paths[8];$s=$u[$p];$s=Replace-Once $s '    static readonly Test[] QuietAcre={' @'
    static readonly Test[] EastMillRoof={
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill Brindle Duel","EAST MILL BRINDLE DUEL SMOKE TEST",480),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill Brindle Watch Courtesy","EAST MILL WATCH COURTESY SMOKE TEST",240),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill Brindle Watch Copy","EAST MILL WATCH COPY SMOKE TEST",240),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill Lower Flour Road","EAST MILL LOWER FLOUR ROAD SMOKE TEST",400),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill High Rafter Circuit","EAST MILL HIGH RAFTER CIRCUIT SMOKE TEST",480),
        new Test("CastleMillAnnex","Tools/Adventure QA/Smoke Test East Mill Annex Entry","EAST MILL ANNEX ENTRY SMOKE TEST",150),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill Local Sword Combat","EAST MILL LOCAL COMBAT SMOKE TEST",150),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill West Trough Rest","EAST MILL WEST TROUGH REST SMOKE TEST",150),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill East Trough Rest","EAST MILL EAST TROUGH REST SMOKE TEST",150)
    };
    static readonly Test[] QuietAcre={
'@
$s=Replace-Once $s 'Get("Mode")=="quiet-acre"?QuietAcre:' 'Get("Mode")=="east-mill"?EastMillRoof:Get("Mode")=="quiet-acre"?QuietAcre:'
$s=Replace-Once $s '    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' @'
    [MenuItem("Tools/Adventure QA/Run Isolated East Mill Roof Regression Suite")]
    static void StartEastMill()=>Start("east-mill");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]
'@;$u[$p]=$s
$backup=Join-Path 'Backups' ('EastMillRoof-'+(Get-Date -Format 'yyyyMMdd-HHmmss'));New-Item -ItemType Directory -Path $backup|Out-Null
Copy-Item -LiteralPath ($paths+@('Assets/Scenes/CastleMillAnnex.unity','Assets/Scenes/CastleGarrisonBattlements.unity')) -Destination $backup
foreach($p in $paths){[IO.File]::WriteAllText((Resolve-Path -LiteralPath $p),$u[$p],$utf)}
foreach($n in $incoming){Copy-Item -LiteralPath "Docs/$n.cs.stage" -Destination "Assets/Scripts/$n.cs"};foreach($a in $art){[IO.File]::WriteAllBytes((Join-Path (Get-Location) $a.path),$a.bytes)}
Write-Output "East Mill Roof original source and art imported; actual scene still requires author and verification. Backup: $backup"
