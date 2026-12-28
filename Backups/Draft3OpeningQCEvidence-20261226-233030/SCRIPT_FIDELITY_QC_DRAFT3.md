# Current-script fidelity QC: Confection Crusade, Draft 3

**Source of truth (pinned 2026-12-26):** [Confection_Crusade_Draft_3.md](https://chatgpt.com/library?file_id=libfile_fde3_f-8d57a9442bf88191a8cc4af545ea8386_db3db6c4a2288191ae0c8d1401fd0d27&account_id=personal), Library version 0, 88,522 bytes, 2,411 lines, last modified 2026-12-24 05:46 UTC. Filename search returned drafts 1, 2, and 3 only; Draft 3 is the latest located approved writing-project file. Refresh the source version before each major pass. No script changes made.

**Release gate:** all required source beats, branches and physical events observed with actual gameplay inputs on a genuine earned fresh save; optional and mutually exclusive conditions on isolated branches. Verify speaker, text, location, stage direction, availability, consequences, and ordering. Verify repeat/rest/death/save/reload behavior and all three endings. Do not silently rewrite or reclassify a scripted required beat, and don't lower established difficulty.

## Initial diagnostic (not a release score)

71 source sections; 714 formatted spoken lines across all variants and road sections; 388 isolated italic stage/trigger lines (additional nested notes and continuity notes still need reading). Current ConversationCatalog.json: 46 tracks, 83 beats, 502 lines. 341 source spoken lines have a normalized exact-text match anywhere in the catalog; 337 also match the source speaker literally (case/punctuation normalization only). 24 sections match every spoken line somewhere in the catalog; 28 have no match. These are **candidate matches, not missing-content findings or fidelity percentages**: scene-level NearbyDialogue, scripted strings, stage directions, variant text, speaker aliases and physical events may exist outside the catalog. A coincidental phrase in a different beat is not evidence.

- `SCRIPT_FIDELITY_LINE_LEDGER.csv` is the per-source-line witness checklist. All statuses are initially pending. Each line has candidate track/beat keys only where exact speaker and text match; use the source line itself for exact text. Inspect variants and notes at source lines 2369–2411.
- Earlier actual test reports are partial evidence, not a completed source-matching run. Fresh title through Neutral Station and 12 isolated story regressions were verified on runtime build 181139, but did not attempt the whole script.
- The main progression audit `FRESH_SAVE_PROGRESSION_AUDIT.md` is graph evidence; `FRESH_SAVE_PLAYTHROUGH.md` records actual gameplay route and should be reconciled with this narrative checklist.
- **Prioritize order conflicts, not just spelling.** The actual fresh main route reached Neutral Station without the scripted Quiet Acre → Brindle → Miller → Collector → second wage sequence. The existing graph places Millhand before reaching East Mill Roof, while script 04–06 depicts Brindle before Millhand, and scene 08 explicitly says mandatory. Also script 22 returns to Quiet Acre, while the current Brindle encounter is in Harvest Freight Junction. Script 32 describes checkpoints after each bank; user-approved one-per-room rule must be preserved. Review intended adaptations with Joe; do not change script or topology unilaterally. Confirm exact source 01 opening cinematic vs actual playable introduction. 
- Focus first on required scenes 01–08, 08a, both branch sequences 16–21 and B1, 22–25, 28–34. Then optional vows, visit timing and side arcs. Do not assume all numbered scenes are required where the source explicitly marks optional.

## Scene and line reference matrix

| Source scene | Lines | Spoken | Text / speaker match | Catalog candidate tracks | Existing candidate / partial evidence | Full QC |
|---|---:|---:|---:|---|---|---|
| 01  /  One at a time | 11-50 | 13 | 4 / 4 | agnes-near-bank | CastleStart / Agnes gate opening; fresh title test only verifies interactive opening, not cinematic. | Pending |
| 02  /  The employer | 51-106 | 20 | 20 / 20 | king-contract | Castle6 / Donut Garrison; 192446 genuine contract + earlier source-exact story test. | Pending |
| 03  /  The quiet acre | 107-122 | 5 | 5 / 5 | pip-quiet-acre | GarrisonQuietAcre; 174910 route and 184253 death/retry, source dialogue prior authoring. | Pending |
| 04  /  Captain Brindle | 123-136 | 4 | 4 / 4 | brindle-roof-duel | GarrisonEastMillRoof; 170618 live first duel/chalk. | Pending |
| 05  /  Further applications | 137-172 | 11 | 11 / 11 | brindle-roof-duel, fenn-millwright | GarrisonEastMillRoof; 170618 real death and rematch, all alternate attempts still need coverage. | Pending |
| 06  /  The miller | 173-216 | 13 | 8 / 8 | brindle-roof-duel, miller-equipment | Castle3 and GarrisonEastMillRoof; miller reward and wrapper separately tested; ordering requires review. | Pending |
| 06a  /  Terms of surrender | 217-256 | 12 | 7 / 7 | brindle-roof-watch | GarrisonEastMillRoof; both watch choices passed 185200; not full physical beat proof. | Pending |
| 07  /  A clean plate | 257-282 | 7 | 7 / 7 | quiet-acre-collector | GarrisonQuietAcre / GarrisonWhiteCartRoad; Collector tested 185200. | Pending |
| 08  /  The second wage | 283-318 | 12 | 12 / 12 | king-contract, len-sorting, kitchen-cart, mother-kitchen (+4 incidental candidates) | Castle6; second wage tested 185200; mandatory sequence not established. | Pending |
| G1  /  The boy with the stick | 319-338 | 6 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| G2  /  Plum stones | 339-356 | 5 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| G3  /  The river record | 357-370 | 4 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| 08a  /  A civil interval | 371-412 | 13 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| 09  /  A name for the Bridge | 413-438 | 10 | 9 / 9 | agnes-near-bank, agnes-far-bank | CastleStart/Castle6 crossing; actual Agnes revisits 190056. | Pending |
| 10  /  The first crossing | 439-456 | 6 | 2 / 2 | agnes-far-bank | CastleStart/Castle6 crossing; actual Agnes revisits 190056, later source triggers pending. | Pending |
| 11  /  An evening out | 457-474 | 6 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| 12  /  Thursday | 475-500 | 10 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| G4  /  Front of house | 501-518 | 6 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| G5  /  The critic | 519-536 | 6 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| G6  /  Ed | 537-556 | 6 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| 13  /  Pip’s correspondence | 557-572 | 5 | 3 / 3 | pip-correspondence | Castle6/Pip conversation; 190056 all three visits, current source incomplete prior catalog. | Pending |
| 14  /  The reply | 573-590 | 5 | 2 / 2 | pip-correspondence | Castle6/Pip conversation; 190056. | Pending |
| 15  /  A practical education | 591-624 | 12 | 3 / 3 | pip-correspondence | Castle6/Pip conversation; 190056, alternate greeting/props pending. | Pending |
| 15a  /  The other side of the brim | 625-652 | 8 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| P1  /  Delivery | 653-678 | 8 | 1 / 0 | pip-correspondence | Locate actual scene/trigger; not yet witnessed | Pending |
| P2  /  The small hours | 679-712 | 12 | 1 / 0 | oma-oven-keeper | Locate actual scene/trigger; not yet witnessed | Pending |
| 16  /  The city of footnotes | 713-730 | 6 | 6 / 6 | quill-correspondence | ArchiveFootnotes / ArchiveQuillCourt; prior exact Quill interaction. | Pending |
| 17  /  Special collections | 731-768 | 12 | 3 / 3 | quill-correspondence | ArchiveSpecialCollections; prior Stacker/Lens and census witnesses. | Pending |
| 18  /  Errata | 769-794 | 9 | 9 / 9 | quill-correspondence | ArchiveQuillCourt; prior revisitable Quill witnesses. | Pending |
| 19  /  A correction in the author’s hand | 795-812 | 6 | 6 / 6 | quill-correspondence | ArchiveQuillCourt + CastleMillAnnex; prior seed ledger witness. | Pending |
| Q1  /  How much is a sack? | 813-838 | 9 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| Q2  /  Revised edition | 839-854 | 5 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| Q3  /  Acknowledgments | 855-874 | 5 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| 20  /  The Lift Works | 875-924 | 16 | 1 / 0 | mother-kitchen, kitchen-red-handle | DropfieldLiftWorks; actual source encounter not yet witnessed end-to-end. | Pending |
| 21  /  His Majesty descends | 925-974 | 15 | 1 / 0 | oma-oven-keeper | DropfieldRoyalDispatch; live King boss / Second Wind but source sequence not certified. | Pending |
| B1  /  The east stair | 975-1012 | 12 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| B2  /  On paper | 1013-1034 | 7 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| B3  /  In his own time | 1035-1058 | 7 | 7 / 7 | kit-in-his-own-time, len-sorting, kitchen-cart, mother-kitchen (+4 incidental candidates) | DropfieldLiftWorks; Kit pack straps directly tested prior; latest source timings pending. | Pending |
| B4  /  Correction to the record | 1059-1082 | 7 | 7 / 7 | kit-correction, len-sorting, kitchen-cart, mother-kitchen (+4 incidental candidates) | HarvestSortingGallery; Kit stair correction separately tested prior. | Pending |
| 22  /  Thirteen | 1083-1146 | 19 | 19 / 19 | brindle-freight | HarvestFreightJunction; actual Brindle Thirteen + key earlier; source is Quiet Acre, evaluate adaptation. | Pending |
| 23  /  A little domestic economy | 1147-1180 | 8 | 5 / 5 | kitchen-cart, len-sorting, mother-kitchen, kitchen-red-handle (+4 incidental candidates) | HarvestKitchenVestibule; cart and Lens implemented; inspect exact prop staging. | Pending |
| 24  /  Personnel | 1181-1204 | 9 | 9 / 9 | len-sorting | HarvestSortingGallery; Len conversation earlier. | Pending |
| 25  /  A bell for the living | 1205-1236 | 10 | 10 / 10 | len-sorting, kitchen-cart, mother-kitchen, kitchen-red-handle (+4 incidental candidates) | HarvestSortingGallery; actual Second Wind, Millhand, bell and rescue separately tested. | Pending |
| L1  /  Paired articles | 1237-1252 | 5 | 5 / 5 | len-sorting | HarvestPersonnelOffice / Len; revisitable dialogue earlier. | Pending |
| L2  /  Return to sender | 1253-1274 | 7 | 7 / 7 | len-sorting | HarvestPersonnelOffice / Len; revisitable dialogue earlier. | Pending |
| L3  /  A different question | 1275-1286 | 2 | 2 / 2 | len-sorting | HarvestPersonnelOffice / Len; conditional dialogue earlier. | Pending |
| 26  /  The fourth place | 1287-1300 | 4 | 4 / 4 | brindle-letter | HarvestSortingGallery / Brindle; conditional dialogue earlier. | Pending |
| 27  /  The letter home | 1301-1336 | 11 | 11 / 11 | brindle-letter | HarvestSortingGallery / Brindle; both letter choices earlier. | Pending |
| 27a  /  The post | 1337-1364 | 8 | 4 / 4 | brindle-letter | HarvestSortingGallery / Brindle; earlier letter-return witness needs exact source match. | Pending |
| 28  /  The cost of a wall | 1365-1412 | 13 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| 29  /  The kitchen | 1413-1518 | 38 | 38 / 38 | mother-kitchen, kitchen-red-handle, len-sorting, kitchen-cart (+4 incidental candidates) | HarvestMotherKitchen; both reunion variants prior line tests. | Pending |
| 30  /  Questions at the stove | 1519-1594 | 26 | 26 / 26 | kitchen-rabbit, kitchen-map, kitchen-egg, kitchen-tube (+1 incidental candidates) | HarvestMotherKitchen; independent questions prior line tests. | Pending |
| 30a  /  The front door | 1595-1614 | 5 | 1 / 1 | kitchen-doorjamb | HarvestMotherKitchen; two doorjamb outcomes earlier. | Pending |
| 30b  /  The way home | 1615-1636 | 7 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| M1  /  Bread and butter | 1637-1672 | 11 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| M2  /  A small correction | 1673-1686 | 4 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| 31  /  The red handle | 1687-1726 | 13 | 13 / 13 | kitchen-red-handle, mother-kitchen, len-sorting, kitchen-cart (+4 incidental candidates) | HarvestMotherKitchen; actual handle/commit tested. | Pending |
| 32  /  The breakfast rush | 1727-1802 | 21 | 2 / 2 | yard-arrival | ExportCatchWorks, ExportReflectionGallery, ExportHighChain; actual 40-catch sequence and all three banks tested; compare stage/story beats. | Pending |
| 33  /  The decision | 1803-1852 | 13 | 7 / 7 | yard-arrival, yard-joint-watch | ExportYard; all three choice flows previously tested. | Pending |
| 33a  /  Before you sign | 1853-1892 | 9 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| 34A  /  Break the drive | 1893-1928 | 10 | 10 / 10 | yard-break-drive, ending-school, ending-agnes, fenn-millwright | Export ending A; 185200/190056 actual branch evidence, exact source/staging pending. | Pending |
| 34B  /  Give me the watch | 1929-1960 | 8 | 8 / 8 | yard-watch-order, ending-roof | Export ending B; 185200/190056 actual branch evidence, exact source/staging pending. | Pending |
| 34C  /  Open the granaries | 1961-2026 | 22 | 21 / 21 | yard-granary-order, ending-quill, len-sorting, kitchen-cart (+5 incidental candidates) | Export ending C; 185200/190056 actual branch evidence, exact source/staging pending. | Pending |
| 35  /  Small things that survive | 2027-2090 | 18 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| 36  /  One last crossing | 2091-2110 | 4 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| R1  /  Rest ovens | 2111-2148 | 11 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| R2  /  The gate | 2149-2176 | 8 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| R3  /  In transit | 2177-2212 | 9 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| R4  /  Things people notice | 2213-2278 | 14 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| R5  /  Weather at the gate | 2279-2302 | 6 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |
| R6  /  At work | 2303-2368 | 20 | 0 / 0 | None in catalog | Locate actual scene/trigger; not yet witnessed | Pending |

## Evidence template

For each source row record: current build and isolated save root, actual room and route, prerequisites earned, input and trigger, presented speaker/text, physical prop/action, resulting flags/quest/doors, expected ordering, observed video or screenshot and log reference, and result (pass, mismatch, not run, approved adaptation). Do not count a static match as a pass. Report blocker/severity and exact source line, do not append speculative lore. After fixing a deviation, run both the affected scene and its preceding/following scenes, save/reload and any impacted ending. 

### First verified source-aligned dialogue witness (Dec 26)
Scene 02: all 20 Draft 3 spoken lines match the exact ordered ExpectedText / ExpectedSpeaker arrays in KingContractSmokeTest (20/20, strict ordered subsequence of 23 authored lines). The actual rendered UI speaker/text test passed in QA-Suite-20261226-185200-release-story-7a5244.md, and the real fresh-title run QA-FreshOpeningMovement-20261226-192446.md separately traversed all 23 authored contract IDs, signed and saved/reloaded the clue. All 20 spoken source rows now carry partial-dialogue verification; staging, prerequisites and preceding/following scene order are still open. The source bowstring and portrait physical staging need specific visual checks; a narrated direction is not necessarily equivalent. The checklist is not marked fully passed.

Scene 03: all five Draft 3 spoken lines match exact ordered QuietAcreSmokeTest LowTrail hardcoded speaker/text arrays. Previous actual rendered line witness PASS QA-Suite-20261225-014340-quiet-acre-b2c22f.md; recent live combat/traversal PASS 174910 does not by itself retest that conversation. These five rows are marked historical isolated dialogue witness; full playthrough ordering, entrance, battlefield/crow physical staging and no-music directive remain pending. No music additions or modifications.

## Approved route revision / 2026-12-26 20:42 ET

Joe explicitly selected Draft 3 as main-route authority. Above matrix remains the initial diagnostic snapshot; the line ledger now points section 06's remaining eleven spoken lines to the new roof dialogue. Section 02 partial evidence updated with genuine 204206 title, all 23 contract rows, save/reload and actual route locks. The 18 Edit Mode gate checks (203813) prove prerequisite rules and authored scene references, not the physical playthrough. New game only: contract, Quiet Acre clue, Wall Jump and Captain/Dash, Brindle/yield, Bess/Millhand/wrapper, watch, Collector, second wage/warrant before onward doors. Old save route preserved. The script stays unchanged. Full fresh journey, physical staging of chapter 01 and 06, mandatory 08a and later story checks remain release blockers. Do not distribute an unverified new build. Existing work was backed up before scene and code edits.

20:47 ET: focused strict East Mill suite 204457 passed with actually earned duel, two lethal retries, exact 13 source-spoken lines in 06 including yield plus seven bridged stage captions, one permanent Millhand grant and actual wrapper-before-watch. Courtesy watch choice observed to completion. The prior contract/Acre/Wall Jump/Dash were only explicitly seeded in isolated QA. Full campaign and physical events remain pending; section 06 now has partial live witness in the ledger. 

20:51 ET: isolated strict suite 205023 passed both source 07 and 08 exact dialogue, cart animation/ring, real warrant and seven crowns; source order conditions checked, previous flags explicitly seeded. Source stage completeness and full earned main route remain pending.

21:15 ET - mandatory 08a newly authored; both actual-input source branches 211236 passed 2/2 including exact text, physically operated level grate, actual ring, both road crossings, actual Depot hatch and return without awarding a Freight Permit. Original prior story facts in this isolated test explicitly seeded. Both choice-specific source lines and all other 08a spoken lines now have partial witness. Source physical hand/ladder and audio still need polish; full campaign remains open.
