# Adventure regression suite - 20261226-162040-quiet-acre-enemy-on-6fdaef

FAILED / CANCELLED: 0 of 1 explicit live tests passed.


Failure: QUIET ACRE CONTINUOUS COMBAT SMOKE TEST FAILED: System.InvalidOperationException: Enemy-on movement timeout toward -8,-0.26
  at QuietAcreSmokeTest+<CombatMove>d__39.MoveNext () [0x0007f] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:182 
  at QuietAcreSmokeTest+<EnemyOnTrail>d__36.MoveNext () [0x005de] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:84 
  at QuietAcreSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:28  hero=(-50.20, -0.26, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
