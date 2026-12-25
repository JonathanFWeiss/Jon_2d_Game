# Execute after earlier verified checkpoint and only in clean Unity Edit Mode.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
$utf=[Text.UTF8Encoding]::new($false)
$files=@('Assets/Scripts/SceneMapOverlay.cs','Assets/Scripts/SceneMapSmokeTest.cs','Assets/Scripts/RoomMapAtlasBaker.cs','Assets/Scripts/AdventureRegressionSuite.cs','Assets/Scripts/SyrupTerrainAuthoring.cs','Docs/Audit-FreshSaveProgression.ps1','Assets/Scenes/SyrupworksDecantingGallery.unity','Assets/Scenes/SyrupworksRailhead.unity','ProjectSettings/EditorBuildSettings.asset')
$backup='Backups/SyrupEqualization-'+(Get-Date -Format 'yyyyMMdd-HHmmss')
foreach($f in @('Assets/Scripts/SyrupEqualizationChamber.cs','Assets/Scripts/SyrupEqualizationAuthoring.cs','Assets/Scripts/SyrupEqualizationSmokeTest.cs','Assets/Scenes/SyrupworksEqualizationHall.unity','Assets/Art/SyrupEqualizationBackdrop.png')){if(Test-Path -LiteralPath $f){throw "Do not overwrite $f"}}
$pieces=@(Get-ChildItem Docs/EqualizationArt-*.b64|Sort Name)
if($pieces.Count-ne 8){throw 'Wrong backdrop piece count'}
$b64=($pieces|%{[IO.File]::ReadAllText($_.FullName).Trim()})-join ''
if($b64.Length-ne 2321812){throw 'Wrong backdrop size'}
$bytes=[Convert]::FromBase64String($b64);$sha=[BitConverter]::ToString([Security.Cryptography.SHA256]::Create().ComputeHash($bytes)).Replace('-','')
if($sha-ne 'B035FBD0716B815046CD2897E920F14EC23B19F6D6D077F498553E9492EF33D3'){throw 'Wrong backdrop hash'}
New-Item -ItemType Directory $backup|Out-Null
Copy-Item $files -Destination $backup
function ReplaceExact($path,$old,$new){$p=(Resolve-Path -LiteralPath $path).Path;$s=[IO.File]::ReadAllText($p);if(([regex]::Matches($s,[regex]::Escape($old))).Count-ne 1){throw "Expected unique anchor in $path"};[IO.File]::WriteAllText($p,$s.Replace($old,$new),$utf)}
ReplaceExact 'Assets/Scripts/SceneMapOverlay.cs' 'case "SyrupworksDecantingGallery": return "Decanting Gallery";' 'case "SyrupworksDecantingGallery": return "Decanting Gallery";
            case "SyrupworksEqualizationHall": return "Equalization Hall";'
ReplaceExact 'Assets/Scripts/SyrupTerrainAuthoring.cs' '"SyrupworksDecantingGallery"},' '"SyrupworksDecantingGallery","SyrupworksEqualizationHall"},'
ReplaceExact 'Assets/Scripts/RoomMapAtlasBaker.cs' 'foreach(var air in All<FermentationUpdraft>().Where(x=>x.gameObject.activeInHierarchy))' 'foreach(var balance in All<SyrupEqualizationChamber>().Where(x=>x.gameObject.activeInHierarchy))
        {
            foreach(float cx in new[]{balance.westCenter,balance.eastCenter})
            {
                for(float x=cx-balance.width*.5f+.1f;x<cx+balance.width*.5f;x+=2)
                    for(float y=balance.bottom+.1f;y<balance.highTop;y+=2)Mark(new Vector2(x,y));
                result.landmarks.Add(new RoomMapLandmark{kind="current",label=cx==balance.westCenter?"West settling tank":"East receiving tank",position=new Vector2(cx,(balance.bottom+balance.highTop)*.5f),requiredItem=""});
            }
        }
        foreach(var air in All<FermentationUpdraft>().Where(x=>x.gameObject.activeInHierarchy))'
ReplaceExact 'Assets/Scripts/SceneMapSmokeTest.cs' 'Check(graph.Connections.Count(c=>c.requiredInventoryItem==SyrupworksDecanter.PassageItem)==2,"Two earned Decanter return directions");' 'Check(graph.Connections.Count(c=>c.requiredInventoryItem==SyrupworksDecanter.PassageItem)==2,"Two earned Decanter return directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==SyrupEqualizationChamber.PassageItem)==2&&graph.Connections.Any(c=>c.fromScene=="SyrupworksDecantingGallery"&&c.toScene=="SyrupworksEqualizationHall"&&c.requiredInventoryItem=="SyrupDecanterBasinFilled"),"Two earned Equalization return directions and actual prior basin branch");'
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "RequireComponent 'SyrupworksDecantingGallery' 'DecantingRefillValve'" "RequireComponent 'SyrupworksDecantingGallery' 'DecantingRefillValve'
RequireComponent 'SyrupworksEqualizationHall' 'SyrupEqualizationChamber'
RequireComponent 'SyrupworksEqualizationHall' 'HarvestMachineControl' 2
RequireMarker 'SyrupworksEqualizationHall' 'grantedItem: SyrupEqualizationTransfer'
RequireMarker 'SyrupworksEqualizationHall' 'grantedItem: SyrupEqualizationReturn'
RequireMarker 'SyrupworksEqualizationHall' 'requiredItem: SyrupEqualizationStable'
RequireMarker 'SyrupworksEqualizationHall' 'secondaryRequiredItem: SyrupEqualizationTransfer'"
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "AddRule 'SyrupworksDecantingGallery' 'SyrupDecanterBasinFilled' @('SyrupDecanterReturn','Millhand') 'Refill the outer settling basin'" "AddRule 'SyrupworksDecantingGallery' 'SyrupDecanterBasinFilled' @('SyrupDecanterReturn','Millhand') 'Refill the outer settling basin'
AddRule 'SyrupworksEqualizationHall' 'SyrupEqualizationTransfer' @('Millhand') 'Actually operate shared balance manifold'
AddRule 'SyrupworksEqualizationHall' 'SyrupEqualizationStable' @('SyrupEqualizationTransfer') 'Allow both real tanks to reach settled conserved physical heights'
AddRule 'SyrupworksEqualizationHall' 'SyrupEqualizationReturn' @('SyrupEqualizationStable','SyrupEqualizationTransfer') 'Actually release separate summit return'"
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "'story-journal:quiet-acre-missing-fallen')" "'story-journal:quiet-acre-missing-fallen','SyrupEqualizationTransfer','SyrupEqualizationStable','SyrupEqualizationReturn')"
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'static readonly Test[] QuietAcre={' 'static readonly Test[] Equalization={
        new Test("SyrupworksDecantingGallery","Tools/Adventure QA/Smoke Test Equalization Transfer and Return","EQUALIZATION TRANSFER RETURN SMOKE TEST",480),
        new Test("SyrupworksEqualizationHall","Tools/Adventure QA/Smoke Test Equalization Wet Routes","EQUALIZATION WET ROUTES SMOKE TEST",480),
        new Test("SyrupworksEqualizationHall","Tools/Adventure QA/Smoke Test Equalization Recovery and Combat","EQUALIZATION RECOVERY COMBAT SMOKE TEST",480)
    };
    static readonly Test[] QuietAcre={'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' 'Get("Mode")=="quiet-acre"?QuietAcre:' 'Get("Mode")=="equalization"?Equalization:Get("Mode")=="quiet-acre"?QuietAcre:'
ReplaceExact 'Assets/Scripts/AdventureRegressionSuite.cs' '[MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]' '[MenuItem("Tools/Adventure QA/Run Isolated Equalization Regression Suite")]
    static void StartEqualization()=>Start("equalization");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]'
[IO.File]::WriteAllBytes((Join-Path (Get-Location) 'Assets/Art/SyrupEqualizationBackdrop.png'),$bytes)
Copy-Item Docs/SyrupEqualizationChamber.cs.stage Assets/Scripts/SyrupEqualizationChamber.cs
Copy-Item Docs/SyrupEqualizationAuthoring.cs.stage Assets/Scripts/SyrupEqualizationAuthoring.cs
Copy-Item Docs/SyrupEqualizationSmokeTest.cs.stage Assets/Scripts/SyrupEqualizationSmokeTest.cs
Write-Output "Staged original Equalization room scripts imported; backup $backup. Author scene and refresh Syrupworks visual palette before build."
