# Run only in clean Unity Edit Mode after a verified campaign build.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$target='Assets/Scripts/ArrivalVisualSmokeTest.cs'
if(Test-Path -LiteralPath $target){throw 'Arrival visual fixture is already present; refuse overwrite.'}
$source='Docs/ArrivalVisualSmokeTest.cs.stage'
$suite='Assets/Scripts/AdventureRegressionSuite.cs'
$fixture=[IO.File]::ReadAllText((Resolve-Path $source).Path)
$p=(Resolve-Path $suite).Path;$s=[IO.File]::ReadAllText($p)
function ReplaceExact([string]$old,[string]$new){
    if(!$script:s.Contains($old)){throw "Suite anchor missing: $old"}
    if($script:s.IndexOf($old) -ne $script:s.LastIndexOf($old)){throw "Non-unique suite anchor: $old"}
    $script:s=$script:s.Replace($old,$new)
}
ReplaceExact 'static readonly Test[] CheckpointToast=' @'
static Test[] ArrivalVisualCases(bool exportOnly)
    {
        var graph=SceneMapDataLoader.Load();var reachable=graph.GetReachableDepths();
        var names=exportOnly?new[]{"ExportCatchWorks","ExportReflectionGallery","ExportHighChain","ExportLastDispatchViaduct","ExportYard","ExportEndingGranaries","ExportEndingSchool","ExportEndingWatch"}:reachable.Keys.OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        if(names.Any(n=>!reachable.ContainsKey(n)))throw new InvalidOperationException("Visual fixture targets a scene not reachable in the campaign graph.");
        return names.Select(n=>new Test(n,"Tools/Adventure QA/Capture Current Room Arrival","ARRIVAL VISUAL "+n+" SMOKE TEST",45)).ToArray();
    }
    static readonly Test[] CheckpointToast=
'@
ReplaceExact 'static Test[] Tests=>Get("Mode")=="checkpoint-toast"?' 'static Test[] Tests=>Get("Mode")=="arrivals-export"?ArrivalVisualCases(true):Get("Mode")=="arrivals-all"?ArrivalVisualCases(false):Get("Mode")=="checkpoint-toast"?'
ReplaceExact '[MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' @'
[MenuItem("Tools/Adventure QA/Capture Isolated Export Arrivals")]
    static void StartExportArrivals()=>Start("arrivals-export");
    [MenuItem("Tools/Adventure QA/Capture All Campaign Arrivals")]
    static void StartAllArrivals()=>Start("arrivals-all");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]
'@
ReplaceExact 'The individual tests use actual input with documented fixtures, not a continuous enemy-on run.' 'These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.'
$b='Backups/ArrivalVisualQA-'+(Get-Date -Format 'yyyyMMdd-HHmmss');New-Item -ItemType Directory $b|Out-Null
Copy-Item -LiteralPath $suite -Destination $b
$utf=[Text.UTF8Encoding]::new($false)
[IO.File]::WriteAllText((Join-Path (Get-Location) $target),$fixture,$utf)
[IO.File]::WriteAllText($p,$s,$utf)
Write-Output "Arrival visual fixtures and clarified report scope installed; backup $b"
