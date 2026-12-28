# Critical path progression audit — December 26

**Scope:** read-only evaluation of current 70-room, 198-link scene graph, actual reward and gate implementation, existing input witnesses and intended lead sequence. Reachability below is graph-level (door requirements), not a guarantee of physical traversal, boss victory or full fresh-save completion. No gameplay topology changed in this audit.

## What is load-bearing today

| Upgrade | Current acquisition | Direct required scene links | Evidence and verdict |
| --- | --- | ---: | --- |
| Wall Jump | original visible Outer Approach pickup | 0 | OpeningWallJumpReserveWitness proves actual acquisition and wall-jump impulse, and the earned opening traversal worked with this ability only. No door explicitly demands it; a plausible bypass is the free Garrison/Battlements route and earned Quiet Acre return into Crossroads. First Stack sword witness uses base kit. Needs a genuinely required traversal and a hard guard at the first unavoidable progression frontier, independent of allowed side exploration. |
| Dash | actual First Stack victory reward | 4 | Castle3→Castle4, Castle2→Castle7 and Castle5, Castle8→CastleBrokenAqueduct. Genuine two-phase boss and exact Dash reward already verified. Signal Tower and Crosswind actual dash gaps reinforce it. Good model. |
| Double Jump | Starter Vault post-Keeper chest, rejects pre-victory contact | 0 | AdventureLead.Resolve explicitly permits skipping Double Jump if Second Wind held. Existing DropfieldsSmokeTest grants only Dash and reaches Watch Post, proving the opening Crosswind route does not need Double Jump. YeastRestOven→DropfieldCrosswind has no item gate. The route to Royal Dispatch is graph-reachable without Keeper/Double Jump. This is the clearest missing critical-path dependency. |
| Second Wind | actual Pancake King victory reward | 1 | Royal Dispatch→Windspan explicitly requires SecondWind; WindspanBurstReceiver activates only from actual rising burst, WindspanReturnControl requires that earned latch; ordinary Dash fails safely, actual Second Wind opens gate. Freight Junction register also explicitly needs SecondWind plus MarginLens and census journal clue. Strong movement progression. |
| Millhand | miller after First Stack | 4 | physically opens machinery, receives toast racks, special collections and optional passages. Required for archive progression, later export rescues. Not a new movement button. |
| Margin Lens | actual Stacker victory and cage | 2 | archive seam and story clue; actual freight register/inspection and Bank II require this. World interaction reward, not a movement upgrade. |

## Actual serialized graph scenario (subset of earned inventory held)

These counts come from BFS on Assets/Resources/SceneNetworkMap.json with only stated gate flags permitted; they are upper bounds because geometry and in-room interactions must still be verified.

| Inventory | Reachable rooms |
| --- | ---: |
| None | 6 |
| Dash | 12 |
| Dash+Freight Permit+Transit Seal | 19 |
| Dash+Millhand+Freight Permit+Transit Seal+Sluice Open+Pump Override, no Wall Jump or Double Jump | 35 |
| Above plus Second Wind+earned Windspan Permit, still no Double Jump | 39 |

A door-only chain to Royal Dispatch with neither Wall Jump nor Double Jump: CastleStart → Castle2 → Castle7 (Dash) → Pressure Lock (Sluice) → Pump Hall (Sluice) → Service Tunnel (Override) → Proofing Galleries → Rest Oven → Crosswind → Watch Post → Lift Works → Dispatch Landing → Royal Dispatch. These flags must be genuinely earned; the shorter graph path through the Sluice assumes it has already been opened from the Neutral Station route. The intended earned trajectory remains CastleStart→First Stack→Signal Tower→Freight Depot→Cargo Lift→Transit Customs→Neutral Station→Pressure Lock→Pump Hall→Yeast. The existing route witness shows the second jump is not needed for Crosswind; a full no-Double-Jump critical-path replay has not yet been run.

## Proposed targeted corrections (no new movement buttons)

1. Preserve free early Garrison and Quiet Acre exploration, but require Wall Jump at **Castle2→Castle3** (only incoming door to First Stack) and build/test a short, clearly telegraphed wall-jump crossing on the existing final approach. Demonstrate failure with standard jump and ledge grab only, positive first-time input with earned Wall Jump, safe recovery and free retreat to the pickup. Avoid blocking older-save backtracking: existing earned Wall Jump remains valid; keep a route back to Outer Approach for old no-ability saves. Existing First Stack reward remains exactly once.
2. Require Double Jump on **YeastRestOven→DropfieldCrosswind**, the current one-way frontier into the Dropfields from the main Yeast route; return stays free. Give the existing exit a distinct movement lesson (measure maximum base-jump + Dash + wall-jump/ledge-grab reach before grayboxing, and test true double-jump success). Keep the Keeper vault chest at its delayed post-victory location. Any alternate forward route via later Windspan permit is already downstream of winning the King and is a legitimate return path, not an early acquisition source.
3. Ensure the Current Lead suggests Wall Jump before First Stack if absent, and Double Jump unconditionally before Royal Dispatch rather than treating Second Wind as substitute. Keep completed older-game saves playable; no forced re-collection or retroactive deletion of earned rewards.
4. Verify genuine negative and positive actual-input cases before building; run updated opening and earned midgame critical path on disposable fresh save, including wall/vertical obstacle, boss rewards, both entries, failed attempt recovery, return shortcut, map, and persisted rewards. Existing full human continuous campaign remains required release gate.

## Three explicitly approved boss-drop upgrades (design)

Use optional thematic guardians rather than duplicating Dash/Double Jump/Second Wind acquisition. Suggested assignment: **Bellwright → one-hit Guard Bell during healing spell**, **Decanter → slow energy trickle**, **Reclaimer → slow passive heart restoration**. Existing perpetual victory/item flags drive a physical unique drop in each arena, available after a legit victory, recoverable on revisit if not picked up, never re-granted. Existing saves may revisit defeated boss rooms to collect their missing rewards. Implement only requested mechanics:
- Passive HP: exactly +1 per uninterrupted 30 seconds of active gameplay without damage, cap at max HP; no banking multiple heals, reset timer when damaged or dead, no paused or offline progress.
- Passive energy: initial tuning +1 every 12 active seconds up to MaxEnergy (four minutes from zero, test cadence and cap). No free paused/offline regen.
- One-hit heal protection: original cast currently takes 0.5s, heals to full and spends energy at completion; nonfatal knockback changes the animation but the existing coroutine does not actually cancel or debit in advance. Add shield only during the actual cast, prevent the first real combat hit's damage and knockback, consume the shield and keep attack-specific hit latches so a single continuous attack cannot count twice. Do not invent a new unshielded energy-waste mechanic merely to justify the reward; discuss if more punishing interruption semantics are desired. Environmental lava/spikes continue to damage and move Robin to safe ground as previously requested. Pause, death, scene exit and each cast reset transient shield state. Visual badge/cast shimmer and physical trophy drops use original Breakfast War art. All effects remain opt-in by earned inventory; no other added upgrades.

Sources: live SceneNetworkMap.json, RoomTransition.cs, AdventureLead.cs, DoubleJumpPickup.cs, OpeningWallJumpReserveWitness.cs, DropfieldsSmokeTest.cs, WindspanSmokeTest.cs, WindspanBurstReceiver.cs, WindspanReturnControl.cs, HarvestFreightJunction.unity (FreightRegisterRead required MarginLens and SecondWind plus archive-erased-census), SourdoughKeeper.cs, JonCharacterController.cs, EnemyBase.cs, PlayerData.cs.