# Actual Draft 3 earned battlefield continuation

FAILED: System.InvalidOperationException: At most three natural retries per route; never hide a death loop.
  at Draft3EarnedAcreQA.Check (System.Boolean yes, System.String m) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\Draft3EarnedAcreQA.cs:112 
  at Draft3EarnedAcreQA+<RetryGenuineDeath>d__53.MoveNext () [0x001ef] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\Draft3EarnedAcreQA.cs:283 
  at Draft3EarnedAcreQA+<CombatMove>d__58.MoveNext () [0x00175] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\Draft3EarnedAcreQA.cs:306 
  at Draft3EarnedAcreQA+<BattlementsTrail>d__39.MoveNext () [0x003e4] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\Draft3EarnedAcreQA.cs:183 
  at Draft3EarnedAcreQA+<Trial>d__38.MoveNext () [0x004f7] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\Draft3EarnedAcreQA.cs:152 
  at Draft3EarnedAcreQA.Tick () [0x0019f] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\Draft3EarnedAcreQA.cs:80 ; scene=CastleGarrisonBattlements; hero=(-79.68, 2.74, 0.00)

Verified source SHA256: 5896BBBDB717CED191AEB078A6247E7749FD04D071B3FA888D28F177BAC80277
Copied disposable path: C:\Users\jonat\AppData\Local\Temp\BreakfastWar-Draft3EarnedAcreQA-150807739dee46c7a3193ca5f505ed99
Captures: Docs\Draft3EarnedAcre-20261226-235911

Title menu load; actual enemy-on route and natural retry only. No test teleports, AI changes, health/ability/item grants or personal save slots. A pass certifies this leg only. Actual ordered scene/line witnesses are in Editor.log.
