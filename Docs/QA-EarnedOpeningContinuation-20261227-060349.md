# Actual earned opening continuation (depot-hoist)

FAILED: System.InvalidOperationException: Actual walk timeout target=-20.4, actual=(-19.80, 2.74, 0.00), hp=3
  at EarnedOpeningContinuationQA+<Walk>d__52.MoveNext () [0x00059] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:171 
  at EarnedOpeningContinuationQA+<StrictDepotReturnToCrowShelf>d__77.MoveNext () [0x00220] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:743 
  at EarnedOpeningContinuationQA+<DepotReturnToCrowShelf>d__78.MoveNext () [0x0008b] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:759 
  at EarnedOpeningContinuationQA+<DepotShelfEncounter>d__79.MoveNext () [0x00a4f] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:797 
  at EarnedOpeningContinuationQA+<EarnedDepotHoist>d__83.MoveNext () [0x00ff5] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:955 
  at EarnedOpeningContinuationQA+<Trial>d__101.MoveNext () [0x00999] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:1558 
  at EarnedOpeningContinuationQA.Tick () [0x0019f] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:156 

Exact strict-story source SHA256: 89DCDA818ACBA5090705CD7736CA972F88A4411FE6AA12ADEAD16EA07A0F16F2
Copied disposable path: C:\Users\jonat\AppData\Local\Temp\BreakfastWar-EarnedRouteQA-76397a01a2ea4189aec2f3c4e5308dc4
Captures: Docs\EarnedOpeningRouteQA-20261227-060236

Loaded copied actual menu-created movement-progression fixture. Only ordinary menu/movement/combat inputs, all live enemy AI and existing hazards enabled; no personal slots touched. Report does not certify a full human playthrough. See editor log for checkpoints.
