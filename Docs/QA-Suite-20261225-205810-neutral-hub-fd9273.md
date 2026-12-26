# Adventure regression suite - 20261225-205810-neutral-hub-fd9273

FAILED / CANCELLED: 0 of 1 explicit live tests passed.


Failure: NEUTRAL STATION HUB SMOKE TEST FAILED: System.InvalidOperationException: Actual walk/drop from (-31.70, 4.34, 0.00) to (-30.20, 4.34, 0.00)
  at NeutralStationHubSmokeTest.Check (System.Boolean b, System.String s) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\NeutralStationHubSmokeTest.cs:19 
  at NeutralStationHubSmokeTest+<WalkTo>d__14.MoveNext () [0x0010d] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\NeutralStationHubSmokeTest.cs:54 
  at NeutralStationHubSmokeTest+<Run>d__16.MoveNext () [0x006e9] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\NeutralStationHubSmokeTest.cs:84 
  at NeutralStationHubSmokeTest.Tick () [0x0002c] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\NeutralStationHubSmokeTest.cs:29 

Every test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.
