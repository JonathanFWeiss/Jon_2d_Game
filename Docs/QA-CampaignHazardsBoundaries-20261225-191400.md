# Campaign hazards and boundary inventory

Actual 70 reachable rooms, 180 authored hazard components, 78 swimmable water volumes; 70 rooms have at least one potentially open sampled edge.
Read-only actual scene inventory. Edge rays sample a band +/- 5 world units from the camera rectangle, using only stationary, enabled, solid Ground-layer geometry. Open rays are candidates, not proof of an accessible escape; interior cover, unreachable roof cavities and irregular confiners need local playtests. Liquid trigger bounds are reported separately; camera colliders are never counted as solid terrain.

| Scene | WaterHazard | SpikeHazard | BeamHazard | Spikes | Saw | Swim water | Solid edge samples L/R/B/T |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| CastleStart | 1 | 8 | 0 | 0 | 0 | 1 | 20/61, 37/61, 342/342, 4/342 |
| Castle2 | 2 | 7 | 0 | 0 | 0 | 1 | 40/69, 0/69, 91/519, 8/519 |
| Castle3 | 1 | 0 | 0 | 0 | 1 | 1 | 20/61, 0/61, 143/519, 4/519 |
| Castle4 | 1 | 0 | 2 | 0 | 0 | 1 | 32/68, 14/68, 192/216, 114/216 |
| Castle5 | 7 | 17 | 5 | 0 | 0 | 1 | 114/169, 22/169, 131/137, 71/137 |
| Castle6 | 1 | 0 | 0 | 0 | 0 | 1 | 32/32, 26/32, 236/236, 236/236 |
| Castle7 | 1 | 0 | 0 | 0 | 0 | 2 | 34/58, 46/58, 170/236, 104/236 |
| Castle8 | 1 | 1 | 0 | 0 | 0 | 1 | 32/32, 26/32, 92/92, 92/92 |
| Castle9 | 1 | 1 | 0 | 0 | 0 | 1 | 26/62, 56/62, 216/216, 102/216 |
| Castle10 | 1 | 1 | 0 | 0 | 0 | 1 | 50/56, 50/56, 70/70, 70/70 |
| Castle11 | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 142/142, 142/142 |
| Castle12 | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 116/116, 116/116 |
| SyrupworksRailhead | 1 | 1 | 0 | 0 | 0 | 1 | 38/48, 38/48, 236/236, 236/236 |
| SyrupworksPressureLock | 1 | 1 | 0 | 0 | 0 | 1 | 26/70, 56/70, 42/142, 110/142 |
| SyrupworksPumpHall | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 168/168, 168/168 |
| SyrupworksServiceTunnel | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 114/114, 114/114 |
| CastleMillAnnex | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 126/126, 126/126 |
| CastleGarrisonBattlements | 1 | 1 | 0 | 0 | 0 | 1 | 44/56, 26/56, 272/272, 192/272 |
| YeastProofingGalleries | 1 | 1 | 0 | 0 | 0 | 1 | 26/80, 74/80, 160/160, 112/160 |
| YeastRestOven | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 114/114, 114/114 |
| DropfieldCrosswind | 1 | 1 | 0 | 0 | 0 | 1 | 58/72, 58/72, 64/240, 240/240 |
| DropfieldWatchPost | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 90/90, 90/90 |
| DropfieldLiftWorks | 1 | 1 | 0 | 0 | 0 | 1 | 18/74, 62/74, 266/266, 240/266 |
| DropfieldDispatchLanding | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 90/90, 90/90 |
| DropfieldRoyalDispatch | 1 | 1 | 0 | 0 | 0 | 1 | 32/40, 32/40, 142/142, 142/142 |
| DropfieldWindspan | 1 | 1 | 0 | 0 | 0 | 1 | 62/74, 62/74, 240/240, 240/240 |
| HarvestReceivingHall | 1 | 1 | 0 | 0 | 0 | 1 | 66/78, 66/78, 240/240, 240/240 |
| HarvestInspectionOffice | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 76/76, 76/76 |
| HarvestStampingGallery | 1 | 1 | 0 | 0 | 0 | 1 | 98/110, 98/110, 224/224, 224/224 |
| HarvestServiceOutlet | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 124/124, 124/124 |
| ArchiveFootnotes | 1 | 1 | 0 | 0 | 0 | 1 | 78/90, 78/90, 240/240, 240/240 |
| ArchiveQuillCourt | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 126/126, 126/126 |
| ArchiveSpecialCollections | 1 | 1 | 0 | 0 | 0 | 1 | 34/42, 36/42, 166/166, 166/166 |
| ArchiveErasedAnnex | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 92/92, 92/92 |
| HarvestFreightJunction | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 138/138, 138/138 |
| HarvestSortingGallery | 1 | 1 | 0 | 0 | 0 | 1 | 78/90, 78/90, 240/240, 240/240 |
| HarvestKitchenVestibule | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 68/68, 68/68 |
| HarvestPersonnelOffice | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 102/102, 102/102 |
| HarvestMotherKitchen | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 78/78, 78/78 |
| ExportCatchWorks | 1 | 1 | 0 | 0 | 0 | 1 | 66/78, 68/78, 240/240, 240/240 |
| ExportReflectionGallery | 1 | 1 | 0 | 0 | 0 | 1 | 74/86, 76/86, 240/240, 240/240 |
| ExportHighChain | 1 | 1 | 0 | 0 | 0 | 1 | 88/100, 30/100, 240/264, 264/264 |
| ExportYard | 1 | 1 | 0 | 0 | 0 | 1 | 26/36, 26/36, 200/200, 200/200 |
| ExportEndingSchool | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 148/148, 148/148 |
| ExportEndingWatch | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 100/100, 100/100 |
| ExportEndingGranaries | 1 | 1 | 0 | 0 | 0 | 1 | 26/32, 26/32, 130/130, 130/130 |
| YeastSporeHollows | 1 | 1 | 0 | 0 | 0 | 1 | 82/94, 84/94, 240/240, 240/240 |
| YeastStarterVault | 1 | 1 | 0 | 0 | 0 | 1 | 78/86, 78/86, 240/240, 240/240 |
| GarrisonFloodedBarracks | 1 | 1 | 0 | 0 | 0 | 2 | 44/86, 70/86, 80/240, 156/240 |
| ArchiveIndexVault | 1 | 1 | 0 | 0 | 0 | 1 | 82/94, 82/94, 240/240, 240/240 |
| SyrupworksCounterflowReservoir | 1 | 1 | 0 | 0 | 0 | 2 | 68/108, 50/108, 128/260, 176/260 |
| DropfieldTetherSpire | 1 | 1 | 0 | 0 | 0 | 1 | 128/134, 120/134, 160/160, 160/160 |
| HarvestRejectFoundry | 1 | 1 | 0 | 0 | 0 | 1 | 80/86, 80/86, 240/240, 240/240 |
| CastleBrokenAqueduct | 1 | 1 | 0 | 0 | 0 | 2 | 58/96, 80/96, 80/240, 156/240 |
| ArchiveSealedBindery | 1 | 1 | 0 | 0 | 0 | 1 | 80/90, 80/90, 240/240, 240/240 |
| GarrisonRoofworks | 1 | 1 | 0 | 0 | 0 | 1 | 122/128, 122/128, 200/200, 200/200 |
| GarrisonBellFoundry | 1 | 1 | 0 | 0 | 0 | 1 | 92/98, 92/98, 240/240, 240/240 |
| YeastFermentationChimneys | 1 | 1 | 0 | 0 | 0 | 1 | 118/128, 118/128, 240/240, 240/240 |
| YeastCultureNursery | 1 | 1 | 0 | 0 | 0 | 1 | 94/104, 94/104, 280/280, 280/280 |
| SyrupworksDecantingGallery | 1 | 1 | 0 | 0 | 0 | 3 | 80/98, 28/98, 62/288, 288/288 |
| DropfieldAirmailYards | 1 | 1 | 0 | 0 | 0 | 1 | 106/118, 106/118, 66/280, 280/280 |
| ArchivePalimpsestStacks | 1 | 1 | 0 | 0 | 0 | 1 | 106/116, 106/116, 220/220, 220/220 |
| ExportLastDispatchViaduct | 1 | 1 | 0 | 0 | 0 | 1 | 96/110, 96/110, 38/240, 240/240 |
| CastleAshenParapets | 1 | 1 | 0 | 0 | 0 | 1 | 98/108, 98/108, 260/260, 260/260 |
| HarvestRailSwitchyard | 1 | 1 | 0 | 0 | 0 | 1 | 98/104, 98/104, 260/260, 260/260 |
| YeastProofingCarousel | 1 | 1 | 0 | 0 | 0 | 1 | 110/116, 110/116, 270/270, 270/270 |
| GarrisonQuietAcre | 1 | 1 | 0 | 0 | 0 | 1 | 88/98, 88/98, 260/260, 260/260 |
| SyrupworksEqualizationHall | 1 | 1 | 0 | 0 | 0 | 3 | 98/110, 98/110, 120/260, 260/260 |
| GarrisonWhiteCartRoad | 1 | 1 | 0 | 0 | 0 | 1 | 94/104, 94/104, 272/272, 272/272 |
| GarrisonEastMillRoof | 1 | 1 | 0 | 0 | 0 | 1 | 96/106, 96/106, 272/272, 272/272 |

## Physical and visual inventory
- CastleStart: camera rectangle [-87.69, 83.18] x [-2.95, 27.13]; longest sampled unsealed spans L/R/B/T: 18.2/7.9/0.0/142.4 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / CastleStartLowerHazardVisual.
  - SpikeHazard / SpikeTile: active, collider Center: (-72.13, 1.23, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (1): active, collider Center: (91.34, 8.27, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (2): active, collider Center: (92.88, 8.27, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (3): active, collider Center: (94.43, 8.27, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (4): active, collider Center: (96.02, 8.27, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (5): active, collider Center: (97.69, 8.27, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (6): active, collider Center: (24.65, 6.01, 0.00), Extents: (0.27, 0.72, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (7): active, collider Center: (25.22, 5.99, 0.00), Extents: (0.27, 0.72, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: active, collider Center: (28.69, -5.05, 0.00), Extents: (139.54, 2.88, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / CastleStartWaterVisual.
- Castle2: camera rectangle [-87.69, 171.37] x [-7.12, 27.13]; longest sampled unsealed spans L/R/B/T: 10.9/34.3/161.2/227.6 units.
  - WaterHazard / WaterHazard: active, collider Center: (-25.37, -7.20, 0.00), Extents: (102.28, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / Castle2LowerHazardVisual.
  - WaterHazard / LavaHazard : active, collider Center: (-45.44, 7.84, 0.00), Extents: (2.74, 0.96, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / Castle2JunctionLavaVisual.
  - SpikeHazard / SpikeTile: active, collider Center: (-14.44, 4.07, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (1): active, collider Center: (-12.99, 4.07, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (2): active, collider Center: (-4.32, 3.12, 0.00), Extents: (0.27, 0.72, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (3): active, collider Center: (-4.32, 4.73, 0.00), Extents: (0.27, 0.72, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (4): active, collider Center: (-4.32, 6.32, 0.00), Extents: (0.27, 0.72, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (5): active, collider Center: (-4.32, 7.95, 0.00), Extents: (0.27, 0.72, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (6): active, collider Center: (1.08, -0.63, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: active, collider Center: (-24.81, -5.62, 0.00), Extents: (98.86, 2.22, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Castle2WaterVisual.
- Castle3: camera rectangle [-87.69, 171.37] x [-2.95, 27.13]; longest sampled unsealed spans L/R/B/T: 20.2/30.1/187.2/230.6 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / Castle3LowerHazardVisual.
  - MovingSawBlade / Sawblade: active, collider Center: (-66.50, 3.62, 0.00), Extents: (1.88, 1.88, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=sawblade_0 / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: active, collider Center: (28.69, -5.05, 0.00), Extents: (139.54, 2.88, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Castle3WaterVisual.
- Castle4: camera rectangle [-87.00, 21.00] x [-3.00, 31.00]; longest sampled unsealed spans L/R/B/T: 18.0/27.0/12.0/51.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - BeamHazard / Dash curtain - ground: active, collider Center: (-66.50, 6.50, 0.00), Extents: (0.12, 5.50, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=Square / Sprite-Lit-Default.
  - BeamHazard / Dash curtain - raised: active, collider Center: (-49.50, 7.50, 0.00), Extents: (0.12, 4.50, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=Square / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- Castle5: camera rectangle [-90.19, -21.79] x [-2.95, 81.16]; longest sampled unsealed spans L/R/B/T: 20.4/44.8/3.0/18.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / Castle5LowerHazardVisual.
  - WaterHazard / LavaHazard  Variant: active, collider Center: (-58.66, 61.30, 0.00), Extents: (4.65, 1.03, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / TMP_SDF-URP Unlit.
  - WaterHazard / LavaHazard  Variant (1): active, collider Center: (-55.70, 62.24, 0.00), Extents: (4.65, 1.03, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / TMP_SDF-URP Unlit.
  - WaterHazard / LavaHazard  Variant (2): active, collider Center: (-53.11, 63.34, 0.00), Extents: (4.65, 1.03, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / TMP_SDF-URP Unlit.
  - WaterHazard / LavaHazard  Variant (3): active, collider Center: (-52.78, 64.25, 0.00), Extents: (2.12, 1.01, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / TMP_SDF-URP Unlit.
  - WaterHazard / LavaHazard  Variant (4): active, collider Center: (-50.22, 65.77, 0.00), Extents: (2.72, 0.95, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / TMP_SDF-URP Unlit.
  - WaterHazard / LavaHazard  Variant (5): active, collider Center: (-49.03, 66.96, 0.00), Extents: (2.52, 0.78, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / TMP_SDF-URP Unlit.
  - SpikeHazard / SpikeTile: active, collider Center: (-64.90, 1.60, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (1): active, collider Center: (-66.71, 1.29, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (2): active, collider Center: (-63.38, 2.06, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (3): active, collider Center: (-61.89, 2.28, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (4): active, collider Center: (-60.33, 2.30, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (5): active, collider Center: (-58.74, 2.84, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (6): active, collider Center: (-57.10, 3.28, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (7): active, collider Center: (-55.45, 3.53, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (8): active, collider Center: (-54.40, 3.99, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (9): active, collider Center: (-54.61, 37.30, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (10): active, collider Center: (-52.90, 37.38, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (11): active, collider Center: (-51.67, 38.23, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (12): active, collider Center: (-49.68, 38.42, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (13): active, collider Center: (-48.33, 39.38, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (14): active, collider Center: (-46.87, 40.01, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (15): active, collider Center: (-45.32, 40.74, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SpikeHazard / SpikeTile (16): active, collider Center: (-44.13, 40.88, 0.00), Extents: (0.72, 0.27, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - BeamHazard / Beam: active, collider Center: (-72.65, 4.06, 0.00), Extents: (0.11, 3.41, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=Square / Sprite-Lit-Default.
  - BeamHazard / Beam (1): active, collider Center: (-52.60, 40.86, 0.00), Extents: (0.11, 4.41, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=Square / Sprite-Lit-Default.
  - BeamHazard / Beam (2): active, collider Center: (-73.64, 61.52, 0.00), Extents: (0.11, 4.33, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=Square / Sprite-Lit-Default.
  - BeamHazard / Beam (3): active, collider Center: (-49.05, 70.20, 0.00), Extents: (0.11, 4.48, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=Square / Sprite-Lit-Default.
  - BeamHazard / Beam (4): active, collider Center: (-65.65, 18.47, 0.00), Extents: (0.11, 3.41, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=Square / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: active, collider Center: (28.69, -5.05, 0.00), Extents: (139.54, 2.88, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Castle5WaterVisual.
- Castle6: camera rectangle [-87.00, 31.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 0.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- Castle7: camera rectangle [-87.00, 31.00] x [-6.00, 23.00]; longest sampled unsealed spans L/R/B/T: 10.0/6.0/17.0/37.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SwimmableWater / Swimmable Water: active, collider Center: (-53.50, -2.00, 0.00), Extents: (8.50, 3.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
  - SwimmableWater / Second swimmable filter basin: active, collider Center: (6.00, -2.00, 0.00), Extents: (7.00, 3.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- Castle8: camera rectangle [-87.00, -41.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 0.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- Castle9: camera rectangle [-87.00, 21.00] x [-3.00, 28.00]; longest sampled unsealed spans L/R/B/T: 15.0/3.0/0.0/57.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- Castle10: camera rectangle [-87.00, -52.00] x [-3.00, 25.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- Castle11: camera rectangle [-87.00, -16.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- Castle12: camera rectangle [-87.00, -29.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- SyrupworksRailhead: camera rectangle [-87.00, 31.00] x [-5.00, 19.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- SyrupworksPressureLock: camera rectangle [-87.00, -16.00] x [-6.00, 29.00]; longest sampled unsealed spans L/R/B/T: 16.0/6.0/28.0/16.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: active, collider Center: (-54.50, -2.00, 0.00), Extents: (9.50, 3.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- SyrupworksPumpHall: camera rectangle [-87.00, -3.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- SyrupworksServiceTunnel: camera rectangle [-87.00, -30.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- CastleMillAnnex: camera rectangle [-87.00, -24.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- CastleGarrisonBattlements: camera rectangle [-87.00, 49.00] x [-5.00, 23.00]; longest sampled unsealed spans L/R/B/T: 5.0/10.0/0.0/40.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- YeastProofingGalleries: camera rectangle [-87.00, -7.00] x [-3.00, 37.00]; longest sampled unsealed spans L/R/B/T: 24.0/3.0/0.0/24.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- YeastRestOven: camera rectangle [-87.00, -30.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- DropfieldCrosswind: camera rectangle [-87.00, 33.00] x [-6.00, 30.00]; longest sampled unsealed spans L/R/B/T: 6.0/6.0/35.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- DropfieldWatchPost: camera rectangle [-87.00, -42.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- DropfieldLiftWorks: camera rectangle [-100.00, 33.00] x [-5.00, 32.00]; longest sampled unsealed spans L/R/B/T: 23.0/5.0/0.0/13.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- DropfieldDispatchLanding: camera rectangle [-87.00, -42.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- DropfieldRoyalDispatch: camera rectangle [-87.00, -16.00] x [-3.00, 17.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- DropfieldWindspan: camera rectangle [-87.00, 33.00] x [-5.00, 32.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestReceivingHall: camera rectangle [-87.00, 33.00] x [-5.00, 34.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestInspectionOffice: camera rectangle [-87.00, -49.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestStampingGallery: camera rectangle [-87.00, 25.00] x [-5.00, 50.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestServiceOutlet: camera rectangle [-87.00, -25.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ArchiveFootnotes: camera rectangle [-87.00, 33.00] x [-5.00, 40.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ArchiveQuillCourt: camera rectangle [-87.00, -24.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ArchiveSpecialCollections: camera rectangle [-87.00, -4.00] x [-3.00, 18.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ArchiveErasedAnnex: camera rectangle [-87.00, -41.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestFreightJunction: camera rectangle [-87.00, -18.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestSortingGallery: camera rectangle [-87.00, 33.00] x [-5.00, 40.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestKitchenVestibule: camera rectangle [-87.00, -53.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestPersonnelOffice: camera rectangle [-87.00, -36.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestMotherKitchen: camera rectangle [-87.00, -48.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ExportCatchWorks: camera rectangle [-87.00, 33.00] x [-5.00, 34.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ExportReflectionGallery: camera rectangle [-87.00, 33.00] x [-5.00, 38.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ExportHighChain: camera rectangle [-87.00, 45.00] x [-5.00, 45.00]; longest sampled unsealed spans L/R/B/T: 5.0/35.0/12.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ExportYard: camera rectangle [-87.00, 13.00] x [-5.00, 13.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ExportEndingSchool: camera rectangle [-87.00, -13.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ExportEndingWatch: camera rectangle [-87.00, -37.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ExportEndingGranaries: camera rectangle [-87.00, -22.00] x [-3.00, 13.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- YeastSporeHollows: camera rectangle [-87.00, 33.00] x [-5.00, 42.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- YeastStarterVault: camera rectangle [-87.00, 33.00] x [-3.00, 40.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- GarrisonFloodedBarracks: camera rectangle [-87.00, 33.00] x [-8.00, 35.00]; longest sampled unsealed spans L/R/B/T: 12.0/8.0/51.0/42.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
  - SwimmableWater / Deep barracks cistern: active, collider Center: (-38.00, -2.30, 0.00), Extents: (19.00, 3.70, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ArchiveIndexVault: camera rectangle [-87.00, 33.00] x [-5.00, 42.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: active, collider Center: (32.76, -8.91, 0.00), Extents: (152.75, 1.56, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- SyrupworksCounterflowReservoir: camera rectangle [-87.00, 43.00] x [-12.00, 42.00]; longest sampled unsealed spans L/R/B/T: 12.0/29.0/48.0/42.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
  - SwimmableWater / Deep settling tank syrup: active, collider Center: (-37.00, -4.30, 0.00), Extents: (31.00, 5.70, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- DropfieldTetherSpire: camera rectangle [-87.00, -7.00] x [-3.00, 64.00]; longest sampled unsealed spans L/R/B/T: 3.0/4.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestRejectFoundry: camera rectangle [-87.00, 33.00] x [-3.00, 40.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- CastleBrokenAqueduct: camera rectangle [-87.00, 33.00] x [-8.00, 40.00]; longest sampled unsealed spans L/R/B/T: 11.0/8.0/51.0/42.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
  - SwimmableWater / Aqueduct drainable rainwater: active, collider Center: (-38.00, -1.30, 0.00), Extents: (19.00, 4.70, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ArchiveSealedBindery: camera rectangle [-87.00, 33.00] x [-5.00, 40.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- GarrisonRoofworks: camera rectangle [-87.00, 13.00] x [-3.00, 61.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- GarrisonBellFoundry: camera rectangle [-87.00, 33.00] x [-3.00, 46.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- YeastFermentationChimneys: camera rectangle [-87.00, 33.00] x [-5.00, 59.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- YeastCultureNursery: camera rectangle [-87.00, 53.00] x [-5.00, 47.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- SyrupworksDecantingGallery: camera rectangle [-87.00, 57.00] x [-9.00, 40.00]; longest sampled unsealed spans L/R/B/T: 9.0/35.0/92.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
  - SwimmableWater / Physical swimming volume: active, collider Center: (-28.50, 1.07, 0.00), Extents: (20.00, 0.05, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
  - SwimmableWater / Physical swimming volume: active, collider Center: (20.50, -4.73, 0.00), Extents: (14.50, 3.23, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- DropfieldAirmailYards: camera rectangle [-87.00, 53.00] x [-6.00, 53.00]; longest sampled unsealed spans L/R/B/T: 6.0/6.0/43.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ArchivePalimpsestStacks: camera rectangle [-87.00, 23.00] x [-5.00, 53.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- ExportLastDispatchViaduct: camera rectangle [-87.00, 33.00] x [-6.00, 49.00]; longest sampled unsealed spans L/R/B/T: 6.0/6.0/80.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- CastleAshenParapets: camera rectangle [-87.00, 43.00] x [-5.00, 49.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- HarvestRailSwitchyard: camera rectangle [-87.00, 43.00] x [-3.00, 49.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- YeastProofingCarousel: camera rectangle [-87.00, 48.00] x [-3.00, 55.00]; longest sampled unsealed spans L/R/B/T: 3.0/3.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- GarrisonQuietAcre: camera rectangle [-87.00, 43.00] x [-5.00, 44.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- SyrupworksEqualizationHall: camera rectangle [-87.00, 43.00] x [-6.00, 49.00]; longest sampled unsealed spans L/R/B/T: 6.0/6.0/28.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
  - SwimmableWater / West settling tank physical swimming volume: active, collider Center: (-52.00, 5.00, 0.00), Extents: (14.00, 9.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
  - SwimmableWater / East receiving tank physical swimming volume: active, collider Center: (6.00, -1.00, 0.00), Extents: (14.00, 3.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- GarrisonWhiteCartRoad: camera rectangle [-87.00, 49.00] x [-5.00, 47.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
- GarrisonEastMillRoof: camera rectangle [-87.00, 49.00] x [-5.00, 48.00]; longest sampled unsealed spans L/R/B/T: 5.0/5.0/0.0/0.0 units.
  - WaterHazard / WaterHazard: inactive, collider Center: (32.76, -8.91, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=n/a, offset=(0.00, 0.00), art=Square / no material.
  - SpikeHazard / SpikeTile: inactive, collider Center: (-72.14, 1.79, 0.00), Extents: (0.00, 0.00, 0.00) trigger=False, damage=1, delay=0.50, offset=(0.00, 0.00), art=FloorSpikes / Sprite-Lit-Default.
  - SwimmableWater / Swimmable Water: inactive, collider Center: (28.34, -4.35, 0.00), Extents: (0.00, 0.00, 0.00) trigger=True, damage=n/a, delay=n/a, offset=n/a, art=Square / Sprites-Default.
