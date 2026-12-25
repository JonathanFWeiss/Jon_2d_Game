# Export Yard decision and playable main-story endings

The first pass follows the user's third draft scenes 32–34. It is a branching playable adaptation, not a complete performance of every scene or optional callback. No changes have been made to the source manuscript.

## Final refuge and route

- The high-chain balcony's actual yard door is available only after Bank III. All forty rescues are required. Kit and the King have new original sprite silhouettes (atlas `Assets/Art/ExportYardActors.png`); the last falling soldier uses Kit's dedicated sprite. The yard's original stopped-machinery panorama is `Assets/Art/ExportYardBackdrop.png` (1536 x 1024).
- Mother presents six exact final rescue/reunion and yard-decision lines before any preview is available. Three separated objects expose the handle, watch and whistle/hook consequences. Inspect once, walk away freely, inspect another, and confirm with a second input at the same object. No irreversible choice occurs on inspection.
- The earned reciprocal service stair leads to Quill's reading court. The third decision requires the existing six-line seed ledger conversation and the King's three-line Joint Watch exchange. Quill's earlier exchanges remain unchanged. Without the plan, the hook explicitly directs the player to Quill; with the plan but no Joint Watch, it directs the player to the King. Actual choice grant permanently opens only its own epilogue door.
- Separate slot-specific pre-confirmation snapshot is written before a real save slot commits. The main menu can fork a completed playthrough's pre-ending snapshot into an unused slot, never overwrite the original. A failed snapshot blocks commitment and presents a retry message. This protects the story's instruction that the player can revisit the choice.

## Playable epilogue prototypes

Three intentional safe narrative rooms rather than encounter-filled padding. Existing original scenery is temporarily repurposed; the source's unique school, roof, home, flood, river and post-credit staging still deserve custom scenery/animation. The player completes small distinct actual actions:

1. **Break the Drive:** three-line decision follow-through, school teacher's four exact lines, Agnes's three lines, five physical family-count points and an explicit ending action.
2. **Take the Watch:** six exact lines and the actual choice to sign the next order, young soldier's two lines and an explicit ending action.
3. **Open the Granaries:** King's five exact lines, three real E-operated pump shift points, Quill/Mother's full 16-line final exchange and an explicit ending action. This branch requires actual earned Joint Watch; the choice is not freely granted.

Each epilogue has a reciprocal passage back to the yard and a closing main-story-complete card, so exploration stays available. No ending can change after commitment in the same slot. Real music and full credits production are separate future work. The teacher, family group and epilogue machinery include clearly temporary props/art. The yard choice objects are now distinct original red handle, pocket watch, empty hook and conditional whistle sprites. Optional variants for Public, Letter, Witness, Window, Dogs, Ear, Through Shot, Kit Ninth/Waited, Pass, road dialogue and cinematics remain for a later narrative pass.

## Acceptance criteria

Three separate direct-scene isolated live tests: actual locked then earned yard door; exact Mother's dialogue; early and late third-choice locks; real walk-away preview cancellation; second explicit input for one mutually exclusive ending; other outcome door stays locked. The granary route additionally requires real reciprocal Quill stair, six exact Quill lines, and actual King's exchange, followed by gamepad confirm. Each selected epilogue must receive its real actions/dialogue, completion card, reciprocal return, and isolated JSON persistence. Disk replay test must never access actual save slots and must refuse an occupied destination. Check topology, map/journal and the build independently before reporting a pass.

## Current status

All three isolated live outcome regressions passed. A and B verified actual E preview, walk-away cancellation, exclusive second E, other gates locked, actual selected scene, exact dialogue, family walk or signature, completion card, reciprocal return and JSON. C tested real Quill shortcut both ways, exact six-line seed plan, King's three lines, earned original whistle, explicit gamepad confirmation (after correcting test-harness polling), three actual pump interactions, sixteen exact concluding lines, completion and JSON. The original prop presentation was visually verified. Isolated disk replay test passed, refusing occupied destination and preserving source choice while new branch uses an empty slot. Real save slots were never used. Topology: 46 rooms, 102 links, zero entry/destination errors; audit 20 adventure baselines, zero review candidates. Atlas: 418 screen-scale cells, 627 exposed runs, 187 landmarks. Regional map and journal keyboard/controller passed. Full human fresh-save playthrough and expanded world depth remain open.


Verified Windows QA copy: Builds\BreakfastWar-Opening-20261224-061150\BreakfastWar.exe (254.5 MiB).
