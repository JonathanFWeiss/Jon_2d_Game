# The travel outfitter: optional exploration economy

Three new permanent goods provide real, optional utility for the coins earned through exploration. These are not upgrades required for any door, boss, route or ending. The original Garrison harness remains an independent 25-coin purchase; there is no new fare for travel.

| Equipment | Price | Place | Actual benefit |
| --- | ---: | --- | --- |
| Survey Ledger | 45 | Neutral Station | See unclaimed fixed coin caches in previously explored local map cells. The display never reveals new cells, undiscovered caches in other rooms, inactive secret rewards, or enemy-drop currency. |
| Reserve Coil | 65 | Service Tunnel | A successfully activated rest beacon brings energy up to a minimum of 5, never reduces a higher reserve, and does not modify damage or heal-only recovery checkpoints. |
| Focus Wrap | 90 | Rest Oven | Healing spell requires and spends one fewer energy (normally 5, now 4). |

Each shop is a physical, nonblocking shelf at the far east end of a safe refuge, with its own original item sprite and clearly separated annex. E/controller north previews the purchase; a distinct second input while still nearby confirms it. Walking away, pausing, or the eight-second timeout cancels the quote. Unaffordable and already-owned goods never charge. Permanent purchases use the existing save-backed inventory and current slot save mechanism. Pause shows owned goods and the current coin balance, without advertising undiscovered stock.

The current geometry bake indexes 74 active, fixed caches worth 1,318 coins in total (minimum 5 per indexed pickup), with no duplicate IDs. This is not an expected first-run balance: many caches are optional, late, or require traversal, and repeatable enemy drops are separate. The three prices total 200 coins; actual player discovery and purchase rates must be tuned in the full enemy-on run. Later optional collectibles or permanent gear may create additional late-game choices; avoid mandatory progression taxes and do not monetize the recovery network.

## Verification

- Tools > Travel > Author Equipment Merchants. All three original sprites are slices of `Assets/Art/TravelEquipment.png` (SHA-256 `54B2672C5AD523940BCB980E7710FEB9D5A56C728556754F374614D3EA82F09D`). Original scene files and atlas backed up before the annex extensions. Actual topology unchanged.
- Tools > Scene Map > Bake Room Geometry Footprints. The actual fixed coin IDs and world coordinates are indexed separately from ordinary landmarks, so the existing map counts and undiscovered terrain remain meaningful.
- Tools > Travel > Smoke Test Optional Equipment. Start Neutral Station directly in Play Mode, no active save. Tests isolated fixture currency, real keyboard/controller preview and confirmation, walking/cancellation, no repeat charge, actual atlas and chart cache visibility, genuine physical cache pickup, actual rest energy, actual spell healing and exact energy cost, pause equipment, JSON roundtrip and merchant revisit. No real save slots are used.

Status: all three merchants authored and original art imported. The complete live regression passed 40 checks: new annex routes, real keyboard/controller confirmations, unaffordable/distant/paused cancellation, owned stock and exact coins, actual cache discovery/collection and map removal, actual rest reserve, true focus-discounted healing spell, all three manifest entries and JSON roundtrip/revisit. The survey index includes 74 active cache IDs, one legacy CastleStart cache lies outside a baked explored cell and remains hidden. Added three explored-only outfitter landmarks; final geometry bake 52 rooms, 553 cells, 821 ledge runs, 264 landmarks and 74 separately indexed caches. Actual isolated disk regression passed with fresh/v2 migration, exact balances, all three optional items, duplicate denial and independent slots. All eight freight posts validated and all 21 actual journeys passed on the complete rerun; map, journal, 126 room-link validator and 26 adventure baselines passed. Windows QA build: Builds\BreakfastWar-Opening-20261224-102929\BreakfastWar.exe (330.7 MiB).
