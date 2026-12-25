# Donut Garrison — Flooded Barracks

## Design

The peaceful Garrison deserves its own map and a nearby substantive adventure with varied movement, not another connecting hallway. Its original flooded barracks stretches 120 world units across uneven roof levels and a deep cistern. An earned Millhand path via the old Mill Annex leads to this branching room; a separately earned sluice chain opens a two-way shortcut to the lower Ruined Battlements. The safe annex receives only a short eastern extension; its existing ledger, chain, reward and original return remain intact. The legacy Donut Garrison, Mill Annex and Ruined Battlements scenes now belong to Donut Garrison, rather than Siege Castle. The legacy Syrupworks Intake is grouped into Syrupworks. The chart has eight named regions.

- Dry play: explicitly authored ascending ledges, boarding and riding the moving barracks ferry, far east gantry and sluice chain. Enemies at individual heights; rests before and after the ferry.
- Wet play: actual four-direction water, safe deep floor and two different obstacles (bottom baffle and suspended grate). Dive to recover abandoned payroll, rise over the bottom baffle, dive beneath the upper obstruction, and swim-jump to the east bank. A separate lower staircase joins the upper sluice path.
- Optional lookout: additional climbing ledges and hidden reserve cache, with a reversible route back to the exit. Three one-time cache IDs, six recovery landmarks, and ten encounter zones in total.
- New wildlife: Cistern Skater, an original crouching ring-crusted water insect. It visibly tucks before a fixed arc to a locked landing point; it does not retarget midair. Its contact only hurts during the leap. Dive beneath it or attack during the surface recovery. It has two HP, original sprite portrait and lore; actual accepted lethal player damage increments the Bestiary count.
- Original art: `Assets/Art/GarrisonFloodedBarracksBackdrop.png` and `Assets/Art/GarrisonCisternSkater.png` (precisely cropped transparent sprite); no new music or borrowed assets.

## QA

Tools > Scene Map > Smoke Test Flooded Barracks Dry and Combat (start CastleMillAnnex directly with no active save) drives actual arrival, surface creature warning, dive and contact, real sword inputs and Bestiary, continuous dry ledges, actual moving ferry, denied then authorized Millhand chain, cache, reciprocal doors and JSON persistence. Ordinary enemy zones are isolated for platform geometry.

Tools > Scene Map > Smoke Test Flooded Barracks Swim and Loft (start GarrisonFloodedBarracks directly with no active save) drives walking into actual water, four-direction movement around the two baffles, underwater cache and health intact, actual swim jump, continuous lower ascent and optional lookout/balcony collection and return. No user save files are used.

Status: both isolated live tests PASSED after combat spacing/knockback and terrain clearance polish. Actual skater tuck, fixed leap, diving dodge, contact damage, two real underwater sword strikes, portrait/lore/tally, full ferry ride, denied then earned Millhand passage, three actual reciprocal transitions, and JSON persisted. Actual player walked into water, swam over and under two physical baffles, retrieved the submerged payroll, swim-jumped to the east bank, completed the entire alternate ascent, climbed the optional lookout and returned safely. Water tint and thin surface rim visually inspected. 120 x 43 irregular chamber with 31 audited top runs, 12 enemy placements in ten zones, six beacons, 3 caches. 49 rooms, 114 links, zero unavailable or entry/destination errors, seven unique health IDs. 23 adventure baselines, zero review candidates; atlas 479 genuine footprint cells, 719 ledge runs, 215 landmarks. Bestiary 15 species. Dedicated Garrison map visually inspected with four connected rooms, all eight regional labels visible.

