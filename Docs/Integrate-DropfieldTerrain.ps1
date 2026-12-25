# Execute in Unity Edit Mode after the prior verified build.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$pieces=@(Get-ChildItem Docs/DropfieldTerrainArt-*.b64|Sort Name)
if($pieces.Count-ne 8){throw 'Wrong atlas piece count'}
$b64=($pieces|%{[IO.File]::ReadAllText($_.FullName).Trim()})-join ''
if($b64.Length-ne 2100892){throw 'Wrong atlas size'}
$bytes=[Convert]::FromBase64String($b64);$sha=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
if($sha-ne '141EEBD0BD065845F9C40AAE192135DBEDEB1061225DFE5C06610BB8A6EE5E61'){throw 'Wrong atlas hash'}
$atlas=Join-Path (Get-Location) 'Assets/Art/DropfieldsTerrainAtlas.png'
if(Test-Path -LiteralPath $atlas){throw 'Do not overwrite the original atlas'}
$backup='Backups/DropfieldTerrainAuthor-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
New-Item -ItemType Directory $backup|Out-Null
Copy-Item Assets/Scripts/SyrupTerrainAuthoring.cs,Assets/Scripts/OpeningChapterBuild.cs,Assets/Scripts/AdventureRegressionSuite.cs -Destination $backup
function ReplaceExact($path,$old,$new){$p=(Resolve-Path -LiteralPath $path).Path;$s=[IO.File]::ReadAllText($p);if(!$s.Contains($old)){throw "Missing anchor $path"};[IO.File]::WriteAllText($p,$s.Replace($old,$new),$utf)}
[IO.File]::WriteAllBytes($atlas,$bytes)
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static readonly string[] SourceTiles=' 'static readonly Palette Dropfields=new Palette("Dropfields","DROPFIELDS","Assets/Art/DropfieldsTerrainAtlas.png","Assets/Art/DropfieldsTerrain","Original Pancake Dropfields terrain visuals",
        new[]{"DropfieldAirmailYards","DropfieldCrosswind","DropfieldDispatchLanding","DropfieldLiftWorks","DropfieldRoyalDispatch","DropfieldTetherSpire","DropfieldWatchPost","DropfieldWindspan"},
        new[]{"FrostTop","StormPlate","RustCeiling","FrostTopAlt"});
    static readonly string[] SourceTiles='
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static void ApplyPalette(Palette palette)' '[MenuItem("Tools/Adventure QA/Author Original Pancake Dropfields Terrain")]
    public static void ApplyDropfields()=>ApplyPalette(Dropfields);
    static void ApplyPalette(Palette palette)'
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' 'static bool ValidatePalette(Palette palette)' '[MenuItem("Tools/Adventure QA/Validate Original Pancake Dropfields Terrain")]
    static void ValidateDropfieldsMenu()=>ValidateDropfieldsSavedVisuals();
    public static bool ValidateDropfieldsSavedVisuals()=>ValidatePalette(Dropfields);
    static bool ValidatePalette(Palette palette)'
# Preserve all previous guards whether Garrison palette is already applied or not.
$p=(Resolve-Path Assets/Scripts/OpeningChapterBuild.cs).Path;$s=[IO.File]::ReadAllText($p)
$rx=[regex]'(?m)(if\(!SyrupTerrainAuthoring\.ValidateSavedVisuals\(\).*?)(\)\{Debug\.LogError\("Build refuses stale original regional terrain visuals)'
if($rx.Matches($s).Count-ne 1-or $s.Contains('ValidateDropfieldsSavedVisuals')){throw 'Unexpected build guard'}
$s=$rx.Replace($s,'${1}||!SyrupTerrainAuthoring.ValidateDropfieldsSavedVisuals()${2}')
[IO.File]::WriteAllText($p,$s,$utf)
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'static readonly Test[] Archive={' 'static readonly Test[] Dropfields={
        new Test("YeastRestOven","Tools/Room Design/Smoke Test Pancake Dropfields","DROPFIELDS SMOKE TEST",300),
        new Test("DropfieldCrosswind","Tools/Room Design/Smoke Test Dropfields Fallback","DROPFIELDS FALLBACK SMOKE TEST",200),
        new Test("DropfieldWatchPost","Tools/Room Design/Smoke Test Lift Works","LIFT WORKS SMOKE TEST",340),
        new Test("DropfieldLiftWorks","Tools/Room Design/Smoke Test Lift Works Lower Return","LIFT WORKS LOWER SMOKE TEST",180),
        new Test("DropfieldRoyalDispatch","Tools/Room Design/Smoke Test Pancake King Flight","PANCAKE KING FLIGHT SMOKE TEST",300),
        new Test("DropfieldRoyalDispatch","Tools/Room Design/Smoke Test Windspan","WINDSPAN SMOKE TEST",340),
        new Test("DropfieldWindspan","Tools/Room Design/Smoke Test Windspan Receiver","WINDSPAN RECEIVER SMOKE TEST",220),
        new Test("DropfieldWindspan","Tools/Room Design/Smoke Test Windspan Lower Return","WINDSPAN LOWER SMOKE TEST",220),
        new Test("DropfieldWatchPost","Tools/Scene Map/Smoke Test Tether Spire Combat and Lift","TETHER SPIRE COMBAT LIFT SMOKE TEST",340),
        new Test("DropfieldTetherSpire","Tools/Scene Map/Smoke Test Tether Spire Wheel and Summit","TETHER SPIRE WHEEL SUMMIT SMOKE TEST",340),
        new Test("DropfieldTetherSpire","Tools/Scene Map/Smoke Test Tether Spire Upper Section","TETHER SPIRE UPPER SECTION SMOKE TEST",340),
        new Test("DropfieldTetherSpire","Tools/Adventure QA/Smoke Test Airmail Wind and Return","AIRMAIL WIND RETURN SMOKE TEST",400),
        new Test("DropfieldAirmailYards","Tools/Adventure QA/Smoke Test Airmail Lower and Gantry","AIRMAIL LOWER GANTRY SMOKE TEST",400),
        new Test("DropfieldAirmailYards","Tools/Adventure QA/Smoke Test Airmail High Cage","AIRMAIL HIGH CAGE SMOKE TEST",400)
    };
    static readonly Test[] Archive={'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'Get("Mode")=="archive"?Archive:' 'Get("Mode")=="archive"?Archive:Get("Mode")=="dropfields"?Dropfields:'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' '[MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' '[MenuItem("Tools/Adventure QA/Run Isolated Pancake Dropfields Regression Suite")]
    static void StartDropfields()=>Start("dropfields");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]'
Write-Output "Original Dropfields atlas and guarded authoring imported; backup $backup"

