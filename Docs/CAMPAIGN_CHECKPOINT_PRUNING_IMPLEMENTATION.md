# Campaign checkpoint pruning - December 26

Joe approved one save point of any kind per room, no extra recovery anchors, difficulty retained.
SHA-256 verified original scene/map backup: Backups/CampaignCheckpointPruning-20261226-134444

| Room | Retained | Former points removed from play |
| --- | --- | ---: |
| CastleStart | Eastern crossing recovery (54.20, 5.74, 0.00) | 3 |
| Castle2 | Western approach beacon (-75.00, 2.74, 0.00) | 2 |
| Castle4 | Tower recovery checkpoint (-74.00, 2.74, 0.00) | 1 |
| Castle5 | Jellyworks entrance beacon (-78.00, 2.74, 0.00) | 2 |
| Castle7 | Intake checkpoint (-75.00, 2.74, 0.00) | 1 |
| Castle9 | Depot recovery checkpoint (-74.00, 2.74, 0.00) | 1 |
| SyrupworksRailhead | Railhead rest beacon (-74.00, 2.74, 0.00) | 1 |
| SyrupworksPressureLock | Pressure lock rest beacon (-74.00, 2.74, 0.00) | 1 |
| CastleGarrisonBattlements | Battlement rest beacon (-78.00, 2.74, 0.00) | 2 |
| YeastProofingGalleries | Proofing entrance beacon (-77.00, 2.74, 0.00) | 1 |
| DropfieldCrosswind | Crosswind entry beacon (-78.00, 2.74, 0.00) | 1 |
| DropfieldLiftWorks | Lift works entry beacon (-78.00, 2.74, 0.00) | 2 |
| DropfieldWindspan | Windspan arrival beacon (-78.00, 2.74, 0.00) | 3 |
| HarvestReceivingHall | Receiving hall rest (-78.00, 2.74, 0.00) | 3 |
| HarvestStampingGallery | Stamping entry rest (-78.00, 2.74, 0.00) | 5 |
| ArchiveFootnotes | Footnotes station rest (-78.00, 2.74, 0.00) | 3 |
| ArchiveSpecialCollections | Collections retry rest (-76.00, 2.74, 0.00) | 1 |
| HarvestSortingGallery | Sorting entry rest (-78.00, 2.74, 0.00) | 5 |
| ExportCatchWorks | Export entry recovery (-78.00, 2.74, 0.00) | 2 |
| ExportReflectionGallery | Reflection entry rest (-78.00, 2.74, 0.00) | 3 |
| ExportHighChain | High chain entry rest (-78.00, 2.74, 0.00) | 3 |
| YeastSporeHollows | Hollows entrance rest (-78.00, 2.74, 0.00) | 4 |
| YeastStarterVault | Keeper approach rest (-46.10, 2.74, 0.00) | 4 |
| GarrisonFloodedBarracks | Barracks arrival rest (-78.00, 2.74, 0.00) | 5 |
| ArchiveIndexVault | Index entrance rest (-78.00, 2.74, 0.00) | 4 |
| SyrupworksCounterflowReservoir | Reservoir arrival rest (-78.00, 2.74, 0.00) | 5 |
| DropfieldTetherSpire | Spire entry rest (-78.00, 2.74, 0.00) | 6 |
| HarvestRejectFoundry | Reclaimer retry rest (-46.50, 2.74, 0.00) | 6 |
| CastleBrokenAqueduct | Aqueduct arrival rest (-78.00, 2.74, 0.00) | 7 |
| ArchiveSealedBindery | Redactor retry rest (-46.50, 2.74, 0.00) | 7 |
| GarrisonRoofworks | Roofworks arrival rest (-78.00, 2.74, 0.00) | 8 |
| GarrisonBellFoundry | Bellwright retry rest (-46.50, 2.74, 0.00) | 7 |
| YeastFermentationChimneys | Chimneys arrival rest (-79.00, 2.74, 0.00) | 8 |
| YeastCultureNursery | Nursery arrival rest (-79.00, 2.74, 0.00) | 9 |
| SyrupworksDecantingGallery | Decanter retry rest (-52.50, 2.74, 0.00) | 9 |
| DropfieldAirmailYards | Airmail arrival rest (-82.40, 2.74, 0.00) | 10 |
| ArchivePalimpsestStacks | Palimpsest arrival rest (-79.00, 2.74, 0.00) | 9 |
| ExportLastDispatchViaduct | Arrival rest (-79.00, 2.74, 0.00) | 9 |
| CastleAshenParapets | Arrival rest (-79.00, 2.74, 0.00) | 9 |
| HarvestRailSwitchyard | Arrival rest (-79.00, 2.74, 0.00) | 9 |
| YeastProofingCarousel | Arrival rest (-79.00, 2.74, 0.00) | 9 |
| GarrisonQuietAcre | Arrival rest (-79.00, 2.74, 0.00) | 7 |
| SyrupworksEqualizationHall | Arrival rest (-79.00, 2.74, 0.00) | 8 |
| GarrisonWhiteCartRoad | Arrival rest (-79.00, 2.74, 0.00) | 7 |
| GarrisonEastMillRoof | Brindle retry rest (-49.50, 2.74, 0.00) | 9 |

Applied 45 of 45 changed scenes, each independently reopened. 221 surplus beacons inactive (not deleted), 68 retained in 70 rooms. Existing collision, enemies, doorways, geometry and object identities preserved. Legacy migration asset contains exact fixed anchors and bounded former variable-trigger coordinates. No user saves accessed. Map and live tests pending.

Atlas verification PASSED: all 70 rooms, 65 REST plus 3 sole RECOVERY checkpoints, 2 rooms with none, identical non-checkpoint map data. All checkpoint caps verified by actual scene components, not names.
