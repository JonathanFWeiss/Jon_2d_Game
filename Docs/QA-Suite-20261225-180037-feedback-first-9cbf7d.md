# Adventure regression suite - 20261225-180037-feedback-first-9cbf7d

FAILED / CANCELLED: 2 of 4 explicit live tests passed.

- PASS: PLAYTEST FEEDBACK SMOKE TEST (CastleStart)
- PASS: QUIET ACRE CONTINUOUS COMBAT SMOKE TEST (CastleGarrisonBattlements)

Failure: QUIET ACRE WEST TRENCH REST SMOKE TEST FAILED: System.InvalidOperationException: Actual bank is dry, grounded, full health and outside the dormant patrol.
  at QuietAcreSmokeTest.Check (System.Boolean v, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:278 
  at QuietAcreSmokeTest+<TrenchRestSafety>d__38.MoveNext () [0x00180] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:136 
  at QuietAcreSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:28  hero=(-58.50, 2.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
