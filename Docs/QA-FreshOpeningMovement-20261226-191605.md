# Fresh enemy-on opening movement progression

FAILED: System.InvalidOperationException: Actual single arc from (20.91, 12.53) to (27.38, 11.74, 0.00); expected 25.5,11.74 hp=2
  at EarnedOpeningContinuationQA.Check (System.Boolean yes, System.String label) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:112 
  at EarnedOpeningContinuationQA+<Arc>d__49.MoveNext () [0x00330] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:125 
  at EarnedOpeningContinuationQA+<FreshPrunedCrossing>d__91.MoveNext () [0x00989] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\EarnedOpeningContinuationQA.cs:1291 
  at FreshTitleCampaignSmokeTest+<TraverseMovementLeg>d__34.MoveNext () [0x00392] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:209 
  at FreshTitleCampaignSmokeTest+<Trial>d__35.MoveNext () [0x00f01] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:277 
  at FreshTitleCampaignSmokeTest.Tick () [0x001cb] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:71 

Attempted one disposable slot only; personal slots untouched. A pass certifies actual game menu, movement, coin, Garrison, checkpoint, original contract and save/reload. Also certifies uninterrupted actual input return across initial spike, recruit sword combat, Bestiary and former recovery shelf with no extra checkpoint; no enemy/terrain fixture changes. Includes actual physical acquisition of Wall Jump only, ordinary jumps onto the former Double Jump shelf, explicit absence of Double Jump in CastleStart, and continuous enemy-on three-carrier crossing to the sole eastern REST, and actual menu save/reload preserving that restricted ability set. See editor log for each explicit assertion.
