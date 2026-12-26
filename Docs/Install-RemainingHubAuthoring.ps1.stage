$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$suite='Assets/Scripts/AdventureRegressionSuite.cs'
$code=[IO.File]::ReadAllText((Resolve-Path $suite))
if($code.Contains('peaceful-remaining')){throw 'Already installed; inspect current suite.'}
$names=@('DropfieldDispatchLanding','DropfieldWatchPost','HarvestInspectionOffice','HarvestServiceOutlet','HarvestFreightJunction','ArchiveErasedAnnex','ArchiveQuillCourt','ExportYard')
$cases=($names|%{'new Test("'+$_+'","Tools/Opening Chapter/Smoke Test Eight Remaining Peaceful Hubs","PEACEFUL REMAINING HUB SMOKE TEST",185)'}) -join ','
$prefix='Get("Mode")=="peaceful-remaining"?new[]{'+$cases+'}:Get("Mode")=="peaceful-remaining-adjacent"?Dropfields.Skip(2).Take(1).Concat(Harvest.Skip(3).Take(1)).Concat(Switchyard.Take(1)).Concat(Archive.Skip(1).Take(1)).Concat(Archive.Skip(4).Take(1)).Concat(Export.Skip(9).Take(3)).Concat(Core).ToArray():'
$anchor='static Test[] Tests=>'
if(!$code.Contains($anchor)){throw 'Suite case anchor changed.'}
$code=$code.Replace($anchor,$anchor+$prefix)
$menu=@'
    [MenuItem("Tools/Opening Chapter/Run Isolated Eight Remaining Peaceful Hubs")]
    static void StartEightRemainingPeacefulHubs()=>Start("peaceful-remaining");
    [MenuItem("Tools/Opening Chapter/Run Isolated Eight Hub Adjacent and Core")]
    static void StartEightHubAdjacent()=>Start("peaceful-remaining-adjacent");
'@
$anchor='    [MenuItem("Tools/Opening Chapter/Run Isolated Four Peaceful Hubs")]'
if(!$code.Contains($anchor)){throw 'Suite menu anchor changed.'}
$code=$code.Replace($anchor,$menu+"`n"+$anchor)
$backup='Backups/RemainingHubAuthoring-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
New-Item -ItemType Directory -Path $backup|Out-Null
Copy-Item -LiteralPath $suite -Destination (Join-Path $backup 'AdventureRegressionSuite.cs')
foreach($name in @('PeacefulRemainingHubAuthoring','RemainingHubResidentSpriteAuthoring','PeacefulRemainingHubSmokeTest')){
 if(Test-Path "Assets/Scripts/$name.cs"){throw "Source already installed: $name"}
 Copy-Item -LiteralPath "Docs/$name.cs.stage" -Destination "Assets/Scripts/$name.cs"
}
[IO.File]::WriteAllText((Resolve-Path $suite),$code,$utf)
Write-Output "Installed eight remaining hub scene and sprite authoring scripts plus actual-input suites ($backup)."
