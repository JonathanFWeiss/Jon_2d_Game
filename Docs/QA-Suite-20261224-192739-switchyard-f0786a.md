# Adventure regression suite - 20261224-192739-switchyard-f0786a

FAILED / CANCELLED: 2 of 4 explicit live tests passed.

- PASS: RAIL SWITCHYARD FORK RETURN SMOKE TEST (HarvestServiceOutlet)
- PASS: RAIL SWITCHYARD CATCH ROUTE SMOKE TEST (HarvestRailSwitchyard)

Failure: RAIL SWITCHYARD HIGH GALLERY SMOKE TEST FAILED: System.InvalidOperationException: Actual movement timeout -84.8,4.74
  at RailSwitchyardSmokeTest+<Move>d__24.MoveNext () [0x00069] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailSwitchyardSmokeTest.cs:91 
  at RailSwitchyardSmokeTest+<JumpThen>d__25.MoveNext () [0x000a4] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailSwitchyardSmokeTest.cs:92 
  at RailSwitchyardSmokeTest+<HighGallery>d__22.MoveNext () [0x00159] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailSwitchyardSmokeTest.cs:79 
  at RailSwitchyardSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailSwitchyardSmokeTest.cs:27  hero=(-83.80, 2.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
