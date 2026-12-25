# Fresh enemy-on opening combat walk

FAILED: System.InvalidOperationException: Actual jump from (-74.51, 2.74, 0.00) to (-70.32, 2.74, 0.00), target=-69.2,2.74; HP=2
  at FreshTitleCampaignSmokeTest.Check (System.Boolean cond, System.String message) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:115 
  at FreshTitleCampaignSmokeTest+<CombatLegJump>d__31.MoveNext () [0x001e4] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:184 
  at FreshTitleCampaignSmokeTest+<TraverseOpeningLeg>d__30.MoveNext () [0x003f9] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:137 
  at FreshTitleCampaignSmokeTest+<Trial>d__32.MoveNext () [0x00e87] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:236 
  at FreshTitleCampaignSmokeTest.Tick () [0x001ae] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\FreshTitleCampaignSmokeTest.cs:67 

Attempted one disposable slot only; personal slots untouched. A pass certifies actual game menu, movement, coin, Garrison, checkpoint, original contract and save/reload. Also certifies uninterrupted actual input return across initial spike, recruit sword combat, Bestiary and first recovery beacon; no enemy/terrain fixture changes. See editor log for each explicit assertion.
