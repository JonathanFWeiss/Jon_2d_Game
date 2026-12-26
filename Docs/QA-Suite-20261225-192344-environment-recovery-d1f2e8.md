# Adventure regression suite - 20261225-192344-environment-recovery-d1f2e8

FAILED / CANCELLED: 1 of 5 explicit live tests passed.

- PASS: ENVIRONMENTAL RECOVERY SMOKE TEST (CastleStart)

Failure: ENVIRONMENTAL RECOVERY SMOKE TEST FAILED: Castle2 phase=3 System.InvalidOperationException: Actual contact loses exactly one heart and returns to previous stable bank for 1.2 seconds; at (-47.84, 10.74, 0.00), HP=2
  at EnvironmentalRecoverySmokeTest.Check (System.Boolean yes, System.String text) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EnvironmentalRecoverySmokeTest.cs:28 
  at EnvironmentalRecoverySmokeTest.Tick () [0x00335] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EnvironmentalRecoverySmokeTest.cs:53 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
