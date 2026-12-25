# Compact checkpoint notification

Observed during the actual Windward Airmail Yards regional test: the old full-width top-center Rest checkpoint notification obscured the arrival title and subtitle. This affected visual readability when crossing a rest beacon near a room entrance.

Changed only the notification styling in Checkpoint.cs: compact lower-right notification, maximum width 44% of the UI root, 18-point text, warm brass left stripe for REST or cool blue stripe for RECOVERY. The existing role labels, checkpoint trigger, health recovery, TravelEquipment.OnRest, respawn anchors, message duration and save behavior stay unchanged. Backup Backups/CheckpointToast-20261224-234018.

Actual isolated Play Mode verification in Quiet Acre: no previous message remained, genuine movement activated the existing rest beacon, real UI Toolkit layout placed the visible toast completely inside the lower-right region and away from both the center room title and top-left HUD, and actual timed dismissal removed the element. Visually observed in gameplay: the center title, Pip, rest beacon and lower-center doorway prompt remain readable. [Checkpoint toast regression](QA-Suite-20261224-234247-checkpoint-toast-f518ef.md). No existing save slot active.
