# Robin melee, healing, ledge, damage and death witnesses

FAILED: System.InvalidOperationException: Actual sole Garrison checkpoint has a real stored anchor.
  at RobinCombatAnimationQA.Check (System.Boolean yes, System.String msg) [0x00039] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RobinCombatAnimationQA.cs:32 
  at RobinCombatAnimationQA+<Run>d__30.MoveNext () [0x00d37] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RobinCombatAnimationQA.cs:136 
  at RobinCombatAnimationQA.Tick () [0x000e1] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\RobinCombatAnimationQA.cs:41  hero=(-55.55, 5.92, 0.00)

All 34 native clips loaded on original solid floor.
SwordFollow rendered 3 actual poses: attack4, attack5, attack6
Actual sword strikes original warrior during the new release/recovery poses.
PogoCut rendered 3 actual poses: PogoCut_00, PogoCut_01, PogoCut_03
Actual downward sword pose while airborne.
Slow editor sampling for 0.20-second recoil; actual contact and original action timer unchanged.
HurtRecoil rendered 3 actual poses: TakingDamage1, TakingDamage2, TakingDamage3
Actual original projectile causes one heart and displays recoil in the real hurt window.
HealFocus rendered 5 actual poses: spell1, spell2, spell3, spell4, spell5
Actual healing spends the original five energy exactly once.
LedgeHold rendered 3 actual poses: LedgeHold_00, LedgeHold_01, LedgeHold_02
Actual physical ledge hand anchor stays planted throughout lower-body motion.
