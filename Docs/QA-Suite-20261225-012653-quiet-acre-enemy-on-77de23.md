# Adventure regression suite - 20261225-012653-quiet-acre-enemy-on-77de23

FAILED / CANCELLED: 0 of 1 explicit live tests passed.


Failure: QUIET ACRE CONTINUOUS COMBAT SMOKE TEST FAILED: System.InvalidOperationException: Enemy-on death; inspect actual checkpoint recovery before retrying. (-53.65, -0.26, 0.00)
  at QuietAcreSmokeTest+<CombatMove>d__31.MoveNext () [0x0008f] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:102 
  at QuietAcreSmokeTest+<EnemyOnTrail>d__30.MoveNext () [0x005c8] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:72 
  at QuietAcreSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:28  hero=(-53.65, -0.26, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
