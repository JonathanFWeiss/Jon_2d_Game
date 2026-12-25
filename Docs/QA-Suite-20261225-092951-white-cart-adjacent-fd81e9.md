# Adventure regression suite - 20261225-092951-white-cart-adjacent-fd81e9

FAILED / CANCELLED: 4 of 17 explicit live tests passed.

- PASS: ARRIVAL VISUAL GarrisonWhiteCartRoad SMOKE TEST (GarrisonWhiteCartRoad)
- PASS: QUIET ACRE LOW STORY RETURN SMOKE TEST (CastleGarrisonBattlements)
- PASS: QUIET ACRE HIGH LOOKOUT SMOKE TEST (GarrisonQuietAcre)
- PASS: QUIET ACRE LOCAL COMBAT SMOKE TEST (GarrisonQuietAcre)

Failure: OPENING EMPLOYER SMOKE TEST FAILED: System.InvalidOperationException: Exact source scene loaded with 20 spoken and three prop/stage lines
  at KingContractSmokeTest.Check (System.Boolean v, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\KingContractSmokeTest.cs:105 
  at KingContractSmokeTest+<Trial>d__14.MoveNext () [0x000a9] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\KingContractSmokeTest.cs:60 
  at KingContractSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\KingContractSmokeTest.cs:53  hero=(-79.23, 2.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
