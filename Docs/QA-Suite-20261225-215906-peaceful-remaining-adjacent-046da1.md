# Adventure regression suite - 20261225-215906-peaceful-remaining-adjacent-046da1

FAILED / CANCELLED: 4 of 14 explicit live tests passed.

- PASS: LIFT WORKS SMOKE TEST (DropfieldWatchPost)
- PASS: STAMPING GALLERY MAIN SMOKE TEST (HarvestInspectionOffice)
- PASS: RAIL SWITCHYARD FORK RETURN SMOKE TEST (HarvestServiceOutlet)
- PASS: ARCHIVE STACKER SMOKE TEST (ArchiveQuillCourt)

Failure: SEALED BINDERY COMBAT SMOKE TEST FAILED: System.InvalidOperationException: Pause Bestiary displays original guardian and exactly one defeat
  at ArchiveBinderySmokeTest.Check (System.Boolean yes, System.String label) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ArchiveBinderySmokeTest.cs:90 
  at ArchiveBinderySmokeTest+<Fight>d__18.MoveNext () [0x01408] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ArchiveBinderySmokeTest.cs:59 
  at ArchiveBinderySmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ArchiveBinderySmokeTest.cs:26  hero=(-32.94, 2.74, 0.00) boss=

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
