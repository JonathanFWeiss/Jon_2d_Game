# Isolated five-room REST pilot behavior

FAILED: System.InvalidOperationException: CastleStart real walking entry did not activate; hero=(56.03, 5.74, 0.00) target=(54.20, 5.74)
  at RestPointPilotBehaviorQA+<Trials>d__28.MoveNext () [0x00707] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RestPointPilotBehaviorQA.cs:110 
  at RestPointPilotBehaviorQA.Tick () [0x000d3] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RestPointPilotBehaviorQA.cs:54 

Fixture-only player placement and injury; enemy activation/deactivation only in disposable Play Mode, no authored scenes altered. Actual collider entry, autosave, death, retry and save reload. Not an earned combat route.

CastleStart fixture entry starts (56.23, 5.74, 0.00) keyboard=True trigger=Center: (54.20, 5.36, 0.00), Extents: (1.57, 1.80, 0.00)
CastleStart input endpoint=(56.03, 5.74, 0.00) action=(0.00, 0.00) held=False
