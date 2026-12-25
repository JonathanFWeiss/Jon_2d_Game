# Adventure regression suite - 20261224-235628-equalization-d18281

FAILED / CANCELLED: 1 of 3 explicit live tests passed.

- PASS: EQUALIZATION TRANSFER RETURN SMOKE TEST (SyrupworksDecantingGallery)

Failure: EQUALIZATION WET ROUTES SMOKE TEST FAILED: System.InvalidOperationException: Actual landing (-70.00, 2.74, 0.00) expected -70,6.74
  at SyrupEqualizationSmokeTest.Check (System.Boolean v, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:135 
  at SyrupEqualizationSmokeTest+<Move>d__27.MoveNext () [0x00204] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:126 
  at SyrupEqualizationSmokeTest+<WetRoutes>d__24.MoveNext () [0x001d8] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:82 
  at SyrupEqualizationSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:33  hero=(-70.00, 2.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
