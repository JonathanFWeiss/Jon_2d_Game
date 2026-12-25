# Adventure regression suite - 20261225-122107-opening-wall-reserve-a101ea

FAILED / CANCELLED: 0 of 1 explicit live tests passed.


Failure: OPENING WALL JUMP RESERVE WITNESS SMOKE TEST FAILED: System.InvalidOperationException: Actual wall-jump impulse reverses horizontal direction and rises: (-10.00, 0.00)
  at OpeningWallJumpReserveWitness.Check (System.Boolean yes, System.String label) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\OpeningWallJumpReserveWitness.cs:33 
  at OpeningWallJumpReserveWitness+<Trial>d__11.MoveNext () [0x00443] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\OpeningWallJumpReserveWitness.cs:51 
  at OpeningWallJumpReserveWitness.Tick () [0x00033] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\OpeningWallJumpReserveWitness.cs:28 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
