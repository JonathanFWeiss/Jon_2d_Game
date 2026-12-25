# Adventure regression suite - 20261225-095810-east-mill-3f42fa

FAILED / CANCELLED: 3 of 9 explicit live tests passed.

- PASS: EAST MILL BRINDLE DUEL SMOKE TEST (GarrisonEastMillRoof)
- PASS: EAST MILL WATCH COURTESY SMOKE TEST (GarrisonEastMillRoof)
- PASS: EAST MILL WATCH COPY SMOKE TEST (GarrisonEastMillRoof)

Failure: EAST MILL LOWER FLOUR ROAD SMOKE TEST FAILED: System.InvalidOperationException: Actual route landing (-61.32, 1.74, 0.00) expected -61.3,2.74
  at EastMillRoofSmokeTest.Check (System.Boolean v, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EastMillRoofSmokeTest.cs:222 
  at EastMillRoofSmokeTest+<RouteMove>d__32.MoveNext () [0x00204] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EastMillRoofSmokeTest.cs:122 
  at EastMillRoofSmokeTest+<LowerRoute>d__30.MoveNext () [0x00257] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EastMillRoofSmokeTest.cs:91 
  at EastMillRoofSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EastMillRoofSmokeTest.cs:30  hero=(-61.32, 1.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
