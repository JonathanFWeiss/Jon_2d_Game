# Warrior real movement with original frames

FAILED: System.InvalidOperationException: Stationary enemy no longer walks in place
  at WarriorAnimationQA.Check (System.Boolean val, System.String label) [0x00029] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\WarriorAnimationQA.cs:29 
  at WarriorAnimationQA+<Run>d__17.MoveNext () [0x004ca] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\WarriorAnimationQA.cs:88 
  at WarriorAnimationQA.Tick () [0x000ef] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\WarriorAnimationQA.cs:39 

Original Pancake Warrior prefab resolves
Original Warrior pursuit advances and live skin deforms
Actual original locomotion shows at least three hand-authored frames
Original Animator retained, articulated render stays active through frame swaps
Independent cape or equipment geometry changes between movement poses
Actual stationary fixture settles onto planted original frame
