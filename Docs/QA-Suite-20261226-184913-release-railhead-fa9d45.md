# Adventure regression suite - 20261226-184913-release-railhead-fa9d45

FAILED / CANCELLED: 0 of 1 explicit live tests passed.

- FAIL: EXPANDED RAILHEAD SMOKE TEST (SyrupworksRailhead)
EXPANDED RAILHEAD SMOKE TEST FAILED at step 7, route index 8: System.InvalidOperationException: Real input landed at (-22.20, 2.74, 0.00) expected (-23.6,2.74)
  at RailheadGameplaySmokeTest.Check (System.Boolean ok, System.String message) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailheadGameplaySmokeTest.cs:155 
  at RailheadGameplaySmokeTest.TickRoute (System.Double now) [0x00189] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailheadGameplaySmokeTest.cs:144 
  at RailheadGameplaySmokeTest.Tick () [0x00031] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailheadGameplaySmokeTest.cs:59 

Failure: EXPANDED RAILHEAD SMOKE TEST; 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
