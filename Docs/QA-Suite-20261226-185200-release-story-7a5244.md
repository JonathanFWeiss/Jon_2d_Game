# Adventure regression suite - 20261226-185200-release-story-7a5244

FAILED / CANCELLED: 9 of 12 explicit live tests passed.

- PASS: OPENING EMPLOYER SMOKE TEST (Castle6)
- FAIL: PIP CONVERSATION SMOKE TEST (Castle6)
PIP CONVERSATION SMOKE TEST FAILED at step 12: System.InvalidOperationException: Garrison return still works
  at PipConversationSmokeTest.Check (System.Boolean valid, System.String description) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\PipConversationSmokeTest.cs:110 
  at PipConversationSmokeTest.Tick () [0x00443] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\PipConversationSmokeTest.cs:66 
- FAIL: AGNES DRAWBRIDGE SMOKE TEST (CastleStart)
AGNES DRAWBRIDGE SMOKE TEST FAILED at step 10: System.InvalidOperationException: First revisit uses normal door travel
  at AgnesConversationSmokeTest.Check (System.Boolean condition, System.String message) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\AgnesConversationSmokeTest.cs:123 
  at AgnesConversationSmokeTest.Tick () [0x003b6] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\AgnesConversationSmokeTest.cs:61 
- PASS: MILLHAND PROGRESSION SMOKE TEST (Castle6)
- PASS: MILLER WRAPPER SMOKE TEST (Castle3)
- PASS: CLEAN PLATE COLLECTOR SMOKE TEST (GarrisonQuietAcre)
- PASS: CLEAN PLATE SECOND WAGE SMOKE TEST (Castle6)
- PASS: EAST MILL WATCH COURTESY SMOKE TEST (GarrisonEastMillRoof)
- PASS: EAST MILL WATCH COPY SMOKE TEST (GarrisonEastMillRoof)
- FAIL: EXPORT YARD SMOKE TEST (ExportHighChain)
EXPORT YARD SMOKE TEST FAILED ending 0: System.InvalidOperationException: Actual walking reached -46
  at ExportYardSmokeTest.Check (System.Boolean ok, System.String text) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ExportYardSmokeTest.cs:84 
  at ExportYardSmokeTest+<Walk>d__23.MoveNext () [0x00103] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ExportYardSmokeTest.cs:81 
  at ExportYardSmokeTest+<Routine>d__21.MoveNext () [0x01370] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ExportYardSmokeTest.cs:60 
  at ExportYardSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ExportYardSmokeTest.cs:30  hero=(-44.12, 2.74, 0.00)
- PASS: EXPORT YARD SMOKE TEST (ExportHighChain)
- PASS: EXPORT YARD SMOKE TEST (ExportHighChain)

Failure: PIP CONVERSATION SMOKE TEST; AGNES DRAWBRIDGE SMOKE TEST; EXPORT YARD SMOKE TEST; 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
