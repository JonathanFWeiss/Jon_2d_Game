# Execute in Unity Edit Mode after preceding verified regional build.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$pieces=@(Get-ChildItem Docs/SiegeTerrainArt-*.b64|Sort Name)
if($pieces.Count-ne 8){throw 'Wrong atlas piece count'}
$b64=($pieces|%{[IO.File]::ReadAllText($_.FullName).Trim()})-join ''
if($b64.Length-ne 2330272){throw 'Wrong atlas size'}
$bytes=[Convert]::FromBase64String($b64);$sha=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
if($sha-ne 'B381E3547616004C351E749EBB8DC4E9C7814B604BA09BDD1C3F2A5E86364B1E'){throw 'Wrong atlas hash'}
$atlas=Join-Path (Get-Location) 'Assets/Art/SiegeTerrainAtlas.png'
if(Test-Path -LiteralPath $atlas){throw 'Do not overwrite original atlas'}
$backup='Backups/SiegeTerrainAuthor-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
New-Item -ItemType Directory $backup|Out-Null
Copy-Item Assets/Scripts/SyrupTerrainAuthoring.cs,Assets/Scripts/OpeningChapterBuild.cs,Assets/Scripts/AdventureRegressionSuite.cs,Assets/Scripts/ArrivalVisualSmokeTest.cs -Destination $backup
function ReplaceExact($path,$old,$new){$p=(Resolve-Path -LiteralPath $path).Path;$s=[IO.File]::ReadAllText($p);if(!$s.Contains($old)){throw "Missing anchor $path"};[IO.File]::WriteAllText($p,$s.Replace($old,$new),$utf)}
[IO.File]::WriteAllBytes($atlas,$bytes)
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static readonly string[] SourceTiles=' 'static readonly Palette Siege=new Palette("Siege","SIEGE","Assets/Art/SiegeTerrainAtlas.png","Assets/Art/SiegeTerrain","Original Siege Castle terrain visuals",
        new[]{"Castle9","Castle10","Castle11","Castle12","CastleAshenParapets","CastleBrokenAqueduct"},
        new[]{"SilverTop","AshlarBody","BurgundyCeiling","SilverTopAlt"});
    static readonly string[] SourceTiles='
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static void ApplyPalette(Palette palette)' '[MenuItem("Tools/Adventure QA/Author Original Siege Castle Terrain")]
    public static void ApplySiege()=>ApplyPalette(Siege);
    static void ApplyPalette(Palette palette)'
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static bool ValidatePalette(Palette palette)' '[MenuItem("Tools/Adventure QA/Validate Original Siege Castle Terrain")]
    static void ValidateSiegeMenu()=>ValidateSiegeSavedVisuals();
    public static bool ValidateSiegeSavedVisuals()=>ValidatePalette(Siege);
    static bool ValidatePalette(Palette palette)'
$p=(Resolve-Path Assets/Scripts/OpeningChapterBuild.cs).Path;$s=[IO.File]::ReadAllText($p)
$rx=[regex]'(?m)(if\(!SyrupTerrainAuthoring\.ValidateSavedVisuals\(\).*?)(\)\{Debug\.LogError\("Build refuses stale original regional terrain visuals)'
if($rx.Matches($s).Count-ne 1-or $s.Contains('ValidateSiegeSavedVisuals')){throw 'Unexpected build guard'}
$s=$rx.Replace($s,'${1}||!SyrupTerrainAuthoring.ValidateSiegeSavedVisuals()${2}')
[IO.File]::WriteAllText($p,$s,$utf)
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'static readonly Test[] Archive={' 'static readonly Test[] Siege={
        new Test("Castle7","Tools/Scene Map/Smoke Test Freight Loop","FREIGHT LOOP SMOKE TEST",180),
        new Test("Castle9","Tools/Room Design/Smoke Test Cargo Lift","CARGO LIFT SMOKE TEST",180),
        new Test("Castle10","Tools/Opening Chapter/Smoke Test Transit Finale","TRANSIT FINALE SMOKE TEST",180),
        new Test("Castle8","Tools/Scene Map/Smoke Test Aqueduct Flood and Combat","AQUEDUCT FLOOD COMBAT SMOKE TEST",400),
        new Test("CastleBrokenAqueduct","Tools/Scene Map/Smoke Test Aqueduct Drain and High Routes","AQUEDUCT DRAIN HIGH ROUTES SMOKE TEST",400),
        new Test("Castle4","Tools/Adventure QA/Smoke Test Ashen Parapets Fall and Return","ASHEN PARAPETS FALL RETURN SMOKE TEST",430),
        new Test("CastleAshenParapets","Tools/Adventure QA/Smoke Test Ashen Parapets Scaffold Route","ASHEN PARAPETS SCAFFOLD ROUTE SMOKE TEST",430),
        new Test("CastleAshenParapets","Tools/Adventure QA/Smoke Test Ashen Parapets High Lookouts","ASHEN PARAPETS HIGH LOOKOUTS SMOKE TEST",430),
        new Test("CastleAshenParapets","Tools/Adventure QA/Smoke Test Ashen Parapets Local Combat","ASHEN PARAPETS LOCAL COMBAT SMOKE TEST",150),
        new Test("CastleAshenParapets","Tools/Adventure QA/Smoke Test Ashen Parapets Safety Hold","ASHEN PARAPETS SAFETY HOLD SMOKE TEST",150)
    };
    static readonly Test[] Archive={'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'Get("Mode")=="archive"?Archive:' 'Get("Mode")=="archive"?Archive:Get("Mode")=="siege"?Siege:'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'static Test[] ArrivalVisualCases(bool exportOnly)' 'static Test[] ArrivalVisualCases(string region)'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'var names=exportOnly?new[]{"ExportCatchWorks","ExportReflectionGallery","ExportHighChain","ExportLastDispatchViaduct","ExportYard","ExportEndingGranaries","ExportEndingSchool","ExportEndingWatch"}:reachable.Keys.OrderBy(x=>x,StringComparer.Ordinal).ToArray();' 'var names=region=="export"?new[]{"ExportCatchWorks","ExportReflectionGallery","ExportHighChain","ExportLastDispatchViaduct","ExportYard","ExportEndingGranaries","ExportEndingSchool","ExportEndingWatch"}:region=="siege"?new[]{"Castle9","Castle10","Castle11","Castle12","CastleAshenParapets","CastleBrokenAqueduct"}:reachable.Keys.OrderBy(x=>x,StringComparer.Ordinal).ToArray();'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'Get("Mode")=="arrivals-export"?ArrivalVisualCases(true):Get("Mode")=="arrivals-all"?ArrivalVisualCases(false):' 'Get("Mode")=="arrivals-export"?ArrivalVisualCases("export"):Get("Mode")=="arrivals-siege"?ArrivalVisualCases("siege"):Get("Mode")=="arrivals-all"?ArrivalVisualCases("all"):'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' '[MenuItem("Tools/Adventure QA/Capture All Campaign Arrivals")]' '[MenuItem("Tools/Adventure QA/Capture Isolated Siege Arrivals")]
    static void StartSiegeArrivals()=>Start("arrivals-siege");
    [MenuItem("Tools/Adventure QA/Capture All Campaign Arrivals")]'
ReplaceExact 'Assets/Scripts/ArrivalVisualSmokeTest.cs' '"ExportCatchWorks"=>"HarvestMotherKitchen",' '"Castle9"=>"Castle4",
            "Castle10"=>"Castle9",
            "Castle11"=>"Castle10",
            "Castle12"=>"Castle11",
            "CastleAshenParapets"=>"Castle4",
            "CastleBrokenAqueduct"=>"Castle8",
            "ExportCatchWorks"=>"HarvestMotherKitchen",'
ReplaceExact 'Assets/Scripts/ArrivalVisualSmokeTest.cs' 'Missing documented primary Export entry: ' 'Missing documented primary entry: '
ReplaceExact 'Assets/Scripts/ArrivalVisualSmokeTest.cs' 'selectionReason="Documented primary Export route";' 'selectionReason="Documented primary "+(sceneName.StartsWith("Export",StringComparison.Ordinal)?"Export":"Siege")+" route";'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' '[MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' '[MenuItem("Tools/Adventure QA/Run Isolated Siege Castle Regression Suite")]
    static void StartSiege()=>Start("siege");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]'
Write-Output "Original flat-authored Siege atlas and guarded authoring imported; backup $backup"

