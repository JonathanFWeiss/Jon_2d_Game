# Export Gate — Bank I: Catch Works

The first of the three rescue banks is an original non-boss set-piece. The authored room is 120 x 39, with an upper ascent, wide three-station catch deck, stepped exit balcony, lower return route, seven individually placed enemy encounters outside the main catcher, three recovery landmarks and two caches. The sprites in RescueBankAtlas.png are original generated art: an open flax sling and three non-combat pastry-soldier silhouettes. They do not use enemy HP, drops or Bestiary tallies.

## Design contract

- Complete the reunion, then interact with the red handle. Walking away before the explicit pull must not consume it. The original 13-line exchange from draft three opens a genuine reciprocal yard gate. The act of committing closes the optional pre-commit questions; no dialogue draft modified.
- First bank requires Millhand and the confirmed yard diversion. Stand at a station and E/north to start. Each new soldier is telegraphed by a lit left, centre or right portal. Move to the corresponding chain and interact to pull the visible sling; the soldier is caught only when its falling position intersects the sling horizontally at catch height. The default warning is 2.6s, fall 1.7s; sling speed 12 world units/s. Switching lanes requires actual movement. Catching fourteen completes this bank, not the whole forty-person rescue.
- A miss sends the very same soldier through the visible safety net and back to the same queue position, costs Robin a heart, and never increments a death tally. An offscreen catch is paused rather than charging an unseen miss. Death resets only the unfinished bank; a secured bank grants one stable flag, heals at its safe anchor, and saves only if a slot is active. Completed banks remain secured on revisits and JSON roundtrip.
- The first bank is not the completed finale. The second and third banks, genuine reflection choice, high chain and final family outcomes are still future work. The exit balcony and return door are usable, but no unavailable future room is in the build.

Authoring and tests: Tools > Archive > Author Export Catch Works / Smoke Test Export Red Handle / Smoke Test Export Bank Victory / Smoke Test Export Bank Retry. Only use direct isolated scenes, not a real save slot. The test is designed to exercise actual input, genuine falling motion, physical approach, catch/miss state, death/retry and persistence. Confirm results before claiming they passed.

## Initial actual QA

- First victory test passed: actual sword defeated the entrance patrol, 13 continuous ledge/ground segments reached the catcher deck with enemies isolated after combat. Actual E was denied without the diversion and Millhand. The player deliberately missed a soldier and lost one heart; that same queue entry was retried. Actual keyboard movement between all three stations and E pulled the visibly moving sling for fourteen successful catches. Completion restored health, reciprocal real doors preserved all 14 rescues, JSON roundtrip preserved the count. No real save slot used.
- Visual observation showed that top portal lights could be clipped by the camera. Follow-up polish brings the portal and falling origin into view, names the lane explicitly in the HUD, and highlights the target chain as well as the portal and label. Retest with the polished presentation, balcony path and recovery before building.
- Polished bank death/retry passed: actual centre catch followed by three deliberately unaligned drops cost exactly three hearts, with the same missed soldier continuously recycled. Actual death restored all three hearts at the checkpoint, reset the unfinished catch count to zero and did not grant a secured-bank flag. Screenshot verified the target portal, chain machinery and lane label glow; compact HUD count adjusted afterward to avoid wrapping.
- Structural validation: 40 reachable rooms, 88 directed links, 0 entry/destination errors. Footprint bake 368 cells, 560 ledge runs, 161 landmarks. The Export Gate region begins with this room only.
- Red handle regression passed all 13 exact presented lines, no action before reunion, walk away at the commit and exact unread-line resume, actual one-pull commit with optional question exclusion, completion-only gate unlock, actual reciprocal entry and persistence.
- Final polished victory regression repeated the actual fight, all 13 approach segments, the deliberate miss, all fourteen catches by real left/right movement and E, then eleven continuous exit shelf segments and collection of the balcony cache. Actual reciprocal return/revisit and JSON verified permanently secured state. The compact HUD showed 14/14 SAFE and 14/40 SAFE, all three portal/chain lights green. The lower alternate path has not yet received a continuous traversal regression.
- Latest seven-region world map and journal keyboard/controller tests passed. Updated footprint atlas includes the relocated exit cache; the room audit finds 18 preliminary adventure baselines and zero review candidates.

- Validated latest standalone Windows QA copy: Builds\BreakfastWar-Opening-20261224-050112\BreakfastWar.exe (233.0 MiB).


The first bank's exit beacon and fixed anchor have been moved to the preceding exit shelf. The isolated live exit-beacon test passed actual healing, anchor, death/retry, and reciprocal passage with Reflection Gallery.
