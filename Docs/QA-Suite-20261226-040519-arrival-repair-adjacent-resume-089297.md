# Adventure regression suite - 20261226-040519-arrival-repair-adjacent-resume-089297

FAILED / CANCELLED: 20 of 24 explicit live tests passed.

- PASS: ARCHIVE FOOTNOTES SMOKE TEST (Castle12)
- FAIL: INDEX VAULT COMBAT SHELVES SMOKE TEST (ArchiveFootnotes)
INDEX VAULT COMBAT SHELVES SMOKE TEST FAILED: System.InvalidOperationException: Enemy-on index arrival stays unharmed and grounded
  at ArchiveIndexVaultSmokeTest.Check (System.Boolean yes, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ArchiveIndexVaultSmokeTest.cs:107 
  at ArchiveIndexVaultSmokeTest+<CombatShelves>d__17.MoveNext () [0x003ac] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ArchiveIndexVaultSmokeTest.cs:39 
  at ArchiveIndexVaultSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ArchiveIndexVaultSmokeTest.cs:29  hero=(-79.20, 2.74, 0.00)
- PASS: SORTING GALLERY MAIN SMOKE TEST (HarvestServiceOutlet)
- PASS: BELL CLIMB SMOKE TEST (HarvestSortingGallery)
- PASS: RAIL SWITCHYARD FORK RETURN SMOKE TEST (HarvestServiceOutlet)
- PASS: RAIL SWITCHYARD CATCH ROUTE SMOKE TEST (HarvestRailSwitchyard)
- PASS: RAIL SWITCHYARD HIGH GALLERY SMOKE TEST (HarvestRailSwitchyard)
- PASS: RAIL SWITCHYARD LOCAL COMBAT SMOKE TEST (HarvestRailSwitchyard)
- FAIL: SPORE HOLLOWS MAIN SMOKE TEST (YeastProofingGalleries)
SPORE HOLLOWS MAIN SMOKE TEST FAILED: System.InvalidOperationException: Distant mite remains dormant
  at YeastSporeHollowsSmokeTest.Check (System.Boolean yes, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastSporeHollowsSmokeTest.cs:60 
  at YeastSporeHollowsSmokeTest+<Main>d__17.MoveNext () [0x00226] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastSporeHollowsSmokeTest.cs:27 
  at YeastSporeHollowsSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastSporeHollowsSmokeTest.cs:22  hero=(-79.20, 2.74, 0.00)
- PASS: SPORE HOLLOWS HIGH LOW SMOKE TEST (YeastSporeHollows)
- FAIL: NURSERY ROOT CHAIN SMOKE TEST (YeastProofingGalleries)
NURSERY ROOT CHAIN SMOKE TEST FAILED: System.InvalidOperationException: Actual directional spring bounce without damage or energy: First marked pressure bud hits=1 charged=False vy=2.491203 energy=0
  at YeastNurserySmokeTest.Check (System.Boolean ok, System.String title) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastNurserySmokeTest.cs:68 
  at YeastNurserySmokeTest+<Pogo>d__19.MoveNext () [0x00308] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastNurserySmokeTest.cs:59 
  at YeastNurserySmokeTest+<Chain>d__17.MoveNext () [0x006ff] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastNurserySmokeTest.cs:34 
  at YeastNurserySmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastNurserySmokeTest.cs:23  hero=(-42.32, 13.40, 0.00)
- PASS: NURSERY ALTERNATIVE ROUTES SMOKE TEST (YeastCultureNursery)
- PASS: PROOFING CAROUSEL TRANSFER RETURN SMOKE TEST (YeastCultureNursery)
- PASS: PROOFING CAROUSEL CATCH ROUTE SMOKE TEST (YeastProofingCarousel)
- PASS: PROOFING CAROUSEL HIGH LOOKOUT SMOKE TEST (YeastProofingCarousel)
- FAIL: PROOFING CAROUSEL LOCAL COMBAT SMOKE TEST (YeastProofingCarousel)
PROOFING CAROUSEL LOCAL COMBAT SMOKE TEST FAILED: System.InvalidOperationException: Actual clapper warns timed out
  at ProofingCarouselSmokeTest+<Until>d__29.MoveNext () [0x00038] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ProofingCarouselSmokeTest.cs:125 
  at ProofingCarouselSmokeTest+<LocalCombat>d__22.MoveNext () [0x00205] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ProofingCarouselSmokeTest.cs:109 
  at ProofingCarouselSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\ProofingCarouselSmokeTest.cs:34  hero=(26.30, 2.74, 0.00)
- PASS: JELLYWORKS RECOVERY SMOKE TEST (Castle5)
- PASS: Sky Archive smoke test (Castle5)
- PASS: PAUSE MENU SMOKE TEST (Castle6)
- PASS: WORLD MAP SMOKE TEST (Castle6)
- PASS: ROOM FOOTPRINT SMOKE TEST (HarvestReceivingHall)
- PASS: BESTIARY SMOKE TEST (DropfieldWindspan)
- PASS: FIELD DISPATCH SMOKE TEST (Castle6)
- PASS: ALL FREIGHT ARRIVALS SMOKE TEST (Castle12)

Failure: INDEX VAULT COMBAT SHELVES SMOKE TEST; SPORE HOLLOWS MAIN SMOKE TEST; NURSERY ROOT CHAIN SMOKE TEST; PROOFING CAROUSEL LOCAL COMBAT SMOKE TEST; 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
