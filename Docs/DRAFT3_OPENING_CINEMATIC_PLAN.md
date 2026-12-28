# Draft 3 source 01 staging plan

Authoritative source: Confection_Crusade_Draft_3.md, lines 11–50 (existing QC ledger). This is a staging checklist for the already approved script alignment, not a new feature pitch or script rewrite.

## Sequence

1. Genuine new-game route only; existing saves retain their current opening. Persist completed cinematic only when the actual sequence ends, replay safely if interrupted previously.
2. Black screen for the first two exact lines; reveal Agnes's ring, iron harness and Robin's left heel as bridge complains about the spur. Use original Agnes and Robin art and an authored camera pullback, not external footage.
3. Robin lifts foot, bridge blinks, river seen through ring. Exact cavalry/apology dialogue.
4. Pip's visible arrow interrupts; use original Pip sprite and exact instruction. Show a separate folded paper prop.
5. Reveal a blue portal with original upside-down Captain and thrower actors, brass watch. Exact wind/spacing/drop lines.
6. Forty visible portal/drop cues, staged; actual player control is returned in the air on the sneeze toward safe gate approach. The final ball needs a real optional sword-interaction witness without changing initial energy, health or inventory unfairly. The game title overlays actual impact.
7. Exact closing Pip and Bridge lines. Show spur still in left rail and paper pinned to the gate. Existing later optional Agnes spur/name dialogue must use source continuity rather than repeating the cinematic; King's employer conversation remains next.
8. Return to original CastleStart control, camera and checkpoint. No healing/reward/savepoint addition; no external music/recordings.

## QC

Actual genuine title New Game, source exact speaker/line ordering, black timing, visual stage events, actual control handoff, both sword and missed-ball paths, restore baseline physics/camera, no permanent reward duplication, persistence across new save/title reload, later Agnes and King continuity. This is not complete until demonstrated in gameplay; use isolated slot and retain original title/scene files before edits.

## Practical integration

Prefer a single new-game-only component on the existing CastleStart scene with temporary UI framing and authored stage props (not a new graph room). Gate the introduction independently of old saves. Preserve current start point and first actual coin/tutorial, body/controls restoration on interruption; verify all UI interactions do not accidentally advance twice. Add exact witness to FreshTitleCampaignSmokeTest and keep the genuine earned strict fixture independent. Do not change the screenplay.
