# Adventure regression suite - 20261225-010858-equalization-25d814

FAILED / CANCELLED: 2 of 5 explicit live tests passed.

- PASS: EQUALIZATION TRANSFER RETURN SMOKE TEST (SyrupworksDecantingGallery)
- PASS: EQUALIZATION WET ROUTES SMOKE TEST (SyrupworksEqualizationHall)

Failure: EQUALIZATION RECOVERY COMBAT SMOKE TEST FAILED: System.InvalidOperationException: East cage did not reach upper gantry.
  at SyrupEqualizationSmokeTest+<RecoveryAndCombat>d__28.MoveNext () [0x00453] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:189 
  at SyrupEqualizationSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:34  hero=(26.36, 8.08, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
