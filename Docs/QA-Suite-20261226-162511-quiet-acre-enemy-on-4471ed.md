# Adventure regression suite - 20261226-162511-quiet-acre-enemy-on-4471ed

FAILED / CANCELLED: 0 of 1 explicit live tests passed.


Failure: QUIET ACRE CONTINUOUS COMBAT SMOKE TEST FAILED: System.InvalidOperationException: Enemy-on movement timeout toward -58.5,2.74
  at QuietAcreSmokeTest+<CombatMove>d__40.MoveNext () [0x0007f] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:187 
  at QuietAcreSmokeTest+<EnemyOnTrail>d__37.MoveNext () [0x005ff] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:88 
  at QuietAcreSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\QuietAcreSmokeTest.cs:28  hero=(-56.80, 1.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
