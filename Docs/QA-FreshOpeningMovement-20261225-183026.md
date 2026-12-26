# Fresh enemy-on opening movement progression

FAILED: System.InvalidOperationException: Actual jump from (-74.51, 2.74, 0.00) to (-70.60, 4.86, 0.00), target=-69.2,2.74; HP=0
  at FreshTitleCampaignSmokeTest.Check (System.Boolean cond, System.String message) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:119 
  at FreshTitleCampaignSmokeTest+<CombatLegJump>d__33.MoveNext () [0x00220] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:190 
  at FreshTitleCampaignSmokeTest+<TraverseOpeningLeg>d__32.MoveNext () [0x0042d] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:141 
  at FreshTitleCampaignSmokeTest+<Trial>d__35.MoveNext () [0x00e8e] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:273 
  at FreshTitleCampaignSmokeTest.Tick () [0x001cb] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:71 

Attempted one disposable slot only; personal slots untouched. A pass certifies actual game menu, movement, coin, Garrison, checkpoint, original contract and save/reload. Also certifies uninterrupted actual input return across initial spike, recruit sword combat, Bestiary and first recovery beacon; no enemy/terrain fixture changes. Includes actual physical acquisition of both original movement upgrades, real second airborne jump and actual menu save/reload. See editor log for each explicit assertion.
