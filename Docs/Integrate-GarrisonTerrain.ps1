# Only after Quiet Acre geometry & build checkpoint; requires Unity Edit Mode.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$pieces=@(Get-ChildItem Docs/GarrisonTerrainArt-*.b64|Sort Name)
if($pieces.Count-ne 7){throw 'Wrong atlas piece count'}
$b64=($pieces|%{[IO.File]::ReadAllText($_.FullName).Trim()})-join ''
if($b64.Length-ne 2041444){throw 'Wrong atlas size'}
$bytes=[Convert]::FromBase64String($b64);$sha=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
if($sha-ne 'AEE262DC147CF8EE6648A742BA7BB5856EA167A611368967E388B3A9C9B45DF1'){throw 'Wrong atlas hash'}
$atlas=Join-Path (Get-Location) 'Assets/Art/GarrisonTerrainAtlas.png'
if(Test-Path -LiteralPath $atlas){throw 'Do not overwrite original atlas'}
if(!(Test-Path Assets/Scenes/GarrisonQuietAcre.unity)){throw 'Quiet Acre must be complete before regional palette'}
$backup='Backups/GarrisonTerrainAuthor-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
New-Item -ItemType Directory $backup|Out-Null
Copy-Item Assets/Scripts/SyrupTerrainAuthoring.cs,Assets/Scripts/OpeningChapterBuild.cs,Assets/Scripts/AdventureRegressionSuite.cs -Destination $backup
function ReplaceExact($path,$old,$new){$p=(Resolve-Path -LiteralPath $path).Path;$s=[IO.File]::ReadAllText($p);if(!$s.Contains($old)){throw "Missing anchor $path"};[IO.File]::WriteAllText($p,$s.Replace($old,$new),$utf)}
[IO.File]::WriteAllBytes($atlas,$bytes)
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static readonly string[] SourceTiles=' 'static readonly Palette Garrison=new Palette("Garrison","GARRISON","Assets/Art/GarrisonTerrainAtlas.png","Assets/Art/GarrisonTerrain","Original Donut Garrison terrain visuals",
        new[]{"CastleMillAnnex","CastleGarrisonBattlements","GarrisonFloodedBarracks","GarrisonRoofworks","GarrisonBellFoundry","GarrisonQuietAcre"},
        new[]{"MossTop","EarthStone","OchreCeiling","MossTopAlt"});
    static readonly string[] SourceTiles='
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static void ApplyPalette(Palette palette)' '[MenuItem("Tools/Adventure QA/Author Original Donut Garrison Terrain")]
    public static void ApplyGarrison()=>ApplyPalette(Garrison);
    static void ApplyPalette(Palette palette)'
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static bool ValidatePalette(Palette palette)' '[MenuItem("Tools/Adventure QA/Validate Original Donut Garrison Terrain")]
    static void ValidateGarrisonMenu()=>ValidateGarrisonSavedVisuals();
    public static bool ValidateGarrisonSavedVisuals()=>ValidatePalette(Garrison);
    static bool ValidatePalette(Palette palette)'
ReplaceExact 'Assets/Scripts/OpeningChapterBuild.cs' '||!SyrupTerrainAuthoring.ValidateArchiveSavedVisuals())' '||!SyrupTerrainAuthoring.ValidateArchiveSavedVisuals()||!SyrupTerrainAuthoring.ValidateGarrisonSavedVisuals())'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'static readonly Test[] QuietAcre={' 'static readonly Test[] Garrison={
        new Test("Castle6","Tools/Scene Map/Smoke Test Millhand Progression","MILLHAND PROGRESSION SMOKE TEST",130),
        new Test("CastleGarrisonBattlements","Tools/Scene Map/Smoke Test Garrison Battlements","GARRISON BATTLEMENT SMOKE TEST",260),
        new Test("CastleMillAnnex","Tools/Scene Map/Smoke Test Flooded Barracks Dry and Combat","FLOODED BARRACKS DRY COMBAT SMOKE TEST",270),
        new Test("GarrisonFloodedBarracks","Tools/Scene Map/Smoke Test Flooded Barracks Swim and Loft","FLOODED BARRACKS SWIM LOFT SMOKE TEST",270),
        new Test("GarrisonFloodedBarracks","Tools/Adventure QA/Smoke Test Roofworks Combat and Main Roofs","ROOFWORKS COMBAT MAIN ROOFS SMOKE TEST",340),
        new Test("GarrisonRoofworks","Tools/Adventure QA/Smoke Test Roofworks Ropewalk and Bridge","ROOFWORKS ROPEWALK BRIDGE SMOKE TEST",340)
    };
    static readonly Test[] QuietAcre={'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'Get("Mode")=="quiet-acre"?QuietAcre:Core;' 'Get("Mode")=="quiet-acre"?QuietAcre:Get("Mode")=="garrison"?Garrison.Concat(Recent).Concat(QuietAcre).ToArray():Core;'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' '[MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' '[MenuItem("Tools/Adventure QA/Run Isolated Garrison Regression Suite")]
    static void StartGarrison()=>Start("garrison");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]'
Write-Output "Original Garrison atlas and guarded authoring imported; backup $backup"

