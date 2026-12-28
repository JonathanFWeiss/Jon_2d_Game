# Five-room REST pilot: enemy-on earned route replays

COMPLETE: see explicit failures

route: PASSED (QA-EarnedOpeningContinuation-20261226-110140.md)
signal-ascent: FAILED: System.InvalidOperationException: Actual counterweight sentry defeated by sword; HP=2 (QA-EarnedOpeningContinuation-20261226-110250.md)
depot-hoist: FAILED: System.InvalidOperationException: Actual upper jump-Dash from (8.42, 18.74, 0.00) to (17.72, 2.86, 0.00) HP=2 (QA-EarnedOpeningContinuation-20261226-110342.md)
railhead: FAILED: System.InvalidOperationException: Actual arc timeout -11.4,7.74 from (-14.80, 6.74) at (-12.20, 2.74, 0.00), hp=3 (QA-EarnedOpeningContinuation-20261226-110432.md)
pressure-gallery: FAILED: System.InvalidOperationException: Actual single arc from (-44.64, 14.74) to (-41.24, 11.74, 0.00); expected -41.2,16.74 hp=2 (QA-EarnedOpeningContinuation-20261226-110501.md)

Existing genuine isolated earned save copies; all regular gameplay inputs/enemies/hazards enabled. Explicit test result per route; no original save loaded.
