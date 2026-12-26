# Approved five-room restorative REST pilot

Approval: December 26 9:54 ET, five specified rooms; no checkpoints removed. Pre-pilot Gallery baseline 095628: physical lift and lower quiet vent passed; thrower interrupted next jump.
Backup: Backups\RestPointPilot-20261226-100214

| Scene | Retained REST | Converted RECOVERY | Anchor preserved |
| --- | --- | --- | --- |
| CastleStart | Eastern crossing recovery (54.20, 5.74) | Central crossing rest (3.15, 10.37) | yes; original GlobalObjectId, collider, root transform and respawn anchor | 
| Castle4 | Tower recovery checkpoint (-74.00, 2.35) | Signal shaft recovery checkpoint (-21.30, 16.35) | yes; original GlobalObjectId, collider, root transform and respawn anchor | 
| Castle9 | Depot recovery checkpoint (-74.00, 2.35) | Upper sorting rest beacon (18.60, 18.35) | yes; original GlobalObjectId, collider, root transform and respawn anchor | 
| SyrupworksRailhead | Railhead rest beacon (-74.00, 2.35) | Railhead far rest beacon (7.50, 2.35) | yes; original GlobalObjectId, collider, root transform and respawn anchor | 
| SyrupworksPressureLock | Pressure lock rest beacon (-74.00, 2.35) | High pressure recovery beacon (-25.50, 20.35) | yes; original GlobalObjectId, collider, root transform and respawn anchor | 

All five authored scenes saved and independently reopened; exactly one full-heal rest per room; unchanged original physical checkpoint identities and anchors; only five restoration flags and their original role previews converted. Gameplay and save-reload regressions still pending. No user save was accessed.

Atlas rebaked and verified 70 rooms; 265 REST (five fewer), 24 RECOVERY (five more); after normalizing exactly those five roles, all baked geometry, caches, doors and other landmarks byte-equivalent as serialized data.
