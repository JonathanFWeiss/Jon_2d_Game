# Checkpoint landmark visual migration

Original checkpoint prefab/script/scene snapshots preserved in Backups/CheckpointArt-20261224-005330.

| Scene | Visible rest | Visible recovery | Hidden checkpoint |
| --- | ---: | ---: | ---: |
| Mario1-1 | 0 | 1 | 0 |
| AllTheMechanics | 0 | 2 | 0 |
| CastleStart | 0 | 1 | 1 |
| Castle2 | 0 | 3 | 0 |
| Castle4 | 2 | 0 | 0 |
| Castle5 | 0 | 3 | 0 |
| Castle6 | 1 | 0 | 0 |
| Castle7 | 1 | 1 | 0 |
| Castle8 | 1 | 0 | 0 |
| Castle9 | 2 | 0 | 0 |
| Castle10 | 1 | 0 | 0 |
| Castle11 | 1 | 0 | 0 |
| Castle12 | 1 | 0 | 0 |
| SyrupworksRailhead | 2 | 0 | 0 |
| SyrupworksPressureLock | 2 | 0 | 0 |
| SyrupworksPumpHall | 1 | 0 | 0 |
| SyrupworksServiceTunnel | 1 | 0 | 0 |
| CastleGarrisonBattlements | 2 | 0 | 0 |
| YeastProofingGalleries | 2 | 0 | 0 |
| YeastRestOven | 1 | 0 | 0 |
| DropfieldCrosswind | 2 | 0 | 0 |
| DropfieldWatchPost | 1 | 0 | 0 |
| DropfieldLiftWorks | 3 | 0 | 0 |
| DropfieldDispatchLanding | 1 | 0 | 0 |
| DropfieldRoyalDispatch | 1 | 0 | 0 |
| DropfieldWindspan | 4 | 0 | 0 |

**45 checkpoint instances in 26 scenes:** 33 visible rest beacons, 11 visible recovery markers and 1 intentionally hidden. All migrated checkpoint trigger, transform, respawn, restoration and timing fingerprints were compared before and after.

Runtime role and active-state presentation use the existing saved checkpoint position and original world-appropriate field beacon. No save schema or checkpoint behavior was changed.

## QA results

- Editor validation: 45 checkpoints, 44 visible and one hidden, no star references; correct rest versus recovery roles.
- Royal Dispatch Play Mode: actual keyboard walk, missing-heart restoration, saved anchor, death/retry and active-state restoration passed.
- Castle Crossroads: actual non-healing checkpoint activations, middle and east respawns passed. Active recovery label visually verified at western approach.
- Isolated disk save tests passed; real player save slots not used.
- Room link validation: 26 reachable rooms, 56 enabled links, zero entry/destination issues.

