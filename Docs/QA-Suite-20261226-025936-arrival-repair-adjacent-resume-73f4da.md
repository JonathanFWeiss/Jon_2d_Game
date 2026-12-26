# Adventure regression suite - 20261226-025936-arrival-repair-adjacent-resume-73f4da

FAILED / CANCELLED: 2 of 13 explicit live tests passed.

- PASS: EQUALIZATION TRANSFER RETURN SMOKE TEST (SyrupworksDecantingGallery)
- PASS: EQUALIZATION WET ROUTES SMOKE TEST (SyrupworksEqualizationHall)

Failure: EQUALIZATION RECOVERY COMBAT SMOKE TEST FAILED: System.InvalidOperationException: West sentry dormant until approached.
  at SyrupEqualizationSmokeTest.Check (System.Boolean v, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:252 
  at SyrupEqualizationSmokeTest+<RecoveryAndCombat>d__28.MoveNext () [0x0012d] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:185 
  at SyrupEqualizationSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:34  hero=(-80.70, 2.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
