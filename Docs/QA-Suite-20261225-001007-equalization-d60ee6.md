# Adventure regression suite - 20261225-001007-equalization-d60ee6

FAILED / CANCELLED: 1 of 3 explicit live tests passed.

- PASS: EQUALIZATION TRANSFER RETURN SMOKE TEST (SyrupworksDecantingGallery)

Failure: EQUALIZATION WET ROUTES SMOKE TEST FAILED: System.InvalidOperationException: Actual swim failed toward (-55.30, 9.50) from (-61.20, 12.74)
  at SyrupEqualizationSmokeTest+<Swim>d__26.MoveNext () [0x00060] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:139 
  at SyrupEqualizationSmokeTest+<WetRoutes>d__24.MoveNext () [0x006f0] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:105 
  at SyrupEqualizationSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:34  hero=(-61.20, 12.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
