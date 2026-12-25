# Geometry atlas runtime QA

Geometry atlas generated from actual scene tile runs, active moving decks, pogo targets, entries and landmarks. See ROOM_MAP_FOOTPRINTS.md for the regenerated numerical report. It is a schematic, not collision geometry. Re-bake after room edits.

M/Select opens regional map, Tab/LB rotates region, I/R3 toggles current room chart. Only actual player-position cells expose ledges and contained landmarks; gates, rest/recovery and you have distinct symbols. Save schema v7 uses stable absolute scene/cell keys; legacy v6 preserves room visits but invents no cells.

December 24 isolated Receiving Hall actual keyboard platforming from a west fixture revealed 3 of 13 cells, including two visible landmarks but no far summit. Verified M/I and R3 toggles, pause, JSON and actual isolated disk slot persistence, legacy migration, visual regional + local charts. All two route skips, fixture placements and isolated combat hazards explicitly belong to test setup. World map/journal existing regression passed from CastleStart and was rerun after the Stamping Gallery expansion. Current geometry atlas is 30 rooms, 296 cells, 472 ledge runs and 119 landmarks.