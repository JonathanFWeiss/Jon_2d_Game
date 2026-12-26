# Breakfast War: peaceful travel hubs

All 13 rooms found by the December 25 survey to have at least three enabled travel connections and no active combat have gained optional life, vertical routes and a friendly resident. The original horizontal concourses, door/entry positions, checkpoints, gate prerequisites, existing story characters, transport and currency are retained. None of the added conversations requires payment, hides a mandatory reward or advances the campaign.

| Hub | Resident | Optional area | New platforms |
| --- | --- | --- | ---: |
| Neutral Station | Tess, ticket clerk | Waiting gallery | 5 |
| Donut Garrison | Darna, uniform mender | Repair loft | 5 |
| Mill Annex | Fenn, apprentice millwright | Mill workbench | 3 |
| Syrupworks Service Tunnel | Rill, valve attendant | Inspection catwalk | 5 |
| Yeast Rest Oven | Oma, oven keeper | Warm rest loft | 3 |
| Dispatch Landing | Sedge, airmail bag stitcher | Stitching yard | 3 |
| Watch Post | Hollis, retired lookout | Observation walk | 5 |
| Harvestworks Inspection Office | Nib, inspection clerk | Paperwork mezzanine | 3 |
| Harvestworks Service Outlet | Rollin, maintenance porter | Pipe maintenance loft | 3 |
| Harvestworks Freight Junction | Tally, cargo tally clerk | Cargo records gallery | 5 |
| Waffle Archive Erased Annex | Mneme, keeper of forgotten shelves | Forgotten reading loft | 3 |
| Quill's Reading Court | Parch, student reader | Study balcony | 5 |
| Export Gate Yard | Vera, relief volunteer | Relief balcony | 3 |
| **Total** | **13 original residents** | **26 optional dialogue beats** | **51** |

Each new area can be approached using ordinary single jumps from either side, then left by dropping back to the existing concourse. The lower paths remain available without interacting. Press E or controller north beside a resident to talk; a later visit opens the distinct second conversation if the first has been completed. Preserve the peaceful identity of each room and avoid cluttering the original route signs with new furniture.

New dialogue is original provisional writing, pending any further review against the game's manuscript. The existing writing conversation could not receive a message; no attribution to Astra is implied. The separate `HUB_RESIDENTS_BATCH_1.md`, `_2.md` and `_3.md` drafts preserve the supplied character briefs and exact provisional lines; Tess is already authored and tested. Original new art uses separate resident sprite assets.

## Actual QA evidence

- Neutral Station: `QA-Suite-20261225-210137-neutral-hub-cde647.md` (local) and `QA-Suite-20261225-210318-neutral-hub-adjacent-d34ee0.md` (seven adjacent/core cases). Verified build 210950.
- Four first-batch hubs: `QA-Suite-20261225-212435-peaceful-batch-one-a66f30.md` (four local cases), three passing adjacent cases in `QA-Suite-20261225-213039-peaceful-batch-one-adjacent-fcd492.md`, and `QA-Suite-20261225-213517-hub-safety-tail-78941b.md` (16 remaining movement, hazard and core cases). Verified build 214535.
- Eight last-batch hubs: `QA-Suite-20261225-215123-peaceful-remaining-84d1f2.md` (eight local cases, first completed run passed). Actual lower routes, upper routes, both drops, 3HP retained, actual dialogue interaction, room revisit and real save JSON were checked. Captures in `Docs/HubCaptures` are genuine in-game views. Four regional cases passed in `QA-Suite-20261225-215906-peaceful-remaining-adjacent-046da1.md` and all ten remaining cases passed in `QA-Suite-20261225-221311-peaceful-remaining-adjacent-tail-9c006f.md` (including the Redactor actual Bestiary navigation, all three actual ending choices, six core cases, 43 dispatch checks and 21 freight journeys). Final verified campaign-only build `Builds\BreakfastWar-Opening-20261225-222352\BreakfastWar.exe` (561.5 MiB, 71 scenes including menu, 3,292 packed paths, all resident art and dialogue packed; five known reference-only media excluded). All 70 rooms, 198 connections, 1,682 actual ledges and 283 modeled progression checks validate.

These are targeted live gameplay fixtures and do not certify a complete continuous human campaign run. The four personal saves and earlier demo/builds were not used or overwritten.
