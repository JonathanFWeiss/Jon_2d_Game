# Adventure regression suite - 20261226-184253-release-pruned-routes-033d67

FAILED / CANCELLED: 7 of 8 explicit live tests passed.

- PASS: QUIET ACRE WEST TRENCH REST SMOKE TEST (GarrisonQuietAcre)
- PASS: QUIET ACRE SECOND TRENCH REST SMOKE TEST (GarrisonQuietAcre)
- PASS: WHITE CART WEST TRENCH REST SMOKE TEST (GarrisonWhiteCartRoad)
- PASS: WHITE CART EAST TRENCH REST SMOKE TEST (GarrisonWhiteCartRoad)
- PASS: EAST MILL WEST TROUGH REST SMOKE TEST (GarrisonEastMillRoof)
- PASS: EAST MILL EAST TROUGH REST SMOKE TEST (GarrisonEastMillRoof)
- PASS: EXPORT EXIT BEACONS SMOKE TEST (ExportCatchWorks)
- FAIL: EXPANDED RAILHEAD SMOKE TEST (SyrupworksRailhead)
EXPANDED RAILHEAD SMOKE TEST FAILED at step 16, route index 21: System.InvalidOperationException: Far entry does not awaken distant patrol
  at RailheadGameplaySmokeTest.Check (System.Boolean ok, System.String message) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailheadGameplaySmokeTest.cs:153 
  at RailheadGameplaySmokeTest.Tick () [0x007c1] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RailheadGameplaySmokeTest.cs:114 

Failure: EXPANDED RAILHEAD SMOKE TEST; 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
