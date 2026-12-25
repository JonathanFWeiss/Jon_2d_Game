# Room combat and recovery pacing audit

Generated alongside the geometry audit from the actual reachable Unity scene actors. Ordinary roster and majors use exact BestiaryCatalog.Resolve concrete classes; unmatched EnemyBase subclasses may be hazards, helpers or genuinely undocumented enemies. Contact-damage settings identify review candidates, not proof of a hostile encounter. Gauntlets count the planned prefab roster separately. Full-healing REST anchors and non-healing RECOVERY anchors are distinguished by actual Checkpoint.RestoresHealth. No changes to scenes, save data or the existing geometry report.

| Region | Room | Kind | Screens | Ordinary | Major | Unmatched (contact) | Planned ordinary/major/unmatched | REST | RECOVERY | Ordinary / REST | Roster | Unmatched types |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | --- | --- |
| Siege Castle | Outer Approach | Adventure | 21.7 | 6 | 0 | 12 (12) | 8/1/0 | 2 | 2 | 3.0 | Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 3 | DestructibleWall: 1, FallingRock: 1, SpikeHazard: 8, Thrower child SpikeBall (projectile): 2 |
| Siege Castle | Castle Crossroads | Adventure | 24.0 | 9 | 0 | 10 (10) | 0/0/0 | 0 | 3 | - | Jetpack Pancake: 1, Pancake Thrower: 3, Syrup Slime: 5 | SpikeHazard: 7, Thrower child SpikeBall (projectile): 3 |
| Donut Garrison | Donut Garrison | Refuge / reward | 7.4 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Siege Castle | First Stack Keep | Arena | 19.6 | 0 | 0 | 1 (1) | 0/1/0 | 1 | 0 | 0.0 |  | MovingSawBlade: 1 |
| Siege Castle | Jellyworks | Adventure | 14.8 | 2 | 0 | 55 (24) | 0/0/0 | 0 | 3 | - | Pancake Shouter: 1, Pancake Thrower: 1 | BeamHazard: 5, DestructibleWall: 1, PogoableObject: 31, SpikeHazard: 17, Thrower child SpikeBall (projectile): 1 |
| Syrupworks | Syrupworks Intake | Adventure | 10.7 | 7 | 0 | 2 (2) | 0/0/0 | 1 | 1 | 7.0 | Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 3 | Thrower child SpikeBall (projectile): 2 |
| Siege Castle | Broken Aqueduct | Adventure | 19.3 | 11 | 0 | 2 (2) | 0/0/0 | 8 | 0 | 1.4 | Ground Crow: 2, Jetpack Pancake: 2, Pancake Thrower: 2, Pancake Warrior: 1, Shellback Beetle: 2, Sluice Shell: 2 | Thrower child SpikeBall (projectile): 2 |
| Donut Garrison | Ruined Battlements | Adventure | 15.0 | 8 | 0 | 2 (2) | 0/0/0 | 3 | 0 | 2.7 | Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 4 | Thrower child SpikeBall (projectile): 2 |
| Donut Garrison | Mill Annex | Refuge / reward | 4.0 | 0 | 0 | 0 (0) | 0/0/0 | 0 | 0 | - |  |  |
| Pancake Dropfields | Windspan | Adventure | 17.5 | 9 | 0 | 3 (3) | 0/0/0 | 4 | 0 | 2.3 | Jetpack Pancake: 2, Pancake Thrower: 3, Pancake Warrior: 4 | Thrower child SpikeBall (projectile): 3 |
| Donut Garrison | Bell Foundry | Adventure | 23.2 | 10 | 1 | 2 (2) | 0/0/0 | 8 | 0 | 1.3 | Belfry Ticker: 2, Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 3, Shellback Beetle: 1, The Bellwright: 1 | Thrower child SpikeBall (projectile): 2 |
| Donut Garrison | Quiet Acre | Adventure | 25.1 | 11 | 0 | 3 (3) | 0/0/0 | 8 | 0 | 1.4 | Ground Crow: 2, Pancake Thrower: 3, Pancake Warrior: 4, Shellback Beetle: 2 | Thrower child SpikeBall (projectile): 3 |
| Donut Garrison | Roofworks | Adventure | 25.3 | 12 | 0 | 2 (2) | 0/0/0 | 9 | 0 | 1.3 | Belfry Ticker: 4, Ground Crow: 1, Jetpack Pancake: 2, Pancake Thrower: 2, Pancake Warrior: 2, Shellback Beetle: 1 | Thrower child SpikeBall (projectile): 2 |
| Siege Castle | Signal Tower | Adventure | 10.9 | 6 | 0 | 4 (4) | 0/0/0 | 2 | 0 | 3.0 | Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 2 | BeamHazard: 2, Thrower child SpikeBall (projectile): 2 |
| Siege Castle | Sky Archive | Refuge / reward | 2.9 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Siege Castle | Freight Depot | Adventure | 9.8 | 8 | 0 | 2 (2) | 0/0/0 | 2 | 0 | 4.0 | Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 4 | Thrower child SpikeBall (projectile): 2 |
| Siege Castle | Ashen Parapets | Adventure | 27.7 | 12 | 0 | 3 (3) | 0/0/0 | 10 | 0 | 1.2 | Belfry Ticker: 1, Ground Crow: 2, Jetpack Pancake: 1, Pancake Thrower: 3, Pancake Warrior: 4, Shellback Beetle: 1 | Thrower child SpikeBall (projectile): 3 |
| Pancake Dropfields | Royal Dispatch | Arena | 5.6 | 0 | 1 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 | Pancake King: 1 |  |
| Donut Garrison | East Mill Roof | Adventure | 28.4 | 11 | 1 | 3 (3) | 0/0/0 | 10 | 0 | 1.1 | Captain Brindle: 1, Ground Crow: 2, Jetpack Pancake: 1, Pancake Thrower: 3, Pancake Warrior: 3, Shellback Beetle: 2 | Thrower child SpikeBall (projectile): 3 |
| Donut Garrison | Flooded Barracks | Adventure | 16.8 | 10 | 0 | 2 (2) | 0/0/0 | 6 | 0 | 1.7 | Cistern Skater: 2, Ground Crow: 1, Jetpack Pancake: 2, Pancake Thrower: 2, Pancake Warrior: 2, Shellback Beetle: 1 | Thrower child SpikeBall (projectile): 2 |
| Donut Garrison | White Cart Road | Adventure | 27.9 | 11 | 0 | 3 (3) | 0/0/0 | 8 | 0 | 1.4 | Ground Crow: 2, Pancake Thrower: 3, Pancake Warrior: 4, Shellback Beetle: 2 | Thrower child SpikeBall (projectile): 3 |
| Harvestworks | Receiving Hall | Adventure | 18.5 | 9 | 0 | 2 (2) | 0/0/0 | 2 | 2 | 4.5 | Inspection Automaton: 2, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 3, Syrup Slime: 1 | Thrower child SpikeBall (projectile): 2 |
| Syrupworks | Pressure Lock | Adventure | 8.8 | 5 | 0 | 1 (1) | 0/0/0 | 2 | 0 | 2.5 | Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 1, Pancake Warrior: 2 | Thrower child SpikeBall (projectile): 1 |
| Yeast Warrens | Starter Vault | Adventure | 20.4 | 9 | 1 | 2 (2) | 0/0/0 | 5 | 0 | 1.8 | Bellows Mite: 4, Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Shellback Beetle: 1, Sourdough Keeper: 1 | Thrower child SpikeBall (projectile): 2 |
| Siege Castle | Cargo Lift | Traversal connector | 3.9 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Pancake Dropfields | Dispatch Landing | Refuge / reward | 2.8 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Harvestworks | Inspection Office | Refuge / reward | 2.4 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Syrupworks | Counterflow Reservoir | Adventure | 23.3 | 11 | 0 | 2 (2) | 0/0/0 | 6 | 0 | 1.8 | Ground Crow: 1, Jetpack Pancake: 2, Pancake Thrower: 2, Pancake Warrior: 1, Shellback Beetle: 1, Silt Lantern: 4 | Thrower child SpikeBall (projectile): 2 |
| Syrupworks | Pump Hall | Arena | 5.3 | 0 | 1 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 | Pressure Regulator: 1 |  |
| Syrupworks | North Railhead | Adventure | 11.2 | 7 | 0 | 2 (2) | 0/0/0 | 2 | 0 | 3.5 | Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 4 | Thrower child SpikeBall (projectile): 2 |
| Yeast Warrens | Fermentation Chimneys | Adventure | 30.3 | 11 | 0 | 1 (1) | 0/0/0 | 9 | 0 | 1.2 | Bellows Mite: 3, Jetpack Pancake: 1, Pancake Thrower: 1, Shellback Beetle: 2, Yeast Sailback: 4 | Thrower child SpikeBall (projectile): 1 |
| Yeast Warrens | Proofing Carousel | Adventure | 30.9 | 12 | 0 | 2 (2) | 0/0/0 | 10 | 0 | 1.2 | Belfry Ticker: 1, Bellows Mite: 3, Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Shellback Beetle: 2, Yeast Sailback: 2 | Thrower child SpikeBall (projectile): 2 |
| Yeast Warrens | Spore Hollows | Adventure | 22.3 | 9 | 0 | 1 (1) | 0/0/0 | 5 | 0 | 1.8 | Bellows Mite: 4, Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 1, Shellback Beetle: 1, Syrup Slime: 1 | Thrower child SpikeBall (projectile): 1 |
| Waffle Archive | Index Vault | Adventure | 22.3 | 10 | 0 | 2 (2) | 0/0/0 | 5 | 0 | 2.0 | Blot Moth: 4, Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 2 | Thrower child SpikeBall (projectile): 2 |
| Siege Castle | Transit Customs | Arena | 4.5 | 0 | 0 | 0 (0) | 3/0/0 | 1 | 0 | 0.0 |  |  |
| Siege Castle | Neutral Station | Refuge / reward | 3.7 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Pancake Dropfields | Lift Works | Adventure | 19.4 | 9 | 0 | 3 (3) | 0/0/0 | 3 | 0 | 3.0 | Jetpack Pancake: 2, Pancake Thrower: 3, Pancake Warrior: 4 | Thrower child SpikeBall (projectile): 3 |
| Pancake Dropfields | Tether Spire | Adventure | 21.0 | 10 | 0 | 2 (2) | 0/0/0 | 7 | 0 | 1.4 | Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 2, Ribbon Warden: 4 | Thrower child SpikeBall (projectile): 2 |
| Harvestworks | Stamping Gallery | Adventure | 24.3 | 11 | 0 | 2 (2) | 0/0/0 | 3 | 3 | 3.7 | Inspection Automaton: 3, Jetpack Pancake: 2, Pancake Thrower: 2, Pancake Warrior: 3, Syrup Slime: 1 | Thrower child SpikeBall (projectile): 2 |
| Syrupworks | Decanting Gallery | Adventure | 25.9 | 12 | 1 | 3 (3) | 0/0/0 | 10 | 0 | 1.2 | Ground Crow: 2, Jetpack Pancake: 2, Pancake Thrower: 3, Pancake Warrior: 3, Shellback Beetle: 2, The Decanter: 1 | Thrower child SpikeBall (projectile): 3 |
| Syrupworks | Equalization Hall | Adventure | 28.2 | 11 | 0 | 2 (2) | 0/0/0 | 9 | 0 | 1.2 | Ground Crow: 1, Jetpack Pancake: 2, Pancake Thrower: 2, Pancake Warrior: 2, Shellback Beetle: 1, Silt Lantern: 3 | Thrower child SpikeBall (projectile): 2 |
| Syrupworks | Service Tunnel | Refuge / reward | 3.6 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Yeast Warrens | Culture Nursery | Adventure | 28.7 | 12 | 0 | 2 (2) | 0/0/0 | 10 | 0 | 1.2 | Bellows Mite: 4, Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Shellback Beetle: 1, Yeast Sailback: 3 | Thrower child SpikeBall (projectile): 2 |
| Yeast Warrens | Proofing Galleries | Adventure | 10.4 | 7 | 0 | 2 (2) | 0/0/0 | 2 | 0 | 3.5 | Ground Crow: 2, Jetpack Pancake: 1, Pancake Thrower: 2, Shellback Beetle: 2 | Thrower child SpikeBall (projectile): 2 |
| Yeast Warrens | Rest Oven | Refuge / reward | 3.6 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Waffle Archive | City of Footnotes | Adventure | 21.3 | 10 | 0 | 3 (3) | 0/0/0 | 2 | 2 | 5.0 | Ground Crow: 2, Jetpack Pancake: 2, Pancake Thrower: 3, Pancake Warrior: 3 | Thrower child SpikeBall (projectile): 3 |
| Pancake Dropfields | Windward Airmail Yards | Adventure | 32.6 | 13 | 0 | 2 (2) | 0/0/0 | 11 | 0 | 1.2 | Ground Crow: 2, Jetpack Pancake: 3, Pancake Thrower: 2, Pancake Warrior: 2, Ribbon Warden: 4 | Thrower child SpikeBall (projectile): 2 |
| Pancake Dropfields | Crosswind Trenches | Adventure | 17.0 | 9 | 0 | 3 (3) | 0/0/0 | 2 | 0 | 4.5 | Jetpack Pancake: 3, Pancake Thrower: 3, Pancake Warrior: 3 | Thrower child SpikeBall (projectile): 3 |
| Pancake Dropfields | Watch Post | Refuge / reward | 2.8 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Harvestworks | Service Outlet | Refuge / reward | 3.9 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Waffle Archive | Erased Annex | Refuge / reward | 2.9 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Waffle Archive | Quill's Reading Court | Refuge / reward | 4.0 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Harvestworks | Freight Junction | Refuge / reward | 4.4 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Harvestworks | Rail Switchyard | Adventure | 26.7 | 12 | 0 | 2 (2) | 0/0/0 | 10 | 0 | 1.2 | Belfry Ticker: 1, Ground Crow: 2, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 4, Shellback Beetle: 2 | Thrower child SpikeBall (projectile): 2 |
| Waffle Archive | Sealed Bindery | Adventure | 21.3 | 11 | 1 | 2 (2) | 0/0/0 | 8 | 0 | 1.4 | Blot Moth: 3, Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 2, Shellback Beetle: 2, The Redactor: 1 | Thrower child SpikeBall (projectile): 2 |
| Waffle Archive | Special Collections | Arena | 6.9 | 0 | 1 | 0 (0) | 0/0/0 | 2 | 0 | 0.0 | The Stacker: 1 |  |
| Export Gate | The Yard | Refuge / reward | 7.1 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Harvestworks | Reject Foundry | Adventure | 20.4 | 10 | 1 | 2 (2) | 0/0/0 | 7 | 0 | 1.4 | Ground Crow: 2, Jetpack Pancake: 2, Pancake Thrower: 2, Pancake Warrior: 3, Shellback Beetle: 1, The Reclaimer: 1 | Thrower child SpikeBall (projectile): 2 |
| Harvestworks | Sorting Gallery | Adventure | 21.3 | 11 | 0 | 2 (2) | 0/0/0 | 3 | 3 | 3.7 | Inspection Automaton: 3, Jetpack Pancake: 2, Pancake Thrower: 2, Pancake Warrior: 3, Syrup Slime: 1 | Thrower child SpikeBall (projectile): 2 |
| Waffle Archive | Palimpsest Stacks | Adventure | 25.2 | 12 | 0 | 2 (2) | 0/0/0 | 10 | 0 | 1.2 | Blot Moth: 4, Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 2, Shellback Beetle: 2 | Thrower child SpikeBall (projectile): 2 |
| Export Gate | River Pumps | Refuge / reward | 4.1 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Export Gate | School and Gate | Refuge / reward | 4.7 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Export Gate | Next Watch | Refuge / reward | 3.2 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Export Gate | High Chain | Adventure | 26.0 | 7 | 0 | 2 (2) | 0/0/0 | 4 | 0 | 1.8 | Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 2, Syrup Slime: 2 | Thrower child SpikeBall (projectile): 2 |
| Export Gate | Last Dispatch Viaduct | Adventure | 26.0 | 12 | 0 | 3 (3) | 0/0/0 | 10 | 0 | 1.2 | Blot Moth: 3, Ground Crow: 1, Jetpack Pancake: 1, Pancake Thrower: 3, Pancake Warrior: 3, Shellback Beetle: 1 | Thrower child SpikeBall (projectile): 3 |
| Harvestworks | Kitchen Vestibule | Refuge / reward | 2.1 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Harvestworks | Personnel Office | Refuge / reward | 3.2 | 0 | 0 | 0 (0) | 0/0/0 | 1 | 0 | 0.0 |  |  |
| Export Gate | Reflection Gallery | Adventure | 20.4 | 7 | 0 | 2 (2) | 0/0/0 | 4 | 0 | 1.8 | Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 2, Syrup Slime: 2 | Thrower child SpikeBall (projectile): 2 |
| Harvestworks | Mother's Kitchen | Refuge / reward | 2.5 | 0 | 0 | 0 (0) | 0/0/0 | 0 | 0 | - |  |  |
| Export Gate | Catch Works | Adventure | 18.5 | 7 | 0 | 2 (2) | 0/0/0 | 3 | 0 | 2.3 | Jetpack Pancake: 1, Pancake Thrower: 2, Pancake Warrior: 2, Syrup Slime: 2 | Thrower child SpikeBall (projectile): 2 |

Compare representative rooms using actual uninterrupted enemy-on runs and human feedback before changing REST anchors or encounter density. Keep all respawn anchors; a recovery-only change is a separate balance decision.
