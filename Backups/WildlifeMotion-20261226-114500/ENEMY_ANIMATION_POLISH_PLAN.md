# Enemy animation polish — planned quality pass
Requested by Joe, December 26, 2026 at 10:34 ET. Roadmap Page updated. This document records the initial source audit, not a claim that animation has been improved. No animation asset or scene change is part of the approved REST checkpoint pilot.

## Baseline and priorities
The Bestiary contains 26 species, 10 unique-encounter species and 16 ordinary species. The asset tree contains 77 AnimationClip (.anim) and 28 AnimatorController files (includes reference/demo/UI/hero assets, not an enemy-coverage count). The legacy Pancake Thrower, Shouter and Stack Warrior use Animator state changes; RocketPack uses a trail and scale/movement cues. Several later original foes use phase-dependent tint, scale or warning areas instead of articulated sprite animation. Crustback and Crumb Hound use original sheet art attached as a render-only child (ThematicWildlifeArt.cs): a bottom-anchored squash/stretch motion, plus Hound crouch and jump, but no distinct animated legs. EnemyBase handles hit flash, damage, corpse spawn, loot and immediate enemy destruction; never delay its combat or reward logic merely to show a defeat animation.

Start with four contrasting ordinary species and one major encounter:
| Species | Current visual approach | Target |
|---|---|---|
| Crustback | Original sprite, simple scale pulse | 6–8 distinct leg/armor walk poses; deliberate heavy footfalls; idle feelers; compressed hit and crumble |
| Crumb Hound | Original sprite with anticipatory crouch and airborne stretch | Run cycle and separate crouch, spring, arc, landing, recovery; unmistakable forward eyes and paw motion |
| Pancake Thrower | Legacy animator windup/idle/reload states | Hands visibly collect, hold and release the existing projectile; distinct recovery; no release before actual projectile spawn |
| Blot Moth | Scale/tint and physical marked ink drop | Articulated parchment wings and flight cadence, tucked dive/drop posture, ink sac recoil; keep the locked drop lane and warning |
| Pressure Regulator | Color/scale cues, physical steam column and lane | Moving gauge, mechanical shutters/pistons, distinct charge/steam/recovery poses; do not alter timed hazard or collision logic |

Second wave: rank-and-file Warrior, Shouter, Jetpack Pancake, Syrup Slime, Bellows Mite, Cistern Skater, Silt Lantern, Ribbon Warden, Sluice Shell, Belfry Ticker, Sailback, Inspection Automaton. Third wave: remaining 9 unique encounters: Stack Warrior, Pancake King, Stacker, Sourdough Keeper, Reclaimer, Redactor, Bellwright, Decanter, Captain Brindle. (Brindle yields; use a surrender pose, not death.) Group by state and authored behavior rather than forcing one generic motion rig.

## Art and implementation principles
- Continue the original Breakfast War sprite language and regional palette; no peer-game sprites, traced frames or recognizable borrowed designs. Preserve existing portraits and silhouette recognition. Work from each existing source sprite; align the frames to a shared foot/contact anchor using consistent pixel density.
- Separate inactive/idle, locomotion, anticipation, active, recovery, struck/staggered, and defeat/yield states. Prefer hand-authored or original generated distinct poses for limbs/armor/wings; use restrained additive squash/stretch, blink, recoil and secondary motion for polish, not as a substitute for actual frames.
- For legacy AnimatorController assets, inspect current state/parameter/clip bindings and preserve timing and event callbacks; do not change hero or unrelated shared controllers.
- For newer phase-driven enemies, renderer-only children and a small visual-state interface may read the authoritative existing gameplay phase/time/velocity. Never let visual animation decide attack collision, launch time, body position, invulnerability, HP or the reward. Avoid per-frame allocations and visual-state drift on disable/re-enable. Keep hit-flash and tint compatibility.
- Defeat visuals may detach and run as a non-solid, short-lived visual effect when existing logic destroys the enemy; avoid double corpses, loot or Bestiary count. For unique encounters, use the actual completion state; no fake kill or copied reward.
- Validate visual alignment in the actual camera at normal scale; no clipping, apparent floating, mirror flips at wrong times, missing frames, visible snapping, animation-induced unfair contact or excess effects. Keep all original art and backups until a variant passes.

## Proof for each species
Capture before/after actual Play Mode sequences (idle, movement, anticipation, attack/recovery, damage, defeat where appropriate). Check sprite/child transforms only, real collider and hazard geometry/attack timing unchanged, correct telegraph before contact, correct projectile release and recovery, and original drop/Bestiary counts. Test normal enemy-on gameplay, offscreen activation, replay after respawn and save/return. For bosses run both phases in the normal arena, all existing completion/ability regressions, and retry. Hold original timing unless a separate deliberate balance change is logged and tested. Run actual input regressions and a campaign-only build only after the focused pass; retain baseline build and personal saves. 

