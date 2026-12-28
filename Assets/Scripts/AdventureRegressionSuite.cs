#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Serially executes the existing actual-input regressions, each in a
/// fresh direct scene Play Mode. The result must be explicitly logged by its
/// existing test, not inferred from a menu invocation or Play Mode exit.</summary>
[InitializeOnLoad]
public static class AdventureRegressionSuite
{
    const string Prefix="BreakfastWar.QA.", SaveRoot=Prefix+"SaveRoot";
    sealed class Test
    {
        public string scene,menu,result; public int seconds;
        public Test(string s,string m,string r,int limit){scene=s;menu=m;result=r;seconds=limit;}
    }
    static Test[] ArrivalVisualCases(string region)
    {
        var graph=SceneMapDataLoader.Load();var reachable=graph.GetReachableDepths();
        var names=region=="remaining-legacy"?new[]{"CastleStart","Castle2","Castle4","Castle5","Castle7","Castle8"}:region=="legacy-surfaces"?new[]{"CastleStart","Castle2","Castle3","Castle5","Castle6"}:region=="opening-original"?new[]{"CastleStart","Castle2","Castle3","HarvestMotherKitchen"}:region=="composition"?new[]{"ArchivePalimpsestStacks","Castle2","GarrisonRoofworks","HarvestMotherKitchen","HarvestRejectFoundry","SyrupworksEqualizationHall"}:region=="garrison-original"?new[]{"Castle6"}:region=="export"?new[]{"ExportCatchWorks","ExportReflectionGallery","ExportHighChain","ExportLastDispatchViaduct","ExportYard","ExportEndingGranaries","ExportEndingSchool","ExportEndingWatch"}:region=="siege"?new[]{"Castle9","Castle10","Castle11","Castle12","CastleAshenParapets","CastleBrokenAqueduct"}:reachable.Keys.OrderBy(x=>x,StringComparer.Ordinal).ToArray();
        if(names.Any(n=>!reachable.ContainsKey(n)))throw new InvalidOperationException("Visual fixture targets a scene not reachable in the campaign graph.");
        return names.Select(n=>new Test(n,"Tools/Adventure QA/Capture Current Room Arrival","ARRIVAL VISUAL "+n+" SMOKE TEST",45)).ToArray();
    }
    static readonly Test[] CheckpointToast={new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Compact Checkpoint Toast","CHECKPOINT TOAST SMOKE TEST",35)};
    static readonly Test[] Core={
        new Test("Castle6","Tools/Opening Chapter/Smoke Test Pause Menu","PAUSE MENU SMOKE TEST",75),
        new Test("Castle6","Tools/Scene Map/Smoke Test World Map","WORLD MAP SMOKE TEST",90),
        new Test("HarvestReceivingHall","Tools/Scene Map/Smoke Test Room Footprint Chart","ROOM FOOTPRINT SMOKE TEST",120),
        new Test("DropfieldWindspan","Tools/Bestiary/Smoke Test Windspan Bestiary","BESTIARY SMOKE TEST",150),
        new Test("Castle6","Tools/Adventure QA/Smoke Test Field Dispatches","FIELD DISPATCH SMOKE TEST",270),
        new Test("Castle12","Tools/Travel/Smoke Test All Freight Arrivals","ALL FREIGHT ARRIVALS SMOKE TEST",270)
    };
    static readonly Test[] Recent={
        new Test("Castle6","Tools/Adventure QA/Smoke Test Bell Foundry Combat","BELL FOUNDRY COMBAT SMOKE TEST",430),
        new Test("GarrisonBellFoundry","Tools/Adventure QA/Smoke Test Bell Foundry Routes","BELL FOUNDRY ROUTES SMOKE TEST",430)
    };
    static readonly Test[] Syrup={
        new Test("SyrupworksRailhead","Tools/Scene Map/Smoke Test Expanded Railhead","EXPANDED RAILHEAD SMOKE TEST",220),
        new Test("SyrupworksPressureLock","Tools/Room Design/Smoke Test Expanded Pressure Lock","EXPANDED PRESSURE LOCK SMOKE TEST",290),
        new Test("SyrupworksPumpHall","Tools/Scene Map/Smoke Test Pressure Regulator","PRESSURE REGULATOR SMOKE TEST",130),
        new Test("Castle12","Tools/Scene Map/Smoke Test Syrupworks Region","SYRUPWORKS REGION SMOKE TEST",130),
        new Test("SyrupworksPressureLock","Tools/Scene Map/Smoke Test Reservoir Current Combat and Dry Route","COUNTERFLOW RESERVOIR CURRENT COMBAT DRY SMOKE TEST",490),
        new Test("SyrupworksCounterflowReservoir","Tools/Scene Map/Smoke Test Reservoir Swim and Loft","COUNTERFLOW RESERVOIR SWIM LOFT SMOKE TEST",490),
        new Test("SyrupworksCounterflowReservoir","Tools/Adventure QA/Smoke Test Decanting Guardian","DECANTING GUARDIAN SMOKE TEST",490),
        new Test("SyrupworksDecantingGallery","Tools/Adventure QA/Smoke Test Decanting Routes","DECANTING ROUTES SMOKE TEST",490)
    };
    static AdventureRegressionSuite(){EditorApplication.update+=Tick;Application.logMessageReceived+=OnLog;}
    static readonly Test[] Switchyard={
        new Test("HarvestServiceOutlet","Tools/Adventure QA/Smoke Test Switchyard Fork and Return","RAIL SWITCHYARD FORK RETURN SMOKE TEST",510),
        new Test("HarvestRailSwitchyard","Tools/Adventure QA/Smoke Test Switchyard Catch Route","RAIL SWITCHYARD CATCH ROUTE SMOKE TEST",510),
        new Test("HarvestRailSwitchyard","Tools/Adventure QA/Smoke Test Switchyard High Gallery","RAIL SWITCHYARD HIGH GALLERY SMOKE TEST",510),
        new Test("HarvestRailSwitchyard","Tools/Adventure QA/Smoke Test Switchyard Local Combat","RAIL SWITCHYARD LOCAL COMBAT SMOKE TEST",100)
    };
    static readonly Test[] Harvest={
        new Test("HarvestReceivingHall","Tools/Room Design/Smoke Test Harvestworks Mechanics","HARVESTWORKS MECHANICS SMOKE TEST",100),
        new Test("DropfieldWindspan","Tools/Room Design/Smoke Test Harvestworks Routes","HARVESTWORKS ROUTE SMOKE TEST",320),
        new Test("HarvestReceivingHall","Tools/Room Design/Smoke Test Harvestworks Lower Return","HARVESTWORKS LOWER SMOKE TEST",200),
        new Test("HarvestInspectionOffice","Tools/Room Design/Smoke Test Stamping Gallery and Service Shortcut","STAMPING GALLERY MAIN SMOKE TEST",330),
        new Test("HarvestStampingGallery","Tools/Room Design/Smoke Test Stamping Gallery Lower Cargo","STAMPING GALLERY LOWER SMOKE TEST",330),
        new Test("HarvestPersonnelOffice","Tools/Scene Map/Smoke Test Reject Foundry Combat","REJECT FOUNDRY COMBAT SMOKE TEST",360),
        new Test("HarvestRejectFoundry","Tools/Scene Map/Smoke Test Reject Foundry High Routes","REJECT FOUNDRY HIGH ROUTES SMOKE TEST",360),
        new Test("HarvestServiceOutlet","Tools/Archive/Smoke Test Sorting Gallery Main","SORTING GALLERY MAIN SMOKE TEST",270),
        new Test("HarvestSortingGallery","Tools/Archive/Smoke Test Bell Climb","BELL CLIMB SMOKE TEST",155)
    };
    static readonly Test[] Yeast={
        new Test("SyrupworksServiceTunnel","Tools/Scene Map/Smoke Test Yeast Proofing","YEAST PROOFING SMOKE TEST",310),
        new Test("YeastProofingGalleries","Tools/Scene Map/Smoke Test Spore Hollows Main","SPORE HOLLOWS MAIN SMOKE TEST",230),
        new Test("YeastSporeHollows","Tools/Scene Map/Smoke Test Spore Hollows High and Low","SPORE HOLLOWS HIGH LOW SMOKE TEST",230),
        new Test("YeastSporeHollows","Tools/Scene Map/Smoke Test Starter Vault Combat","STARTER VAULT COMBAT SMOKE TEST",260),
        new Test("YeastStarterVault","Tools/Scene Map/Smoke Test Starter Vault High Loop","STARTER VAULT HIGH LOOP SMOKE TEST",260),
        new Test("YeastRestOven","Tools/Adventure QA/Smoke Test Chimneys Primary","CHIMNEYS PRIMARY SMOKE TEST",450),
        new Test("YeastFermentationChimneys","Tools/Adventure QA/Smoke Test Chimneys Branches","CHIMNEYS BRANCHES SMOKE TEST",450),
        new Test("YeastProofingGalleries","Tools/Adventure QA/Smoke Test Nursery Root Chain","NURSERY ROOT CHAIN SMOKE TEST",450),
        new Test("YeastCultureNursery","Tools/Adventure QA/Smoke Test Nursery Alternative Routes","NURSERY ALTERNATIVE ROUTES SMOKE TEST",450)
    };
    static readonly Test[] Carousel={
        new Test("YeastCultureNursery","Tools/Adventure QA/Smoke Test Carousel Transfer and Return","PROOFING CAROUSEL TRANSFER RETURN SMOKE TEST",510),
        new Test("YeastProofingCarousel","Tools/Adventure QA/Smoke Test Carousel Catch Route","PROOFING CAROUSEL CATCH ROUTE SMOKE TEST",510),
        new Test("YeastProofingCarousel","Tools/Adventure QA/Smoke Test Carousel High Lookout","PROOFING CAROUSEL HIGH LOOKOUT SMOKE TEST",510),
        new Test("YeastProofingCarousel","Tools/Adventure QA/Smoke Test Carousel Local Combat","PROOFING CAROUSEL LOCAL COMBAT SMOKE TEST",100)
    };
    static readonly Test[] Garrison={
        new Test("Castle6","Tools/Scene Map/Smoke Test Millhand Progression","MILLHAND PROGRESSION SMOKE TEST",130),
        new Test("CastleGarrisonBattlements","Tools/Scene Map/Smoke Test Garrison Battlements","GARRISON BATTLEMENT SMOKE TEST",260),
        new Test("CastleMillAnnex","Tools/Scene Map/Smoke Test Flooded Barracks Dry and Combat","FLOODED BARRACKS DRY COMBAT SMOKE TEST",270),
        new Test("GarrisonFloodedBarracks","Tools/Scene Map/Smoke Test Flooded Barracks Swim and Loft","FLOODED BARRACKS SWIM LOFT SMOKE TEST",270),
        new Test("GarrisonFloodedBarracks","Tools/Adventure QA/Smoke Test Roofworks Combat and Main Roofs","ROOFWORKS COMBAT MAIN ROOFS SMOKE TEST",340),
        new Test("GarrisonRoofworks","Tools/Adventure QA/Smoke Test Roofworks Ropewalk and Bridge","ROOFWORKS ROPEWALK BRIDGE SMOKE TEST",340)
    };
    static readonly Test[] EqualizationLowDecks={
        new Test("SyrupworksEqualizationHall","Tools/Adventure QA/Smoke Test Equalization Initial Low East Recovery","EQUALIZATION LOW EAST RECOVERY SMOKE TEST",240),
        new Test("SyrupworksEqualizationHall","Tools/Adventure QA/Smoke Test Equalization Drained West Recovery","EQUALIZATION LOW WEST RECOVERY SMOKE TEST",240)
    };
    static readonly Test[] Equalization={
        new Test("SyrupworksDecantingGallery","Tools/Adventure QA/Smoke Test Equalization Transfer and Return","EQUALIZATION TRANSFER RETURN SMOKE TEST",480),
        new Test("SyrupworksEqualizationHall","Tools/Adventure QA/Smoke Test Equalization Wet Routes","EQUALIZATION WET ROUTES SMOKE TEST",480),
        new Test("SyrupworksEqualizationHall","Tools/Adventure QA/Smoke Test Equalization Recovery and Combat","EQUALIZATION RECOVERY COMBAT SMOKE TEST",480)
    };
    static readonly Test[] QuietAcreEnemyOn={
        new Test("CastleGarrisonBattlements","Tools/Adventure QA/Smoke Test Quiet Acre Continuous Combat","QUIET ACRE CONTINUOUS COMBAT SMOKE TEST",430)
    };
    static readonly Test[] QuietAcreTrenchRests={
        new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Quiet Acre West Trench Rest","QUIET ACRE WEST TRENCH REST SMOKE TEST",150),
        new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Quiet Acre Second Trench Rest","QUIET ACRE SECOND TRENCH REST SMOKE TEST",150)
    };
    static readonly Test[] CleanPlate={
        new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Clean Plate Conversation","CLEAN PLATE COLLECTOR SMOKE TEST",240),
        new Test("Castle6","Tools/Adventure QA/Smoke Test King Second Wage","CLEAN PLATE SECOND WAGE SMOKE TEST",240)
    };
    static readonly Test[] WhiteCartRoad={
        new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test White Cart Road Entry and Lower Route","WHITE CART ENTRY LOWER RETURN SMOKE TEST",480),
        new Test("GarrisonWhiteCartRoad","Tools/Adventure QA/Smoke Test White Cart Paired Decks and Gallery","WHITE CART PAIRED GALLERY SMOKE TEST",480),
        new Test("GarrisonWhiteCartRoad","Tools/Adventure QA/Smoke Test White Cart Local Sword Combat","WHITE CART LOCAL COMBAT SMOKE TEST",150),
        new Test("GarrisonWhiteCartRoad","Tools/Adventure QA/Smoke Test White Cart West Trench Safe Rest","WHITE CART WEST TRENCH REST SMOKE TEST",150),
        new Test("GarrisonWhiteCartRoad","Tools/Adventure QA/Smoke Test White Cart East Trench Safe Rest","WHITE CART EAST TRENCH REST SMOKE TEST",150)
    };
    static readonly Test[] EastMillRoof={
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill Brindle Duel","EAST MILL BRINDLE DUEL SMOKE TEST",480),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill Brindle Watch Courtesy","EAST MILL WATCH COURTESY SMOKE TEST",240),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill Brindle Watch Copy","EAST MILL WATCH COPY SMOKE TEST",240),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill Lower Flour Road","EAST MILL LOWER FLOUR ROAD SMOKE TEST",400),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill High Rafter Circuit","EAST MILL HIGH RAFTER CIRCUIT SMOKE TEST",480),
        new Test("CastleMillAnnex","Tools/Adventure QA/Smoke Test East Mill Annex Entry","EAST MILL ANNEX ENTRY SMOKE TEST",150),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill Local Sword Combat","EAST MILL LOCAL COMBAT SMOKE TEST",150),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill West Trough Rest","EAST MILL WEST TROUGH REST SMOKE TEST",150),
        new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test East Mill East Trough Rest","EAST MILL EAST TROUGH REST SMOKE TEST",150)
    };
    static readonly Test[] QuietAcre={
        new Test("CastleGarrisonBattlements","Tools/Adventure QA/Smoke Test Quiet Acre Low Route and Story","QUIET ACRE LOW STORY RETURN SMOKE TEST",475),
        new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Quiet Acre High Lookout","QUIET ACRE HIGH LOOKOUT SMOKE TEST",475),
        new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Quiet Acre Local Combat","QUIET ACRE LOCAL COMBAT SMOKE TEST",150)
    };
    static readonly Test[] OpeningNarrative={
        new Test("Castle6","Tools/Adventure QA/Smoke Test Opening Employer","OPENING EMPLOYER SMOKE TEST",175),
        new Test("Castle6","Tools/Scene Map/Smoke Test Pip Conversations","PIP CONVERSATION SMOKE TEST",130),
        new Test("CastleStart","Tools/Scene Map/Smoke Test Agnes Drawbridge","AGNES DRAWBRIDGE SMOKE TEST",155),
        new Test("Castle6","Tools/Scene Map/Smoke Test Millhand Progression","MILLHAND PROGRESSION SMOKE TEST",130),
        new Test("Castle3","Tools/Adventure QA/Smoke Test Miller Wrapper","MILLER WRAPPER SMOKE TEST",180)
    };
    static readonly Test[] Dropfields={
        new Test("YeastRestOven","Tools/Room Design/Smoke Test Pancake Dropfields","DROPFIELDS SMOKE TEST",300),
        new Test("DropfieldCrosswind","Tools/Room Design/Smoke Test Dropfields Fallback","DROPFIELDS FALLBACK SMOKE TEST",200),
        new Test("DropfieldWatchPost","Tools/Room Design/Smoke Test Lift Works","LIFT WORKS SMOKE TEST",340),
        new Test("DropfieldLiftWorks","Tools/Room Design/Smoke Test Lift Works Lower Return","LIFT WORKS LOWER SMOKE TEST",180),
        new Test("DropfieldRoyalDispatch","Tools/Room Design/Smoke Test Pancake King Flight","PANCAKE KING FLIGHT SMOKE TEST",300),
        new Test("DropfieldRoyalDispatch","Tools/Room Design/Smoke Test Windspan","WINDSPAN SMOKE TEST",340),
        new Test("DropfieldWindspan","Tools/Room Design/Smoke Test Windspan Receiver","WINDSPAN RECEIVER SMOKE TEST",220),
        new Test("DropfieldWindspan","Tools/Room Design/Smoke Test Windspan Lower Return","WINDSPAN LOWER SMOKE TEST",220),
        new Test("DropfieldWatchPost","Tools/Scene Map/Smoke Test Tether Spire Combat and Lift","TETHER SPIRE COMBAT LIFT SMOKE TEST",340),
        new Test("DropfieldTetherSpire","Tools/Scene Map/Smoke Test Tether Spire Wheel and Summit","TETHER SPIRE WHEEL SUMMIT SMOKE TEST",340),
        new Test("DropfieldTetherSpire","Tools/Scene Map/Smoke Test Tether Spire Upper Section","TETHER SPIRE UPPER SECTION SMOKE TEST",340),
        new Test("DropfieldTetherSpire","Tools/Adventure QA/Smoke Test Airmail Wind and Return","AIRMAIL WIND RETURN SMOKE TEST",400),
        new Test("DropfieldAirmailYards","Tools/Adventure QA/Smoke Test Airmail Lower and Gantry","AIRMAIL LOWER GANTRY SMOKE TEST",400),
        new Test("DropfieldAirmailYards","Tools/Adventure QA/Smoke Test Airmail High Cage","AIRMAIL HIGH CAGE SMOKE TEST",400)
    };
    static readonly Test[] Export={
        new Test("HarvestMotherKitchen","Tools/Archive/Smoke Test Export Red Handle","EXPORT RED HANDLE SMOKE TEST",270),
        new Test("ExportCatchWorks","Tools/Archive/Smoke Test Export Bank Victory","EXPORT BANK VICTORY SMOKE TEST",270),
        new Test("ExportCatchWorks","Tools/Archive/Smoke Test Export Bank Retry","EXPORT BANK RETRY SMOKE TEST",270),
        new Test("ExportCatchWorks","Tools/Archive/Smoke Test Export Reflection Bank","EXPORT REFLECTION BANK SMOKE TEST",270),
        new Test("ExportCatchWorks","Tools/Archive/Smoke Test Export Exit Beacons","EXPORT EXIT BEACONS SMOKE TEST",270),
        new Test("ExportReflectionGallery","Tools/Archive/Smoke Test Export High Chain","EXPORT HIGH CHAIN BRAKE SMOKE TEST",270),
        new Test("ExportReflectionGallery","Tools/Archive/Smoke Test Export High Chain Bell","EXPORT HIGH CHAIN BELL SMOKE TEST",270),
        new Test("ExportReflectionGallery","Tools/Archive/Smoke Test Export High Chain Kit Ninth","EXPORT HIGH CHAIN KIT NINTH SMOKE TEST",270),
        new Test("ExportReflectionGallery","Tools/Archive/Smoke Test Export High Chain Kit Waited","EXPORT HIGH CHAIN KIT WAITED SMOKE TEST",270),
        new Test("ExportHighChain","Tools/Archive/Smoke Test Yard Break Drive","EXPORT YARD SMOKE TEST",240),
        new Test("ExportHighChain","Tools/Archive/Smoke Test Yard Take Watch","EXPORT YARD SMOKE TEST",240),
        new Test("ExportHighChain","Tools/Archive/Smoke Test Yard Open Granaries","EXPORT YARD SMOKE TEST",240),
        new Test("ExportHighChain","Tools/Adventure QA/Smoke Test Last Dispatch Scan and Return","LAST DISPATCH SCAN RETURN SMOKE TEST",400),
        new Test("ExportLastDispatchViaduct","Tools/Adventure QA/Smoke Test Last Dispatch High Galleries","LAST DISPATCH HIGH GALLERIES SMOKE TEST",400),
        new Test("ExportLastDispatchViaduct","Tools/Adventure QA/Smoke Test Last Dispatch Signal Lift","LAST DISPATCH SIGNAL LIFT SMOKE TEST",400)
    };
    static readonly Test[] Siege={
        new Test("Castle7","Tools/Scene Map/Smoke Test Freight Loop","FREIGHT LOOP SMOKE TEST",180),
        new Test("Castle9","Tools/Room Design/Smoke Test Cargo Lift","CARGO LIFT SMOKE TEST",180),
        new Test("Castle10","Tools/Opening Chapter/Smoke Test Transit Finale","TRANSIT FINALE SMOKE TEST",180),
        new Test("Castle8","Tools/Scene Map/Smoke Test Aqueduct Flood and Combat","AQUEDUCT FLOOD COMBAT SMOKE TEST",400),
        new Test("CastleBrokenAqueduct","Tools/Scene Map/Smoke Test Aqueduct Drain and High Routes","AQUEDUCT DRAIN HIGH ROUTES SMOKE TEST",400),
        new Test("Castle4","Tools/Adventure QA/Smoke Test Ashen Parapets Fall and Return","ASHEN PARAPETS FALL RETURN SMOKE TEST",430),
        new Test("CastleAshenParapets","Tools/Adventure QA/Smoke Test Ashen Parapets Scaffold Route","ASHEN PARAPETS SCAFFOLD ROUTE SMOKE TEST",430),
        new Test("CastleAshenParapets","Tools/Adventure QA/Smoke Test Ashen Parapets High Lookouts","ASHEN PARAPETS HIGH LOOKOUTS SMOKE TEST",430),
        new Test("CastleAshenParapets","Tools/Adventure QA/Smoke Test Ashen Parapets Local Combat","ASHEN PARAPETS LOCAL COMBAT SMOKE TEST",150),
        new Test("CastleAshenParapets","Tools/Adventure QA/Smoke Test Ashen Parapets Safety Hold","ASHEN PARAPETS SAFETY HOLD SMOKE TEST",150)
    };
    static readonly Test[] Archive={
        new Test("Castle12","Tools/Archive/Smoke Test Footnotes Traversal","ARCHIVE FOOTNOTES SMOKE TEST",260),
        new Test("ArchiveQuillCourt","Tools/Archive/Smoke Test Stacker Progression","ARCHIVE STACKER SMOKE TEST",250),
        new Test("ArchiveFootnotes","Tools/Scene Map/Smoke Test Index Vault Combat and Shelves","INDEX VAULT COMBAT SHELVES SMOKE TEST",260),
        new Test("ArchiveIndexVault","Tools/Scene Map/Smoke Test Index Vault High and Low","INDEX VAULT HIGH LOW SMOKE TEST",260),
        new Test("ArchiveErasedAnnex","Tools/Archive/Smoke Test Bindery Combat","SEALED BINDERY COMBAT SMOKE TEST",400),
        new Test("ArchiveSealedBindery","Tools/Archive/Smoke Test Bindery Routes","SEALED BINDERY ROUTES SMOKE TEST",400),
        new Test("ArchiveSealedBindery","Tools/Adventure QA/Smoke Test Palimpsest Registers and Return","PALIMPSEST REGISTERS RETURN SMOKE TEST",370),
        new Test("ArchivePalimpsestStacks","Tools/Adventure QA/Smoke Test Palimpsest Galleries","PALIMPSEST GALLERIES SMOKE TEST",370),
        new Test("ArchivePalimpsestStacks","Tools/Adventure QA/Smoke Test Palimpsest Witness Lift","PALIMPSEST WITNESS LIFT SMOKE TEST",370),
        new Test("ArchivePalimpsestStacks","Tools/Adventure QA/Smoke Test Palimpsest Carriage","PALIMPSEST CARRIAGE SMOKE TEST",370)
    };
    static string Get(string k)=>SessionState.GetString(Prefix+k,"");
    static void Set(string k,string value)=>SessionState.SetString(Prefix+k,value);
    static int Index{get=>SessionState.GetInt(Prefix+"Index",0);set=>SessionState.SetInt(Prefix+"Index",value);}
    static double Deadline{get=>double.TryParse(Get("Deadline"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var n)?n:0;set=>Set("Deadline",value.ToString("R",System.Globalization.CultureInfo.InvariantCulture));}
        static Test[] ArrivalRepairResumeCases(){
        var rows=File.ReadAllLines("Docs/ArrivalAdjacentResume.txt").Where(s=>!string.IsNullOrWhiteSpace(s)).Select(s=>s.Trim()).ToArray();
        var all=ArrivalRepairAdjacentCases().Concat(EqualizationLowDecks).Concat(Siege.Skip(5)).Concat(WhiteCartRoad).Concat(Export.Skip(12)).Concat(new[]{new Test("Castle4","Tools/Scene Map/Smoke Test Signal Tower Dash","Signal Tower smoke test",180),new Test("Castle4","Tools/Scene Map/Smoke Test Expanded Signal Tower","EXPANDED SIGNAL TOWER SMOKE TEST",220)}).GroupBy(t=>t.menu).Select(g=>g.First()).ToArray();if(rows.Length==0||rows.Distinct().Count()!=rows.Length||rows.Any(m=>!all.Any(t=>t.menu==m)))throw new InvalidOperationException("Use exact unresolved menu names from the full adjacent suite.");
        return rows.Select(m=>all.Single(t=>t.menu==m)).ToArray();
    }
    [MenuItem("Tools/Opening Chapter/Run Isolated Arrival Repair Selected Remainder")]
    static void StartArrivalRepairSelectedRemainder()=>Start("arrival-repair-adjacent-resume");
    static Test[] Tests=>Get("Mode")=="draft3-agnes-later"?new[]{new Test("CastleStart","Tools/Scene Map/Smoke Test Agnes Later Physical Story","DRAFT3 AGNES LATER SMOKE TEST",250),new Test("CastleStart","Tools/Scene Map/Smoke Test Agnes Later Aim Story","DRAFT3 AGNES LATER AIM SMOKE TEST",250)}:Get("Mode")=="draft3-pip-locations"?new[]{new Test("Castle6","Tools/Scene Map/Smoke Test Strict Pip Locations","DRAFT3 PIP LOCATIONS SMOKE TEST",210),new Test("Castle6","Tools/Scene Map/Smoke Test Strict Pip Locations Alternate","DRAFT3 PIP LOCATIONS ALTERNATE SMOKE TEST",210)}:Get("Mode")=="draft3-pip"?new[]{new Test("Castle6","Tools/Scene Map/Smoke Test Pip Conversations","PIP CONVERSATION SMOKE TEST",160),new Test("Castle6","Tools/Scene Map/Smoke Test Pip Alternate Conversations","PIP ALTERNATE CONVERSATION SMOKE TEST",160)}:Get("Mode")=="draft3-agnes"?new[]{new Test("CastleStart","Tools/Scene Map/Smoke Test Agnes Drawbridge","AGNES DRAWBRIDGE SMOKE TEST",155)}:Get("Mode")=="draft3-civil-interval"?new[]{new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Draft 3 Civil Interval Courtesy","WHITE CART DRAFT 3 CIVIL COURTESY SMOKE TEST",480),new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Draft 3 Civil Interval Copy","WHITE CART DRAFT 3 CIVIL COPY SMOKE TEST",480)}:Get("Mode")=="draft3-collector-wage"?new[]{new Test("GarrisonQuietAcre","Tools/Adventure QA/Smoke Test Draft 3 Collector","CLEAN PLATE DRAFT 3 COLLECTOR SMOKE TEST",200),new Test("Castle6","Tools/Adventure QA/Smoke Test Draft 3 Second Wage","CLEAN PLATE DRAFT 3 SECOND WAGE SMOKE TEST",200)}:Get("Mode")=="draft3-brindle-bess"?new[]{new Test("GarrisonEastMillRoof","Tools/Adventure QA/Smoke Test Draft 3 Brindle and Bess","EAST MILL DRAFT 3 BRINDLE AND BESS SMOKE TEST",480)}:Get("Mode")=="release-story-tail"?OpeningNarrative.Skip(1).Take(2).Concat(Export.Skip(9).Take(1)).ToArray():Get("Mode")=="release-railhead"?Syrup.Take(1).ToArray():Get("Mode")=="release-pogo-intake"?new[]{new Test("Castle5","Tools/Opening Chapter/Smoke Test Sky Archive","Sky Archive smoke test",130),new Test("Castle7","Tools/Room Design/Smoke Test Original Intake","Syrupworks smoke test",170)}:Get("Mode")=="release-pruned-routes"?QuietAcreTrenchRests.Concat(WhiteCartRoad.Skip(3)).Concat(EastMillRoof.Skip(7)).Concat(Export.Skip(4).Take(1)).Concat(Syrup.Take(1)).ToArray():Get("Mode")=="release-story"?OpeningNarrative.Concat(CleanPlate).Concat(EastMillRoof.Skip(1).Take(2)).Concat(Export.Skip(9).Take(3)).ToArray():Get("Mode")=="release-traversal"?new[]{new Test("CastleStart","Tools/Adventure QA/Smoke Test Opening Wall Jump Reserve Witness","OPENING WALL JUMP RESERVE WITNESS SMOKE TEST",100),new Test("Castle3","Tools/Adventure QA/Smoke Test First Stack Rest Retry Witness","FIRST STACK REST RETRY WITNESS SMOKE TEST",150),new Test("Castle5","Tools/Opening Chapter/Smoke Test Sky Archive","Sky Archive smoke test",130),new Test("Castle7","Tools/Room Design/Smoke Test Original Intake","Syrupworks smoke test",170),new Test("CastleStart","Tools/Opening Chapter/Smoke Test Actual Environmental Recovery","ENVIRONMENTAL RECOVERY SMOKE TEST",85),new Test("Castle2","Tools/Opening Chapter/Smoke Test Actual Environmental Recovery","ENVIRONMENTAL RECOVERY SMOKE TEST",85),new Test("Castle3","Tools/Opening Chapter/Smoke Test Actual Environmental Recovery","ENVIRONMENTAL RECOVERY SMOKE TEST",85),new Test("Castle2","Tools/Adventure QA/Smoke Test Original Lower Damage Liquid","LEGACY LOWER HAZARD SMOKE TEST",65),new Test("Castle2","Tools/Adventure QA/Smoke Test Legacy Swimming Surface","LEGACY SWIMMING SURFACE SMOKE TEST",65)}:Get("Mode")=="robin-swim-wet-only"?Syrup.Skip(5).Take(1).ToArray():Get("Mode")=="robin-swim-reservoir"?Syrup.Skip(4).Take(2).ToArray():Get("Mode")=="arrival-repair-adjacent-resume"?ArrivalRepairResumeCases():Get("Mode")=="arrival-repair-adjacent-first"?ArrivalRepairAdjacentCases().Take(15).ToArray():Get("Mode")=="arrival-repair-adjacent-middle"?ArrivalRepairAdjacentCases().Skip(15).Take(15).ToArray():Get("Mode")=="arrival-repair-adjacent-tail"?ArrivalRepairAdjacentCases().Skip(30).ToArray():Get("Mode")=="live-arrival-retest"?SelectedLiveArrivalCases():Get("Mode")=="live-arrival-candidates"?new[]{new Test("ArchiveFootnotes","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",48),new Test("ArchiveIndexVault","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",102),new Test("ArchivePalimpsestStacks","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",120),new Test("ArchiveSealedBindery","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",84),new Test("Castle5","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",48),new Test("CastleAshenParapets","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",48),new Test("CastleBrokenAqueduct","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",66),new Test("CastleStart","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",48),new Test("DropfieldAirmailYards","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",138),new Test("DropfieldTetherSpire","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",102),new Test("ExportLastDispatchViaduct","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",66),new Test("GarrisonBellFoundry","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",84),new Test("GarrisonQuietAcre","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",48),new Test("GarrisonRoofworks","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",84),new Test("HarvestRailSwitchyard","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",120),new Test("HarvestRejectFoundry","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",66),new Test("HarvestSortingGallery","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",84),new Test("HarvestStampingGallery","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",66),new Test("SyrupworksDecantingGallery","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",138),new Test("SyrupworksEqualizationHall","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",48),new Test("YeastCultureNursery","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",84),new Test("YeastFermentationChimneys","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",48),new Test("YeastProofingCarousel","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",84),new Test("YeastSporeHollows","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",66),new Test("YeastStarterVault","Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",48)}:Get("Mode")=="peaceful-remaining-adjacent-tail"?Archive.Skip(4).Take(1).Concat(Export.Skip(9).Take(3)).Concat(Core).ToArray():Get("Mode")=="peaceful-remaining"?new[]{new Test("DropfieldDispatchLanding","Tools/Opening Chapter/Smoke Test Eight Remaining Peaceful Hubs","PEACEFUL REMAINING HUB SMOKE TEST",185),new Test("DropfieldWatchPost","Tools/Opening Chapter/Smoke Test Eight Remaining Peaceful Hubs","PEACEFUL REMAINING HUB SMOKE TEST",185),new Test("HarvestInspectionOffice","Tools/Opening Chapter/Smoke Test Eight Remaining Peaceful Hubs","PEACEFUL REMAINING HUB SMOKE TEST",185),new Test("HarvestServiceOutlet","Tools/Opening Chapter/Smoke Test Eight Remaining Peaceful Hubs","PEACEFUL REMAINING HUB SMOKE TEST",185),new Test("HarvestFreightJunction","Tools/Opening Chapter/Smoke Test Eight Remaining Peaceful Hubs","PEACEFUL REMAINING HUB SMOKE TEST",185),new Test("ArchiveErasedAnnex","Tools/Opening Chapter/Smoke Test Eight Remaining Peaceful Hubs","PEACEFUL REMAINING HUB SMOKE TEST",185),new Test("ArchiveQuillCourt","Tools/Opening Chapter/Smoke Test Eight Remaining Peaceful Hubs","PEACEFUL REMAINING HUB SMOKE TEST",185),new Test("ExportYard","Tools/Opening Chapter/Smoke Test Eight Remaining Peaceful Hubs","PEACEFUL REMAINING HUB SMOKE TEST",185)}:Get("Mode")=="peaceful-remaining-adjacent"?Dropfields.Skip(2).Take(1).Concat(Harvest.Skip(3).Take(1)).Concat(Switchyard.Take(1)).Concat(Archive.Skip(1).Take(1)).Concat(Archive.Skip(4).Take(1)).Concat(Export.Skip(9).Take(3)).Concat(Core).ToArray():Get("Mode")=="hub-safety-tail"?Yeast.Take(1).Concat(new[]{new Test("CastleStart","Tools/Opening Chapter/Smoke Test Actual Environmental Recovery","ENVIRONMENTAL RECOVERY SMOKE TEST",85),new Test("Castle2","Tools/Opening Chapter/Smoke Test Actual Environmental Recovery","ENVIRONMENTAL RECOVERY SMOKE TEST",85),new Test("Castle3","Tools/Opening Chapter/Smoke Test Actual Environmental Recovery","ENVIRONMENTAL RECOVERY SMOKE TEST",85),new Test("Castle2","Tools/Adventure QA/Smoke Test Original Lower Damage Liquid","LEGACY LOWER HAZARD SMOKE TEST",65),new Test("Castle2","Tools/Adventure QA/Smoke Test Legacy Swimming Surface","LEGACY SWIMMING SURFACE SMOKE TEST",65),new Test("CastleStart","Tools/Adventure QA/Smoke Test Crossroads Primary Door Arrival","CROSSROADS PRIMARY ARRIVAL SMOKE TEST",65),new Test("Castle3","Tools/Opening Chapter/Smoke Test First Stack Progression","First Stack progression smoke test",110),new Test("Castle5","Tools/Opening Chapter/Smoke Test Sky Archive","Sky Archive smoke test",130),new Test("Castle7","Tools/Room Design/Smoke Test Original Intake","Syrupworks smoke test",170)}).Concat(Core).ToArray():Get("Mode")=="peaceful-batch-one"?new[]{new Test("Castle6","Tools/Opening Chapter/Smoke Test Four Peaceful Hubs","PEACEFUL HUB BATCH ONE SMOKE TEST",185),new Test("CastleMillAnnex","Tools/Opening Chapter/Smoke Test Four Peaceful Hubs","PEACEFUL HUB BATCH ONE SMOKE TEST",185),new Test("SyrupworksServiceTunnel","Tools/Opening Chapter/Smoke Test Four Peaceful Hubs","PEACEFUL HUB BATCH ONE SMOKE TEST",185),new Test("YeastRestOven","Tools/Opening Chapter/Smoke Test Four Peaceful Hubs","PEACEFUL HUB BATCH ONE SMOKE TEST",185)}:Get("Mode")=="peaceful-batch-one-adjacent"?new[]{new Test("Castle6","Tools/Opening Chapter/Smoke Test Live Garrison","Opening chapter smoke test",120)}.Concat(Garrison.Take(1)).Concat(Syrup.Skip(3).Take(1)).Concat(Yeast.Take(1)).Concat(Core).ToArray():Get("Mode")=="neutral-hub"?new[]{new Test("Castle12","Tools/Opening Chapter/Smoke Test Neutral Station Hub","NEUTRAL STATION HUB SMOKE TEST",150)}:Get("Mode")=="neutral-hub-adjacent"?Syrup.Skip(3).Take(1).Concat(Core).ToArray():Get("Mode")=="boundary-pilot"?new[]{new Test("CastleStart","Tools/Opening Chapter/Smoke Test Physical Room Boundary","ROOM BOUNDARY SMOKE TEST",80),new Test("Castle2","Tools/Opening Chapter/Smoke Test Physical Room Boundary","ROOM BOUNDARY SMOKE TEST",80),new Test("Castle3","Tools/Opening Chapter/Smoke Test Physical Room Boundary","ROOM BOUNDARY SMOKE TEST",80),new Test("Castle6","Tools/Opening Chapter/Smoke Test Physical Room Boundary","ROOM BOUNDARY SMOKE TEST",80),new Test("CastleStart","Tools/Adventure QA/Smoke Test Crossroads Primary Door Arrival","CROSSROADS PRIMARY ARRIVAL SMOKE TEST",90),new Test("Castle3","Tools/Opening Chapter/Smoke Test First Stack Progression","First Stack progression smoke test",110)}:Get("Mode")=="environment-recovery"?new[]{new Test("CastleStart","Tools/Opening Chapter/Smoke Test Actual Environmental Recovery","ENVIRONMENTAL RECOVERY SMOKE TEST",85),new Test("Castle2","Tools/Opening Chapter/Smoke Test Actual Environmental Recovery","ENVIRONMENTAL RECOVERY SMOKE TEST",85),new Test("Castle3","Tools/Opening Chapter/Smoke Test Actual Environmental Recovery","ENVIRONMENTAL RECOVERY SMOKE TEST",85),new Test("Castle2","Tools/Adventure QA/Smoke Test Original Lower Damage Liquid","LEGACY LOWER HAZARD SMOKE TEST",65),new Test("Castle2","Tools/Adventure QA/Smoke Test Legacy Swimming Surface","LEGACY SWIMMING SURFACE SMOKE TEST",65)}:Get("Mode")=="feedback-door-core"?new[]{new Test("CastleStart","Tools/Adventure QA/Smoke Test Crossroads Primary Door Arrival","CROSSROADS PRIMARY ARRIVAL SMOKE TEST",65),new Test("Castle3","Tools/Opening Chapter/Smoke Test First Stack Progression","First Stack progression smoke test",110),new Test("Castle5","Tools/Opening Chapter/Smoke Test Sky Archive","Sky Archive smoke test",130),new Test("Castle7","Tools/Room Design/Smoke Test Original Intake","Syrupworks smoke test",170),new Test("Castle6","Tools/Opening Chapter/Smoke Test Live Garrison","Opening chapter smoke test",120)}.Concat(Core).ToArray():Get("Mode")=="later-double-jump"?new[]{new Test("YeastSporeHollows","Tools/Scene Map/Smoke Test Starter Vault Combat","STARTER VAULT COMBAT SMOKE TEST",300)}:Get("Mode")=="door-controls"?new[]{new Test("CastleStart","Tools/Opening Chapter/Smoke Test Unified Door Controls","UNIFIED DOOR CONTROLS SMOKE TEST",65)}:Get("Mode")=="feedback-rests"?QuietAcreTrenchRests:Get("Mode")=="feedback-first"?new[]{new Test("CastleStart","Tools/Opening Chapter/Smoke Test Uniform Coins and Offscreen Encounters","PLAYTEST FEEDBACK SMOKE TEST",55)}.Concat(QuietAcreEnemyOn).Concat(QuietAcreTrenchRests).ToArray():Get("Mode")=="opening-pacing-final"?new[]{new Test("CastleStart","Tools/Adventure QA/Smoke Test Opening Wall Jump Reserve Witness","OPENING WALL JUMP RESERVE WITNESS SMOKE TEST",100)}.Concat(new[]{new Test("Castle3","Tools/Adventure QA/Smoke Test First Stack Real Sword Witness","FIRST STACK REAL SWORD WITNESS SMOKE TEST",230)}).Concat(new[]{new Test("Castle3","Tools/Adventure QA/Smoke Test First Stack Rest Retry Witness","FIRST STACK REST RETRY WITNESS SMOKE TEST",150)}).Concat(new[]{new Test("Castle2","Tools/Adventure QA/Smoke Test Legacy Swimming Surface","LEGACY SWIMMING SURFACE SMOKE TEST",65),new Test("Castle3","Tools/Adventure QA/Smoke Test First Stack Textured Secret","FIRST STACK TEXTURED SECRET SMOKE TEST",65),new Test("Castle3","Tools/Opening Chapter/Smoke Test First Stack Progression","First Stack progression smoke test",100),new Test("Castle5","Tools/Opening Chapter/Smoke Test Sky Archive","Sky Archive smoke test",100)}.Skip(1).Take(2)).Concat(new[]{new Test("CastleStart","Tools/Adventure QA/Smoke Test Crossroads Primary Door Arrival","CROSSROADS PRIMARY ARRIVAL SMOKE TEST",90),new Test("Castle2","Tools/Room Design/Smoke Test Crossroads Recovery","CROSSROADS RECOVERY SMOKE TEST",110)}).Concat(Core).ToArray():Get("Mode")=="first-stack-rest-retry"?new[]{new Test("Castle3","Tools/Adventure QA/Smoke Test First Stack Rest Retry Witness","FIRST STACK REST RETRY WITNESS SMOKE TEST",150)}:Get("Mode")=="opening-wall-reserve"?new[]{new Test("CastleStart","Tools/Adventure QA/Smoke Test Opening Wall Jump Reserve Witness","OPENING WALL JUMP RESERVE WITNESS SMOKE TEST",100)}:Get("Mode")=="legacy-movement-camera-witness"?new[]{new Test("CastleStart","Tools/Adventure QA/Smoke Test Legacy Movement Camera Witness","LEGACY MOVEMENT CAMERA WITNESS SMOKE TEST",65)}:Get("Mode")=="first-stack-real-witness"?new[]{new Test("Castle3","Tools/Adventure QA/Smoke Test First Stack Real Sword Witness","FIRST STACK REAL SWORD WITNESS SMOKE TEST",230)}:Get("Mode")=="legacy-final-liveness"?new[]{new Test("CastleStart","Tools/Adventure QA/Smoke Test Original Cracked Wall Sword Hits","LEGACY CRACKED WALL SMOKE TEST",75),new Test("Castle2","Tools/Adventure QA/Smoke Test Original Lower Damage Liquid","LEGACY LOWER HAZARD SMOKE TEST",65)}.Concat(new[]{new Test("Castle4","Tools/Scene Map/Smoke Test Signal Tower Dash","Signal Tower smoke test",180),new Test("Castle5","Tools/Room Design/Smoke Test Jellyworks Recovery","JELLYWORKS RECOVERY SMOKE TEST",100),new Test("Castle5","Tools/Opening Chapter/Smoke Test Sky Archive","Sky Archive smoke test",100),new Test("Castle7","Tools/Room Design/Smoke Test Original Intake","Syrupworks smoke test",160),new Test("Castle7","Tools/Room Design/Smoke Test Expanded Intake","EXPANDED INTAKE SMOKE TEST",280)}.Concat(Siege.Take(1)).Concat(Siege.Skip(3).Take(1)).Concat(Siege.Skip(5).Take(1)).ToArray()).Concat(new[]{new Test("Castle2","Tools/Adventure QA/Smoke Test Legacy Swimming Surface","LEGACY SWIMMING SURFACE SMOKE TEST",65),new Test("Castle3","Tools/Adventure QA/Smoke Test First Stack Textured Secret","FIRST STACK TEXTURED SECRET SMOKE TEST",65),new Test("Castle3","Tools/Opening Chapter/Smoke Test First Stack Progression","First Stack progression smoke test",100),new Test("Castle5","Tools/Opening Chapter/Smoke Test Sky Archive","Sky Archive smoke test",100)}).Concat(new[]{new Test("CastleStart","Tools/Adventure QA/Smoke Test Crossroads Primary Door Arrival","CROSSROADS PRIMARY ARRIVAL SMOKE TEST",90),new Test("Castle2","Tools/Room Design/Smoke Test Crossroads Recovery","CROSSROADS RECOVERY SMOKE TEST",110)}).Concat(Core).ToArray():Get("Mode")=="arrivals-remaining-legacy"?ArrivalVisualCases("remaining-legacy"):Get("Mode")=="legacy-hazard-wall"?new[]{new Test("CastleStart","Tools/Adventure QA/Smoke Test Original Cracked Wall Sword Hits","LEGACY CRACKED WALL SMOKE TEST",75),new Test("Castle2","Tools/Adventure QA/Smoke Test Original Lower Damage Liquid","LEGACY LOWER HAZARD SMOKE TEST",65)}:Get("Mode")=="legacy-last-four"?new[]{new Test("Castle4","Tools/Scene Map/Smoke Test Signal Tower Dash","Signal Tower smoke test",180),new Test("Castle5","Tools/Room Design/Smoke Test Jellyworks Recovery","JELLYWORKS RECOVERY SMOKE TEST",100),new Test("Castle5","Tools/Opening Chapter/Smoke Test Sky Archive","Sky Archive smoke test",100),new Test("Castle7","Tools/Room Design/Smoke Test Original Intake","Syrupworks smoke test",160),new Test("Castle7","Tools/Room Design/Smoke Test Expanded Intake","EXPANDED INTAKE SMOKE TEST",280)}.Concat(Siege.Take(1)).Concat(Siege.Skip(3).Take(1)).Concat(Siege.Skip(5).Take(1)).ToArray():Get("Mode")=="arrivals-legacy-surfaces"?ArrivalVisualCases("legacy-surfaces"):Get("Mode")=="legacy-surface-live"?new[]{new Test("Castle2","Tools/Adventure QA/Smoke Test Legacy Swimming Surface","LEGACY SWIMMING SURFACE SMOKE TEST",65),new Test("Castle3","Tools/Adventure QA/Smoke Test First Stack Textured Secret","FIRST STACK TEXTURED SECRET SMOKE TEST",65),new Test("Castle3","Tools/Opening Chapter/Smoke Test First Stack Progression","First Stack progression smoke test",100),new Test("Castle5","Tools/Opening Chapter/Smoke Test Sky Archive","Sky Archive smoke test",100)}:Get("Mode")=="arrivals-opening-original"?ArrivalVisualCases("opening-original"):Get("Mode")=="primary-door"?new[]{new Test("CastleStart","Tools/Adventure QA/Smoke Test Crossroads Primary Door Arrival","CROSSROADS PRIMARY ARRIVAL SMOKE TEST",90),new Test("Castle2","Tools/Room Design/Smoke Test Crossroads Recovery","CROSSROADS RECOVERY SMOKE TEST",110)}:Get("Mode")=="garrison-polish"?OpeningNarrative.Take(2).Concat(Core).ToArray():Get("Mode")=="arrivals-composition"?ArrivalVisualCases("composition"):Get("Mode")=="arrivals-garrison-original"?ArrivalVisualCases("garrison-original"):Get("Mode")=="arrivals-export"?ArrivalVisualCases("export"):Get("Mode")=="arrivals-siege"?ArrivalVisualCases("siege"):Get("Mode")=="arrivals-all"?ArrivalVisualCases("all"):Get("Mode")=="arrivals-all-tail"?ArrivalVisualCases("all").Skip(10).ToArray():Get("Mode")=="checkpoint-toast"?CheckpointToast:Get("Mode")=="recent"?Recent:Get("Mode")=="syrup"?Syrup:Get("Mode")=="decanting-routes"?Syrup.Skip(7).ToArray():Get("Mode")=="switchyard"?Switchyard:Get("Mode")=="harvest"?Harvest.Concat(Switchyard).ToArray():Get("Mode")=="yeast"?Yeast.Concat(Carousel).ToArray():Get("Mode")=="carousel"?Carousel:Get("Mode")=="opening-narrative"?OpeningNarrative:Get("Mode")=="archive"?Archive:Get("Mode")=="siege"?Siege:Get("Mode")=="siege-tail"?Siege.Skip(4).ToArray():Get("Mode")=="export"?Export:Get("Mode")=="export-tail"?Export.Skip(8).ToArray():Get("Mode")=="dropfields"?Dropfields:Get("Mode")=="equalization-low"?EqualizationLowDecks:Get("Mode")=="equalization"?Equalization.Concat(EqualizationLowDecks).ToArray():Get("Mode")=="equalization-wet"?Equalization.Skip(1).ToArray():Get("Mode")=="quiet-acre-enemy-on"?QuietAcreEnemyOn:Get("Mode")=="quiet-acre-rests"?QuietAcreTrenchRests:Get("Mode")=="clean-plate"?CleanPlate:Get("Mode")=="white-cart-road"?WhiteCartRoad:Get("Mode")=="white-cart-adjacent-tail"?OpeningNarrative.Concat(Siege.Take(1)).Concat(new[]{new Test("Castle9","Tools/Room Design/Smoke Test Expanded Freight Depot","EXPANDED FREIGHT DEPOT SMOKE TEST",280)}).Concat(Core).ToArray():Get("Mode")=="white-cart-adjacent"?new[]{new Test("GarrisonWhiteCartRoad","Tools/Adventure QA/Capture Current Room Arrival","ARRIVAL VISUAL GarrisonWhiteCartRoad SMOKE TEST",45)}.Concat(QuietAcre).Concat(OpeningNarrative).Concat(Siege.Take(1)).Concat(new[]{new Test("Castle9","Tools/Room Design/Smoke Test Expanded Freight Depot","EXPANDED FREIGHT DEPOT SMOKE TEST",280)}).Concat(Core).ToArray():Get("Mode")=="east-mill-core-tail"?Core.Skip(1).ToArray():Get("Mode")=="east-mill-adjacent"?new[]{new Test("GarrisonEastMillRoof","Tools/Adventure QA/Capture Current Room Arrival","ARRIVAL VISUAL GarrisonEastMillRoof SMOKE TEST",45)}.Concat(Garrison.Take(4)).Concat(Recent.Take(1)).Concat(Core).ToArray():Get("Mode")=="east-mill"?EastMillRoof:Get("Mode")=="east-mill-routes"?EastMillRoof.Skip(3).ToArray():Get("Mode")=="quiet-acre"?QuietAcre:Get("Mode")=="garrison"?Garrison.Concat(Recent).Concat(QuietAcre).ToArray():Core;
    // Scope the physical/gameplay reruns to the regions modified by the
    // reviewed arrival repair plans; existing tests retain their inputs and assertions.
    static Test[] ArrivalRepairAdjacentCases()=>
        Syrup.Skip(6).Concat(Equalization)
        .Concat(Siege.Skip(3).Take(2))
        .Concat(QuietAcreEnemyOn).Concat(QuietAcre.Skip(1).Take(1)).Concat(Recent).Concat(Garrison.Skip(4))
        .Concat(Dropfields.Skip(8))
        .Concat(Archive.Where((t,i)=>i!=1))
        .Concat(Harvest.Skip(3)).Concat(Switchyard)
        .Concat(Yeast.Skip(1).Take(2)).Concat(Yeast.Skip(7)).Concat(Carousel)
        .Concat(new[]{new Test("Castle5","Tools/Room Design/Smoke Test Jellyworks Recovery","JELLYWORKS RECOVERY SMOKE TEST",100),new Test("Castle5","Tools/Opening Chapter/Smoke Test Sky Archive","Sky Archive smoke test",100)})
        .Concat(Core).GroupBy(t=>t.menu).Select(g=>g.First()).ToArray();
    [MenuItem("Tools/Opening Chapter/Run Isolated Arrival Repair Adjacent First")]
    static void StartArrivalRepairAdjacentFirst()=>Start("arrival-repair-adjacent-first");
    [MenuItem("Tools/Opening Chapter/Run Isolated Arrival Repair Adjacent Middle")]
    static void StartArrivalRepairAdjacentMiddle()=>Start("arrival-repair-adjacent-middle");
    [MenuItem("Tools/Opening Chapter/Run Isolated Arrival Repair Adjacent Tail")]
    static void StartArrivalRepairAdjacentTail()=>Start("arrival-repair-adjacent-tail");
    static Test[] SelectedLiveArrivalCases(){return File.ReadAllLines("Docs/ArrivalWrongStartRetest.txt").Where(l=>!string.IsNullOrWhiteSpace(l)&&l.Contains("|")).Distinct().GroupBy(l=>l.Split('|')[0]).OrderBy(g=>g.Key,StringComparer.Ordinal).Select(g=>new Test(g.Key,"Tools/Opening Chapter/Smoke Test Live Arrival Candidate Audit","LIVE ARRIVAL CANDIDATE AUDIT EXECUTION",g.Count()*18+30)).ToArray();}
    static bool Active=>Get("Stage")!="";
    static string ScenePath(Test t)=>"Assets/Scenes/"+t.scene+".unity";

    [MenuItem("Tools/Enemy Animation/Run Release Pogo and Intake Retests")]
    static void StartReleasePogoIntake()=>Start("release-pogo-intake");
    [MenuItem("Tools/Enemy Animation/Run Release Pruned Checkpoint Route Regression")]
    static void StartReleasePruned()=>Start("release-pruned-routes");
    [MenuItem("Tools/Enemy Animation/Run Release Railhead Retest")]
    static void StartReleaseRailhead()=>Start("release-railhead");
    [MenuItem("Tools/Enemy Animation/Run Release Story Retests")]
    static void StartReleaseStoryTail()=>Start("release-story-tail");
    [MenuItem("Tools/Enemy Animation/Run Release Story and Endings Regression")]
    static void StartReleaseStory()=>Start("release-story");
    [MenuItem("Tools/Enemy Animation/Run Release Traversal and Hazard Regression")]
    static void StartReleaseTraversal()=>Start("release-traversal");
    [MenuItem("Tools/Adventure QA/Run Isolated Core Regression Suite")]
    static void StartCore()=>Start("core");
    [MenuItem("Tools/Adventure QA/Run Isolated Bell Foundry Regression Suite")]
    static void StartRecent()=>Start("recent");
    [MenuItem("Tools/Adventure QA/Run Isolated Syrupworks Regression Suite")]
    static void StartSyrup()=>Start("syrup"); [MenuItem("Tools/Adventure QA/Run Isolated Robin Swim Reservoir Regression")] static void StartRobinSwimReservoir()=>Start("robin-swim-reservoir"); [MenuItem("Tools/Enemy Animation/Retry Robin Reservoir Wet Route")] static void StartRobinSwimWetOnly()=>Start("robin-swim-wet-only");
    [MenuItem("Tools/Adventure QA/Run Isolated Decanting Routes Regression")]
    static void StartDecantingRoutes()=>Start("decanting-routes");
    [MenuItem("Tools/Adventure QA/Run Isolated Switchyard Regression Suite")]
    static void StartSwitchyard()=>Start("switchyard");
    [MenuItem("Tools/Adventure QA/Run Isolated Harvestworks Regression Suite")]
    static void StartHarvest()=>Start("harvest");
    [MenuItem("Tools/Adventure QA/Run Isolated Yeast Warrens Regression Suite")]
    static void StartYeast()=>Start("yeast");
    [MenuItem("Tools/Adventure QA/Run Isolated Carousel Regression Suite")]
    static void StartCarousel()=>Start("carousel");
    [MenuItem("Tools/Adventure QA/Run Isolated Opening Narrative Regression Suite")]
    static void StartOpeningNarrative()=>Start("opening-narrative");
    [MenuItem("Tools/Adventure QA/Run Isolated Waffle Archive Regression Suite")]
    static void StartArchive()=>Start("archive");
    [MenuItem("Tools/Adventure QA/Run Isolated Quiet Acre Regression Suite")]
    static void StartQuietAcre()=>Start("quiet-acre");
    [MenuItem("Tools/Adventure QA/Run Isolated Garrison Regression Suite")]
    static void StartGarrison()=>Start("garrison");
    [MenuItem("Tools/Adventure QA/Run Isolated Pancake Dropfields Regression Suite")]
    static void StartDropfields()=>Start("dropfields");
    [MenuItem("Tools/Adventure QA/Run Isolated Checkpoint Toast Regression")]
    static void StartCheckpointToast()=>Start("checkpoint-toast");
    [MenuItem("Tools/Adventure QA/Run Isolated Equalization Regression Suite")]
    static void StartEqualization()=>Start("equalization");
    [MenuItem("Tools/Adventure QA/Run Isolated Equalization Wet and Recovery")]
    static void StartEqualizationWet()=>Start("equalization-wet");
    [MenuItem("Tools/Adventure QA/Run Isolated Equalization Low Tank Recovery")]
    static void StartEqualizationLow()=>Start("equalization-low");
    [MenuItem("Tools/Adventure QA/Run Isolated Quiet Acre Enemy-On Regression")]
    static void StartQuietAcreEnemyOn()=>Start("quiet-acre-enemy-on");
    [MenuItem("Tools/Adventure QA/Run Isolated Quiet Acre Trench Rest Regression")]
    static void StartQuietAcreTrenchRests()=>Start("quiet-acre-rests");
    [MenuItem("Tools/Adventure QA/Run Isolated Export Gate Regression Suite")]
    static void StartExport()=>Start("export");
    [MenuItem("Tools/Adventure QA/Resume Isolated Export Tests at Kit Waited")]
    static void StartExportTail()=>Start("export-tail");
    [MenuItem("Tools/Adventure QA/Run Isolated Crossroads Primary Door")]
    static void StartPrimaryDoor()=>Start("primary-door");
    [MenuItem("Tools/Adventure QA/Run Isolated Garrison Refuge Regression")]
    static void StartGarrisonPolish()=>Start("garrison-polish");
    [MenuItem("Tools/Adventure QA/Capture Corrected Arrival Compositions")]
    static void StartCompositionArrivals()=>Start("arrivals-composition");
    [MenuItem("Tools/Adventure QA/Capture Remaining Legacy Arrival Review")]
    static void StartRemainingLegacyArrivals()=>Start("arrivals-remaining-legacy");
    [MenuItem("Tools/Adventure QA/Run Isolated Legacy Movement Camera Witness")]
    static void StartMovementCameraWitness()=>Start("legacy-movement-camera-witness");
    [MenuItem("Tools/Adventure QA/Run Isolated First Stack Rest Retry Witness")]
    static void StartFirstStackRetry()=>Start("first-stack-rest-retry");
    [MenuItem("Tools/Opening Chapter/Run Isolated Coin and Activation Checks")]
    static void StartFeedbackFirst(){if(PlaytestFeedbackSmokeTest.ConfigureOriginalTexture())Start("feedback-first");}
    [MenuItem("Tools/Opening Chapter/Run Isolated Feedback Safe Rest Checks")]
    static void StartFeedbackRests(){if(PlaytestFeedbackSmokeTest.ConfigureOriginalTexture())Start("feedback-rests");}
    [MenuItem("Tools/Opening Chapter/Run Isolated Uniform Door Controls")]
    static void StartDoorControls()=>Start("door-controls");
    [MenuItem("Tools/Opening Chapter/Run Isolated Later Double Jump Reward")]
    static void StartLaterDoubleJump()=>Start("later-double-jump");
    [MenuItem("Tools/Opening Chapter/Run Isolated Legacy Door and Core Regression")]
    static void StartFeedbackDoorCore()=>Start("feedback-door-core");
    [MenuItem("Tools/Opening Chapter/Run Isolated Hub Safety Tail")]
    static void StartHubSafetyTail()=>Start("hub-safety-tail");
    [MenuItem("Tools/Opening Chapter/Run Isolated Eight Remaining Peaceful Hubs")]
    static void StartEightRemainingPeacefulHubs()=>Start("peaceful-remaining");
    [MenuItem("Tools/Opening Chapter/Run Isolated Remaining Hub Adjacent Tail")]
    static void StartRemainingHubAdjacentTail()=>Start("peaceful-remaining-adjacent-tail");
    [MenuItem("Tools/Opening Chapter/Run Isolated Eight Hub Adjacent and Core")]
    static void StartEightHubAdjacent()=>Start("peaceful-remaining-adjacent");
    [MenuItem("Tools/Opening Chapter/Run Isolated Live Arrival Wrong Start Retest")]
    static void StartLiveArrivalWrongStartRetest()=>Start("live-arrival-retest");
    [MenuItem("Tools/Opening Chapter/Run Isolated Live Arrival Candidate Audit")]
    static void StartLiveArrivalCandidateAudit()=>Start("live-arrival-candidates");
    [MenuItem("Tools/Opening Chapter/Run Isolated Four Peaceful Hubs")]
    static void StartFourPeacefulHubs()=>Start("peaceful-batch-one");
    [MenuItem("Tools/Opening Chapter/Run Isolated Four Hub Adjacent and Core")]
    static void StartFourHubAdjacent()=>Start("peaceful-batch-one-adjacent");
    [MenuItem("Tools/Opening Chapter/Run Isolated Neutral Station Hub")]
    static void StartNeutralHub()=>Start("neutral-hub");
    [MenuItem("Tools/Opening Chapter/Run Isolated Neutral Hub Adjacent and Core")]
    static void StartNeutralHubAdjacent()=>Start("neutral-hub-adjacent");
    [MenuItem("Tools/Opening Chapter/Run Isolated Environmental Recovery Suite")]
    static void StartEnvironmentalRecovery()=>Start("environment-recovery");
    [MenuItem("Tools/Opening Chapter/Run Isolated Boundary Pilot Suite")]
    static void StartBoundaryPilot()=>Start("boundary-pilot");
    [MenuItem("Tools/Adventure QA/Run Isolated Opening Pacing Final Regression")]
    static void StartOpeningPacingFinal()=>Start("opening-pacing-final");
    [MenuItem("Tools/Adventure QA/Run Isolated Opening Wall Jump Reserve Witness")]
    static void StartOpeningWallReserve()=>Start("opening-wall-reserve");
    [MenuItem("Tools/Adventure QA/Run Isolated First Stack Real Sword Witness")]
    static void StartFirstStackReal()=>Start("first-stack-real-witness");
    [MenuItem("Tools/Adventure QA/Run Isolated Final Legacy Gameplay and Core")]
    static void StartLegacyFinal()=>Start("legacy-final-liveness");
    [MenuItem("Tools/Adventure QA/Run Isolated Legacy Hazard and Wall")]
    static void StartLegacyHazardWall()=>Start("legacy-hazard-wall");
    [MenuItem("Tools/Adventure QA/Run Isolated Remaining Legacy Gameplay")]
    static void StartRemainingLegacyLive()=>Start("legacy-last-four");
    [MenuItem("Tools/Adventure QA/Capture Legacy Surface Arrival Review")]
    static void StartLegacySurfaceArrivals()=>Start("arrivals-legacy-surfaces");
    [MenuItem("Tools/Adventure QA/Run Isolated Legacy Surface Gameplay")]
    static void StartLegacySurfaceLive()=>Start("legacy-surface-live");
    [MenuItem("Tools/Adventure QA/Capture Original Legacy Opening Arrivals")]
    static void StartLegacyOpeningArrivals()=>Start("arrivals-opening-original");
    [MenuItem("Tools/Adventure QA/Capture Original Garrison Arrival")]
    static void StartOriginalGarrisonArrival()=>Start("arrivals-garrison-original");
    [MenuItem("Tools/Adventure QA/Capture Isolated Export Arrivals")]
    static void StartExportArrivals()=>Start("arrivals-export");
    [MenuItem("Tools/Adventure QA/Capture Isolated Siege Arrivals")]
    static void StartSiegeArrivals()=>Start("arrivals-siege");
    [MenuItem("Tools/Adventure QA/Resume All Campaign Arrivals at Castle Crossroads")]
    static void ResumeAllArrivals()=>Start("arrivals-all-tail");
    [MenuItem("Tools/Adventure QA/Capture All Campaign Arrivals")]
    static void StartAllArrivals()=>Start("arrivals-all");
    [MenuItem("Tools/Adventure QA/Run Isolated Siege Castle Regression Suite")]
    static void StartSiege()=>Start("siege");
    [MenuItem("Tools/Adventure QA/Resume Isolated Siege Tests at Aqueduct Drain")]
    static void StartSiegeTail()=>Start("siege-tail");
    [MenuItem("Tools/Adventure QA/Run Isolated Clean Plate Regression Suite")]
    static void StartCleanPlate()=>Start("clean-plate");
    [MenuItem("Tools/Adventure QA/Resume Isolated White Cart Tests at Opening Employer")]
    static void StartWhiteCartAdjacentTail()=>Start("white-cart-adjacent-tail");
    [MenuItem("Tools/Adventure QA/Run Isolated White Cart Adjacent and Core Regression Suite")]
    static void StartWhiteCartAdjacent()=>Start("white-cart-adjacent");
    [MenuItem("Tools/Adventure QA/Run Isolated White Cart Road Regression Suite")]
    static void StartWhiteCartRoad()=>Start("white-cart-road");
    [MenuItem("Tools/Adventure QA/Resume Isolated East Mill Tests at Lower Flour Road")]
    static void StartEastMillRoutes()=>Start("east-mill-routes");
    [MenuItem("Tools/Adventure QA/Resume Isolated East Mill Tests at World Map")]
    static void StartEastMillCoreTail()=>Start("east-mill-core-tail");
    [MenuItem("Tools/Adventure QA/Run Isolated East Mill Adjacent and Core Regression Suite")]
    static void StartEastMillAdjacent()=>Start("east-mill-adjacent");
    [MenuItem("Tools/Draft 3 Opening/Run Isolated Core Checks")]
    static void StartDraft3Core()=>Start("core");
    [MenuItem("Tools/Draft 3 Opening/Run Isolated Pip Source")]
    static void StartDraft3Pip()=>Start("draft3-pip");
    [MenuItem("Tools/Draft 3 Opening/Run Strict Pip Locations")]
    static void StartStrictPipLocations()=>Start("draft3-pip-locations");
    [MenuItem("Tools/Draft 3 Opening/Run Later Agnes Physical Source")]
    static void StartLaterAgnesSource()=>Start("draft3-agnes-later");
    [MenuItem("Tools/Draft 3 Opening/Run Isolated Agnes Source")]
    static void StartDraft3Agnes()=>Start("draft3-agnes");
    [MenuItem("Tools/Adventure QA/Run Isolated Draft 3 Civil Interval")]
    static void StartDraft3Civil()=>Start("draft3-civil-interval");
    [MenuItem("Tools/Adventure QA/Run Isolated Draft 3 Collector and Wage")]
    static void StartDraft3Collector()=>Start("draft3-collector-wage");
    [MenuItem("Tools/Adventure QA/Run Isolated Draft 3 Brindle and Bess")]
    static void StartDraft3Brindle()=>Start("draft3-brindle-bess");
    [MenuItem("Tools/Adventure QA/Run Isolated East Mill Roof Regression Suite")]
    static void StartEastMill()=>Start("east-mill");
    [MenuItem("Tools/Adventure QA/Cancel Running Regression Suite")]
    static void Cancel(){if(Active)Abort("Cancelled by editor operator");else Debug.Log("No adventure regression suite running.");}
    static void Start(string mode)
    {
        if(Active||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorSceneManager.playModeStartScene!=null||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||string.IsNullOrEmpty(SceneManager.GetActiveScene().path))
        {Debug.LogWarning("Start the suite with one saved Edit Mode scene and no Play Mode scene override.");return;}
        Set("Mode",mode);if(Tests.Any(t=>AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath(t))==null)){Debug.LogError("Regression suite scene asset missing.");return;}
        Set("Original",SceneManager.GetActiveScene().path);Set("RunId",DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+mode+"-"+Guid.NewGuid().ToString("N").Substring(0,6));
        Set("SaveRoot",Path.Combine(Path.GetTempPath(),"BreakfastWar-QA-"+Guid.NewGuid().ToString("N")));Set("Results","");Set("Failure","");Set("CaseFailures","");Index=0;
        Set("Stage","prepare");Debug.Log("ADVENTURE SUITE STARTED: "+mode+", "+Tests.Length+" independent fresh Play Mode tests, real slots redirected to a unique temporary root.");
    }
    static void Tick()
    {
        if(!Active||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try
        {
            var stage=Get("Stage");var now=EditorApplication.timeSinceStartup;
            if(stage=="abort") { if(!EditorApplication.isPlayingOrWillChangePlaymode)Finish(false);return; }
            if(Index>=Tests.Length){if(Get("CaseFailures")!="")Set("Failure",Get("CaseFailures"));Finish(Get("CaseFailures")=="");return;}
            Test t=Tests[Index];
            if(stage=="prepare")
            {
                if(EditorApplication.isPlayingOrWillChangePlaymode)return;
                if(SceneManager.GetActiveScene().isDirty){Abort("Unexpected unsaved scene; refusing to replace it.");return;}
                EditorSceneManager.OpenScene(ScenePath(t),OpenSceneMode.Single);
                Set("Stage","enter");Deadline=now+90;
                Debug.Log($"ADVENTURE SUITE {Index+1}/{Tests.Length}: {t.result} (fresh {t.scene})");EditorApplication.EnterPlaymode();return;
            }
            if(stage=="enter")
            {
                if(now>Deadline){Abort("Play Mode entry timed out: "+t.result);return;}
                if(!EditorApplication.isPlaying||SceneManager.GetActiveScene().name!=t.scene||UnityEngine.Object.FindAnyObjectByType<GameMaster>()==null)return;
                if(PlayerSaveSystem.HasActiveSlot||!string.Equals(PlayerSaveSystem.SaveDirectoryPath,Get("SaveRoot"),StringComparison.Ordinal)){Abort("Isolation guard refused to start "+t.result);return;}
                Set("Stage","ready");Deadline=now+1.2;return;
            }
            if(stage=="ready")
            {
                if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot){Abort("Play Mode or no-slot isolation lost before "+t.result);return;}
                if(now<Deadline)return;Set("Stage","run");Deadline=now+t.seconds;
                if(!EditorApplication.ExecuteMenuItem(t.menu))Abort("Could not invoke "+t.menu);return;
            }
            if(stage=="run")
            {
                if((EditorApplication.isPlaying&&PlayerSaveSystem.HasActiveSlot)||now>Deadline){Abort("Isolation lost or timed out: "+t.result);return;}
                if(!EditorApplication.isPlayingOrWillChangePlaymode){Abort("Play Mode exited without the expected result: "+t.result);return;}
            }
            else if(stage=="case-failed")
            {
                if(EditorApplication.isPlayingOrWillChangePlaymode){if(now>Deadline)Abort("Failed test did not leave Play Mode: "+t.result);return;}
                Set("Results",Get("Results")+"- FAIL: "+t.result+" ("+t.scene+")\n"+Get("Failure")+"\n");
                Set("CaseFailures",Get("CaseFailures")+t.result+"; ");Set("Failure","");
                Index++;Set("Stage","prepare");
            }
            else if(stage=="pass")
            {
                if(EditorApplication.isPlayingOrWillChangePlaymode){if(now>Deadline)Abort("Passed test did not leave Play Mode: "+t.result);return;}
                Set("Results",Get("Results")+"- PASS: "+t.result+" ("+t.scene+")\n");Index++;Set("Stage","prepare");
            }
        }
        catch(Exception ex){Abort("Suite coordinator exception: "+ex.Message);}
    }
    static void OnLog(string condition,string stack,LogType type)
    {
        if(!Active||Get("Stage")!="run"||Index>=Tests.Length)return;
        string expected=Tests[Index].result;
        if(type==LogType.Log&&condition.StartsWith(expected+" PASSED",StringComparison.Ordinal)){Set("Stage","pass");Deadline=EditorApplication.timeSinceStartup+55;}
        else if((type==LogType.Error||type==LogType.Exception)&&condition.StartsWith(expected+" FAILED",StringComparison.Ordinal))
        {
            // Only opt-in regression groups can continue after an explicit
            // case failure. Each later case starts in a fresh Play Mode.
            // Loss of save isolation, unknown exits, cancellation or timeout
            // still aborts the entire suite; failure is never counted as pass.
            Set("Failure",condition);
            bool collect=(Get("Mode").StartsWith("arrival-repair-adjacent",StringComparison.Ordinal)||Get("Mode").StartsWith("release-",StringComparison.Ordinal))&&
                EditorApplication.isPlaying&&!PlayerSaveSystem.HasActiveSlot&&
                string.Equals(PlayerSaveSystem.SaveDirectoryPath,Get("SaveRoot"),StringComparison.Ordinal);
            Set("Stage",collect?"case-failed":"abort");
            Deadline=EditorApplication.timeSinceStartup+55;
            EditorApplication.delayCall+=()=>{if(EditorApplication.isPlaying)EditorApplication.ExitPlaymode();};
        }
    }
    static void Abort(string reason)
    {
        Set("Failure",reason);Set("Stage","abort");if(EditorApplication.isPlayingOrWillChangePlaymode)EditorApplication.ExitPlaymode();
    }
    static void Finish(bool passed)
    {
        string mode=Get("Mode"),original=Get("Original"),runId=Get("RunId"),results=Get("Results"),reason=Get("Failure"),root=Get("SaveRoot");
        if(Directory.Exists(root)&&Directory.GetFiles(root,"*",SearchOption.AllDirectories).Length>0){passed=false;reason+="; Unexpected test writes were contained in the isolated temp save root.";}
        Set("Stage","");Set("SaveRoot","");
        if(!SceneManager.GetActiveScene().isDirty&&!string.IsNullOrEmpty(original))EditorSceneManager.OpenScene(original,OpenSceneMode.Single);
        int passCount=results.Split('\n').Count(line=>line.StartsWith("- PASS: ",StringComparison.Ordinal));string report="# Adventure regression suite - "+runId+"\n\n"+(passed?"PASS":"FAILED / CANCELLED")+": "+passCount+" of "+Tests.Length+" explicit live tests passed.\n\n"+results+(passed?"":"\nFailure: "+reason+"\n")+"\nEvery test starts in its own Play Mode with no active slot; the save root is redirected for the duration. These are documented isolated fixtures. A mode explicitly named enemy-on exercises actual combat and natural retries; arrival visual modes capture direct-scene fixtures. None certifies a full human campaign playthrough.\n";
        string reportPath=Path.Combine("Docs","QA-Suite-"+runId+".md");
        try{Directory.CreateDirectory("Docs");File.WriteAllText(reportPath,report);}catch(Exception e){Debug.LogError("Unable to save regression suite report: "+e.Message);}
        if(passed)Debug.Log("ADVENTURE SUITE PASSED: "+mode+" "+Index+"/"+Tests.Length+" explicit live tests. "+reportPath);else Debug.LogError("ADVENTURE SUITE FAILED: "+reason+". "+reportPath);
    }
}
#endif
