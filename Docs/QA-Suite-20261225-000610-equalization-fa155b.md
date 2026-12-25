# Adventure regression suite - 20261225-000610-equalization-fa155b

FAILED / CANCELLED: 1 of 3 explicit live tests passed.

- PASS: EQUALIZATION TRANSFER RETURN SMOKE TEST (SyrupworksDecantingGallery)

Failure: EQUALIZATION WET ROUTES SMOKE TEST FAILED: System.InvalidOperationException: Actual hoist carries player, avoiding low-headroom stair obstruction.
  at SyrupEqualizationSmokeTest.Check (System.Boolean v, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:143 
  at SyrupEqualizationSmokeTest+<WetRoutes>d__24.MoveNext () [0x003b4] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:89 
  at SyrupEqualizationSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:34  hero=(-71.52, 15.42, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
