# Adventure regression suite - 20261224-220606-opening-narrative-541599

FAILED / CANCELLED: 4 of 5 explicit live tests passed.

- PASS: OPENING EMPLOYER SMOKE TEST (Castle6)
- PASS: PIP CONVERSATION SMOKE TEST (Castle6)
- PASS: AGNES DRAWBRIDGE SMOKE TEST (CastleStart)
- PASS: MILLHAND PROGRESSION SMOKE TEST (Castle6)

Failure: MILLER WRAPPER SMOKE TEST FAILED: System.InvalidOperationException: Walk away preserves exact unread line
  at MillerWrapperSmokeTest.Check (System.Boolean v, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\MillerWrapperSmokeTest.cs:92 
  at MillerWrapperSmokeTest+<Trial>d__15.MoveNext () [0x0065d] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\MillerWrapperSmokeTest.cs:61 
  at MillerWrapperSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\MillerWrapperSmokeTest.cs:31  hero=(-29.37, 2.74, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
