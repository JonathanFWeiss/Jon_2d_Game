# Pancake King / dispatch-yard mechanics plan

This is a gameplay implementation note based on Confection Crusade Draft 2, scene 21. It does not revise or replace the dialogue/script.

## Encounter and arena

- Reach the Dispatch Landing by the Lift Works crane route. A recovery refuge precedes the boss. Prototype the arena with original freight architecture, two moving cargo decks, lower recovery floor and clear upper space.
- The king hovers, then gives an amber target cue that locks to the player's horizontal position. The player can move to a red lamp lane to bait the exhaust, then leave the telegraphed target before it becomes dangerous. A harmless warning is visually distinct from the damaging exhaust.
- An exhaust hit on a currently powered red lamp overloads the harness and exposes the boss in a grounded vulnerability window. Ordinary attacks during the armored flight state should be blocked. The player must use movement and risk management, not wait for a timer alone; missing the lamp means another flight cycle, not a softlock.
- At half health, the warning becomes faster and the boss changes landing side. Preserve sufficient reaction time and a clear safe lane. Moving freight decks enable aerial approaches and offer alternate positioning rather than covering all exits.
- On player death, gates reopen, boss health resets, lamps restore and the nearby refuge allows retries. No prior player saves should be used for tests.
- On genuine victory, record a stable completion flag and release the unique persistent SecondWind harness pickup. Preserve the draft's later scripted dialogue and emotional resolution for a separate narrative implementation pass. Do not grant the item at the entrance or through merely stepping into the arena.
- A subsequent traversal lesson should make use of the rising second burst with normal Dash still functional; an ability-gated route needs an actual validated platforming challenge, not only a locked door. Add a return shortcut into the earlier world after that progression.

## Regression criteria

1. Safe entry and retry outside the arena, closed gates during the fight, victory gate and item unavailable initially.
2. A locked warning follows the intended player target, has no damage, and the actual exhaust can hurt exactly once per attack when the player fails to move.
3. Bait the warning onto a lamp; actual movement out of the lane avoids damage, lamp changes state and armor drops. A missed lamp does not open vulnerability.
4. Real sword input can damage the grounded boss but not the armor. Half-health phase is clearly and fairly telegraphed. Test repeated cycles and death recovery.
5. Real victory unlocks exactly one harness item, persists via normal save data, and never respawns the boss/reward after revisiting.
6. Complete actual-input air-Dash/Second Wind practice route, controller and keyboard support and no third burst before landing. Full human combat balancing remains required.

## Implementation checkpoint, December 24

Royal Dispatch is now authored. The full isolated combat regression passed real sword damage to all twelve health points through both phases, a missed-lamp one-hit exhaust, actual keyboard dodges, reliable reset after fatal damage, genuine victory, actual walk-in Second Wind pickup, JSON roundtrip and defeated-boss revisit. The existing project flight sprite is used as mechanic-stage art; no narrative lines were created or revised. A presentation pass separates the HUD from the boss, lights both red-lamp lenses and renders the hero in front; a separate physical geometry fixture tests the two cargo-deck rides and return.
Continuous geometry QA passed after lowering both boarding terminals to world y=4.5. Standard jumps board the horizontal deck and counterweight; both carry the player, the post-victory harness landing is physically reachable, and the continuous return to Dispatch Landing succeeds. This uses an isolated completed-boss fixture, separately from the real twelve-hit flight victory.
