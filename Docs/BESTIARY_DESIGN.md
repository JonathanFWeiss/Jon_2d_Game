# Bestiary: pause / inventory screen

Requested and implemented December 24. The ten current enemy types have their own original field notes and project-sprite portraits; no existing narrative dialogue was changed.

## Player experience

- A Bestiary tab accessible from the pause/inventory screen with keyboard and controller. Browse discovered enemy types, including major bosses, without resuming combat.
- Each entry includes an original display name, portrait or silhouette, total defeated in this save, plus concise original lore about the type's faction, job, habitat, behavior or history. Undiscovered types remain hidden or silhouette-only, with no premature plot spoilers.
- Discovery can occur on first real encounter; defeat count remains zero until a genuine defeat. Later lore tiers are optional.

## Data and counting

- Stable species ID for each intentionally authored enemy and boss. Separate meaningful variants; never infer species from room-placement instance names.
- Count one genuine defeat per death, including legitimate respawned enemies. One-time bosses count only once. Do not count projectiles, hazards, noncombat pogo creatures, fixture kills or despawns; summoned helpers only if cataloged.
- Persist counts and discoveries per save; older files migrate with unrecorded totals, not invented retroactive kills. New save resets its own entries only.
- Original lore consistent with Confection Crusade's food-war factions; do not copy a peer or revise current dialogue without separate narrative review.

## Acceptance

- Real sword kills increment the correct species; different legitimate respawns increment again; boss revisits do not duplicate.
- Hazards, projectile destruction, nonlethal pogo interactions and scene unload never inflate counts.
- Counts and discoveries survive save/reload independently in isolated slots; fresh and legacy files migrate correctly.
- Pause/inventory tab opens/closes, shows readable counts and lore, scrolls the catalog and supports controller focus/cancel without resuming gameplay.

## Implemented interface and QA

Pause with P / Esc / controller Start, then choose Bestiary or press B / controller Y. Browse with arrows or D-pad, return to pause with Esc, Start, or controller B without resuming combat. The guide shows a discovered-only scrollable list, current species portrait, defeat count, category and original lore. Ten catalog entries cover all currently authored combatant classes, including three major encounter types. Existing enemy sprites are prototype portraits; the final art pass can replace each independently.

The catalog maps exact concrete scripts to stable species IDs, not placement names. Nearby active camera-visible foes are discovered; actual accepted player sword, upslash and pogo damage can count a lethal transition. Direct fixture damage, unloads, despawns, projectiles and hazards cannot create tally records. Ordinary respawns count again, while one-time boss keys deduplicate victory. Bestiary counts and discovery entries use save schema v6, with no retroactive fabricated kills in old saves. Previous saves still load, but previous builds do not support v6, so use a separate QA save slot.

Verified:
- Portrait atlas: 10 valid prefab/art references and visual review of all-entry guide layout.
- Windspan actual controller sword: two genuine kills of a respawned warrior, discovered thrower with zero defeats, direct fixture kill exclusion, hidden dormant flyer/boss, per-entry lore and sprite, JSON round-trip, P / B / arrows / Esc and controller Start / Y / D-pad / B.
- Pancake King: partial fight and retry leave zero defeats, all 12 real sword hits complete both phases, exact one defeat, JSON and reciprocal revisit preserve count.
- Actual isolated disk slot fixture: repeat ordinary entries, zero-count discovered entries, deduplicated boss and actual per-slot save/load and old save migration. Real slots untouched.

Tools > Bestiary > Build Portrait Atlas; Smoke Test Windspan Bestiary; Preview Complete Guide (Isolated). The preview is Editor-only and uses explicitly synthetic counts with no active save slot.

December 24 Harvestworks extension: Inspection Automaton is now species 11. Its two genuine sword strikes and correct one-defeat tally passed a live mechanics test. A prototype portrait uses the existing regulator art; replace with dedicated final artwork later.

