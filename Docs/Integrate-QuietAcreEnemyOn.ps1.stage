$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$test=(Resolve-Path 'Assets/Scripts/QuietAcreSmokeTest.cs').Path
$suite=(Resolve-Path 'Assets/Scripts/AdventureRegressionSuite.cs').Path
$incoming=Get-Content -LiteralPath 'Docs/QuietAcreEnemyOnMethods.cs.stage' -Raw
$a=[IO.File]::ReadAllText($test);$b=[IO.File]::ReadAllText($suite)
function Replace-Once([string]$text,[string]$old,[string]$new){
 if(([regex]::Matches($text,[regex]::Escape($old))).Count-ne 1){throw "Expected exactly one occurrence: $old"}
 return $text.Replace($old,$new)
}
if($a.Contains('static void EnemyOn()') -or $b.Contains('QuietAcreEnemyOn')){throw 'Already integrated'}
$a=Replace-Once $a '    static IEnumerable<double> LowTrail()' ($incoming+"`r`n    static IEnumerable<double> LowTrail()")
$b=Replace-Once $b '    static readonly Test[] QuietAcre={' @'
    static readonly Test[] QuietAcreEnemyOn={
        new Test("CastleGarrisonBattlements","Tools/Adventure QA/Smoke Test Quiet Acre Continuous Combat","QUIET ACRE CONTINUOUS COMBAT SMOKE TEST",430)
    };
    static readonly Test[] QuietAcre={
'@
$b=Replace-Once $b 'Get("Mode")=="quiet-acre"?QuietAcre:' 'Get("Mode")=="quiet-acre-enemy-on"?QuietAcreEnemyOn:Get("Mode")=="quiet-acre"?QuietAcre:'
$b=Replace-Once $b '    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' @'
    [MenuItem("Tools/Adventure QA/Run Isolated Quiet Acre Enemy-On Regression")]
    static void StartQuietAcreEnemyOn()=>Start("quiet-acre-enemy-on");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]
'@
# Compile/author only after verifying Unity Edit Mode, no suite is active, and
# the previous milestone is built. Stage stays in Docs until then.
$backup=Join-Path 'Backups' ('QuietAcreEnemyOn-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $backup|Out-Null
Copy-Item -LiteralPath $test,$suite -Destination $backup
$utf=[Text.UTF8Encoding]::new($false)
[IO.File]::WriteAllText($test,$a,$utf)
[IO.File]::WriteAllText($suite,$b,$utf)
Write-Output "Integrated isolated continuous enemy-on fixture; backup: $backup"
