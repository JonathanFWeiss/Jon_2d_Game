# Adventure regression suite - 20261225-120305-first-stack-real-witness-6286dc

FAILED / CANCELLED: 0 of 1 explicit live tests passed.


Failure: FIRST STACK REAL SWORD WITNESS SMOKE TEST FAILED: System.InvalidOperationException: Actual victory and unique Bestiary entry; remaining health=0, elapsed=9.0s
  at FirstStackCombatWitness.Assert (System.Boolean yes, System.String label) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FirstStackCombatWitness.cs:38 
  at FirstStackCombatWitness+<Trial>d__12.MoveNext () [0x00992] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FirstStackCombatWitness.cs:83 
  at FirstStackCombatWitness.Tick () [0x00033] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FirstStackCombatWitness.cs:32 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
