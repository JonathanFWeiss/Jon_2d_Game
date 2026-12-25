#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public static class SceneMapSmokeTest
{
    private static Keyboard keyboard;
    private static Gamepad gamepad;
    private static int step, remainingEvidencePages;
    private static double next;
    private static bool running;
    private static string startingRegion, nextRegion;

    [MenuItem("Tools/Scene Map/Smoke Test World Map")]
    private static void StartTest()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot || running ||
            UnityEngine.Object.FindAnyObjectByType<GameMaster>() == null)
        {
            Debug.LogWarning("Start a gameplay scene directly without an active save slot.");
            return;
        }
        running = true;
        step = 0;
        next = EditorApplication.timeSinceStartup + 1.8;
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += OnPlayModeChange;
    }

    private static void Tick()
    {
        if (EditorApplication.timeSinceStartup < next) return;
        try
        {
            if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot)
                throw new InvalidOperationException("Test must remain isolated.");
            var document = UnityEngine.Object.FindAnyObjectByType<UIDocument>();
            var overlay = document?.rootVisualElement.Q<VisualElement>("SceneMapOverlay");
            switch (step++)
            {
                case 0:
                    keyboard = InputSystem.AddDevice<Keyboard>("StickmanMapTestKeyboard");
                    step = -1;
                    Wait(0.45);
                    break;
                case -1:
                    step = 1;
                    var graph = SceneMapDataLoader.Load();
                    var reachable=graph.GetReachableSceneNames();
                    var campaign=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>System.IO.Path.GetFileNameWithoutExtension(s.path)).Where(n=>n!="MainMenu"&&n!="SampleScene"&&n!="Mario1-1"&&n!="AllTheMechanics").ToArray();
                    Check(reachable.Count==campaign.Length&&campaign.All(n=>reachable.Contains(n)),"All enabled campaign rooms are reachable ("+reachable.Count+")");
                    Check(graph.Connections.Count>=158&&graph.Connections.All(c=>reachable.Contains(c.fromScene)&&reachable.Contains(c.toScene)),"All directed links have reachable endpoints and preserve the 60-room minimum");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==SyrupworksDecanter.PassageItem)==2,"Two earned Decanter return directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==SyrupEqualizationChamber.PassageItem)==2&&graph.Connections.Any(c=>c.fromScene=="SyrupworksDecantingGallery"&&c.toScene=="SyrupworksEqualizationHall"&&c.requiredInventoryItem=="SyrupDecanterBasinFilled"),"Two earned Equalization return directions and actual prior basin branch");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==WindGustField.PassageItem)==2,"Two earned Airmail ridge return directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==PalimpsestShutter.PassageItem)==2,"Two earned Palimpsest return directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==CultureNurseryProgress.PassageItem)==3&&graph.Connections.Any(c=>c.fromScene=="YeastCultureNursery"&&c.toScene=="YeastProofingCarousel"&&c.requiredInventoryItem==CultureNurseryProgress.PassageItem),"Two earned nursery root hatch directions and Carousel entrance");Check(graph.Connections.Count(c=>c.requiredInventoryItem=="YeastCarouselReturn")==2,"Two separately earned Carousel return directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==YeastChimneyProgress.PassageItem)==2,"Two earned chimney summit return directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==GarrisonBellwright.PassageItem)==2,"Two earned Bellwright return directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==RoofworksDrawbridge.PassageItem)==3,"Roofworks reciprocal shortcut and Bell Foundry entrance");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==ArchiveRedactor.PassageItem)==3,"Two earned Redactor return directions and Palimpsest entrance");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==HarvestReclaimer.PassageItem)==2,"Two earned Reclaimer return directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==CastleAqueductDrain.PassageItem)==2,"Two earned aqueduct outlet return directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==TetherSpireProgress.PassageItem)==3,"Two Tether return directions and Airmail entrance");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==YeastSporeHollowsProgress.VentPermit)==3,"Two earned Spore Hollows shortcut directions and Chimneys entrance");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==SourdoughKeeper.PassageItem)==2,"Two earned Starter Vault passage directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==GarrisonCisternProgress.SluicePassage)==3,"Barracks sluice opens its reciprocal route and Roofworks entrance");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==ArchiveIndexMarker.PassageItem)==2,"Two earned Archive index corridor directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==SwimmingFlowField.PassageItem)==3,"Two reservoir return directions and Decanting entrance");
                    Check(ExportYardDecision.Items.All(item=>graph.Connections.Count(c=>c.requiredInventoryItem==item)==1),"Three individually exclusive outcome gates");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==ExportRescueBank.BankThreeItem)==4&&graph.Connections.Any(c=>c.fromScene=="ExportHighChain"&&c.toScene=="ExportLastDispatchViaduct"&&c.requiredInventoryItem==ExportRescueBank.BankThreeItem),"Four earned yard, Quill stair and optional Viaduct directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==ViaductInspectionScanner.ReturnItem)==2,"Two earned Last Dispatch return directions");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==AshenScaffoldDeck.ReturnItem)==2&&graph.Connections.Any(c=>c.fromScene=="Castle4"&&c.toScene=="CastleAshenParapets"&&c.requiredInventoryItem==MillhandPullSwitch.AbilityItemName),"Two earned Ashen Parapets directions and separate Millhand entrance");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==RailSwitchyardSignal.ReturnItem)==2&&graph.Connections.Any(c=>c.fromScene=="HarvestServiceOutlet"&&c.toScene=="HarvestRailSwitchyard"&&c.requiredInventoryItem==HarvestMachineControl.CutoffItem),"Two earned Rail Switchyard return directions and separate master cutoff entrance");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==ExportRescueBank.BankTwoItem)==1,"One Bank II secured route");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==ExportRescueBank.BankOneItem)==1,"One Bank I secured route");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==ExportRescueBank.DiversionItem)==1,"One earned yard diversion gate");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==KitchenVisitState.PassageItem)==1,"One earned kitchen passage gate");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==HarvestMachineControl.FreightWatchKey)==1,"One earned freight watch gate");
                    Check(graph.Connections.Count(c => c.requiredInventoryItem == "DashPickup") == 4, "Four dash-gated routes including aqueduct entrance");
                    Check(graph.Connections.Count(c => c.requiredInventoryItem == FreightPermitTerminal.PermitItemName) == 3, "Three permit-gated routes");
                    Check(graph.Connections.Count(c => c.requiredInventoryItem == TransitSealPickup.ItemName) == 1, "One transit-seal route");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==SyrupworksSluiceControl.SluiceItemName)==4,"Four sluice-gated directions including reservoir branch");
                    Check(WorldRegionCatalog.AvailableRegions(graph).Count==8,"Eight reachable world regions");
                    Check(WorldRegionCatalog.GetRegionGraph(graph,WorldRegionCatalog.Garrison).GetReachableSceneNames().ToHashSet().SetEquals(new[]{"Castle6","CastleMillAnnex","CastleGarrisonBattlements","GarrisonFloodedBarracks","GarrisonRoofworks","GarrisonBellFoundry","GarrisonQuietAcre","GarrisonEastMillRoof"})&&WorldRegionCatalog.RegionFor("Castle7")==WorldRegionCatalog.Syrupworks,"Eight specific visible Garrison rooms, White Cart concealed, distinct legacy Intake region");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem=="BrindleRoofReturn")==2&&graph.Connections.Any(c=>c.fromScene=="CastleMillAnnex"&&c.toScene=="GarrisonEastMillRoof"&&c.requiredInventoryItem==MillhandPullSwitch.AbilityItemName),"Two earned Brindle roof return directions and separate Millhand entrance");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem=="QuietAcreReturnPermit")==2&&graph.Connections.Any(c=>c.fromScene=="CastleGarrisonBattlements"&&c.toScene=="GarrisonQuietAcre"&&string.IsNullOrEmpty(c.requiredInventoryItem)),"Two earned Quiet Acre return directions and base ability Battlements entrance");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem=="WhiteCartRoadReturn")==2&&graph.Connections.Any(c=>c.fromScene=="GarrisonQuietAcre"&&c.toScene=="GarrisonWhiteCartRoad"&&c.requiredInventoryItem=="WhiteCartRoadOpen"),"White Cart Road has distinct hidden entry and reciprocal earned depot return");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==HarvestMachineControl.CutoffItem)==2&&graph.Connections.Any(c=>c.fromScene=="HarvestStampingGallery"&&c.toScene=="HarvestServiceOutlet"&&c.requiredInventoryItem==HarvestMachineControl.CutoffItem),"Both actual stamping and switchyard cutoff gates");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==HarvestMachineControl.ShortcutItem)==2,"Two service shortcut gates");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==MarginLensReveal.SeamItem)==4,"Four concealed archive seam directions");
                    Check(!WorldRegionCatalog.GetRegionGraph(graph,"Waffle Archive").GetReachableSceneNames().Contains("ArchiveErasedAnnex"),"Fresh regional map conceals Annex even when later Bindery shortcut exists");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==PressureRegulator.OverrideItemName)==1,"One regulator-gated service route");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==MillhandPullSwitch.AnnexLatchItemName)==1,"One Millhand-gated annex route");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==PlayerData.SecondWindItemName)==1,"One Second Wind gated route");
                    Check(graph.Connections.Count(c=>c.requiredInventoryItem==WindspanReturnControl.PermitItemName)==4,"Four Windspan return permit directions");
                    Check(!PlayerData.HasInventoryItem("DashPickup"), "Fresh playtest lacks dash");
                    var gm = UnityEngine.Object.FindAnyObjectByType<GameMaster>();
                    var field = typeof(GameMaster).GetField("mapAction", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                    var action = (InputAction)field.GetValue(gm);
                    Check(gm.isActiveAndEnabled && action != null, "GameMaster has live map action");
                    Debug.Log("Map input: enabled=" + action.enabled + ", bindings=" + string.Join(",", action.bindings.Select(b => b.effectivePath)) + ", controls=" + string.Join(",", action.controls.Select(c => c.path)));
                    SendKey(true);
                    Wait(0.4);
                    break;
                case 1:
                    Debug.Log($"Map result: key={keyboard.mKey.isPressed}, timeScale={Time.timeScale}, overlay={overlay != null}, documents={UnityEngine.Object.FindObjectsByType<UIDocument>().Length}");
                    Check(overlay != null && Mathf.Approximately(Time.timeScale, 0), "M opens the map and pauses gameplay");
                    var prompt = document?.rootVisualElement.Q<VisualElement>("RoomDoorwayPrompt");
                    Check(prompt == null || prompt.resolvedStyle.display == DisplayStyle.None, "Doorway prompt stays hidden with map open");
                    string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
                    startingRegion=WorldRegionCatalog.RegionFor(sceneName);nextRegion=WorldRegionCatalog.NextRegion(SceneMapDataLoader.Load(),startingRegion);
                    Check(HasRegion(overlay,startingRegion),"Current map displays only its region's rooms and region exits");
                    Check(PlayerData.HasVisitedScene(sceneName), "Current gameplay scene is automatically recorded");
                    Check(overlay.Q<Label>("map-room-"+sceneName).ClassListContains("visited-room"),"Current room has visited style");
                    string unvisitedName=WorldRegionCatalog.GetRegionGraph(SceneMapDataLoader.Load(),startingRegion).GetReachableSceneNames().First(n=>n!=sceneName);
                    Check(overlay.Q<Label>("map-room-"+unvisitedName).ClassListContains("unvisited-room"),"Unvisited room is visibly distinguished");
                    Check(overlay.Query<Label>().ToList().Any(l => l.text.EndsWith("Unlock required")), "Map includes locked route legend");
                    SendKey(false);
                    Debug.Log("World map preview ready for visual inspection; region switch follows in 12 seconds.");
                    Wait(12);
                    break;
                case 2:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Tab));InputSystem.Update();
                    Wait(.4);break;
                case 3:
                    var regionAction=(InputAction)typeof(GameMaster).GetField("mapRegionAction",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(UnityEngine.Object.FindAnyObjectByType<GameMaster>());
                    Debug.Log($"Region diagnostic: Tab={keyboard.tabKey.isPressed}, action={regionAction?.enabled}, controls={string.Join(",",regionAction.controls.Select(c=>c.path))}, info={overlay?.Q<Label>("MapRegionInfo")?.text}, time={Time.timeScale}");
                    Check(overlay!=null&&Time.timeScale==0&&HasRegion(overlay,nextRegion),"Tab switches to the other isolated map without resuming gameplay");
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();
                    Debug.Log("Second region map preview ready.");
                    Wait(12);break;
                case 4: SendKey(true);Wait(.4);break;
                case 5:
                    Check(overlay==null&&Time.timeScale>0,"M closes map and resumes gameplay");
                    SendKey(false);gamepad=InputSystem.AddDevice<Gamepad>("StickmanMapTestGamepad");Wait(.4);break;
                case 6:
                    InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(GamepadButton.Select));InputSystem.Update();Wait(.4);break;
                case 7:
                    Check(overlay!=null&&Time.timeScale==0&&HasRegion(overlay,startingRegion),"Controller Select opens current region map");
                    InputSystem.QueueStateEvent(gamepad,new GamepadState());InputSystem.Update();Wait(.25);break;
                case 8:
                    InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(GamepadButton.LeftShoulder));InputSystem.Update();Wait(.4);break;
                case 9:
                    Check(overlay!=null&&HasRegion(overlay,nextRegion)&&Time.timeScale==0,"Controller LB switches region");
                    InputSystem.QueueStateEvent(gamepad,new GamepadState());InputSystem.Update();Wait(.25);break;
                case 10:
                    InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(GamepadButton.Select));InputSystem.Update();Wait(.4);break;
                case 11:
                    Check(overlay==null&&Time.timeScale>0,"Controller Select closes the map");
                    InputSystem.QueueStateEvent(gamepad,new GamepadState());InputSystem.Update();
                    foreach(var clue in StoryJournal.Entries)StoryJournal.Record(clue.id);
                    remainingEvidencePages=StoryJournalOverlay.PageCount-3;
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.J));InputSystem.Update();Wait(.4);break;
                case 12:
                    var journal=document.rootVisualElement.Q<VisualElement>("StoryJournalOverlay");
                    Check(journal!=null&&journal.Q<VisualElement>("clue-glaze-briefing")!=null&&journal.Q<VisualElement>("clue-sluice-record")==null,"Journal first page is limited to five records");
                    Check(journal.Q<Label>("JournalCurrentLead")?.text == "CURRENT LEAD  •  "+AdventureLead.Current,"Current lead remains visible alongside five evidence rows");
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();Wait(.25);break;
                case 13:
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.Tab));InputSystem.Update();Wait(.4);break;
                case 14:
                    var second=document.rootVisualElement.Q<VisualElement>("StoryJournalOverlay");
                    Check(second!=null&&second.Q<VisualElement>("clue-sluice-record")!=null&&second.Q<VisualElement>("clue-glaze-briefing")==null,"Journal Tab advances to later evidence");
                    InputSystem.QueueStateEvent(keyboard,new KeyboardState());InputSystem.Update();Wait(.25);break;
                case 15:
                    InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(GamepadButton.LeftShoulder));InputSystem.Update();Wait(.4);break;
                case 16:
                    var third=document.rootVisualElement.Q<VisualElement>("StoryJournalOverlay");
                    Check(third!=null&&third.Q<VisualElement>("clue-mill-seed-ledger")!=null,"Journal controller LB advances to third page");
                    InputSystem.QueueStateEvent(gamepad,new GamepadState());InputSystem.Update();Wait(.25);break;
                case 17:
                    InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(GamepadButton.LeftShoulder));InputSystem.Update();Wait(.4);break;
                case 18:
                    if(remainingEvidencePages>0){
                        int pageIndex=StoryJournalOverlay.PageCount-remainingEvidencePages;
                        var extra=document.rootVisualElement.Q<VisualElement>("StoryJournalOverlay");
                        var expected=StoryJournal.Entries[pageIndex*5];
                        Check(extra!=null&&extra.Q<VisualElement>("clue-"+expected.id)!=null,"Journal controller reaches extra evidence page "+(pageIndex+1));
                        remainingEvidencePages--;InputSystem.QueueStateEvent(gamepad,new GamepadState());InputSystem.Update();step=17;Wait(.25);break;
                    }
                    var first=document.rootVisualElement.Q<VisualElement>("StoryJournalOverlay");
                    Check(first!=null&&first.Q<VisualElement>("clue-glaze-briefing")!=null,"Journal controller LB cycles back to first page");
                    Debug.Log("WORLD MAP SMOKE TEST PASSED: region navigation and journal pagination.");
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch (Exception e)
        {
            Debug.LogError("WORLD MAP SMOKE TEST FAILED: " + e);
            Stop();
            EditorApplication.ExitPlaymode();
        }
    }

    private static bool HasRegion(VisualElement overlay,string region)
    {
        if(overlay==null||overlay.Q<Label>("MapRegionInfo")==null)return false;
        var graph=SceneMapDataLoader.Load();var all=graph.GetReachableSceneNames();
        var expected=WorldRegionCatalog.GetRegionGraph(graph,region).GetReachableSceneNames();return all.All(scene=>(overlay.Q<Label>("map-room-"+scene)!=null)==expected.Contains(scene));
    }
    private static void SendKey(bool pressed)
    {
        InputSystem.QueueStateEvent(keyboard, pressed ? new KeyboardState(Key.M) : new KeyboardState());
        InputSystem.Update();
        Debug.Log($"Map key event: requested={pressed}, pressed={keyboard.mKey.isPressed}, enabled={keyboard.enabled}, focused={Application.isFocused}, timeScale={Time.timeScale}");
    }

    private static void Wait(double seconds) => next = EditorApplication.timeSinceStartup + seconds;
    private static void Check(bool valid, string description)
    {
        if (!valid) throw new InvalidOperationException(description);
        Debug.Log("Map test: " + description);
    }
    private static void OnPlayModeChange(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingPlayMode) Stop();
    }
    private static void Stop()
    {
        EditorApplication.update -= Tick;
        EditorApplication.playModeStateChanged -= OnPlayModeChange;
        if (keyboard != null && keyboard.added) InputSystem.RemoveDevice(keyboard);
        keyboard = null;
        if (gamepad != null && gamepad.added) InputSystem.RemoveDevice(gamepad);
        gamepad = null;
        running = false;
    }
}
#endif
