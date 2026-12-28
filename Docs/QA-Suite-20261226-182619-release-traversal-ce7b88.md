# Adventure regression suite - 20261226-182619-release-traversal-ce7b88

FAILED / CANCELLED: 0 of 9 explicit live tests passed.


Failure: OPENING WALL JUMP RESERVE WITNESS SMOKE TEST FAILED: System.InvalidOperationException: Actual wall-jump impulse reverses horizontal direction and rises: (2.19, 3.29)
  at OpeningWallJumpReserveWitness.Check (System.Boolean yes, System.String label) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\OpeningWallJumpReserveWitness.cs:34 
  at OpeningWallJumpReserveWitness+<Trial>d__11.MoveNext () [0x004e7] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\OpeningWallJumpReserveWitness.cs:52 
  at OpeningWallJumpReserveWitness.Tick () [0x00033] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\OpeningWallJumpReserveWitness.cs:29 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
