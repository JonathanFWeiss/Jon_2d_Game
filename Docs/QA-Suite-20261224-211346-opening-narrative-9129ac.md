# Adventure regression suite - 20261224-211346-opening-narrative-9129ac

FAILED / CANCELLED: 0 of 4 explicit live tests passed.


Failure: OPENING EMPLOYER SMOKE TEST FAILED: System.InvalidOperationException: Actual exact speaker and line 2
  at KingContractSmokeTest.Check (System.Boolean v, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\KingContractSmokeTest.cs:105 
  at KingContractSmokeTest.CheckLine (System.Int32 i) [0x00006] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\KingContractSmokeTest.cs:92 
  at KingContractSmokeTest+<Trial>d__14.MoveNext () [0x0023d] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\KingContractSmokeTest.cs:67 
  at KingContractSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\KingContractSmokeTest.cs:53  hero=(-39.39, 2.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
