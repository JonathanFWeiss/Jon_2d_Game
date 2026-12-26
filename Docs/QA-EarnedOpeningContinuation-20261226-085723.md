# Actual earned opening continuation (depot-hoist)

FAILED: System.InvalidOperationException: Actual single arc from (8.59, 18.74) to (14.73, 20.02, 0.00); expected 14.5,18.74 hp=0
  at EarnedOpeningContinuationQA.Check (System.Boolean yes, System.String label) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:100 
  at EarnedOpeningContinuationQA+<Arc>d__43.MoveNext () [0x00330] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:113 
  at EarnedOpeningContinuationQA+<EarnedDepotHoist>d__67.MoveNext () [0x00f3b] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:702 
  at EarnedOpeningContinuationQA+<Trial>d__75.MoveNext () [0x00525] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:968 
  at EarnedOpeningContinuationQA.Tick () [0x0019f] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:92 

Loaded copied actual menu-created movement-progression fixture. Only ordinary menu/movement/combat inputs, all live enemy AI and existing hazards enabled; no personal slots touched. Report does not certify a full human playthrough. See editor log for checkpoints.
