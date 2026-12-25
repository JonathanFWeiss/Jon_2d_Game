# Adventure regression suite - 20261225-095506-east-mill-31cf5a

FAILED / CANCELLED: 0 of 9 explicit live tests passed.


Failure: EAST MILL BRINDLE DUEL SMOKE TEST FAILED: System.InvalidOperationException: Actual sword strike moved chalk before lock.
  at EastMillRoofSmokeTest.Check (System.Boolean v, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EastMillRoofSmokeTest.cs:222 
  at EastMillRoofSmokeTest+<DuelTrail>d__36.MoveNext () [0x003f8] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EastMillRoofSmokeTest.cs:153 
  at EastMillRoofSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EastMillRoofSmokeTest.cs:30  hero=(-45.42, 2.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
