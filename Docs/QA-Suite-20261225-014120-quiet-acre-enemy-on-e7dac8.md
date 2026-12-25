# Adventure regression suite - 20261225-014120-quiet-acre-enemy-on-e7dac8

PASS: 1 of 1 explicit live tests passed.

- PASS: QUIET ACRE CONTINUOUS COMBAT SMOKE TEST (CastleGarrisonBattlements)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.

Scope clarification for this particular suite: the generic suite footer above describes the older geometry fixtures, but this explicitly named continuous combat case kept all Quiet Acre encounter zones enabled and used genuine movement, sword inputs, checkpoint death/reload, and manual interaction from entry through exit. Initial placement was solely in the prior Battlements connector. Actual logged measurements: six damage, six HP naturally regained (including death restore), one death, one natural retry, nine attack attempts and five Bestiary defeats. This is an actual-input scripted route with a natural retry, not a human full-campaign playthrough.
