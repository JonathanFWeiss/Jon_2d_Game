# Reachable room gameplay audit

Generated from enabled reachable Unity scenes, 2026-12-25 14:07 local time.

The room-design target is 3–8 camera-screen equivalents, several meaningful traversal/combat beats and roughly 4–10 individually placed enemies for most adventure rooms. Refuge, reward, combat-arena and deliberately short traversal connector rooms are intentional exceptions. Cargo Lift is a post-sorting-hall traversal connector with its own moving carriage, not a second dense combat room. The values below are approximate diagnostics, not proof of a playable route, enemy fairness, actual encounter count, or quality. Camera area uses the authored confiner polygon and a 16:9 gameplay camera; some disconnected or unused space may be included. Exposed ledge runs count contiguous tile-top surfaces two cells or longer, including boundary surfaces; Enemy placements include active objects and targets referenced by enabled encounter zones, excluding unrelated inactive template enemies. Moving platform count includes mechanisms activated by a persistent sluice valve. Planned gauntlet spawns are separate; bounce creatures and combat helpers may still count as EnemyBase placements.

| Area | Room | Kind | World W × H | Approx. screens | Top runs | Enemy placements (active) | Planned gauntlet spawns | Checkpoints | Moving platforms | Doors | Coin components | Review |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| Siege Castle | Outer Approach | Adventure | 171 × 30 | 21.7 | 58 | 18 (14) | 9 | 4 | 4 | 2 | 6 | Geometry / enemy baseline |
| Siege Castle | Castle Crossroads | Adventure | 259 × 34 | 24.0 | 29 | 19 (19) | 0 | 3 | 5 | 6 | 1 | Geometry / enemy baseline |
| Donut Garrison | Donut Garrison | Refuge / reward | 118 × 16 | 7.4 | 6 | 0 (0) | 0 | 1 | 0 | 6 | 1 | Purposeful exception |
| Siege Castle | First Stack Keep | Arena | 259 × 30 | 19.6 | 12 | 1 (1) | 1 | 1 | 2 | 2 | 2 | Purposeful exception |
| Siege Castle | Jellyworks | Adventure | 68 × 84 | 14.8 | 43 | 57 (57) | 0 | 3 | 0 | 2 | 2 | Geometry / enemy baseline |
| Syrupworks | Syrupworks Intake | Adventure | 118 × 29 | 10.7 | 16 | 9 (0) | 0 | 2 | 1 | 3 | 3 | Geometry / enemy baseline |
| Siege Castle | Broken Aqueduct | Adventure | 120 × 48 | 19.3 | 32 | 13 (0) | 0 | 8 | 2 | 2 | 3 | Geometry / enemy baseline |
| Donut Garrison | Ruined Battlements | Adventure | 136 × 28 | 15.0 | 21 | 10 (0) | 0 | 3 | 0 | 7 | 2 | Geometry / enemy baseline |
| Donut Garrison | Mill Annex | Refuge / reward | 63 × 16 | 4.0 | 3 | 0 (0) | 0 | 0 | 0 | 3 | 1 | Purposeful exception |
| Pancake Dropfields | Windspan | Adventure | 120 × 37 | 17.5 | 24 | 12 (0) | 0 | 4 | 0 | 3 | 3 | Geometry / enemy baseline |
| Donut Garrison | Bell Foundry | Adventure | 120 × 49 | 23.2 | 29 | 13 (1) | 0 | 8 | 2 | 2 | 4 | Geometry / enemy baseline |
| Donut Garrison | Quiet Acre | Adventure | 130 × 49 | 25.1 | 58 | 14 (0) | 0 | 8 | 1 | 3 | 4 | Geometry / enemy baseline |
| Donut Garrison | Roofworks | Adventure | 100 × 64 | 25.3 | 31 | 14 (0) | 0 | 9 | 2 | 2 | 4 | Geometry / enemy baseline |
| Siege Castle | Signal Tower | Adventure | 108 × 34 | 10.9 | 22 | 10 (2) | 0 | 2 | 0 | 3 | 2 | Geometry / enemy baseline |
| Siege Castle | Sky Archive | Refuge / reward | 46 × 16 | 2.9 | 7 | 0 (0) | 0 | 1 | 0 | 2 | 0 | Purposeful exception |
| Siege Castle | Freight Depot | Adventure | 108 × 31 | 9.8 | 15 | 10 (0) | 0 | 2 | 1 | 4 | 2 | Geometry / enemy baseline |
| Siege Castle | Ashen Parapets | Adventure | 130 × 54 | 27.7 | 49 | 15 (0) | 0 | 10 | 2 | 2 | 5 | Geometry / enemy baseline |
| Pancake Dropfields | Royal Dispatch | Arena | 71 × 20 | 5.6 | 4 | 1 (1) | 0 | 1 | 2 | 2 | 0 | Purposeful exception |
| Donut Garrison | East Mill Roof | Adventure | 136 × 53 | 28.4 | 57 | 15 (1) | 0 | 10 | 2 | 2 | 5 | Geometry / enemy baseline |
| Donut Garrison | Flooded Barracks | Adventure | 120 × 43 | 16.8 | 31 | 12 (0) | 0 | 6 | 1 | 3 | 3 | Geometry / enemy baseline |
| Donut Garrison | White Cart Road | Adventure | 136 × 52 | 27.9 | 56 | 14 (0) | 0 | 8 | 3 | 2 | 5 | Geometry / enemy baseline |
| Harvestworks | Receiving Hall | Adventure | 120 × 39 | 18.5 | 24 | 11 (0) | 0 | 4 | 0 | 2 | 3 | Geometry / enemy baseline |
| Syrupworks | Pressure Lock | Adventure | 71 × 35 | 8.8 | 14 | 6 (0) | 0 | 2 | 1 | 4 | 2 | Geometry / enemy baseline |
| Yeast Warrens | Starter Vault | Adventure | 120 × 43 | 20.4 | 26 | 12 (1) | 0 | 5 | 1 | 4 | 3 | Geometry / enemy baseline |
| Siege Castle | Cargo Lift | Traversal connector | 35 × 28 | 3.9 | 4 | 0 (0) | 0 | 1 | 1 | 2 | 1 | Purposeful exception |
| Pancake Dropfields | Dispatch Landing | Refuge / reward | 45 × 16 | 2.8 | 2 | 0 (0) | 0 | 1 | 0 | 3 | 1 | Purposeful exception |
| Harvestworks | Inspection Office | Refuge / reward | 38 × 16 | 2.4 | 2 | 0 (0) | 0 | 1 | 0 | 3 | 1 | Purposeful exception |
| Syrupworks | Counterflow Reservoir | Adventure | 130 × 54 | 23.3 | 38 | 13 (0) | 0 | 6 | 2 | 3 | 3 | Geometry / enemy baseline |
| Syrupworks | Pump Hall | Arena | 84 × 16 | 5.3 | 2 | 1 (1) | 0 | 1 | 0 | 3 | 1 | Purposeful exception |
| Syrupworks | North Railhead | Adventure | 118 × 24 | 11.2 | 24 | 9 (0) | 0 | 2 | 0 | 3 | 2 | Geometry / enemy baseline |
| Yeast Warrens | Fermentation Chimneys | Adventure | 120 × 64 | 30.3 | 46 | 12 (0) | 0 | 9 | 1 | 3 | 5 | Geometry / enemy baseline |
| Yeast Warrens | Proofing Carousel | Adventure | 135 × 58 | 30.9 | 52 | 14 (0) | 0 | 10 | 3 | 2 | 5 | Geometry / enemy baseline |
| Yeast Warrens | Spore Hollows | Adventure | 120 × 47 | 22.3 | 32 | 10 (0) | 0 | 5 | 2 | 3 | 3 | Geometry / enemy baseline |
| Waffle Archive | Index Vault | Adventure | 120 × 47 | 22.3 | 26 | 12 (0) | 0 | 5 | 1 | 2 | 3 | Geometry / enemy baseline |
| Siege Castle | Transit Customs | Arena | 71 × 16 | 4.5 | 2 | 0 (0) | 3 | 1 | 0 | 2 | 0 | Purposeful exception |
| Siege Castle | Neutral Station | Refuge / reward | 58 × 16 | 3.7 | 2 | 0 (0) | 0 | 1 | 0 | 3 | 0 | Purposeful exception |
| Pancake Dropfields | Lift Works | Adventure | 133 × 37 | 19.4 | 26 | 12 (0) | 0 | 3 | 2 | 2 | 3 | Geometry / enemy baseline |
| Pancake Dropfields | Tether Spire | Adventure | 80 × 67 | 21.0 | 31 | 12 (0) | 0 | 7 | 2 | 3 | 3 | Geometry / enemy baseline |
| Harvestworks | Stamping Gallery | Adventure | 112 × 55 | 24.3 | 32 | 13 (0) | 0 | 6 | 0 | 2 | 4 | Geometry / enemy baseline |
| Syrupworks | Decanting Gallery | Adventure | 144 × 49 | 25.9 | 40 | 16 (1) | 0 | 10 | 2 | 3 | 5 | Geometry / enemy baseline |
| Syrupworks | Equalization Hall | Adventure | 130 × 55 | 28.2 | 63 | 13 (0) | 0 | 9 | 4 | 2 | 5 | Geometry / enemy baseline |
| Syrupworks | Service Tunnel | Refuge / reward | 57 × 16 | 3.6 | 2 | 0 (0) | 0 | 1 | 0 | 4 | 0 | Purposeful exception |
| Yeast Warrens | Culture Nursery | Adventure | 140 × 52 | 28.7 | 44 | 14 (0) | 0 | 10 | 0 | 3 | 5 | Geometry / enemy baseline |
| Yeast Warrens | Proofing Galleries | Adventure | 80 × 40 | 10.4 | 17 | 9 (0) | 0 | 2 | 2 | 4 | 2 | Geometry / enemy baseline |
| Yeast Warrens | Rest Oven | Refuge / reward | 57 × 16 | 3.6 | 2 | 0 (0) | 0 | 1 | 0 | 4 | 1 | Purposeful exception |
| Waffle Archive | City of Footnotes | Adventure | 120 × 45 | 21.3 | 24 | 13 (0) | 0 | 4 | 2 | 4 | 3 | Geometry / enemy baseline |
| Pancake Dropfields | Windward Airmail Yards | Adventure | 140 × 59 | 32.6 | 51 | 15 (0) | 0 | 11 | 1 | 2 | 5 | Geometry / enemy baseline |
| Pancake Dropfields | Crosswind Trenches | Adventure | 120 × 36 | 17.0 | 28 | 12 (0) | 0 | 2 | 0 | 3 | 2 | Geometry / enemy baseline |
| Pancake Dropfields | Watch Post | Refuge / reward | 45 × 16 | 2.8 | 2 | 0 (0) | 0 | 1 | 0 | 3 | 1 | Purposeful exception |
| Harvestworks | Service Outlet | Refuge / reward | 62 × 16 | 3.9 | 2 | 0 (0) | 0 | 1 | 0 | 4 | 1 | Purposeful exception |
| Waffle Archive | Erased Annex | Refuge / reward | 46 × 16 | 2.9 | 2 | 0 (0) | 0 | 1 | 0 | 3 | 1 | Purposeful exception |
| Waffle Archive | Quill's Reading Court | Refuge / reward | 63 × 16 | 4.0 | 2 | 0 (0) | 0 | 1 | 0 | 4 | 1 | Purposeful exception |
| Harvestworks | Freight Junction | Refuge / reward | 69 × 16 | 4.4 | 2 | 0 (0) | 0 | 1 | 0 | 4 | 1 | Purposeful exception |
| Harvestworks | Rail Switchyard | Adventure | 130 × 52 | 26.7 | 54 | 14 (0) | 0 | 10 | 2 | 2 | 5 | Geometry / enemy baseline |
| Waffle Archive | Sealed Bindery | Adventure | 120 × 45 | 21.3 | 31 | 14 (1) | 0 | 8 | 3 | 3 | 4 | Geometry / enemy baseline |
| Waffle Archive | Special Collections | Arena | 83 × 21 | 6.9 | 4 | 1 (1) | 0 | 2 | 0 | 3 | 0 | Purposeful exception |
| Export Gate | The Yard | Refuge / reward | 100 × 18 | 7.1 | 2 | 0 (0) | 0 | 1 | 0 | 6 | 0 | Purposeful exception |
| Harvestworks | Reject Foundry | Adventure | 120 × 43 | 20.4 | 25 | 13 (1) | 0 | 7 | 2 | 2 | 3 | Geometry / enemy baseline |
| Harvestworks | Sorting Gallery | Adventure | 120 × 45 | 21.3 | 31 | 13 (0) | 0 | 6 | 1 | 3 | 3 | Geometry / enemy baseline |
| Waffle Archive | Palimpsest Stacks | Adventure | 110 × 58 | 25.2 | 41 | 14 (0) | 0 | 10 | 3 | 2 | 5 | Geometry / enemy baseline |
| Export Gate | River Pumps | Refuge / reward | 65 × 16 | 4.1 | 2 | 0 (0) | 0 | 1 | 0 | 1 | 0 | Purposeful exception |
| Export Gate | School and Gate | Refuge / reward | 74 × 16 | 4.7 | 2 | 0 (0) | 0 | 1 | 0 | 1 | 0 | Purposeful exception |
| Export Gate | Next Watch | Refuge / reward | 50 × 16 | 3.2 | 2 | 0 (0) | 0 | 1 | 0 | 1 | 0 | Purposeful exception |
| Export Gate | High Chain | Adventure | 132 × 50 | 26.0 | 31 | 9 (0) | 0 | 4 | 1 | 3 | 3 | Geometry / enemy baseline |
| Export Gate | Last Dispatch Viaduct | Adventure | 120 × 55 | 26.0 | 53 | 15 (0) | 0 | 10 | 3 | 2 | 5 | Geometry / enemy baseline |
| Harvestworks | Kitchen Vestibule | Refuge / reward | 34 × 16 | 2.1 | 2 | 0 (0) | 0 | 1 | 0 | 2 | 1 | Purposeful exception |
| Harvestworks | Personnel Office | Refuge / reward | 51 × 16 | 3.2 | 2 | 0 (0) | 0 | 1 | 0 | 2 | 1 | Purposeful exception |
| Export Gate | Reflection Gallery | Adventure | 120 × 43 | 20.4 | 30 | 9 (0) | 0 | 4 | 0 | 2 | 3 | Geometry / enemy baseline |
| Harvestworks | Mother's Kitchen | Refuge / reward | 39 × 16 | 2.5 | 2 | 0 (0) | 0 | 0 | 0 | 2 | 0 | Purposeful exception |
| Export Gate | Catch Works | Adventure | 120 × 39 | 18.5 | 22 | 9 (0) | 0 | 3 | 0 | 2 | 2 | Geometry / enemy baseline |

70 rooms measured; 44 adventure rooms meet the approximate size/enemy baseline, 0 flagged for review.

**Review first:** None by these metrics.

**Large-room pacing check:** Outer Approach, Castle Crossroads, Jellyworks, Broken Aqueduct, Ruined Battlements, Windspan, Bell Foundry, Quiet Acre, Roofworks, Ashen Parapets, East Mill Roof, Flooded Barracks, White Cart Road, Receiving Hall, Starter Vault, Counterflow Reservoir, Fermentation Chimneys, Proofing Carousel, Spore Hollows, Index Vault, Lift Works, Tether Spire, Stamping Gallery, Decanting Gallery, Equalization Hall, Culture Nursery, City of Footnotes, Windward Airmail Yards, Crosswind Trenches, Rail Switchyard, Sealed Bindery, Reject Foundry, Sorting Gallery, Palimpsest Stacks, High Chain, Last Dispatch Viaduct, Reflection Gallery, Catch Works. Verify long routes, checkpoint spacing and true enemy-on difficulty rather than assuming more enemies are better.

Recommended next step: review flagged rooms in gameplay, add differentiated routes and properly spaced combat rather than increasing count alone. Keep safe narrative stops small when that improves pacing. Only actual-input playtesting establishes traversability.
