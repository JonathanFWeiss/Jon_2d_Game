#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

// Isolated genuine earned checkpoint continuation: only the two recorded
// empty-slot fixtures are eligible. No state grants, scene warps, or AI changes.
[InitializeOnLoad]
public static class Draft3EarnedAcreQA
{
    const string Prefix="BreakfastWar.Draft3EarnedAcreQA.",RootKey="BreakfastWar.QA.SaveRoot";
    const string Room="GarrisonQuietAcre",Battlements="CastleGarrisonBattlements",Cross="Castle2",Permit="QuietAcreReturnPermit",Clue="quiet-acre-missing-fallen";
    const string SourcePath="Backups/Draft3EarnedContractFixtures-20261226-232835/missed-player-slot-1.json";
    const string SourceDigest="5896BBBDB717CED191AEB078A6247E7749FD04D071B3FA888D28F177BAC80277";
    const string MovementPath="Backups/Draft3EarnedCrossroadsFixture-20261227-003918/player-slot-1.json", MovementDigest="7FAFDA3762A4D36C6F0BE94375920EB6BE5CE3D8B69AF9AE4F6E417ADBD20FFB";
    const string WestReturnPath="Backups/Draft3EarnedAcreReturnFixture-20261227-005900/player-slot-1.json", WestReturnDigest="54A05D3A97C0C5C408017233606B2970D39D8312D103125AF429C9198B1002FC";
    const string WallEarnedPath="Backups/Draft3EarnedWallJumpFixture-20261227-010409/player-slot-1.json", WallEarnedDigest="D1C623534A81BF0C3E151A273B1524FA7F834A3954C319A3358960839B54D060";
    const string DashEarnedPath="Backups/Draft3EarnedCaptainDashFixture-20261227-013839/player-slot-1.json", DashEarnedDigest="2C0F5ACF2F8245F7DA32504D91A68C2822AAE6989E3A92C7B80E06D3FF127847";
    const string AfterDashCrossPath="Backups/Draft3EarnedPostCaptainCrossroadsFixture-20261227-020140/player-slot-1.json", AfterDashCrossDigest="BF494C2EAA303F85450FA61B266A9A12F7B7CC3567BAC4DAD071CCF68A737631";
    const string MillEarnedPath="Backups/Draft3EarnedEastMillRestFixture-20261227-020825/player-slot-1.json", MillEarnedDigest="3FDE5E2F9A25B1FB19B3F22093CAAFBD063152999CC64A243FBFB709D3D6F5E6";
    const string WatchEarnedPath="Backups/Draft3EarnedBessStagedPreWatchFixture-20261227-023250/player-slot-1.json", WatchEarnedDigest="7556BA751E52EE4FBB043044E4406F86DD6C28E9152C41271850B459C5EA33FE";
    const string CourtesyEarnedPath="Backups/Draft3EarnedWatchCourtesyFixture-20261227-023840/player-slot-1.json", CourtesyEarnedDigest="94CA4D1C50355AD0E987345294274495C69561227DCA97F11121ECCF129751F0";
    const string CollectorEarnedPath="Backups/Draft3EarnedCollectorFixture-20261227-024643/player-slot-1.json", CollectorEarnedDigest="9D2DFEE8F278A27BEB02649EDC05A36FCDFF6ED47F7BD6C0EF2F361F0F4E4E47";
    const string WageEarnedPath="Backups/Draft3EarnedKingWageFixture-20261227-025346/player-slot-1.json", WageEarnedDigest="520D11C515279EFA77A418490D3A20042521806D6AB99E6201243E95E1A190E7";
    const string CivilEarnedPath="Backups/Draft3EarnedCivilIntervalFixture-20261227-034613/player-slot-1.json", CivilEarnedDigest="08D3D328F42D6E279DBCB811488E0E3B0535167CC76AD39ED636FE6659FE633E";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> routine;static double next,deadline;
    static string Get(string k)=>SessionState.GetString(Prefix+k,"");
    static void Set(string k,string v)=>SessionState.SetString(Prefix+k,v);
    static bool Active=>Get("Stage")!="";
    static Draft3EarnedAcreQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=PlayState;}
    [MenuItem("Tools/Draft 3 Opening/Run Earned Battlefield Story")]
    static void Start()=>Begin(false);
    [MenuItem("Tools/Draft 3 Opening/Run Earned Wall Jump Return")]
    static void StartMovement()=>Begin(true);
    [MenuItem("Tools/Draft 3 Opening/Run Earned Wall Jump from Acre Rest")]
    static void StartMovementWest()=>Begin(true,true);
    [MenuItem("Tools/Draft 3 Opening/Run Earned Opening Crossing")]
    static void StartForward()=>Begin(true,false,true);
    [MenuItem("Tools/Draft 3 Opening/Run Earned After Captain Return")]
    static void StartDashReturn()=>Begin(true,false,false,true);
    [MenuItem("Tools/Draft 3 Opening/Run Earned East Mill Approach")]
    static void StartEastMill()=>Begin(true,false,false,false,true);
    [MenuItem("Tools/Draft 3 Opening/Run Earned Brindle and Bess")]
    static void StartBrindle()=>Begin(true,false,false,false,false,true);
    [MenuItem("Tools/Draft 3 Opening/Run Earned Watch Courtesy")]
    static void StartWatchCourtesy()=>Begin(true,false,false,false,false,false,1);
    [MenuItem("Tools/Draft 3 Opening/Run Earned Watch Rubbing")]
    static void StartWatchRubbing()=>Begin(true,false,false,false,false,false,2);
    [MenuItem("Tools/Draft 3 Opening/Run Earned Collector Return")]
    static void StartCollector()=>Begin(true,false,false,false,false,false,3);
    [MenuItem("Tools/Draft 3 Opening/Run Earned King Second Wage")]
    static void StartWage()=>Begin(true,false,false,false,false,false,4);
    [MenuItem("Tools/Draft 3 Opening/Run Earned Civil Interval")]
    static void StartCivil()=>Begin(true,false,false,false,false,false,5);
    [MenuItem("Tools/Draft 3 Opening/Run Earned White Cart Depot")]
    static void StartDepot()=>Begin(true,false,false,false,false,false,6);
    static void Begin(bool movement,bool fromWest=false,bool fromWall=false,bool fromDash=false,bool fromPostDash=false,bool fromMill=false,int watchMode=0)
    {
        var original=SceneManager.GetActiveScene();
        if(Active||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||original.isDirty||SceneManager.sceneCount!=1||EditorSceneManager.playModeStartScene!=null||!string.IsNullOrEmpty(SessionState.GetString(RootKey,"")))
        {Debug.LogWarning("Draft 3 battlefield requires a clean saved Edit Mode scene, no other QA.");return;}
        bool fromWatch=watchMode>0,fromCourtesy=watchMode==3,fromCollector=watchMode==4,fromWage=watchMode==5,fromCivil=watchMode==6;
        string source=fromCivil?CivilEarnedPath:fromWage?WageEarnedPath:fromCollector?CollectorEarnedPath:fromCourtesy?CourtesyEarnedPath:fromWatch?WatchEarnedPath:fromMill?MillEarnedPath:fromPostDash?AfterDashCrossPath:fromDash?DashEarnedPath:fromWall?WallEarnedPath:fromWest?WestReturnPath:movement?MovementPath:SourcePath,expected=fromCivil?CivilEarnedDigest:fromWage?WageEarnedDigest:fromCollector?CollectorEarnedDigest:fromCourtesy?CourtesyEarnedDigest:fromWatch?WatchEarnedDigest:fromMill?MillEarnedDigest:fromPostDash?AfterDashCrossDigest:fromDash?DashEarnedDigest:fromWall?WallEarnedDigest:fromWest?WestReturnDigest:movement?MovementDigest:SourceDigest;
        if(!File.Exists(source)){Debug.LogError("Missing exact verified disposable missed-ball contract fixture.");return;}
        string digest;using(var sha=SHA256.Create())digest=BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(source))).Replace("-","");
        var data=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(source));
        if(digest!=expected||data==null||data.checkpointRespawnSceneName!=(fromCivil?"GarrisonWhiteCartRoad":fromWage?"Castle6":fromCollector?Room:(fromMill||fromWatch)?"GarrisonEastMillRoof":fromPostDash?Cross:fromDash?"Castle3":fromWall?"Castle6":fromWest?Room:movement?Cross:"Castle6")||data.coins!=(fromCivil?247:fromWage?218:fromCollector?210:(fromMill||fromWatch)?138:fromPostDash?103:fromDash?101:fromWall?60:fromWest?47:movement?43:2)||data.hp!=(!fromWatch&&!fromMill&&!fromPostDash&&!fromDash&&!fromWall&&!fromWest&&movement?2:3)||
           data.triggeredDiscoverableVisibilityKeys==null||!data.triggeredDiscoverableVisibilityKeys.Contains(Draft3OpeningCinematic.Complete)||!data.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Contract)||
           data.inventoryItems==null||data.inventoryItems.Count!=(fromCivil?9:fromWage?7:fromCollector?6:fromWatch?5:(fromMill||fromPostDash||fromDash)?3:fromWall?2:movement?1:0)||((fromWatch||fromMill||fromPostDash||fromDash)&&!data.inventoryItems.Any(i=>i.itemName==PlayerData.DashPickupItemName&&i.count==1))||((fromWatch||fromMill||fromWall||fromDash||fromPostDash)&&!data.inventoryItems.Any(i=>i.itemName==PlayerData.WallJumpPickupItemName&&i.count==1))||(fromWatch&&(!data.inventoryItems.Any(i=>i.itemName==BrindleDropCaptain.DuelItem&&i.count==1)||!data.inventoryItems.Any(i=>i.itemName==MillhandPullSwitch.AbilityItemName&&i.count==1)||!data.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Wrapper)||data.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Watch)!=(fromCourtesy||fromCollector||fromWage||fromCivil)||((fromCourtesy||fromCollector||fromWage||fromCivil)&&!data.triggeredDiscoverableVisibilityKeys.Contains(BrindleRoofWatchState.Courtesy))||((fromCollector||fromWage||fromCivil)&&(!data.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Collector)||!data.inventoryItems.Any(i=>i.itemName=="BrindleRoofReturn"&&i.count==1)))||(fromWage&&(!data.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Wage)||!data.inventoryItems.Any(i=>i.itemName=="JulianGraveWarrant"&&i.count==1)||data.inventoryItems.Any(i=>i.itemName=="WhiteCartRoadOpen")))||(fromCivil&&(!data.triggeredDiscoverableVisibilityKeys.Contains(Draft3CivilInterval.Finished)||!data.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Wage)||!data.inventoryItems.Any(i=>i.itemName=="JulianGraveWarrant"&&i.count==1)||!data.inventoryItems.Any(i=>i.itemName=="WhiteCartRoadOpen"&&i.count==1)||!data.inventoryItems.Any(i=>i.itemName==Draft3CivilInterval.HingeItem&&i.count==1)||data.inventoryItems.Any(i=>i.itemName=="WhiteCartRoadReturn"||i.itemName==FreightPermitTerminal.PermitItemName)))))||(movement&&(!data.inventoryItems.Any(i=>i.itemName==Permit&&i.count==1)||!data.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Acre))))
        {Debug.LogError("Earned contract SHA/state mismatch. Do not substitute a test-granted fixture.");return;}
        string root=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"BreakfastWar-Draft3EarnedAcreQA-"+Guid.NewGuid().ToString("N")));
        if(Directory.Exists(root))throw new InvalidOperationException("Unexpected existing isolated root.");
        Directory.CreateDirectory(root);File.Copy(source,Path.Combine(root,"player-slot-1.json"),false);
        string visuals=Path.Combine("Docs","Draft3EarnedAcre-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(visuals);
        Set("Mode",fromCivil?"movementWhiteCartDepot":fromWage?"movementCivil":fromCollector?"movementKingWage":fromCourtesy?"movementCollector":fromWatch?(watchMode==1?"movementWatchCourtesy":"movementWatchRubbing"):fromMill?"movementBrindle":fromPostDash?"movementPostDashGarrison":fromDash?"movementDashReturn":fromWall?"movementForward":fromWest?"movementWest":movement?"movement":"battlefield");Set("Digest",expected);Set("Root",root);Set("Original",original.path);Set("Shots",visuals);Set("Result","");Set("Stage","enter");
        Set("EntryDeadline",(EditorApplication.timeSinceStartup+90).ToString("R",System.Globalization.CultureInfo.InvariantCulture));SessionState.SetString(RootKey,root);
        Debug.Log("DRAFT3 EARNED ACRE QA: copied verified fixture "+expected+" -> "+root);
        try{EditorSceneManager.OpenScene("Assets/MainMenu.unity",OpenSceneMode.Single);EditorApplication.EnterPlaymode();}
        catch(Exception ex){Set("Result","FAILED: "+ex);Finish();}
    }
    static void Guard()
    {
        string r=Get("Root");
        if(string.IsNullOrWhiteSpace(r)||!r.StartsWith(Path.GetFullPath(Path.GetTempPath()),StringComparison.OrdinalIgnoreCase)||
           !Path.GetFileName(r).StartsWith("BreakfastWar-Draft3EarnedAcreQA-",StringComparison.Ordinal)||r!=SessionState.GetString(RootKey,"")||
           r!=PlayerSaveSystem.SaveDirectoryPath||PlayerSaveSystem.ActiveSlotNumber>1)
            throw new InvalidOperationException("Lost exact disposable slot root.");
    }
    static void Tick()
    {
        if(!Active||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(Get("Stage")=="exit"){if(!EditorApplication.isPlayingOrWillChangePlaymode)Finish();return;}
        if(Get("Stage")=="enter"&&double.TryParse(Get("EntryDeadline"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var lim)&&EditorApplication.timeSinceStartup>lim)
        {Set("Result","FAILED: actual title scene entry timeout.");Exit();return;}
        if(!EditorApplication.isPlaying)return;
        try
        {
            Guard();
            if(Get("Stage")=="enter")
            {
                if(SceneManager.GetActiveScene().name!="MainMenu")throw new InvalidOperationException("Expected actual title menu.");
                if(UnityEngine.Object.FindAnyObjectByType<MainMenu>()==null||EventSystem.current==null)return;
                Check(!PlayerSaveSystem.HasActiveSlot&&PlayerSaveSystem.SlotExists(1)&&!Enumerable.Range(2,3).Any(PlayerSaveSystem.SlotExists),"One copied disposable earned slot before real menu load.");
                routine=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+.8;deadline=next+900;Set("Stage","run");
            }
            if(EditorApplication.timeSinceStartup<next)return;
            if(EditorApplication.timeSinceStartup>deadline||routine==null)throw new InvalidOperationException("Actual earned route deadline.");
            if(routine.MoveNext()){next=EditorApplication.timeSinceStartup+routine.Current;return;}
            Set("Result","PASSED");Exit();
        }
        catch(Exception ex){Set("Result","FAILED: "+ex+"; scene="+SceneManager.GetActiveScene().name+"; hero="+Hero()?.transform.position);Exit();}
    }
    static void Exit()
    {
        PlayerData.PlayerDied-=CountDeath;
        if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;routine=null;
        Set("Stage","exit");if(EditorApplication.isPlayingOrWillChangePlaymode)EditorApplication.ExitPlaymode();
    }
    static void PlayState(PlayModeStateChange state)
    {
        if(!Active)return;
        if(state==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Result","FAILED: Unexpected Play Mode exit.");Set("Stage","exit");}
        if(state==PlayModeStateChange.EnteredEditMode&&Get("Stage")=="exit")Finish();
    }
    static void Finish()
    {
        string root=Get("Root"),original=Get("Original"),result=Get("Result"),shots=Get("Shots");
        if(SessionState.GetString(RootKey,"")==root)SessionState.SetString(RootKey,"");
        Set("Stage","");Set("Root","");
        if(!string.IsNullOrEmpty(original)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original,OpenSceneMode.Single);
        string report=Path.Combine("Docs",(Get("Mode").StartsWith("movement",StringComparison.Ordinal)?"QA-Draft3EarnedMovement-":"QA-Draft3EarnedAcre-")+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md");
        File.WriteAllText(report,"# Actual Draft 3 earned battlefield continuation\n\n"+result+"\n\nVerified source SHA256: "+Get("Digest")+"\nCopied disposable path: "+root+"\nCaptures: "+shots+"\n\nTitle menu load; actual enemy-on route and natural retry only. No test teleports, AI changes, health/ability/item grants or personal save slots. A pass certifies this leg only. Actual ordered scene/line witnesses are in Editor.log.\n");
        if(result=="PASSED")Debug.Log("DRAFT3 EARNED ACRE QA PASSED: "+report);else Debug.LogError("DRAFT3 EARNED ACRE QA "+result+" "+report);
    }
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static MovingPlatform2D Lift()=>All<MovingPlatform2D>().Single(x=>x.name=="Old earthworks haulage lift");
    static PersistentConversation Pip()=>All<PersistentConversation>().Single(x=>x.name=="Pip at the Quiet Acre");
    static VisualElement Panel()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("ConversationPanel");
    static void Check(bool yes,string m){if(!yes)throw new InvalidOperationException(m);Debug.Log("DRAFT3 EARNED ACRE QA: "+m);}
    static string Selected()=>EventSystem.current?.currentSelectedGameObject?.name??"";
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static IEnumerable<double> Pad(GamepadButton b){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(b));yield return .2;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .24;}
    static IEnumerable<double> Choose(Func<string,bool> expect,string label)
    {
        int n=0;while(!expect(Selected())){if(n++>7)throw new InvalidOperationException("Real title menu cannot select "+label+" current="+Selected());foreach(var w in Pad(GamepadButton.DpadDown))yield return w;}
        foreach(var w in Pad(GamepadButton.South))yield return w;yield return .45;
    }
    static IEnumerable<double> Arrival(string scene)
    {double end=EditorApplication.timeSinceStartup+18;while(SceneManager.GetActiveScene().name!=scene||(scene!="MainMenu"&&(Hero()==null||!Hero().isGrounded))){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual arrival timeout "+scene);yield return .05;}yield return .35;Check(SceneManager.GetActiveScene().name==scene,"Actual arrival "+scene);}
    static IEnumerable<double> PeacefulWalk(float x)
    {
        double end=EditorApplication.timeSinceStartup+22;
        for(int c=0;c<4;c++)
        {
            while(Mathf.Abs(Hero().transform.position.x-x)>.25f){if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Real Garrison walk timeout "+Hero().transform.position);Keys(Hero().transform.position.x<x?Key.D:Key.A);yield return .025;}
            Keys();yield return .35;if(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-x)<.8f){Check(true,"Actual peaceful lower concourse "+Hero().transform.position);yield break;}
        }
        throw new InvalidOperationException("Could not settle on actual lower concourse "+Hero().transform.position);
    }
    static void GroundedRest(string scene)
    {
        var d=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(d);
        Check(d.hasCheckpointRespawnPosition&&d.checkpointRespawnSceneName==scene,"Actual sole rest activated in "+scene+" at "+d.checkpointRespawnPosition);
        Check(All<Checkpoint>().Count(CampaignCheckpointAudit.Enabled)<=1,"One active rest maximum in "+scene);
    }
    static IEnumerable<double> Trial()
    {
        kb=InputSystem.AddDevice<Keyboard>("Draft 3 earned battlefield keyboard");pad=InputSystem.AddDevice<Gamepad>("Draft 3 earned battlefield gamepad");
        yield return .7;Guard();foreach(var w in Choose(n=>n=="PlayButton","Play"))yield return w;
        foreach(var w in Choose(n=>n.StartsWith("Load Game",StringComparison.Ordinal),"Load Game"))yield return w;
        foreach(var w in Choose(n=>n.StartsWith("Slot 1"+Environment.NewLine,StringComparison.Ordinal)||n.StartsWith("Slot 1\n",StringComparison.Ordinal),"earned contract slot"))yield return w;
        if(Get("Mode")=="movementWhiteCartDepot"){foreach(var w in ActualWhiteCartDepot())yield return w;yield break;}
        if(Get("Mode")=="movementCivil"){foreach(var w in ActualCivilInterval())yield return w;yield break;}
        if(Get("Mode")=="movementKingWage"){foreach(var w in ActualKingWage())yield return w;yield break;}
        if(Get("Mode")=="movementCollector"){foreach(var w in ActualCollectorReturn())yield return w;yield break;}
        if(Get("Mode").StartsWith("movementWatch",StringComparison.Ordinal)){foreach(var w in ActualWatch(Get("Mode")=="movementWatchRubbing"))yield return w;yield break;}
        if(Get("Mode")=="movementBrindle"){foreach(var w in ActualBrindleAndBess())yield return w;yield break;}
        if(Get("Mode")=="movementDashReturn"){foreach(var w in ReturnAfterDash())yield return w;yield break;}
        if(Get("Mode")=="movementForward"){foreach(var w in ForwardAfterWallJump())yield return w;yield break;}
        if(Get("Mode").StartsWith("movement",StringComparison.Ordinal)){foreach(var w in ReturnAndWallJump())yield return w;yield break;}
        foreach(var w in Arrival("Castle6"))yield return w;
        Guard();Check(PlayerSaveSystem.ActiveSlotNumber==1&&PlayerData.Coins==2&&PlayerData.HP==3&&PlayerData.InventoryItems.Count==0&&Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3OpeningCinematic.Complete)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Contract),"Real title load preserved exact genuine contract state, no ability or debug grant.");
        var battlementDoor=All<RoomTransition>().Single(d=>d.sceneToLoad==Battlements);
        Check(!battlementDoor.RouteLocked&&All<RoomTransition>().Single(d=>d.sceneToLoad=="CastleMillAnnex").RouteLocked,"Earned contract opens battlements; Mill Annex still locked.");
        foreach(var w in PeacefulWalk(battlementDoor.transform.position.x))yield return w;
        foreach(var w in Press(false))yield return w;foreach(var w in Arrival(Battlements))yield return w;
        Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"Actual live battlement arrival; all encounters enabled.");
                var runner=UnityEngine.Object.FindAnyObjectByType<Draft3BattlementPip>();
                Check(runner!=null&&runner.Visible&&runner.transform.position.y>Hero().transform.position.y,"Actual source 02 Pip visible above Robin.");
                float initialTravel=runner.Travelled;foreach(var w in Until(()=>runner.Travelled>initialTravel+.8f,5,"Wait for actual running Pip after arrival transition"))yield return w;
                Check(runner.Travelled>initialTravel+.4f&&runner.Visible&&runner.transform.position.y>Hero().transform.position.y,"Actual source 02 Pip runs along existing battlement ledge.");
                ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Source02-Pip-battlements.png"));yield return .12;
        foreach(var w in BattlementsTrail())yield return w;
        foreach(var w in Arrival(Room))yield return w;
        foreach(var w in EnemyOnTrail())yield return w;
        Check(SceneManager.GetActiveScene().name==Cross&&StoryJournal.IsRecorded(Clue)&&PlayerData.HasInventoryItem(Permit)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre),"Required source 03 and actual lower-trail return permit earned before original Crossroads exit.");
        Check(!Hero().CanWallJump&&!Hero().CanDash&&!Hero().CanDoubleJump&&PlayerData.HP>0,"Earned battlefield completed with actual base equipment; no gifted abilities.");
        foreach(var w in PeacefulWalk(-75f))yield return w; GroundedRest(Cross);
        // Real menu save from the actual reached room. If the next room's
        // checkpoint is not yet touched, the preceding genuine rest is kept.
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual pause Save & Quit.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        foreach(var w in Arrival("MainMenu"))yield return w;
        Guard();var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk.visitedSceneNames.Contains(Battlements)&&disk.visitedSceneNames.Contains(Room)&&disk.visitedSceneNames.Contains(Cross)&&disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Acre)&&disk.inventoryItems.Any(i=>i.itemName==Permit)&&disk.checkpointRespawnSceneName==Cross&&Vector2.Distance(disk.checkpointRespawnPosition,new Vector2(-75,2.74f))<.15f,"Actual disk records earned room visits, Pip beat and real lever item; anchor="+disk.checkpointRespawnSceneName+" "+disk.checkpointRespawnPosition);
        Check(Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories).Length==1,"Exactly one copied/updated disposable slot file.");
    }
    // Actual return from the verified Crossroads witness. Each waypoint is
    // controlled by the ordinary movement and sword actions. If the prior
    // checkpoint is another room, an unhandled natural death fails explicitly.
    static IEnumerable<double> Retreat(params (float x,float y,bool jump)[] route)
    {
        damageTaken=deathCount=healthRecovered=handledDeaths=attackAttempts=0;
        previousHp=PlayerData.HP;restartTrail=false;
        var scene=SceneManager.GetActiveScene().name;int before=TotalDefeats();
        PlayerData.PlayerDied+=CountDeath;
        try{
            foreach(var t in route)
            {
                foreach(var w in CombatMove(t.x,t.y,t.jump))yield return w;
                Check(!restartTrail&&SceneManager.GetActiveScene().name==scene,"Real reverse route retains its intended actual room.");
            }
            Debug.Log($"DRAFT3 MOVEMENT RETURN {scene}: damage {damageTaken}, recovered {healthRecovered}, defeats {TotalDefeats()-before}, deaths {deathCount}.");
        }finally{PlayerData.PlayerDied-=CountDeath;}
    }
    static IEnumerable<double> PogoReturnOverSaw()
    {
        var hero=Hero();var saw=All<MovingSawBlade>().Single(s=>s.name=="Sawblade");
        var body=hero.GetComponent<Rigidbody2D>();var collider=saw.GetComponent<Collider2D>();
        var attackCenter=typeof(JonCharacterController).GetMethod("GetPogoCenter",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance);
        var attackSize=(Vector2)typeof(JonCharacterController).GetField("pogoAttackBoxSize",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(hero);
        var mask=(LayerMask)typeof(JonCharacterController).GetField("attackLayerMask",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(hero);
        int hp=PlayerData.HP;Check(hero.isGrounded&&hero.CanDash&&saw.gameObject.activeInHierarchy&&collider.enabled,"Actual return starts to the right of the live permanent saw.");
        var lesson=All<TMPro.TextMeshPro>().Single(t=>t.name=="First Stack returning saw lesson");Check(lesson.enabled&&lesson.text.Contains("down-strike")&&lesson.text.Contains("Q / down + attack"),"Actual readable saw return technique sign present with keyboard and controller hints.");
        Keys(Key.Space);InputSystem.Update();double end=EditorApplication.timeSinceStartup+3;
        while(hero.isGrounded||hero.transform.position.y<4.65f||
            !Physics2D.OverlapBoxAll((Vector2)attackCenter.Invoke(hero,null),attackSize,0,mask).Contains(collider))
        {if(EditorApplication.timeSinceStartup>end||hero.isDead||PlayerData.HP!=hp)throw new InvalidOperationException("Actual saw pogo approach failed at "+hero.transform.position);yield return .012;}
        // Actual blade overlap, not an artificial bounce. Pogo applies its
        // existing physical upward impulse even though saw damage is ignored.
        var pogo=InputSystem.actions.FindAction("Pogo"); Check(pogo!=null&&pogo.enabled,"Actual Pogo action enabled on earned return."); pogo.Disable();pogo.Enable(); Keys(Key.Space);InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=Vector2.down});InputSystem.Update();yield return .012; InputSystem.QueueStateEvent(pad,new GamepadState{leftStick=Vector2.down}.WithButton(GamepadButton.West));InputSystem.Update();end=EditorApplication.timeSinceStartup+1.0;
        while(body.linearVelocity.y<12.2f){if(EditorApplication.timeSinceStartup>end||hero.isDead||PlayerData.HP!=hp)throw new InvalidOperationException("Actual saw Pogo never produced its upward velocity at "+hero.transform.position);yield return .012;}
        Check(Performing(PogoFlag)&&body.linearVelocity.y>12.2f,"Actual downward sword overlaps the permanent saw and bounces Robin upward.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Saw-Pogo-Return.png")); InputSystem.QueueStateEvent(pad,new GamepadState()); Keys(Key.Space,Key.A);InputSystem.Update();end=EditorApplication.timeSinceStartup+5;
        while(Mathf.Abs(hero.transform.position.x+72.5f)>.25f)
        {if(EditorApplication.timeSinceStartup>end||hero.isDead||PlayerData.HP!=hp)throw new InvalidOperationException("Actual saw pogo westward passage failed at "+hero.transform.position);Keys(hero.transform.position.x>-72.5f?Key.A:Key.D,Key.Space);InputSystem.Update();yield return .02;}
        Keys();InputSystem.Update();foreach(var w in Until(()=>hero.isGrounded,3,"Actual saw pogo lands on west raised ledge"))yield return w;
        Check(PlayerData.HP==hp&&Mathf.Abs(hero.transform.position.y-5.74f)<.9f&&Mathf.Abs(hero.transform.position.x+72.5f)<1f,
            "Real reverse saw crossing reached original west raised shelf without damage.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Saw-West-Landing.png"));yield return .15;
    }

    static IEnumerable<double> ReturnAfterDash()
    {
        foreach(var w in Arrival("Castle3"))yield return w;Guard();GroundedRest("Castle3");
        Check(PlayerSaveSystem.ActiveSlotNumber==1&&PlayerData.Coins==101&&PlayerData.Energy==20&&PlayerData.HP==3&&
            PlayerData.InventoryItems.Count==3&&PlayerData.HasInventoryItem(Permit)&&PlayerData.GetInventoryItemCount(PlayerData.WallJumpPickupItemName)==1&&
            PlayerData.GetInventoryItemCount(PlayerData.DashPickupItemName)==1&&Hero().CanWallJump&&Hero().CanDash&&!Hero().CanDoubleJump&&
            PlayerData.HasCompletedGauntlet(new[]{"castle3-first-stack"})&&BestiaryProgress.Defeated(BestiaryCatalog.StackId)==1&&
            PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre),"Actual loaded exact earned Captain victory with both unique abilities.");
        Check(UnityEngine.Object.FindAnyObjectByType<BossBase>()==null,"Actual defeated Captain does not respawn.");
        foreach(var w in Retreat((-59.7f,2.74f,false),(-63.6f,2.74f,true)))yield return w;
        foreach(var w in PogoReturnOverSaw())yield return w;
        foreach(var w in Retreat((-75.4f,5.74f,false),(-78.5f,2.74f,true),(-83.7f,2.74f,false)))yield return w;
        var exit=All<RoomTransition>().Single(d=>d.sceneToLoad==Cross);
        Check(!exit.RouteLocked,"Original reciprocal Crossroads door remains available after Captain.");
        foreach(var w in Press(false))yield return w;foreach(var w in Arrival(Cross))yield return w;
        Guard();var arrived=Hero().transform.position;
        Debug.Log("DRAFT3 AFTER DASH actual Crossroads return arrival "+arrived);
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Captain-Crossroads-Return.png"));yield return .2;
        if(Vector2.Distance(arrived,new Vector2(-34.76f,12.74f))<1f)
        {
            // Reverse the actual proven upper door route to the eastern lava lip.
            foreach(var w in Retreat((-39.1f,8.74f,false),(-41.9f,10.74f,true)))yield return w;
            foreach(var w in EarnedOpeningContinuationQA.StrictReverseLava(kb,pad,Get("Root"),Get("Shots")))yield return w;
            foreach(var w in Retreat((-56f,2.74f,false),(-60.5f,2.74f,false),
                (-64.0f,2.74f,true),(-69.3f,2.74f,false),(-75f,2.74f,false)))yield return w;
        }
        else if(arrived.x<-63&&Mathf.Abs(arrived.y-2.74f)<.9f)
        {
            // Only handle an actual lower-entry marker, if present; no teleport.
            foreach(var w in Retreat((-75f,2.74f,false)))yield return w;
        }
        else throw new InvalidOperationException("Unexpected genuine Crossroads return marker "+arrived+"; inspect physical route.");
        GroundedRest(Cross);
        Check(Hero().CanDash&&Hero().CanWallJump&&!Hero().CanDoubleJump&&PlayerData.HasCompletedGauntlet(new[]{"castle3-first-stack"}),
            "Original reciprocal route reaches Crossroads rest with unique earned Dash.");
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual pause Save & Quit after returning from Captain.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        foreach(var w in Arrival("MainMenu"))yield return w;Guard();
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName==Cross&&Vector2.Distance(disk.checkpointRespawnPosition,new Vector2(-75,2.74f))<.15f&&
            disk.inventoryItems.Any(i=>i.itemName==Permit)&&disk.inventoryItems.Count(i=>i.itemName==PlayerData.WallJumpPickupItemName&&i.count==1)==1&&
            disk.inventoryItems.Count(i=>i.itemName==PlayerData.DashPickupItemName&&i.count==1)==1&&!disk.inventoryItems.Any(i=>i.itemName==PlayerData.DoubleJumpPickupItemName)&&
            disk.completedGauntletKeys.Contains("castle3-first-stack"),"Actual disk preserves Captain and unique earned movement at Crossroads rest.");
    }

    static IEnumerable<double> ForwardAfterWallJump()
    {
        foreach(var w in Arrival("Castle6"))yield return w;Guard();GroundedRest("Castle6");
        Check(PlayerSaveSystem.ActiveSlotNumber==1&&PlayerData.Coins==60&&PlayerData.Energy==20&&PlayerData.HP==3&&
            PlayerData.InventoryItems.Count==2&&PlayerData.HasInventoryItem(Permit)&&PlayerData.GetInventoryItemCount(PlayerData.WallJumpPickupItemName)==1&&
            Hero().CanWallJump&&!Hero().CanDash&&!Hero().CanDoubleJump&&Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre)&&
            StoryJournal.IsRecorded(Clue),"Actual title loads the exact earned Wall Jump snapshot from 010409.");
        var early=All<RoomTransition>().Single(d=>d.sceneToLoad=="CastleStart");
        foreach(var w in PeacefulWalk(early.transform.position.x))yield return w;
        foreach(var w in Press(false))yield return w;foreach(var w in Arrival("CastleStart"))yield return w;
        Check(!Draft3OpeningCinematic.InProgress&&All<WallJumpPickup>().Length==0&&PlayerData.GetInventoryItemCount(PlayerData.WallJumpPickupItemName)==1,
            "Earned Wall Jump is not recreated and the original cinematic does not replay.");
        foreach(var w in Retreat((-74.7f,2.74f,false),(-69.2f,2.74f,true),(-64f,2.74f,false),(-59f,2.74f,true),
            (-56f,2.74f,false),(-51f,2.74f,true),(-49.2f,4.74f,true),(-46f,6.74f,true),(-44.8f,6.74f,false)))yield return w;
        foreach(var w in FreshTitleCampaignSmokeTest.StrictEarnedShelfBridge(kb,Get("Root")))yield return w;
        Check(Hero().CanWallJump&&!Hero().CanDoubleJump&&!Hero().CanDash&&All<DoubleJumpPickup>().Length==0,
            "Actual former Double Jump shelf reachable with only legitimately earned Wall Jump; no early reward.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-FormerDoubleJumpShelf.png"));yield return .2;
        foreach(var w in EarnedOpeningContinuationQA.FreshPrunedCrossing(kb,pad,Get("Root"),Get("Shots"),true))yield return w;
        Guard();GroundedRest("CastleStart");
        Check(Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP&&Hero().CanWallJump&&!Hero().CanDoubleJump&&!Hero().CanDash,
            "Actual three-carrier crossing reaches east rest with Wall Jump only.");
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual pause Save & Quit at earned east recovery.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        foreach(var w in Arrival("MainMenu"))yield return w;Guard();
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName=="CastleStart"&&Vector2.Distance(disk.checkpointRespawnPosition,new Vector2(54.2f,5.74f))<.15f&&
            disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Acre)&&disk.inventoryItems.Any(i=>i.itemName==Permit)&&
            disk.inventoryItems.Count(i=>i.itemName==PlayerData.WallJumpPickupItemName&&i.count==1)==1&&
            !disk.inventoryItems.Any(i=>i.itemName==PlayerData.DashPickupItemName||i.itemName==PlayerData.DoubleJumpPickupItemName)&&
            Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories).Length==1,"Actual disk preserves sole east rest, prior script/permit and exactly Wall Jump.");
    }

    static IEnumerable<double> ActualWhiteCartDepot()
    {
        const string road="GarrisonWhiteCartRoad",depot="Castle9",ret="WhiteCartRoadReturn";
        foreach(var w in Arrival(road))yield return w;Guard();GroundedRest(road);
        Check(PlayerData.Coins==247&&PlayerData.Energy==20&&PlayerData.HP==3&&PlayerData.InventoryItems.Count==9&&PlayerData.GetInventoryItemCount(Draft3CivilInterval.HingeItem)==1&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3CivilInterval.Finished)&&PlayerData.GetInventoryItemCount("JulianGraveWarrant")==1&&!PlayerData.HasInventoryItem(ret)&&!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName),"Actual exact earned Civil save; completed story and warrant; no hatch or permit yet.");
        var stage=All<Draft3CivilInterval>().Single();yield return .4;
        Check(stage.Lowered&&stage.FinishedBeat&&stage.grateCollider.enabled&&stage.grateCollider.usedByEffector&&!stage.cast.activeSelf&&!stage.warrant.activeSelf&&All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"Actual reload restores physical grate and all live original encounters.");
        var hatch=All<RoomTransition>().Single(d=>d.sceneToLoad==depot);Check(hatch.RouteLocked,"Separate far hatch locked until actual interaction.");
        foreach(var w in Retreat((-73f,2.74f,false),(-71.3f,2.74f,false),(-69.3f,1.74f,false),(-65.1f,-.26f,false),(-62.3f,1.74f,true),(-59.8f,2.74f,true),(-45f,2.74f,false),(-30f,2.74f,false),(-18f,2.74f,false),(-9.6f,2.74f,false),(-7.1f,1.74f,false),(-2f,-.26f,false),(1.2f,1.74f,true),(4.3f,2.74f,true),(16f,2.74f,false),(28f,2.74f,false),(37.8f,2.74f,false)))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("white-cart-west")&&PlayerData.HasCollectedCoinPickup("white-cart-east")&&!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName)&&!PlayerData.HasInventoryItem(ret),"Actual low road earns both caches; separate hatch and freight permit not bestowed automatically.");
        foreach(var w in Press(false))yield return w;
        Check(PlayerData.GetInventoryItemCount(ret)==1&&!hatch.RouteLocked&&!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName),"Actual Millhand hatch grants only reciprocal White Cart link.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-White-Cart-Depot-Hatch.png"));yield return .15;
        foreach(var w in Retreat((44f,2.74f,false)))yield return w;foreach(var w in Press(false))yield return w;foreach(var w in Arrival(depot))yield return w;Guard();
        Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy)&&!All<RoomTransition>().Single(d=>d.sceneToLoad==road).RouteLocked&&!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName),"Actual Freight Depot arrival and reciprocal White Cart door, no early terminal permit.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Freight-Depot-Arrival.png"));yield return .15;
        foreach(var w in Retreat((3.5f,2.74f,false),(.4f,2.74f,false),(-3f,4.74f,true),(-4.8f,4.74f,false),(-8.5f,2.74f,true),(-19.7f,2.74f,false),(-23.3f,4.74f,true),(-25.8f,4.74f,false),(-29.3f,2.74f,true),(-43.5f,2.74f,false)))yield return w;
        Check(!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName),"Actual arrival at original control before token awarded.");
        foreach(var w in Press(true))yield return w;Check(PlayerData.GetInventoryItemCount(FreightPermitTerminal.PermitItemName)==1,"Actual input on original Freight terminal authorizes permit exactly once.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Earned-Freight-Permit.png"));yield return .15;
        // Continue toward the actual original west checkpoint. The two-unit block
        // of the existing loading bay is crossed with ordinary jumping.
        foreach(var w in Retreat((-54f,2.74f,false),(-57.8f,2.74f,false),(-60.2f,4.74f,true),(-63.5f,4.74f,false),(-69f,2.74f,false),(-74f,2.74f,false)))yield return w;
        GroundedRest(depot);
        Check(PlayerData.GetInventoryItemCount(ret)==1&&PlayerData.GetInventoryItemCount(FreightPermitTerminal.PermitItemName)==1&&PlayerData.GetInventoryItemCount(Draft3CivilInterval.HingeItem)==1,"Actual road and depot progression retained at physical sole depot rest.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Depot-West-Rest.png"));yield return .15;
        Keys(Key.P);yield return .3;Keys();yield return .15;var button=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");Check(Time.timeScale==0&&button!=null,"Actual Save & Quit after Freight permit.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}foreach(var w in Arrival("MainMenu"))yield return w;Guard();var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName==depot&&disk.inventoryItems.Any(i=>i.itemName==ret&&i.count==1)&&disk.inventoryItems.Any(i=>i.itemName==FreightPermitTerminal.PermitItemName&&i.count==1)&&disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3CivilInterval.Finished)&&Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories).Length==1,"Actual earned freight and civil state persistent at Depot.");
    }
        static IEnumerable<double> ActualCivilInterval()
    {
        const string road="GarrisonWhiteCartRoad",open="WhiteCartRoadOpen",ret="WhiteCartRoadReturn";
        foreach(var w in Arrival("Castle6"))yield return w;Guard();GroundedRest("Castle6");
        Check(PlayerData.Coins==218&&PlayerData.Energy==17&&PlayerData.HP==3&&PlayerData.InventoryItems.Count==7&&PlayerData.GetInventoryItemCount("JulianGraveWarrant")==1&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Wage)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Collector)&&PlayerData.HasTriggeredDiscoverableVisibility(BrindleRoofWatchState.Courtesy)&&!PlayerData.HasInventoryItem(open)&&!PlayerData.HasInventoryItem(Draft3CivilInterval.HingeItem),"Actual exact earned King wage save, courtesy and warrant retained, no White Cart route granted.");
        var outDoor=All<RoomTransition>().Single(d=>d.sceneToLoad==Battlements);
        foreach(var w in PeacefulWalk(outDoor.transform.position.x))yield return w;foreach(var w in Press(false))yield return w;foreach(var w in Arrival(Battlements))yield return w;Guard();
        Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"Actual forward Battlements return retains all live encounters.");
        foreach(var w in BattlementsTrail())yield return w;foreach(var w in Arrival(Room))yield return w;Guard();
        Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy)&&All<CleanPlateScene>().Single().RingExposed,"Actual third Acre approach restores exposed ring without replaying Collector.");
        var hidden=All<RoomTransition>().Single(d=>d.sceneToLoad==road);Check(hidden.RouteLocked&&MarginLensReveal.IsHiddenScene(road)&&!PlayerData.HasInventoryItem(open),"Earned warrant alone does not reveal hidden road.");
        foreach(var w in Retreat((-79f,2.74f,false),(-75.8f,2.74f,false),(-65.1f,2.74f,false)))yield return w;GroundedRest(Room);
        var ring=All<HarvestMachineControl>().Single(c=>c.grantedItem==open);
        // A real returning patrol can displace Robin outside the narrow
        // 1.2-unit reach before the controller button is sampled. Settle
        // again on the actual control and use ordinary E/north if necessary;
        // never force the flag or alter the enemy.
        for(int attempt=0;attempt<3&&!PlayerData.HasInventoryItem(open);attempt++)
        {
            foreach(var w in Retreat((ring.transform.position.x,2.74f,false)))yield return w;
            if(Hero().isGettingHit||Vector2.Distance(Hero().transform.position,ring.transform.position)>ring.interactionRadius-.25f)continue;
            Check(ring.CanAuthorize,"Actual original brass ring recognizes the earned prerequisites.");
            foreach(var w in Press(attempt==0))yield return w;yield return .25;
        }
        Check(PlayerData.GetInventoryItemCount(open)==1&&!hidden.RouteLocked&&!MarginLensReveal.IsHiddenScene(road)&&SceneManager.GetActiveScene().name==Room,"Actual Millhand ring input reveals road and distinct doorway without auto-transport.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-White-Cart-Ring.png"));yield return .15;
        // A nearby live patrol may displace Robin after the first
        // doorway approach. Retry the real E/Y at the actual door, rather
        // than waiting indefinitely while standing outside the threshold.
        for(int attempt=0;attempt<3&&SceneManager.GetActiveScene().name==Room;attempt++)
        {
            foreach(var w in Retreat((hidden.transform.position.x,2.74f,false)))yield return w;
            if(Hero().isGettingHit||Mathf.Abs(Hero().transform.position.x-hidden.transform.position.x)>.65f)continue;
            foreach(var w in Press(attempt!=0))yield return w;
            double arrivalBy=EditorApplication.timeSinceStartup+4;
            while(SceneManager.GetActiveScene().name==Room&&EditorApplication.timeSinceStartup<arrivalBy)yield return .05;
        }
        foreach(var w in Arrival(road))yield return w;Guard();
        foreach(var w in PeacefulWalk(-79f))yield return w;GroundedRest(road);
        int safeHP=PlayerData.HP;yield return 2.5;
        Check(Hero().isGrounded&&PlayerData.HP==safeHP&&All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"Actual hidden-road rest remains safe with all encounters enabled.");
        var stage=All<Draft3CivilInterval>().Single();var actor=stage.cast.GetComponent<PersistentConversation>();var scenic=stage.cast.GetComponent<Draft3CivilScenicActions>();Check(scenic!=null,"Actual source 08a visual acting installed.");var track=ConversationCatalog.Get(Draft3CivilInterval.Track);var first=track.beats[0];var second=track.beats[1];var door=All<RoomTransition>().Single(t=>t.sceneToLoad=="Castle9");
        Check(stage.gameObject.activeInHierarchy&&door.RouteLocked&&!stage.Lowered&&!stage.grateCollider.enabled&&!PlayerData.HasInventoryItem(ret),"Actual source 08a new fork appears without premature gate/reward.");
        foreach(var w in Retreat((-73f,2.74f,false)))yield return w;int dialogueHP=PlayerData.HP;
        foreach(var w in Press(false))yield return w;
        foreach(var line in first.lines)
        {
            Check(actor.ActiveBeatId==first.id&&actor.ActiveLineId==line.id&&Panel()?.Q<Label>("ConversationSpeaker")?.text==line.speaker&&Panel()?.Q<Label>("ConversationLine")?.text==line.text,"Actual earned source 08a "+first.id+"/"+line.id);
            Check(!stage.Lowered&&door.RouteLocked&&PlayerData.HP==dialogueHP,"Actually safe civil conversation, onward door remains locked.");
            Debug.Log("EARNED SOURCE CIVIL "+line.speaker+": "+line.text);
            foreach(var w in Until(()=>scenic.CanAdvance(actor.ActiveBeatId,actor.ActiveLineId),5,"Actual source scenic action completes before input"))yield return w;
            if(first.id==actor.ActiveBeatId){if(line.id=="01")Check(scenic.ReachedWeapons,"Actual scenic paired weapons reach");if(line.id=="05")Check(scenic.OfferedHand,"Actual Brindle offers hand");if(line.id=="06")Check(scenic.WarrantTaken,"Actual staged warrant handoff");if(line.id=="10")Check(scenic.ReceiptSlid,"Actual receipt slides beneath bars");if(line.id=="12")Check(scenic.ReceiptFolded,"Actual receipt folds");}else{if(line.id=="01")Check(scenic.WarrantReturned,"Actual staged returned warrant");if(line.id=="04")Check(scenic.ReachedLadder,"Actual scenic Brindle stops at ladder");if(line.id=="07")Check(scenic.FinalPalm,"Actual final open glove");}
            ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Civil-"+first.id+"-"+line.id+".png"));yield return .15;
            float cartStart=stage.cart.transform.position.x;
            foreach(var w in Press(false))yield return w;
            if(line.id=="01"){Check(PlayerData.HasTriggeredDiscoverableVisibility(Draft3CivilInterval.CartPassed)&&stage.cart.transform.position.x>cartStart+.05f,"Actual white cart moves through pipe after source action.");ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Civil-Cart-Passes.png"));yield return .15;}
            if(line.id=="05"){yield return .7;Check(stage.grateCollider.enabled&&stage.warrant.activeSelf,"Actual taken hand drops solid grate behind player and shows held warrant.");ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Civil-Solid-Grate.png"));yield return .15;}
            if(line.id=="09")Check(stage.receipt.activeSelf,"Actual guard's receipt appears.");
            if(line.id=="12"){Check(!stage.guard.activeSelf,"Actual portal cue removes guard from scene.");ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Civil-Guard-Portal.png"));yield return .15;}
        }
        Check(PlayerData.HasTriggeredDiscoverableVisibility(Draft3CivilInterval.HingeReady)&&!PlayerData.HasInventoryItem(Draft3CivilInterval.HingeItem),"Actual final line asks for separate hinge input.");
        foreach(var w in PeacefulWalk(-73.1f))yield return w;
        foreach(var w in Press(true))yield return w;
        foreach(var w in Until(()=>stage.Lowered,5,"Actual Millhand input fully lowers grate before awarding passage state."))yield return w;
        Check(stage.grateCollider.enabled&&stage.grateCollider.usedByEffector&&Mathf.Abs(Mathf.DeltaAngle(stage.grate.localEulerAngles.z,-90f))<.2f&&door.RouteLocked,"Actual grate becomes solid ramp while farewell still required.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Civil-Lowered-Ramp.png"));yield return .15;
        float from=Hero().transform.position.x;double end=EditorApplication.timeSinceStartup+10;
        while(Hero().transform.position.x<-72.35f){if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual lowered ramp walk timeout.");Keys(Key.D);yield return .035;}
        Check(Hero().transform.position.x>from+.2f,"Actual held movement climbs along physical ramp.");Keys();yield return .12;
        Check(Vector2.Distance(Hero().transform.position,stage.cast.transform.position)<2.4f,"Actual ramp approach remains near Brindle.");
        foreach(var w in Press(false))yield return w;
        var observed=new List<string>();
        while(actor.ActiveLineId!=null)
        {
            var line=second.lines.Single(x=>x.id==actor.ActiveLineId);observed.Add(line.id);
            Check(Panel()?.Q<Label>("ConversationSpeaker")?.text==line.speaker&&Panel()?.Q<Label>("ConversationLine")?.text==line.text&&line.id!="03","Actual earned Courtesy civil farewell "+line.id);
            Debug.Log("EARNED SOURCE CIVIL "+line.speaker+": "+line.text);
            foreach(var w in Until(()=>scenic.CanAdvance(actor.ActiveBeatId,actor.ActiveLineId),5,"Actual source scenic action completes before input"))yield return w;
            if(first.id==actor.ActiveBeatId){if(line.id=="01")Check(scenic.ReachedWeapons,"Actual scenic paired weapons reach");if(line.id=="05")Check(scenic.OfferedHand,"Actual Brindle offers hand");if(line.id=="06")Check(scenic.WarrantTaken,"Actual staged warrant handoff");if(line.id=="10")Check(scenic.ReceiptSlid,"Actual receipt slides beneath bars");if(line.id=="12")Check(scenic.ReceiptFolded,"Actual receipt folds");}else{if(line.id=="01")Check(scenic.WarrantReturned,"Actual staged returned warrant");if(line.id=="04")Check(scenic.ReachedLadder,"Actual scenic Brindle stops at ladder");if(line.id=="07")Check(scenic.FinalPalm,"Actual final open glove");}
            ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Civil-"+second.id+"-"+line.id+".png"));yield return .15;
            foreach(var w in Press(observed.Count%2==0))yield return w;if(observed.Count>second.lines.Length)throw new InvalidOperationException("Civil farewell did not finish.");
        }
        Check(observed.SequenceEqual(new[]{"01","02","04","05","06","07"})&&stage.FinishedBeat&&stage.Lowered&&!stage.cast.activeSelf&&!stage.warrant.activeSelf&&StoryJournal.IsRecorded("civil-interval-receipt")&&PlayerData.GetInventoryItemCount("JulianGraveWarrant")==1,"Actual Courtesy farewell, returned warrant, durable receipt and physical ramp.");
        Check(door.RouteLocked&&!PlayerData.HasInventoryItem(ret)&&!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName),"Far hatch and Freight Permit not awarded by civil story.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Completed-Civil-Interval.png"));yield return .15;
        Keys(Key.P);yield return .3;Keys();yield return .15;var button=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");Check(Time.timeScale==0&&button!=null,"Actual Save & Quit after civil interval.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}foreach(var w in Arrival("MainMenu"))yield return w;Guard();var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName==road&&disk.inventoryItems.Any(i=>i.itemName==Draft3CivilInterval.HingeItem&&i.count==1)&&disk.inventoryItems.Any(i=>i.itemName==open&&i.count==1)&&disk.inventoryItems.Any(i=>i.itemName=="JulianGraveWarrant"&&i.count==1)&&disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3CivilInterval.Finished)&&!disk.inventoryItems.Any(i=>i.itemName==ret||i.itemName==FreightPermitTerminal.PermitItemName)&&Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories).Length==1,"Actual civil interval persists to road rest, hatch still locked.");
    }
    static IEnumerable<double> ActualKingWage()
    {
        foreach(var w in Arrival(Room))yield return w;Guard();GroundedRest(Room);
        Check(PlayerData.Coins==210&&PlayerData.HP==3&&PlayerData.Energy==20&&PlayerData.InventoryItems.Count==6&&PlayerData.HasInventoryItem("BrindleRoofReturn")&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Collector)&&!PlayerData.HasInventoryItem("JulianGraveWarrant")&&All<CleanPlateScene>().Single().RingExposed,"Actual exact earned Collector archive restores ring without replay; wage and warrant absent.");
        foreach(var w in Retreat((-83.8f,2.74f,false)))yield return w;foreach(var w in Press(false))yield return w;foreach(var w in Arrival(Battlements))yield return w;Guard();
        foreach(var w in Retreat((32f,2.74f,false),(23f,2.74f,false),(14f,2.74f,false),(6.6f,2.74f,false),(-4.8f,2.74f,false),(-8.8f,4.74f,true),(-13.4f,2.74f,true),(-16.8f,2.74f,false),(-20.5f,4.74f,true),(-23.7f,4.74f,false),(-27.2f,2.74f,true),(-28.6f,2.74f,false),(-32.3f,4.74f,true),(-36.8f,4.74f,false),(-40.3f,2.74f,true),(-42.1f,2.74f,false),(-45.3f,1.74f,false),(-47.6f,1.74f,false),(-50.5f,-.26f,false),(-54.2f,1.74f,true),(-55.1f,1.74f,false),(-58.7f,2.74f,true),(-62f,2.74f,false),(-67.65f,2.74f,false),(-72.5f,4.74f,true),(-78f,2.74f,true)))yield return w;
        GroundedRest(Battlements);foreach(var w in Retreat((-83.7f,2.74f,false)))yield return w;foreach(var w in Press(false))yield return w;foreach(var w in Arrival("Castle6"))yield return w;Guard();
        foreach(var w in PeacefulWalk(-74.68f))yield return w;GroundedRest("Castle6");
        var king=All<PersistentConversation>().Single(c=>c.name=="King of Donuts employer");var reward=All<KingSecondWageReveal>().Single();
        foreach(var w in PeacefulWalk(-41.0f))yield return w;
        int coins=PlayerData.Coins,hp=PlayerData.HP;
        Check(!reward.coin.activeInHierarchy&&!PlayerData.HasInventoryItem("JulianGraveWarrant"),"Arrival at King does not prematurely grant warrant or crowns.");
        foreach(var w in Press(false))yield return w;var track=ConversationCatalog.Get("king-contract");var beat=track.beats.Single(b=>b.id=="the-second-wage");var staging=king.GetComponent<Draft3KingWageStaging>();Check(staging!=null,"Actual original second wage scenic props attached.");
        foreach(var line in beat.lines)
        {
            Check(king.ActiveBeatId==beat.id&&king.ActiveLineId==line.id&&Panel()?.Q<Label>("ConversationSpeaker")?.text==line.speaker&&Panel()?.Q<Label>("ConversationLine")?.text==line.text&&!reward.coin.activeInHierarchy&&!PlayerData.HasInventoryItem("JulianGraveWarrant"),"Actual source 08 exact UI "+line.id);
            if(line.id=="01"){foreach(var w in Until(()=>staging.VisibleCrowns==6,4,"Actual six staged crowns before seventh"))yield return w;ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Six-Crowns.png"));yield return .12;}
            foreach(var w in Until(()=>staging.CanAdvance(beat.id,line.id),6,"Actual second wage physical action "+line.id))yield return w;
            if(line.id=="01")Check(staging.VisibleCrowns==7&&staging.CrownsUniform,"Actual seventh staged crown added; all seven match standard coin size.");
            if(line.id=="09")Check(staging.PortraitPresented,"Actual portrait of Julian with unique blue sprinkle presented.");
            if(line.id=="13")Check(staging.BlankSignedWarrant,"Actual blank-name warrant signed.");
            if(line.id=="16")Check(staging.NameWrittenAndSanded,"Actual JULIAN name written and sanded.");
            Check(PlayerData.HP==hp,"Safe second wage scene.");
            Debug.Log("EARNED SOURCE WAGE "+line.speaker+": "+line.text);
            ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"SecondWage-"+line.id+".png"));yield return .12;
            foreach(var w in Press(line.id=="04"||line.id=="08"||line.id=="16"))yield return w;
        }
        Check(ConversationProgress.IsComplete(track,beat)&&PlayerData.GetInventoryItemCount("JulianGraveWarrant")==1&&StoryJournal.IsRecorded("julian-grave-warrant"),"Actual accepted second wage gives unique warrant and story lead.");
        if(!PlayerData.HasCollectedCoinPickup(KingSecondWageReveal.PickupId))foreach(var w in PeacefulWalk(-38f))yield return w;
        yield return .45;Check(PlayerData.HasCollectedCoinPickup(KingSecondWageReveal.PickupId)&&PlayerData.Coins==coins+7,"Actual original seven-crown pickup exactly once.");
        Check(Draft3StoryRoute.StoryBlock(Room,"GarrisonWhiteCartRoad")==""&&Draft3StoryRoute.StoryBlock("Castle3","Castle4")!="","Actual warrant opens route prerequisite but later Civil Interval gates remain.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Wage-Paid.png"));yield return .15;
        Keys(Key.P);yield return .3;Keys();yield return .15;var button=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");Check(Time.timeScale==0&&button!=null,"Actual Save & Quit after second wage.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}foreach(var w in Arrival("MainMenu"))yield return w;Guard();
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName=="Castle6"&&disk.coins==coins+7&&disk.inventoryItems.Any(i=>i.itemName=="JulianGraveWarrant"&&i.count==1)&&disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Wage)&&Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories).Length==1,"Actual earned second wage and warrant persist without duplication.");
    }
    static IEnumerable<double> ActualCollectorReturn()
    {
        foreach(var w in Arrival("GarrisonEastMillRoof"))yield return w;Guard();GroundedRest("GarrisonEastMillRoof");
        Check(PlayerData.Coins==138&&PlayerData.HP==3&&PlayerData.Energy==20&&PlayerData.InventoryItems.Count==5&&PlayerData.GetInventoryItemCount(MillhandPullSwitch.AbilityItemName)==1&&PlayerData.HasTriggeredDiscoverableVisibility(BrindleRoofWatchState.Courtesy)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Watch)&&!PlayerData.HasInventoryItem("BrindleRoofReturn")&&!PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Collector),"Actual earned courtesy save, return gate still latched and Collector not yet met.");
        Check(All<RoomTransition>().Single(d=>d.sceneToLoad==Battlements).RouteLocked,"Actual roof return requires physical release.");
        foreach(var w in Retreat((-20f,2.74f,false),(-8.9f,2.74f,false),(15.3f,2.74f,false),(17.2f,1.74f,false),(20f,-.26f,false),(23.2f,1.74f,true),(25.4f,2.74f,true),(37.8f,2.74f,false)))yield return w;
        Check(!PlayerData.HasInventoryItem("BrindleRoofReturn"),"Travel and earlier Millhand do not open wheel automatically.");
        foreach(var w in Press(true))yield return w;
        Check(PlayerData.HasInventoryItem("BrindleRoofReturn")&&!All<RoomTransition>().Single(d=>d.sceneToLoad==Battlements).RouteLocked,"Actual Millhand-dependent original wheel unbolts Battlements stairs.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Earned-Millhand-Roof-Wheel.png"));yield return .15;
        foreach(var w in Retreat((44f,2.74f,false)))yield return w;foreach(var w in Press(false))yield return w;foreach(var w in Arrival(Battlements))yield return w;Guard();
        Check(!All<RoomTransition>().Single(d=>d.sceneToLoad=="GarrisonEastMillRoof").RouteLocked&&All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"Actual reciprocal roof return with live original Battlements encounters.");
        foreach(var w in Retreat((40.8f,2.74f,false),(44.4f,2.74f,false)))yield return w;foreach(var w in Press(false))yield return w;foreach(var w in Arrival(Room))yield return w;Guard();
        Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy)&&All<CleanPlateScene>().Single().Eligible,"Actual quiet acre return with Collector legitimately eligible.");
        foreach(var w in Retreat((-79f,2.74f,false),(-75.8f,2.74f,false),(-64.7f,2.74f,false)))yield return w;GroundedRest(Room);
        var state=All<CleanPlateScene>().Single();Check(state.collectorActor.activeInHierarchy&&state.cart.activeInHierarchy&&!state.RingExposed&&!PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Collector),"Actual conditional Collector and overturned cart before ring revelation.");
        int hp=PlayerData.HP;foreach(var w in Press(false))yield return w;var track=ConversationCatalog.Get("quiet-acre-collector");var beat=track.beats.Single();var stage=state.collectorActor.GetComponent<Draft3CollectorStaging>();
        Check(stage!=null,"Draft 3 original scenic Collector component attached.");
        foreach(var line in beat.lines)
        {
            Check(state.conversation.ActiveLineId==line.id&&Panel()?.Q<Label>("ConversationSpeaker")?.text==line.speaker&&Panel()?.Q<Label>("ConversationLine")?.text==line.text&&!state.RingExposed,"Actual source 07 exact UI "+line.id);
            if(line.id=="09"){yield return .38;ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Collector-Hand-Emerges.png"));yield return .15;}
            foreach(var w in Until(()=>stage.CanAdvance(beat.id,line.id),6,"Actual Collector physical action "+line.id))yield return w;
            if(line.id=="01")Check(stage.Turned&&stage.VisualPhrases==6,"Actual scenic crouch and turn plus six visual phrase cues (no audio).");
            if(line.id=="09")Check(stage.HandTucked,"Actual gloved hand emerges and withdraws as cart rights.");
            Check(PlayerData.HP==hp,"Collector conversation remains naturally safe with live enemies.");
            Debug.Log("EARNED SOURCE COLLECTOR "+line.speaker+": "+line.text);
            ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Collector-"+line.id+".png"));yield return .15;
            foreach(var w in Press(line.id=="04"||line.id=="08"))yield return w;
        }
        Check(state.Completed&&!state.collectorActor.activeInHierarchy&&StoryJournal.IsRecorded("clean-plate-under-road"),"Actual Collector departs and clue records only after final source line.");
        foreach(var w in Until(()=>state.RingExposed&&!state.cart.activeInHierarchy,5,"Actual overturned cart rights, lowers and exposes brass ring"))yield return w;
        Check(All<RoomTransition>().Single(d=>d.sceneToLoad=="GarrisonWhiteCartRoad").RouteLocked&&!PlayerData.HasInventoryItem("JulianGraveWarrant"),"Actual brass ring still gated by mandatory King wage.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Collector-Ring.png"));yield return .15;
        Keys(Key.P);yield return .3;Keys();yield return .15;var button=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");Check(Time.timeScale==0&&button!=null,"Actual Save & Quit after Collector.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}foreach(var w in Arrival("MainMenu"))yield return w;Guard();
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName==Room&&disk.inventoryItems.Any(i=>i.itemName=="BrindleRoofReturn"&&i.count==1)&&disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Collector)&&disk.triggeredDiscoverableVisibilityKeys.Contains(BrindleRoofWatchState.Courtesy)&&!disk.inventoryItems.Any(i=>i.itemName=="JulianGraveWarrant")&&Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories).Length==1,"Actual earned Collector and roof return persistent, King warrant still absent.");
    }
    static IEnumerable<double> ActualWatch(bool copy)
    {
        foreach(var w in Arrival("GarrisonEastMillRoof"))yield return w;Guard();GroundedRest("GarrisonEastMillRoof");
        Check(PlayerData.Coins==138&&PlayerData.HP==3&&PlayerData.Energy==20&&PlayerData.InventoryItems.Count==5&&PlayerData.GetInventoryItemCount(MillhandPullSwitch.AbilityItemName)==1&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Wrapper)&&!PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Watch),"Exact earned staged prewatch archive restored; both choices still open.");
        foreach(var w in EastMillRoofSmokeTest.EarnedWatchChoice(kb,pad,Get("Root"),Get("Shots"),copy))yield return w;
        Guard();Check(PlayerData.HasTriggeredDiscoverableVisibility(copy?BrindleRoofWatchState.Copy:BrindleRoofWatchState.Courtesy)&&!PlayerData.HasTriggeredDiscoverableVisibility(copy?BrindleRoofWatchState.Courtesy:BrindleRoofWatchState.Copy)&&StoryJournal.IsRecorded("brindle-watch-timetable"),"Actual chosen branch only plus two-sided timetable.");
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var button=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit after chosen watch branch.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        foreach(var w in Arrival("MainMenu"))yield return w;Guard();
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName=="GarrisonEastMillRoof"&&disk.inventoryItems.Count==5&&disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Watch)&&disk.triggeredDiscoverableVisibilityKeys.Contains(copy?BrindleRoofWatchState.Copy:BrindleRoofWatchState.Courtesy)&&!disk.triggeredDiscoverableVisibilityKeys.Contains(copy?BrindleRoofWatchState.Courtesy:BrindleRoofWatchState.Copy)&&Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories).Length==1,"Actual unique choice and unlocked Collector persisted to disposable slot.");
    }
    static IEnumerable<double> ActualBrindleAndBess()
    {
        foreach(var w in Arrival("GarrisonEastMillRoof"))yield return w;Guard();GroundedRest("GarrisonEastMillRoof");
        Check(PlayerSaveSystem.ActiveSlotNumber==1&&PlayerData.Coins==138&&PlayerData.Energy==20&&PlayerData.HP==3&&
            PlayerData.InventoryItems.Count==3&&PlayerData.HasInventoryItem(Permit)&&Hero().CanWallJump&&Hero().CanDash&&!Hero().CanDoubleJump&&
            !PlayerData.HasInventoryItem(BrindleDropCaptain.DuelItem)&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),
            "Actual title loaded exact earned East Mill 020825 save, no early duel or glove.");
        foreach(var w in EastMillRoofSmokeTest.EarnedDuelAndMiller(kb,pad,Get("Root"),Get("Shots")))yield return w;
        Guard();
        Check(PlayerData.HasInventoryItem(BrindleDropCaptain.DuelItem)&&BestiaryProgress.Defeated(BestiaryCatalog.BrindleRoofId)==1&&
            PlayerData.GetInventoryItemCount(MillhandPullSwitch.AbilityItemName)==1&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Yield)&&
            PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Glove)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Wrapper)&&
            !PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Watch)&&All<BrindleRoofWatchState>().Single().WatchAvailable,
            "Actual Brindle victory, yield, Bess Millhand and wrapper complete; watch available but not chosen.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Bess-Wrapper-Before-Watch.png"));yield return .15;
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual pause Save & Quit before watch choice.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        foreach(var w in Arrival("MainMenu"))yield return w;Guard();
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName=="GarrisonEastMillRoof"&&
            disk.inventoryItems.Any(i=>i.itemName==BrindleDropCaptain.DuelItem&&i.count==1)&&disk.inventoryItems.Any(i=>i.itemName==MillhandPullSwitch.AbilityItemName&&i.count==1)&&
            disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Yield)&&disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Wrapper)&&
            !disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Watch)&&!disk.inventoryItems.Any(i=>i.itemName==PlayerData.DoubleJumpPickupItemName)&&
            Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories).Length==1,
            "Actual save preserves unique real Brindle and Bess outcomes before either watch choice.");
    }

    static IEnumerable<double> EnterEastMillAfterDash()
    {
        Check(Hero().CanWallJump&&Hero().CanDash&&!Hero().CanDoubleJump&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName)&&
            PlayerData.HasCompletedGauntlet(new[]{"castle3-first-stack"})&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre),
            "Actual return to Donut Garrison retains legitimately earned Dash, no early Millhand or Double Jump.");
        var annex=All<RoomTransition>().Single(d=>d.sceneToLoad=="CastleMillAnnex");
        Check(!annex.RouteLocked,"Real strict story Annex entrance now unlocks with correctly earned Dash.");
        foreach(var w in PeacefulWalk(annex.transform.position.x))yield return w;
        foreach(var w in Press(false))yield return w;foreach(var w in Arrival("CastleMillAnnex"))yield return w;
        Guard();Check(Hero().CanDash&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"Actual Annex arrival before miller equipment.");
        // The lower floor is continuous except beneath the small original step,
        // so route over the original preserved upper workbench, not through it.
        foreach(var w in Retreat((-67.2f,2.74f,false),(-64.25f,4.84f,true),(-60.5f,6.74f,true),
            (-54.5f,6.74f,false),(-49.8f,6.74f,false),(-45.5f,2.74f,true),(-38f,2.74f,false),(-29.5f,2.74f,false)))yield return w;
        var roof=All<RoomTransition>().Single(d=>d.sceneToLoad=="GarrisonEastMillRoof");
        Check(!roof.RouteLocked&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"Strict roof door actually permits earned Dash before Millhand, not an early grant.");
        foreach(var w in Press(false))yield return w;foreach(var w in Arrival("GarrisonEastMillRoof"))yield return w;
        Guard();Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy)&&
            All<BrindleDropCaptain>().Single().Stage==BrindleDropCaptain.DuelStage.Waiting,"Actual original East Mill entry has live enemies, Brindle still waiting.");
        foreach(var w in Retreat((-72.3f,2.74f,false),(-69.3f,1.74f,false),(-67f,-.26f,false),(-63.5f,1.74f,true),
            (-60.5f,2.74f,true),(-49.5f,2.74f,false)))yield return w;
        GroundedRest("GarrisonEastMillRoof");
        Check(All<BrindleDropCaptain>().Single().Stage==BrindleDropCaptain.DuelStage.Waiting&&!PlayerData.HasInventoryItem(BrindleDropCaptain.DuelItem)&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),
            "Original sole pre-duel East Mill rest reached without fighting Brindle or gifting the miller reward.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Earned-Brindle-Rest.png"));yield return .2;
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit at original East Mill pre-duel rest.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        foreach(var w in Arrival("MainMenu"))yield return w;Guard();
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName=="GarrisonEastMillRoof"&&Vector2.Distance(disk.checkpointRespawnPosition,new Vector2(-49.5f,2.74f))<.2f&&
            disk.inventoryItems.Any(i=>i.itemName==Permit)&&disk.inventoryItems.Any(i=>i.itemName==PlayerData.DashPickupItemName&&i.count==1)&&
            !disk.inventoryItems.Any(i=>i.itemName==BrindleDropCaptain.DuelItem||i.itemName==MillhandPullSwitch.AbilityItemName||i.itemName==PlayerData.DoubleJumpPickupItemName),
            "Actual East Mill snapshot preserves earned Captain/Dash, no Brindle, Millhand or Double Jump yet.");
    }

    static IEnumerable<double> ReturnAndWallJump()
    {
                if(Get("Mode")=="movementWest")
        {
            foreach(var w in Arrival(Room))yield return w;Guard();
            Check(PlayerSaveSystem.ActiveSlotNumber==1&&PlayerData.Coins==47&&PlayerData.Energy==20&&PlayerData.HP==3&&
                PlayerData.InventoryItems.Count==1&&PlayerData.HasInventoryItem(Permit)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Contract)&&
                PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre)&&StoryJournal.IsRecorded(Clue)&&
                PlayerData.HasCollectedCoinPickup("quiet-acre-west")&&PlayerData.HasCollectedCoinPickup("quiet-acre-east")&&
                !Hero().CanWallJump&&!Hero().CanDash&&!Hero().CanDoubleJump,"Actual title loaded the byte-identical earned west-return rest from 005900, not a fabricated fixture.");
            GroundedRest(Room);
        }
        else
        {
            foreach(var w in Arrival(Cross))yield return w;
            Guard();
        bool postDash=Get("Mode")=="movementPostDashGarrison";
        Check(PlayerSaveSystem.ActiveSlotNumber==1&&PlayerData.Coins==(postDash?103:43)&&PlayerData.Energy==(postDash?20:14)&&PlayerData.HP==PlayerData.MaxHP&&PlayerData.MaxHP==3&&
            PlayerData.HasInventoryItem(Permit)&&PlayerData.InventoryItems.Count==(postDash?3:1)&&Draft3StoryRoute.Enabled&&
            PlayerData.HasTriggeredDiscoverableVisibility(Draft3OpeningCinematic.Complete)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Contract)&&
            PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre)&&StoryJournal.IsRecorded(Clue)&&
            Hero().CanWallJump==postDash&&Hero().CanDash==postDash&&!Hero().CanDoubleJump,"Actual title load retained exact chosen earned Crossroads coins, energy, story and abilities; ordinary checkpoint load restored full HP.");
        GroundedRest(Cross);
        Check(All<RoomTransition>().Single(d=>d.sceneToLoad=="Castle3").RouteLocked!=postDash,"Actual First Stack gate agrees with earned movement.");
        var back=All<RoomTransition>().Single(d=>d.sceneToLoad==Room);
        Check(!back.RouteLocked,"Actually earned pedestrian gate allows return to Acre.");
        foreach(var w in PeacefulWalk(back.transform.position.x))yield return w;
        foreach(var w in Press(false))yield return w;
        foreach(var w in Arrival(Room))yield return w;
        Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy)&&StoryJournal.IsRecorded(Clue),"Actual reverse entry preserves story, active encounters and earned permit.");
        foreach(var w in Retreat((34.8f,2.74f,false),(29.3f,2.74f,false),(26.7f,1.74f,false)))yield return w;
        var lift=Lift();foreach(var w in Until(()=>lift.CurrentPosition.y>8,25,"Wait for actual east trench to clear on reverse leg"))yield return w;
        foreach(var w in Retreat((23.15f,-.26f,false),(22.1f,-.26f,false),(21.1f,1.74f,true),(18.2f,2.74f,true),
             (12f,2.74f,false),(-1.4f,2.74f,false),(-4.3f,1.74f,false),(-6.3f,-.26f,false),(-8f,-.26f,false),
             (-13.1f,1.74f,true),(-15.4f,2.74f,true),(-30f,2.74f,false),(-46.5f,2.74f,false),
             (-49.4f,1.74f,false),(-51.2f,-.26f,false),(-52.5f,-.26f,false),(-56f,1.74f,true),(-58.5f,2.74f,true),
             (-70f,2.74f,false),(-79f,2.74f,false)))yield return w;
        GroundedRest(Room);
        }
        Check(PlayerData.HasCollectedCoinPickup("quiet-acre-west")&&PlayerData.HasCollectedCoinPickup("quiet-acre-east"),"Both prior actually earned reserves remain collected.");
        foreach(var w in Retreat((-83.8f,2.74f,false)))yield return w;
        foreach(var w in Press(false))yield return w;
        foreach(var w in Arrival(Battlements))yield return w;
        Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy)&&UnityEngine.Object.FindAnyObjectByType<Draft3BattlementPip>()==null,"Return battlement has original live enemies and no duplicate story runner.");
        foreach(var w in Retreat((32f,2.74f,false),(23f,2.74f,false),(14f,2.74f,false),(6.6f,2.74f,false),(-4.8f,2.74f,false),(-8.8f,4.74f,true),(-13.4f,2.74f,true),(-16.8f,2.74f,false),(-20.5f,4.74f,true),(-23.7f,4.74f,false),(-27.2f,2.74f,true),(-28.6f,2.74f,false),(-32.3f,4.74f,true),(-36.8f,4.74f,false),(-40.3f,2.74f,true),(-42.1f,2.74f,false),
             (-45.3f,1.74f,false),(-47.6f,1.74f,false),(-50.5f,-.26f,false),(-54.2f,1.74f,true),(-55.1f,1.74f,false),
             (-58.7f,2.74f,true),(-62f,2.74f,false),(-67.65f,2.74f,false),(-72.5f,4.74f,true),(-78f,2.74f,true)))yield return w;
        GroundedRest(Battlements);
        foreach(var w in Retreat((-83.7f,2.74f,false)))yield return w;
        foreach(var w in Press(false))yield return w;
        foreach(var w in Arrival("Castle6"))yield return w;
        foreach(var w in PeacefulWalk(-74.68f))yield return w;
        GroundedRest("Castle6");
        if(Get("Mode")=="movementPostDashGarrison"){foreach(var w in EnterEastMillAfterDash())yield return w;yield break;}
        var early=All<RoomTransition>().Single(d=>d.sceneToLoad=="CastleStart");
        Check(!early.RouteLocked&&!Hero().CanWallJump&&!Hero().CanDash&&!Hero().CanDoubleJump,"Returned peacefully, no new movement ability granted.");
        foreach(var w in PeacefulWalk(early.transform.position.x))yield return w;
        foreach(var w in Press(false))yield return w;
        foreach(var w in Arrival("CastleStart"))yield return w;
        Check(!Draft3OpeningCinematic.InProgress&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3OpeningCinematic.Complete),"Original one-time opening does not replay on real return.");
        foreach(var w in Retreat((-74.7f,2.74f,false),(-69.2f,2.74f,true),(-64f,2.74f,false),(-59f,2.74f,true),
            (-56f,2.74f,false),(-51f,2.74f,true),(-49.2f,4.74f,true),(-46f,6.74f,true),(-44.8f,6.74f,false)))yield return w;
        Check(Hero().CanWallJump&&PlayerData.GetInventoryItemCount(PlayerData.WallJumpPickupItemName)==1&&!Hero().CanDash&&!Hero().CanDoubleJump,
            "Actual visible wall jump pickup earned exactly once, no Dash or Double Jump.");
        ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-WallJump.png"));yield return .2;
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual pause Save & Quit after earned Wall Jump.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        foreach(var w in Arrival("MainMenu"))yield return w;Guard();
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName=="Castle6"&&disk.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Acre)&&
            disk.inventoryItems.Count(i=>i.itemName==PlayerData.WallJumpPickupItemName&&i.count==1)==1&&
            !disk.inventoryItems.Any(i=>i.itemName==PlayerData.DashPickupItemName||i.itemName==PlayerData.DoubleJumpPickupItemName)&&
            disk.inventoryItems.Any(i=>i.itemName==Permit)&&Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories).Length==1,
            "Actual disk preserves earned Wall Jump and battlefield story, with no early Dash/Double Jump, sole Garrison checkpoint.");
    }

    static IEnumerable<double> BattlementsTrail()
    {
        damageTaken=deathCount=healthRecovered=handledDeaths=attackAttempts=0;previousHp=PlayerData.HP;int initialDefeats=TotalDefeats();
        PlayerData.PlayerDied+=CountDeath;
        try{
            foreach(var w in CombatMove(-78f,2.74f,false))yield return w;
            GroundedRest(Battlements);
            var route=new[]{(-74.8f,4.74f,true),(-67.65f,2.74f,true),(-62f,2.74f,false),(-58.7f,2.74f,false),
              (-55.1f,1.74f,true),(-54.2f,1.74f,false),(-50.5f,-.26f,false),(-47.6f,1.74f,true),(-45.3f,1.74f,false),
              (-42.1f,2.74f,true),(-40.3f,2.74f,false),(-36.8f,4.74f,true),(-33.5f,4.74f,false),(-27.2f,2.74f,false),
              (-23.7f,4.74f,true),(-16.8f,2.74f,true),(-14.5f,2.74f,false),(-11f,4.74f,true),
              (-4.8f,2.74f,true),(6.6f,2.74f,false),(14f,2.74f,false),(23f,2.74f,false),(32f,2.74f,false),(40.8f,2.74f,false),(44.4f,2.74f,false)};
            // This later return can take the original alternate upper rampart,
            // rather than pushing through the same now-repopulated trench.
            // Geometry was independently witnessed in GarrisonBattlementSmokeTest;
            // this route keeps every normal enemy active and uses real sword inputs.
            if(Get("Mode")=="movementCivil")route=new[]{(-76.5f,2.74f,false),(-73.2f,4.74f,true),(-69.8f,4.74f,false),
                (-65.7f,6.74f,true),(-61.2f,6.74f,false),(-57.3f,8.74f,true),(-53.2f,8.74f,false),(-49.3f,10.74f,true),(-45.2f,10.74f,false),
                (-41.3f,12.74f,true),(-37.2f,12.74f,false),(-33.3f,14.74f,true),(-28.5f,14.74f,false),(-24.4f,12.74f,true),(-19.3f,12.74f,false),
                (-15.3f,10.74f,true),(-11.2f,10.74f,false),(-7.3f,12.74f,true),(-3.2f,12.74f,false),(.7f,14.74f,true),(2.3f,14.74f,false),
                (6.6f,2.74f,false),(14f,2.74f,false),(23f,2.74f,false),(32f,2.74f,false),(40.8f,2.74f,false),(44.4f,2.74f,false)};
            do
            {
                restartTrail=false;
                foreach(var t in route)
                {
                    bool alternate=false;
                    if(Get("Mode")=="movementCivil"&&Mathf.Abs(t.Item1+49.3f)<.05f)
                    {
                        // The rook can knock Robin from the upper bridge into the real trench.
                        // Once the original trench raider is actually defeated and Robin lands,
                        // proceed organically through the lower exit instead of demanding a
                        // nine-unit upward jump from the bottom. No enemy or motion state written.
                        bool LowerLanding(){var h=Hero();var pos=h.transform.position;return h.isGrounded&&pos.x>-55.2f&&pos.x<-42.4f&&pos.y<3.1f&&!All<EnemyBase>().Any(e=>e.name=="Trench raider"&&e.gameObject.activeInHierarchy&&e.hp>0);}
                        foreach(var w in CombatMove(t.Item1,t.Item2,t.Item3,()=>alternate=LowerLanding()))yield return w;
                        if(restartTrail)break;
                        if(alternate)
                        {
                            Check(LowerLanding(),"Actual battle redirected Robin safely onto original lower trench route after defeating raider.");
                            ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Actual-Rampart-Fallback-Trench.png"));yield return .15;
                            foreach(var q in new[]{(-47.6f,1.74f,true),(-45.3f,1.74f,false),(-42.1f,2.74f,true),(-40.3f,2.74f,false),(-36.8f,4.74f,true),(-33.5f,4.74f,false),(-27.2f,2.74f,false),(-23.7f,4.74f,true),(-16.8f,2.74f,true),(-14.5f,2.74f,false),(-11f,4.74f,true),(-4.8f,2.74f,true),(6.6f,2.74f,false),(14f,2.74f,false),(23f,2.74f,false),(32f,2.74f,false),(40.8f,2.74f,false),(44.4f,2.74f,false)}){foreach(var w in CombatMove(q.Item1,q.Item2,q.Item3))yield return w;if(restartTrail)break;}
                            break;
                        }
                    }
                    else foreach(var w in CombatMove(t.Item1,t.Item2,t.Item3))yield return w;
                    if(restartTrail)break;
                }
            }while(restartTrail);
            Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"Battlements actual physical route retains active encounters.");
            Debug.Log($"DRAFT3 EARNED BATTLEMENTS MEASUREMENTS: damage {damageTaken}, recovered {healthRecovered}, deaths {deathCount}, retries {handledDeaths}, sword attempts {attackAttempts}, defeats {TotalDefeats()-initialDefeats}.");
            foreach(var w in Press(false))yield return w;
        }finally{PlayerData.PlayerDied-=CountDeath;}
    }

    static int damageTaken,deathCount,previousHp,healthRecovered,handledDeaths,attackAttempts;static bool restartTrail;
    static void CountDeath(){deathCount++;}
    static void TrackDamage()
    {
        var now=PlayerData.HP;if(now<previousHp){damageTaken+=previousHp-now;var h=Hero();if(h!=null){var e=Threat(7);Debug.Log($"DRAFT3 EARNED ACRE QA: actual damage at {h.transform.position}, near {(e!=null?e.name:"no close enemy")}, hp {previousHp}->{now}.");}}else if(now>previousHp)healthRecovered+=now-previousHp;previousHp=now;
    }
    static int TotalDefeats()=>BestiaryCatalog.Species.Sum(s=>BestiaryProgress.Defeated(s.Id));
    static EnemyBase Threat(float maxX=4.5f)
    {
        var p=Hero().transform.position;
        return All<EnemyBase>().Where(e=>e!=null&&e.gameObject.activeInHierarchy&&e.hp>0&&
            BestiaryCatalog.Resolve(e)!=null&&
            (Mathf.Abs(e.transform.position.y-p.y)<1.8f||InSwordReach(e,p))&&Mathf.Abs(e.transform.position.x-p.x)<maxX)
            .OrderBy(e=>Mathf.Abs(e.transform.position.x-p.x)).FirstOrDefault();
    }
    static EnemyBase BelowThreat()
    {
        var h=Hero();if(h.isGrounded||h.GetComponent<Rigidbody2D>().linearVelocity.y>.4f)return null;
        var p=h.transform.position;
        return All<EnemyBase>().Where(e=>e!=null&&e.gameObject.activeInHierarchy&&e.hp>0&&BestiaryCatalog.Resolve(e)!=null&&
            Mathf.Abs(e.transform.position.x-p.x)<1.85f&&p.y-e.transform.position.y>1.4f&&p.y-e.transform.position.y<3.8f)
            .OrderBy(e=>Mathf.Abs(e.transform.position.x-p.x)).FirstOrDefault();
    }

    static IEnumerable<double> EnemyOnTrail()
    {
        Guard();
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Real entry to Quiet Acre with all encounters enabled.");
        Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"No encounter zones disabled.");
        Check(!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName)&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"Base equipment only.");
        int initialDefeats=TotalDefeats();damageTaken=deathCount=healthRecovered=handledDeaths=attackAttempts=0;previousHp=PlayerData.HP;
        PlayerData.PlayerDied+=CountDeath;
        try
        {
            // Meet Pip normally to test the quiet portion even with all later
            // combat present; this is not a fixture grant of the journal item.
            foreach(var w in Move(-75.8f,2.74f,false)){yield return w;TrackDamage();}
            var track=ConversationCatalog.Get("pip-quiet-acre");var beat=track.beats.Single(b=>b.id=="the-quiet-acre");
            foreach(var w in Press(false)){yield return w;TrackDamage();}
            foreach(var line in beat.lines)
            {
                Check(Pip().ActiveLineId==line.id,"Source 03 actual line ID "+line.id);
                var panel=Panel();var speaker=panel?.Q<Label>("ConversationSpeaker");var body=panel?.Q<Label>("ConversationLine");
                Check(speaker!=null&&body!=null&&speaker.text==line.speaker&&body.text==line.text,"Actual source 03 on-screen speaker/text "+line.speaker+": "+line.text);
                if(line.id=="06")
                {
                    var stage=Pip().GetComponent<Draft3QuietAcreStaging>();
                    Check(stage!=null&&stage.IsReacting&&stage.PipLooksAtCrow,"Actual source 03 Pip turns toward scenic crow.");
                    Vector3 first=stage.CrowPosition;float firstPull=stage.StringPull;
                    foreach(var w in Until(()=>Vector3.Distance(first,stage.CrowPosition)>.015f||Mathf.Abs(firstPull-stage.StringPull)>.1f,4,"Actual perched crow tugs its visible linen string.")){yield return w;TrackDamage();}
                    foreach(var w in Until(()=>stage.StringPull>.65f,3,"Capture visible thread at real tug peak.")){yield return w;TrackDamage();}
                }
                ScreenCapture.CaptureScreenshot(Path.Combine(Get("Shots"),"Source03-"+line.id+".png"));
                yield return .18;TrackDamage();
                foreach(var w in Press(line.id=="02"||line.id=="04")){yield return w;TrackDamage();}
            }
            Check(StoryJournal.IsRecorded(Clue)&&deathCount==0,"Actual field conversation ends safely.");
            var inRoom=All<EncounterActivationZone>().Length;
            var route=new[]{(-58.5f,2.74f,false),(-56f,1.74f,false),(-52.5f,-.26f,true),(-51.2f,-.26f,false),(-49.4f,1.74f,true),(-46.5f,2.74f,true),(-15.4f,2.74f,false),(-13.1f,1.74f,false),(-8f,-.26f,true),(-6.3f,-.26f,false),(-4.3f,1.74f,true),(-1.4f,2.74f,true),(18.2f,2.74f,false),(20.2f,1.74f,false)};
            bool permitEarned=false,complete=false;
            while(!complete)
            {
                restartTrail=false;
                foreach(var t in route){foreach(var w in CombatMove(t.Item1,t.Item2,t.Item3))yield return w;if(restartTrail)break;}
                if(restartTrail){Debug.Log("DRAFT3 EARNED ACRE QA: replaying the complete route from the room's only checkpoint.");continue;}
                Check(PlayerData.HasCollectedCoinPickup("quiet-acre-west"),"Enemy-on traversal earns western reserve.");
                var lift=Lift();foreach(var w in Until(()=>lift.CurrentPosition.y>8,20,"Wait for actual empty east trench")){yield return w;TrackDamage();}
                foreach(var w in CombatMove(23.15f,-.26f,false))yield return w;if(restartTrail)continue; foreach(var w in CombatMove(22.1f,-.26f,false))yield return w;if(restartTrail)continue;
                Check(PlayerData.HasCollectedCoinPickup("quiet-acre-east"),"Enemy-on descent earns eastern reserve.");
                foreach(var w in Until(()=>lift.CurrentPosition.y<-1.0f,22,"Actual lower lift arrival")){yield return w;TrackDamage();}
                foreach(var w in Board(lift)){yield return w;TrackDamage();}
                foreach(var w in Until(()=>lift.CurrentPosition.y>14,25,"Actual ride to upper ledge")){yield return w;TrackDamage();}
                Check(Mathf.Abs(Hero().transform.position.y-lift.CurrentPosition.y-2.24f)<.95f,"Actual passenger remains on moving deck.");
                Keys(Key.Space);yield return .15;TrackDamage();foreach(var w in CombatMove(27.6f,18.74f,true))yield return w;if(restartTrail)continue;
                foreach(var t in new[]{(30.5f,18.74f,false),(31.8f,6.74f,false),(34.8f,2.74f,false)}){foreach(var w in CombatMove(t.Item1,t.Item2,t.Item3))yield return w;if(restartTrail)break;}
                if(restartTrail)continue;
                Check(PlayerData.HasInventoryItem(Permit)==permitEarned&&All<EncounterActivationZone>().Length==inRoom&&All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"All encounter zones remain enabled; return permit only earned by prior real interaction.");
                if(!permitEarned){foreach(var w in Press(false))yield return w;Check(PlayerData.HasInventoryItem(Permit),"Real lever grants return.");permitEarned=true;}
                foreach(var w in CombatMove(39.4f,2.74f,false))yield return w;if(restartTrail)continue;
                complete=true;
            }
            Check(TotalDefeats()>initialDefeats,"At least one real local enemy defeat is recorded in Bestiary.");
            Debug.Log($"QUIET ACRE ENEMY-ON MEASUREMENTS: damage {damageTaken}, health regained {healthRecovered}, deaths {deathCount}, genuine retries {handledDeaths}, attack attempts {attackAttempts}, defeats {TotalDefeats()-initialDefeats} before actual exit.");
            foreach(var w in Press(false))yield return w;yield return 2.5;
            Check(SceneManager.GetActiveScene().name==Cross&&Hero().isGrounded,"Actual continuous enemy-on route reaches Castle Crossroads.");
        }
        finally { PlayerData.PlayerDied-=CountDeath;Debug.Log($"QUIET ACRE ENEMY-ON FINAL: damage {damageTaken}, health regained {healthRecovered}, deaths {deathCount}, genuine retries {handledDeaths}, attack attempts {attackAttempts}, defeats {TotalDefeats()-initialDefeats}; no HP or ability grants, genuine isolated active save."); }
    }

    static IEnumerable<double> RetryGenuineDeath(bool requireClue=true)
    {
        Keys();InputSystem.QueueStateEvent(pad,new GamepadState());
        string scene=SceneManager.GetActiveScene().name;
        var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();Vector3 anchor;
        if(gm==null||!gm.TryGetCurrentRespawnPosition(out anchor))throw new InvalidOperationException("No actual checkpoint after combat death.");
        var sceneHandle=SceneManager.GetActiveScene().handle;
        double end=EditorApplication.timeSinceStartup+15;
        while(SceneManager.GetActiveScene().handle==sceneHandle||Hero()==null||Hero().isDead||PlayerData.HP<=0)
        {if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Natural death did not reload real checkpoint.");yield return .035;TrackDamage();}
        while(!Hero().isGrounded&&EditorApplication.timeSinceStartup<end){yield return .035;TrackDamage();}
        Check(SceneManager.GetActiveScene().name==scene&&Vector2.Distance(Hero().transform.position,anchor)<2f,"Natural death returned to actual "+scene+" checkpoint "+Hero().transform.position);
        handledDeaths++;Check(handledDeaths<=3,"At most three natural retries per route; never hide a death loop.");
        Guard();Check(PlayerSaveSystem.ActiveSlotNumber==1&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Contract)&&
           (scene!=Room||!requireClue||StoryJournal.IsRecorded(Clue)),"Real death preserved earned contract, narrative and isolated save root.");
    }
    static readonly System.Reflection.FieldInfo SwordFlag=typeof(JonCharacterController).GetField("isAttacking",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic),PogoFlag=typeof(JonCharacterController).GetField("isPogoing",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static bool Performing(System.Reflection.FieldInfo flag)=>flag!=null&&Hero()!=null&&(bool)flag.GetValue(Hero());
    static bool InSwordReach(EnemyBase e,Vector2 p)
    {
        if(e==null)return false;var b=e.GetComponent<Collider2D>();if(b==null)return false;
        float dir=e.transform.position.x>=p.x?1:-1;
        // Compare against the authored hero prefab's existing real 3.2 x 1.5 blade rectangle.
        return b.bounds.Intersects(new Bounds(new Vector3(p.x+dir*1.5f,p.y-.4f,b.bounds.center.z),new Vector3(3.2f,1.5f,1)));
    }
    static IEnumerable<double> CombatMove(float x,float y,bool jump,Func<bool> acceptActualAlternative=null)
    {
        // Fight with ordinary sword input even during a short descent or
        // landing: waiting for isGrounded let the first beetle repeatedly
        // pin the player against a trench step. Never disable an encounter,
        // grant health/abilities or teleport between route waypoints.
        double end=EditorApplication.timeSinceStartup+42;bool started=false;double stable=-1;bool shortHop=SceneManager.GetActiveScene().name==Room&&jump&&Mathf.Abs(x+8f)<.05f&&y<0;float jumpBegin=-1;
        while(true)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Enemy-on movement timeout toward "+x+","+y);
            if(deathCount>handledDeaths){foreach(var w in RetryGenuineDeath())yield return w;restartTrail=true;yield break;}
            var h=Hero();var p=h.transform.position;var enemy=Threat();
            if(h.isGettingHit){Keys();stable=-1;yield return .035;TrackDamage();continue;}
            if(acceptActualAlternative!=null&&acceptActualAlternative()){Keys();TrackDamage();Check(h.isGrounded,"Actual alternate landing after live combat.");yield break;}
            if(h.isGrounded&&enemy==null&&PlayerData.HP==1&&PlayerData.Energy>=5)
            {
                // Use earned energy for the existing healing magic only in a safe gap.
                Keys();InputSystem.Update();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));InputSystem.Update();
                yield return .15;TrackDamage();InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();
                float healedBy=Time.time+.7f;while(Time.time<healedBy){yield return .025;TrackDamage();}continue;
            }
            if(BelowThreat()!=null&&!Performing(SwordFlag)&&!Performing(PogoFlag))
            {
                // Use the real base down-sword when descending onto a beetle,
                // not a fake hit or inflated horizontal reach. Keep steering
                // on the next step after the actual pogo input releases.
                var below=BelowThreat();int oldHp=below!=null?below.hp:0;string target=below!=null?below.name:"none";
                Keys(Key.Q);InputSystem.Update();attackAttempts++;stable=-1;float until=Time.time+.12f;while(Time.time<until&&!Performing(PogoFlag)&&deathCount==handledDeaths){yield return .016;TrackDamage();}
                Keys();InputSystem.Update();yield return .03;TrackDamage();Debug.Log($"DRAFT3 EARNED ACRE QA: actual down-sword at {p}, target {target}, hp {oldHp}->{(below!=null?below.hp:0)}.");continue;
            }
            if(enemy!=null&&!Performing(PogoFlag)&&!Performing(SwordFlag))
            {
                var direction=enemy.transform.position.x>=p.x?Key.D:Key.A;
                // The primary pad West sword is a genuine gameplay action,
                // proven in the existing local-combat fixture. Do not reset
                // input actions or inject damage; use real press and release.
                stable=-1;
                if(!InSwordReach(enemy,p))
                {
                    // Approach only until the real blade rectangle meets the target.
                    // Never spend a stationary attack cooldown swinging at empty space.
                    Keys(direction);InputSystem.Update();yield return .022;TrackDamage();continue;
                }
                string name=enemy.name;int old=enemy.hp;
                Keys(direction);InputSystem.Update();float face=Time.time+.024f;while(Time.time<face&&deathCount==handledDeaths){yield return .012;TrackDamage();}
                if(deathCount>handledDeaths||enemy==null)continue;
                if(!InSwordReach(enemy,Hero().transform.position))continue;
                // Use the exact controller West action proven in the title
                // opening and other actual-input tests. Refuse a disabled
                // gameplay action rather than granting damage or health.
                var attack=InputSystem.actions.FindAction("Attack");
                Check(attack!=null&&attack.enabled,"Normal player Attack action enabled in encounter.");
                attack.Disable();attack.Enable();
                Keys();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();
                attackAttempts++;float begin=Time.time+.26f;
                while(!Performing(SwordFlag)&&Time.time<begin&&deathCount==handledDeaths&&!Hero().isGettingHit){yield return .012;TrackDamage();}
                bool swing=Performing(SwordFlag);
                InputSystem.QueueStateEvent(pad,new GamepadState());Keys();InputSystem.Update();yield return .018;TrackDamage();
                if(!swing&&!Hero().isGettingHit&&deathCount==handledDeaths)throw new InvalidOperationException("Real West input did not start ordinary attack; action controls="+attack.controls.Count+" at "+Hero().transform.position);
                Debug.Log($"DRAFT3 EARNED ACRE QA: actual sword at {Hero().transform.position}, target {name}, hp {old}->{(enemy!=null?enemy.hp:0)}.");
                while(Performing(SwordFlag)&&deathCount==handledDeaths&&!Hero().isGettingHit){yield return .018;TrackDamage();}
                continue;
            }
            if(Performing(SwordFlag)){Keys();InputSystem.Update();yield return .018;TrackDamage();continue;}
            // If real combat or imprecise steering knocks Robin down a step,
            // jump back to the target shelf with ordinary input. No teleport
            // or donated health. The final actual landing assertion is unchanged.
            if(h.isGrounded&&y-p.y>.9f&&Mathf.Abs(p.x-x)<3.2f)
            {
                stable=-1;Keys();InputSystem.Update();yield return .06;TrackDamage();
                Keys(p.x<x?Key.D:Key.A,Key.Space);InputSystem.Update();yield return .18;TrackDamage();Keys();InputSystem.Update();yield return .08;TrackDamage();started=true;continue;
            }
            if(Mathf.Abs(p.x-x)<.42f&&(!jump||started))
            {
                Keys();if(h.isGrounded&&Mathf.Abs(p.y-y)<.9f)
                {
                    if(stable<0)stable=EditorApplication.timeSinceStartup;
                    double hold=SceneManager.GetActiveScene().name==Battlements&&(Mathf.Abs(x+74.8f)<.1f||Mathf.Abs(x+23.7f)<.1f||Mathf.Abs(x+11f)<.1f)?.07:.3;if(EditorApplication.timeSinceStartup-stable>hold)break;
                }
                else stable=-1;
                yield return .035;TrackDamage();continue;
            }
            stable=-1;
            if(Mathf.Abs(p.x-x)<.25f&&jump&&!started){Keys(Key.Space);started=true;yield return .18;TrackDamage();continue;}
            var dir=p.x<x?Key.D:Key.A;
            if(jump&&jumpBegin<0)jumpBegin=Time.time;
            // The second trench has an overhead ledge. A full held jump
            // catches that upper path; a short real press keeps the intended
            // lower route, and leaves room for a timed down strike.
            Keys(jump&&(!shortHop||Time.time-jumpBegin<.065f)?new[]{dir,Key.Space}:new[]{dir});InputSystem.Update();started=true;yield return .025;TrackDamage();
        }
        Keys();var finalPosition=Hero().transform.position;Check(deathCount==handledDeaths&&Mathf.Abs(finalPosition.x-x)<1&&Mathf.Abs(finalPosition.y-y)<.9f&&Hero().isGrounded,"Enemy-on actual landing "+finalPosition+" expected "+x+","+y);
    }


    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+17;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.25f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual movement timeout "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.25f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(y-start.y)>8?2.7:1.1;var p=Hero().transform.position;Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> JumpThen(float x,float y){Keys(Key.Space);yield return .15;foreach(var w in Move(x,y,true))yield return w;}
    static IEnumerable<double> Board(MovingPlatform2D lift){double end=EditorApplication.timeSinceStartup+8;while(Mathf.Abs(Hero().transform.position.x-lift.CurrentPosition.x)>.25f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Board timeout "+lift.name);Keys(Hero().transform.position.x<lift.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return 1;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-lift.CurrentPosition.y-2.24f)<.95f,"Actual jump boards "+lift.name);}
    static IEnumerable<double> Press(bool controller){if(controller){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));yield return .25;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .22;}else{Keys(Key.E);yield return .25;Keys();yield return .22;}}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .65;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string label){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timed out");yield return .035;}Check(true,label);}

}
#endif





























