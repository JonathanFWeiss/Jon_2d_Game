# Room-scale gameplay standard

**Design priority (December 23, 2026):** The world must contain substantial platforming and combat spaces, not a chain of short rooms. The zoomable [genre-reference map](https://scripterswar.com/hollowknight/map) informs abstract structure only; all geometry, art, story, encounters and placements remain original.

## Acceptance standard

- **Checkpoint art (completed December 24):** the star/pentagram placeholder is replaced in the actual prefab and all 45 instances in 26 enabled scenes: 33 warm REST, 11 cool RECOVERY and one intentionally hidden. Both roles have readable labels and the selected checkpoint shows ACTIVE. Physical trigger, standing anchor, healing and save fingerprints were preserved; editor validation, actual restorative retry, Crossroads non-healing retry and isolated save tests passed. Future checkpoints must use this same authored landmark and preserve the distinction between rest and recovery.

- Most gameplay rooms: 3–8 camera-screen equivalents, varied horizontal and vertical geometry, 3–5 playable beats, interior branches and meaningful platform spacing. Refuge/reward rooms may be deliberately small.
- Use multiple elevations and routes, with both safe recovery ledges and difficulty variations. Provide optional secrets/payouts and revisit value. Test intended jumps without unearned upgrades.
- Mix approximately 4–10 placed enemies per substantial room across ground, ranged, aerial or environmental roles. Activate enemies by local encounter zones rather than from across the map; avoid crowding the first arrival.
- Validate continuous entrance-to-exit traversal, return travel, actual-input combat, camera bounds, collision, rewards and persistence. Distinguish isolated physics/control tests from a complete human playthrough.
- Build one excellent room as a benchmark, then retrofit representative Castle and Garrison areas and apply the standard in each later region.

## Benchmark room card: North Railhead

Existing scene: SyrupworksRailhead. Expand in place; preserve scene identity, west entrance, existing save/checkpoint location, clues, prior cache and room link IDs.

Authored bounds: x -87 to +16, height approximately 23 Unity units, about five camera widths and two camera heights in the current game. Main route connects Neutral Station west to Pressure Lock east. New stable arrival remains on the safe east bank.

1. Entry/loading hall — west door, beacon, original transfer log; safe start.
2. Catwalk approach — existing stairs, overhead guard, ground patrol and cache; introduce multiple platform elevations.
3. Maintenance trench — lower service floor and staggered escape steps; upper catwalk alternative, ranged enemy at elevation and patrol below.
4. Freight gantry — mandatory wall climb and descending ledges; elevated optional route to the high cache with further enemies. Multiple ways to move through the room at intended ability level.
5. Far landing — safe rest point, exit to Pressure Lock, sensible reverse route.

Implemented seven placed enemies in complementary roles, one existing and one high one-time coin reward, region landmarks, two safe rest points, 18 ledge runs and preserved scene IDs/links. The isolated live test proved a controller sword kill, all continuous lower and high platform-route segments using actual keyboard input, the high cache and safe east return; enemy encounters were explicitly isolated for route-geometry checks. The regional regression and all 36 links also passed. Full enemy-on human playtesting and more art dressing remain.


Schematic: [North Railhead layout](Docs/NorthRailhead-layout.png).

## Second benchmark: Signal Tower (Castle4)

Expand the existing route in place, preserve the dash gates, dispatch clue, original cache, and door and entry identifiers. L-shaped room spans roughly 96 by 34 Unity units; the eastern tower has a 24-tile climb with direction changes, 13 ledge runs, six local enemies, a middle recovery beacon, the optional watchman's spur with a unique 15-coin cache, and a safe east descent. Original bell-tower art marks the summit, where the Freight Depot exit now sits.

Live isolated QA: the stair guard was defeated with controller sword input; all 30 continuous ascent/lookout route segments passed using normal keyboard movement and jumps with enemies isolated. Cache and summit door/return passed, as did descent to the base. A full enemy-on player playthrough remains necessary.

## Third benchmark: Ruined Battlements (CastleGarrisonBattlements)

Keep the existing Garrison refuge, merchants and NPC interactions safe. A door beyond the merchant opens an optional, distinct early-game ruined outdoor combat room, 96 Unity units wide (roughly five camera widths) and 27 units tall, with original amber-stone exterior art. The upper rampart traverses ten ledges from a safe entry to the old watch deck beacon and an abandoned payroll (25 coins); the lower return follows four raised cover runs and a collapsed service trench with two escape steps and an optional 8-coin cache. Eight complementary ground, ranged, and aerial enemies activate locally. Both treasure routes can be reached without Dash or subsequent movement upgrades.

Live isolated QA: controller sword defeated the courtyard raider; all 46 continuous keyboard movement/jump segments passed, including the full upper and lower loop with the enemies isolated for geometry. Both one-time rewards, safe hub arrival, no enemies in the refuge, actual door re-entry and reward persistence passed. Enemy-on human playthrough remains necessary.

[Room geometry schematic](Docs/GarrisonBattlements-layout.png).

## Fourth benchmark: Proofing Galleries (YeastProofingGalleries)

New region following the Service Tunnel. The L-shaped organic chamber is 80 Unity units wide and 37 high; the original proofing cavern art establishes a distinct amber/teal palette. Fourteen terrain ledge runs include a broad lower terrace return loop and an optional high shelf. Two physical fermentation floats cycle across ten vertical units each, requiring players to wait, jump aboard, ride and disembark. Seven enemies (ground, ranged and aerial) activate locally. Two recovery beacons, eighteen- and ten-coin caches, and the safe Rest Oven summit with a twelve-coin cache provide distinct pacing. No new story script was authored or revised.

Live isolated QA: actual sword defeated the burrower; normal jumps boarded both continuously moving floats and both passenger rides reached their upper landings. Entire upper shelf and lower return route passed with enemies isolated for geometry, as did all three caches, the two-way summit door, preserved reward on revisit, and the return through the service passage. Full enemy-on human playtesting remains necessary.

[Room geometry schematic](Docs/YeastProofing-layout.png).

## Repeatable room depth audit

Run **Tools > Room Design > Audit Reachable Gameplay Rooms** in Edit Mode. It generates [the current reachable-room audit](Docs/ROOM_GAMEPLAY_AUDIT.md) from enabled scene geometry, camera confiners, enemy placements and encounter zones, planned gauntlet spawns, checkpoints, moving platforms, doors and coin components. Do not interpret a numeric flag as a verdict: confirm the intended pacing and role of each room. The initial 20-room scan flags Syrupworks Intake, Freight Depot, Pressure Lock, and Cargo Lift as the next room-depth review candidates, and reveals exceptionally large original rooms needing pacing/density checks.

## Fifth benchmark: Syrupworks Intake filter annex (Castle7)

Retrofit the thin original intake without altering its entry, swim lesson, ledger, existing reward or the two shortcut doors. The annex extends east beyond the old wall, adding 48 world units and a tall industrial space. Two additional approaches cross the second syrup basin: a moving horizontal ferry between elevated ledges and a four-direction swim route around a physical submerged baffle. Six new local encounters complement the original far-bank guard. The upper 20-coin and submerged 12-coin caches, distant recovery beacon, and nonblocking swim jump to the upper boarding ledge reward alternate movement.

Live isolated QA passed actual controller sword combat, walking/jumping from the original far bank onto the ferry, passenger motion, upper service cache, four-direction swimming to the submerged cache around the solid baffle, swim jump, continuous return to the original bank, and both cache flags on reload. The original swim-gate regression is retained separately. Full enemy-on human playtesting remains necessary.

## Sixth benchmark: Freight Depot sorting hall (Castle9)

Preserve the original Signal Tower and Syrupworks entries, freight control terminal and permit grant. Extend the warehouse east into a multi-screen sorting hall with original cargo-crane panorama, nine new terrain ledge runs, seven localized enemy encounters, two optional caches, and a safe summit checkpoint. The actual permit-gated Cargo Lift door and return entry have moved to the upper sorting deck, making the four-way cargo hoist part of the main route rather than an optional corridor. The same hoist offers an optional westward disembark to the 20-coin inventory shelf, then a drop to the stack approach; the lower maintenance floor gives an alternate return and 10-coin cache.

Live isolated QA: real sword combat and terminal interaction; actual jumping onto the moving hoist twice, vertical and horizontal passenger motion, optional shelf out-and-back, summit entry and safe reciprocal Cargo Lift return, full continuous lower route, both one-time caches and permit persistence. Full enemy-on human playtesting remains necessary.

## Seventh benchmark: Pressure Lock upper galleries (SyrupworksPressureLock)

The original lower swim chamber, permanent valve, clues and intake shortcut remain intact. The chamber gains a tall upper gallery with nine raised ledge runs, five localized enemies, two clearly telegraphed cyclic steam vents and a narrow moving pressure lift in the gap between the original raised decks. The existing valve's persistent state activates this lift. A west overflow spur grants an optional 18-coin cache and returns to the lower entrance; the east gallery includes recoverable ledges, a summit rest beacon and the existing sluice-gated Pump Hall doorway. This makes physical world-state change serve main progression and optional exploration rather than a key alone.

Live isolated QA passed actual sword combat and valve interaction, a harmless warning followed by one real hit, two actual jumps onto and rides of the powered lift, overflow reward, both safe timed steam crossings, high Pump Hall entrance and reciprocal return, persistence and safe descent to the valve. The original lower chamber and boss regressions remain separate. Full enemy-on human playtesting is still necessary.

### Review decision for Cargo Lift

Keep Cargo Lift as a purposeful traversal connector: the real moving carriage and upper landing provide a change of pace after the extensive Freight Depot sorting hall and before Transit Customs combat. It need not become a second dense battle room simply to meet a count. The larger adventure spaces in every current area now carry that gameplay. The audit should flag very large legacy rooms for checkpoint spacing and enemy-on pacing review, rather than automatically demand additional enemies from them.

## Eighth benchmark: Crosswind Trenches (DropfieldCrosswind)

The passage from the Rest Oven leads to an original exposed frontier landscape. The chamber spans approximately 120 by 36 Unity units, with eighteen elevated ledge runs, two deep service cuts with recovery ramps, nine localized ground/ranged/aerial encounters, two recovery beacons and three asynchronous portal-drop hazards. The upper ridge offers two optional genuine airborne Dash crossings and a 20-coin cache; the lower passages offer basic-jump alternatives around both gaps and a 15-coin cache. The summit Watch Post is a deliberate refuge with a 12-coin cache and reciprocal return. Original outdoor art distinguishes the region; no story-script revisions are required.

Live isolated QA verifies actual sword combat, both air Dashes, harmless portal warning followed by one real hit, timed crossings without damage, the upper/lower routes and both reciprocal doors. A separate 33-segment continuous fallback test verifies both cuts and recovery ramps without Dash, with enemies and portal hazards disabled explicitly for geometry. A full enemy-on human playthrough remains necessary.

[Room geometry schematic](Docs/DropfieldsCrosswind-layout.png) (conceptual, not a collision diagram).

## Legacy room pacing: Castle Crossroads

The original crossroads has extensive geometry, several branches and nineteen EnemyBase placements (including spikes and held projectiles, not nineteen independent combatants). Three non-healing recovery points on existing western, junction and eastern shelves reduce punitive return travel without removing its combat or geometry. Explicit safe standing anchors are optional on Checkpoint and avoid recording the player's exact approach position on the edge of a ledge; existing checkpoint defaults remain unchanged. The original aerial enemy now activates near its own encounter, rather than chasing immediately on entry. Live isolated QA verified western and junction activation with missing health, local aerial activation, real death/respawn at the junction and east ledge, and the reciprocal eastern entry without accidental doorway activation. The full enemy-on route from the opening through the junction still needs human pacing review.

Use Tools > Room Design > Inspect Legacy Room Pacing for a read-only terrain/entry/enemy inspection of the Outer Approach, Crossroads and Jellyworks. The camera bounds may include unused space; avoid extending already large rooms just to reach a room-count target.

## Legacy room pacing: Jellyworks and Outer Approach

Jellyworks now has two fixed-anchor, non-healing beacons, before the first beam/pogo sequence and on the midshaft ledge at world y=37. Its original summit checkpoint, all 31 pogo creatures and all authored terrain and hazards remain. Isolated live QA demonstrated actual checkpoint activation, no healing or damage while resting with hazards enabled, and true midpoint death/respawn with all pogo targets reset. The original Sky Archive regression also passed actual Q pogo, jelly recovery, summit travel, permanent heart and both return links. These fixtures intentionally do not claim the complete ascent is verified end-to-end.

The Outer Approach has one new anchored non-healing beacon on its original broken stair west of the long traversal gap. The author checks gauntlet clearance and preserves the original eastern checkpoint, terrain, doors and introduction. The isolated live regression verified activation, no free healing, and a true respawn on solid ground at the new shelf with live enemies and hazards. The human playthrough remains necessary; the large-room audit appropriately continues to flag these rooms for difficulty and pacing review.

## Later progression design: Second Wind and Lift Works

Confection Crusade Draft 2 specifies a flight harness granting Second Wind after the Pancake King. The original mechanics prototype adds a rising horizontal burst when the player presses Dash again after spending the first airborne Dash, once per landing. It neither grants a new input nor increases the number of Dashes before the persistent item is earned. A teal pixel ring distinguishes the burst. The pickup supports a required gauntlet completion key and refuses early collection. The original prototype was tested in isolation before being wired to the Pancake King in Royal Dispatch. Live isolated QA passed real keyboard and controller chains in both directions, no second burst prior to unlock, gated pickup, JSON persistence, duplicate prevention, rejection of a third midair press, and landing recharge.

## Ninth benchmark: Lift Works (DropfieldLiftWorks)

Beyond Watch Post, the 120-by-37 Unity unit freight chamber includes 21 ledge runs, nine localized ground/ranged/aerial encounters, a horizontal trolley, a vertical counterweight lift, three recovery points and three optional caches. Players ride and disembark both moving decks on the main ascent to the safe Dispatch Landing refuge. The upper crane shelf offers 20 coins; the lower service cut offers 12; a Millhand chain physically lowers cargo to reveal an optional 18-coin shelf. Dispatch Landing contains a fourth 12-coin reward. Main traversal requires neither Dash nor Second Wind. The industrial panorama currently reuses the Freight Depot backdrop with a warmer tint; distinct art dressing is still planned.

Live isolated QA verified actual sword combat, continuous upper and lower routes, both physical rides including a second vertical boarding for the optional shelf, the locked Millhand chain and its actual interaction after a fixture grant, all four rewards, reciprocal doors and saved cargo state. Enemies were explicitly isolated for route geometry; full enemy-on human playtesting remains necessary.

[Room geometry schematic](Docs/LiftWorks-layout.png).

## Boss arena: Royal Dispatch (DropfieldRoyalDispatch)

A deliberate arena exception to the enemy-density guideline. The 70-unit industrial chamber includes a pre-arena refuge, two physical cargo decks, two powered red lamps, a recoverable floor and a victory landing. Gates close on encounter activation. The armored king hovers and targets the player's horizontal position, giving a clear harmless warning. Bait the exhaust onto a lamp, move out of the locked lane, and use the grounded strike window. A miss does not expose the boss. At half health the warning accelerates and two separated lanes appear. On death, the nearby recovery beacon restores the player, original boss health and lamps; on genuine victory, the persistent completion key reveals the unique Second Wind harness.

Live isolated combat regression passed both phases, harmless warning and actual one-hit exhaust, actual keyboard dodges, genuine controller sword damage and a full twelve-hit victory, death/reset, physical harness pickup, JSON persistence and reciprocal doorway revisit without duplicates. Existing prototype art from the project is used for the boss; original final dressing and human timing/difficulty review remain. The separate continuous geometry regression passed the complete route from Dispatch Landing and back, including actual boarding, horizontal passenger movement (~5.8 units) and vertical passenger movement (~2.1 units after boarding), safe disembark, physical harness pickup, and reciprocal return. It explicitly uses a completed-boss fixture rather than claiming a combined human combat/playthrough.

[Royal Dispatch layout and encounter rhythm](Docs/RoyalDispatch-layout.png). See [flight boss mechanics](Docs/FLIGHT_BOSS_MECHANICS.md) and [the planned Windspan ability lesson](Docs/WINDSPAN_MECHANICS.md). Keep the narrative script untouched while staging mechanics and geography.

## Tenth benchmark: Windspan (DropfieldWindspan)

The 120-by-37 Unity-unit exposed freight causeway beyond Royal Dispatch is a genuine ability lesson inside a large adventure room. Nine local ground, ranged and aerial foes share twelve upper ledge runs, seven lower runs and the recoverable catch cut. Four recovery beacons support the climb. A teal receiver stands in the launch gap and only an actual rising Second Wind burst releases the full-height physical shutter; the newly acquired ability alone is insufficient. The lower catch trench contains an eight-coin cache and safe escape steps. The ridge offers a 20-coin cache; the lower maintenance return has a 14-coin cache. The three authored caches now use fixed nonblocking trigger collection rather than dynamic dropped-coin physics, keeping their stable IDs and positions.

At the far landing, an interactive return-lift control authorizes a new permanent two-way shortcut to the safe western shelf in the original Castle Crossroads. Both directions require the earned permit; no legacy terrain or existing door was removed. The regional map retains the natural Crosswind-to-Windspan order even when the shortcut is added.

Live isolated QA passed actual sword combat, the locked Royal Dispatch door, an ordinary Dash failure without the item, safe catch and continuous recovery, an actual rising burst and full shutter opening, the continuous ridge ascent, the actual lift control, safe Castle Crossroads arrival and locked shortcut without the permit, reciprocal travel, all three one-time caches, persistent latch/reward state and the full lower return to Royal Dispatch. Enemies were explicitly isolated for geometry after the actual sword encounter. Full enemy-on human playthrough and distinct final dressing remain.

[Windspan geometry schematic](Docs/Windspan-layout.png).

## Eleventh benchmark: Harvestworks Receiving Hall

The first factory region connects to Windspan's lower-east freight door, gated by the earned return-lift permit. The 120-by-39 world-unit chamber has four anchored checkpoint landmarks, ten upper ledge runs and eight lower shelf runs around a recoverable maintenance cut. Nine local encounters include a new two-hit Inspection Automaton, with a harmless orange warning, red pulse and green exposed hatch. Two physical grounded conveyor surfaces carry the player east and west respectively; walking against their velocity and jumping off are genuine mechanics. Independently timed press heads warn before one real damaging downstroke. The lower shelf and maintenance cut contain 14- and 10-coin caches; the reverse upper line contains 22; the Inspection Office refuge contains 12. The factory backdrop is a prototype using the original freight art.

Actual-input tests passed the locked entrance, a real guard defeat, both moving belts in the continuous upper route, the safe office cache and reciprocal return, the full lower alternate route from an explicit east-floor fixture, all four persistent caches, and the return to Windspan. Real press timing and inspector combat were checked separately, with enemies/presses isolated only for the geometry run. The new enemy is cataloged in the Bestiary. Five-region map, all 60 links, 50 checkpoint instances and isolated saves passed. Full enemy-on human playtesting and final art dressing remain.

[Receiving Hall schematic](Docs/Harvestworks-layout.png) | [Harvestworks mechanics and QA](Docs/HARVESTWORKS_DESIGN.md).

## Geometry-derived map and exploration

Each authored room's exposed ledges, entrances, moving decks, pogo targets and visible recovery landmarks now produce a real room silhouette and enlarged map chart. Regions preserve connected topology; screen chunks illuminate only after the player reaches them, preserving discovery. Re-bake after adding or expanding any scene; the atlas does not replace human platforming verification. The 28-room bake, actual Receiving Hall traversal, chart input and per-save map cell persistence passed. See [baked footprint details](Docs/ROOM_MAP_FOOTPRINTS.md).
## Twelfth benchmark: Stamping Gallery / Service Outlet

The 112-by-55 factory switchback climbs the eastbound line to a distant turnaround and returns west along elevated catwalks. Eleven localized enemies, four actual timed presses and two real conveyors create different combat elevations and traversal pressure. Six anchored recovery/rest beacons, a lower recoverable service cut, optional Millhand cargo, and three main-route prizes plus two optional prizes across the gallery/refuge create reasons to explore. The upper master cutoff parks all four presses, stops both conveyor surface velocities, lowers the physical interlock by removing its collision, and unlocks the Service Outlet. The independent outlet winch grants an earned reciprocal path back to the Syrupworks Service Tunnel. Both permanent flags survive revisit and isolated disk load.

Actual-input checks passed the 40-segment continuous main switchback, genuine sword combat, two live conveyors, both elevated prizes and the outlet cache, real cutoff and service winch, reciprocal doors, persisted machine park state, full former-press-cycle harmlessness and stationary belt. In a separate lower fixture, the Millhand chain refused interaction without the glove, lowered the physical load after actual E with a fixture grant, and both optional caches and lower escape passed continuous input. Enemies/press hazards were isolated only for geometry runs; full human enemy-on timing remains necessary. The upper rest beacon was separated from the control and real healing, death and retry passed. The regional atlas now includes 30 rooms, 296 cells and 119 landmarks. All 66 links and 57 checkpoints validate; 15 adventure baselines and no shallow-room review candidates, excluding purposeful refuges and boss arenas.
## Thirteenth benchmark: Waffle Archive
City of Footnotes is a 120-by-45 district with ten individually placed encounters, 24 ledge runs, four recovery landmarks, an old moat and lower alternate shelves, three caches and two genuine moving transports. Actual continuous input verified both lifts, high-shelf treasure, safe reading court entry and the first Quill interaction after a genuine sword defeat; enemies were isolated only for geometry. Special Collections gives the draft's Stacker its own two-phase fork/reload/rack encounter. Actual directional dodges, ten sword strikes, real retry, walking into the persistent Margin Lens, reading the erased census and taking the hidden return loop all passed. See [Archive design and QA](Docs/WAFFLE_ARCHIVE_DESIGN.md). The map now spans 34 reachable rooms, 76 validated directions, 324 terrain cells and 137 landmarks. Full enemy-on human playtesting and lower moat timing remain.

## Fourteenth benchmark: Sorting Gallery
The 120-by-45 sorting floor has 28 ledge runs, eleven individually placed encounters, two active belts, three timed presses, six recovery beacons, lower branch and high optional emergency bell route. Main and optional high routes passed actual-input regressions (enemies/presses isolated for geometry after genuine combat), including moving service lift, rising Second Wind, Millhand bell, persistent rescue clue, parked machinery, safe kitchen vestibule and reciprocal travel. The gate requires both branch abilities and actual census evidence. [Detailed design and QA](Docs/SORTING_GALLERY_DESIGN.md).


## Regional foreground visual standard (64-room campaign)

The Syrupworks now has original copper-rimmed industrial terrain in all six named region rooms. Each region should eventually have its own silhouette and readable walking-edge palette rather than generic castle masonry everywhere. Bright top lips denote actual walkable surfaces; dark walls and underside trim recede. Never add a decorative top edge that suggests an unreal platform. Functional moving decks, special hazards and ability gates retain clear distinct treatment. Castle Intake remains a stone-to-industry transition.

Treat terrain art as visual-only when possible: retain the physical Tilemap, collider, doorway/entry positions, rider mechanisms and gameplay timings. Mirror only occupied, validated rectangular source cells to a separate noncolliding overlay; static prop artwork may change without changing physical extents. Build validation must reject visual/physical mismatch after later terrain edits. Use `Docs/Compare-VisualTerrainPhysics.ps1` against a timestamped original scene backup to prove the complete old physics and physical tiles unchanged; this caught a potentially surprising Unity collider-tiling metadata change when touching a shared rider SpriteRenderer, and the attempt was discarded. No exceptions to player footing or collision for appearance. Re-run actual room routes, return links, and broad regressions before distributing a local QA build. See `Docs/SYRUPWORKS_REGIONAL_TERRAIN.md`.
