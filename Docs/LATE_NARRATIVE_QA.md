# Late narrative implementation — third draft

The source Confection Crusade draft remains unchanged. The runtime catalog now carries the original lines and stable dialogue IDs. Three distinct original character sprites are imported from Assets/Art/LateStoryCharacters.png: weary pancake officer Brindle, cruller collector Len with red-laced boot, and Bess's apron-clad apprentice. Unity's Sprite Editor data provider slices exact alpha bounds without modifying the generated PNG. In the Freight Junction the player must use both earned errands and the census to read Lot 811, then actually finish Brindle's 19-line Thirteen exchange to receive the watch key. Saves that already received the older key retain it.

- Brindle's Kitchen Vestibule track has Fourth Place, Letter Home and the Post. Read one new beat per visit; in Letter Home, Tab or controller LB cycles the two original postscripts and E or controller north confirms. No branch is granted merely by reaching the room. The Seat and Truth flags are mutually exclusive by the authored choice and the later reply changes. The witness signature is earned after the Post.
- Len's new Personnel Office track has seven revisitable beats: Personnel, Bell rescue, Pulse, Seven, Paired Articles, Return to Sender and A Different Question. Optional branches can remain unavailable without preventing the independent red-lace arc. After the earned emergency bell, rescue callbacks become available and the apprentice is visibly present. The office is a deliberate small safe character refuge from Sorting Gallery, not a new short combat room.
- Quill's existing four third-draft beats (intro, census, Errata and optional seed ledger) have genuine prerequisite/visit progression. More branch-order-specific lines and Quill/Bess cross-location callbacks remain on the roadmap.

The data-driven choice engine adds conditional line visibility, mutually exclusive flags from an explicit selected response, multi-item/flag prerequisites and optional beat skipping, while preserving existing track IDs and old sequential behavior. Conversation input uses a performed callback after testing editor/device rebinding.

## Actual QA
- Len: 7 unique visits, 32 exact presented lines verified with UI assertions; actual E, walk-away/resume, once-per-visit gating, red-lace arc before rescue, rescue-state fixture, visible apprentice and JSON roundtrip. All passed.
- Brindle: both Seat and Truth variants tested in independent, isolated play sessions (17 checked exact lines in each), keyboard Tab and actual controller LB, actual E confirmation, exclusive persisted flag, later branch-specific reply, witness and JSON. All passed.
- Quill: four visits with prior-earned Lens/census and seed-ledger fixtures; 23 checked exact lines, actual interaction, walk-away/resume and persistence. Passed.
- Full Sorting Gallery route rerun after mandatory Thirteen conversation: actual E opens all 19 lines after both-item and census lock refusals; only completion grants watch key, then actual sword and continuous upper route, rewards, vestibule and reciprocal door. Passed. Enemies/press hazards isolated only for geometry, no production saves used.

38 rooms, 84 links and zero link issues; current footprint chart 351 cells, 538 ledge runs, 154 landmarks. The source draft has more early-scene characterization, untouched optional arcs and final encounters still to implement.

- Personnel Passage: actual E from upper gallery to safe office and reciprocal return to upper platform; Len present before rescue, apprentice absent until bell. Passed.
- Room audit: 38 reachable rooms, 17 adventure baselines, 0 review candidates. Map/journal regression passed keyboard and controller region cycling, all three journal pages, pause/resume.
- Windows QA build verified: Builds\BreakfastWar-Opening-20261224-041750\BreakfastWar.exe (216.2 MiB).

## Kit and Brindle's optional arc

Restored fourteen exact Draft 3 B3/B4 lines, with real stationary waiting on Kit's mark and walk-away/resume overhead correction. Earned Waited and Ninth flags separately, before actual diversion. The existing six-line Seat Post exchange reflects Kit's recommendation; expiry, original Bell Climb, all three High Chain variants (Ninth, Waited only, neither), 13 physical catches including the separate untimed final invitation, forty rescues regardless of flags, reciprocal doorways and isolated JSON all passed. See [Kit arc design and QA](KIT_CHARACTER_ARC.md). All six core regression tests passed independently.

