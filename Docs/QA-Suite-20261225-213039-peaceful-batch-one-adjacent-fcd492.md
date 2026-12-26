# Adventure regression suite - 20261225-213039-peaceful-batch-one-adjacent-fcd492

FAILED / CANCELLED: 3 of 10 explicit live tests passed.

- PASS: Opening chapter smoke test (Castle6)
- PASS: MILLHAND PROGRESSION SMOKE TEST (Castle6)
- PASS: SYRUPWORKS REGION SMOKE TEST (Castle12)

Failure: YEAST PROOFING SMOKE TEST FAILED phase 3 segment 0: System.InvalidOperationException: Seven localized enemies dormant at safe arrival
  at YeastProofingSmokeTest.Check (System.Boolean ok, System.String message) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastProofingSmokeTest.cs:129 
  at YeastProofingSmokeTest.Tick () [0x00237] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastProofingSmokeTest.cs:40 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
