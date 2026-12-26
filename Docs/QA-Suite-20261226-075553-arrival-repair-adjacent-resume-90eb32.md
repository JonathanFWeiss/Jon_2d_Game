# Adventure regression suite - 20261226-075553-arrival-repair-adjacent-resume-90eb32

FAILED / CANCELLED: 8 of 9 explicit live tests passed.

- PASS: Signal Tower smoke test (Castle4)
- FAIL: EXPANDED SIGNAL TOWER SMOKE TEST (Castle4)
EXPANDED SIGNAL TOWER SMOKE TEST FAILED at step 14, route index 30: System.InvalidOperationException: Actual movement descends the east shaft to its safe base
  at ExpandedSignalTowerSmokeTest.Check (System.Boolean ok, System.String message) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ExpandedSignalTowerSmokeTest.cs:123 
  at ExpandedSignalTowerSmokeTest.Tick () [0x00740] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ExpandedSignalTowerSmokeTest.cs:93 
- PASS: ASHEN PARAPETS LOCAL COMBAT SMOKE TEST (CastleAshenParapets)
- PASS: PAUSE MENU SMOKE TEST (Castle6)
- PASS: WORLD MAP SMOKE TEST (Castle6)
- PASS: ROOM FOOTPRINT SMOKE TEST (HarvestReceivingHall)
- PASS: BESTIARY SMOKE TEST (DropfieldWindspan)
- PASS: FIELD DISPATCH SMOKE TEST (Castle6)
- PASS: ALL FREIGHT ARRIVALS SMOKE TEST (Castle12)

Failure: EXPANDED SIGNAL TOWER SMOKE TEST; 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
