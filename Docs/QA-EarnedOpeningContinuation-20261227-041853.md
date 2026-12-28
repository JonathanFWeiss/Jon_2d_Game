# Actual earned opening continuation (depot-hoist)

FAILED: System.InvalidOperationException: Actual single arc from (-20.49, 4.74) to (-16.79, 2.74, 0.00); expected -16.7,6.74 hp=2
  at EarnedOpeningContinuationQA.Check (System.Boolean yes, System.String label) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:166 
  at EarnedOpeningContinuationQA+<Arc>d__53.MoveNext () [0x00500] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:188 
  at EarnedOpeningContinuationQA+<EarnedDepotHoist>d__80.MoveNext () [0x00806] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:841 
  at EarnedOpeningContinuationQA+<Trial>d__98.MoveNext () [0x00999] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:1456 
  at EarnedOpeningContinuationQA.Tick () [0x0019f] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:156 

Exact strict-story source SHA256: 89DCDA818ACBA5090705CD7736CA972F88A4411FE6AA12ADEAD16EA07A0F16F2
Copied disposable path: C:\Users\jonat\AppData\Local\Temp\BreakfastWar-EarnedRouteQA-3b785d6f313d463399b693e1351b981c
Captures: Docs\EarnedOpeningRouteQA-20261227-041806

Loaded copied actual menu-created movement-progression fixture. Only ordinary menu/movement/combat inputs, all live enemy AI and existing hazards enabled; no personal slots touched. Report does not certify a full human playthrough. See editor log for checkpoints.
