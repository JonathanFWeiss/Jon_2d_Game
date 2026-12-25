# Execute only after the Harvestworks checkpoint is built, separately from Play Mode.
# This stages map/audit changes; authoring itself is invoked through the Unity Editor.
$ErrorActionPreference='Stop'
Set-Location -LiteralPath (Join-Path $PSScriptRoot '..')
function ReplaceExact($path,$old,$new){
    $resolved=(Resolve-Path -LiteralPath $path).Path
    $s=[IO.File]::ReadAllText($resolved)
    if(!$s.Contains($old)){throw "Missing expected anchor in $path"}
    [IO.File]::WriteAllText($resolved,$s.Replace($old,$new))
}
ReplaceExact 'Assets/Scripts/SceneMapOverlay.cs' 'case "YeastCultureNursery": return "Culture Nursery";' ('case "YeastCultureNursery": return "Culture Nursery";' + "`r`n             " + 'case "YeastProofingCarousel": return "Proofing Carousel";')
ReplaceExact 'Assets/Scripts/SceneMapSmokeTest.cs' 'Check(graph.Connections.Count(c=>c.requiredInventoryItem==CultureNurseryProgress.PassageItem)==2,"Two earned nursery root hatch directions");' 'Check(graph.Connections.Count(c=>c.requiredInventoryItem==CultureNurseryProgress.PassageItem)==3&&graph.Connections.Any(c=>c.fromScene=="YeastCultureNursery"&&c.toScene=="YeastProofingCarousel"&&c.requiredInventoryItem==CultureNurseryProgress.PassageItem),"Two earned nursery root hatch directions and Carousel entrance");Check(graph.Connections.Count(c=>c.requiredInventoryItem=="YeastCarouselReturn")==2,"Two separately earned Carousel return directions");'
ReplaceExact 'Assets/Scripts/RoomMapAtlasBaker.cs' 'if(moving.HasForkRoute)' ('if(moving.gameObject.scene.name=="YeastProofingCarousel"&&moving.waypoint3!=null&&moving.waypoint4!=null&&!moving.HasForkRoute){result.landmarks.Add(new RoomMapLandmark{kind="wheel",label=moving.name,position=moving.waypoint1.position,requiredItem=""});result.landmarks.Add(new RoomMapLandmark{kind="wheel",label="Upper cradle receiver",position=moving.waypoint3.position,requiredItem=""});}' + "`r`n            if(moving.HasForkRoute)")
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "RequireComponent 'HarvestRailSwitchyard' 'HarvestMachineControl' 2" ("RequireComponent 'YeastProofingCarousel' 'HarvestMachineControl'" + "`r`n" + "RequireMarker 'YeastProofingCarousel' 'grantedItem: YeastCarouselReturn'" + "`r`n" + "RequireComponent 'HarvestRailSwitchyard' 'HarvestMachineControl' 2")
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "AddRule 'HarvestRailSwitchyard' 'HarvestSwitchyardHighRail'" ("AddRule 'YeastProofingCarousel' 'YeastCarouselReturn' @('YeastNurseryRootPassage','YeastVaultPassage') 'Ride or climb to separate carousel cellar return'" + "`r`n" + "AddRule 'HarvestRailSwitchyard' 'HarvestSwitchyardHighRail'")
ReplaceExact 'Docs/Audit-FreshSaveProgression.ps1' "@('HarvestSwitchyardHighRail','HarvestSwitchyardReturn')" "@('HarvestSwitchyardHighRail','HarvestSwitchyardReturn','YeastCarouselReturn')"
