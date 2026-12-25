# Adventure regression suite - 20261225-001700-equalization-9e45cc

FAILED / CANCELLED: 1 of 3 explicit live tests passed.

- PASS: EQUALIZATION TRANSFER RETURN SMOKE TEST (SyrupworksDecantingGallery)

Failure: EQUALIZATION WET ROUTES SMOKE TEST FAILED: System.InvalidOperationException: Actual movement timeout -37.1,15.74
  at SyrupEqualizationSmokeTest+<Move>d__27.MoveNext () [0x00069] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:153 
  at SyrupEqualizationSmokeTest+<WetRoutes>d__24.MoveNext () [0x007f9] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:109 
  at SyrupEqualizationSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:34  hero=(-38.20, 14.63, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
