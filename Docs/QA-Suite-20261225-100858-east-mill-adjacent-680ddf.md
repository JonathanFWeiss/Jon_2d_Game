# Adventure regression suite - 20261225-100858-east-mill-adjacent-680ddf

FAILED / CANCELLED: 7 of 12 explicit live tests passed.

- PASS: ARRIVAL VISUAL GarrisonEastMillRoof SMOKE TEST (GarrisonEastMillRoof)
- PASS: MILLHAND PROGRESSION SMOKE TEST (Castle6)
- PASS: GARRISON BATTLEMENT SMOKE TEST (CastleGarrisonBattlements)
- PASS: FLOODED BARRACKS DRY COMBAT SMOKE TEST (CastleMillAnnex)
- PASS: FLOODED BARRACKS SWIM LOFT SMOKE TEST (GarrisonFloodedBarracks)
- PASS: BELL FOUNDRY COMBAT SMOKE TEST (Castle6)
- PASS: PAUSE MENU SMOKE TEST (Castle6)

Failure: WORLD MAP SMOKE TEST FAILED: System.InvalidOperationException: Seven Garrison rooms and distinct legacy Intake region
  at SceneMapSmokeTest.Check (System.Boolean valid, System.String description) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SceneMapSmokeTest.cs:218 
  at SceneMapSmokeTest.Tick () [0x00a81] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SceneMapSmokeTest.cs:90 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
