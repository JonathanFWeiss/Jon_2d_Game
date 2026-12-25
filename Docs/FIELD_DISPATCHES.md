# Optional field dispatches

The main mystery still advances through the existing third-draft-derived dialogue and earned world events. These independent, optional requests give revisits character voices and a reason to complete large side rooms. They are posted on physical boards rather than interfering with NPC conversation input. No story gate, item purchase or ending requires a dispatch.

| Poster and location | Request | Genuine saved objectives | Reward |
| --- | --- | --- | ---: |
| Quartermaster Glaze, Garrison | The missing paybox | Broken Aqueduct reserve + released Garrison outlet | 30 coins |
| Courier Marn, Neutral Station | Proof of passage | Three visited/registered freight refuges (Garrison, Neutral Station, Service Tunnel) + Pump Override | 40 coins |
| Professor Quill, Reading Court | The misfiled index | Three actual Index Vault markers corrected with the Margin Lens | 45 coins |
| Len, Personnel Office | Names in the rejects | Defeat Reclaimer for the passage + west payroll and floor reserves | 55 coins |

E/controller north accepts a nearby dispatch, which becomes visible in the final Field Journal page. Tab/LB cycles evidence and accepted dispatches. Existing already-earned objectives count without requiring replay, but acceptance and delivery always need distinct inputs. Incomplete requests clearly show checked/unchecked objectives, and ready deliveries require a return to the actual board. A delivered request is retained with its character's acknowledgement and cannot be paid again. Accepted flags and unique payout IDs use the existing per-slot serialized discovery and coin-reward records, with no new save schema. The physical interactions autosave only when an active slot exists.

Each board has an explored-only local chart landmark colored bronze while outstanding and green at delivery. The two crowded refuges receive small quiet board alcoves, while Garrison and Personnel Office use clear existing floor space. Original transparent `FieldDispatchBoard.png` SHA-256 `7945B445CF4F5A827B7A199596C9B71AD756E6476E714999FAEE23E5B76869F4` (1312 x 1199). Narrative manuscript remains unchanged.

## QA

`Tools > Adventure QA > Author Field Dispatch Boards`, then `Validate Field Dispatch Boards` and `Refresh and Validate World` rebuilds real chart markers and asserts safe separated interactions. `Smoke Test Field Dispatches` starts Castle6 directly without active save: genuine keyboard/controller interactions on all four boards, early/distant/paused denial, retrospective separate acceptance and reporting, exact payouts, actual neutral freight registration, underlying separately verified objective flags in fixture, journal visibility/navigation and JSON/visit persistence. The existing isolated disk-save test also explicitly covers accepted-incomplete and claimed rewards, duplicate denial and slot isolation. No user save slots are used.

Verified December 24: all four physical boards passed the separate layout validation. The live dispatch smoke test passed 43 checks: actual E/controller-north acceptance and separate reporting, distant/early/paused and duplicate denial, actual T registration at Neutral Station, objective tracking, all four receipts totaling 170 coins, journal keyboard/controller navigation and JSON reload/reset. Objective flags from the separately tested underlying encounters and traversal are seeded only in the isolated fixture; this is not a continuous quest playthrough. The isolated disk test passed incomplete and completed quest persistence, independent slots and legacy migration. All eight freight register layouts and the full 21-journey freight regression passed after extending the safe rooms. World map, evidence pagination, 54 reachable rooms/134 links/eight unique health IDs and 28 adventure baselines passed. The atlas contains 598 screen-scale footprint cells, 876 terrain runs and 291 landmarks (including the four boards). No personal save slot was touched.

QA Windows build: `Builds\BreakfastWar-Opening-20261224-120415\BreakfastWar.exe` (358.2 MiB).
