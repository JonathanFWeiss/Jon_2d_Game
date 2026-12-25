# Windspan: a Second Wind traversal lesson and world shortcut

Status: authored and verified after Royal Dispatch. Gameplay staging only; does not revise the narrative script.

- Royal Dispatch's east exit is locked until the unique Second Wind flight harness is acquired after defeating the Pancake King. A 100+ world-unit freight causeway follows, rather than a tiny reward corridor.
- Start with a safe refuge and recovery ramps. Build a guided high launch ledge, a broad gap above a safe catch trench, and a recognisable teal receiver suspended beyond the launch ledge. Keep failed jumps recoverable.
- The receiver responds only while the hero actually executes the rising second airborne Dash. Merely possessing Second Wind, normal dashing, or jumping against it is not sufficient. Activate a persistent mechanical route latch (not an artificial one-use inventory loss).
- Add additional traversal beats after the lesson: staggered platforms, an optional high cache, several complementary local encounters, and a lower return route. Use a safe mid-room checkpoint and a landmark at the final lift.
- At the far end, an original freight access route opens a two-way shortcut to an existing safe shelf in Castle Crossroads. Inspect the exact ledge, existing checkpoints, nearby enemies and doorway clearance before authoring; preserve every original entry, door and encounter.
- Reuse proven movement, room transitions, save-backed world-state flags and scoped encounter zones. No changes to existing movement feel or unearned reward grants.

## Acceptance

1. Real input traverses the approach and performs a normal air Dash followed by a second rising Dash; the receiver detects the burst and visibly unlocks the physical shutter.
2. Without the ability, the same approach and ordinary Dash cannot activate the receiver; missed attempts return to a safe ledge or catch trench without death.
3. Actual continuous upper route and recovery return, real combat against a local encounter, cache persistence, and reciprocal shortcut travel. Prove shortcut stays locked from Crossroads before the latch is earned.
4. Preserve a readable map and ordinary save-slot behavior; use only isolated input and save tests. A human enemy-on playthrough and original final art remain necessary.

## Implementation checkpoint

The full isolated Windspan regression passed: actual Royal Dispatch entry gate, local sword encounter, ordinary Dash denial, safe catch and continuous re-ascent, a real rising Second Wind burst, upper platforms, all three fixed one-time caches, actual return-lift control, locked and unlocked Crossroads travel, persistent shutter state, and continuous lower return. Focused receiver and lower-return regressions also passed. The three hand-placed caches use a fixed kinematic trigger because dynamic coin physics was unreliable in one live run; enemy drops preserve their original collision behavior. This is a test of gameplay mechanics and geometry, not an enemy-on human playthrough.