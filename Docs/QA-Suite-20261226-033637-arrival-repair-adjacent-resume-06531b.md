# Adventure regression suite - 20261226-033637-arrival-repair-adjacent-resume-06531b

FAILED / CANCELLED: 15 of 39 explicit live tests passed.

- PASS: TETHER SPIRE UPPER SECTION SMOKE TEST (DropfieldTetherSpire)
- PASS: AIRMAIL WIND RETURN SMOKE TEST (DropfieldTetherSpire)
- PASS: AIRMAIL LOWER GANTRY SMOKE TEST (DropfieldAirmailYards)
- PASS: AIRMAIL HIGH CAGE SMOKE TEST (DropfieldAirmailYards)
- FAIL: ARCHIVE FOOTNOTES SMOKE TEST (Castle12)
ARCHIVE FOOTNOTES SMOKE TEST FAILED phase 19 segment 2: System.InvalidOperationException: Sequence contains more than one element
  at System.Linq.Enumerable.Single[TSource] (System.Collections.Generic.IEnumerable`1[T] source) [0x00070] in <101642b95873440bbf9fec45cfcaa487>:0 
  at ArchiveFootnotesSmokeTest.Tick () [0x0081b] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ArchiveFootnotesSmokeTest.cs:41 
- FAIL: INDEX VAULT COMBAT SHELVES SMOKE TEST (ArchiveFootnotes)
INDEX VAULT COMBAT SHELVES SMOKE TEST FAILED: System.InvalidOperationException: Distant moth remains dormant
  at ArchiveIndexVaultSmokeTest.Check (System.Boolean yes, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ArchiveIndexVaultSmokeTest.cs:104 
  at ArchiveIndexVaultSmokeTest+<CombatShelves>d__17.MoveNext () [0x00319] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ArchiveIndexVaultSmokeTest.cs:36 
  at ArchiveIndexVaultSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ArchiveIndexVaultSmokeTest.cs:29  hero=(-79.20, 2.74, 0.00)
- PASS: INDEX VAULT HIGH LOW SMOKE TEST (ArchiveIndexVault)
- PASS: SEALED BINDERY COMBAT SMOKE TEST (ArchiveErasedAnnex)
- PASS: SEALED BINDERY ROUTES SMOKE TEST (ArchiveSealedBindery)
- PASS: PALIMPSEST REGISTERS RETURN SMOKE TEST (ArchiveSealedBindery)
- PASS: PALIMPSEST GALLERIES SMOKE TEST (ArchivePalimpsestStacks)
- PASS: PALIMPSEST WITNESS LIFT SMOKE TEST (ArchivePalimpsestStacks)
- PASS: PALIMPSEST CARRIAGE SMOKE TEST (ArchivePalimpsestStacks)
- PASS: STAMPING GALLERY MAIN SMOKE TEST (HarvestInspectionOffice)
- PASS: STAMPING GALLERY LOWER SMOKE TEST (HarvestStampingGallery)
- PASS: REJECT FOUNDRY COMBAT SMOKE TEST (HarvestPersonnelOffice)
- PASS: REJECT FOUNDRY HIGH ROUTES SMOKE TEST (HarvestRejectFoundry)

Failure: Play Mode exited without the expected result: SORTING GALLERY MAIN SMOKE TEST

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
