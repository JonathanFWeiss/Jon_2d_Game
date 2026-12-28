# Boss trophy live effect witness

FAILED: System.InvalidOperationException: First real projectile blocked damage and knockback; cast continues.
  at BossTrophyEffectQA.Check (System.Boolean ok, System.String label) [0x00039] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\BossTrophyEffectQA.cs:29 
  at BossTrophyEffectQA+<Run>d__20.MoveNext () [0x00749] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\BossTrophyEffectQA.cs:109 
  at BossTrophyEffectQA.Tick () [0x00108] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\BossTrophyEffectQA.cs:40  HP=1 energy=20 heart time=0.1074313 energy time=0

Quiet hub safe, standard starting health and no trophy effects.
No passive progress without actual inventory; fixture injury costs a heart.
Disposable effect fixture equips Guard Bell
Disposable effect fixture equips Decanter Cell
Disposable effect fixture equips Reclaimer Heart
No premature energy or heart restoration at 11.52 seconds.
Exactly one energy accrued, capped at full.
Actual damage resets prior unhit healing progress.
Paused gameplay cannot advance health or energy clock.
No heart before full 30 seconds damage-free.
Exactly one heart restored, not a full heal; energy stays capped.
Second uninterrupted interval heals one more heart; never over-cap.
Actual healing cast arms the earned one-hit Guard Bell.
