param([switch]$WriteReport)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$graph = Get-Content -LiteralPath (Join-Path $root 'Assets/Resources/SceneNetworkMap.json') -Raw | ConvertFrom-Json
$catalog = Get-Content -LiteralPath (Join-Path $root 'Assets/Resources/ConversationCatalog.json') -Raw | ConvertFrom-Json
$rules = [System.Collections.Generic.List[object]]::new()
$authoredChecks = [System.Collections.Generic.List[string]]::new()
$sceneText = @{}
function SceneText($scene) {
    if (!$sceneText.ContainsKey($scene)) {
        $sceneText[$scene] = Get-Content -LiteralPath (Join-Path $root "Assets/Scenes/$scene.unity") -Raw
    }
    return $sceneText[$scene]
}
function AddRule($scene, $grant, [string[]]$need = @(), $action = '', [string[]]$excluded = @()) {
    if (!$grant) { throw "Blank progression reward in $scene" }
    [void]$rules.Add([pscustomobject]@{Scene=$scene; Grant=$grant; Need=@($need | Where-Object { $_ }); Excluded=@($excluded | Where-Object { $_ }); Action=$action})
}
function RequireMarker($scene, $marker) {
    if (!(SceneText $scene).Contains($marker)) { throw "Missing authored marker '$marker' in $scene" }
    [void]$authoredChecks.Add("Authored $scene contains $marker")
}
function RequireComponent($scene, $script, [int]$count=1) {
    $meta = Get-Content -LiteralPath (Join-Path $root "Assets/Scripts/$script.cs.meta") -Raw
    $guid = [regex]::Match($meta,'(?m)^guid: (\w+)').Groups[1].Value
    if (!$guid) { throw "Missing GUID for $script" }
    $actual = [regex]::Matches((SceneText $scene),"guid: $guid, type: 3").Count
    if ($actual -ne $count) { throw "Expected $count $script component(s) in $scene, found $actual" }
    [void]$authoredChecks.Add("$scene has $actual authored $script component(s)")
}
function AddConversation($scene, $trackId, $beatId, [string[]]$extra = @(), [string[]]$excluded = @()) {
    RequireMarker $scene "conversationId: $trackId"
    $track = @($catalog.tracks | Where-Object id -CEQ $trackId)
    if ($track.Count -ne 1) { throw "Missing or duplicate conversation track $trackId" }
    $beat = @($track[0].beats | Where-Object id -CEQ $beatId)
    if ($beat.Count -ne 1) { throw "Missing or duplicate conversation beat $trackId/$beatId" }
    $b = $beat[0]
    if ($b.minimumFlagCount -gt 0 -or ($b.excludedFlag -and $excluded -cnotcontains $b.excludedFlag)) { throw "Audit must explicitly model conditional beat $trackId/$beatId" }
    $needed = @($extra) + @($b.requiredItem) + @($b.requiredItems) + @($b.requiredFlag) + @($b.requiredFlags)
    if ($b.requiredGauntlet) { $needed += "gauntlet:$($b.requiredGauntlet)" }
    $complete = "conversation:${trackId}:${beatId}:complete"
    AddRule $scene $complete $needed "Complete $trackId / $beatId" $excluded
    if ($b.grantItem) { AddRule $scene $b.grantItem @($complete) 'Inventory reward from conversation' }
    if ($b.grantFlag) { AddRule $scene $b.grantFlag @($complete) 'Flag from conversation' }
    if ($b.grantClue) { AddRule $scene "story-journal:$($b.grantClue)" @($complete) "Evidence from conversation" }
}

# Explicit gameplay actions, NOT automatic grants on scene arrival. These assumptions
# describe verified existing mechanics (bosses, pickups, controls and rescue tests).
# Conversations below read their actual catalog prerequisites and authored actor IDs.
RequireComponent 'Castle3' 'DashPickup'
RequireComponent 'CastleStart' 'WallJumpPickup'
RequireComponent 'YeastStarterVault' 'DoubleJumpPickup'
RequireMarker 'CastleStart' 'Opening movement instruction signs'
RequireMarker 'Castle3' 'First Stack rest before duel'
RequireComponent 'Castle9' 'FreightPermitTerminal'
RequireComponent 'Castle11' 'TransitSealPickup'
RequireComponent 'SyrupworksPressureLock' 'SyrupworksSluiceControl'
RequireComponent 'SyrupworksPumpHall' 'PressureRegulator'
RequireComponent 'SyrupworksCounterflowReservoir' 'SwimmingFlowField' 3
RequireComponent 'SyrupworksCounterflowReservoir' 'HarvestMachineControl' 2
RequireMarker 'SyrupworksCounterflowReservoir' 'grantedItem: SyrupReservoirReversed'
RequireMarker 'SyrupworksCounterflowReservoir' 'grantedItem: SyrupReservoirPassage'
RequireMarker 'SyrupworksCounterflowReservoir' 'secondaryRequiredItem: SyrupReservoirReversed'
RequireComponent 'YeastStarterVault' 'SourdoughKeeper'
RequireComponent 'DropfieldRoyalDispatch' 'SecondWindPickup'
RequireComponent 'DropfieldWindspan' 'WindspanBurstReceiver'
RequireComponent 'DropfieldWindspan' 'WindspanReturnControl'
RequireComponent 'DropfieldTetherSpire' 'TetherSpireProgress'
RequireComponent 'DropfieldTetherSpire' 'HarvestMachineControl'
RequireComponent 'HarvestRejectFoundry' 'HarvestReclaimer'
RequireComponent 'ArchiveSealedBindery' 'ArchiveRedactor'
RequireComponent 'GarrisonRoofworks' 'RoofworksDrawbridge'
RequireComponent 'GarrisonBellFoundry' 'GarrisonBellwright'
RequireComponent 'GarrisonBellFoundry' 'BellwrightTuningPeg' 2
RequireComponent 'YeastFermentationChimneys' 'FermentationUpdraft' 2
RequireComponent 'YeastFermentationChimneys' 'FermentationSummitLatch'
RequireMarker 'YeastFermentationChimneys' 'grantedRouteItem: YeastChimneysEastVent'
RequireComponent 'DropfieldAirmailYards' 'WindGustField' 2
RequireComponent 'DropfieldAirmailYards' 'AirmailGantryLatch'
RequireMarker 'DropfieldAirmailYards' 'grantedItem: AirmailVaneReversed'
RequireMarker 'DropfieldAirmailYards' 'grantedItem: AirmailReturnPermit'
RequireComponent 'ArchivePalimpsestStacks' 'PalimpsestShutter' 2
RequireMarker 'ArchivePalimpsestStacks' 'stampItem: PalimpsestWestRegister'
RequireMarker 'ArchivePalimpsestStacks' 'stampItem: PalimpsestEastRegister'
RequireMarker 'ArchivePalimpsestStacks' 'grantedItem: PalimpsestReturnPermit'
RequireComponent 'DropfieldLiftWorks' 'KitCharacterArc'
RequireComponent 'HarvestSortingGallery' 'KitCharacterArc'
RequireComponent 'SyrupworksDecantingGallery' 'SyrupworksDecanter'
RequireComponent 'SyrupworksDecantingGallery' 'SyrupTideChamber' 2
RequireComponent 'SyrupworksDecantingGallery' 'DecantingRefillValve'
RequireComponent 'SyrupworksEqualizationHall' 'SyrupEqualizationChamber'
RequireComponent 'SyrupworksEqualizationHall' 'HarvestMachineControl' 2
RequireMarker 'SyrupworksEqualizationHall' 'grantedItem: SyrupEqualizationTransfer'
RequireMarker 'SyrupworksEqualizationHall' 'grantedItem: SyrupEqualizationReturn'
RequireMarker 'SyrupworksEqualizationHall' 'requiredItem: SyrupEqualizationStable'
RequireMarker 'SyrupworksEqualizationHall' 'secondaryRequiredItem: SyrupEqualizationTransfer'
RequireComponent 'YeastCultureNursery' 'CultureSpringBud' 6
RequireComponent 'YeastCultureNursery' 'CultureNurseryLatch'
RequireMarker 'YeastCultureNursery' 'stableId: nursery-one'
RequireMarker 'YeastCultureNursery' 'stableId: nursery-two'
RequireMarker 'YeastCultureNursery' 'stableId: nursery-three'
RequireComponent 'GarrisonRoofworks' 'GarrisonBelfryTicker' 4
RequireMarker 'GarrisonRoofworks' 'grantedItem: GarrisonRoofworksBridge'
RequireMarker 'GarrisonRoofworks' 'grantedItem: GarrisonRoofworksReturn'
RequireMarker 'GarrisonRoofworks' 'requiredItem: GarrisonRoofworksBridge'
RequireComponent 'CastleBrokenAqueduct' 'CastleAqueductDrain'
RequireComponent 'CastleBrokenAqueduct' 'CastleSluiceShell' 2
RequireComponent 'CastleBrokenAqueduct' 'HarvestMachineControl' 2
RequireMarker 'CastleBrokenAqueduct' 'grantedItem: AqueductDrained'
RequireMarker 'CastleBrokenAqueduct' 'grantedItem: AqueductReturnPermit'
RequireMarker 'CastleBrokenAqueduct' 'requiredItem: AqueductDrained'
RequireMarker 'DropfieldTetherSpire' 'grantedItem: TetherSpireReturn'
RequireMarker 'DropfieldTetherSpire' 'requiredItem: TetherSpireBurst'
RequireMarker 'DropfieldTetherSpire' 'secondaryRequiredItem: SecondWind'
RequireComponent 'ArchiveSpecialCollections' 'MarginLensPickup'
RequireComponent 'ArchiveSpecialCollections' 'MarginLensReveal'
RequireComponent 'ArchiveIndexVault' 'ArchiveIndexMarker' 3
RequireComponent 'ArchiveIndexVault' 'HarvestMachineControl'
RequireComponent 'HarvestStampingGallery' 'HarvestMachineControl'
RequireComponent 'HarvestServiceOutlet' 'HarvestMachineControl'
RequireComponent 'HarvestFreightJunction' 'HarvestMachineControl'
RequireComponent 'HarvestSortingGallery' 'HarvestMachineControl'
RequireComponent 'GarrisonFloodedBarracks' 'HarvestMachineControl'
RequireComponent 'YeastSporeHollows' 'HarvestMachineControl'
RequireComponent 'ExportCatchWorks' 'ExportRescueBank'
RequireComponent 'ExportReflectionGallery' 'ExportReflectionPanel' 6
RequireComponent 'ExportReflectionGallery' 'ExportRescueBank'
RequireComponent 'ExportHighChain' 'ExportHighChainControl'
RequireComponent 'ExportHighChain' 'ExportBrakeTarget'
RequireComponent 'ExportHighChain' 'ExportRescueBank'
RequireComponent 'ExportLastDispatchViaduct' 'ViaductInspectionScanner' 2
RequireComponent 'ExportLastDispatchViaduct' 'HarvestMachineControl' 2
RequireMarker 'ExportLastDispatchViaduct' 'grantedItem: LastDispatchCutoff'
RequireMarker 'ExportLastDispatchViaduct' 'grantedItem: LastDispatchReturnPermit'
RequireComponent 'CastleAshenParapets' 'AshenScaffoldDeck' 3
RequireComponent 'CastleAshenParapets' 'HarvestMachineControl' 2
RequireMarker 'CastleAshenParapets' 'grantedItem: AshParapetsBraced'
RequireMarker 'CastleAshenParapets' 'grantedItem: AshParapetsReturnPermit'
RequireComponent 'HarvestRailSwitchyard' 'RailSwitchyardSignal'
RequireComponent 'YeastProofingCarousel' 'HarvestMachineControl'
RequireMarker 'YeastProofingCarousel' 'grantedItem: YeastCarouselReturn'
RequireComponent 'HarvestRailSwitchyard' 'HarvestMachineControl' 2
RequireMarker 'HarvestRailSwitchyard' 'forkRouteItem: HarvestSwitchyardHighRail'
RequireMarker 'HarvestRailSwitchyard' 'grantedItem: HarvestSwitchyardHighRail'
RequireMarker 'HarvestRailSwitchyard' 'grantedItem: HarvestSwitchyardReturn'
RequireComponent 'ExportYard' 'ExportYardDecision'
RequireMarker 'ArchiveIndexVault' 'previousItem: ArchiveIndexWest'
RequireMarker 'ArchiveIndexVault' 'previousItem: ArchiveIndexMiddle'
RequireMarker 'ArchiveIndexVault' 'requiredItem: ArchiveIndexEast'
RequireMarker 'ArchiveIndexVault' 'secondaryRequiredItem: WindspanReturnPermit'
RequireMarker 'HarvestFreightJunction' 'grantedItem: FreightRegisterRead'
RequireMarker 'HarvestFreightJunction' 'requiredItem: MarginLens'
RequireMarker 'HarvestFreightJunction' 'secondaryRequiredItem: SecondWind'
RequireMarker 'HarvestFreightJunction' 'requiredJournalClue: archive-erased-census'
RequireMarker 'HarvestFreightJunction' 'grantedJournalClue: freight-register-811'
RequireMarker 'HarvestSortingGallery' 'grantedItem: HarvestLivingBell'
RequireMarker 'HarvestSortingGallery' 'requiredItem: Millhand'
RequireMarker 'HarvestSortingGallery' 'secondaryRequiredItem: SecondWind'
RequireMarker 'HarvestStampingGallery' 'grantedItem: HarvestMasterCutoff'
RequireMarker 'HarvestServiceOutlet' 'grantedItem: HarvestServicePermit'
RequireMarker 'GarrisonFloodedBarracks' 'grantedItem: GarrisonCisternPassage'
RequireMarker 'YeastSporeHollows' 'grantedItem: YeastSporeVentPermit'
RequireMarker 'ExportCatchWorks' 'bankItem: ExportBankOneSecured'
RequireMarker 'ExportCatchWorks' 'prerequisiteItem: ExportDiversion'
RequireMarker 'ExportCatchWorks' 'abilityItem: Millhand'
RequireMarker 'ExportReflectionGallery' 'bankItem: ExportBankTwoSecured'
RequireMarker 'ExportReflectionGallery' 'prerequisiteItem: ExportRealReflectionExit'
RequireMarker 'ExportReflectionGallery' 'abilityItem: MarginLens'
RequireMarker 'ExportReflectionGallery' 'extraRequiredItem: ExportBankOneSecured'
RequireMarker 'ExportHighChain' 'bankItem: ExportBankThreeSecured'
RequireMarker 'ExportHighChain' 'prerequisiteItem: ExportHighChainSecured'
RequireMarker 'ExportHighChain' 'abilityItem: SecondWind'
RequireMarker 'ExportHighChain' 'extraRequiredItem: ExportBankTwoSecured'
if ([regex]::Matches((SceneText 'ExportReflectionGallery'),'(?m)^  isRealExit: 1\r?$').Count -ne 1) { throw 'Reflection gallery must have exactly one real exit' }
[void]$authoredChecks.Add('Exactly one actual real reflection among six')
RequireMarker 'Castle3' 'castle3-first-stack'
AddRule 'CastleStart' 'WallJumpPickup' @() 'Reach the first earned recovery shelf and collect original Wall Jump'
AddRule 'YeastStarterVault' 'DoubleJumpPickup' @('YeastVaultPassage') 'Defeat the Keeper and collect the original Double Jump reward beyond the east shutter'
AddRule 'Castle3' 'gauntlet:castle3-first-stack' @() 'Defeat First Stack'
AddRule 'Castle3' 'DashPickup' @('gauntlet:castle3-first-stack') 'Collect actual Dash reward'
AddConversation 'Castle3' 'miller-equipment' 'miller-millhand'
AddConversation 'Castle6' 'king-contract' 'the-employer'
AddConversation 'GarrisonQuietAcre' 'pip-quiet-acre' 'the-quiet-acre'
AddConversation 'GarrisonQuietAcre' 'quiet-acre-collector' 'a-clean-plate'
AddConversation 'Castle6' 'king-contract' 'the-second-wage' @('conversation:king-contract:the-employer:complete')
RequireComponent 'GarrisonQuietAcre' 'CleanPlateScene'
RequireComponent 'Castle6' 'KingSecondWageReveal'
RequireMarker 'Castle6' 'value: king-second-wage-coins'
RequireMarker 'GarrisonQuietAcre' 'grantedItem: QuietAcreReturnPermit'
RequireMarker 'GarrisonQuietAcre' 'grantedItem: WhiteCartRoadOpen'
RequireComponent 'GarrisonWhiteCartRoad' 'CounterweightDeckDrive'
RequireMarker 'GarrisonWhiteCartRoad' 'grantedItem: WhiteCartRoadReturn'
RequireMarker 'GarrisonWhiteCartRoad' 'requiredItem: FreightPermit'
RequireMarker 'GarrisonWhiteCartRoad' 'secondaryRequiredItem: Millhand'
AddRule 'GarrisonQuietAcre' 'WhiteCartRoadOpen' @('Millhand','clean-plate-road-seen','story-journal:clean-plate-under-road') 'Pull the exposed Collector ring'
AddRule 'GarrisonWhiteCartRoad' 'WhiteCartRoadReturn' @('Millhand','FreightPermit','WhiteCartRoadOpen') 'Release the actual Depot hatch only after its existing permit'
RequireComponent 'GarrisonEastMillRoof' 'BrindleDropCaptain'
RequireComponent 'GarrisonEastMillRoof' 'BrindleChalkTile'
RequireComponent 'GarrisonEastMillRoof' 'BrindleRoofWatchState'
RequireMarker 'GarrisonEastMillRoof' 'grantedItem: BrindleRoofReturn'
AddConversation 'GarrisonEastMillRoof' 'brindle-roof-duel' 'first-chalk'
AddRule 'GarrisonEastMillRoof' 'BrindleRoofDuel' @('brindle-duel-intro') 'Win the actual committed-mark duel, captain yields alive'
AddConversation 'GarrisonEastMillRoof' 'brindle-roof-duel' 'yield'
AddConversation 'GarrisonEastMillRoof' 'brindle-roof-watch' 'terms-of-surrender'
AddRule 'GarrisonEastMillRoof' 'BrindleRoofReturn' @('Millhand','BrindleRoofDuel','story-journal:brindle-watch-timetable') 'Unbolt the independent roof return after the watch exchange'
AddRule 'GarrisonQuietAcre' 'QuietAcreReturnPermit' @() 'Release genuine pedestrian gate lever without an ability'
AddConversation 'Castle3' 'miller-equipment' 'miller-wrapper' @('conversation:miller-equipment:miller-millhand:complete')
RequireMarker 'Castle6' 'grantedRouteItem: MillAnnexLatch'
AddRule 'Castle6' 'MillAnnexLatch' @('Millhand') 'Pull annex latch'
RequireMarker 'CastleMillAnnex' 'clueId: mill-seed-ledger'
AddRule 'CastleMillAnnex' 'story-journal:mill-seed-ledger' @('Millhand','MillAnnexLatch') 'Lower platform and inspect mill ledger'
AddRule 'GarrisonFloodedBarracks' 'GarrisonCisternPassage' @('Millhand') 'Open sluice chain'
AddRule 'Castle9' 'FreightPermit' @() 'Authorize freight control'
AddRule 'Castle11' 'TransitSeal' @() 'Clear customs and collect seal'
AddRule 'SyrupworksPressureLock' 'SyrupworksSluiceOpen' @() 'Raise decks at pressure valve'
AddRule 'SyrupworksPumpHall' 'PumpOverride' @() 'Defeat pressure regulator'
AddRule 'SyrupworksCounterflowReservoir' 'SyrupReservoirReversed' @('Millhand') 'Turn counterflow valve'
AddRule 'SyrupworksCounterflowReservoir' 'SyrupReservoirPassage' @('PumpOverride','SyrupReservoirReversed') 'Release reservoir service return'
AddRule 'YeastSporeHollows' 'YeastSporeVentPermit' @('Millhand') 'Turn vent wheel'
AddRule 'YeastStarterVault' 'YeastVaultPassage' @() 'Defeat Sourdough Keeper'
AddRule 'DropfieldRoyalDispatch' 'SecondWind' @('DashPickup') 'Defeat Pancake King and collect harness'
AddConversation 'DropfieldLiftWorks' 'kit-in-his-own-time' 'kit-pack-straps' @() @('brindle-witness','kitchen-handle-pulled','ExportDiversion')
AddRule 'DropfieldLiftWorks' 'brindle-waited' @('brindle-kit-requested-wait','SecondWind') 'Voluntarily stand in Kit mark until he finishes the strap before witness or diversion' @('brindle-witness','kitchen-handle-pulled','ExportDiversion')
AddRule 'DropfieldWindspan' 'WindspanLatch' @('SecondWind','DashPickup') 'Physically pass receiver during rising burst'
AddRule 'DropfieldWindspan' 'WindspanReturnPermit' @('WindspanLatch') 'Operate return lift control'
AddRule 'DropfieldTetherSpire' 'TetherSpireBurst' @('SecondWind','DashPickup') 'Physically pass independent vane receiver during rising burst'
AddRule 'DropfieldTetherSpire' 'TetherSpireReturn' @('TetherSpireBurst','SecondWind') 'Reconnect observatory cable'
AddRule 'HarvestRejectFoundry' 'HarvestReclaimerReturn' @('Millhand','FreightWatchKey') 'Defeat the Reclaimer using its physical calibration brakes'
AddRule 'ArchiveSealedBindery' 'ArchiveBinderyReturn' @('MarginLens','ArchiveMarginSeam') 'Reveal true impressions with the Lens and defeat the Redactor'
AddRule 'GarrisonRoofworks' 'GarrisonRoofworksBridge' @('Millhand','GarrisonCisternPassage') 'Physically lower the maintenance bridge'
AddRule 'GarrisonRoofworks' 'GarrisonRoofworksReturn' @('Millhand','GarrisonRoofworksBridge') 'Release summit return latch after the bridge'
AddRule 'GarrisonBellFoundry' 'GarrisonBellwrightReturn' @('GarrisonRoofworksReturn') 'Defeat the Bellwright by striking actual tuning pegs'
AddRule 'YeastFermentationChimneys' 'YeastChimneysEastVent' @('Millhand','YeastSporeVentPermit') 'Pull the physical east chimney cap'
AddRule 'YeastFermentationChimneys' 'YeastChimneysReturn' @('Millhand','YeastChimneysEastVent') 'Release the summit cellar latch'
AddRule 'DropfieldAirmailYards' 'AirmailGantryLift' @('TetherSpireReturn','SecondWind') 'Genuine Second Wind triggers the high mail receiver'
AddRule 'DropfieldAirmailYards' 'AirmailVaneReversed' @('TetherSpireReturn','Millhand') 'Rotate actual wind vane'
AddRule 'DropfieldAirmailYards' 'AirmailReturnPermit' @('AirmailVaneReversed','Millhand') 'Release local Crosswind door'
AddRule 'ArchivePalimpsestStacks' 'PalimpsestWestRegister' @('MarginLens','ArchiveBinderyReturn') 'Read and cross actual west timed shutter'
AddRule 'ArchivePalimpsestStacks' 'PalimpsestEastRegister' @('MarginLens','ArchiveBinderyReturn') 'Read and cross actual east timed shutter'
AddRule 'ArchivePalimpsestStacks' 'PalimpsestReturnPermit' @('PalimpsestWestRegister','PalimpsestEastRegister') 'Bind both acquired witness stamps'
AddRule 'SyrupworksDecantingGallery' 'SyrupDecanterReturn' @('SyrupReservoirPassage','PumpOverride') 'Defeat Decanter after physical low and high tide sweeps'
AddRule 'SyrupworksDecantingGallery' 'SyrupDecanterBasinFilled' @('SyrupDecanterReturn','Millhand') 'Refill the outer settling basin'
AddRule 'SyrupworksEqualizationHall' 'SyrupEqualizationTransfer' @('Millhand') 'Actually operate shared balance manifold'
AddRule 'SyrupworksEqualizationHall' 'SyrupEqualizationStable' @('SyrupEqualizationTransfer') 'Allow both real tanks to reach settled conserved physical heights'
AddRule 'SyrupworksEqualizationHall' 'SyrupEqualizationReturn' @('SyrupEqualizationStable','SyrupEqualizationTransfer') 'Actually release separate summit return'
AddRule 'YeastCultureNursery' 'nursery-bud:nursery-one' @() 'Genuine downward strike on marked bud I'
AddRule 'YeastCultureNursery' 'nursery-bud:nursery-two' @('nursery-bud:nursery-one') 'Genuine downward strike on marked bud II'
AddRule 'YeastCultureNursery' 'nursery-bud:nursery-three' @('nursery-bud:nursery-two') 'Genuine downward strike on marked bud III'
AddRule 'YeastCultureNursery' 'YeastNurseryRootPassage' @('Millhand','YeastSporeVentPermit','nursery-bud:nursery-one','nursery-bud:nursery-two','nursery-bud:nursery-three') 'Release the Nursery root hatch'
AddRule 'CastleBrokenAqueduct' 'AqueductDrained' @('DashPickup') 'Drain the genuine water volume'
AddRule 'CastleBrokenAqueduct' 'AqueductReturnPermit' @('AqueductDrained') 'Release the Garrison return outlet'
AddRule 'CastleAshenParapets' 'AshParapetsBraced' @('DashPickup','Millhand') 'Reach actual structural brace and operate with Millhand'
AddRule 'CastleAshenParapets' 'AshParapetsReturnPermit' @('AshParapetsBraced','Millhand') 'Climb to the distinct parapet return release'
AddRule 'YeastProofingCarousel' 'YeastCarouselReturn' @('YeastNurseryRootPassage','YeastVaultPassage') 'Ride or climb to separate carousel cellar return'
AddRule 'HarvestRailSwitchyard' 'HarvestSwitchyardHighRail' @('HarvestMasterCutoff','Millhand') 'Ride to the switch house and queue the high rail'
AddRule 'HarvestRailSwitchyard' 'HarvestSwitchyardReturn' @('HarvestSwitchyardHighRail','Millhand') 'Reach the separate pedestrian return latch'
AddRule 'ArchiveSpecialCollections' 'MarginLens' @('Millhand') 'Defeat Stacker and collect Lens'
AddRule 'ArchiveSpecialCollections' 'ArchiveMarginSeam' @('MarginLens') 'Expose hidden passage'
AddRule 'ArchiveSpecialCollections' 'story-journal:archive-erased-census' @('ArchiveMarginSeam') 'Read erased census'
AddConversation 'ArchiveQuillCourt' 'quill-correspondence' 'quill-city-of-footnotes'
AddConversation 'ArchiveQuillCourt' 'quill-correspondence' 'quill-census' @('conversation:quill-correspondence:quill-city-of-footnotes:complete')
AddConversation 'ArchiveQuillCourt' 'quill-correspondence' 'quill-errata' @('conversation:quill-correspondence:quill-census:complete')
AddConversation 'ArchiveQuillCourt' 'quill-correspondence' 'quill-seed-ledger' @('conversation:quill-correspondence:quill-errata:complete')
AddRule 'ArchiveIndexVault' 'ArchiveIndexWest' @('MarginLens') 'Correct west index'
AddRule 'ArchiveIndexVault' 'ArchiveIndexMiddle' @('MarginLens','ArchiveIndexWest') 'Correct middle index'
AddRule 'ArchiveIndexVault' 'ArchiveIndexEast' @('MarginLens','ArchiveIndexMiddle') 'Correct east index'
AddRule 'ArchiveIndexVault' 'ArchiveIndexInspectionPermit' @('ArchiveIndexEast','WindspanReturnPermit') 'Open inspection corridor'
AddRule 'HarvestStampingGallery' 'HarvestMasterCutoff' @() 'Stop stamping line'
AddRule 'HarvestServiceOutlet' 'HarvestServicePermit' @() 'Operate service winch'
AddRule 'HarvestFreightJunction' 'FreightRegisterRead' @('MarginLens','SecondWind','story-journal:archive-erased-census') 'Read Lot 811 register'
AddRule 'HarvestFreightJunction' 'story-journal:freight-register-811' @('FreightRegisterRead') 'Record Lot 811'
AddConversation 'HarvestFreightJunction' 'brindle-freight' 'brindle-thirteen'
AddConversation 'HarvestSortingGallery' 'kit-correction' 'correction-to-the-record' @() @('kitchen-handle-pulled','ExportDiversion')
AddRule 'HarvestSortingGallery' 'HarvestLivingBell' @('Millhand','SecondWind') 'Optional emergency bell and rescue'
AddConversation 'HarvestKitchenVestibule' 'kitchen-cart' 'domestic-economy'
AddConversation 'HarvestMotherKitchen' 'mother-kitchen' 'the-kitchen'
AddConversation 'HarvestMotherKitchen' 'kitchen-red-handle' 'the-red-handle'
AddRule 'ExportCatchWorks' 'ExportBankOneSecured' @('ExportDiversion','Millhand') 'Catch all 14 soldiers in Bank I'
AddRule 'ExportReflectionGallery' 'ExportRealReflectionExit' @('MarginLens','ExportBankOneSecured') 'Identify the real reflection'
AddRule 'ExportReflectionGallery' 'ExportBankTwoSecured' @('ExportRealReflectionExit','MarginLens','ExportBankOneSecured') 'Catch all 13 soldiers in Bank II'
AddRule 'ExportHighChain' 'ExportBrakeStopped' @('ExportBankTwoSecured','SecondWind') 'Sword strike brake (no Bell route)'
AddRule 'ExportHighChain' 'ExportHighChainSecured' @('ExportBankTwoSecured','SecondWind','ExportBrakeStopped') 'Pull chain after brake'
AddRule 'ExportHighChain' 'ExportHighChainSecured' @('ExportBankTwoSecured','SecondWind','HarvestLivingBell') 'Len holds belt and pull chain'
AddRule 'ExportHighChain' 'ExportBankThreeSecured' @('ExportHighChainSecured','ExportBankTwoSecured','SecondWind') 'Catch all 13 including Kit; 40 total'
AddRule 'ExportLastDispatchViaduct' 'LastDispatchCutoff' @('ExportBankThreeSecured','Millhand','MarginLens') 'Reach signal station and operate physical lantern cutoff'
AddRule 'ExportLastDispatchViaduct' 'LastDispatchReturnPermit' @('LastDispatchCutoff','ExportBankThreeSecured') 'Climb to summit and release independent Yard return'
AddConversation 'ExportYard' 'yard-arrival' 'yard-obligation'
AddConversation 'ExportYard' 'yard-joint-watch' 'joint-watch'
$choices = @('ExportEndingBreakDrive','ExportEndingTakeWatch','ExportEndingOpenGranaries')
$endingScenes = @('ExportEndingSchool','ExportEndingWatch','ExportEndingGranaries')
for ($i=0; $i -lt $choices.Count; $i++) {
    $need = @('yard-decision-ready','ExportBankOneSecured','ExportBankTwoSecured','ExportBankThreeSecured')
    if ($i -eq 2) { $need += @('ExportJointWatch','conversation:quill-correspondence:quill-seed-ledger:complete') }
    AddRule 'ExportYard' $choices[$i] $need 'Explicit two-step, mutually exclusive yard decision'
}
AddConversation 'ExportEndingSchool' 'yard-break-drive' 'break-drive'
AddConversation 'ExportEndingWatch' 'yard-watch-order' 'take-watch'
AddConversation 'ExportEndingGranaries' 'yard-granary-order' 'open-granaries'
AddConversation 'ExportEndingSchool' 'ending-school' 'school-sums'
AddConversation 'ExportEndingSchool' 'ending-agnes' 'count-families'
AddConversation 'ExportEndingWatch' 'ending-roof' 'young-soldier'
AddConversation 'ExportEndingGranaries' 'ending-quill' 'remainder'

# Read the actual authored epilogue actions, including their ordered flag requirements.
foreach ($scene in $endingScenes) {
    $actions = @( (SceneText $scene) -split '(?m)^--- !u!' | Where-Object { $_ -match '(?m)^  recordFlag:' -and $_ -match '(?m)^  prerequisiteFlags:' })
    if (!$actions.Count) { throw "No epilogue actions in $scene" }
    foreach ($a in $actions) {
        $flag = [regex]::Match($a,'(?m)^  recordFlag: (\S+)').Groups[1].Value
        $item = [regex]::Match($a,'(?m)^  requiredItem: (\S+)').Groups[1].Value
        $prereq = @([regex]::Matches([regex]::Match($a,'(?m)^  prerequisiteFlags:\r?\n((?:  - [^\r\n]+\r?\n)*)').Groups[1].Value,'(?m)^  - (\S+)') | ForEach-Object { $_.Groups[1].Value })
        AddRule $scene $flag (@($item)+$prereq) 'Actual authored epilogue action'
        if ($a -match '(?m)^  finale: 1') { AddRule $scene 'BreakfastWarMainStoryComplete' @($item,$flag) 'Final action awards main-story completion' }
    }
}

function GetReach([string[]]$have, [switch]$Reverse) {
    $seen = [System.Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    $q = [System.Collections.Generic.Queue[string]]::new()
    [void]$seen.Add($graph.startSceneName); $q.Enqueue($graph.startSceneName)
    while ($q.Count) {
        $here = $q.Dequeue()
        foreach ($edge in $graph.connections) {
            if ($edge.requiredInventoryItem -and $have -cnotcontains $edge.requiredInventoryItem) { continue }
            $from = $edge.fromScene; $to = $edge.toScene
            if ($Reverse) { $from = $edge.toScene; $to = $edge.fromScene }
            if ($here -ceq $from -and $seen.Add($to)) { $q.Enqueue($to) }
        }
    }
    return @($seen | Sort-Object)
}
function Solve([string]$choice='', [string[]]$blocked=@()) {
    $forbidden = @($blocked) + @($choices | Where-Object { $_ -cne $choice })
    $have = @(); $stages = @(); $lastRooms = @(); $traps = @()
    for ($pass=0; $pass -lt 100; $pass++) {
        $rooms = @(GetReach $have)
        $return = @(GetReach $have -Reverse)
        $traps += @($rooms | Where-Object { $return -cnotcontains $_ })
        $new = @(); $eligible = @($rules | Where-Object { $rooms -ccontains $_.Scene -and $have -cnotcontains $_.Grant -and $forbidden -cnotcontains $_.Grant })
        foreach ($r in $eligible) {
            if (@($r.Need | Where-Object { $have -cnotcontains $_ }).Count -eq 0 -and @($r.Excluded | Where-Object { $have -ccontains $_ }).Count -eq 0 -and $new -cnotcontains $r.Grant) { $new += $r.Grant }
        }
        $stages += [pscustomobject]@{Round=$pass; Rooms=$rooms.Count; NewRooms=@($rooms | Where-Object { $lastRooms -cnotcontains $_ }); Earnable=$new}
        if (!$new.Count) { return [pscustomobject]@{Rooms=$rooms; Have=$have; Stages=$stages; Traps=@($traps|Sort-Object -Unique)} }
        $have += $new; $lastRooms = $rooms
    }
    throw 'Progression closure did not converge'
}

$checks = [System.Collections.Generic.List[string]]::new()
foreach ($c in $authoredChecks) { [void]$checks.Add($c) }
function Check([bool]$ok,[string]$label) {
    if (!$ok) { throw "PROGRESSION AUDIT FAILED: $label" }
    [void]$checks.Add($label)
}
foreach ($gate in @($graph.connections.requiredInventoryItem | Where-Object { $_ } | Sort-Object -Unique)) {
    Check (@($rules | Where-Object Grant -CEQ $gate).Count -gt 0) "Producer modeled for gate $gate"
}
$initial = @(GetReach @())
Check ($initial -ccontains 'Castle3' -and $initial -cnotcontains 'Castle4' -and $initial -cnotcontains 'Castle7' -and $initial -cnotcontains 'Castle12') 'Fresh empty inventory reaches first boss but not post-Dash or Neutral Station'
$allExpected = @($graph.connections.fromScene + $graph.connections.toScene | Sort-Object -Unique)
$pre = Solve
Check ($pre.Have -cnotcontains 'BreakfastWarMainStoryComplete' -and $pre.Rooms -ccontains 'ExportYard') 'Every pre-choice region reachable; no ending committed automatically'
Check ($pre.Traps.Count -eq 0) 'No purely graph-level one-way trap across pre-choice progression stages'
Check ($pre.Have -ccontains 'brindle-waited' -and $pre.Have -ccontains 'brindle-ninth') 'Optional Kit patience and correction can be obtained in the modeled pre-diversion sequence; live tests cover expiry'
for ($i=0; $i -lt $choices.Count; $i++) {
    $run = Solve $choices[$i]
    Check ($run.Rooms -ccontains $endingScenes[$i] -and $run.Have -ccontains 'BreakfastWarMainStoryComplete') "Completion reachable independently: $($choices[$i])"
    Check (@($choices | Where-Object { $run.Have -ccontains $_ }).Count -eq 1) "Only one ending grant: $($choices[$i])"
    Check ($run.Rooms.Count -eq ($allExpected.Count-2) -and $run.Traps.Count -eq 0) "All nonexclusive rooms reachable and returnable: $($choices[$i])"
}
$barriers = [ordered]@{
 'DashPickup'=@('Castle4','Castle7','Castle12'); 'FreightPermit'=@('Castle10','Castle12'); 'TransitSeal'=@('Castle12','ArchiveFootnotes','SyrupworksRailhead');
 'SyrupworksSluiceOpen'=@('SyrupworksPumpHall'); 'PumpOverride'=@('SyrupworksServiceTunnel','YeastProofingGalleries'); 'SecondWind'=@('DropfieldWindspan','HarvestReceivingHall');
 'WindspanLatch'=@('HarvestReceivingHall'); 'WindspanReturnPermit'=@('HarvestReceivingHall','HarvestInspectionOffice'); 'HarvestMasterCutoff'=@('HarvestFreightJunction');
 'MarginLens'=@('ArchiveIndexVault','HarvestSortingGallery'); 'Millhand'=@('ArchiveSpecialCollections','ExportCatchWorks'); 'story-journal:archive-erased-census'=@('HarvestSortingGallery');
 'FreightWatchKey'=@('HarvestSortingGallery'); 'KitchenPassage'=@('HarvestMotherKitchen'); 'ExportDiversion'=@('ExportCatchWorks');
 'ExportBankOneSecured'=@('ExportReflectionGallery','ExportYard'); 'ExportBankTwoSecured'=@('ExportHighChain','ExportYard'); 'ExportBankThreeSecured'=@('ExportYard','ExportLastDispatchViaduct')
}
foreach ($gate in $barriers.Keys) {
    $run = Solve $choices[0] @($gate)
    foreach ($room in $barriers[$gate]) { Check ($run.Rooms -cnotcontains $room) "Without $gate, cannot reach $room" }
    Check ($run.Have -cnotcontains 'BreakfastWarMainStoryComplete') "Without $gate main story cannot complete"
}
$optional = @('MillAnnexLatch','HarvestLivingBell','YeastSporeVentPermit','YeastVaultPassage','YeastChimneysEastVent','YeastChimneysReturn','nursery-bud:nursery-one','nursery-bud:nursery-two','nursery-bud:nursery-three','YeastNurseryRootPassage','GarrisonCisternPassage','ArchiveIndexInspectionPermit','SyrupReservoirPassage','TetherSpireReturn','HarvestReclaimerReturn','AqueductReturnPermit','ArchiveBinderyReturn','GarrisonRoofworksReturn','GarrisonBellwrightReturn','SyrupDecanterReturn','SyrupDecanterBasinFilled','AirmailVaneReversed','AirmailReturnPermit','AirmailGantryLift','PalimpsestWestRegister','PalimpsestEastRegister','PalimpsestReturnPermit','brindle-kit-requested-wait','brindle-waited','brindle-ninth')
$optional += @('LastDispatchCutoff','LastDispatchReturnPermit','AshParapetsBraced','AshParapetsReturnPermit')
$optional += @('HarvestSwitchyardHighRail','HarvestSwitchyardReturn','YeastCarouselReturn','king-contract-signed','story-journal:king-contract-letter','conversation:king-contract:the-employer:complete','story-journal:miller-wrapper-packing','conversation:miller-equipment:miller-wrapper:complete','QuietAcreReturnPermit','conversation:pip-quiet-acre:the-quiet-acre:complete','story-journal:quiet-acre-missing-fallen','conversation:quiet-acre-collector:a-clean-plate:complete','clean-plate-road-seen','story-journal:clean-plate-under-road','conversation:king-contract:the-second-wage:complete','king-second-wage','JulianGraveWarrant','story-journal:julian-grave-warrant','WhiteCartRoadOpen','WhiteCartRoadReturn','conversation:brindle-roof-duel:first-chalk:complete','brindle-duel-intro','BrindleRoofDuel','conversation:brindle-roof-duel:yield:complete','brindle-roof-yield-heard','conversation:brindle-roof-watch:terms-of-surrender:complete','brindle-watch-returned','story-journal:brindle-watch-timetable','BrindleRoofReturn','SyrupEqualizationTransfer','SyrupEqualizationStable','SyrupEqualizationReturn')
$minimal = Solve $choices[0] $optional
Check ($minimal.Have -ccontains 'BreakfastWarMainStoryComplete' -and $minimal.Have -ccontains 'ExportBrakeStopped') 'Main path works without optional branches or Bell, using brake'
$minimalWatch = Solve $choices[1] $optional
Check ($minimalWatch.Have -ccontains 'BreakfastWarMainStoryComplete') 'Watch ending works without optional branches or Bell'
$thirdNoLedger = Solve $choices[2] @('story-journal:mill-seed-ledger')
Check ($thirdNoLedger.Rooms -cnotcontains 'ExportEndingGranaries') 'Third ending cannot open without actual mill ledger and Quill exchange'
$thirdNoPlan = Solve $choices[2] @('ExportJointWatch')
Check ($thirdNoPlan.Rooms -cnotcontains 'ExportEndingGranaries') 'Third ending cannot open without Joint Watch'

$report = @('# Fresh-save progression dependency audit', '', 'This is a graph and authored-prerequisite proof, not a real continuous playthrough. It assumes a skilled player can win an encounter and operate a reachable control. It models actual dialogue requirements by reading ConversationCatalog.json and the actual epilogue action flags from scene YAML. Boss and mechanic steps are explicit separately verified actions, NOT arbitrary automatic grants in the game. It does not alter PlayerData or save files. It does not prove collision, combat difficulty, optional choice sequencing, or save-during-travel behavior.', '', "Graph: $($allExpected.Count) rooms, $($graph.connections.Count) links. $($rules.Count) modeled actions. $($checks.Count) checks passed.", '', '## Reachability by reward rounds (pre-choice)', '', '| Round | Rooms reachable | Newly reachable scenes | Earnable actions |','| --- | ---: | --- | --- |')
foreach ($s in $pre.Stages) { $report += "| $($s.Round) | $($s.Rooms) | $($s.NewRooms -join ', ') | $($s.Earnable -join ', ') |" }
$report += @('', '## Verified dependency checks', '')
$report += @($checks | ForEach-Object { "- PASS: $_" })
$report += @('', '## Scope and next playtest', '', 'Run from a newly created slot using normal inputs. Do not use developer-fixture grants. Check the miller after the First Stack, both archive and Dropfields branches before Lot 811, the three rescue banks, and one actual ending. Test deliberate detours and deaths; after the first ending use the pre-choice replay in an empty slot for other endings. Room and boss isolated smoke tests are complementary, not a substitute for a fully enemy-on route.')
if ($WriteReport) { $report | Set-Content -LiteralPath (Join-Path $PSScriptRoot 'FRESH_SAVE_PROGRESSION_AUDIT.md') -Encoding utf8 }
Write-Output "FRESH SAVE PROGRESSION AUDIT PASSED: $($checks.Count) checks; $($allExpected.Count) rooms, $($graph.connections.Count) links, $($rules.Count) modeled actions."
