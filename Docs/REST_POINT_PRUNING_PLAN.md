# REST point pacing: one restorative rest per room
December 26 player feedback. **Plan and read-only evidence; no gameplay scenes changed.**

## Inventory
All 70 reachable scenes audited. The baked RoomFootprints landmarks use Checkpoint.RestoresHealth, not name matching. All 70 scene files independently reconcile their positive restoreHealthOnActivate serialized fields plus prefab overrides with the map, exactly. The only Checkpoint prefab defaults to false. 270 full-heal RESTs and 19 mapped non-healing recoveries; 42 rooms exceed the new cap, 204 surplus rests; four rooms have no REST and 24 have exactly one. With one retained in each of the 66 presently restorative rooms, the maximum is 66 (room-specific design can choose fewer). Atlas recovery totals are visible landmarks only.

## Practical design decision
- A REST restores all HP, activates TravelEquipment.OnRest(), and saves. A RECOVERY saves and places the retry anchor but does not grant free HP/gear recovery on activation. Normal death/retry rules remain independent. Do not convert every redundant REST into a new permanent recovery by default; retain only needed recovery points, then prune unnecessary ones after older-save compatibility is verified. Prefer converting rather than deleting on first pass to preserve exact anchor position and existing saves.
- Pick one REST at the major entrance, safe central junction or immediately before the principal boss, rather than simply keeping the first in a scene hierarchy. Consider traversing the room from both directions, existing adjacent-room RESTs, challenge length, actual earned-energy healing, mandatory boss retries and optional branches. In backtracking loops, avoid rewarding frequent full regeneration. Preserve original trigger shapes, collision, fixed anchors, save IDs, puzzle gating and personal save files.
- Use original yellow REST versus blue RECOVERY visuals and toast/map roles; refresh preview artwork, generated footprints/chart and atlas. Verify counts against live enabled Checkpoint components, not only YAML. Check any changed role at low HP/energy, save/reload, actual hazard recovery, death/retry, both room entries, and no lost optional gear grants. Test entire earned opening again with reduced healing before wider rollout.

## Candidate first pilot: five critical-path rooms, five surplus rests
These are explicit proposals pending an authorized gameplay-edit phase, not applied. Verify safe anchors live and migration dependencies before choosing.
| Room | Retain full-heal REST | Convert to non-healing RECOVERY first | Rationale |
| --- | --- | --- | --- |
| Outer Approach (CastleStart) | (54.2, 5.7) | (3.2, 10.4) | Keep rest before mandatory four-wave arena; central physical retry remains. |
| Signal Tower (Castle4) | (-74, 2.3) | (-21.3, 16.4) | Entrance heal; midshaft retry without free reset. |
| Freight Depot (Castle9) | (-74, 2.3) | (18.6, 18.4) | Warehouse start is safer, Cargo Lift has an upper REST close beyond exit. |
| North Railhead | (-74, 2.3) | (7.5, 2.3) | Keep entrance heal; far recovery near adjacent Pressure Lock REST. |
| Pressure Lock | (-74, 2.3) | (-25.5, 20.4) | Start rest; Pump Hall has a pre-fight safe rest that must be verified. |

After pilot: review large-room clusters by region. Rooms with 8–11 rests deserve first attention, especially rooms with safe adjacent travel hubs. Retain long challenge retry anchors selectively after actual two-direction and boss tests rather than blindly deleting all surplus.

## Complete visible inventory and candidate review
| Scene | REST | RECOVERY | Excess REST | Existing REST anchors (world x, y) |
| --- | ---: | ---: | ---: | --- |
| DropfieldAirmailYards | 11 | 0 | 10 | (-82.4, 2.74); (-47.5, 10.74); (-48.8, 2.74); (-33.15, 12.74); (-10.3, 16.74); (9.95, 1.74); (14, 20.74); (43.6, 10.74); (32.05, 24.74); (47.8, 28.74); (-15.5, 46.74) |
| ArchivePalimpsestStacks | 10 | 0 | 9 | (-79, 2.74); (-54.7, 2.74); (-37, 1.74); (-8.4, 2.74); (-47, 22.74); (-23.5, 22.74); (17, 28.74); (-22.5, 34.74); (-73, 38.74); (18, 49.74) |
| CastleAshenParapets | 10 | 0 | 9 | (-79, 2.74); (-61, -0.26); (-46, 2.74); (-29, 2.74); (-16, 19.74); (24, 2.74); (38, 2.74); (-65, 18.74); (-24, 28.74); (38.7, 33.74) |
| ExportLastDispatchViaduct | 10 | 0 | 9 | (-79, 2.74); (-60, -1.26); (-40, 2.74); (-13, 11.74); (25, 2.74); (25, 28.74); (-74, 16.74); (-29, 29.74); (-35, 45.74); (28, 45.74) |
| GarrisonEastMillRoof | 10 | 0 | 9 | (-79, 2.74); (-72.5, 2.74); (-53, 2.74); (-49.5, 2.74); (-50, 21.74); (-23, 29.74); (-5.5, 2.74); (13, 2.74); (34, 23.74); (40, 2.74) |
| HarvestRailSwitchyard | 10 | 0 | 9 | (-79, 2.74); (-55.5, 10.74); (-15.1, 10.74); (-35, 2.74); (23, 2.74); (38.5, 2.74); (-13, 30.74); (-70, 25.74); (-18, 43.74); (33, 40.74) |
| SyrupworksDecantingGallery | 10 | 0 | 9 | (-75.3, 18.74); (-75, 4.74); (-64.7, 16.74); (-52.5, 2.74); (-5.5, 2.74); (3.5, 4.74); (16, -1.26); (38.8, 14.74); (17, 20.74); (37, 28.74) |
| YeastCultureNursery | 10 | 0 | 9 | (-79, 2.74); (-49.65, 10.74); (-35, -1.26); (-19, 15.74); (-1, 19.74); (-14.7, 23.74); (-79, 36.74); (17.6, 23.74); (48, 20.74); (47.8, 29.74) |
| YeastProofingCarousel | 10 | 0 | 9 | (-79, 2.74); (-50.15, 10.74); (-18, 26.74); (20.8, 40.74); (-32, 2.74); (27, 2.74); (31, 44.74); (-77, 28.74); (-18, 43.74); (38.6, 44.74) |
| GarrisonRoofworks | 9 | 0 | 8 | (-78, 2.74); (-8.4, 4.74); (-0.4, 20.74); (-64.5, 22.74); (-46, 26.74); (-11.8, 34.74); (3.8, 38.74); (-37, 46.74); (-82, 56.74) |
| SyrupworksEqualizationHall | 9 | 0 | 8 | (-79, 2.74); (-69.5, 15.74); (-41.05, -2.26); (-23.2, 17.74); (-11.5, 15.74); (15.5, -2.26); (22.7, 4.74); (31, 26.74); (32.5, 30.74) |
| YeastFermentationChimneys | 9 | 0 | 8 | (-79, 2.74); (-66.5, 6.74); (-47, 7.74); (-34, -1.26); (-50.5, 27.74); (-23.5, 33.74); (-7, 46.74); (-79, 46.74); (25.5, 52.74) |
| ArchiveSealedBindery | 8 | 0 | 7 | (-78, 2.74); (-60, -0.26); (-73, 16.74); (-46.5, 2.74); (-5.5, 2.74); (24, 10.74); (0, 24.74); (26, 34.74) |
| CastleBrokenAqueduct | 8 | 0 | 7 | (-78, 2.74); (-57.8, 8.74); (-42.4, 10.74); (-17.5, 2.74); (-17, 12.74); (23, 12.74); (24.6, 22.74); (-4.6, 28.74) |
| GarrisonBellFoundry | 8 | 0 | 7 | (-71.3, 24.74); (-78, 2.74); (-47.05, 18.74); (-46.5, 2.74); (-5.5, 2.74); (24, 10.74); (-1, 28.74); (26, 35.74) |
| GarrisonQuietAcre | 8 | 0 | 7 | (-79, 2.74); (-58.5, 2.74); (-37, 13.74); (-15.4, 2.74); (18, 2.74); (27.5, 18.74); (12, 33.74); (36.2, 2.74) |
| GarrisonWhiteCartRoad | 8 | 0 | 7 | (-79, 2.74); (-71.6, 2.74); (-53.5, 2.74); (-46, 21.74); (-10.6, 2.74); (13.5, 2.74); (23, 21.74); (36.5, 2.74) |
| DropfieldTetherSpire | 7 | 0 | 6 | (-78, 2.74); (-20, 16.74); (-44, 26.74); (-72, 30.74); (-27, 48.74); (-54.8, 54.74); (-24.5, 58.74) |
| HarvestRejectFoundry | 7 | 0 | 6 | (-78, 2.74); (-73, 16.74); (-46.5, 2.74); (-6.6, 2.74); (24, 10.74); (-1, 28.74); (26, 34.74) |
| GarrisonFloodedBarracks | 6 | 0 | 5 | (-78, 2.74); (-47, 10.74); (-17, 12.74); (-15.5, 2.74); (19, 20.74); (5.3, 29.74) |
| SyrupworksCounterflowReservoir | 6 | 0 | 5 | (-78, 2.74); (-49, 10.74); (-24, 12.74); (-4.4, 2.74); (28.8, 24.74); (4.5, 35.74) |
| ArchiveIndexVault | 5 | 0 | 4 | (-78, 2.74); (-56.3, 8.74); (-24.1, 14.74); (0.1, 20.74); (-38.3, 28.74) |
| YeastSporeHollows | 5 | 0 | 4 | (-78, 2.74); (-44, 10.74); (-15.5, 12.74); (-31, 29.74); (28.05, 14.74) |
| YeastStarterVault | 5 | 0 | 4 | (-78, 2.74); (-46.1, 2.74); (-5.8, 2.74); (24.4, 10.74); (-18, 30.74) |
| DropfieldWindspan | 4 | 0 | 3 | (-78, 2.35); (-55, 8.35); (-29.5, 10.35); (27.1, 16.35) |
| ExportHighChain | 4 | 0 | 3 | (-78, 2.74); (-36.5, 10.74); (-31.5, 23.74); (24.1, 30.74) |
| ExportReflectionGallery | 4 | 0 | 3 | (-78, 2.74); (-38.5, 12.74); (-15.2, 14.74); (18.2, 18.74) |
| CastleGarrisonBattlements | 3 | 0 | 2 | (-78, 2.35); (-31, 14.35); (12.8, 2.74) |
| DropfieldLiftWorks | 3 | 0 | 2 | (-78, 2.35); (-28.5, 8.35); (30.2, 21.35) |
| ExportCatchWorks | 3 | 0 | 2 | (-78, 2.74); (-35.2, 12.74); (18.2, 20.74) |
| HarvestSortingGallery | 3 | 3 | 2 | (-78, 2.74); (-31.5, 23.74); (26.8, 22.74) |
| HarvestStampingGallery | 3 | 3 | 2 | (-78, 2.74); (19, 22.74); (-76.1, 40.74) |
| ArchiveFootnotes | 2 | 2 | 1 | (-78, 2.74); (30.2, 27.74) |
| ArchiveSpecialCollections | 2 | 0 | 1 | (-76, 2.74); (-32, 2.74) |
| Castle4 | 2 | 0 | 1 | (-74, 2.35); (-21.3, 16.35) |
| Castle9 | 2 | 0 | 1 | (-74, 2.35); (18.6, 18.35) |
| CastleStart | 2 | 2 | 1 | (54.2, 5.74); (3.15, 10.37) |
| DropfieldCrosswind | 2 | 0 | 1 | (-78, 2.35); (-24.3, 12.35) |
| HarvestReceivingHall | 2 | 2 | 1 | (-78, 2.74); (28.7, 22.74) |
| SyrupworksPressureLock | 2 | 0 | 1 | (-74, 2.35); (-25.5, 20.35) |
| SyrupworksRailhead | 2 | 0 | 1 | (-74, 2.35); (7.5, 2.35) |
| YeastProofingGalleries | 2 | 0 | 1 | (-77, 2.35); (-46.5, 17.35) |
| ArchiveErasedAnnex | 1 | 0 | 0 | (-72, 2.74) |
| ArchiveQuillCourt | 1 | 0 | 0 | (-75.5, 2.74) |
| Castle10 | 1 | 0 | 0 | (-61.8, 18.35) |
| Castle11 | 1 | 0 | 0 | (-74, 2.35) |
| Castle12 | 1 | 0 | 0 | (-73, 2.35) |
| Castle2 | 0 | 3 | 0 |  |
| Castle3 | 1 | 0 | 0 | (-57.4, 2.74) |
| Castle5 | 0 | 3 | 0 |  |
| Castle6 | 1 | 0 | 0 | (-73, 2.35) |
| Castle7 | 1 | 1 | 0 | (25.2, 2.35) |
| Castle8 | 1 | 0 | 0 | (-74, 2.35) |
| CastleMillAnnex | 0 | 0 | 0 |  |
| DropfieldDispatchLanding | 1 | 0 | 0 | (-70, 2.35) |
| DropfieldRoyalDispatch | 1 | 0 | 0 | (-75.5, 2.35) |
| DropfieldWatchPost | 1 | 0 | 0 | (-70, 2.35) |
| ExportEndingGranaries | 1 | 0 | 0 | (-78, 2.74) |
| ExportEndingSchool | 1 | 0 | 0 | (-78, 2.74) |
| ExportEndingWatch | 1 | 0 | 0 | (-78, 2.74) |
| ExportYard | 1 | 0 | 0 | (-78, 2.74) |
| HarvestFreightJunction | 1 | 0 | 0 | (-76, 2.74) |
| HarvestInspectionOffice | 1 | 0 | 0 | (-70, 2.74) |
| HarvestKitchenVestibule | 1 | 0 | 0 | (-75, 2.74) |
| HarvestMotherKitchen | 0 | 0 | 0 |  |
| HarvestPersonnelOffice | 1 | 0 | 0 | (-76, 2.74) |
| HarvestServiceOutlet | 1 | 0 | 0 | (-75, 2.74) |
| SyrupworksPumpHall | 1 | 0 | 0 | (-74, 2.35) |
| SyrupworksServiceTunnel | 1 | 0 | 0 | (-74, 2.35) |
| YeastRestOven | 1 | 0 | 0 | (-70, 2.35) |
 
13:44–13:58 campaign checkpoint rollout: user explicitly approved removing all excess save points (REST and RECOVERY), not just converting them. Unity audited 289 active / 265 REST / 24 RECOVERY. Plan Docs/CampaignCheckpointPruningPlan.json retained 68 markers (65 REST, 3 existing sole non-healing saves; two rooms intentionally none) and retired 221 via inactive GameObjects in 45 scenes. Original scene/map SHA-256 verified backup Backups/CampaignCheckpointPruning-20261226-134444; per-room fingerprints of non-checkpoint colliders/doors/enemies and other geometry unchanged. Full map rebake: 70 rooms, 1040 cells, 1682 ledge runs, 322 landmarks, exact non-checkpoint atlas data unchanged. Actual isolated disk migration passed all 221 old positions and 14 variable-trigger samples, secondary reload, unrelated scene coordinates, earlier 18 anchor repairs and old no-Wall-Jump CastleStart guard (restart beginning rather than bypass skill). All personal slots untouched. Runtime arrival report 135138: 70/70 rooms, all 68 live retained points safe with enemies enabled, four obsolete points did not heal/save and actual death returned to sole checkpoint; Sailback received genuine partial sword damage (2->1). Final fatal fixture did not trigger due hit cooldown; focused same-/cross-room retest changes only fixture to actual environmental fatal damage API with normal reload. 
13:55 read-only critical-path evaluation Docs/CRITICAL_PATH_PROGRESSION_AUDIT.md: 198 links, zero explicit Wall Jump and Double Jump gates, guarded Dash and Second Wind. Proposed Wall Jump→First Stack frontier, Double Jump→Crosswind frontier with physical demonstrations, current lead improvement; no new layout edits yet. Boss drops recommended Bellwright (one-hit cast ward), Decanter (energy trickle), Reclaimer (1HP/30s damage-free); original healing cast currently does not cancel on ordinary hit, so ward blocks first combat HP/knockback without introducing an unapproved new waste penalty. 
