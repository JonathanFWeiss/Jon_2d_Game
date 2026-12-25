# Execute only after earlier verified regional checkpoints, Unity in Edit Mode.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$pieces=@(Get-ChildItem Docs/ExportTerrainArt-*.b64|Sort Name)
if($pieces.Count-ne 8){throw 'Wrong atlas piece count'}
$b64=($pieces|%{[IO.File]::ReadAllText($_.FullName).Trim()})-join ''
if($b64.Length-ne 2281464){throw 'Wrong atlas size'}
$bytes=[Convert]::FromBase64String($b64);$sha=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
if($sha-ne 'E756D75E98810C87A9D9F4A43206FB0DD14BD302FA597D3FD133F40283C6A13E'){throw 'Wrong atlas hash'}
$atlas=Join-Path (Get-Location) 'Assets/Art/ExportGateTerrainAtlas.png'
if(Test-Path -LiteralPath $atlas){throw 'Do not overwrite the original atlas'}
$backup='Backups/ExportTerrainAuthor-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
New-Item -ItemType Directory $backup|Out-Null
Copy-Item Assets/Scripts/SyrupTerrainAuthoring.cs,Assets/Scripts/OpeningChapterBuild.cs,Assets/Scripts/AdventureRegressionSuite.cs -Destination $backup
function ReplaceExact($path,$old,$new){$p=(Resolve-Path -LiteralPath $path).Path;$s=[IO.File]::ReadAllText($p);if(!$s.Contains($old)){throw "Missing anchor $path"};[IO.File]::WriteAllText($p,$s.Replace($old,$new),$utf)}
[IO.File]::WriteAllBytes($atlas,$bytes)
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static readonly string[] SourceTiles=' 'static readonly Palette Export=new Palette("Export","EXPORT","Assets/Art/ExportGateTerrainAtlas.png","Assets/Art/ExportGateTerrain","Original Export Gate terrain visuals",
        new[]{"ExportCatchWorks","ExportEndingGranaries","ExportEndingSchool","ExportEndingWatch","ExportHighChain","ExportLastDispatchViaduct","ExportReflectionGallery","ExportYard"},
        new[]{"GoldTop","PortalBasalt","CopperCeiling","GoldTopAlt"});
    static readonly string[] SourceTiles='
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static void ApplyPalette(Palette palette)' '[MenuItem("Tools/Adventure QA/Author Original Export Gate Terrain")]
    public static void ApplyExport()=>ApplyPalette(Export);
    static void ApplyPalette(Palette palette)'
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static bool ValidatePalette(Palette palette)' '[MenuItem("Tools/Adventure QA/Validate Original Export Gate Terrain")]
    static void ValidateExportMenu()=>ValidateExportSavedVisuals();
    public static bool ValidateExportSavedVisuals()=>ValidatePalette(Export);
    static bool ValidatePalette(Palette palette)'
$p=(Resolve-Path Assets/Scripts/OpeningChapterBuild.cs).Path;$s=[IO.File]::ReadAllText($p)
$rx=[regex]'(?m)(if\(!SyrupTerrainAuthoring\.ValidateSavedVisuals\(\).*?)(\)\{Debug\.LogError\("Build refuses stale original regional terrain visuals)'
if($rx.Matches($s).Count-ne 1-or $s.Contains('ValidateExportSavedVisuals')){throw 'Unexpected build guard'}
$s=$rx.Replace($s,'${1}||!SyrupTerrainAuthoring.ValidateExportSavedVisuals()${2}')
[IO.File]::WriteAllText($p,$s,$utf)
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'static readonly Test[] Archive={' 'static readonly Test[] Export={
        new Test("HarvestMotherKitchen","Tools/Archive/Smoke Test Export Red Handle","EXPORT RED HANDLE SMOKE TEST",270),
        new Test("ExportCatchWorks","Tools/Archive/Smoke Test Export Bank Victory","EXPORT BANK VICTORY SMOKE TEST",270),
        new Test("ExportCatchWorks","Tools/Archive/Smoke Test Export Bank Retry","EXPORT BANK RETRY SMOKE TEST",270),
        new Test("ExportCatchWorks","Tools/Archive/Smoke Test Export Reflection Bank","EXPORT REFLECTION BANK SMOKE TEST",270),
        new Test("ExportCatchWorks","Tools/Archive/Smoke Test Export Exit Beacons","EXPORT EXIT BEACONS SMOKE TEST",270),
        new Test("ExportReflectionGallery","Tools/Archive/Smoke Test Export High Chain","EXPORT HIGH CHAIN BRAKE SMOKE TEST",270),
        new Test("ExportReflectionGallery","Tools/Archive/Smoke Test Export High Chain Bell","EXPORT HIGH CHAIN BELL SMOKE TEST",270),
        new Test("ExportReflectionGallery","Tools/Archive/Smoke Test Export High Chain Kit Ninth","EXPORT HIGH CHAIN KIT NINTH SMOKE TEST",270),
        new Test("ExportReflectionGallery","Tools/Archive/Smoke Test Export High Chain Kit Waited","EXPORT HIGH CHAIN KIT WAITED SMOKE TEST",270),
        new Test("ExportHighChain","Tools/Archive/Smoke Test Yard Break Drive","EXPORT YARD SMOKE TEST",240),
        new Test("ExportHighChain","Tools/Archive/Smoke Test Yard Take Watch","EXPORT YARD SMOKE TEST",240),
        new Test("ExportHighChain","Tools/Archive/Smoke Test Yard Open Granaries","EXPORT YARD SMOKE TEST",240),
        new Test("ExportHighChain","Tools/Adventure QA/Smoke Test Last Dispatch Scan and Return","LAST DISPATCH SCAN RETURN SMOKE TEST",400),
        new Test("ExportLastDispatchViaduct","Tools/Adventure QA/Smoke Test Last Dispatch High Galleries","LAST DISPATCH HIGH GALLERIES SMOKE TEST",400),
        new Test("ExportLastDispatchViaduct","Tools/Adventure QA/Smoke Test Last Dispatch Signal Lift","LAST DISPATCH SIGNAL LIFT SMOKE TEST",400)
    };
    static readonly Test[] Archive={'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'Get("Mode")=="archive"?Archive:' 'Get("Mode")=="archive"?Archive:Get("Mode")=="export"?Export:'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' '[MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' '[MenuItem("Tools/Adventure QA/Run Isolated Export Gate Regression Suite")]
    static void StartExport()=>Start("export");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]'
Write-Output "Original Export atlas and guarded authoring imported; backup $backup"

