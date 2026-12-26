# Adventure regression suite - 20261226-043655-arrival-repair-adjacent-resume-c93559

FAILED / CANCELLED: 4 of 6 explicit live tests passed.

- PASS: INDEX VAULT COMBAT SHELVES SMOKE TEST (ArchiveFootnotes)
- FAIL: SPORE HOLLOWS MAIN SMOKE TEST (YeastProofingGalleries)
SPORE HOLLOWS MAIN SMOKE TEST FAILED: System.InvalidOperationException: Actual timed jump dodges directional lunge without damage
  at YeastSporeHollowsSmokeTest.Check (System.Boolean yes, System.String msg) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastSporeHollowsSmokeTest.cs:62 
  at YeastSporeHollowsSmokeTest+<Main>d__17.MoveNext () [0x00587] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastSporeHollowsSmokeTest.cs:31 
  at YeastSporeHollowsSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastSporeHollowsSmokeTest.cs:22  hero=(-72.20, 6.40, 0.00)
- FAIL: NURSERY ROOT CHAIN SMOKE TEST (YeastProofingGalleries)
NURSERY ROOT CHAIN SMOKE TEST FAILED: System.InvalidOperationException: Did not reach physical downward strike range: Second marked pressure bud delta=(0.10, -11.56, 0.00)
  at YeastNurserySmokeTest+<Pogo>d__19.MoveNext () [0x0008a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastNurserySmokeTest.cs:52 
  at YeastNurserySmokeTest+<Chain>d__17.MoveNext () [0x0077d] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastNurserySmokeTest.cs:34 
  at YeastNurserySmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\YeastNurserySmokeTest.cs:23  hero=(-37.40, -1.26, 0.00)
- PASS: PROOFING CAROUSEL LOCAL COMBAT SMOKE TEST (YeastProofingCarousel)
- PASS: INDEX VAULT HIGH LOW SMOKE TEST (ArchiveIndexVault)
- PASS: NURSERY ALTERNATIVE ROUTES SMOKE TEST (YeastCultureNursery)

Failure: SPORE HOLLOWS MAIN SMOKE TEST; NURSERY ROOT CHAIN SMOKE TEST; 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
