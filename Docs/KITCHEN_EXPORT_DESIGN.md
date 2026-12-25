# Kitchen and Export Gate — third-draft implementation

The kitchen is a deliberately small safe narrative room, an emotional and visual contrast to the large Sorting Gallery; it is not intended to satisfy the dense combat-room benchmark. The original source narrative draft is not altered. The current adaptation places the cart/voice exchange in the kitchen vestibule after the sorting routes. A true moving cart and visual Lens inscription are still to be dressed; the current cart mechanism stands in for this prop. The two choice states are real runtime progression, not descriptive text.

## Implemented

- Original Mother's sprite and warm domestic pixel-art interior (Assets/Art/MotherKitchenCharacter.png and MotherKitchenInterior.png). Mother is a conversation actor, never an EnemyBase, with Brindle present as a witness.
- A new reciprocal route from Kitchen Vestibule to Mother's Kitchen. The domestic economy dialogue requires Margin Lens, with two exclusive responses ('Mum?' or 'Oil the wheel.'). Completing either grants KitchenPassage. Mother's reaction is conditionally different, and both then get the full reunion dialogue in scene 29.
- Independently inspect egg, map, rabbit stamp and (only after Bell) speaking tube after the reunion. Any two distinct completed questions unlock the split-cane stool. The optional second-rabbit Dogs variation awaits the earlier rabbit encounter; it is not advertised as implemented.
- Leaving and actually returning after the reunion enables the doorjamb choice (stand straight or keep your distance); each response has its own exclusive persistent flag. The later permission pass after a prior-district visit, bread-and-butter correction, King of Donuts and supplementary early story are future work.

## Finale design (not yet implemented)

1. **Red handle**: preserve the third draft's one-pull choice and moral stakes. It should open the original export route only when the dialogue/interaction has completed, with an explicit prompt and ability to walk away before commit. Never turn Mother into a conventional boss. Do not pretend the final yard is available before a playable rescue exists.
2. **Bank I / millhand catch**: a large 2D industrial room with physically visible falling pastry soldiers, staged lane warning, movable sack, timing/positioning, real Millhand input and a safe recycling net; misses cost a heart, never lose a person permanently. Count rescued people only when caught. Save secured-bank state, reset an unfinished bank on retry. Use the script's original Brindle and Hob lines. Build with room-scale authored platforms and real movement tests rather than one interaction button.
3. **Bank II / reflected exits**: six distinct reflection silhouettes, Margin Lens reveals actual route, real traversable upper/lower configurations and catch sequence. Through Shot may clear the swivel gun; otherwise require player movement/timing. Do not make the optional help mandatory. Keep the same retry and permanent secured-bank contract.
4. **Bank III / high chain**: rising Second Wind gap and timed catcher, Len may hold the belt only after Bell; otherwise reachable sword-activated brake. Use real physical platforming. Safe checkpoint before bank, on completion and after last soldier. The count and dialogue should represent forty saved people across the three stages, not forty damage targets.
5. **Yard / resolution**: Kit and Brindle, optional witness/Pass/Bell outcomes, no premature ending claims. Test partial failure, death, revisit, slot isolation, real gate transitions, and keyboard/controller. The larger adventure still needs significant region expansion, exploration rewards, original visual identity and a human playthrough before public release.

QA build versions and test results are tracked in OPENING_CHAPTER.md.

## Kitchen QA, December 24

- Called branch: 66 exact displayed lines, genuine E at locked and unlocked door, prior Lens prerequisite, both optional-question threshold checks, actual Bell-gated tube, reciprocal exit, actual return unlock and Stand Straight choice; persistent flags and JSON roundtrip passed.
- Silent branch: 58 exact displayed lines. Genuine controller LB selected Oil the Wheel and Keep Your Distance; the other branches were excluded, and egg + rabbit (rather than egg + map) also unlocked the stool. Bell absence kept the speaking tube locked. Reciprocal route and JSON passed.
- The original kitchen backdrop was visually inspected in Play Mode, then furniture scale adjusted and question labels made readiness-driven. The second visual inspection showed a quieter room with the human Mother sprite, no enemy or boss bar and no pre-reunion question clutter.
- Scene map: 39 reachable scenes, 86 directed links, zero entry/destination issues; baked 354 footprint cells, 537 ledge runs and 156 landmarks.

- Latest world-map/journal keyboard and controller test passed; room audit 39/17/0. Windows QA copy validated: Builds\BreakfastWar-Opening-20261224-043723\BreakfastWar.exe (226.8 MiB).

