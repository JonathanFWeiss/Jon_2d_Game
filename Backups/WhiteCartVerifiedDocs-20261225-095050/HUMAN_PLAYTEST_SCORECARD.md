# Breakfast War: human playtest scorecard

Purpose: distinguish a large room with good exploration and swordplay from a large room that merely takes time to cross. The 68-room, 190-link campaign has 42 adventure geometry/enemy baselines, but neither those counts nor isolated input fixtures establish a good full playthrough.

## Before playing

- Use the most recent **verified** campaign-only executable listed near the top of `NEXT_MILESTONES.md`; do not use a half-tested working scene as the baseline. Start an empty save slot, never overwrite an existing personal slot.
- Play from the title screen with keyboard or controller and no developer items or input fixtures. Record input device, play time, current hearts/equipment and any accessibility changes. Avoid viewing the developer atlas or full spoiler walkthrough on the first pass.
- Follow the actual Field Journal when stuck. If it is still unclear after two minutes of searching, note exactly what was visible before consulting the walkthrough. A missing hint is different from a difficult jump.

## First-pass progression checkpoints (spoilers)

| Session | Start / end | Observe |
| --- | --- | --- |
| 1 | Outer Approach → First Stack → Signal Tower | Movement onboarding, enemy warning readability, actual Dash reward, whether Millhand interaction is discovered naturally. |
| 2 | Freight Depot → Transit Customs → Neutral Station | Alternate platforms, earned shortcuts, actual first fast-travel registration, story clarity. |
| 3 | Syrupworks → Yeast Warrens → Dropfields | Swimming, physical sluices, traversal ability gating, returning along a learned route, escalating enemies. |
| 4 | Archive and Harvestworks → Mother | Lens/environment puzzles, meaningful optional evidence, room identity, dialogue pace. |
| 5 | Three rescue banks → Yard → one ending | Read actual signals, recover genuinely from a miss, choice clarity, ending presentation and replay behavior. |

Do the other two endings from an independent documented pre-choice snapshot/empty slot only after the first legitimate ending. A replay branch is not a second fresh campaign.

## Eight representative encounter routes

Try the main route and one distinct optional route of each room with normal enemies enabled; don't award an achievement simply for opening a door. Each should have recognizable landmarks, multiple levels, intentional enemy placement, useful rewards and fair retreats. Use only abilities legitimately earned by that point.

| Region | Representative room | Route contrast / mechanic |
| --- | --- | --- |
| Siege Castle | Ashen Parapets | Timed upper scaffold versus lower catch aisle and recovery lift |
| Donut Garrison | Quiet Acre | Low earthworks versus palisade/high lookout; measure protected trench-rest retries |
| Syrupworks | Equalization Hall | Both actual water orientations, dry deck and walking/swimming routes |
| Yeast Warrens | Culture Nursery | Spring-bud pogo chain versus optional lower return and high canopy |
| Pancake Dropfields | Airmail Yards | Opposed currents, Second Wind gantry and low recovery route |
| Waffle Archive | Palimpsest Stacks | Mechanical filing wells and alternate moving-shutter path |
| Harvestworks | Sorting Gallery | Main machinery route versus optional elevated rescue and return |
| Export Gate | Last Dispatch Viaduct | Cover under actual inspection beam versus high galleries and signal elevator |

For each route, record: time to find exit; number of fights attempted and defeated; number of damage events and deaths; number and location of actually used REST and RECOVERY beacons; longest repeated walk after death; accidental/intentional skips; discovered permanent rewards; which landmark or sign directed the next action.

## Evaluation rubric

| Criterion | 1: needs revision | 3: usable | 5: memorable |
| --- | --- | --- | --- |
| Navigation | Blind searching, indistinguishable paths | Exit clear after exploration | Landmark-led choices, rewarding rediscovery |
| Platforming | Unreadable or apparently impossible jumps | Consistent jumps and recoverable misses | Expressive movement, alternate mastery route |
| Combat | Unfair contact or repeated identical fights | Readable, varied fights | Distinct tells and enemy/terrain combinations |
| Recovery | Respawn on hazard, unfair death loop | Safe return to meaningful prior point | Tense but fair recovery without tedious repetition |
| Rewards | Unclear, unnecessary or trivial | Useful optional reserve or clue | Discovery changes how a known place is understood |
| Presentation | Foreground conflates with background, clashing UI/art | Legible collision and objectives | Distinct regional mood and original encounter identity |

One scorecard per room/route: `room`, `build`, `equipment`, `input`, `minutes`, `fights`, `defeats`, `damage`, `deaths`, `REST used`, `RECOVERY used`, `retry distance/time`, `reward`, `navigation`, `platforming`, `combat`, `recovery`, `rewards`, `presentation`, `specific issue`, `reproduction route`, `screenshot if useful`.

**Tuning rule:** use the observations instead of blanket room-count, enemy-count or heal-density targets. If healing is too abundant, retain the actual safe anchors and consider switching only measured intermediate REST points to RECOVERY; test the specific enemy-on route again. If damage or death is caused by visual ambiguity, fix the warning or environment before changing difficulty. If the room feels too linear, improve its existing alternative circuit before adding another room. Refer to `COMBAT_PACING_REVIEW.md` and `ARRIVAL_VISUAL_QA_PLAN.md` for measured and visual QA results.
