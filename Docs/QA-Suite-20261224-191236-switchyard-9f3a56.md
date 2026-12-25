# Adventure regression suite - 20261224-191236-switchyard-9f3a56

FAILED / CANCELLED: 0 of 4 explicit live tests passed.


Failure: RAIL SWITCHYARD FORK RETURN SMOKE TEST FAILED: System.InvalidOperationException: Actual movement timeout -74.8,4.74
  at RailSwitchyardSmokeTest+<Move>d__24.MoveNext () [0x00069] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailSwitchyardSmokeTest.cs:91 
  at RailSwitchyardSmokeTest+<DepotApproach>d__19.MoveNext () [0x0007d] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailSwitchyardSmokeTest.cs:31 
  at RailSwitchyardSmokeTest+<ForkReturn>d__20.MoveNext () [0x003be] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailSwitchyardSmokeTest.cs:39 
  at RailSwitchyardSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailSwitchyardSmokeTest.cs:27  hero=(-76.20, 2.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
