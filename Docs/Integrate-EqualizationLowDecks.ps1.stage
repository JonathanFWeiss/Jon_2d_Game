$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
function Replace-Once([string]$text,[string]$old,[string]$new){if(([regex]::Matches($text,[regex]::Escape($old))).Count-ne 1){throw "Missing/duplicate exact source: $old"};$text.Replace($old,$new)}
$ch=(Resolve-Path 'Assets/Scripts/SyrupEqualizationChamber.cs').Path
$test=(Resolve-Path 'Assets/Scripts/SyrupEqualizationSmokeTest.cs').Path
$suite=(Resolve-Path 'Assets/Scripts/AdventureRegressionSuite.cs').Path
$map=(Resolve-Path 'Assets/Scripts/RoomMapAtlasBaker.cs').Path
$audit=(Resolve-Path 'Assets/Scripts/RoomGameplayAudit.cs').Path
$a=[IO.File]::ReadAllText($ch);$b=[IO.File]::ReadAllText($test);$c=[IO.File]::ReadAllText($suite)
$a=Replace-Once $a '    public Transform westRim,eastRim;' @'
    public Transform westRim,eastRim;
    public MovingPlatform2D westLowDeck,eastLowDeck;
'@
$a=Replace-Once $a '        TransferProgress=Transferred?1:0;Apply();' '        TransferProgress=Transferred?1:0;Apply();'
$a=Replace-Once $a '        ApplyPool(eastWater,eastRim,eastCenter,EastSurface);' @'
        ApplyPool(eastWater,eastRim,eastCenter,EastSurface);
        SetLowDeck(westLowDeck,WestSurface);
        SetLowDeck(eastLowDeck,EastSurface);
'@
$a=Replace-Once $a '    void ApplyPool(GameObject water,Transform rim,float center,float surface)' @'
    void SetLowDeck(MovingPlatform2D deck,float surface)
    {
        if(deck==null)return;
        bool low=surface<=lowTop+1.0f;
        if(deck.gameObject.activeSelf!=low)deck.gameObject.SetActive(low);
    }
    void ApplyPool(GameObject water,Transform rim,float center,float surface)
'@
$m=Get-Content -LiteralPath 'Docs/EqualizationLowDeckTests.cs.stage' -Raw
$b=Replace-Once $b '    static IEnumerable<double> TransferAndReturn()' ($m+"`r`n    static IEnumerable<double> TransferAndReturn()")
$c=Replace-Once $c '    static readonly Test[] Equalization={' @'
    static readonly Test[] EqualizationLowDecks={
        new Test("SyrupworksEqualizationHall","Tools/Adventure QA/Smoke Test Equalization Initial Low East Recovery","EQUALIZATION LOW EAST RECOVERY SMOKE TEST",240),
        new Test("SyrupworksEqualizationHall","Tools/Adventure QA/Smoke Test Equalization Drained West Recovery","EQUALIZATION LOW WEST RECOVERY SMOKE TEST",240)
    };
    static readonly Test[] Equalization={
'@
$c=Replace-Once $c 'Get("Mode")=="equalization"?Equalization:' 'Get("Mode")=="equalization-low"?EqualizationLowDecks:Get("Mode")=="equalization"?Equalization.Concat(EqualizationLowDecks).ToArray():'
$c=Replace-Once $c '    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' @'
    [MenuItem("Tools/Adventure QA/Run Isolated Equalization Low Tank Recovery")]
    static void StartEqualizationLow()=>Start("equalization-low");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]
'@
$d=Get-Content -LiteralPath 'Docs/EqualizationLowDeckAuthoring.cs.stage' -Raw
$m=[IO.File]::ReadAllText($map)
$m=Replace-Once $m '                result.landmarks.Add(new RoomMapLandmark{kind="current",label=cx==balance.westCenter?"West settling tank":"East receiving tank",position=new Vector2(cx,(balance.bottom+balance.highTop)*.5f),requiredItem=""});' @'
                result.landmarks.Add(new RoomMapLandmark{kind="current",label=cx==balance.westCenter?"West settling tank":"East receiving tank",position=new Vector2(cx,(balance.bottom+balance.highTop)*.5f),requiredItem=""});
'@
$m=Replace-Once $m '            foreach(float cx in new[]{balance.westCenter,balance.eastCenter})' @'
            foreach(var lowDeck in new[]{balance.westLowDeck,balance.eastLowDeck})
            {
                if(lowDeck==null)continue;bool west=lowDeck==balance.westLowDeck;
                foreach(var t in new[]{lowDeck.waypoint1,lowDeck.waypoint2})if(t!=null)Mark((Vector2)t.position+Vector2.up*1.3f);
                result.landmarks.Add(new RoomMapLandmark{kind="wheel",label=west?"West low deck (after transfer)":"East low deck (before transfer)",position=lowDeck.waypoint1!=null?lowDeck.waypoint1.position:lowDeck.transform.position,requiredItem=west?SyrupEqualizationChamber.TransferItem:""});
            }
            foreach(float cx in new[]{balance.westCenter,balance.eastCenter})
'@
$g=[IO.File]::ReadAllText($audit)
$g=Replace-Once $g '        m.moving=moving.Count+All<CircularMovingPlatform2D>().Count(x=>x.gameObject.activeInHierarchy);' @'
        foreach(var balance in All<SyrupEqualizationChamber>().Where(x=>x.gameObject.activeInHierarchy))
            foreach(var lowDeck in new[]{balance.westLowDeck,balance.eastLowDeck})if(lowDeck!=null)moving.Add(lowDeck);
        m.moving=moving.Count+All<CircularMovingPlatform2D>().Count(x=>x.gameObject.activeInHierarchy);
'@
if(Test-Path -LiteralPath 'Assets/Scripts/EqualizationLowDeckAuthoring.cs'){throw 'Already integrated low recovery author.'}
$backup=Join-Path 'Backups' ('EqualizationLowDecks-'+(Get-Date -Format 'yyyyMMdd-HHmmss'))
New-Item -ItemType Directory -Path $backup|Out-Null
Copy-Item -LiteralPath $ch,$test,$suite,$map,$audit,'Assets/Scenes/SyrupworksEqualizationHall.unity' -Destination $backup
[IO.File]::WriteAllText($ch,$a,$utf);[IO.File]::WriteAllText($test,$b,$utf);[IO.File]::WriteAllText($suite,$c,$utf)
[IO.File]::WriteAllText($map,$m,$utf);[IO.File]::WriteAllText($audit,$g,$utf)
[IO.File]::WriteAllText((Join-Path (Resolve-Path Assets/Scripts).Path 'EqualizationLowDeckAuthoring.cs'),$d,$utf)
Write-Output "Low deck runtime and authoring integrated; scene not authored yet. Backup: $backup"
