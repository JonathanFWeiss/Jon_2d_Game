# Adventure regression suite - 20261226-145413-robin-swim-reservoir-aad9a3

FAILED / CANCELLED: 1 of 2 explicit live tests passed.

- PASS: COUNTERFLOW RESERVOIR CURRENT COMBAT DRY SMOKE TEST (SyrupworksPressureLock)

Failure: COUNTERFLOW RESERVOIR SWIM LOFT SMOKE TEST FAILED: System.InvalidOperationException: Movement timeout 3.6,4.74
  at CounterflowReservoirSmokeTest+<Move>d__21.MoveNext () [0x00071] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\CounterflowReservoirSmokeTest.cs:82 
  at CounterflowReservoirSmokeTest+<WetLoft>d__17.MoveNext () [0x00717] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\CounterflowReservoirSmokeTest.cs:71 
  at CounterflowReservoirSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\CounterflowReservoirSmokeTest.cs:31  hero=(4.20, 2.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
