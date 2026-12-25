# Adventure regression suite - 20261225-005942-equalization-low-19917c

FAILED / CANCELLED: 1 of 2 explicit live tests passed.

- PASS: EQUALIZATION LOW EAST RECOVERY SMOKE TEST (SyrupworksEqualizationHall)

Failure: EQUALIZATION LOW WEST RECOVERY SMOKE TEST FAILED: System.InvalidOperationException: Actual swim failed toward (-40.80, 3.40) from (-43.20, 3.54)
  at SyrupEqualizationSmokeTest+<Swim>d__29.MoveNext () [0x00060] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:201 
  at SyrupEqualizationSmokeTest+<LowDeckRecovery>d__25.MoveNext () [0x004fe] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:75 
  at SyrupEqualizationSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\SyrupEqualizationSmokeTest.cs:34  hero=(-43.20, 3.54, 0.00)

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. The individual tests use actual input with documented fixtures, not a continuous enemy-on run.
