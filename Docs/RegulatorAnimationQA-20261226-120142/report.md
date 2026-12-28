# Mechanical Regulator phase motion and original boss regression

FAILED or incomplete witness

Combat: PRESSURE REGULATOR SMOKE TEST FAILED at step 20: System.InvalidOperationException: Consignment clue is recorded
  at PressureRegulatorSmokeTest.Check (System.Boolean valid, System.String desc) [0x0001a] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\PressureRegulatorSmokeTest.cs:152 
  at PressureRegulatorSmokeTest.Tick () [0x00a2f] in C:\Users\jonat\2d Stickman\Jon_2d_Game\Assets\Scripts\PressureRegulatorSmokeTest.cs:121 

Normal-Warning: 567 deformed vertices; shoulder 354.54 degrees; needle 2.13 degrees; lane count 1
Normal-Steam: 567 deformed vertices; shoulder 349.88 degrees; needle 237.36 degrees; lane count 1
Normal-Venting: 567 deformed vertices; shoulder 348.91 degrees; needle 234.76 degrees; lane count 0
High-Venting: 567 deformed vertices; shoulder 0.18 degrees; needle 125.49 degrees; lane count 0
High-Steam: 567 deformed vertices; shoulder 347.81 degrees; needle 238.34 degrees; lane count 2
Normal-Awaiting: 567 deformed vertices; shoulder 359.01 degrees; needle 111.19 degrees; lane count 0

Regulator test: Boss is dormant at safe entrance
Regulator test: Service Tunnel cannot be entered before boss victory
Regulator test: Boss closes arena and telegraphs an initial single lane
Regulator test: Armored phase rejects damage
Regulator test: Moving out of the marked lane avoids steam
Regulator test: Real controller sword binding performed
Regulator test: Real sword input damages the exposed regulator
Regulator test: Sword lands in venting window
Regulator test: Health threshold enters high pressure phase
Regulator test: High-pressure phase telegraphs two separated lanes
Regulator test: Staying inside active steam deals exactly one damage
Regulator test: Synthetic fatal hit tests retry reset
Regulator test: Retry beacon restores traveler in Pump Hall
Regulator test: Death resets boss health and reopens both gates
Regulator test: Victory records pump override and completion
Regulator test: Victory reopens barriers and onward door
Regulator test: Victory cache grants 20 coins once
Regulator test: Pump override unlocks safe Service Tunnel arrival

Existing original test uses real controller sword and steam contact; synthetic threshold and finishing damage, death/retry are fixture operations, not an all-sword clear.
