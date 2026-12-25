# Adventure regression suite - 20261225-013236-quiet-acre-enemy-on-20eb5f

FAILED / CANCELLED: 0 of 1 explicit live tests passed.


Failure: QUIET ACRE CONTINUOUS COMBAT SMOKE TEST FAILED: System.InvalidOperationException: Actual landed (26.35, 18.74, 0.00) expected 27.6,18.74
  at QuietAcreSmokeTest.Check (System.Boolean v, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:219 
  at QuietAcreSmokeTest+<Move>d__39.MoveNext () [0x00204] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:210 
  at QuietAcreSmokeTest+<JumpThen>d__40.MoveNext () [0x000a4] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:211 
  at QuietAcreSmokeTest+<EnemyOnTrail>d__33.MoveNext () [0x009b3] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:81 
  at QuietAcreSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:28  hero=(26.35, 18.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
