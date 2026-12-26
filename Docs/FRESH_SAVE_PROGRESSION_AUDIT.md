# Fresh-save progression dependency audit

This is a graph and authored-prerequisite proof, not a real continuous playthrough. It assumes a skilled player can win an encounter and operate a reachable control. It models actual dialogue requirements by reading ConversationCatalog.json and the actual epilogue action flags from scene YAML. Boss and mechanic steps are explicit separately verified actions, NOT arbitrary automatic grants in the game. It does not alter PlayerData or save files. It does not prove collision, combat difficulty, optional choice sequencing, or save-during-travel behavior.

Graph: 70 rooms, 198 links. 153 modeled actions. 283 checks passed.

## Reachability by reward rounds (pre-choice)

| Round | Rooms reachable | Newly reachable scenes | Earnable actions |
| --- | ---: | --- | --- |
| 0 | 6 | Castle2, Castle3, Castle6, CastleGarrisonBattlements, CastleStart, GarrisonQuietAcre | WallJumpPickup, gauntlet:castle3-first-stack, conversation:king-contract:the-employer:complete, conversation:pip-quiet-acre:the-quiet-acre:complete, QuietAcreReturnPermit |
| 1 | 6 |  | DashPickup, conversation:miller-equipment:miller-millhand:complete, king-contract-signed, story-journal:king-contract-letter, story-journal:quiet-acre-missing-fallen |
| 2 | 12 | Castle4, Castle5, Castle7, Castle8, Castle9, CastleBrokenAqueduct | Millhand, FreightPermit, AqueductDrained |
| 3 | 15 | Castle10, Castle11, CastleAshenParapets | conversation:quiet-acre-collector:a-clean-plate:complete, conversation:miller-equipment:miller-wrapper:complete, MillAnnexLatch, TransitSeal, AqueductReturnPermit, AshParapetsBraced |
| 4 | 24 | ArchiveFootnotes, ArchiveQuillCourt, ArchiveSpecialCollections, Castle12, CastleMillAnnex, GarrisonEastMillRoof, GarrisonFloodedBarracks, SyrupworksPressureLock, SyrupworksRailhead | clean-plate-road-seen, story-journal:clean-plate-under-road, conversation:brindle-roof-duel:first-chalk:complete, story-journal:miller-wrapper-packing, story-journal:mill-seed-ledger, GarrisonCisternPassage, SyrupworksSluiceOpen, AshParapetsReturnPermit, MarginLens, conversation:quill-correspondence:quill-city-of-footnotes:complete |
| 5 | 28 | ArchiveIndexVault, GarrisonRoofworks, SyrupworksCounterflowReservoir, SyrupworksPumpHall | conversation:king-contract:the-second-wage:complete, WhiteCartRoadOpen, brindle-duel-intro, PumpOverride, SyrupReservoirReversed, GarrisonRoofworksBridge, ArchiveMarginSeam, ArchiveIndexWest |
| 6 | 43 | ArchiveErasedAnnex, ArchiveSealedBindery, DropfieldCrosswind, DropfieldDispatchLanding, DropfieldLiftWorks, DropfieldRoyalDispatch, DropfieldTetherSpire, DropfieldWatchPost, GarrisonWhiteCartRoad, SyrupworksServiceTunnel, YeastCultureNursery, YeastProofingGalleries, YeastRestOven, YeastSporeHollows, YeastStarterVault | JulianGraveWarrant, king-second-wage, story-journal:julian-grave-warrant, WhiteCartRoadReturn, BrindleRoofDuel, SyrupReservoirPassage, YeastSporeVentPermit, YeastVaultPassage, SecondWind, ArchiveBinderyReturn, GarrisonRoofworksReturn, nursery-bud:nursery-one, story-journal:archive-erased-census, ArchiveIndexMiddle |
| 7 | 48 | ArchivePalimpsestStacks, DropfieldWindspan, GarrisonBellFoundry, SyrupworksDecantingGallery, YeastFermentationChimneys | DoubleJumpPickup, conversation:brindle-roof-duel:yield:complete, conversation:kit-in-his-own-time:kit-pack-straps:complete, WindspanLatch, TetherSpireBurst, GarrisonBellwrightReturn, YeastChimneysEastVent, PalimpsestWestRegister, PalimpsestEastRegister, SyrupDecanterReturn, nursery-bud:nursery-two, conversation:quill-correspondence:quill-census:complete, ArchiveIndexEast |
| 8 | 48 |  | brindle-roof-yield-heard, brindle-kit-requested-wait, WindspanReturnPermit, TetherSpireReturn, YeastChimneysReturn, PalimpsestReturnPermit, SyrupDecanterBasinFilled, nursery-bud:nursery-three, conversation:quill-correspondence:quill-errata:complete |
| 9 | 53 | DropfieldAirmailYards, HarvestInspectionOffice, HarvestReceivingHall, HarvestStampingGallery, SyrupworksEqualizationHall | conversation:brindle-roof-watch:terms-of-surrender:complete, brindle-waited, AirmailGantryLift, AirmailVaneReversed, SyrupEqualizationTransfer, YeastNurseryRootPassage, conversation:quill-correspondence:quill-seed-ledger:complete, ArchiveIndexInspectionPermit, HarvestMasterCutoff |
| 10 | 57 | HarvestFreightJunction, HarvestRailSwitchyard, HarvestServiceOutlet, YeastProofingCarousel | brindle-watch-returned, story-journal:brindle-watch-timetable, AirmailReturnPermit, SyrupEqualizationStable, YeastCarouselReturn, HarvestSwitchyardHighRail, HarvestServicePermit, FreightRegisterRead |
| 11 | 57 |  | BrindleRoofReturn, SyrupEqualizationReturn, HarvestSwitchyardReturn, story-journal:freight-register-811 |
| 12 | 57 |  | conversation:brindle-freight:brindle-thirteen:complete |
| 13 | 57 |  | FreightWatchKey, brindle-thirteen-complete |
| 14 | 61 | HarvestKitchenVestibule, HarvestPersonnelOffice, HarvestRejectFoundry, HarvestSortingGallery | HarvestReclaimerReturn, conversation:kit-correction:correction-to-the-record:complete, HarvestLivingBell, conversation:kitchen-cart:domestic-economy:complete |
| 15 | 61 |  | brindle-ninth, KitchenPassage |
| 16 | 62 | HarvestMotherKitchen | conversation:mother-kitchen:the-kitchen:complete |
| 17 | 62 |  | kitchen-reunion-complete |
| 18 | 62 |  | conversation:kitchen-red-handle:the-red-handle:complete |
| 19 | 62 |  | ExportDiversion, kitchen-diversion-committed |
| 20 | 63 | ExportCatchWorks | ExportBankOneSecured |
| 21 | 64 | ExportReflectionGallery | ExportRealReflectionExit |
| 22 | 64 |  | ExportBankTwoSecured |
| 23 | 65 | ExportHighChain | ExportBrakeStopped, ExportHighChainSecured |
| 24 | 65 |  | ExportBankThreeSecured |
| 25 | 67 | ExportLastDispatchViaduct, ExportYard | LastDispatchCutoff, conversation:yard-arrival:yard-obligation:complete |
| 26 | 67 |  | LastDispatchReturnPermit, yard-decision-ready |
| 27 | 67 |  | conversation:yard-joint-watch:joint-watch:complete |
| 28 | 67 |  | ExportJointWatch |
| 29 | 67 |  |  |

## Verified dependency checks

- PASS: Castle3 has 1 authored DashPickup component(s)
- PASS: CastleStart has 1 authored WallJumpPickup component(s)
- PASS: YeastStarterVault has 1 authored DoubleJumpPickup component(s)
- PASS: Authored CastleStart contains Opening movement instruction signs
- PASS: Authored Castle3 contains First Stack rest before duel
- PASS: Castle9 has 1 authored FreightPermitTerminal component(s)
- PASS: Castle11 has 1 authored TransitSealPickup component(s)
- PASS: SyrupworksPressureLock has 1 authored SyrupworksSluiceControl component(s)
- PASS: SyrupworksPumpHall has 1 authored PressureRegulator component(s)
- PASS: SyrupworksCounterflowReservoir has 3 authored SwimmingFlowField component(s)
- PASS: SyrupworksCounterflowReservoir has 2 authored HarvestMachineControl component(s)
- PASS: Authored SyrupworksCounterflowReservoir contains grantedItem: SyrupReservoirReversed
- PASS: Authored SyrupworksCounterflowReservoir contains grantedItem: SyrupReservoirPassage
- PASS: Authored SyrupworksCounterflowReservoir contains secondaryRequiredItem: SyrupReservoirReversed
- PASS: YeastStarterVault has 1 authored SourdoughKeeper component(s)
- PASS: DropfieldRoyalDispatch has 1 authored SecondWindPickup component(s)
- PASS: DropfieldWindspan has 1 authored WindspanBurstReceiver component(s)
- PASS: DropfieldWindspan has 1 authored WindspanReturnControl component(s)
- PASS: DropfieldTetherSpire has 1 authored TetherSpireProgress component(s)
- PASS: DropfieldTetherSpire has 1 authored HarvestMachineControl component(s)
- PASS: HarvestRejectFoundry has 1 authored HarvestReclaimer component(s)
- PASS: ArchiveSealedBindery has 1 authored ArchiveRedactor component(s)
- PASS: GarrisonRoofworks has 1 authored RoofworksDrawbridge component(s)
- PASS: GarrisonBellFoundry has 1 authored GarrisonBellwright component(s)
- PASS: GarrisonBellFoundry has 2 authored BellwrightTuningPeg component(s)
- PASS: YeastFermentationChimneys has 2 authored FermentationUpdraft component(s)
- PASS: YeastFermentationChimneys has 1 authored FermentationSummitLatch component(s)
- PASS: Authored YeastFermentationChimneys contains grantedRouteItem: YeastChimneysEastVent
- PASS: DropfieldAirmailYards has 2 authored WindGustField component(s)
- PASS: DropfieldAirmailYards has 1 authored AirmailGantryLatch component(s)
- PASS: Authored DropfieldAirmailYards contains grantedItem: AirmailVaneReversed
- PASS: Authored DropfieldAirmailYards contains grantedItem: AirmailReturnPermit
- PASS: ArchivePalimpsestStacks has 2 authored PalimpsestShutter component(s)
- PASS: Authored ArchivePalimpsestStacks contains stampItem: PalimpsestWestRegister
- PASS: Authored ArchivePalimpsestStacks contains stampItem: PalimpsestEastRegister
- PASS: Authored ArchivePalimpsestStacks contains grantedItem: PalimpsestReturnPermit
- PASS: DropfieldLiftWorks has 1 authored KitCharacterArc component(s)
- PASS: HarvestSortingGallery has 1 authored KitCharacterArc component(s)
- PASS: SyrupworksDecantingGallery has 1 authored SyrupworksDecanter component(s)
- PASS: SyrupworksDecantingGallery has 2 authored SyrupTideChamber component(s)
- PASS: SyrupworksDecantingGallery has 1 authored DecantingRefillValve component(s)
- PASS: SyrupworksEqualizationHall has 1 authored SyrupEqualizationChamber component(s)
- PASS: SyrupworksEqualizationHall has 2 authored HarvestMachineControl component(s)
- PASS: Authored SyrupworksEqualizationHall contains grantedItem: SyrupEqualizationTransfer
- PASS: Authored SyrupworksEqualizationHall contains grantedItem: SyrupEqualizationReturn
- PASS: Authored SyrupworksEqualizationHall contains requiredItem: SyrupEqualizationStable
- PASS: Authored SyrupworksEqualizationHall contains secondaryRequiredItem: SyrupEqualizationTransfer
- PASS: YeastCultureNursery has 6 authored CultureSpringBud component(s)
- PASS: YeastCultureNursery has 1 authored CultureNurseryLatch component(s)
- PASS: Authored YeastCultureNursery contains stableId: nursery-one
- PASS: Authored YeastCultureNursery contains stableId: nursery-two
- PASS: Authored YeastCultureNursery contains stableId: nursery-three
- PASS: GarrisonRoofworks has 4 authored GarrisonBelfryTicker component(s)
- PASS: Authored GarrisonRoofworks contains grantedItem: GarrisonRoofworksBridge
- PASS: Authored GarrisonRoofworks contains grantedItem: GarrisonRoofworksReturn
- PASS: Authored GarrisonRoofworks contains requiredItem: GarrisonRoofworksBridge
- PASS: CastleBrokenAqueduct has 1 authored CastleAqueductDrain component(s)
- PASS: CastleBrokenAqueduct has 2 authored CastleSluiceShell component(s)
- PASS: CastleBrokenAqueduct has 2 authored HarvestMachineControl component(s)
- PASS: Authored CastleBrokenAqueduct contains grantedItem: AqueductDrained
- PASS: Authored CastleBrokenAqueduct contains grantedItem: AqueductReturnPermit
- PASS: Authored CastleBrokenAqueduct contains requiredItem: AqueductDrained
- PASS: Authored DropfieldTetherSpire contains grantedItem: TetherSpireReturn
- PASS: Authored DropfieldTetherSpire contains requiredItem: TetherSpireBurst
- PASS: Authored DropfieldTetherSpire contains secondaryRequiredItem: SecondWind
- PASS: ArchiveSpecialCollections has 1 authored MarginLensPickup component(s)
- PASS: ArchiveSpecialCollections has 1 authored MarginLensReveal component(s)
- PASS: ArchiveIndexVault has 3 authored ArchiveIndexMarker component(s)
- PASS: ArchiveIndexVault has 1 authored HarvestMachineControl component(s)
- PASS: HarvestStampingGallery has 1 authored HarvestMachineControl component(s)
- PASS: HarvestServiceOutlet has 1 authored HarvestMachineControl component(s)
- PASS: HarvestFreightJunction has 1 authored HarvestMachineControl component(s)
- PASS: HarvestSortingGallery has 1 authored HarvestMachineControl component(s)
- PASS: GarrisonFloodedBarracks has 1 authored HarvestMachineControl component(s)
- PASS: YeastSporeHollows has 1 authored HarvestMachineControl component(s)
- PASS: ExportCatchWorks has 1 authored ExportRescueBank component(s)
- PASS: ExportReflectionGallery has 6 authored ExportReflectionPanel component(s)
- PASS: ExportReflectionGallery has 1 authored ExportRescueBank component(s)
- PASS: ExportHighChain has 1 authored ExportHighChainControl component(s)
- PASS: ExportHighChain has 1 authored ExportBrakeTarget component(s)
- PASS: ExportHighChain has 1 authored ExportRescueBank component(s)
- PASS: ExportLastDispatchViaduct has 2 authored ViaductInspectionScanner component(s)
- PASS: ExportLastDispatchViaduct has 2 authored HarvestMachineControl component(s)
- PASS: Authored ExportLastDispatchViaduct contains grantedItem: LastDispatchCutoff
- PASS: Authored ExportLastDispatchViaduct contains grantedItem: LastDispatchReturnPermit
- PASS: CastleAshenParapets has 3 authored AshenScaffoldDeck component(s)
- PASS: CastleAshenParapets has 2 authored HarvestMachineControl component(s)
- PASS: Authored CastleAshenParapets contains grantedItem: AshParapetsBraced
- PASS: Authored CastleAshenParapets contains grantedItem: AshParapetsReturnPermit
- PASS: HarvestRailSwitchyard has 1 authored RailSwitchyardSignal component(s)
- PASS: YeastProofingCarousel has 1 authored HarvestMachineControl component(s)
- PASS: Authored YeastProofingCarousel contains grantedItem: YeastCarouselReturn
- PASS: HarvestRailSwitchyard has 2 authored HarvestMachineControl component(s)
- PASS: Authored HarvestRailSwitchyard contains forkRouteItem: HarvestSwitchyardHighRail
- PASS: Authored HarvestRailSwitchyard contains grantedItem: HarvestSwitchyardHighRail
- PASS: Authored HarvestRailSwitchyard contains grantedItem: HarvestSwitchyardReturn
- PASS: ExportYard has 1 authored ExportYardDecision component(s)
- PASS: Authored ArchiveIndexVault contains previousItem: ArchiveIndexWest
- PASS: Authored ArchiveIndexVault contains previousItem: ArchiveIndexMiddle
- PASS: Authored ArchiveIndexVault contains requiredItem: ArchiveIndexEast
- PASS: Authored ArchiveIndexVault contains secondaryRequiredItem: WindspanReturnPermit
- PASS: Authored HarvestFreightJunction contains grantedItem: FreightRegisterRead
- PASS: Authored HarvestFreightJunction contains requiredItem: MarginLens
- PASS: Authored HarvestFreightJunction contains secondaryRequiredItem: SecondWind
- PASS: Authored HarvestFreightJunction contains requiredJournalClue: archive-erased-census
- PASS: Authored HarvestFreightJunction contains grantedJournalClue: freight-register-811
- PASS: Authored HarvestSortingGallery contains grantedItem: HarvestLivingBell
- PASS: Authored HarvestSortingGallery contains requiredItem: Millhand
- PASS: Authored HarvestSortingGallery contains secondaryRequiredItem: SecondWind
- PASS: Authored HarvestStampingGallery contains grantedItem: HarvestMasterCutoff
- PASS: Authored HarvestServiceOutlet contains grantedItem: HarvestServicePermit
- PASS: Authored GarrisonFloodedBarracks contains grantedItem: GarrisonCisternPassage
- PASS: Authored YeastSporeHollows contains grantedItem: YeastSporeVentPermit
- PASS: Authored ExportCatchWorks contains bankItem: ExportBankOneSecured
- PASS: Authored ExportCatchWorks contains prerequisiteItem: ExportDiversion
- PASS: Authored ExportCatchWorks contains abilityItem: Millhand
- PASS: Authored ExportReflectionGallery contains bankItem: ExportBankTwoSecured
- PASS: Authored ExportReflectionGallery contains prerequisiteItem: ExportRealReflectionExit
- PASS: Authored ExportReflectionGallery contains abilityItem: MarginLens
- PASS: Authored ExportReflectionGallery contains extraRequiredItem: ExportBankOneSecured
- PASS: Authored ExportHighChain contains bankItem: ExportBankThreeSecured
- PASS: Authored ExportHighChain contains prerequisiteItem: ExportHighChainSecured
- PASS: Authored ExportHighChain contains abilityItem: SecondWind
- PASS: Authored ExportHighChain contains extraRequiredItem: ExportBankTwoSecured
- PASS: Exactly one actual real reflection among six
- PASS: Authored Castle3 contains castle3-first-stack
- PASS: Authored Castle3 contains conversationId: miller-equipment
- PASS: Authored Castle6 contains conversationId: king-contract
- PASS: Authored GarrisonQuietAcre contains conversationId: pip-quiet-acre
- PASS: Authored GarrisonQuietAcre contains conversationId: quiet-acre-collector
- PASS: Authored Castle6 contains conversationId: king-contract
- PASS: GarrisonQuietAcre has 1 authored CleanPlateScene component(s)
- PASS: Castle6 has 1 authored KingSecondWageReveal component(s)
- PASS: Authored Castle6 contains value: king-second-wage-coins
- PASS: Authored GarrisonQuietAcre contains grantedItem: QuietAcreReturnPermit
- PASS: Authored GarrisonQuietAcre contains grantedItem: WhiteCartRoadOpen
- PASS: GarrisonWhiteCartRoad has 1 authored CounterweightDeckDrive component(s)
- PASS: Authored GarrisonWhiteCartRoad contains grantedItem: WhiteCartRoadReturn
- PASS: Authored GarrisonWhiteCartRoad contains requiredItem: FreightPermit
- PASS: Authored GarrisonWhiteCartRoad contains secondaryRequiredItem: Millhand
- PASS: GarrisonEastMillRoof has 1 authored BrindleDropCaptain component(s)
- PASS: GarrisonEastMillRoof has 1 authored BrindleChalkTile component(s)
- PASS: GarrisonEastMillRoof has 1 authored BrindleRoofWatchState component(s)
- PASS: Authored GarrisonEastMillRoof contains grantedItem: BrindleRoofReturn
- PASS: Authored GarrisonEastMillRoof contains conversationId: brindle-roof-duel
- PASS: Authored GarrisonEastMillRoof contains conversationId: brindle-roof-duel
- PASS: Authored GarrisonEastMillRoof contains conversationId: brindle-roof-watch
- PASS: Authored Castle3 contains conversationId: miller-equipment
- PASS: Authored Castle6 contains grantedRouteItem: MillAnnexLatch
- PASS: Authored CastleMillAnnex contains clueId: mill-seed-ledger
- PASS: Authored DropfieldLiftWorks contains conversationId: kit-in-his-own-time
- PASS: Authored ArchiveQuillCourt contains conversationId: quill-correspondence
- PASS: Authored ArchiveQuillCourt contains conversationId: quill-correspondence
- PASS: Authored ArchiveQuillCourt contains conversationId: quill-correspondence
- PASS: Authored ArchiveQuillCourt contains conversationId: quill-correspondence
- PASS: Authored HarvestFreightJunction contains conversationId: brindle-freight
- PASS: Authored HarvestSortingGallery contains conversationId: kit-correction
- PASS: Authored HarvestKitchenVestibule contains conversationId: kitchen-cart
- PASS: Authored HarvestMotherKitchen contains conversationId: mother-kitchen
- PASS: Authored HarvestMotherKitchen contains conversationId: kitchen-red-handle
- PASS: Authored ExportYard contains conversationId: yard-arrival
- PASS: Authored ExportYard contains conversationId: yard-joint-watch
- PASS: Authored ExportEndingSchool contains conversationId: yard-break-drive
- PASS: Authored ExportEndingWatch contains conversationId: yard-watch-order
- PASS: Authored ExportEndingGranaries contains conversationId: yard-granary-order
- PASS: Authored ExportEndingSchool contains conversationId: ending-school
- PASS: Authored ExportEndingSchool contains conversationId: ending-agnes
- PASS: Authored ExportEndingWatch contains conversationId: ending-roof
- PASS: Authored ExportEndingGranaries contains conversationId: ending-quill
- PASS: Producer modeled for gate AirmailReturnPermit
- PASS: Producer modeled for gate AqueductReturnPermit
- PASS: Producer modeled for gate ArchiveBinderyReturn
- PASS: Producer modeled for gate ArchiveIndexInspectionPermit
- PASS: Producer modeled for gate ArchiveMarginSeam
- PASS: Producer modeled for gate AshParapetsReturnPermit
- PASS: Producer modeled for gate BrindleRoofReturn
- PASS: Producer modeled for gate DashPickup
- PASS: Producer modeled for gate ExportBankOneSecured
- PASS: Producer modeled for gate ExportBankThreeSecured
- PASS: Producer modeled for gate ExportBankTwoSecured
- PASS: Producer modeled for gate ExportDiversion
- PASS: Producer modeled for gate ExportEndingBreakDrive
- PASS: Producer modeled for gate ExportEndingOpenGranaries
- PASS: Producer modeled for gate ExportEndingTakeWatch
- PASS: Producer modeled for gate FreightPermit
- PASS: Producer modeled for gate FreightWatchKey
- PASS: Producer modeled for gate GarrisonBellwrightReturn
- PASS: Producer modeled for gate GarrisonCisternPassage
- PASS: Producer modeled for gate GarrisonRoofworksReturn
- PASS: Producer modeled for gate HarvestMasterCutoff
- PASS: Producer modeled for gate HarvestReclaimerReturn
- PASS: Producer modeled for gate HarvestServicePermit
- PASS: Producer modeled for gate HarvestSwitchyardReturn
- PASS: Producer modeled for gate KitchenPassage
- PASS: Producer modeled for gate LastDispatchReturnPermit
- PASS: Producer modeled for gate MarginLens
- PASS: Producer modeled for gate MillAnnexLatch
- PASS: Producer modeled for gate Millhand
- PASS: Producer modeled for gate PalimpsestReturnPermit
- PASS: Producer modeled for gate PumpOverride
- PASS: Producer modeled for gate QuietAcreReturnPermit
- PASS: Producer modeled for gate SecondWind
- PASS: Producer modeled for gate SyrupDecanterBasinFilled
- PASS: Producer modeled for gate SyrupDecanterReturn
- PASS: Producer modeled for gate SyrupEqualizationReturn
- PASS: Producer modeled for gate SyrupReservoirPassage
- PASS: Producer modeled for gate SyrupworksSluiceOpen
- PASS: Producer modeled for gate TetherSpireReturn
- PASS: Producer modeled for gate TransitSeal
- PASS: Producer modeled for gate WhiteCartRoadOpen
- PASS: Producer modeled for gate WhiteCartRoadReturn
- PASS: Producer modeled for gate WindspanReturnPermit
- PASS: Producer modeled for gate YeastCarouselReturn
- PASS: Producer modeled for gate YeastChimneysReturn
- PASS: Producer modeled for gate YeastNurseryRootPassage
- PASS: Producer modeled for gate YeastSporeVentPermit
- PASS: Producer modeled for gate YeastVaultPassage
- PASS: Fresh empty inventory reaches first boss but not post-Dash or Neutral Station
- PASS: Every pre-choice region reachable; no ending committed automatically
- PASS: No purely graph-level one-way trap across pre-choice progression stages
- PASS: Optional Kit patience and correction can be obtained in the modeled pre-diversion sequence; live tests cover expiry
- PASS: Completion reachable independently: ExportEndingBreakDrive
- PASS: Only one ending grant: ExportEndingBreakDrive
- PASS: All nonexclusive rooms reachable and returnable: ExportEndingBreakDrive
- PASS: Completion reachable independently: ExportEndingTakeWatch
- PASS: Only one ending grant: ExportEndingTakeWatch
- PASS: All nonexclusive rooms reachable and returnable: ExportEndingTakeWatch
- PASS: Completion reachable independently: ExportEndingOpenGranaries
- PASS: Only one ending grant: ExportEndingOpenGranaries
- PASS: All nonexclusive rooms reachable and returnable: ExportEndingOpenGranaries
- PASS: Without DashPickup, cannot reach Castle4
- PASS: Without DashPickup, cannot reach Castle7
- PASS: Without DashPickup, cannot reach Castle12
- PASS: Without DashPickup main story cannot complete
- PASS: Without FreightPermit, cannot reach Castle10
- PASS: Without FreightPermit, cannot reach Castle12
- PASS: Without FreightPermit main story cannot complete
- PASS: Without TransitSeal, cannot reach Castle12
- PASS: Without TransitSeal, cannot reach ArchiveFootnotes
- PASS: Without TransitSeal, cannot reach SyrupworksRailhead
- PASS: Without TransitSeal main story cannot complete
- PASS: Without SyrupworksSluiceOpen, cannot reach SyrupworksPumpHall
- PASS: Without SyrupworksSluiceOpen main story cannot complete
- PASS: Without PumpOverride, cannot reach SyrupworksServiceTunnel
- PASS: Without PumpOverride, cannot reach YeastProofingGalleries
- PASS: Without PumpOverride main story cannot complete
- PASS: Without SecondWind, cannot reach DropfieldWindspan
- PASS: Without SecondWind, cannot reach HarvestReceivingHall
- PASS: Without SecondWind main story cannot complete
- PASS: Without WindspanLatch, cannot reach HarvestReceivingHall
- PASS: Without WindspanLatch main story cannot complete
- PASS: Without WindspanReturnPermit, cannot reach HarvestReceivingHall
- PASS: Without WindspanReturnPermit, cannot reach HarvestInspectionOffice
- PASS: Without WindspanReturnPermit main story cannot complete
- PASS: Without HarvestMasterCutoff, cannot reach HarvestFreightJunction
- PASS: Without HarvestMasterCutoff main story cannot complete
- PASS: Without MarginLens, cannot reach ArchiveIndexVault
- PASS: Without MarginLens, cannot reach HarvestSortingGallery
- PASS: Without MarginLens main story cannot complete
- PASS: Without Millhand, cannot reach ArchiveSpecialCollections
- PASS: Without Millhand, cannot reach ExportCatchWorks
- PASS: Without Millhand main story cannot complete
- PASS: Without story-journal:archive-erased-census, cannot reach HarvestSortingGallery
- PASS: Without story-journal:archive-erased-census main story cannot complete
- PASS: Without FreightWatchKey, cannot reach HarvestSortingGallery
- PASS: Without FreightWatchKey main story cannot complete
- PASS: Without KitchenPassage, cannot reach HarvestMotherKitchen
- PASS: Without KitchenPassage main story cannot complete
- PASS: Without ExportDiversion, cannot reach ExportCatchWorks
- PASS: Without ExportDiversion main story cannot complete
- PASS: Without ExportBankOneSecured, cannot reach ExportReflectionGallery
- PASS: Without ExportBankOneSecured, cannot reach ExportYard
- PASS: Without ExportBankOneSecured main story cannot complete
- PASS: Without ExportBankTwoSecured, cannot reach ExportHighChain
- PASS: Without ExportBankTwoSecured, cannot reach ExportYard
- PASS: Without ExportBankTwoSecured main story cannot complete
- PASS: Without ExportBankThreeSecured, cannot reach ExportYard
- PASS: Without ExportBankThreeSecured, cannot reach ExportLastDispatchViaduct
- PASS: Without ExportBankThreeSecured main story cannot complete
- PASS: Main path works without optional branches or Bell, using brake
- PASS: Watch ending works without optional branches or Bell
- PASS: Third ending cannot open without actual mill ledger and Quill exchange
- PASS: Third ending cannot open without Joint Watch

## Scope and next playtest

Run from a newly created slot using normal inputs. Do not use developer-fixture grants. Check the miller after the First Stack, both archive and Dropfields branches before Lot 811, the three rescue banks, and one actual ending. Test deliberate detours and deaths; after the first ending use the pre-choice replay in an empty slot for other endings. Room and boss isolated smoke tests are complementary, not a substitute for a fully enemy-on route.
