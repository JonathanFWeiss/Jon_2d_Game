#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine.UIElements;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

/// <summary>Continue a byte-for-byte copy ONLY of a previous actual menu-created
/// isolated movement-progression slot, through the actual Load Game menu.
/// No player placement, death/hp edits, enemy disabling, scene loading in play,
/// or fixture rewards. This is an automated, enemy-on continuation, not human QA.</summary>
[InitializeOnLoad]
public static class EarnedOpeningContinuationQA
{
    const string Prefix="BreakfastWar.EarnedOpeningRouteQA.",RootKey="BreakfastWar.QA.SaveRoot",Result="EARNED OPENING CONTINUATION SMOKE TEST";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;
    static string Get(string k)=>SessionState.GetString(Prefix+k,"");static void Set(string k,string v)=>SessionState.SetString(Prefix+k,v);
    static bool Active=>Get("Stage")!="";
    static EarnedOpeningContinuationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static bool Has(PlayerSaveData d,string s)=>d.inventoryItems!=null&&d.inventoryItems.Exists(i=>i!=null&&i.itemName==s&&i.count==1);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Opening Continuation")]
    static void Start()=>StartRoute(false);
    [MenuItem("Tools/Opening Chapter/Run Isolated No-Double Opening Continuation")]
    static void StartNoDouble()=>StartRoute(false);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Eastern Rest Reload")]
    static void StartEast()=>StartRoute(true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Eastern Gauntlet")]
    static void StartBattle()=>StartRoute(true,true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Crossroads Arrival")]
    static void StartCrossroads()=>StartRoute(true,false,true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Crossroads West Recovery")]
    static void StartCrossroadsWest()=>StartRoute(true,false,true,true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Crossroads Junction")]
    static void StartJunction()=>StartRoute(true,false,false,false,true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Crossroads Lava Crossing")]
    static void StartLava()=>StartRoute(true,false,false,false,true,true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned First Stack Arrival")]
    static void StartFirstStack()=>StartRoute(true,false,false,false,true,true,true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned First Stack Duel")]
    static void StartCaptain()=>StartRoute(true,false,false,false,true,false,false,true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Signal Base")]
    static void StartSignalBase()=>StartRoute(true,signalBase:true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Signal Ascent")]
    static void StartSignalAscent()=>StartRoute(true,signalAscent:true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Signal Summit")]
    static void StartSignalSummit()=>StartRoute(true,signalSummit:true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Depot Permit")]
    static void StartDepotPermit()=>StartRoute(true,depotPermit:true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Depot Hoist")]
    static void StartDepotHoist()=>StartRoute(true,depotHoist:true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Cargo Lift")]
    static void StartCargoLift()=>StartRoute(true,cargoLift:true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Customs") ]
    static void StartCustoms()=>StartRoute(true,customs:true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned North Railhead")]
    static void StartRailhead()=>StartRoute(true,railhead:true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Pressure Valve")]
    static void StartPressureValve()=>StartRoute(true,pressureValve:true);
    [MenuItem("Tools/Adventure QA/Run Isolated Earned Pressure Gallery")]
    static void StartPressureGallery()=>StartRoute(true,pressureGallery:true);
    [MenuItem("Tools/Draft 3 Opening/Run Earned Four Wave Gauntlet")]
    static void StartStrictGauntlet()=>StartExactStrict(
        "Backups/Draft3EarnedEastRestFixture-20261227-012221/player-slot-1.json",
        "BC2B444822B485E23904EA06B2D134CDB93A57D03912FDC17E0F4AF7983F64E4",
        "gauntlet","CastleStart",new Vector2(54.2f,5.74f),75);
    [Serializable] sealed class StrictNextWitness { public string source,sha256,mode;public int coins; }
    [MenuItem("Tools/Draft 3 Opening/Run Next Earned Strict Stage")]
    static void StartStrictNext()
    {
        const string manifest="Docs/Draft3StrictNextEarnedWitness.json";
        if(!File.Exists(manifest)){Debug.LogError("No verified next strict story witness has been recorded.");return;}
        var witness=JsonUtility.FromJson<StrictNextWitness>(File.ReadAllText(manifest));
        if(witness==null||string.IsNullOrEmpty(witness.source)||!witness.source.Replace('\\','/').StartsWith("Backups/Draft3Earned",StringComparison.Ordinal)||
            string.IsNullOrEmpty(witness.sha256)||witness.sha256.Length!=64){Debug.LogError("Strict next witness is not an explicit archived SHA-bound story fixture.");return;}
        switch(witness.mode)
        {
            case "west": StartExactStrict(witness.source,witness.sha256,"west","CastleStart",new Vector2(54.2f,5.74f),witness.coins);break;
            case "junction": StartExactStrict(witness.source,witness.sha256,"junction","Castle2",new Vector2(-75f,2.74f),witness.coins);break;
            case "captain": StartExactStrict(witness.source,witness.sha256,"captain","Castle3",new Vector2(-57.4f,2.74f),witness.coins);break;
            case "depot-hoist": StartExactStrict(witness.source,witness.sha256,"depot-hoist","Castle9",new Vector2(-72.27817f,2.73775f),witness.coins);break;
            case "customs": StartExactStrict(witness.source,witness.sha256,"customs","Castle10",new Vector2(-63.47964f,18.73769f),witness.coins);break;
            case "railhead": StartExactStrict(witness.source,witness.sha256,"railhead","Castle12",new Vector2(-74.75990f,2.73775f),witness.coins);break;
            case "pressure-valve": StartExactStrict(witness.source,witness.sha256,"pressure-valve","SyrupworksPressureLock",new Vector2(-75.71992f,2.73774f),witness.coins);break;
            case "pressure-gallery": StartExactStrict(witness.source,witness.sha256,"pressure-gallery","SyrupworksPressureLock",new Vector2(-75.71992f,2.73774f),witness.coins);break;
            case "pump-hall": StartExactStrict(witness.source,witness.sha256,"pump-hall","SyrupworksPumpHall",new Vector2(-75.71992f,2.73775f),witness.coins);break;
            case "service-tunnel": StartExactStrict(witness.source,witness.sha256,"service-tunnel","SyrupworksServiceTunnel",new Vector2(-75.71992f,2.73775f),witness.coins);break;
            default: Debug.LogError("Strict next witness has an unsupported story stage.");break;
        }
    }

    // Exact archived STORY witnesses only. Never auto-select another test's save.
    static void StartExactStrict(string source,string expected,string mode,string scene,Vector2 anchor,int expectedCoins)
    {
        var old=SceneManager.GetActiveScene();
        if(Active||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||old.isDirty||SceneManager.sceneCount!=1||EditorSceneManager.playModeStartScene!=null||!string.IsNullOrEmpty(SessionState.GetString(RootKey,"")))
        {Debug.LogWarning("Strict earned continuation requires clean Edit Mode without another QA coordinator.");return;}
        string sourcePath=Path.GetFullPath(source),archiveRoot=Path.GetFullPath("Backups")+Path.DirectorySeparatorChar;
        if(!sourcePath.StartsWith(archiveRoot,StringComparison.OrdinalIgnoreCase)||Path.GetFileName(sourcePath)!="player-slot-1.json"||!File.Exists(sourcePath))
        {Debug.LogError("Missing exact archived earned story witness.");return;}
        string digest;using(var sha=System.Security.Cryptography.SHA256.Create())digest=BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(sourcePath))).Replace("-","");
        var d=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(sourcePath));
        bool service=mode=="service-tunnel",pump=mode=="pump-hall"||service,gallery=mode=="pressure-gallery"||pump,pressure=mode=="pressure-valve"||gallery,railhead=mode=="railhead"||pressure,customs=mode=="customs",late=mode=="depot-hoist"||customs||railhead;
        if(digest!=expected||d==null||d.slotNumber!=1||!d.hasCheckpointRespawnPosition||d.checkpointRespawnSceneName!=scene||
            Vector2.Distance(d.checkpointRespawnPosition,anchor)>.2f||d.coins!=expectedCoins||!Has(d,PlayerData.WallJumpPickupItemName)||
            !Has(d,"QuietAcreReturnPermit")||Has(d,PlayerData.DashPickupItemName)!=late||Has(d,PlayerData.DoubleJumpPickupItemName)||
            (late&&(d.hp!=3||d.energy!=(service?11:pressure?12:railhead?14:customs?5:20)||d.inventoryItems.Count!=(service?15:gallery?14:pressure?13:railhead?12:11)||!Has(d,FreightPermitTerminal.PermitItemName)||!Has(d,"WhiteCartRoadReturn")||!Has(d,"JulianGraveWarrant")||!Has(d,Draft3CivilInterval.HingeItem)||!d.triggeredDiscoverableVisibilityKeys.Contains(Draft3CivilInterval.Finished)||!d.triggeredDiscoverableVisibilityKeys.Contains(BrindleRoofWatchState.Courtesy)||!d.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Wage)||Has(d,TransitSealPickup.ItemName)!=railhead||d.visitedSceneNames.Contains("Castle10")!=(customs||railhead)||((customs||railhead)&&!d.collectedCoinPickupIds.Contains("castle10-lift-cache-01"))||(customs&&(d.visitedSceneNames.Contains("Castle11")||d.visitedSceneNames.Contains("Castle12")))||(railhead&&(!d.visitedSceneNames.Contains("Castle11")||!d.visitedSceneNames.Contains("Castle12")||d.visitedSceneNames.Contains("SyrupworksRailhead")!=pressure||d.visitedSceneNames.Contains("SyrupworksPressureLock")!=pressure||(pressure&&(!Has(d,FreightTransitStation.RegistrationItem("Castle12"))||Has(d,SyrupworksSluiceControl.SluiceItemName)!=gallery||!d.triggeredDiscoverableVisibilityKeys.Contains("story-journal:railhead-log")||(gallery&&(!d.collectedCoinPickupIds.Contains("syrupworks-pressure-cache")||!d.triggeredDiscoverableVisibilityKeys.Contains("story-journal:sluice-record")||d.visitedSceneNames.Contains("SyrupworksPumpHall")!=pump||(pump&&(Has(d,PressureRegulator.OverrideItemName)!=service||d.completedGauntletKeys.Contains(PressureRegulator.CompletionKey)!=service||d.visitedSceneNames.Contains("SyrupworksServiceTunnel")!=service||(service&&(!d.collectedCoinPickupIds.Contains("syrupworks-regulator-reward")||d.visitedSceneNames.Contains("YeastProofingGalleries")))))))))||!d.completedGauntletKeys.Contains("castle11-transit-customs")||!d.triggeredDiscoverableVisibilityKeys.Contains("story-journal:marn-account")))))||
            !d.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Contract)||!d.triggeredDiscoverableVisibilityKeys.Contains(Draft3StoryRoute.Acre)||
            !d.triggeredDiscoverableVisibilityKeys.Contains(Draft3OpeningCinematic.Complete))
        {Debug.LogError("Exact earned story witness SHA/state mismatch; no substitute fixture permitted.");return;}
        string copy=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"BreakfastWar-EarnedRouteQA-"+Guid.NewGuid().ToString("N")));
        if(Directory.Exists(copy))throw new InvalidOperationException("Unexpected existing isolated root.");
        Directory.CreateDirectory(copy);File.Copy(sourcePath,Path.Combine(copy,"player-slot-1.json"),false);
        Set("Root",copy);Set("Mode",mode);Set("StrictDigest",digest);Set("ExpectedCoins",expectedCoins.ToString());Set("Source",sourcePath);Set("Original",old.path);
        string shots=Path.Combine("Docs","EarnedOpeningRouteQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(shots);Set("Shots",shots);
        Set("Result","");Set("Stage","enter");Set("EntryDeadline",(EditorApplication.timeSinceStartup+90).ToString("R",System.Globalization.CultureInfo.InvariantCulture));SessionState.SetString(RootKey,copy);
        Debug.Log(Result+": Exact strict story witness "+digest+" -> "+copy);
        try{EditorSceneManager.OpenScene("Assets/MainMenu.unity",OpenSceneMode.Single);EditorApplication.EnterPlaymode();}
        catch(Exception e){Set("Result","FAILED: "+e);Finish();}
    }

    static void StartRoute(bool eastOnly,bool battle=false,bool crossroads=false,bool west=false,bool junction=false,bool lava=false,bool firststack=false,bool captain=false,bool signalBase=false,bool signalAscent=false,bool signalSummit=false,bool depotPermit=false,bool depotHoist=false,bool cargoLift=false,bool customs=false,bool railhead=false,bool pressureValve=false,bool pressureGallery=false)
    {
        var old=SceneManager.GetActiveScene();
        if(Active||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||old.isDirty||SceneManager.sceneCount!=1||EditorSceneManager.playModeStartScene!=null||!string.IsNullOrEmpty(SessionState.GetString(RootKey,""))){Debug.LogWarning("Start in clean Edit Mode without another isolated coordinator.");return;}
        // Bounded directory search: only this game's actual QA fixture prefix,
        // never personal persistentDataPath/current production slots.
        string temp=Path.GetFullPath(Path.GetTempPath());string earned=null;
        foreach(var dir in Directory.GetDirectories(temp,eastOnly?"BreakfastWar-EarnedRouteQA-*":"BreakfastWar-FreshTitleQA-*",SearchOption.TopDirectoryOnly).OrderByDescending(Directory.GetLastWriteTimeUtc))
        {
            string root=Path.GetFullPath(dir);if(!string.Equals(Path.GetDirectoryName(root),temp.TrimEnd(Path.DirectorySeparatorChar),StringComparison.OrdinalIgnoreCase))continue;
            if((File.GetAttributes(root)&FileAttributes.ReparsePoint)!=0)continue;
            string f=Path.Combine(root,"player-slot-1.json");if(!File.Exists(f)||(File.GetAttributes(f)&FileAttributes.ReparsePoint)!=0||Directory.GetFiles(root).Length!=1)continue;
            try{var d=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(f));if(d!=null&&d.slotNumber==1&&d.hasCheckpointRespawnPosition&&d.checkpointRespawnSceneName==((pressureValve||pressureGallery)?"SyrupworksPressureLock":railhead?"Castle12":customs?"Castle10":(depotPermit||depotHoist||cargoLift)?"Castle9":(signalAscent||signalSummit)?"Castle4":captain||signalBase?"Castle3":junction?"Castle2":"CastleStart")&&
                ((pressureValve||pressureGallery)?Mathf.Abs(d.checkpointRespawnPosition.x+74f)<2.4f&&Mathf.Abs(d.checkpointRespawnPosition.y-2.74f)<.3f:railhead?Mathf.Abs(d.checkpointRespawnPosition.x+73f)<2.4f&&Mathf.Abs(d.checkpointRespawnPosition.y-2.74f)<.3f:customs?Mathf.Abs(d.checkpointRespawnPosition.x+61.8f)<2.4f&&Mathf.Abs(d.checkpointRespawnPosition.y-18.74f)<.3f:cargoLift?Mathf.Abs(d.checkpointRespawnPosition.x-18.6f)<2.4f&&Mathf.Abs(d.checkpointRespawnPosition.y-18.74f)<.3f:(depotPermit||depotHoist)?Mathf.Abs(d.checkpointRespawnPosition.x+74)<2.4f&&Mathf.Abs(d.checkpointRespawnPosition.y-2.74f)<.3f:signalSummit?Mathf.Abs(d.checkpointRespawnPosition.x+21.3f)<2.4f&&Mathf.Abs(d.checkpointRespawnPosition.y-16.74f)<.3f:signalAscent?Mathf.Abs(d.checkpointRespawnPosition.x+74)<2.25f&&Mathf.Abs(d.checkpointRespawnPosition.y-2.74f)<.2f:Vector2.Distance(d.checkpointRespawnPosition,(captain||signalBase?new Vector2(-57.4f,2.74f):lava?new Vector2(-49.1f,10.74f):junction?new Vector2(-75f,2.74f):eastOnly?new Vector2(54.2f,5.74f):new Vector2(-46f,6.74f)))<.1f)&&Has(d,PlayerData.WallJumpPickupItemName)&&!Has(d,PlayerData.DoubleJumpPickupItemName)&&((pressureValve||pressureGallery)?Has(d,PlayerData.DashPickupItemName)&&d.completedGauntletKeys.Contains("castle11-transit-customs")&&d.visitedSceneNames.Contains("SyrupworksPressureLock")&&!d.visitedSceneNames.Contains("SyrupworksPumpHall")&&Has(d,TransitSealPickup.ItemName)&&Has(d,FreightTransitStation.RegistrationItem("Castle12"))&&Has(d,SyrupworksSluiceControl.SluiceItemName)==pressureGallery&&d.collectedCoinPickupIds.Contains("syrupworks-pressure-cache")==pressureGallery:railhead?Has(d,PlayerData.DashPickupItemName)&&d.completedGauntletKeys.Contains("castle11-transit-customs")&&d.visitedSceneNames.Contains("Castle12")&&!d.visitedSceneNames.Contains("SyrupworksRailhead")&&Has(d,FreightPermitTerminal.PermitItemName)&&Has(d,TransitSealPickup.ItemName):customs?Has(d,PlayerData.DashPickupItemName)&&d.completedGauntletKeys.Contains("castle3-first-stack")&&d.visitedSceneNames.Contains("Castle10")&&!d.visitedSceneNames.Contains("Castle11")&&Has(d,FreightPermitTerminal.PermitItemName)&&!Has(d,TransitSealPickup.ItemName)&&d.collectedCoinPickupIds.Contains("castle10-lift-cache-01"):(depotPermit||depotHoist||cargoLift)?Has(d,PlayerData.DashPickupItemName)&&d.completedGauntletKeys.Contains("castle3-first-stack")&&d.visitedSceneNames.Contains("Castle9")&&!d.visitedSceneNames.Contains("Castle10")&&Has(d,FreightPermitTerminal.PermitItemName)==(depotHoist||cargoLift)&&d.collectedCoinPickupIds.Contains("castle4-signal-cache-01"):(signalAscent||signalSummit)?Has(d,PlayerData.DashPickupItemName)&&d.completedGauntletKeys.Contains("castle3-first-stack")&&d.visitedSceneNames.Contains("Castle4")&&!d.visitedSceneNames.Contains("Castle9")&&d.collectedCoinPickupIds.Contains("castle4-signal-cache-01"):signalBase?Has(d,PlayerData.DashPickupItemName)&&d.completedGauntletKeys.Contains("castle3-first-stack")&&!d.visitedSceneNames.Contains("Castle4"):!Has(d,PlayerData.DashPickupItemName))&&
                d.bestiaryEntries.Any(x=>x.speciesId==BestiaryCatalog.WarriorId&&x.defeated>=(eastOnly?2:1))&&d.visitedSceneNames.Contains("Castle6")&&(!junction||d.visitedSceneNames.Contains("Castle2")&&d.visitedSceneNames.Contains("Castle3")==captain&&d.completedGauntletKeys.Any(k=>k.StartsWith("CastleStart/Gauntlet Room@center(64.48",StringComparison.Ordinal)))&&(!battle||!d.completedGauntletKeys.Any(k=>k!=null&&k.StartsWith("CastleStart/",StringComparison.Ordinal)))&&(!crossroads||d.completedGauntletKeys.Any(k=>k!=null&&k.StartsWith("CastleStart/Gauntlet Room@center(64.48",StringComparison.Ordinal))&&d.visitedSceneNames.Contains("Castle2")==west)){earned=f;break;}}catch(Exception){/* Not the earned witness; no writes. */}
        }
        if(earned==null){Debug.LogError(Result+" requires a successful genuine Wall-Jump-only opening progression slot, not one with an early Double Jump.");return;}
        string rootCopy=Path.Combine(temp,"BreakfastWar-EarnedRouteQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(rootCopy);File.Copy(earned,Path.Combine(rootCopy,"player-slot-1.json"),false);
        Set("StrictDigest","");Set("ExpectedCoins","");Set("Root",rootCopy);Set("Mode",pressureGallery?"pressure-gallery":pressureValve?"pressure-valve":railhead?"railhead":customs?"customs":cargoLift?"cargo-lift":depotHoist?"depot-hoist":depotPermit?"depot-permit":signalSummit?"signal-summit":signalAscent?"signal-ascent":signalBase?"signal-base":captain?"captain":firststack?"firststack":lava?"lava":junction?"junction":west?"west":crossroads?"crossroads":battle?"gauntlet":eastOnly?"east":"route");Set("Original",old.path);string shots=Path.Combine("Docs","EarnedOpeningRouteQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(shots);Set("Shots",shots);Set("Source",earned);Set("Result","");Set("Stage","enter");Set("EntryDeadline",(EditorApplication.timeSinceStartup+90).ToString("R",System.Globalization.CultureInfo.InvariantCulture));SessionState.SetString(RootKey,rootCopy);
        try{EditorSceneManager.OpenScene("Assets/MainMenu.unity",OpenSceneMode.Single);EditorApplication.EnterPlaymode();}catch(Exception e){Set("Result","FAILED: "+e);Finish();}
    }
    static void Guard(){string r=Get("Root");if(string.IsNullOrEmpty(r)||!r.StartsWith(Path.GetFullPath(Path.GetTempPath()),StringComparison.OrdinalIgnoreCase)||!Path.GetFileName(r).StartsWith("BreakfastWar-EarnedRouteQA-",StringComparison.Ordinal)||r!=SessionState.GetString(RootKey,"")||r!=PlayerSaveSystem.SaveDirectoryPath||PlayerSaveSystem.ActiveSlotNumber>1)throw new InvalidOperationException("Isolated continuation save guard failed");}
    static void Tick()
    {
        if(!Active||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(Get("Stage")=="exit"){if(!EditorApplication.isPlayingOrWillChangePlaymode)Finish();return;}
        if(Get("Stage")=="enter"&&double.TryParse(Get("EntryDeadline"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var lim)&&EditorApplication.timeSinceStartup>lim){Set("Result","FAILED: title entry timeout");Exit();return;}
        if(!EditorApplication.isPlaying)return;
        try{Guard();if(Get("Stage")=="enter"){
            if(SceneManager.GetActiveScene().name!="MainMenu")throw new InvalidOperationException("Expected actual title menu");if(UnityEngine.Object.FindAnyObjectByType<MainMenu>()==null||EventSystem.current==null)return;
            Check(!PlayerSaveSystem.HasActiveSlot&&PlayerSaveSystem.SlotExists(1)&&!Enumerable.Range(2,3).Any(PlayerSaveSystem.SlotExists),"Only copied earned disposable slot exists before actual menu load.");
            run=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+.8;deadline=next+240;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;if(EditorApplication.timeSinceStartup>deadline||run==null)throw new InvalidOperationException("Continuation deadline");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Set("Result","PASSED");Exit();}
        catch(Exception e){Set("Result","FAILED: "+e);Exit();}
    }
    static void Exit(){if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;Set("Stage","exit");if(EditorApplication.isPlayingOrWillChangePlaymode)EditorApplication.ExitPlaymode();}
    static void OnPlay(PlayModeStateChange s){if(!Active)return;if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Result","FAILED: Unexpected exit");Set("Stage","exit");}if(s==PlayModeStateChange.EnteredEditMode&&Get("Stage")=="exit")Finish();}
    static void Finish(){string root=Get("Root"),prior=Get("Original"),result=Get("Result");if(SessionState.GetString(RootKey,"")==root)SessionState.SetString(RootKey,"");Set("Stage","");Set("Root","");if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty){try{EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}catch(InvalidOperationException){EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isPlaying&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().name=="MainMenu")EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);};}}string report=Path.Combine("Docs","QA-EarnedOpeningContinuation-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md");File.WriteAllText(report,"# Actual earned opening continuation ("+Get("Mode")+")\n\n"+result+"\n\n"+(string.IsNullOrEmpty(Get("StrictDigest"))?"":"Exact strict-story source SHA256: "+Get("StrictDigest")+"\nCopied disposable path: "+root+"\nCaptures: "+Get("Shots")+"\n\n")+"Loaded copied actual menu-created movement-progression fixture. Only ordinary menu/movement/combat inputs, all live enemy AI and existing hazards enabled; no personal slots touched. Report does not certify a full human playthrough. See editor log for checkpoints.\n");if(result=="PASSED")Debug.Log(Result+" PASSED: "+report);else Debug.LogError(Result+" "+result+" "+report);}
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    // The five specifically approved pilot checkpoints are non-healing. Keep the real route's geometry, combat and save guards; verify the active RECOVERY role instead of assuming a free refill.
    static bool ActivePilotRecovery(float x){var marker=UnityEngine.Object.FindObjectsByType<Checkpoint>().SingleOrDefault(c=>Mathf.Abs((c.FixedRespawnAnchor!=null?c.FixedRespawnAnchor.position:c.transform.position).x-x)<.15f);var v=marker==null?null:marker.GetComponent<CheckpointBeaconVisual>();return marker!=null&&!marker.RestoresHealth&&v!=null&&v.Ready&&v.IsCurrentCheckpoint&&v.VisibleRole.StartsWith("RECOVERY")&&v.VisibleRole.Contains("ACTIVE");}
    static string Selected()=>EventSystem.current?.currentSelectedGameObject?.name??"";
    static void Check(bool yes,string label){if(!yes)throw new InvalidOperationException(label);Debug.Log(Result+": "+label);}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static IEnumerable<double> Pad(GamepadButton b){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(b));yield return .2;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .24;}
    static IEnumerable<double> Choose(Func<string,bool> expect,string label){int attempts=0;while(!expect(Selected())){if(attempts++>7)throw new InvalidOperationException("Actual menu cannot select "+label+" current="+Selected());foreach(var w in Pad(GamepadButton.DpadDown))yield return w;}foreach(var w in Pad(GamepadButton.South))yield return w;yield return .45;}
    static IEnumerable<double> Arrival(string scene){double end=EditorApplication.timeSinceStartup+18;while(SceneManager.GetActiveScene().name!=scene||Hero()==null||!Hero().isGrounded){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual arrival timeout "+scene);yield return .05;}yield return .35;}
    static IEnumerable<double> Walk(float x,float y,bool settleLanding=false){double end=EditorApplication.timeSinceStartup+9;while(Mathf.Abs(Hero().transform.position.x-x)>.24f){if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual walk timeout target="+x+", actual="+Hero().transform.position+", hp="+PlayerData.HP);Keys(Hero().transform.position.x<x?Key.D:Key.A);yield return .035;}Keys();yield return .12;if(settleLanding){double landEnd=EditorApplication.timeSinceStartup+1.5;while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<landEnd)yield return .035;}var p=Hero().transform.position;Check(!Hero().isDead&&Hero().isGrounded&&Mathf.Abs(p.x-x)<.8f&&Mathf.Abs(p.y-y)<.9f,"Actual walking reached "+p+", hp="+PlayerData.HP);}
    static IEnumerable<double> Arc(float x,float y,bool twice,float horizontalTolerance=1f)
    {
        Vector2 start=Hero().transform.position;Check(Hero().isGrounded&&!Hero().isDead,"Actual grounded jump from "+start);Key dir=start.x<x?Key.D:Key.A;
        if(twice){Keys(dir,Key.Space);yield return .24;Keys(dir);yield return .10;Keys(dir,Key.Space);yield return .075;}
        double end=EditorApplication.timeSinceStartup+5;bool began=twice;
        while(Mathf.Abs(Hero().transform.position.x-x)>.25f||!began){if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual arc timeout "+x+","+y+" from "+start+" at "+Hero().transform.position+", hp="+PlayerData.HP);Keys(Hero().transform.position.x<x?Key.D:Key.A,Key.Space);began=true;yield return .035;}
        Keys();InputSystem.Update();end=EditorApplication.timeSinceStartup+4;while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .025;var p=Hero().transform.position;
        // A correctly landed shelf can be adjusted with ordinary steering;
        // preserve the exact original destination tolerance and reject falls.
        if(Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(p.y-y)<.6f&&Mathf.Abs(p.x-x)>=horizontalTolerance&&Mathf.Abs(p.x-x)<2.5f)
        {
            double correctBy=EditorApplication.timeSinceStartup+3;
            while(Mathf.Abs(Hero().transform.position.x-x)>.24f)
            {var q=Hero().transform.position;if(!Hero().isGrounded||Hero().isDead||Mathf.Abs(q.y-y)>.6f||Mathf.Abs(q.x-x)>2.5f||EditorApplication.timeSinceStartup>correctBy)throw new InvalidOperationException("Actual same-shelf correction failed at "+q);Keys(q.x<x?Key.D:Key.A);InputSystem.Update();yield return .008;}
            Keys();InputSystem.Update();yield return .1;p=Hero().transform.position;
        }
        Check(Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(p.x-x)<horizontalTolerance&&Mathf.Abs(p.y-y)<.92f,"Actual "+(twice?"double":"single")+" arc from "+start+" to "+p+"; expected "+x+","+y+" hp="+PlayerData.HP);
    }
    // Only these pilot retries accept a missed arc as a real intermediate
    // outcome. Each caller must still verify the actual destination, and only
    // known physical recovery routes are permitted after any failed landing.
    static IEnumerable<double> PilotArc(float x,float y,float minX,float maxX,Action<bool> done)
    {
        var h=Hero();Check(h.isGrounded&&!h.isDead,"Pilot input arc starts on actual ground "+h.transform.position);var start=h.transform.position;
        double end=EditorApplication.timeSinceStartup+3;Keys(h.transform.position.x<x?Key.D:Key.A,Key.Space);InputSystem.Update();yield return .12;
        while(Mathf.Abs(h.transform.position.x-x)>.23f&&!h.isDead&&EditorApplication.timeSinceStartup<end)
        {
            if(h.isGrounded&&h.transform.position.y<start.y-.85f)break;
            Keys(h.transform.position.x<x?Key.D:Key.A,Key.Space);InputSystem.Update();yield return .035;
        }
        Keys();InputSystem.Update();end=EditorApplication.timeSinceStartup+4;
        while(!h.isGrounded&&!h.isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
        bool pass=h.isGrounded&&!h.isDead&&h.transform.position.x>=minX&&h.transform.position.x<=maxX&&Mathf.Abs(h.transform.position.y-y)<.85f;
        Debug.Log(Result+": pilot actual arc "+start+" -> "+h.transform.position+" target="+x+","+y+", landed="+pass+", HP="+PlayerData.HP);done(pass);
    }
    static IEnumerable<double> PilotJumpDash(float x,float y,float minX,float maxX,Action<bool> done)
    {
        var h=Hero();Check(h.isGrounded&&!h.isDead&&h.CanDash,"Actual grounded jump-Dash starts with earned Dash.");var start=h.transform.position;
        Keys(Key.D,Key.Space);InputSystem.Update();yield return .12;
        Keys(Key.D,Key.LeftShift);InputSystem.Update();double end=EditorApplication.timeSinceStartup+1.2;
        while(h.transform.position.x<x&&!h.isDead&&EditorApplication.timeSinceStartup<end)yield return .025;
        Keys();InputSystem.Update();end=EditorApplication.timeSinceStartup+4;
        while(!h.isGrounded&&!h.isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
        bool pass=h.isGrounded&&!h.isDead&&h.transform.position.x>=minX&&h.transform.position.x<=maxX&&Mathf.Abs(h.transform.position.y-y)<.85f;
        Debug.Log(Result+": pilot actual jump-Dash "+start+" -> "+h.transform.position+" target="+x+","+y+", landed="+pass+", HP="+PlayerData.HP);done(pass);
    }
    static IEnumerable<double> FightParapet(bool pruned=false)
    {
        var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        var patrol=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EnemyBase>(true)).Single(e=>e.name=="PancakeWarrior");
        if(pruned)
        {
            var recorded=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(recorded);
            Check(patrol.hp==3&&Hero().isGrounded&&PlayerData.HP>0&&recorded.hasCheckpointRespawnPosition&&recorded.checkpointRespawnSceneName=="Castle6"&&UnityEngine.Object.FindObjectsByType<Checkpoint>().Count(CampaignCheckpointAudit.Enabled)==1,"No intermediate rest before the original three-HP patrol; Garrison remains the genuine retry, HP="+PlayerData.HP);
        }
        else Check(patrol.hp==3&&Hero().isGrounded&&gm.TryGetCurrentRespawnPosition(out var rest)&&Mathf.Abs(rest.x-3.15f)<.15f&&PlayerData.HP>0&&ActivePilotRecovery(3.15f),"Actual central RECOVERY is active before the three-HP patrol, HP="+PlayerData.HP);
        int defeats=BestiaryProgress.Defeated(BestiaryCatalog.WarriorId);int hits=0;double end=EditorApplication.timeSinceStartup+28;
        while(patrol!=null&&patrol.hp>0)
        {
            var h=Hero();if(h.isDead||EditorApplication.timeSinceStartup>end||!h.isGrounded)throw new InvalidOperationException("Actual central sword encounter failed at "+h.transform.position+" patrol="+(patrol==null?"none":patrol.transform.position.ToString())+" hits="+hits+" hp="+PlayerData.HP);
            float dx=patrol.transform.position.x-h.transform.position.x,dy=patrol.transform.position.y-h.transform.position.y;
            if(patrol.gameObject.activeInHierarchy&&Mathf.Abs(dx)>=1.25f&&Mathf.Abs(dx)<=2.85f&&Mathf.Abs(dy)<1.1f)
            {
                Key face=dx>0?Key.D:Key.A;Keys(face);yield return .025;Keys();yield return .025;
                int old=patrol.hp;var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .19;
                InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .39;
                if(patrol==null||patrol.hp<old){hits++;Debug.Log(Result+": Actual central patrol sword damage "+old+" -> "+(patrol==null?0:patrol.hp)+", player HP="+PlayerData.HP);}
            }
            else if(!patrol.gameObject.activeInHierarchy) {Keys(Key.D);yield return .04;}
            else if(Mathf.Abs(dx)<1.25f&&h.transform.position.x>3.2f){Keys(dx>0?Key.A:Key.D);yield return .04;}
            else if(Mathf.Abs(dx)>2.85f&&h.transform.position.x<7.2f){Keys(dx>0?Key.D:Key.A);yield return .04;}
            else{Keys();yield return .04;}
        }
        Keys();yield return .35;
        Check(hits==3&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==defeats+1&&!Hero().isDead&&Hero().isGrounded,"Actual three sword hits defeat the original warrior on broad shelf and count once; HP="+PlayerData.HP);
    }
    static IEnumerable<double> DefendFerryLookout()
    {
        var hero=Hero();var flyer=UnityEngine.Object.FindObjectsByType<RocketPack>().FirstOrDefault(r=>r.name.Trim()=="Jetpack Pancake");
        if(flyer==null)yield break;
        if(flyer.patrolRadius>0f && flyer.transform.position.x < -30f)
        {
            Check(Hero().isGrounded&&!Hero().isDead&&Vector2.Distance(flyer.transform.position,Hero().transform.position)>25f,"Actual bounded tutorial flyer stays at its earlier lookout, rather than following the player into the separate parapet encounter.");
            yield break;
        }
        int oldHP=flyer.hp;double end=EditorApplication.timeSinceStartup+32;
        while(flyer!=null&&flyer.hp>0&&EditorApplication.timeSinceStartup<end)
        {
            if(hero.isDead)throw new InvalidOperationException("Actual aerial combat at ferry lookout was fatal.");
            Vector2 p=hero.transform.position,d=(Vector2)flyer.transform.position-p;
            // Guard the broad portion of the actual plateau, never stand on
            // the lip while an incoming committed rocket charge is in range.
            if(hero.isGrounded&&Mathf.Abs(d.x)<1.25f&&d.y>1.05f&&d.y<2.8f)
            {
                Keys();var state=new GamepadState {leftStick=Vector2.up};InputSystem.QueueStateEvent(pad,state);InputSystem.Update();yield return .035;
                InputSystem.QueueStateEvent(pad,state.WithButton(GamepadButton.West));InputSystem.Update();yield return .18;
                InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .35;
            }
            else if(hero.isGrounded&&Mathf.Abs(d.x)>=1.3f&&Mathf.Abs(d.x)<=3.0f&&Mathf.Abs(d.y)<1.15f)
            {
                Keys(d.x>0?Key.D:Key.A);yield return .025;Keys();
                var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .18;
                InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .34;
            }
            else if(hero.isGrounded&&Mathf.Abs(p.x-6.0f)>.5f){Keys(p.x<6f?Key.D:Key.A);yield return .035;}
            else{Keys();yield return .035;}
            if(flyer==null||flyer.hp<oldHP){Debug.Log(Result+": Actual ferry lookout aerial sword damage "+oldHP+" -> "+(flyer==null?0:flyer.hp)+", HP="+PlayerData.HP);oldHP=flyer==null?0:flyer.hp;}
        }
        Keys();yield return .2;
        Check(hero.isGrounded&&!hero.isDead&&PlayerData.HP>0,"Actual guarded lookout survived aerial approach; remaining flyer HP="+(flyer==null?0:flyer.hp)+", player "+PlayerData.HP);
    }
    static bool OnDeck(MovingPlatform2D m)
    {var h=Hero();var b=m.GetComponent<Collider2D>().bounds;var p=h.transform.position;return h.isGrounded&&!h.isDead&&Mathf.Abs(p.x-b.center.x)<=b.extents.x+.32f&&Mathf.Abs(p.y-b.max.y-1.74f)<.7f;}
    static IEnumerable<double> Board(Func<MovingPlatform2D[]> candidates,Action<MovingPlatform2D> use,float maxRise=1.25f)
    {
        Keys();double end=EditorApplication.timeSinceStartup+38;MovingPlatform2D chosen=null;
        while(chosen==null)
        {
            var h=Hero();if(h==null||h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual ferry wait timed out at "+(h==null?"no hero":h.transform.position.ToString()));
            chosen=candidates().Where(m=>h.isGrounded&&m!=null&&Mathf.Abs(m.CurrentPosition.x-h.transform.position.x)<6.6f&&m.CurrentPosition.y-h.transform.position.y<maxRise&&m.CurrentPosition.y-h.transform.position.y> -4.5f).OrderBy(m=>Vector2.Distance(m.CurrentPosition,h.transform.position)).FirstOrDefault();
            if(chosen==null)yield return .05;
        }
        Check(Hero().isGrounded,"Actual grounded passenger boarding begins for "+chosen.name+" at "+chosen.CurrentPosition);
        Key dir=Hero().transform.position.x<chosen.CurrentPosition.x?Key.D:Key.A;Keys(dir,Key.Space);yield return .40;
        end=EditorApplication.timeSinceStartup+4;
        while(!OnDeck(chosen))
        {
            if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual moving deck boarding timeout "+chosen.name+" hero="+Hero().transform.position+", ferry="+chosen.CurrentPosition+", hp="+PlayerData.HP);
            float dx=chosen.CurrentPosition.x-Hero().transform.position.x;
            if(Mathf.Abs(dx)<.25f)Keys();else Keys(dx>0?Key.D:Key.A);
            yield return .035;
        }
        Keys();yield return .12;Check(OnDeck(chosen),"Actual passenger landed on physical "+chosen.name+" deck at "+Hero().transform.position);use(chosen);
    }
    static IEnumerable<double> Ride(MovingPlatform2D m,Func<Vector2,bool> arrived,bool allowIsland=false)
    {
        Vector2 start=m.CurrentPosition;double end=EditorApplication.timeSinceStartup+65;double loseSince=0;float farthest=0f,maxX=start.x,maxY=start.y;
        Keys();while(!arrived(m.CurrentPosition)||farthest<1.5f)
        {
            farthest=Mathf.Max(farthest,Vector2.Distance(start,m.CurrentPosition));maxX=Mathf.Max(maxX,m.CurrentPosition.x);maxY=Mathf.Max(maxY,m.CurrentPosition.y);
            if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual passenger ride timeout "+m.name+" hero="+Hero().transform.position+", ferry="+m.CurrentPosition+", actual max X/Y="+maxX+"/"+maxY);
                        if(!OnDeck(m))
            {
                if(loseSince==0)loseSince=EditorApplication.timeSinceStartup;
                if(EditorApplication.timeSinceStartup-loseSince>.5f)
                {
                    var p=Hero().transform.position;
                    if(allowIsland&&farthest>=1.5f&&Hero().isGrounded&&p.x>=23.6f&&p.x<=25.6f&&Mathf.Abs(p.y-8.74f)<.55f)
                    {Debug.Log(Result+": Actual "+m.name+" carries player "+farthest+" units then deposits onto original intermediate island at "+p);yield break;}
                    throw new InvalidOperationException("Actual player lost moving deck "+m.name+" at "+p);
                }
            }else loseSince=0;
            yield return .045;
        }
        var vp=Camera.main.WorldToViewportPoint(Hero().transform.position);Check(OnDeck(m)&&vp.x>.04f&&vp.x<.96f&&vp.y>.04f&&vp.y<.96f,"Actual visible carried ride "+m.name+" from "+start+"→"+m.CurrentPosition+", furthest physical displacement="+farthest+", player="+Hero().transform.position+", viewport="+vp);
    }
    static T ViewGauntlet<T>(EnemyGauntletRoom room,string field)
    {
        var member=typeof(EnemyGauntletRoom).GetField(field,BindingFlags.NonPublic|BindingFlags.Instance);
        if(member==null)throw new InvalidOperationException("Missing runtime witness field "+field);
        return (T)member.GetValue(room); // read only
    }
    static int OrdinaryCount()=>BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)+BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId)+BestiaryProgress.Defeated(BestiaryCatalog.JetpackId);
    static IEnumerable<double> SwordPad(Vector2 direction,Key? face=null)
    {
        if(face.HasValue){Keys(face.Value);yield return .025;}Keys();
        var state=new GamepadState{leftStick=direction};
        InputSystem.QueueStateEvent(pad,state);InputSystem.Update();yield return .025;
        if(direction==Vector2.zero){var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();}
        InputSystem.QueueStateEvent(pad,state.WithButton(GamepadButton.West));InputSystem.Update();yield return .16;
        InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .36;
    }
    static IEnumerable<double> FightEasternGauntlet(bool customs=false)
    {
        var room=UnityEngine.Object.FindObjectsByType<EnemyGauntletRoom>().Single(x=>customs?x.name=="Customs inspection gauntlet":Mathf.Abs(x.transform.position.x-62.33535f)<.2f);
        Check(!ViewGauntlet<bool>(room,"isRunning")&&!ViewGauntlet<bool>(room,"isComplete"),"Genuine earned eastern save begins before original four-wave arena.");
        int Count()=>OrdinaryCount()+(customs?BestiaryProgress.Defeated(BestiaryCatalog.ShouterId):0);int before=Count();var initial=PlayerData.CreateSaveData().completedGauntletKeys.ToArray();
        double end=EditorApplication.timeSinceStartup+12;
        while(!ViewGauntlet<bool>(room,"isRunning"))
        {if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual arena activation failed");Keys(Key.D);yield return .035;}
        Keys();yield return .18;
        int total=ViewGauntlet<int>(room,"totalEnemyCount"),lastWave=-1,observed=0,heals=0;var bounds=room.GetComponent<Collider2D>().bounds;
        Check(customs?total==3:total>=4&&total<=16,"Actual original arena activated with "+total+" spawned foes planned, doors closed.");
        foreach(var w in Capture(customs?"EarnedCustomsArena":"OriginalEasternGauntlet"))yield return w;
        end=EditorApplication.timeSinceStartup+180;double nextJump=0,nextHeal=0,nextWitness=0;
        while(!ViewGauntlet<bool>(room,"isComplete"))
        {
            var hero=Hero();
            int wave=ViewGauntlet<int>(room,"currentWaveIndex"),count=ViewGauntlet<int>(room,"defeatedEnemyCount");
            if(wave!=lastWave){lastWave=wave;Debug.Log(Result+": Actual eastern gauntlet wave "+(wave+1)+", resolved "+count+"/"+total+", player HP="+PlayerData.HP+", energy="+PlayerData.Energy);}
            if(count!=observed){observed=count;Debug.Log(Result+": Actual gauntlet resolved "+count+"/"+total+", Bestiary delta="+(Count()-before)+", HP="+PlayerData.HP);}
            if(hero==null||hero.isDead||!ViewGauntlet<bool>(room,"isRunning")||EditorApplication.timeSinceStartup>end)
                throw new InvalidOperationException("Genuine arena attempt failed: wave="+(lastWave+1)+" resolved="+observed+"/"+total+" actual kills="+(Count()-before)+" HP="+PlayerData.HP+" heals="+heals);
            var active=ViewGauntlet<List<GameObject>>(room,"activeWaveEnemies").Where(g=>g!=null&&g.activeInHierarchy).Select(g=>g.GetComponent<EnemyBase>()).Where(e=>e!=null&&e.hp>0).ToArray();
            if(active.Length==0){Keys();yield return .03;continue;}
            Vector2 p=hero.transform.position;var target=active.OrderBy(e=>customs&&e is Thrower?0:1).ThenBy(e=>Vector2.Distance(e.transform.position,p)).First();Vector2 d=(Vector2)target.transform.position-p;var rb=hero.GetComponent<Rigidbody2D>();
            float nearest=active.Min(e=>Vector2.Distance(e.transform.position,p));
            if(customs&&EditorApplication.timeSinceStartup>nextWitness){nextWitness=EditorApplication.timeSinceStartup+.8;Debug.Log(Result+": Actual Customs sword approach hero="+p+" target="+target.name+" at="+target.transform.position+" foeHP="+target.hp+" playerHP="+PlayerData.HP+" grounded="+hero.isGrounded);}
            if(hero.isGrounded&&PlayerData.HP<=1&&PlayerData.Energy>=5&&nearest>2.8f&&EditorApplication.timeSinceStartup>nextHeal)
            {
                int old=PlayerData.HP,energy=PlayerData.Energy;Keys();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));InputSystem.Update();yield return .12;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .58;
                if(PlayerData.HP>old){heals++;Debug.Log(Result+": Actual healing spell restored HP "+old+" -> "+PlayerData.HP+", energy "+energy+" -> "+PlayerData.Energy);}nextHeal=EditorApplication.timeSinceStartup+1;
            }
            else if(Mathf.Abs(d.x)>=(customs?1.0f:1.18f)&&Mathf.Abs(d.x)<=2.9f&&Mathf.Abs(d.y)<(customs?1.85f:1.1f))
            {foreach(var w in SwordPad(Vector2.zero,d.x>0?Key.D:Key.A))yield return w;}
            else if(Mathf.Abs(d.x)<1.3f&&d.y>1.0f&&d.y<2.8f)
            {foreach(var w in SwordPad(Vector2.up))yield return w;}
            else if(!hero.isGrounded&&Mathf.Abs(d.x)<1.25f&&d.y< -2f&&d.y> -3.65f&&rb.linearVelocity.y<1f)
            {Keys(Key.Q);InputSystem.Update();yield return .12;Keys();yield return .23;}
            else if(hero.isGrounded&&(Mathf.Abs(d.x)<1.15f||d.y>(customs?1.65f:2.2f))&&EditorApplication.timeSinceStartup>nextJump)
            {
                Key dir=d.x>=0?Key.D:Key.A;
                if(Mathf.Abs(d.x)<1.15f)dir=p.x<bounds.center.x?Key.D:Key.A;
                if(p.x<bounds.min.x+1.1f)dir=Key.D;if(p.x>bounds.max.x-1.1f)dir=Key.A;
                Keys(dir,Key.Space);yield return .20;Keys();yield return .055;nextJump=EditorApplication.timeSinceStartup+.5;
            }
            else if(Mathf.Abs(d.x)>(customs?1.65f:2.5f)){Keys(d.x>0?Key.D:Key.A);yield return .035;}
            else if(!hero.isGrounded&&Mathf.Abs(d.x)>1.0f){Keys(d.x>0?Key.D:Key.A);yield return .035;}
            else{Keys();yield return .035;}
        }
        Keys();yield return .4;
        Check(!Hero().isDead&&Count()-before>=total&&PlayerData.CreateSaveData().completedGauntletKeys.Except(initial).Any(),"All "+total+" original gauntlet foes defeated with real sword/Bestiary evidence and persistent completion; HP="+PlayerData.HP+" heals="+heals);
        foreach(var w in Capture(customs?"EarnedCustomsVictory":"OriginalEasternGauntletVictory"))yield return w;
        if(customs){Check(PlayerData.HasCompletedGauntlet(new[]{"castle11-transit-customs"}),"Actual Customs key correctly completed after both waves.");yield break;}
        // Use actual Pause Save & Quit, not fixture data injection.
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual pause Save & Quit available after real gauntlet victory.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual save/quit did not return to menu.");yield return .05;}
        yield return .35;var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.completedGauntletKeys.Except(initial).Any()&&disk.checkpointRespawnSceneName=="CastleStart","Actual pause save writes newly earned arena completion to disposable slot.");
    }
    static IEnumerable<double> EarnedSignalBase()
    {
        var hero=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(hero.isGrounded&&hero.CanWallJump&&hero.CanDash&&!hero.CanDoubleJump&&PlayerData.GetInventoryItemCount(PlayerData.DashPickupItemName)==1&&PlayerData.HasCompletedGauntlet(new[]{"castle3-first-stack"})&&BestiaryProgress.Defeated(BestiaryCatalog.StackId)==1&&gm.TryGetCurrentRespawnPosition(out var start)&&Vector2.Distance(start,new Vector2(-57.4f,2.74f))<.1f,"Genuinely earned Captain victory/Dash survives title reload, no Double Jump.");
        Check(UnityEngine.Object.FindAnyObjectByType<BossBase>()==null,"Completed Captain stays defeated.");
        foreach(var w in Walk(-19.56f,2.74f))yield return w;
        Keys(Key.E);yield return .25;Keys();foreach(var w in Arrival("Castle4"))yield return w;
        Check(Hero().CanDash&&!Hero().CanDoubleJump&&!Hero().isDead,"Actual E enters Signal Tower on earned Dash only.");
        foreach(var w in Walk(-74f,2.74f))yield return w;
        gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();var cp=UnityEngine.Object.FindObjectsByType<Checkpoint>().Single(c=>Mathf.Abs(c.transform.position.x+74)<.1f);var cpBounds=cp.GetComponent<Collider2D>().bounds;var foot=Hero().GetComponent<Collider2D>().bounds;var liveRest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(liveRest);var autoSave=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));Check(gm.TryGetCurrentRespawnPosition(out var rest)&&cp.RestoresHealth&&liveRest.hasCheckpointRespawnPosition&&liveRest.checkpointRespawnSceneName=="Castle4"&&autoSave.hasCheckpointRespawnPosition&&autoSave.checkpointRespawnSceneName=="Castle4"&&Vector2.Distance(autoSave.checkpointRespawnPosition,rest)<.05f&&Mathf.Abs(rest.x-cpBounds.center.x)<=cpBounds.extents.x+foot.extents.x+.2f&&Mathf.Abs(rest.y-Hero().transform.position.y)<.25f&&Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP,"Actual Signal Tower west rest registered and autosaved at its genuine trigger contact position "+rest+".");
        foreach(var w in CrossSignalCurtains())yield return w;
        foreach(var w in Capture("EarnedSignalBaseCache"))yield return w;
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit available.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        double end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Signal base save/quit timeout");yield return .05;}
        yield return .35;var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,PlayerData.DashPickupItemName)&&!Has(disk,PlayerData.DoubleJumpPickupItemName)&&disk.checkpointRespawnSceneName=="Castle4"&&disk.visitedSceneNames.Contains("Castle4")&&disk.collectedCoinPickupIds.Contains("castle4-signal-cache-01"),"Actual saved Signal Tower progress retains unique earned Dash, no Double Jump and cache.");
    }
    static IEnumerable<double> CrossSignalCurtains()
    {
        int before=PlayerData.HP;foreach(var w in Walk(-67.7f,2.74f))yield return w;
        Check(PlayerData.HP==before,"First curtain approach remains unhurt.");
        Keys(Key.D);InputSystem.Update();yield return .08;Keys(Key.D,Key.LeftShift);InputSystem.Update();yield return .42;Keys();InputSystem.Update();yield return .22;
        Check(Hero().transform.position.x>-66&&PlayerData.HP==before&&!Hero().isDead,"Actual earned Dash crosses first live curtain without damage.");
        foreach(var w in Walk(-56.5f,2.74f))yield return w;foreach(var w in Arc(-52.1f,4.74f,false))yield return w;foreach(var w in Walk(-50.7f,4.74f))yield return w;
        Check(PlayerData.HP==before,"Raised curtain approach uses a single jump without damage.");
        Keys(Key.D);InputSystem.Update();yield return .08;Keys(Key.D,Key.LeftShift);InputSystem.Update();yield return .42;Keys();InputSystem.Update();yield return .7;
        Check(Hero().transform.position.x>-49&&PlayerData.HP==before&&!Hero().isDead,"Actual earned Dash crosses raised live curtain without damage.");
        var p=Hero().transform.position;if(p.x<-43.3f){foreach(var w in Walk(-41.8f,2.74f,true))yield return w;}
        foreach(var w in Walk(-28f,2.74f))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("castle4-signal-cache-01")&&Hero().CanDash&&!Hero().CanDoubleJump,"Actual base route collects permanent cache with no unearned mobility.");
    }
    static IEnumerable<double> SignalSword(bool up=false)
    {
        Keys();var state=new GamepadState{leftStick=up?Vector2.up:Vector2.zero};
        InputSystem.QueueStateEvent(pad,state);InputSystem.Update();yield return .04;
        var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
        InputSystem.QueueStateEvent(pad,state.WithButton(GamepadButton.West));InputSystem.Update();yield return .20;
        InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .32;
    }
    static IEnumerable<double> SignalStairCombat()
    {
        var guard=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EnemyBase>(true)).Single(e=>e.name=="Signal stair guard");
        int prior=BestiaryProgress.Defeated(BestiaryCatalog.WarriorId);
        foreach(var w in Walk(-25.7f,2.74f))yield return w;
        // Jump from the open approach, not against the tall left edge of the
        // first shelf. Strike during the actual rising arc before contact.
        double end=EditorApplication.timeSinceStartup+32;int attempts=0;float nextWitness=0;
        while(guard!=null&&guard.hp>0)
        {
            var h=Hero();if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual stair sword timeout; hero="+h.transform.position+" grounded="+h.isGrounded+" guard="+guard.transform.position+" hp="+PlayerData.HP+" attempts="+attempts);
            Vector2 d=guard.transform.position-h.transform.position,p=h.transform.position;
            if(Time.time>nextWitness){nextWitness=Time.time+.8f;Debug.Log(Result+": Stair fight positions hero="+p+" guard="+guard.transform.position+" grounded="+h.isGrounded+" hp="+PlayerData.HP);}
            if(guard.gameObject.activeInHierarchy&&Mathf.Abs(d.x)<1.35f&&d.y>1.05f&&d.y<3.2f&&h.isGrounded){foreach(var w in SignalSword(true))yield return w;}
            else if(guard.gameObject.activeInHierarchy&&Mathf.Abs(d.y)<1.3f&&Mathf.Abs(d.x)>1.15f&&Mathf.Abs(d.x)<3.0f)
            {Keys(d.x>0?Key.D:Key.A);InputSystem.Update();yield return .035;foreach(var w in SignalSword())yield return w;}
            else if(h.isGrounded&&p.y<3.5f)
            {
                if(Mathf.Abs(p.x+25.7f)>.3f){Keys(p.x>-25.7f?Key.A:Key.D);yield return .035;continue;}
                Keys();InputSystem.Update();yield return .035;
                Keys(Key.D,Key.Space);InputSystem.Update();yield return .20;attempts++;
                Keys();InputSystem.Update();
                Debug.Log(Result+": Actual stair leap before sword hero="+Hero().transform.position+" guard="+guard.transform.position);
                foreach(var w in SignalSword())yield return w;
                if(guard!=null&&guard.hp>0&&!Hero().isGrounded){Keys(Key.D);InputSystem.Update();yield return .14;Keys();InputSystem.Update();}
                while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
            }
            else if(h.isGrounded&&Mathf.Abs(d.x)>2.9f){Keys(d.x>0?Key.D:Key.A);yield return .035;}
            else if(h.isGrounded&&Mathf.Abs(d.x)<1.15f){Keys(d.x>0?Key.A:Key.D);yield return .05;}
            else{Keys();yield return .035;}
        }
        Keys();InputSystem.Update();yield return .35;
        double settle=EditorApplication.timeSinceStartup+3;while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<settle)yield return .035;
        Check(BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==prior+1&&Hero().isGrounded&&!Hero().isDead,"Actual stair guard defeated by sword with live encounters, counted once, HP="+PlayerData.HP);
        var pos=Hero().transform.position;
        if(pos.y<3.5f){foreach(var w in Walk(-25.7f,2.74f))yield return w;foreach(var w in Arc(-22.2f,4.74f,false))yield return w;}
        Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-4.74f)<.9f,"Actual first stair landing after combat, no Double Jump.");
    }
    static IEnumerable<double> SignalRampartCombat()
    {
        var foe=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Thrower>(true)).Single(e=>e.name=="Rampart thrower");
        var held=foe.transform.Find("SpikeBall");Check(held!=null&&foe.gameObject.activeInHierarchy,"Actual rampart thrower is visible and has a held projectile tell.");
        int before=PlayerData.HP;Keys();double end=EditorApplication.timeSinceStartup+7;bool alreadyReleased=!held.gameObject.activeInHierarchy;
        // Let the real thrower commit to the lower position. Jump immediately
        // after its visible held projectile vanishes on release.
        while(held.gameObject.activeInHierarchy)
        {
            if(Hero().isDead||EditorApplication.timeSinceStartup>end||PlayerData.HP<before)throw new InvalidOperationException("Real rampart throw release could not be safely baited; hero="+Hero().transform.position+" HP="+PlayerData.HP);
            yield return .025;
        }
        Debug.Log(Result+": Actual rampart projectile "+(alreadyReleased?"already in flight":"released towards lower stair")+"; rising immediately during cooldown.");
        // Lift clear of the higher shelf before steering horizontally. This uses the real jump, not a position change.
        Keys(Key.Space);InputSystem.Update();yield return .16;
        double landBy=EditorApplication.timeSinceStartup+3;
        while(Mathf.Abs(Hero().transform.position.x+16.7f)>.25f){if(Hero().isDead||EditorApplication.timeSinceStartup>landBy)throw new InvalidOperationException("Actual rampart jump steering failed at "+Hero().transform.position);Keys(Hero().transform.position.x<-16.7f?Key.D:Key.A,Key.Space);InputSystem.Update();yield return .025;}
        Keys();InputSystem.Update();while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<landBy)yield return .025;
        Check(Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(Hero().transform.position.x+16.7f)<1f&&Mathf.Abs(Hero().transform.position.y-6.74f)<.92f&&PlayerData.HP==before,"Actual jump clears higher rampart shelf and dodges committed projectile at "+Hero().transform.position);
        int defeats=BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId);end=EditorApplication.timeSinceStartup+12;
        while(foe!=null&&foe.hp>0)
        {
            var h=Hero();if(h.isDead||EditorApplication.timeSinceStartup>end||!h.isGrounded||Mathf.Abs(h.transform.position.y-6.74f)>.9f)throw new InvalidOperationException("Actual rampart sword fight failed; hero="+h.transform.position+" enemy="+foe.transform.position+" HP="+PlayerData.HP);
            Vector2 d=foe.transform.position-h.transform.position;var p=h.transform.position;
            if(Mathf.Abs(d.x)>1.2f&&Mathf.Abs(d.x)<3.0f&&Mathf.Abs(d.y)<1.2f){Keys(d.x>0?Key.D:Key.A);InputSystem.Update();yield return .025;foreach(var w in SignalSword())yield return w;}
            else if(Mathf.Abs(d.x)>=3.0f&&p.x>-16.75f&&p.x<-12.25f){Keys(d.x>0?Key.D:Key.A);yield return .035;}
            else if(Mathf.Abs(d.x)<1.2f&&p.x>-16.7f&&p.x<-12.4f){Keys(d.x>0?Key.A:Key.D);yield return .035;}
            else{Keys();yield return .035;}
        }
        Keys();yield return .2;Check(BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId)==defeats+1&&Hero().isGrounded&&!Hero().isDead,"Actual rampart thrower sword defeat counts once, HP="+PlayerData.HP);
    }
    static IEnumerable<double> SignalScoutCombat()
    {
        var scout=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<RocketPack>(true)).Single(e=>e.name=="Bell shaft scout");
        int prior=BestiaryProgress.Defeated(BestiaryCatalog.JetpackId);
        double end=EditorApplication.timeSinceStartup+40;float stamp=0;
        while(scout!=null&&scout.hp>0)
        {
            var h=Hero();Vector2 p=h.transform.position,d=(Vector2)scout.transform.position-p;
            if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual bell scout fight failed; hero="+p+" scout="+scout.transform.position+" HP="+PlayerData.HP);
            if(Time.time>stamp){stamp=Time.time+.8f;Debug.Log(Result+": Bell scout hero="+p+" enemy="+scout.transform.position+" grounded="+h.isGrounded+" HP="+PlayerData.HP);}
            if(h.isGrounded&&Mathf.Abs(d.x)<1.25f&&d.y>1.05f&&d.y<3.1f){foreach(var w in SignalSword(true))yield return w;}
            else if(h.isGrounded&&Mathf.Abs(d.x)>=1.25f&&Mathf.Abs(d.x)<=3.0f&&Mathf.Abs(d.y)<1.3f)
            {Keys(d.x>0?Key.D:Key.A);InputSystem.Update();yield return .025;foreach(var w in SignalSword())yield return w;}
            else if(h.isGrounded&&Mathf.Abs(d.x)<1.25f&&p.x>-9.1f){Keys(Key.A);InputSystem.Update();yield return .035;}
            else if(h.isGrounded&&Mathf.Abs(p.x+7.7f)>.45f){Keys(p.x< -7.7f?Key.D:Key.A);yield return .035;}
            else {Keys();yield return .035;}
        }
        Keys();yield return .25;
        Check(Hero().isGrounded&&!Hero().isDead&&BestiaryProgress.Defeated(BestiaryCatalog.JetpackId)==prior+1,"Actual bell scout defeated from supported lower shelf; HP="+PlayerData.HP);
    }
    static IEnumerable<double> SignalCounterweightCombat()
    {
        var sentry=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EnemyBase>(true)).Single(e=>e.name=="Counterweight sentry");
        int prior=BestiaryProgress.Defeated(BestiaryCatalog.WarriorId);double end=EditorApplication.timeSinceStartup+30;float stamp=0;
        while(sentry!=null&&sentry.hp>0)
        {
            var h=Hero();Vector2 p=h.transform.position,d=(Vector2)sentry.transform.position-p;
            if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual counterweight fight failed; hero="+p+" enemy="+sentry.transform.position+" HP="+PlayerData.HP);
            if(Time.time>stamp){stamp=Time.time+.8f;Debug.Log(Result+": Counterweight hero="+p+" enemy="+sentry.transform.position+" grounded="+h.isGrounded+" HP="+PlayerData.HP);}
            if(h.isGrounded&&Mathf.Abs(d.x)<1.35f&&d.y>1.05f&&d.y<3.2f){foreach(var w in SignalSword(true))yield return w;}
            else if(Mathf.Abs(d.x)>1.15f&&Mathf.Abs(d.x)<3&&Mathf.Abs(d.y)<1.3f)
            {Keys(d.x>0?Key.D:Key.A);InputSystem.Update();yield return .025;foreach(var w in SignalSword())yield return w;}
            else if(h.isGrounded&&p.y<13.5f)
            {
                if(Mathf.Abs(p.x+9.05f)>.3f){Keys(p.x> -9.05f?Key.A:Key.D);yield return .035;continue;}
                Keys();InputSystem.Update();yield return .035;Keys(Key.A,Key.Space);InputSystem.Update();yield return .20;Keys();InputSystem.Update();
                foreach(var w in SignalSword())yield return w;
                while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
            }
            else if(h.isGrounded&&Mathf.Abs(d.x)>2.9f){Keys(d.x>0?Key.D:Key.A);yield return .035;}
            else if(h.isGrounded&&Mathf.Abs(d.x)<1.15f){Keys(d.x>0?Key.A:Key.D);yield return .035;}
            else{Keys();yield return .035;}
        }
        Keys();yield return .25;
        Check(!Hero().isDead&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==prior+1,"Actual counterweight sentry counted exactly once after sword hit; HP="+PlayerData.HP+", grounded="+Hero().isGrounded+", position="+Hero().transform.position);
        // If the real jump leaves the hero hanging on a ledge, use the normal pull-up or release input.
        double settle=EditorApplication.timeSinceStartup+7;
        while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<settle)
        {
            var hero=Hero();var field=typeof(JonCharacterController).GetField("isLedgeGrabbing",BindingFlags.Instance|BindingFlags.NonPublic);
            if(field!=null&&(bool)field.GetValue(hero)){Keys(Key.W);InputSystem.Update();yield return .35;Keys();yield return .2;if(!hero.isGrounded&&(bool)field.GetValue(hero)){Keys(Key.S);InputSystem.Update();yield return .18;Keys();}}
            else yield return .035;
        }
        Check(Hero().isGrounded&&!Hero().isDead,"Actual supported landing after counterweight sword victory; hero="+Hero().transform.position+", HP="+PlayerData.HP);
        // Falling after a real victory is permitted. Retrace the cleared
        // physical staircase rather than pretending the player still stands
        // at the pre-fight elevation or restoring HP/position.
        float level=Hero().transform.position.y;
        if(level<3.5f){if(Hero().transform.position.x>-19f){foreach(var w in Walk(-18.6f,2.74f))yield return w;Keys(Key.Space);InputSystem.Update();yield return .18;double recoveryBy=EditorApplication.timeSinceStartup+3;while(Mathf.Abs(Hero().transform.position.x+20.5f)>.25f){if(Hero().isDead||EditorApplication.timeSinceStartup>recoveryBy)throw new InvalidOperationException("Actual first step from east failed at "+Hero().transform.position);Keys(Hero().transform.position.x>-20.5f?Key.A:Key.D,Key.Space);InputSystem.Update();yield return .025;}Keys();InputSystem.Update();while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<recoveryBy)yield return .025;Check(Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(Hero().transform.position.y-4.74f)<.92f&&Mathf.Abs(Hero().transform.position.x+20.5f)<1f,"Actual return from east floor jumps onto cleared first stair.");}else{foreach(var w in Walk(-25.7f,2.74f))yield return w;foreach(var w in Arc(-22.2f,4.74f,false))yield return w;}level=Hero().transform.position.y;}
        if(level<5.5f){foreach(var w in Walk(-20.1f,4.74f))yield return w;foreach(var w in Arc(-16.7f,6.74f,false))yield return w;level=Hero().transform.position.y;}
        if(level<7.5f){foreach(var w in Walk(-13.1f,6.74f))yield return w;foreach(var w in Arc(-9.7f,8.74f,false))yield return w;level=Hero().transform.position.y;}
        if(level<9.5f){foreach(var w in Walk(-5.85f,8.74f))yield return w;foreach(var w in Arc(-2.7f,10.74f,false))yield return w;level=Hero().transform.position.y;}
        if(level<11.5f){foreach(var w in Walk(-2.8f,10.74f))yield return w;foreach(var w in Arc(-6.7f,12.74f,false))yield return w;level=Hero().transform.position.y;}
        if(level<13.5f){foreach(var w in Walk(-9.05f,12.74f))yield return w;foreach(var w in Arc(-12.3f,14.74f,false))yield return w;}
        else{foreach(var w in Walk(-12.3f,14.74f))yield return w;}
    }
    static IEnumerable<double> EarnedSignalAscent()
    {
        var h=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(h.isGrounded&&h.CanDash&&h.CanWallJump&&!h.CanDoubleJump&&PlayerData.HasCollectedCoinPickup("castle4-signal-cache-01")&&gm.TryGetCurrentRespawnPosition(out var saved)&&Mathf.Abs(saved.x+74)<2.25f&&Vector2.Distance(saved,h.transform.position)<.5f,"Genuine Signal Base cache and prior safe rest survive title reload, no Double Jump.");
        int coins=PlayerData.Coins;
        foreach(var w in CrossSignalCurtains())yield return w;
        Check(PlayerData.Coins==coins,"Actual revisit crosses both live curtains; the collected cache cannot pay twice.");
        foreach(var w in SignalStairCombat())yield return w;
        foreach(var w in Walk(-20.1f,4.74f))yield return w;foreach(var w in SignalRampartCombat())yield return w;foreach(var w in TryHeal(true))yield return w;foreach(var w in Walk(-13.1f,6.74f))yield return w;foreach(var w in Arc(-9.7f,8.74f,false))yield return w;foreach(var w in Walk(-8.2f,8.74f))yield return w;foreach(var w in SignalScoutCombat())yield return w;foreach(var w in Walk(-5.2f,8.74f))yield return w;foreach(var w in Arc(-2.7f,10.74f,false))yield return w;foreach(var w in Walk(-2.8f,10.74f))yield return w;foreach(var w in Arc(-6.7f,12.74f,false))yield return w;foreach(var w in Walk(-8.9f,12.74f))yield return w;foreach(var w in SignalCounterweightCombat())yield return w;foreach(var step in new[]{(-15.7f,14.74f,false),(-19.2f,16.74f,true),(-22.0f,16.74f,false)})
        {foreach(var w in step.Item3?Arc(step.Item1,step.Item2,false):Walk(step.Item1,step.Item2))yield return w;}
        var rest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(rest);Check(rest.hasCheckpointRespawnPosition&&rest.checkpointRespawnSceneName=="Castle4"&&Mathf.Abs(rest.checkpointRespawnPosition.x+74f)<2.25f&&Mathf.Abs(rest.checkpointRespawnPosition.y-2.74f)<.15f&&Hero().isGrounded&&PlayerData.HP>0&&!Hero().CanDoubleJump,"Actual enemy-on midshaft reached; former recovery leaves sole base checkpoint unchanged, HP="+PlayerData.HP);
        foreach(var w in Capture("EarnedSignalMidshaftRest"))yield return w;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName=="Castle4"&&Vector2.Distance(disk.checkpointRespawnPosition,rest.checkpointRespawnPosition)<.1f&&Has(disk,PlayerData.DashPickupItemName)&&!Has(disk,PlayerData.DoubleJumpPickupItemName)&&disk.collectedCoinPickupIds.Contains("castle4-signal-cache-01"),"Former midshaft recovery does not overwrite the earned base save; real cache and movement persist.");
        foreach(var w in EarnedSignalSummit())yield return w;
    }
    static IEnumerable<double> EarnedSignalSummit()
    {
        var h=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(h.isGrounded&&PlayerData.HP>0&&h.CanDash&&h.CanWallJump&&!h.CanDoubleJump&&PlayerData.HasCollectedCoinPickup("castle4-signal-cache-01")&&gm.TryGetCurrentRespawnPosition(out var saved)&&(Get("Mode")=="signal-ascent"?Mathf.Abs(saved.x+74f)<2.25f&&Mathf.Abs(saved.y-2.74f)<.15f&&Vector2.Distance(h.transform.position,new Vector2(-22f,16.74f))<1.1f:Mathf.Abs(saved.x+21.3f)<2.4f&&Mathf.Abs(saved.y-16.74f)<.3f&&Vector2.Distance(saved,h.transform.position)<.5f),"Actual midshaft reached; retained checkpoint, cache and earned movement only.");
        foreach(var w in Walk(-22.8f,16.74f))yield return w;
        foreach(var w in Arc(-26.3f,18.74f,false))yield return w;
        // Main summit route uses the eastern return step; the west lookout is
        // an optional branch, not a requirement for reaching the Freight Depot.
        foreach(var w in Walk(-25.1f,18.74f))yield return w;
        foreach(var w in Arc(-21.7f,20.74f,false))yield return w;
        foreach(var w in Walk(-19.1f,20.74f))yield return w;
        foreach(var w in Arc(-15.7f,22.74f,false))yield return w;
        foreach(var w in Walk(-12.1f,22.74f))yield return w;
        var foe=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Thrower>(true)).Single(e=>e.name=="Bell deck thrower");
        var ball=foe.transform.Find("SpikeBall");
        Check(ball!=null&&foe.gameObject.activeInHierarchy,"Actual bell deck thrower is active on the visible upper shelf.");
        double end=EditorApplication.timeSinceStartup+7;
        while(ball.gameObject.activeInHierarchy){if(Hero().isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual bell deck windup wait failed.");Keys();yield return .025;}
        foreach(var w in Arc(-8.7f,24.74f,false))yield return w;
        int defeats=BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId);end=EditorApplication.timeSinceStartup+12;
        while(foe!=null&&foe.hp>0)
        {
            var hero=Hero();Vector2 p=hero.transform.position,d=(Vector2)foe.transform.position-p;
            if(hero.isDead||EditorApplication.timeSinceStartup>end||!hero.isGrounded||Mathf.Abs(p.y-24.74f)>.9f)throw new InvalidOperationException("Actual bell deck fight failed; hero="+p+" enemy="+foe.transform.position+" HP="+PlayerData.HP);
            if(Mathf.Abs(d.x)>1.2f&&Mathf.Abs(d.x)<3&&Mathf.Abs(d.y)<1.3f){Keys(d.x>0?Key.D:Key.A);InputSystem.Update();yield return .025;foreach(var w in SignalSword())yield return w;}
            else if(Mathf.Abs(d.x)>=3&&p.x>-8.75f&&p.x<-4.3f){Keys(d.x>0?Key.D:Key.A);yield return .035;}
            else if(Mathf.Abs(d.x)<1.2f&&p.x>-8.75f&&p.x<-4.3f){Keys(d.x>0?Key.A:Key.D);yield return .035;}
            else {Keys();yield return .035;}
        }
        Keys();yield return .25;Check(Hero().isGrounded&&!Hero().isDead&&BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId)==defeats+1,"Actual bell deck thrower defeated by real sword; HP="+PlayerData.HP);
        foreach(var w in Walk(-5.1f,24.74f))yield return w;
        foreach(var w in Arc(-1.7f,26.74f,false))yield return w;
        foreach(var w in Walk(2.4f,26.74f))yield return w;
        foreach(var w in Capture("EarnedSignalSummit"))yield return w;
        // RoomTransition polls WasPressedThisFrame in normal Update, so use
        // the proven queued-key sequence instead of consuming the input in
        // a manual InputSystem.Update immediately before gameplay Update.
        var door=UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(x=>x.sceneToLoad=="Castle9");
        Check(door.RequiresInteraction&&door.GetComponent<Collider2D>().bounds.Intersects(Hero().GetComponent<Collider2D>().bounds),"Actual visible Depot doorway overlaps hero.");
        Keys();yield return .15;Keys(Key.E);yield return .25;Keys();yield return .45;
        if(SceneManager.GetActiveScene().name=="Castle4"&&door!=null&&!door.IsTransitioning)
        {
            Debug.Log(Result+": Actual E not observed by door; try deliberate controller north input.");
            foreach(var w in Pad(GamepadButton.North))yield return w;
        }
        foreach(var w in Arrival("Castle9"))yield return w;
        Check(Mathf.Abs(Hero().transform.position.x+79.2f)<2&&!Hero().isDead&&!Hero().CanDoubleJump,"Actual summit door reaches Freight Depot safely with earned abilities.");
        foreach(var w in Walk(-73.6f,2.74f))yield return w;
        var rest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(rest);
        Check(rest.hasCheckpointRespawnPosition&&rest.checkpointRespawnSceneName=="Castle9"&&Mathf.Abs(rest.checkpointRespawnPosition.x+74)<2.4f&&Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP,"Actual Freight Depot west rest activated and healed.");
        foreach(var w in Capture("EarnedDepotWestRest"))yield return w;
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit at Freight Depot.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Depot save timeout");yield return .05;}yield return .35;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName=="Castle9"&&Vector2.Distance(disk.checkpointRespawnPosition,rest.checkpointRespawnPosition)<.1f&&Has(disk,PlayerData.DashPickupItemName)&&Has(disk,PlayerData.WallJumpPickupItemName)&&!Has(disk,PlayerData.DoubleJumpPickupItemName)&&disk.visitedSceneNames.Contains("Castle9"),"Actual Depot rest and earned movement survive isolated disk save.");
    }
    static IEnumerable<double> DepotSecurityCombat()
    {
        var foe=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EnemyBase>(true)).Single(e=>e.name=="Freight security patrol");
        int before=BestiaryProgress.Defeated(BestiaryCatalog.WarriorId);Debug.Log(Result+": Actual freight security approach hero="+Hero().transform.position+" enemy="+foe.transform.position+" active="+foe.gameObject.activeInHierarchy);
        Keys(Key.D,Key.Space);InputSystem.Update();yield return .24;Keys(Key.D,Key.LeftShift);InputSystem.Update();yield return .42;
        // Keep moving after the burst until there is actual space from the
        // pursuing patrol. Stopping midair directly above it made it catch
        // the falling player repeatedly, which is not a useful dodge.
        double end=EditorApplication.timeSinceStartup+5;
        while(!Hero().isDead&&EditorApplication.timeSinceStartup<end&&Hero().transform.position.x< -48f)
        {Keys(Key.D);yield return .035;}
        Keys();InputSystem.Update();end=EditorApplication.timeSinceStartup+3;while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
        Check(Hero().isGrounded&&!Hero().isDead&&Hero().transform.position.x> -58&&Mathf.Abs(Hero().transform.position.y-2.74f)<.8f,"Actual earned jump-Dash clears the approaching security patrol onto lower floor "+Hero().transform.position+" HP="+PlayerData.HP);
        end=EditorApplication.timeSinceStartup+24;float next=0;
        while(foe!=null&&foe.hp>0)
        {
            var hero=Hero();Vector2 p=hero.transform.position,d=(Vector2)foe.transform.position-p;
            if(hero.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Depot security combat failed: hero="+p+" enemy="+foe.transform.position+" HP="+PlayerData.HP);
            if(Time.time>next){next=Time.time+.8f;Debug.Log(Result+": Depot security hero="+p+" enemy="+foe.transform.position+" HP="+PlayerData.HP);}
            if(hero.isGrounded&&foe.gameObject.activeInHierarchy&&Mathf.Abs(d.x)>=1.25f&&Mathf.Abs(d.x)<=3f&&Mathf.Abs(d.y)<1.2f)
            {Keys(d.x>0?Key.D:Key.A);InputSystem.Update();yield return .025;foreach(var w in SignalSword())yield return w;}
            else if(hero.isGrounded&&Mathf.Abs(d.x)<1.25f&&p.x> -57.5f&&p.x< -41f){Keys(d.x>0?Key.A:Key.D);yield return .035;}
            else if(hero.isGrounded&&p.x< -50.5f){Keys(Key.D);yield return .035;}
            else if(hero.isGrounded&&p.x> -48.5f&&Mathf.Abs(d.x)>5f){Keys(Key.A);yield return .035;}
            else {Keys();yield return .035;}
        }
        Keys();yield return .3;Check(Hero().isGrounded&&!Hero().isDead&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==before+1,"Actual freight security patrol defeated by ordinary sword; counted once. HP="+PlayerData.HP);
    }
    static IEnumerable<double> EarnedDepotPermit()
    {
        var h=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();Vector3 saved=default;
        Check(h.isGrounded&&PlayerData.HP==PlayerData.MaxHP&&h.CanDash&&h.CanWallJump&&!h.CanDoubleJump&&!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName)&&gm.TryGetCurrentRespawnPosition(out saved)&&Mathf.Abs(saved.x+74)<2.4f&&Vector2.Distance(saved,h.transform.position)<.5f,"Actual title reload of earned Depot west rest, no unearned movement or permit.");
        var cargo=UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(x=>x.sceneToLoad=="Castle10");
        Check(cargo.RequiredInventoryItem==FreightPermitTerminal.PermitItemName&&!PlayerData.HasInventoryItem(cargo.RequiredInventoryItem),"Actual Cargo Lift remains permit-gated before terminal.");
        foreach(var w in Walk(-68.3f,2.74f))yield return w;
        foreach(var w in Arc(-64.8f,4.74f,false))yield return w;
        foreach(var w in Walk(-60.9f,4.74f))yield return w;
        // The live security patrol closes the landing while Robin is still
        // above the pallet. Jump then use earned Dash to clear its approach,
        // turn and meet the patrol with sword range on the broad lower floor.
        foreach(var w in DepotSecurityCombat())yield return w;
        foreach(var w in Walk(-43.5f,2.74f))yield return w;
        var terminal=UnityEngine.Object.FindAnyObjectByType<FreightPermitTerminal>();
        Check(terminal!=null&&Vector2.Distance(terminal.transform.position,Hero().transform.position)<4&&!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName),"Actual terminal approached from earned west route.");
        Keys();yield return .15;Keys(Key.E);yield return .25;Keys();yield return .4;
        Check(PlayerData.GetInventoryItemCount(FreightPermitTerminal.PermitItemName)==1&&!Hero().CanDoubleJump,"Actual terminal E authorizes unique freight permit, no Double Jump.");
        Keys(Key.E);yield return .25;Keys();yield return .25;
        Check(PlayerData.GetInventoryItemCount(FreightPermitTerminal.PermitItemName)==1,"Actual repeat terminal interaction cannot duplicate the permit.");
        foreach(var w in Capture("EarnedDepotFreightPermit"))yield return w;
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit after freight permit.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        double end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual freight permit save timeout");yield return .05;}yield return .35;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,FreightPermitTerminal.PermitItemName)&&disk.checkpointRespawnSceneName=="Castle9"&&Vector2.Distance(disk.checkpointRespawnPosition,saved)<.2f&&Has(disk,PlayerData.DashPickupItemName)&&Has(disk,PlayerData.WallJumpPickupItemName)&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Actual freight permit and safe west rest persist, earned movement unchanged.");
    }
    // Strict continuity uses ordinary, full-height vertical-first jump recovery
    // after live combat knockback. No enemy, position, or health mutation.
    static IEnumerable<double> StrictDepotRecoveryJump(float x,float y)
    {
        var start=Hero().transform.position;float peak=start.y;
        Check(Hero().isGrounded&&!Hero().isDead,"Actual recovery jump takeoff "+start);
        Keys();InputSystem.Update();yield return .075;
        Keys(Key.Space);InputSystem.Update();yield return .12;
        double end=EditorApplication.timeSinceStartup+4;
        while(!Hero().isDead&&EditorApplication.timeSinceStartup<end&&Mathf.Abs(Hero().transform.position.x-x)>.27f)
        {
            peak=Mathf.Max(peak,Hero().transform.position.y);
            Keys(Hero().transform.position.x<x?Key.D:Key.A,Key.Space);InputSystem.Update();yield return .025;
        }
        Keys(Key.Space);InputSystem.Update();end=EditorApplication.timeSinceStartup+3;
        while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end){peak=Mathf.Max(peak,Hero().transform.position.y);yield return .025;}
        Keys();InputSystem.Update();yield return .08;
        var p=Hero().transform.position;
        Debug.Log(Result+": Actual vertical-first shelf recovery "+start+" peak="+peak+" -> "+p+" expected "+x+","+y+" HP="+PlayerData.HP);
        Check(Hero().isGrounded&&!Hero().isDead,"Actual grounded physical recovery landing.");
    }
    // A crow can push Robin off the eastern edge. The service floor east
    // of the loading stack cannot be walked through that solid stack.
    // Approach its east face and make an ordinary jump back onto it.
    static IEnumerable<double> StrictReturnToLoadingEast()
    {
        double end=EditorApplication.timeSinceStartup+8;
        while(!Hero().isDead&&EditorApplication.timeSinceStartup<end)
        {
            var p=Hero().transform.position;
            if(Hero().isGrounded&&Mathf.Abs(p.y-2.74f)<.65f&&p.x>=-20.05f&&p.x<=-18.65f)
            {Keys();InputSystem.Update();yield return .12;yield break;}
            Keys(p.x> -19.3f?Key.A:Key.D);InputSystem.Update();yield return .025;
        }
        throw new InvalidOperationException("Actual eastern service floor approach failed at "+Hero().transform.position);
    }
    static IEnumerable<double> StrictDepotReturnToCrowShelf()
    {
        for(int attempt=0;attempt<5;attempt++)
        {
            var p=Hero().transform.position;
            Debug.Log(Result+": Actual crow shelf recovery attempt "+attempt+" from "+p+" HP="+PlayerData.HP);
            if(p.y<5.5f&&p.x> -19.9f)
            {
                foreach(var w in StrictReturnToLoadingEast())yield return w;
                foreach(var w in TryHeal(true))yield return w;
                foreach(var w in StrictDepotRecoveryJump(-23.5f,4.74f))yield return w;
                p=Hero().transform.position;
            }
            else if(p.y<3.6f)
            {
                foreach(var w in Walk(-27.2f,2.74f,true))yield return w;
                foreach(var w in TryHeal(true))yield return w;
                foreach(var w in StrictDepotRecoveryJump(-23.5f,4.74f))yield return w;
                p=Hero().transform.position;
            }
            if(p.y<3.6f)continue;
            if(p.y<5.5f)
            {
                if(p.x> -19.9f||p.x< -26.6f)continue;
                // The loading deck ends near -20.4. Stop before its lip
                // and retain the vertical-first jump which passed live.
                foreach(var w in Walk(-21.2f,4.74f,true))yield return w;
                if(Hero().transform.position.y<3.6f)continue;
                foreach(var w in StrictDepotRecoveryJump(-16.7f,6.74f))yield return w;
                p=Hero().transform.position;
            }
            if(p.y<5.5f)continue;
            if(Mathf.Abs(p.y-6.74f)<.9f&&p.x>=-18.5f&&p.x<=-11.9f)
            {
                foreach(var w in Walk(-12.3f,6.74f,true))yield return w;
                foreach(var w in TryHeal(true))yield return w;
                yield break;
            }
        }
        throw new InvalidOperationException("Actual strict warehouse shelf recovery exhausted real jump attempts.");
    }
    static IEnumerable<double> DepotReturnToCrowShelf()
    {
        if(!string.IsNullOrEmpty(Get("StrictDigest"))){foreach(var w in StrictDepotReturnToCrowShelf())yield return w;yield break;}
        float y=Hero().transform.position.y;
        if(y<3.6f){foreach(var w in Walk(-27.2f,2.74f))yield return w;foreach(var w in Arc(-23.5f,4.74f,false))yield return w;}
        if(Hero().transform.position.y<5.5f){foreach(var w in Walk(-20.4f,4.74f))yield return w;foreach(var w in Arc(-16.7f,6.74f,false))yield return w;}
        foreach(var w in Walk(-12.3f,6.74f))yield return w;
    }
    static IEnumerable<double> DepotShelfEncounter(string name,string species,float takeoffX,float baseY,float landingX,float landingY)
    {
        var foe=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EnemyBase>(true)).Single(e=>e.name==name);
        int prior=BestiaryProgress.Defeated(species);double end=EditorApplication.timeSinceStartup+32;float next=0;
        while(foe!=null&&foe.hp>0)
        {
            var h=Hero();Vector2 p=h.transform.position,d=(Vector2)foe.transform.position-p;
            if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual "+name+" combat failed: hero="+p+" enemy="+foe.transform.position+" HP="+PlayerData.HP);
            if(Time.time>next){next=Time.time+.8f;Debug.Log(Result+": "+name+" hero="+p+" enemy="+foe.transform.position+" HP="+PlayerData.HP);}
            if(foe.gameObject.activeInHierarchy&&h.isGrounded&&Mathf.Abs(d.x)<1.35f&&d.y>1.05f&&d.y<3.2f){foreach(var w in SignalSword(true))yield return w;}
            else if(foe.gameObject.activeInHierarchy&&Mathf.Abs(d.x)>1.15f&&Mathf.Abs(d.x)<3f&&Mathf.Abs(d.y)<1.3f)
            {Keys(d.x>0?Key.D:Key.A);InputSystem.Update();yield return .025;foreach(var w in SignalSword())yield return w;}
            else if(name=="Hoist lookout crow"&&h.isGrounded&&p.y<baseY-.9f)
            {
                if(foe.transform.position.y<4.5f&&p.y<3.6f)
                {if(Mathf.Abs(d.x)>2.9f)Keys(d.x>0?Key.D:Key.A);else if(Mathf.Abs(d.x)<1.15f)Keys(d.x>0?Key.A:Key.D);else Keys();yield return .035;}
                else foreach(var w in DepotReturnToCrowShelf())yield return w;
            }
            else if(h.isGrounded&&Mathf.Abs(p.y-baseY)<.9f)
            {
                if(Mathf.Abs(p.x-takeoffX)>.3f){Keys(p.x<takeoffX?Key.D:Key.A);yield return .035;continue;}
                Keys();InputSystem.Update();yield return .035;Keys(Key.D,Key.Space);InputSystem.Update();yield return name=="Hoist lookout crow"?.42:.20;Keys();InputSystem.Update();
                foreach(var w in SignalSword())yield return w;
                while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
            }
            else if(h.isGrounded&&Mathf.Abs(p.y-landingY)<.9f&&Mathf.Abs(d.x)>2.9f){Keys(d.x>0?Key.D:Key.A);yield return .035;}
            else if(h.isGrounded&&Mathf.Abs(p.y-landingY)<.9f&&Mathf.Abs(d.x)<1.15f){Keys(d.x>0?Key.A:Key.D);yield return .035;}
            else {Keys();yield return .035;}
        }
        Keys();yield return .25;double settle=EditorApplication.timeSinceStartup+3;
        while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<settle)yield return .035;
        Check(Hero().isGrounded&&!Hero().isDead&&BestiaryProgress.Defeated(species)==prior+1,"Actual "+name+" defeated, Bestiary counted once; HP="+PlayerData.HP);
        if(name=="Hoist lookout crow"&&Hero().transform.position.y<baseY-.9f){foreach(var w in DepotReturnToCrowShelf())yield return w;}
        if(Mathf.Abs(Hero().transform.position.y-baseY)<.9f){foreach(var w in Walk(takeoffX,baseY))yield return w;foreach(var w in Arc(landingX,landingY,false))yield return w;}
        else{foreach(var w in Walk(landingX,landingY))yield return w;}
    }
    static IEnumerable<double> DefendDepotCrane()
    {
        var scout=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<RocketPack>(true)).Single(e=>e.name=="Overhead crane scout");
        int prior=BestiaryProgress.Defeated(BestiaryCatalog.JetpackId);
        double end=EditorApplication.timeSinceStartup+42;float next=0;
        foreach(var w in Walk(-7.6f,8.74f))yield return w;
        while(scout!=null&&scout.hp>0)
        {
            var h=Hero();Vector2 p=h.transform.position,d=(Vector2)scout.transform.position-p;
            if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual crane scout defense timed out: hero="+p+" scout="+scout.transform.position+" HP="+PlayerData.HP);
            if(Time.time>next){next=Time.time+.65f;Debug.Log(Result+": Crane scout defense hero="+p+" scout="+scout.transform.position+" grounded="+h.isGrounded+" HP="+PlayerData.HP);}
            if(scout.gameObject.activeInHierarchy&&Mathf.Abs(d.x)<1.25f&&d.y>1.05f&&d.y<3.2f)
            {foreach(var w in SignalSword(true))yield return w;}
            else if(scout.gameObject.activeInHierarchy&&Mathf.Abs(d.x)>=1.25f&&Mathf.Abs(d.x)<=3f&&Mathf.Abs(d.y)<1.35f)
            {Keys(d.x>0?Key.D:Key.A);InputSystem.Update();yield return .025;foreach(var w in SignalSword())yield return w;}
            else if(h.isGrounded&&PlayerData.HP<=1&&PlayerData.Energy>=5&&d.magnitude>4.0f){foreach(var w in TryHeal())yield return w;}
            else if(h.isGrounded&&p.y<7.5f)
            {
                if(scout.transform.position.y<4.5f&&p.y<3.6f)
                {if(Mathf.Abs(d.x)>2.9f)Keys(d.x>0?Key.D:Key.A);else if(Mathf.Abs(d.x)<1.15f)Keys(d.x>0?Key.A:Key.D);else Keys();yield return .035;}
                else {foreach(var w in DepotReturnToCrowShelf())yield return w;foreach(var w in Arc(-8.5f,8.74f,false))yield return w;}
            }
            else if(h.isGrounded&&Mathf.Abs(p.y-8.74f)<.9f&&Mathf.Abs(p.x+7.6f)>.45f){Keys(p.x< -7.6f?Key.D:Key.A);yield return .035;}
            else{Keys();yield return .035;}
        }
        Keys();yield return .25;double settle=EditorApplication.timeSinceStartup+3;
        while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<settle)yield return .035;
        Check(Hero().isGrounded&&!Hero().isDead&&BestiaryProgress.Defeated(BestiaryCatalog.JetpackId)==prior+1,"Actual crane scout fought from broad shelf/floor before boarding; HP="+PlayerData.HP);
        if(Hero().transform.position.y<7.5f){foreach(var w in DepotReturnToCrowShelf())yield return w;foreach(var w in Arc(-8.5f,8.74f,false))yield return w;}
        foreach(var w in TryHeal())yield return w;
    }
    // The exact Civil-route save can reach this shelf at a different thrower
    // phase than the old isolated run. Observe the actual ball and recover
    // via the original lower floor if the live projectile knocks Robin off.
    static IEnumerable<double> StrictDepotSortingApproach()
    {
        var foe=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Thrower>(true)).Single(e=>e.name=="Sorting stack thrower");
        for(int attempt=0;attempt<3;attempt++)
        {
            var h=Hero();Check(!h.isDead&&h.isGrounded,"Actual grounded sorting shelf approach.");
            if(h.transform.position.y<3.6f)
            {
                foreach(var w in Walk(-27.2f,2.74f,true))yield return w;
                foreach(var w in TryHeal(true))yield return w;
                foreach(var w in Arc(-23.5f,4.74f,false))yield return w;
            }
            var ball=foe.transform.Find("SpikeBall");
            Check(ball!=null,"Actual sorting thrower has a visible held ball.");
            // Wait for the incoming shot to pass rather than walking into it.
            double end=EditorApplication.timeSinceStartup+8;
            while(ball.gameObject.activeInHierarchy&&foe.gameObject.activeInHierarchy&&Hero().isGrounded&&Hero().transform.position.y>3.6f)
            {if(Hero().isDead||EditorApplication.timeSinceStartup>end)break;Keys();yield return .025;}
            Keys();yield return .3;
            end=EditorApplication.timeSinceStartup+5;
            while(!Hero().isDead&&EditorApplication.timeSinceStartup<end)
            {
                h=Hero();var p=h.transform.position;
                if(h.isGrounded&&p.y<3.6f)break;
                if(h.isGrounded&&Mathf.Abs(p.x+20.4f)<.35f&&Mathf.Abs(p.y-4.74f)<.6f)
                {Keys();yield return .1;if(Hero().isGrounded&&Hero().transform.position.y>4f){Check(true,"Actual recovered shelf landing before sorting thrower.");yield break;}}
                Keys(p.x< -20.4f?Key.D:Key.A);yield return .025;
            }
            Keys();end=EditorApplication.timeSinceStartup+3;
            while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .025;
            Check(Hero().isGrounded&&!Hero().isDead,"Actual sorting approach survives original projectile.");
            Debug.Log(Result+": Actual sorting shelf approach retry after live contact: "+Hero().transform.position+" HP="+PlayerData.HP);
        }
        throw new InvalidOperationException("Actual sorting shelf approach exhausted ordinary retries.");
    }
    static IEnumerable<double> StrictDepotSortingJump(Thrower foe)
    {
        for(int attempt=0;attempt<3;attempt++)
        {
            // Wait for a real shot release and its travel past the takeoff,
            // then use a full-height jump, not a short horizontal hop.
            double end=EditorApplication.timeSinceStartup+8;
            while(!Hero().isDead&&Hero().isGrounded&&Hero().transform.position.y>4f&&
                (foe.VisualHeldBallActive||foe.VisualReleaseAge<.52f))
            {if(EditorApplication.timeSinceStartup>end)break;Keys();yield return .025;}
            if(Hero().isGrounded&&Hero().transform.position.y>4f&&!Hero().isDead)
            {
                var start=Hero().transform.position;float maxY=start.y;Keys();InputSystem.Update();yield return .075;
                Keys(Key.Space);InputSystem.Update();yield return .12;
                end=EditorApplication.timeSinceStartup+3;
                while(!Hero().isDead&&EditorApplication.timeSinceStartup<end&&Mathf.Abs(Hero().transform.position.x+16.7f)>.27f)
                {
                    maxY=Mathf.Max(maxY,Hero().transform.position.y);
                    Keys(Hero().transform.position.x< -16.7f?Key.D:Key.A,Key.Space);InputSystem.Update();yield return .025;
                    if(Hero().isGrounded&&Hero().transform.position.y<4f)break;
                }
                Keys(Key.Space);InputSystem.Update();end=EditorApplication.timeSinceStartup+3;
                while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end){maxY=Mathf.Max(maxY,Hero().transform.position.y);yield return .025;}
                Keys();InputSystem.Update();yield return .08;
                var p=Hero().transform.position;
                Debug.Log(Result+": Actual timed sorting jump from "+start+" peak="+maxY+" to "+p+" HP="+PlayerData.HP);
                if(Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(p.y-6.74f)<.65f&&Mathf.Abs(p.x+16.7f)<1f){Check(true,"Actual upper sorting platform reached after live projectile passes.");yield break;}
            }
            Check(Hero().isGrounded&&!Hero().isDead,"Actual sorting jump survives and can retry from original geometry.");
            if(Hero().transform.position.y<4f)foreach(var w in StrictDepotSortingApproach())yield return w;
            else if(Mathf.Abs(Hero().transform.position.x+20.4f)>.35f)foreach(var w in Walk(-20.4f,4.74f,true))yield return w;
        }
        throw new InvalidOperationException("Actual sorting jump retries exhausted.");
    }
    static IEnumerable<double> EarnedDepotHoist()
    {
        var h=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(h.isGrounded&&h.CanDash&&h.CanWallJump&&!h.CanDoubleJump&&PlayerData.GetInventoryItemCount(FreightPermitTerminal.PermitItemName)==1&&gm.TryGetCurrentRespawnPosition(out var saved)&&Mathf.Abs(saved.x+74)<2.4f&&Vector2.Distance(saved,h.transform.position)<.5f,"Actual reload retains the earned permit and west rest, no Double Jump.");
        if(PlayerData.HP<PlayerData.MaxHP){foreach(var w in Walk(-77.8f,2.74f))yield return w;foreach(var w in Walk(-73.6f,2.74f))yield return w;}
        Check(PlayerData.HP==PlayerData.MaxHP,"Actual west rest restores full health before warehouse ascent.");
        foreach(var w in Walk(-68.3f,2.74f))yield return w;
        foreach(var w in Arc(-64.8f,4.74f,false))yield return w;
        foreach(var w in Walk(-60.9f,4.74f))yield return w;
        foreach(var w in DepotSecurityCombat())yield return w;
        foreach(var w in Walk(-43.5f,2.74f))yield return w;
        Check(PlayerData.GetInventoryItemCount(FreightPermitTerminal.PermitItemName)==1,"Earned freight control remains authorized after revisit.");
        if(!string.IsNullOrEmpty(Get("StrictDigest"))){foreach(var w in TryHeal(true))yield return w;}
        foreach(var w in Walk(-27.2f,2.74f))yield return w;
        foreach(var w in DepotShelfEncounter("Loading stack guard",BestiaryCatalog.WarriorId,-27.2f,2.74f,-23.5f,4.74f))yield return w;
        if(!string.IsNullOrEmpty(Get("StrictDigest"))){foreach(var w in StrictDepotSortingApproach())yield return w;}
        else {foreach(var w in Walk(-20.4f,4.74f))yield return w;}
        var foe=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Thrower>(true)).Single(e=>e.name=="Sorting stack thrower");
        var ball=foe.transform.Find("SpikeBall");Check(ball!=null&&foe.gameObject.activeInHierarchy,"Visible sorting thrower telegraphs shot.");
        double end=EditorApplication.timeSinceStartup+8;while(ball.gameObject.activeInHierarchy){if(Hero().isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual sorting thrower windup wait failed.");Keys();yield return .025;}
        if(!string.IsNullOrEmpty(Get("StrictDigest"))){foreach(var w in StrictDepotSortingJump(foe))yield return w;}
        else {foreach(var w in Arc(-16.7f,6.74f,false))yield return w;}
        int defeats=BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId);end=EditorApplication.timeSinceStartup+12;
        while(foe!=null&&foe.hp>0)
        {
            var hero=Hero();Vector2 p=hero.transform.position,d=(Vector2)foe.transform.position-p;
            if(hero.isDead||EditorApplication.timeSinceStartup>end||!hero.isGrounded||Mathf.Abs(p.y-6.74f)>.9f)throw new InvalidOperationException("Actual sorting thrower fight failed: hero="+p+" enemy="+foe.transform.position+" HP="+PlayerData.HP);
            if(Mathf.Abs(d.x)>1.2f&&Mathf.Abs(d.x)<3&&Mathf.Abs(d.y)<1.3f){Keys(d.x>0?Key.D:Key.A);InputSystem.Update();yield return .025;foreach(var w in SignalSword())yield return w;}
            else if(Mathf.Abs(d.x)>=3&&p.x> -17.75f&&p.x< -12.3f){Keys(d.x>0?Key.D:Key.A);yield return .035;}
            else if(Mathf.Abs(d.x)<1.2f&&p.x> -17.75f&&p.x< -12.3f){Keys(d.x>0?Key.A:Key.D);yield return .035;}
            else {Keys();yield return .035;}
        }
        Keys();yield return .25;Check(Hero().isGrounded&&!Hero().isDead&&BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId)==defeats+1,"Actual sorting thrower defeated by sword; HP="+PlayerData.HP);
        foreach(var w in Walk(-12.3f,6.74f))yield return w;
        foreach(var w in TryHeal())yield return w;
        if(!string.IsNullOrEmpty(Get("StrictDigest")))
        {
            // A crow which dives to the service floor need not be pursued.
            // Use the open upper ledge while it is committed below, then
            // defend against the actual upper crane scout.
            foreach(var w in TryHeal(true))yield return w;
            var crow=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EnemyBase>(true)).Single(e=>e.name=="Hoist lookout crow");
            double gap=EditorApplication.timeSinceStartup+6;
            while(crow!=null&&crow.hp>0&&crow.transform.position.y>4.5f&&EditorApplication.timeSinceStartup<gap){Keys();yield return .025;}
            Check(!Hero().isDead&&Hero().isGrounded,"Actual crow avoidance takeoff from sorting shelf.");
            if(crow!=null&&crow.hp>0&&crow.transform.position.y<4.5f)
            {
                Debug.Log(Result+": Actual crow commits to lower service floor; selecting actual upper route without chasing it.");
                foreach(var w in Arc(-8.5f,8.74f,false))yield return w;
                Check(Hero().isGrounded&&!Hero().isDead,"Actual upper ledge crossed with crow still active.");
            }
            else {foreach(var w in DepotShelfEncounter("Hoist lookout crow",BestiaryCatalog.CrowId,-12.3f,6.74f,-8.5f,8.74f))yield return w;}
        }
        else {foreach(var w in DepotShelfEncounter("Hoist lookout crow",BestiaryCatalog.CrowId,-12.3f,6.74f,-8.5f,8.74f))yield return w;}
        foreach(var w in DefendDepotCrane())yield return w;
        foreach(var w in TryHeal(true))yield return w;
        foreach(var w in Walk(-5.4f,8.74f))yield return w;
        var hoist=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MovingPlatform2D>(true)).Single(m=>m.name=="Cargo sorting hoist");
        MovingPlatform2D boarded=null;
        foreach(var w in Board(()=>Vector2.Distance(hoist.CurrentPosition,new Vector2(-2.5f,7.5f))<.5f?new[]{hoist}:Array.Empty<MovingPlatform2D>(),m=>boarded=m))yield return w;
        Check(boarded==hoist&&OnDeck(hoist),"Actual earned-route player aboard sorting hoist.");
        foreach(var w in Ride(hoist,p=>p.x>7.6f&&p.y>15.7f))yield return w;
        // Ordinary jump-Dash transit over the upper lookouts firing position, rather than landing on its head.
        var launch=Hero().transform.position;Check(Hero().isGrounded&&Hero().CanDash&&!Hero().isDead,"Actual takeoff toward the upper platform.");
        // Leave the hoist slightly earlier and dash after rising for 0.12 s, so the
        // upper thrower's live shot is not met during the slower original jump.
        Keys(Key.D,Key.Space);InputSystem.Update();yield return .12;
        Keys(Key.D,Key.LeftShift);InputSystem.Update();end=EditorApplication.timeSinceStartup+2;
        while(Hero().transform.position.x<17.5f&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .025;
        Keys();InputSystem.Update();end=EditorApplication.timeSinceStartup+4;
        while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .025;
        Check(Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(Hero().transform.position.y-18.74f)<.9f&&Hero().transform.position.x>15f&&Hero().transform.position.x<20f,"Actual upper jump-Dash from "+launch+" to "+Hero().transform.position+" HP="+PlayerData.HP);
        foreach(var w in Walk(18.6f,18.74f))yield return w;
        var rest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(rest);
        Check(rest.hasCheckpointRespawnPosition&&rest.checkpointRespawnSceneName=="Castle9"&&Mathf.Abs(rest.checkpointRespawnPosition.x+74f)<2.4f&&Mathf.Abs(rest.checkpointRespawnPosition.y-2.74f)<.3f&&Hero().isGrounded&&PlayerData.HP>0&&!Hero().CanDoubleJump,"Actual upper Depot landing reached after live hoist; only west recovery remains, HP="+PlayerData.HP);
        foreach(var w in Capture("EarnedDepotUpperRest"))yield return w;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,FreightPermitTerminal.PermitItemName)&&disk.checkpointRespawnSceneName=="Castle9"&&Vector2.Distance(disk.checkpointRespawnPosition,rest.checkpointRespawnPosition)<.1f&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Former upper Depot recovery cannot change actual west save; earned permit preserved.");
        foreach(var w in EarnedCargoLift())yield return w;
    }
    static IEnumerable<double> EarnedCargoLift()
    {
        var h=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(h.isGrounded&&!h.isDead&&h.CanDash&&!h.CanDoubleJump&&PlayerData.HP>0&&PlayerData.GetInventoryItemCount(FreightPermitTerminal.PermitItemName)==1&&gm.TryGetCurrentRespawnPosition(out var saved)&&(Get("Mode")=="depot-hoist"?Mathf.Abs(saved.x+74f)<2.4f&&Mathf.Abs(saved.y-2.74f)<.3f&&Vector2.Distance(h.transform.position,new Vector2(18.6f,18.74f))<1.2f:Mathf.Abs(saved.x-18.6f)<2.4f&&Mathf.Abs(saved.y-18.74f)<.3f),"Actual upper warehouse landing and earned permit; surviving recovery anchor unchanged.");
        foreach(var w in Walk(16.6f,18.74f))yield return w;
        Keys(Key.E);yield return .25;Keys();foreach(var w in Arrival("Castle10"))yield return w;Guard();
        Check(Hero().CanDash&&!Hero().CanDoubleJump&&Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(Hero().transform.position.x+79.2f)<2f,"Actual E uses earned permit and enters lower Cargo Lift safely.");
        foreach(var w in Walk(-73.6f,2.74f))yield return w;
        var carriage=UnityEngine.Object.FindObjectsByType<MovingPlatform2D>().Single(m=>m.name=="Freight lift carriage");MovingPlatform2D boarded=null;
        foreach(var w in Board(()=>carriage.CurrentPosition.y<2.1f?new[]{carriage}:Array.Empty<MovingPlatform2D>(),m=>boarded=m))yield return w;
        Check(boarded==carriage&&OnDeck(carriage),"Actual grounded passenger boards the lower freight carriage.");
        foreach(var w in Ride(carriage,p=>p.y>16.1f))yield return w;
        foreach(var w in Arc(-63.8f,18.74f,false))yield return w;
        foreach(var w in Walk(-61.8f,18.74f))yield return w;
        var rest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(rest);
        Check(rest.hasCheckpointRespawnPosition&&rest.checkpointRespawnSceneName=="Castle10"&&Mathf.Abs(rest.checkpointRespawnPosition.x+61.8f)<2.4f&&Mathf.Abs(rest.checkpointRespawnPosition.y-18.74f)<.3f&&PlayerData.HP==PlayerData.MaxHP,"Actual upper station rest recorded.");
        foreach(var w in Walk(-57.5f,18.74f))yield return w;yield return .3;
        Check(PlayerData.HasCollectedCoinPickup("castle10-lift-cache-01")&&Hero().CanDash&&!Hero().CanDoubleJump&&!Hero().isDead,"Actual upper station 15-coin cache collected with earned mobility.");
        foreach(var w in Capture("EarnedCargoLiftUpperStation"))yield return w;
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit at upper Cargo station.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        double end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Cargo Lift save timeout");yield return .05;}yield return .35;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,FreightPermitTerminal.PermitItemName)&&disk.checkpointRespawnSceneName=="Castle10"&&Vector2.Distance(disk.checkpointRespawnPosition,rest.checkpointRespawnPosition)<.1f&&disk.collectedCoinPickupIds.Contains("castle10-lift-cache-01")&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Actual upper Cargo station save retains earned cache, permit and no Double Jump.");
    }
    static IEnumerable<double> EarnedCustoms()
    {
        var h=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(h.isGrounded&&!h.isDead&&h.CanDash&&!h.CanDoubleJump&&PlayerData.HP==PlayerData.MaxHP&&PlayerData.HasCollectedCoinPickup("castle10-lift-cache-01")&&gm.TryGetCurrentRespawnPosition(out var saved)&&Mathf.Abs(saved.x+61.8f)<2.4f,"Actual reload starts at the earned Cargo Lift upper rest with cache.");
        foreach(var w in Walk(-55.7f,18.74f))yield return w;
        Keys(Key.E);yield return .25;Keys();foreach(var w in Arrival("Castle11"))yield return w;Guard();
        Check(Hero().isGrounded&&!Hero().isDead&&!PlayerData.HasInventoryItem(TransitSealPickup.ItemName),"Actual E enters Customs before the seal reward.");
        foreach(var w in Walk(-74f,2.74f))yield return w;
        var gate=UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(r=>r.sceneToLoad=="Castle12");
        Check(gate.GetComponent<RoomDoorVisual>()?.RenderedLocked==true,"Neutral Station doorway visibly locked until this arena is beaten.");
        foreach(var w in FightEasternGauntlet(true))yield return w;
        foreach(var w in Walk(-30f,2.74f))yield return w;yield return .4;
        Check(PlayerData.GetInventoryItemCount(TransitSealPickup.ItemName)==1&&StoryJournal.IsRecorded("customs-warrant")&&gate.GetComponent<RoomDoorVisual>()?.RenderedLocked==false,"Actual earned Transit Seal and warrant collected; doorway unlocks after real combat.");
        foreach(var w in Walk(-21.5f,2.74f))yield return w;
        Keys(Key.E);yield return .25;Keys();foreach(var w in Arrival("Castle12"))yield return w;Guard();
        Check(Hero().isGrounded&&!Hero().isDead&&PlayerData.HasInventoryItem(TransitSealPickup.ItemName)&&!Hero().CanDoubleJump,"Actual authorized Neutral Station arrival after combat.");
        foreach(var w in Walk(-73f,2.74f))yield return w;
        var rest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(rest);
        Check(rest.hasCheckpointRespawnPosition&&rest.checkpointRespawnSceneName=="Castle12"&&Mathf.Abs(rest.checkpointRespawnPosition.x+73f)<2.4f&&PlayerData.HP==PlayerData.MaxHP,"Actual Neutral Station rest restores and records health.");
        foreach(var w in Walk(-65f,2.74f))yield return w;yield return .8;
        Check(StoryJournal.IsRecorded("marn-account")&&GameObject.Find("Courier dialogue")!=null,"Actual Marn testimony on approach recorded in journal.");
        foreach(var w in Capture("EarnedNeutralStationMarn"))yield return w;
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit at Neutral Station.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        double end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Neutral Station save timeout");yield return .05;}yield return .35;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,TransitSealPickup.ItemName)&&disk.completedGauntletKeys.Contains("castle11-transit-customs")&&disk.checkpointRespawnSceneName=="Castle12"&&Vector2.Distance(disk.checkpointRespawnPosition,rest.checkpointRespawnPosition)<.1f&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Actual Neutral Station save retains legitimately earned arena completion and seal, no Double Jump.");
    }
    static IEnumerable<double> RailheadWalkCombat(float x,float y,params string[] selectedEnemies)
    {
        double end=EditorApplication.timeSinceStartup+40,nextWitness=0,nextJump=0;int bulkheadRetries=0;
        string[] names=selectedEnemies.Length>0?selectedEnemies:new[]{"Railhead ground patrol","Railhead overhead guard","Trench watch","Upper trench thrower","Gantry sentinel","Bulkhead aerial scout","Freight exit patrol"};
        while(true)
        {
            var h=Hero();Vector2 p=h.transform.position;
            if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Railhead travel toward "+x+","+y+" failed at "+p+" HP="+PlayerData.HP);
            if(Mathf.Abs(x+14.9f)<.1f&&h.isGrounded&&p.y<3.6f){Check(++bulkheadRetries<=2,"Actual scout knockback fell onto safe floor; retry upper stairs.");Keys();yield return .45;foreach(var w in TryHeal(true))yield return w;foreach(var w in Walk(-17.75f,2.74f))yield return w;foreach(var w in Arc(-19f,4.74f,false))yield return w;foreach(var w in Arc(-16f,6.74f,false))yield return w;continue;}
            var enemies=UnityEngine.Object.FindObjectsByType<EnemyBase>().Where(e=>names.Contains(e.name)&&e.hp>0&&Vector2.Distance(p,e.transform.position)<7f).OrderBy(e=>Vector2.Distance(p,e.transform.position)).ToArray();
            var foe=enemies.FirstOrDefault(e=>Mathf.Abs(e.transform.position.y-p.y)<3.5f&&Mathf.Abs(e.transform.position.x-p.x)<3.3f);
            bool arrived=Mathf.Abs(p.x-x)<.25f&&h.isGrounded&&Mathf.Abs(p.y-y)<.85f;
            if(arrived&&foe==null){Keys();yield return .15;Check(h.isGrounded&&!h.isDead,"Actual Railhead segment arrived at "+h.transform.position+" HP="+PlayerData.HP);yield break;}
            if(EditorApplication.timeSinceStartup>nextWitness){nextWitness=EditorApplication.timeSinceStartup+1.3;Debug.Log(Result+": Actual Railhead approach goal="+x+","+y+" hero="+p+" close foe="+(foe==null?"none":foe.name+" at "+foe.transform.position+" HP="+foe.hp)+" heroHP="+PlayerData.HP);}
            if(h.isGrounded&&PlayerData.HP<=1&&PlayerData.Energy>=5&&!enemies.Any(e=>Vector2.Distance(p,e.transform.position)<4f)){foreach(var w in TryHeal())yield return w;continue;}
            if(foe!=null)
            {
                Vector2 d=(Vector2)foe.transform.position-p;
                if(Mathf.Abs(d.x)>=1.1f&&Mathf.Abs(d.x)<3.25f&&Mathf.Abs(d.y)<1.6f){foreach(var w in SwordPad(Vector2.zero,d.x>0?Key.D:Key.A))yield return w;continue;}
                if(Mathf.Abs(d.x)<1.35f&&d.y>1.0f&&d.y<3.5f){foreach(var w in SwordPad(Vector2.up))yield return w;continue;}
                if(!h.isGrounded&&Mathf.Abs(d.x)<1.25f&&d.y< -2f&&d.y> -3.6f){Keys(Key.Q);yield return .13;Keys();yield return .20;continue;}
                if(h.isGrounded&&Mathf.Abs(d.x)<1.15f&&Mathf.Abs(d.y)<1.6f&&EditorApplication.timeSinceStartup>nextJump){Key dir=p.x<x?Key.D:Key.A;Keys(dir,Key.Space);yield return .20;Keys();yield return .06;nextJump=EditorApplication.timeSinceStartup+.5;continue;}
            }
            if(Mathf.Abs(p.x-x)>.22f)Keys(p.x<x?Key.D:Key.A);else Keys();yield return .035;
        }
    }
    static IEnumerable<double> EarnedRailhead()
    {
        var h=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(h.isGrounded&&!h.isDead&&h.CanDash&&!h.CanDoubleJump&&PlayerData.HP==PlayerData.MaxHP&&PlayerData.HasInventoryItem(TransitSealPickup.ItemName)&&PlayerData.HasCompletedGauntlet(new[]{"castle11-transit-customs"})&&StoryJournal.IsRecorded("marn-account")&&gm.TryGetCurrentRespawnPosition(out var saved)&&Mathf.Abs(saved.x+73f)<2.4f,"Actual title reload preserves chapter-one seal, Marn and Neutral Station checkpoint.");
        foreach(var w in Walk(-77.4f,2.74f))yield return w;
        Keys(Key.T);yield return .25;Keys();yield return .15;
        var station=UnityEngine.Object.FindAnyObjectByType<FreightTransitStation>();
        Check(station!=null&&station.Registered&&Time.timeScale==0,"Actual T opens freight ledger and registers visited Neutral Station.");
        Keys(Key.T);yield return .2;Keys();yield return .2;Check(Time.timeScale>0,"Actual T closes freight ledger without departure.");
        foreach(var w in Walk(-57.2f,2.74f))yield return w;
        Keys(Key.E);yield return .25;Keys();foreach(var w in Arrival("SyrupworksRailhead"))yield return w;Guard();
        Check(Hero().isGrounded&&!Hero().isDead&&Hero().CanDash&&!Hero().CanDoubleJump,"Actual E enters North Railhead with genuinely earned mobility.");
        foreach(var w in Walk(-74f,2.74f))yield return w;
        var west=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(west);
        Check(west.checkpointRespawnSceneName=="SyrupworksRailhead"&&Mathf.Abs(west.checkpointRespawnPosition.x+74f)<2.4f&&PlayerData.HP==PlayerData.MaxHP,"Actual Railhead west rest activated.");
        int before=OrdinaryCount();
        foreach(var w in RailheadWalkCombat(-67.6f,2.74f))yield return w;
        foreach(var w in Arc(-65f,4.74f,false))yield return w;
        foreach(var w in RailheadWalkCombat(-42.1f,-1.26f))yield return w;
        foreach(var w in TryHeal(true))yield return w;
        foreach(var w in Arc(-39.1f,.74f,false))yield return w;
        foreach(var w in RailheadWalkCombat(-38.3f,.74f))yield return w;
        foreach(var w in Arc(-34.5f,2.74f,false))yield return w;
        foreach(var w in RailheadWalkCombat(-32.3f,2.74f))yield return w;
        foreach(var w in Arc(-28.5f,4.74f,false))yield return w;
        foreach(var w in RailheadWalkCombat(-23.6f,2.74f))yield return w;
        foreach(var w in Arc(-20.4f,4.74f,false))yield return w;
        foreach(var w in RailheadWalkCombat(-19f,4.74f))yield return w;
        foreach(var w in Arc(-16f,6.74f,false))yield return w;
        foreach(var w in RailheadWalkCombat(-14.9f,6.74f))yield return w;
        // The two-unit bulkhead accepts only a real grounded landing; if an attempt
        // falls into the original lower catch aisle, walk back and climb normally.
        bool bulkhead=false;
        for(int attempt=0;attempt<3&&!bulkhead;attempt++)
        {
            foreach(var w in Walk(-14.5f,6.74f))yield return w;
            foreach(var w in PilotArc(-11.15f,7.74f,-12.25f,-9.75f,v=>bulkhead=v))yield return w;
            if(!bulkhead&&attempt<2)
            {
                var p=Hero().transform.position;Check(Hero().isGrounded&&!Hero().isDead,"Actual bulkhead miss must settle without death.");
                if(p.y<3.6f){foreach(var w in TryHeal(true))yield return w;foreach(var w in Walk(-17.75f,2.74f))yield return w;foreach(var w in Arc(-19f,4.74f,false))yield return w;foreach(var w in Arc(-16f,6.74f,false))yield return w;}
                else Check(Mathf.Abs(p.y-6.74f)<.85f&&p.x>=-17.2f&&p.x<=-13.8f,"Actual missed bulkhead landed on known western shelf rather than an unintended route.");
                foreach(var w in RailheadWalkCombat(-14.9f,6.74f))yield return w;
            }
        }
        Check(bulkhead&&Hero().isGrounded&&!Hero().isDead&&Hero().transform.position.x>=-12.25f&&Hero().transform.position.x<=-9.75f,"Actual landing remains on the physical two-unit bulkhead top after bounded ordinary retries.");
        foreach(var w in Arc(-7.5f,6.74f,false))yield return w;
        foreach(var w in RailheadWalkCombat(-5.4f,6.74f))yield return w;
        foreach(var w in RailheadWalkCombat(7.5f,2.74f))yield return w;
        var rest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(rest);
        Check(rest.checkpointRespawnSceneName=="SyrupworksRailhead"&&Vector2.Distance(rest.checkpointRespawnPosition,west.checkpointRespawnPosition)<.1f&&PlayerData.HP>0&&OrdinaryCount()-before>=2,"Actual main Railhead lived route reaches former far recovery without changing sole west anchor; real defeats="+(OrdinaryCount()-before)+" HP="+PlayerData.HP);
        foreach(var w in Capture("EarnedRailheadFarRest"))yield return w;
        foreach(var w in Walk(12.5f,2.74f))yield return w;
        Keys(Key.E);yield return .25;Keys();foreach(var w in Arrival("SyrupworksPressureLock"))yield return w;Guard();
        foreach(var w in Walk(-74f,2.74f))yield return w;
        var pressureRest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(pressureRest);
        Check(pressureRest.checkpointRespawnSceneName=="SyrupworksPressureLock"&&Mathf.Abs(pressureRest.checkpointRespawnPosition.x+74f)<2.4f&&Hero().isGrounded&&!Hero().isDead&&PlayerData.HP==PlayerData.MaxHP,"Actual Pressure Lock entered and west rest active.");
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit at Pressure Lock.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        double saveEnd=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>saveEnd)throw new InvalidOperationException("Actual Pressure Lock save timeout");yield return .05;}yield return .35;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,TransitSealPickup.ItemName)&&Has(disk,FreightTransitStation.RegistrationItem("Castle12"))&&disk.visitedSceneNames.Contains("SyrupworksRailhead")&&disk.checkpointRespawnSceneName=="SyrupworksPressureLock"&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Actual Pressure Lock save retains seal, freight registration and no Double Jump.");
    }
    static IEnumerable<double> ActualPressureSwim(float x,float y)
    {
        double end=EditorApplication.timeSinceStartup+15,log=0;Vector2 start=Hero().transform.position;
        while(true)
        {
            var h=Hero();Vector2 p=h.transform.position;
            if(h.isDead||!h.isSwimming||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual swim goal "+x+","+y+" failed at "+p+" from "+start+" swimming="+h.isSwimming+" HP="+PlayerData.HP);
            if(Mathf.Abs(p.x-x)<.38f&&Mathf.Abs(p.y-y)<.46f){Keys();yield return .12;Check(h.isSwimming&&!h.isDead,"Actual swim reached "+h.transform.position+" from "+start);yield break;}
            if(EditorApplication.timeSinceStartup>log){log=EditorApplication.timeSinceStartup+1;Debug.Log(Result+": Actual swimming toward "+x+","+y+" at "+p+" HP="+PlayerData.HP);}
            var keys=new List<Key>();if(Mathf.Abs(p.x-x)>.25f)keys.Add(p.x<x?Key.D:Key.A);if(Mathf.Abs(p.y-y)>.25f)keys.Add(p.y<y?Key.W:Key.S);Keys(keys.ToArray());yield return .035;
        }
    }
    static IEnumerable<double> EarnedPressureValve()
    {
        var hero=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();var control=UnityEngine.Object.FindAnyObjectByType<SyrupworksSluiceControl>();
        Check(hero.isGrounded&&!hero.isDead&&hero.CanDash&&!hero.CanDoubleJump&&PlayerData.HP==PlayerData.MaxHP&&PlayerData.HasInventoryItem(TransitSealPickup.ItemName)&&FreightTransitStation.IsRegistered("Castle12")&&StoryJournal.IsRecorded("railhead-log")&&gm.TryGetCurrentRespawnPosition(out var saved)&&Mathf.Abs(saved.x+74f)<2.4f,"Actual title reload preserves Railhead clue, freight registration, seal, west Pressure Lock rest.");
        var roots=SceneManager.GetActiveScene().GetRootGameObjects();var decks=roots.SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Single(x=>x.name=="Raised pressure decks").gameObject;var lift=roots.SelectMany(g=>g.GetComponentsInChildren<MovingPlatform2D>(true)).Single(x=>x.name=="Sluice-powered pressure lift");
        var doors=UnityEngine.Object.FindObjectsByType<RoomTransition>();var pump=doors.Single(r=>r.sceneToLoad=="SyrupworksPumpHall");var intake=doors.Single(r=>r.sceneToLoad=="Castle7");
        Check(control!=null&&!control.IsOpen&&!decks.activeInHierarchy&&!lift.gameObject.activeInHierarchy&&pump.GetComponent<RoomDoorVisual>()?.RenderedLocked==true&&intake.GetComponent<RoomDoorVisual>()?.RenderedLocked==true,"Actual initial sluice, lift and both gated passages are closed.");
        foreach(var w in Walk(-65.7f,2.74f))yield return w;
        double end=EditorApplication.timeSinceStartup+9;
        while(!Hero().isSwimming||Hero().transform.position.x< -61.5f){if(Hero().isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual approach into syrup basin failed at "+Hero().transform.position);Keys(Key.D);yield return .035;}
        Keys();yield return .12;Check(Hero().isSwimming,"Actual ordinary movement enters harmless syrup swimming.");
        foreach(var w in ActualPressureSwim(-54f,-1.85f))yield return w;yield return .3;
        Check(PlayerData.HasCollectedCoinPickup("syrupworks-pressure-cache"),"Actual submerged 10-coin cache earned through swimming without placement.");
        foreach(var w in ActualPressureSwim(-46.4f,2.25f))yield return w;
        Check(Hero().isSwimming,"Actual swim reaches surface beside far bank.");
        Keys(Key.D,Key.Space);yield return .65;Keys();end=EditorApplication.timeSinceStartup+4;
        while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
        Check(Hero().isGrounded&&!Hero().isSwimming&&!Hero().isDead&&Hero().transform.position.x> -45f&&Mathf.Abs(Hero().transform.position.y-2.74f)<.9f,"Actual swim-jump lands on far bank at "+Hero().transform.position+" HP="+PlayerData.HP);
        foreach(var w in Walk(-40.5f,2.74f))yield return w;
        Check(StoryJournal.IsRecorded("sluice-record"),"Actual altered sluice evidence recorded on approach.");
        foreach(var w in Walk(-33f,2.74f))yield return w;Keys(Key.E);yield return .3;Keys();yield return .4;
        Check(control.IsOpen&&PlayerData.GetInventoryItemCount(SyrupworksSluiceControl.SluiceItemName)==1&&decks.activeInHierarchy&&lift.gameObject.activeInHierarchy&&pump.GetComponent<RoomDoorVisual>()?.RenderedLocked==false&&intake.GetComponent<RoomDoorVisual>()?.RenderedLocked==false,"Actual E opens persistent pressure valve, raised decks, physical lift and both passages.");
        foreach(var w in Capture("EarnedPressureValveOpen"))yield return w;
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit available after earned valve.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual pressure valve save timeout");yield return .05;}yield return .35;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,SyrupworksSluiceControl.SluiceItemName)&&Has(disk,FreightTransitStation.RegistrationItem("Castle12"))&&disk.checkpointRespawnSceneName=="SyrupworksPressureLock"&&disk.collectedCoinPickupIds.Contains("syrupworks-pressure-cache")&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Actual persistent valve, submerged cache, earned registration and west rest save, no Double Jump.");
    }
    static IEnumerable<double> EarnedVentCross(TimedSteamVent vent,float x,float y)
    {
        double end=EditorApplication.timeSinceStartup+12;
        while(vent.Stage!=TimedSteamVent.VentStage.Quiet||vent.StageRemaining<1.35f){if(Hero().isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual readable steam quiet window failed: "+vent.name);Keys();yield return .035;}
        int hp=PlayerData.HP;Debug.Log(Result+": Actual visible quiet vent "+vent.name+" remaining="+vent.StageRemaining+" HP="+hp);
        foreach(var w in Walk(x,y))yield return w;
        Check(PlayerData.HP==hp&&!Hero().isDead,"Actual quiet-window crossing of "+vent.name+" avoided all damage.");
    }
    // Heal in clear space rather than immediately before a live attack.
    static IEnumerable<double> StrictPressureTopUp()
    {
        var h=Hero();if(h.isDead||!h.isGrounded||PlayerData.HP>=PlayerData.MaxHP||PlayerData.Energy<5)yield break;
        var at=h.transform.position;
        bool close=UnityEngine.Object.FindObjectsByType<EnemyBase>().Any(e=>e.hp>0&&Vector2.Distance(at,e.transform.position)<5.5f);
        if(close){Debug.Log(Result+": Actual pressure healing postponed while a live foe is near "+at);yield break;}
        Debug.Log(Result+": Actual pressure healing in clear space at "+at+" HP="+PlayerData.HP);
        foreach(var w in TryHeal(true))yield return w;
    }
    // Keep the real movement controller; use the authored safe floor window
    // rather than treating a harmless release overshoot as a gameplay failure.
    static IEnumerable<double> StrictPressureWestFloor()
    {
        float target=-66.5f;double end=EditorApplication.timeSinceStartup+9;
        while(Mathf.Abs(Hero().transform.position.x-target)>.35f)
        {
            var h=Hero();if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual pressure west floor approach failed at "+h.transform.position);
            Keys(h.transform.position.x<target?Key.D:Key.A);InputSystem.Update();yield return .025;
        }
        Keys();InputSystem.Update();yield return .17;
        var p=Hero().transform.position;
        Check(Hero().isGrounded&&!Hero().isDead&&p.x>=-67.6f&&p.x<=-64.45f&&Mathf.Abs(p.y-2.74f)<.7f,
            "Actual grounded safe western pressure lift approach at "+p);
    }
    // Real input, height-aware instead of a fixed early dash. Waiting until
    // the player has actually cleared the higher platform lip avoids freezing
    // the jump too low when the editor's physics update timing varies.
    static IEnumerable<double> StrictPressureHeightJump(float x,float y,float minX,float maxX,Action<bool> done)
    {
        var h=Hero();Check(h.isGrounded&&!h.isDead&&h.CanDash,"Actual grounded pressure jump starts with earned Dash.");
        var start=h.transform.position;Key dir=start.x<x?Key.D:Key.A;
        Keys(Key.Space);InputSystem.Update();double end=EditorApplication.timeSinceStartup+.92;
        float peak=start.y;
        while(!h.isDead&&h.transform.position.y<y+.20f&&EditorApplication.timeSinceStartup<end)
        {
            peak=Mathf.Max(peak,h.transform.position.y);
            if(peak>start.y+.5f&&h.GetComponent<Rigidbody2D>().linearVelocity.y< -.3f)break;
            yield return .025;
        }
        Keys(dir,Key.Space);InputSystem.Update();yield return .065;
        Keys(dir,Key.LeftShift);InputSystem.Update();end=EditorApplication.timeSinceStartup+1.4;
        while((dir==Key.D?h.transform.position.x<x:h.transform.position.x>x)&&!h.isDead&&EditorApplication.timeSinceStartup<end)yield return .025;
        Keys();InputSystem.Update();end=EditorApplication.timeSinceStartup+4;
        while(!h.isGrounded&&!h.isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
        var p=h.transform.position;bool pass=h.isGrounded&&!h.isDead&&p.x>=minX&&p.x<=maxX&&Mathf.Abs(p.y-y)<.85f;
        Debug.Log(Result+": Actual height-aware pressure jump "+start+" -> "+p+" pre-dash peak="+peak+" target="+x+","+y+", landed="+pass+" HP="+PlayerData.HP);
        done(pass);
    }
    static IEnumerable<double> StrictReturnFromFirstPressureCatch()
    {
        foreach(var w in StrictPressureTopUp())yield return w;
        foreach(var w in Walk(-43.25f,11.74f))yield return w;
        bool returned=false;
        foreach(var w in StrictPressureHeightJump(-45.6f,14.74f,-46.7f,-44.2f,v=>returned=v))yield return w;
        Check(returned&&!Hero().isDead,"Actual westward recovery reaches the original lower vent ledge.");
        foreach(var w in Walk(-44.65f,14.74f))yield return w;
    }
    static IEnumerable<double> StrictPressureFirstGallery()
    {
        bool landed=false;
        for(int attempt=1;attempt<=3&&!landed;attempt++)
        {
            foreach(var w in StrictPressureHeightJump(-40.7f,16.74f,-42.25f,-36.0f,v=>landed=v))yield return w;
            if(landed)break;
            var p=Hero().transform.position;
            Check(!Hero().isDead&&Hero().isGrounded&&p.x>=-44.25f&&p.x<=-38.75f&&Mathf.Abs(p.y-11.74f)<.85f,
                "Actual first gallery miss caught by original lower shelf "+p+" HP="+PlayerData.HP);
            if(attempt<3)foreach(var w in StrictReturnFromFirstPressureCatch())yield return w;
        }
        Check(landed&&!Hero().isDead,"Actual height-aware jump-Dash reaches first upper pressure gallery.");
    }
    // The West riser crow is a live ground pursuer that can hop onto the
    // narrow lift. Standing still through its attacks is not a valid traversal
    // strategy: use the same ordinary directional sword inputs as a player.
    static IEnumerable<double> StrictPressureRideWithCrow(MovingPlatform2D lift,Action<bool> ready)
    {
        var start=lift.CurrentPosition;float farthest=0;double end=EditorApplication.timeSinceStartup+42,loseSince=0,nextAttack=0,nextWitness=0;
        int crowDefeats=BestiaryProgress.Defeated(BestiaryCatalog.CrowId);
        Keys();
        while(true)
        {
            var h=Hero();var p=h.transform.position;
            if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual live pressure lift combat failed at "+p+" HP="+PlayerData.HP);
            farthest=Mathf.Max(farthest,Vector2.Distance(start,lift.CurrentPosition));
            bool on=OnDeck(lift);
            if(!on)
            {
                if(h.isGrounded&&Mathf.Abs(p.y-3.42f)<.85f&&p.x>=-63f&&p.x<=-49.5f)
                {
                    Debug.Log(Result+": Actual crow interruption returned to lower raised deck "+p);ready(false);yield break;
                }
                if(loseSince==0)loseSince=EditorApplication.timeSinceStartup;
                if(EditorApplication.timeSinceStartup-loseSince>2.8)throw new InvalidOperationException("Actual lift passenger fell outside authored recovery deck "+p);
            }
            else loseSince=0;
            var crow=UnityEngine.Object.FindObjectsByType<GroundCrow>().FirstOrDefault(e=>e.name=="West riser crow"&&e.hp>0);
            Vector2 d=crow!=null?(Vector2)crow.transform.position-(Vector2)p:Vector2.one*100;
            bool nearby=crow!=null&&Mathf.Abs(d.x)<4.0f&&d.y>-1.6f&&d.y<3.8f;
            if(EditorApplication.timeSinceStartup>=nextWitness&&nearby)
            {Debug.Log(Result+": Live riser crow on lift: player="+p+" crow="+crow.transform.position+" foe HP="+crow.hp+" player HP="+PlayerData.HP);nextWitness=EditorApplication.timeSinceStartup+1.1;}
            if(on&&h.isGrounded&&nearby&&EditorApplication.timeSinceStartup>=nextAttack)
            {
                bool up=d.y>.90f&&Mathf.Abs(d.x)<2.2f&&d.y<3.5f;
                bool side=Mathf.Abs(d.y)<1.65f&&Mathf.Abs(d.x)<3.2f;
                if(up||side)
                {
                    int old=crow.hp;
                    foreach(var w in SwordPad(up?Vector2.up:Vector2.zero,up?(Key?)null:d.x>=0?Key.D:Key.A))yield return w;
                    Debug.Log(Result+": Actual sword counterplay on pressure lift: crow "+old+" -> "+(crow==null?0:crow.hp)+" HP="+PlayerData.HP);
                    nextAttack=EditorApplication.timeSinceStartup+.12;continue;
                }
            }
            if(on&&h.isGrounded&&lift.CurrentPosition.y>=11.55f&&farthest>=1.5f&&!nearby)
            {
                var vp=Camera.main.WorldToViewportPoint(p);
                Check(vp.x>.04f&&vp.x<.96f&&vp.y>.04f&&vp.y<.96f,"Actual visible lift carries player "+farthest+" units; real crow defeats="+(BestiaryProgress.Defeated(BestiaryCatalog.CrowId)-crowDefeats)+", player="+p);
                ready(true);yield break;
            }
            Keys();yield return .035;
        }
    }
    static IEnumerable<double> StrictPressureLiftExit(MovingPlatform2D lift)
    {
        bool landed=false;
        for(int attempt=1;attempt<=3&&!landed;attempt++)
        {
            if(!OnDeck(lift))
            {
                foreach(var w in StrictPressureTopUp())yield return w;
                // The previous live missed arc fell onto this original lower ledge.
                // The raised decks are two distinct platforms with a real gap.
                // After a right-side fall, reboard from the right deck instead of walking across the gap.
                float bank=Hero().transform.position.x> -55.5f?-52.7f:-57.6f;
                if(Mathf.Abs(Hero().transform.position.x-bank)>.5f)
                    foreach(var w in Walk(bank,3.42f))yield return w;
                MovingPlatform2D boarded=null;
                foreach(var w in Board(()=>lift.CurrentPosition.y<2.4f?new[]{lift}:Array.Empty<MovingPlatform2D>(),m=>boarded=m))yield return w;
                Check(boarded==lift&&OnDeck(lift),"Actual ordinary jump boards valve-powered pressure lift, attempt "+attempt);
            }
            bool ready=false;foreach(var w in StrictPressureRideWithCrow(lift,v=>ready=v))yield return w;
            if(!ready)continue;
            // Dash through the live enemy line; land west of the first steam vent.
            foreach(var w in StrictPressureHeightJump(-50.4f,14.74f,-50.95f,-48.2f,v=>landed=v))yield return w;
            if(landed)break;
            var p=Hero().transform.position;
            bool lower=Hero().isGrounded&&Mathf.Abs(p.y-3.42f)<.8f&&p.x>=-63.0f&&p.x<=-49.5f;
            Check(!Hero().isDead&&(lower||OnDeck(lift)),"Actual lift miss must recover on authored lower ledge/deck, not debug relocation; "+p+" HP="+PlayerData.HP);
            Debug.Log(Result+": Actual lift exit interrupted; ordinary retry from safe ledge "+p+" HP="+PlayerData.HP);
        }
        Check(landed&&Hero().isGrounded&&!Hero().isDead,"Actual earned Dash counterplay reached pressure gallery west of lower vent.");
    }
    // Clear the live thrower when the ordinary sword can actually reach it.
    static IEnumerable<double> StrictPressureSkirmisher()
    {
        for(int i=0;i<3;i++)
        {
            var foe=UnityEngine.Object.FindObjectsByType<Thrower>().FirstOrDefault(e=>e.name=="Steam gallery skirmisher"&&e.hp>0);
            if(foe==null)yield break;
            var h=Hero();if(h.isDead||!h.isGrounded)yield break;
            var d=foe.transform.position-h.transform.position;
            if(Mathf.Abs(d.y)>1.6f||Mathf.Abs(d.x)>4.2f)yield break;
            if(Mathf.Abs(d.x)<1.25f)
            {
                float retreat=Mathf.Clamp(foe.transform.position.x+(d.x>=0?-2.25f:2.25f),-41.35f,-36.65f);
                if(Mathf.Abs(retreat-h.transform.position.x)>.6f)foreach(var w in Walk(retreat,16.74f))yield return w;
            }
            d=foe.transform.position-Hero().transform.position;
            if(Mathf.Abs(d.x)>=1.05f&&Mathf.Abs(d.x)<=3.3f&&Mathf.Abs(d.y)<1.6f)
            {
                int before=foe.hp;foreach(var w in SwordPad(Vector2.zero,d.x>0?Key.D:Key.A))yield return w;
                Debug.Log(Result+": Actual steam skirmisher counterplay "+before+" -> "+(foe==null?0:foe.hp));
            }
            else yield break;
        }
        foreach(var w in StrictPressureTopUp())yield return w;
    }
    static IEnumerable<double> StrictPressureSecondGallery()
    {
        bool landed=false;
        for(int attempt=1;attempt<=3&&!landed;attempt++)
        {
            foreach(var w in StrictPressureSkirmisher())yield return w;
            foreach(var w in RailheadWalkCombat(-37.2f,16.74f,"Steam gallery skirmisher","Upper pressure guard"))yield return w;
            foreach(var w in StrictPressureTopUp())yield return w;
            foreach(var w in StrictPressureHeightJump(-33.3f,18.74f,-34.25f,-28.0f,v=>landed=v))yield return w;
            if(landed)break;
            var p=Hero().transform.position;
            Check(!Hero().isDead&&Hero().isGrounded&&p.x>=-35.4f&&p.x<=-29.8f&&Mathf.Abs(p.y-9.74f)<.85f,
                "Actual second gallery miss landed on authored lower right catch shelf "+p+" HP="+PlayerData.HP);
            if(attempt==3)break;
            foreach(var w in StrictPressureTopUp())yield return w;
            foreach(var w in Walk(-34.45f,9.74f))yield return w;
            bool toCatch=false;
            foreach(var w in StrictPressureHeightJump(-40.6f,11.74f,-43.8f,-39.35f,v=>toCatch=v))yield return w;
            Check(toCatch&&!Hero().isDead,"Actual westward jump-Dash returns to first catch shelf.");
            foreach(var w in StrictReturnFromFirstPressureCatch())yield return w;
            foreach(var w in StrictPressureFirstGallery())yield return w;
        }
        Check(landed&&!Hero().isDead&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-18.74f)<.85f,
            "Actual earned second gallery reached through sword counterplay and safe normal retry.");
    }
    static IEnumerable<double> EarnedPressureGallery()
    {
        var hero=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(hero.isGrounded&&!hero.isDead&&hero.CanDash&&!hero.CanDoubleJump&&PlayerData.HP==PlayerData.MaxHP&&PlayerData.HasInventoryItem(SyrupworksSluiceControl.SluiceItemName)&&PlayerData.HasCollectedCoinPickup("syrupworks-pressure-cache")&&StoryJournal.IsRecorded("sluice-record")&&gm.TryGetCurrentRespawnPosition(out var saved)&&Mathf.Abs(saved.x+74f)<2.4f,"Actual title reload restores earned sluice, cache and west Pressure Lock rest.");
        var lift=UnityEngine.Object.FindObjectsByType<MovingPlatform2D>().Single(m=>m.name=="Sluice-powered pressure lift");var vents=UnityEngine.Object.FindObjectsByType<TimedSteamVent>();var first=vents.Single(v=>v.name=="Lower pressure vent");var second=vents.Single(v=>v.name=="Upper pressure vent");
        Check(lift.gameObject.activeInHierarchy&&UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(r=>r.sceneToLoad=="SyrupworksPumpHall").GetComponent<RoomDoorVisual>()?.RenderedLocked==false,"Actual restored valve powers lift and opens Pump Hall gate.");
        bool strict=!string.IsNullOrEmpty(Get("StrictDigest"));
        if(strict) { foreach(var w in StrictPressureWestFloor())yield return w; }
        else { foreach(var w in Walk(-65.7f,2.74f))yield return w; }
        foreach(var w in Arc(-61.8f,3.42f,false))yield return w;
        foreach(var w in Walk(-57.6f,3.42f))yield return w;
        if(strict){foreach(var w in StrictPressureLiftExit(lift))yield return w;}
        else
        {
            MovingPlatform2D boarded=null;foreach(var w in Board(()=>lift.CurrentPosition.y<2.4f?new[]{lift}:Array.Empty<MovingPlatform2D>(),m=>boarded=m))yield return w;
            Check(boarded==lift&&OnDeck(lift),"Actual ordinary jump boards valve-powered pressure lift.");
            foreach(var w in Ride(lift,p=>p.y>11.9f))yield return w;
            foreach(var w in Arc(-50.8f,14.74f,false))yield return w;
        }
        string[] foes={"Overflow ledge guard","West riser crow","Steam gallery skirmisher","Upper pressure guard","Far pressure scout"};int before=OrdinaryCount();int hpBefore=PlayerData.HP;
        if(!string.IsNullOrEmpty(Get("StrictDigest"))){foreach(var w in RailheadWalkCombat(-50.8f,14.74f,foes))yield return w;foreach(var w in StrictPressureTopUp())yield return w;}
        foreach(var w in EarnedVentCross(first,-44.6f,14.74f))yield return w;
        // Previous two real attempts were interrupted by the skirmisher's visible shot.
        // Use the already-earned Dash to clear its locked firing line, then a true
        // lower-shelf catch and ledge pull-up if knockback still interrupts the jump.
        bool upperGallery=false;
        if(strict){foreach(var w in StrictPressureFirstGallery())yield return w;upperGallery=true;}
        else foreach(var w in PilotJumpDash(-40.7f,16.74f,-42.25f,-36.0f,v=>upperGallery=v))yield return w;
        if(!upperGallery)
        {
            var p=Hero().transform.position;Check(!Hero().isDead&&Hero().isGrounded&&p.x>=-44.25f&&p.x<=-38.75f&&Mathf.Abs(p.y-11.74f)<.85f,"Actual gallery miss must land on authored lower catch shelf; hero="+p);
            foreach(var w in TryHeal(true))yield return w;
            foreach(var w in Walk(-43.25f,11.74f))yield return w;
            Keys(Key.D,Key.Space);InputSystem.Update();yield return .42;
            Keys(Key.D,Key.W);InputSystem.Update();double climbEnd=EditorApplication.timeSinceStartup+3;
            while(!Hero().isDead&&EditorApplication.timeSinceStartup<climbEnd)
            {var pos=Hero().transform.position;if(Hero().isGrounded&&pos.y>16f&&pos.x>=-42.2f&&pos.x<=-36f){upperGallery=true;break;}if(pos.x> -40.8f){Keys(Key.W);InputSystem.Update();}yield return .035;}
            Keys();yield return .18;
        }
        Check(upperGallery&&!Hero().isDead&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-16.74f)<.85f,"Actual upper gallery reached with ordinary movement/counterplay; hero="+Hero().transform.position+" HP="+PlayerData.HP);
        foreach(var w in RailheadWalkCombat(-37.2f,16.74f,foes))yield return w;
        if(!string.IsNullOrEmpty(Get("StrictDigest")))foreach(var w in StrictPressureTopUp())yield return w;
        if(strict){foreach(var w in StrictPressureSecondGallery())yield return w;}
        else
        {
            bool secondGallery=false;foreach(var w in PilotJumpDash(-33.3f,18.74f,-34.25f,-28.0f,v=>secondGallery=v))yield return w;
            Check(secondGallery&&Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(Hero().transform.position.y-18.74f)<.85f,"Actual earned jump-Dash reaches second gallery despite live ranged pressure.");
        }
        foreach(var w in RailheadWalkCombat(-33.3f,18.74f,foes))yield return w;
        if(!string.IsNullOrEmpty(Get("StrictDigest"))) { foreach(var w in StrictPressureTopUp())yield return w; }
        else { foreach(var w in TryHeal(true))yield return w; }
        foreach(var w in EarnedVentCross(second,-28.5f,18.74f))yield return w;
        foreach(var w in Arc(-25.3f,20.74f,false))yield return w;
        foreach(var w in RailheadWalkCombat(-23.2f,20.74f,foes))yield return w;
        var upper=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(upper);
        Check(upper.checkpointRespawnSceneName=="SyrupworksPressureLock"&&Mathf.Abs(upper.checkpointRespawnPosition.x+74f)<2.4f&&Mathf.Abs(upper.checkpointRespawnPosition.y-2.74f)<.3f&&Hero().isGrounded&&!Hero().isDead&&PlayerData.HP>0,"Actual upper pressure gallery reached without changing sole west checkpoint; actual Bestiary defeats="+(OrdinaryCount()-before)+", initial HP="+hpBefore+", final HP="+PlayerData.HP);
        foreach(var w in Capture("EarnedPressureGalleryUpperRest"))yield return w;
        Keys(Key.E);yield return .25;Keys();foreach(var w in Arrival("SyrupworksPumpHall"))yield return w;Guard();
        foreach(var w in Walk(-74f,2.74f))yield return w;
        var rest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(rest);
        Check(rest.checkpointRespawnSceneName=="SyrupworksPumpHall"&&Mathf.Abs(rest.checkpointRespawnPosition.x+74f)<2.4f&&!Hero().isDead&&Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP,"Actual E enters Pump Hall and west rest records.");
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit at Pump Hall rest.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        double end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Pump Hall save timeout");yield return .05;}yield return .35;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,SyrupworksSluiceControl.SluiceItemName)&&disk.checkpointRespawnSceneName=="SyrupworksPumpHall"&&disk.collectedCoinPickupIds.Contains("syrupworks-pressure-cache")&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Actual Pump Hall save retains earned valve and cache, no Double Jump.");
    }
    static IEnumerable<double> EarnedPumpHall()
    {
        Guard();var hero=Hero();var boss=UnityEngine.Object.FindAnyObjectByType<PressureRegulator>();
        var door=UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(r=>r.sceneToLoad=="SyrupworksServiceTunnel");
        Check(boss!=null&&boss.Stage==PressureRegulator.EncounterStage.Awaiting&&boss.hp==boss.InitialHealth&&initialPumpItems()&&door.RouteLocked,
            "Actual earned Pump Hall reload begins before original full-health regulator and locked onward door.");
        int startCoins=PlayerData.Coins,initial=boss.InitialHealth,hits=0;
        bool singleWarning=false,doubleWarning=false,exposed=false;
        foreach(var w in Walk(-64.1f,2.74f))yield return w;
        double end=EditorApplication.timeSinceStartup+125;
        while(boss!=null&&boss.gameObject.activeInHierarchy&&boss.hp>0)
        {
            Guard();if(hero.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual regulator trial timed out at "+hero.transform.position+" boss="+boss.hp+" stage="+boss.Stage+" HP="+PlayerData.HP+" real hits="+hits);
            var p=hero.transform.position;
            if(!hero.isGrounded){Keys();yield return .045;continue;}
            if(boss.Stage==PressureRegulator.EncounterStage.Awaiting)
            {Keys(Key.D);yield return .04;continue;}
            if(boss.Stage==PressureRegulator.EncounterStage.Warning||boss.Stage==PressureRegulator.EncounterStage.Steam)
            {
                var lanes=boss.WarningCenters;
                if(boss.Stage==PressureRegulator.EncounterStage.Warning)
                {if(lanes.Count==1)singleWarning=true;if(lanes.Count==2&&boss.IsEnraged)doubleWarning=true;}
                bool unsafeLane=lanes.Any(x=>Mathf.Abs(p.x-x)<2.22f);
                if(unsafeLane)
                {
                    float target=Enumerable.Range(0,23).Select(i=>-64.2f+i*.48f).Where(x=>lanes.All(z=>Mathf.Abs(z-x)>2.35f)).OrderBy(x=>Mathf.Abs(x-p.x)+.05f*Mathf.Abs(x+53.4f)).First();
                    // React to the actual visible lane; only normal directional input.
                    Keys(target>p.x?Key.D:Key.A);yield return .04;continue;
                }
                Keys();if(PlayerData.HP<=1&&boss.Stage==PressureRegulator.EncounterStage.Steam&&PlayerData.Energy>=5){foreach(var w in TryHeal())yield return w;}else yield return .04;
                continue;
            }
            if(boss.Stage==PressureRegulator.EncounterStage.Venting)
            {
                exposed=true;float target=-53.35f;
                if(Mathf.Abs(p.x-target)>.32f)
                {Keys(p.x<target?Key.D:Key.A);yield return .035;continue;}
                Keys();
                if(boss.VisualStageRemaining>.34f)
                {
                    int old=boss.hp;
                    foreach(var w in SwordPad(Vector2.zero,Key.D))yield return w;
                    int current=boss==null||!boss.gameObject.activeInHierarchy?0:boss.hp;
                    if(current<old){hits+=old-current;Debug.Log(Result+": Actual regulator sword damage "+old+" -> "+current+" hero="+hero.transform.position+" HP="+PlayerData.HP);}
                    else Debug.Log(Result+": Actual regulator sword did not connect, player="+hero.transform.position+" stage="+boss.Stage);
                }
                else yield return .045;
            }
        }
        Keys();yield return .35;
        Check(singleWarning&&doubleWarning&&exposed&&hits>=initial&&PlayerData.HP>0&&PlayerData.HasCompletedGauntlet(new[]{PressureRegulator.CompletionKey})&&PlayerData.GetInventoryItemCount(PressureRegulator.OverrideItemName)==1&&!door.RouteLocked,
            "Actual sword-only two-phase regulator victory, opened original onward gate, real damage "+hits+"; HP="+PlayerData.HP);
        foreach(var w in TryHeal(true))yield return w;
        foreach(var w in Walk(-29.5f,2.74f))yield return w;
        yield return .45;
        Check(PlayerData.HasCollectedCoinPickup("syrupworks-regulator-reward")&&PlayerData.Coins==startCoins+20,"Actual one-time 20-coin regulator cache collected.");
        foreach(var w in Capture("EarnedRegulatorVictory"))yield return w;
        foreach(var w in Walk(-21.5f,2.74f))yield return w;
        Keys(Key.E);yield return .25;Keys();foreach(var w in Arrival("SyrupworksServiceTunnel"))yield return w;Guard();
        foreach(var w in Walk(-74f,2.74f))yield return w;
        var rest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(rest);
        Check(rest.checkpointRespawnSceneName=="SyrupworksServiceTunnel"&&Mathf.Abs(rest.checkpointRespawnPosition.x+74f)<2.4f&&!Hero().isDead&&Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP,"Actual E reaches Service Tunnel sole rest, full health.");
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit at Service Tunnel rest.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        double saveEnd=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>saveEnd)throw new InvalidOperationException("Actual Service Tunnel save timeout");yield return .05;}yield return .35;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,PressureRegulator.OverrideItemName)&&disk.checkpointRespawnSceneName=="SyrupworksServiceTunnel"&&disk.collectedCoinPickupIds.Contains("syrupworks-regulator-reward")&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Actual Service Tunnel save retains earned pump override and cache, no Double Jump.");
    }
    static bool initialPumpItems()=>PlayerData.GetInventoryItemCount(SyrupworksSluiceControl.SluiceItemName)==1&&PlayerData.HasCollectedCoinPickup("syrupworks-pressure-cache")&&!PlayerData.HasInventoryItem(PressureRegulator.OverrideItemName)&&!PlayerData.HasCompletedGauntlet(new[]{PressureRegulator.CompletionKey});
    static IEnumerable<double> EarnedServiceTunnel()
    {
        Guard();var h=Hero();
        Check(PlayerData.GetInventoryItemCount(PressureRegulator.OverrideItemName)==1&&PlayerData.HasCompletedGauntlet(new[]{PressureRegulator.CompletionKey})&&PlayerData.HasCollectedCoinPickup("syrupworks-regulator-reward")&&h.CanDash&&!h.CanDoubleJump,
            "Actual Service Tunnel reload preserves genuine regulator victory and reward, no Double Jump.");
        foreach(var w in Walk(-78.8f,2.74f))yield return w;
        Keys(Key.T);yield return .25;Keys();yield return .15;
        var station=UnityEngine.Object.FindAnyObjectByType<FreightTransitStation>();
        Check(station!=null&&station.Registered&&Time.timeScale==0,"Actual T registers visited Service Tunnel.");
        Keys(Key.T);yield return .20;Keys();yield return .20;Check(Time.timeScale>0,"Actual freight ledger closes without travel.");
        foreach(var w in Walk(-65.65f,2.74f))yield return w;
        foreach(var w in Arc(-63.15f,4.74f,false))yield return w;
        foreach(var w in Arc(-61.25f,6.64f,false))yield return w;
        foreach(var w in Arc(-59.3f,8.64f,false))yield return w;
        Check(h.isGrounded&&Mathf.Abs(h.transform.position.y-8.64f)<.6f,"Actual three physical Service Tunnel catwalk jumps, no placement.");
        Keys(Key.A,Key.Space);yield return .58;Keys();InputSystem.Update();
        double end=EditorApplication.timeSinceStartup+5;
        while(!h.isGrounded&&!h.isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
        Check(h.isGrounded&&!h.isDead&&StoryJournal.IsRecorded("saint-orras-seal"),"Actual westward catwalk leap records Saint Orra consignment clue and lands "+h.transform.position);
        foreach(var w in Capture("EarnedSaintOrraNotice"))yield return w;
        // The westward clue leap legitimately landed on the original first catwalk in the witness.
        // Walk off its western edge with normal movement, settle on the original floor, then continue.
        if(h.isGrounded&&Mathf.Abs(h.transform.position.y-4.74f)<.55f&&h.transform.position.x>=-64.3f&&h.transform.position.x<=-62.1f)
            foreach(var w in Walk(-65.6f,2.74f,true))yield return w;
        Check(Mathf.Abs(h.transform.position.y-2.74f)<.8f,"Actual leap and optional step-off return to original ground for Proofing Galleries.");
        foreach(var w in Walk(-56.6f,2.74f))yield return w;
        Keys(Key.E);yield return .25;Keys();foreach(var w in Arrival("YeastProofingGalleries"))yield return w;Guard();
        foreach(var w in Walk(-77f,2.74f))yield return w;
        var rest=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(rest);
        Check(rest.checkpointRespawnSceneName=="YeastProofingGalleries"&&Mathf.Abs(rest.checkpointRespawnPosition.x+77f)<3&&!Hero().isDead&&Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP,"Actual Proofing Galleries west rest reached at full HP.");
        Keys(Key.P);yield return .3;Keys();yield return .15;var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit at Proofing Galleries rest.");using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Proofing save timeout");yield return .05;}yield return .35;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,PressureRegulator.OverrideItemName)&&Has(disk,FreightTransitStation.RegistrationItem("SyrupworksServiceTunnel"))&&disk.triggeredDiscoverableVisibilityKeys.Contains("story-journal:saint-orras-seal")&&disk.checkpointRespawnSceneName=="YeastProofingGalleries"&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Actual Proofing save retains genuine notice, regulator and freight register, no Double Jump.");
    }
    static IEnumerable<double> EarnedCaptainDuel()
    {
        void BattleKeys(params Key[] keys){Keys(keys);InputSystem.Update();}
        var hero=Hero();var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        int before=BestiaryProgress.Defeated(BestiaryCatalog.StackId);
        Check(hero!=null&&hero.isGrounded&&hero.CanWallJump&&!hero.CanDoubleJump&&!hero.CanDash&&PlayerData.HP==3&&gm.TryGetCurrentRespawnPosition(out var start)&&Vector2.Distance(start,new Vector2(-57.4f,2.74f))<.1f&&before==0,"True title reload of genuine First Stack rest retains earlier earned movement, contract, arena and no Dash.");
        Check(UnityEngine.Object.FindAnyObjectByType<BossBase>()==null,"Captain starts dormant on earned save.");
        double end=EditorApplication.timeSinceStartup+10;
        BossBase boss;
        while((boss=UnityEngine.Object.FindAnyObjectByType<BossBase>())==null)
        {if(EditorApplication.timeSinceStartup>end||hero.isDead)throw new InvalidOperationException("Actual arena approach timeout at "+hero.transform.position);BattleKeys(Key.D);yield return .05;}
        BattleKeys();yield return .25;int initial=boss.hp,remaining=initial,heroHP=PlayerData.HP,strikes=0,phase=-1;
        Check(initial==10&&boss.GetComponent<FirstStackCaptainRules>()!=null&&heroHP==3&&!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName),"Arena spawned a live boss; observed starting HP="+initial+", hero="+heroHP);
        var checkpoint=UnityEngine.Object.FindAnyObjectByType<GameMaster>();Check(checkpoint.TryGetCurrentRespawnPosition(out var anchor)&&Vector2.Distance(anchor,new Vector2(-57.4f,2.74f))<.07f,"Actual approach activated the new fixed rest before arena.");
        double fightStart=EditorApplication.timeSinceStartup,attackReady=0,jumpUntil=0;Key jumpDirection=Key.D;bool swordHeld=false;double releaseAt=0;
        while(boss!=null&&boss.hp>0)
        {
            double t=EditorApplication.timeSinceStartup;
            hero=Hero();if(hero==null||hero.isDead||SceneManager.GetActiveScene().name!="Castle3"||PlayerData.HP<=0)
                throw new InvalidOperationException("Actual defeat: accepted "+strikes+"/"+initial+" sword damage, boss remaining="+remaining+", elapsed="+(t-fightStart).ToString("F1")+"s. No health restoration or damage fixture.");
            if(t-fightStart>150)throw new InvalidOperationException("Observed timeout: accepted "+strikes+"/"+initial+" sword damage; hero HP="+PlayerData.HP+", boss="+boss.CurrentState+", location="+hero.transform.position);
            if(boss.hp<remaining){strikes+=remaining-boss.hp;remaining=boss.hp;Debug.Log(Result+": accepted sword damage "+strikes+"/"+initial+", health="+PlayerData.HP+", phase="+boss.CurrentPhaseIndex);}
            if(PlayerData.HP!=heroHP){heroHP=PlayerData.HP;Debug.Log(Result+": actual hero HP="+heroHP+", boss remaining="+remaining+", state="+boss.CurrentState);}
            if(phase!=boss.CurrentPhaseIndex){phase=boss.CurrentPhaseIndex;Debug.Log(Result+": observed phase "+phase+"; boss HP="+boss.hp);}
            if(swordHeld&&t>=releaseAt){InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();swordHeld=false;}
            Vector2 h=hero.transform.position,p=boss.transform.position;float dx=p.x-h.x,dist=Mathf.Abs(dx),dy=Mathf.Abs(p.y-h.y);Key toward=dx>0?Key.D:Key.A,away=dx>0?Key.A:Key.D;
            bool charge=boss.CurrentState==BossBase.BossBehaviorState.GroundCharge;
            bool leap=boss.CurrentState==BossBase.BossBehaviorState.JumpAttack;
            if(t<jumpUntil){BattleKeys(jumpDirection,Key.Space);yield return .045;continue;}
            if(charge&&dist<7.2f&&dist>1.3f&&hero.isGrounded){jumpDirection=toward;jumpUntil=t+.75;BattleKeys(toward,Key.Space);yield return .045;continue;}
            if(leap&&dist<4f&&dy>1.2f){BattleKeys(away);yield return .045;continue;}
            bool opening=boss.CurrentState==BossBase.BossBehaviorState.Recovery;bool swing=boss.CurrentState==BossBase.BossBehaviorState.Attack;
            if(swing&&dist<4.65f){BattleKeys(away);yield return .045;continue;}
            if(opening&&dy<2f&&dist<4.1f&&dist>1.5f&&t>=attackReady&&!swordHeld)
            {
                BattleKeys(toward);yield return .04;BattleKeys();var action=InputSystem.actions.FindAction("Attack");action.Disable();action.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();swordHeld=true;releaseAt=t+.17;attackReady=t+.61;
            }
            else if(dist<2.55f)BattleKeys(away);
            else if(dist>3.65f&&dy<4f&&!swing&&!charge)BattleKeys(toward);
            else BattleKeys();
            yield return .055;
        }
        BattleKeys();InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return 1;
        if(Hero()==null||Hero().isDead||PlayerData.HP<=0)throw new InvalidOperationException("Actual defeat after "+strikes+"/"+initial+" accepted sword damage; boss last HP="+remaining+", elapsed="+(EditorApplication.timeSinceStartup-fightStart).ToString("F1")+"s.");
        Check(phase==1&&Hero()!=null&&!Hero().isDead&&PlayerData.HP>0&&PlayerData.HasCompletedGauntlet(new[]{"castle3-first-stack"})&&BestiaryProgress.Defeated(BestiaryCatalog.StackId)==before+1,"Actual victory and unique Bestiary entry; remaining health="+PlayerData.HP+", elapsed="+(EditorApplication.timeSinceStartup-fightStart).ToString("F1")+"s");
        var reward=UnityEngine.Object.FindAnyObjectByType<DashPickup>();Check(reward!=null&&!Hero().CanDash,"Live victory revealed the actual permanent Dash pickup.");
        end=EditorApplication.timeSinceStartup+12;
        while(!Hero().CanDash){if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual Dash reward approach timeout");BattleKeys(Hero().transform.position.x<reward.transform.position.x?Key.D:Key.A);yield return .04;}
        BattleKeys();yield return .4;
        Check(PlayerData.GetInventoryItemCount(PlayerData.DashPickupItemName)==1&&Hero().CanWallJump&&!Hero().CanDoubleJump&&Hero().CanDash,"Real victory and actual walk collect the unique permanent Dash on the genuine campaign save.");
        foreach(var w in Capture("EarnedCaptainDashVictory"))yield return w;
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit available after earned Captain victory.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Captain save/quit timeout");yield return .05;}
        yield return .35;var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&Has(disk,PlayerData.DashPickupItemName)&&disk.completedGauntletKeys.Contains("castle3-first-stack")&&disk.bestiaryEntries.Any(x=>x.speciesId==BestiaryCatalog.StackId&&x.defeated==before+1)&&disk.completedGauntletKeys.Any(k=>k.StartsWith("CastleStart/Gauntlet Room@center(64.48",StringComparison.Ordinal)),"Actual saved new Dash, Captain victory and original eastern arena all coexist with prior earned campaign.");
    }
    static IEnumerable<double> FirstStackArrival()
    {
        var door=UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(x=>x.sceneToLoad=="Castle3");
        Debug.Log(Result+": Actual original First Stack door position "+door.transform.position+" bounds="+door.GetComponent<Collider2D>().bounds+", interact="+door.RequiresInteraction);
        foreach(var w in Arc(-39.1f,8.74f,false))yield return w;
        foreach(var w in Arc(-36.55f,9.74f,false))yield return w;
        foreach(var w in Arc(-34.5f,12.74f,false))yield return w;
        foreach(var w in Arc(-33.5f,13.74f,false))yield return w;
        foreach(var w in Arc(-32.65f,15.74f,false))yield return w;
        Keys(Key.E);yield return .15;Keys();yield return .12;
        int attempt=0;double end=EditorApplication.timeSinceStartup+12;
        while(SceneManager.GetActiveScene().name=="Castle2"&&!door.IsTransitioning)
        {
            var h=Hero();if(h.isDead||EditorApplication.timeSinceStartup>end||attempt++>=7)throw new InvalidOperationException("Actual First Stack stair doorway approach failed at "+h.transform.position+" HP="+PlayerData.HP);
            while(!h.isGrounded&&!door.IsTransitioning){if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual stair landing timeout");yield return .035;}
            if(door.IsTransitioning)break;
            float dx=door.transform.position.x-h.transform.position.x;Keys(Mathf.Abs(dx)>.4f?(dx>0?Key.D:Key.A):Key.Space,Key.Space);yield return .28;
            Keys();yield return .05;
            double land=EditorApplication.timeSinceStartup+2.5;
            while(SceneManager.GetActiveScene().name=="Castle2"&&!door.IsTransitioning&&!h.isGrounded&&EditorApplication.timeSinceStartup<land)
            {
                dx=door.transform.position.x-h.transform.position.x;
                if(door.RequiresInteraction&&door.GetComponent<Collider2D>().bounds.Intersects(h.GetComponent<Collider2D>().bounds)){Keys(Key.E);yield return .07;Keys();yield return .035;}
                else {if(Mathf.Abs(dx)>.4f)Keys(dx>0?Key.D:Key.A);else Keys();yield return .035;}
            }
            Keys();yield return .08;
        }
        Keys();foreach(var w in Arrival("Castle3"))yield return w;Guard();
        var p=Hero().transform.position;Check(Mathf.Abs(p.x+79.24f)<1.3f&&Hero().isGrounded&&!Hero().CanDash&&PlayerData.HasVisitedScene("Castle3"),"Actual original upper door enters First Stack Keep at its west entry "+p+".");
        yield return .5;foreach(var w in Capture("EarnedFirstStackArrival"))yield return w;
        foreach(var w in Walk(-77.5f,2.74f))yield return w;
        foreach(var w in Arc(-74.7f,5.74f,false))yield return w;
        foreach(var w in Walk(-69.8f,5.74f))yield return w;
        foreach(var w in Arc(-63.6f,2.74f,false))yield return w;
        foreach(var w in Arc(-59.7f,2.74f,false))yield return w;
        foreach(var w in Walk(-57.4f,2.74f))yield return w;
        yield return .45;var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();var room=UnityEngine.Object.FindObjectsByType<EnemyGauntletRoom>().Single(g=>g.name=="Gauntlet Room");
        Check(gm.TryGetCurrentRespawnPosition(out var anchor)&&Vector2.Distance(anchor,new Vector2(-57.4f,2.74f))<.1f&&PlayerData.HP==PlayerData.MaxHP&&!Hero().CanDash&&!ViewGauntlet<bool>(room,"isRunning"),"Actual approach reaches fixed pre-duel First Stack rest at full health, before Captain activation.");
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName=="Castle3"&&Vector2.Distance(disk.checkpointRespawnPosition,new Vector2(-57.4f,2.74f))<.1f&&!Has(disk,PlayerData.DashPickupItemName)&&disk.visitedSceneNames.Contains("Castle3"),"Actual pre-duel rest autosaves the genuinely earned main-route progress.");
        foreach(var w in Capture("EarnedFirstStackRest"))yield return w;
    }
    public static IEnumerable<double> StrictReverseLava(Keyboard actualKeyboard,Gamepad actualPad,string root,string shots)
    {
        Check(!Active&&root==SessionState.GetString(RootKey,"")&&root==PlayerSaveSystem.SaveDirectoryPath&&
            Path.GetFileName(root).StartsWith("BreakfastWar-Draft3EarnedAcreQA-",StringComparison.Ordinal)&&PlayerSaveSystem.ActiveSlotNumber==1&&
            SceneManager.GetActiveScene().name=="Castle2"&&Hero().CanWallJump&&Hero().CanDash&&!Hero().CanDoubleJump&&
            Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre),
            "Actual strict after-Captain return uses original live lava with both legit abilities, no new grants.");
        var previous=Get("Shots");kb=actualKeyboard;pad=actualPad;Set("Shots",shots);
        try{
            int hp=PlayerData.HP;
            foreach(var w in Walk(-42.05f,10.74f))yield return w;
            foreach(var w in Arc(-45.15f,10.74f,false))yield return w;
            Check(PlayerData.HP==hp&&Hero().isGrounded,"Actual reverse short hop lands on original slate.");
            foreach(var w in Walk(-45.85f,10.74f))yield return w;
            foreach(var w in Arc(-49.1f,10.74f,false))yield return w;
            Check(PlayerData.HP==hp&&Hero().isGrounded,"Actual reverse lava crossing succeeds without damage.");
            foreach(var w in Capture("ActualReverseLava"))yield return w;
        }finally{kb=null;pad=null;Set("Shots",previous);}
    }

    static IEnumerable<double> CrossLava()
    {
        var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        var hazard=UnityEngine.Object.FindObjectsByType<WaterHazard>().Single(x=>x.name.Trim()=="LavaHazard");
        Check(gm.TryGetCurrentRespawnPosition(out var at)&&Vector2.Distance(at,Get("Mode")=="junction"?new Vector2(-75f,2.74f):new Vector2(-49.1f,10.74f))<.1f&&Hero().isGrounded&&!Hero().isDead&&PlayerData.HP>=1,"Actual safe recovery anchor retained while crossing junction at "+Hero().transform.position+", HP="+PlayerData.HP+"; original lava bounds "+hazard.GetComponent<Collider2D>().bounds);
        int hp=PlayerData.HP;foreach(var w in Capture("LavaWestLip"))yield return w;
        foreach(var w in Walk(-48.95f,10.74f))yield return w;
        foreach(var w in Arc(-45.65f,10.74f,false))yield return w;
        Check(PlayerData.HP==hp&&Hero().isGrounded,"Actual first short hop lands on solid slate above original live lava.");
        foreach(var w in Capture("LavaSteppingStone"))yield return w;
        foreach(var w in Walk(-45.15f,10.74f))yield return w;
        foreach(var w in Arc(-41.9f,10.74f,false))yield return w;
        Check(PlayerData.HP==hp&&Hero().isGrounded,"Actual two low-ceiling short jumps clear original live lava without damage.");
        foreach(var w in Capture("LavaEastLip"))yield return w;
    }
    static IEnumerable<double> TryHeal(bool topUp=false)
    {
        if((PlayerData.HP<=1||topUp&&PlayerData.HP<PlayerData.MaxHP)&&PlayerData.Energy>=5&&Hero().isGrounded)
        {
            Keys();int old=PlayerData.HP;
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));InputSystem.Update();yield return .12;
            InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .6;
            Debug.Log(Result+": Actual Crossroads healing, HP "+old+" -> "+PlayerData.HP);
        }
    }
    static IEnumerable<double> JunctionRoute()
    {
        var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(gm.TryGetCurrentRespawnPosition(out var at)&&Vector2.Distance(at,new Vector2(-75f,2.74f))<.1f&&Hero().isGrounded&&PlayerData.HP==3,"Actual title reload restores earned western Crossroads recovery at full HP.");
        var flyer=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<RocketPack>(true)).Single();
        Check(Vector2.Distance(flyer.transform.position,Hero().transform.position)>5f,"Prewarmed Crossroads flyer remains separated from the safe reload anchor.");
        foreach(var w in Walk(-69.3f,2.74f))yield return w;
        if(!flyer.gameObject.activeInHierarchy)foreach(var w in Arc(-67.6f,2.74f,false))yield return w;
        int before=BestiaryProgress.Defeated(BestiaryCatalog.JetpackId);
        Check(flyer.gameObject.activeInHierarchy,"Actual Crossroads approach wakes original flyer.");
        double end=EditorApplication.timeSinceStartup+43;int hp=flyer.hp;double jump=0;
        while(flyer!=null&&flyer.hp>0&&EditorApplication.timeSinceStartup<end)
        {
            var h=Hero();if(h.isDead)throw new InvalidOperationException("Actual Crossroads aerial combat fatal.");
            Vector2 p=h.transform.position,d=(Vector2)flyer.transform.position-p;float dist=d.magnitude;
            if(PlayerData.HP<=1&&PlayerData.Energy>=5&&dist>3.5f&&h.isGrounded){foreach(var w in TryHeal())yield return w;}
            else if(Mathf.Abs(d.x)<1.35f&&d.y>1.05f&&d.y<2.8f){foreach(var w in SwordPad(Vector2.up))yield return w;}
            else if(Mathf.Abs(d.x)>=1.15f&&Mathf.Abs(d.x)<2.9f&&Mathf.Abs(d.y)<1.15f){foreach(var w in SwordPad(Vector2.zero,d.x>0?Key.D:Key.A))yield return w;}
            else if(!h.isGrounded&&Mathf.Abs(d.x)<1.2f&&d.y<-2f&&d.y>-3.7f){Keys(Key.Q);InputSystem.Update();yield return .1;Keys();yield return .2;}
            else if(h.isGrounded&&d.y>3f&&d.y<7f&&Mathf.Abs(d.x)<3f&&EditorApplication.timeSinceStartup>jump)
            {Keys(Key.Space);yield return .18;Keys();yield return .05;jump=EditorApplication.timeSinceStartup+.7;}
            else if(Mathf.Abs(p.x-Mathf.Clamp(flyer.transform.position.x,-71f,-65.5f))>.5f){Keys(p.x<Mathf.Clamp(flyer.transform.position.x,-71f,-65.5f)?Key.D:Key.A);yield return .035;}
            else{Keys();yield return .035;}
            if(flyer==null||flyer.hp<hp){Debug.Log(Result+": Actual Crossroads aerial sword damage "+hp+" -> "+(flyer==null?0:flyer.hp)+"; player HP="+PlayerData.HP);hp=flyer==null?0:flyer.hp;}
        }
        Keys();yield return .4;
        Check(!Hero().isDead&&Hero().isGrounded&&BestiaryProgress.Defeated(BestiaryCatalog.JetpackId)==before+1,"Actual original Crossroads aerial encounter defeated before water gap, HP="+PlayerData.HP);
        foreach(var w in TryHeal())yield return w;
        foreach(var w in Walk(-64.1f,2.74f))yield return w;
        foreach(var w in Arc(-59.8f,2.74f,false))yield return w;
        var thrower=UnityEngine.Object.FindObjectsByType<EnemyBase>().Where(e=>e.name=="Pancake Thrower").Single();
        int prior=BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId);end=EditorApplication.timeSinceStartup+20;
        while(thrower!=null&&thrower.hp>0)
        {
            var h=Hero();if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Crossroads western thrower fight failed at "+h.transform.position+" HP="+PlayerData.HP);
            Vector2 d=(Vector2)thrower.transform.position-(Vector2)h.transform.position;
            if(Mathf.Abs(d.x)>=1.1f&&Mathf.Abs(d.x)<=2.9f&&Mathf.Abs(d.y)<1.1f){foreach(var w in SwordPad(Vector2.zero,d.x>0?Key.D:Key.A))yield return w;}
            else if(Mathf.Abs(d.x)<1.1f&&h.transform.position.x>-60f){Keys(Key.A);yield return .035;}
            else if(Mathf.Abs(d.x)>2.9f&&h.transform.position.x<-57f){Keys(Key.D);yield return .035;}
            else{Keys();yield return .035;}
        }
        Keys();yield return .25;
        Check(!Hero().isDead&&Hero().isGrounded&&BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId)==prior+1,"Actual western thrower defeated at original narrow approach, HP="+PlayerData.HP);
        foreach(var w in TryHeal())yield return w;
        foreach(var w in Walk(-56f,2.74f))yield return w;
        foreach(var w in Arc(-52.45f,5.74f,false))yield return w;
        foreach(var w in Arc(-50.5f,8.74f,false))yield return w;
        foreach(var w in Arc(-49.1f,10.74f,false))yield return w;
        
        
        yield return .4;Check(gm.TryGetCurrentRespawnPosition(out var mid)&&Vector2.Distance(mid,new Vector2(-75f,2.74f))<.1f&&Vector2.Distance(Hero().transform.position,new Vector2(-49.1f,10.74f))<1.2f,"Actual reaches former middle recovery shelf without replacing sole western checkpoint at "+Hero().transform.position);
        foreach(var w in Capture("EarnedCrossroadsJunction"))yield return w;
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.checkpointRespawnSceneName=="Castle2"&&Vector2.Distance(disk.checkpointRespawnPosition,new Vector2(-75f,2.74f))<.1f&&BestiaryProgress.Defeated(BestiaryCatalog.JetpackId)==before+1,"Former middle recovery cannot overwrite actual sole western save; earned combat retained in live run.");
    }
    static IEnumerable<double> CrossroadsArrival()
    {
        var room=UnityEngine.Object.FindObjectsByType<EnemyGauntletRoom>().Single(x=>Mathf.Abs(x.transform.position.x-62.33535f)<.2f);
        var patrol=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EnemyBase>(true)).Single(e=>e.name=="PancakeWarrior (1)");
        int before=BestiaryProgress.Defeated(BestiaryCatalog.WarriorId),hits=0;
        Check(ViewGauntlet<bool>(room,"isComplete")&&!ViewGauntlet<bool>(room,"isRunning")&&patrol.hp==3&&!patrol.gameObject.activeInHierarchy,"Actual reload keeps completed four-wave arena open; original post-arena warrior waits beyond.");
        double end=EditorApplication.timeSinceStartup+18;
        while(!patrol.gameObject.activeInHierarchy)
        {
            if(EditorApplication.timeSinceStartup>end||Hero().isDead||SceneManager.GetActiveScene().name!="CastleStart"||ViewGauntlet<bool>(room,"isRunning"))throw new InvalidOperationException("Actual traversal of cleared eastern arena failed at "+Hero().transform.position);
            Keys(Key.D);yield return .035;
        }
        Keys();yield return .07;end=EditorApplication.timeSinceStartup+30;
        while(patrol!=null&&patrol.hp>0)
        {
            var h=Hero();if(h==null||h.isDead||EditorApplication.timeSinceStartup>end||SceneManager.GetActiveScene().name!="CastleStart")throw new InvalidOperationException("Actual post-arena combat failed; hero="+(h==null?"none":h.transform.position.ToString())+" HP="+PlayerData.HP+" accepted hits="+hits);
            Vector2 d=(Vector2)patrol.transform.position-(Vector2)h.transform.position;
            if(Mathf.Abs(d.x)>=1.15f&&Mathf.Abs(d.x)<=2.9f&&Mathf.Abs(d.y)<1.1f)
            {
                int old=patrol.hp;foreach(var w in SwordPad(Vector2.zero,d.x>0?Key.D:Key.A))yield return w;
                if(patrol==null||patrol.hp<old){hits++;Debug.Log(Result+": Actual post-arena sword hit "+old+" -> "+(patrol==null?0:patrol.hp));}
            }
            else if(Mathf.Abs(d.x)<1.15f&&h.transform.position.x>72.4f){Keys(Key.A);yield return .035;}
            else if(Mathf.Abs(d.x)>2.85f&&h.transform.position.x<76f){Keys(d.x>0?Key.D:Key.A);yield return .035;}
            else{Keys();yield return .035;}
        }
        Keys();yield return .2;
        Check(hits==3&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==before+1&&!Hero().isDead,"Actual post-arena encounter accepts three real sword hits, one Bestiary defeat, HP="+PlayerData.HP);
        var door=UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(d=>d.sceneToLoad=="Castle2");
        end=EditorApplication.timeSinceStartup+12;
        while(SceneManager.GetActiveScene().name=="CastleStart"&&!door.IsTransitioning)
        {
            if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Original Crossroads door approach failed at "+Hero().transform.position);
            Keys(Key.D);yield return .035;
            if(door.RequiresInteraction&&Vector2.Distance(door.transform.position,Hero().transform.position)<1.8f){Keys(Key.E);yield return .12;}
        }
        Keys();foreach(var w in Arrival("Castle2"))yield return w;Guard();
        var p=Hero().transform.position;
        Check(Hero().isGrounded&&!Hero().isDead&&PlayerData.HP>0&&Mathf.Abs(p.x+85.2f)<1.5f&&PlayerData.HasVisitedScene("Castle2")&&Hero().CanWallJump&&!Hero().CanDoubleJump&&!Hero().CanDash,"Actual original doorway arrives at Castle Crossroads west entry "+p+" with earned movement and no Dash.");
        yield return .8;foreach(var w in Capture("EarnedCrossroadsArrival"))yield return w;
        if(Get("Mode")=="west")
        {
            foreach(var w in Walk(-75f,2.74f))yield return w;
            var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();yield return .4;
            var checkpoint=UnityEngine.Object.FindObjectsByType<Checkpoint>().Single(c=>Mathf.Abs(c.transform.position.x+75)<1f);
            var visual=checkpoint.GetComponent<CheckpointBeaconVisual>();
            Check(gm.TryGetCurrentRespawnPosition(out var cp)&&Vector2.Distance(cp,new Vector2(-75f,2.74f))<.1f&&visual!=null&&visual.Ready&&visual.IsCurrentCheckpoint,"Actual western Crossroads recovery sets a new local fixed checkpoint visibly ACTIVE.");
            var localFlyer=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<RocketPack>(true)).Single();
            int restHP=PlayerData.HP;yield return 1.2;
            Check(Hero().isGrounded&&!Hero().isDead&&PlayerData.HP==restHP&&Vector2.Distance(localFlyer.transform.position,Hero().transform.position)>5f,"Prewarmed original flyer stays safely separated from western recovery during an actual 1.2-second wait.");
            foreach(var w in Capture("EarnedCrossroadsWestRecovery"))yield return w;
        }
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual Save & Quit available after first Crossroads arrival.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        end=EditorApplication.timeSinceStartup+20;while(SceneManager.GetActiveScene().name!="MainMenu"){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Crossroads save/quit timeout");yield return .05;}
        yield return .35;var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(disk!=null&&disk.visitedSceneNames.Contains("Castle2")&&disk.completedGauntletKeys.Any(k=>k.StartsWith("CastleStart/Gauntlet Room@center(64.48",StringComparison.Ordinal))&&disk.bestiaryEntries.Any(x=>x.speciesId==BestiaryCatalog.WarriorId&&x.defeated==before+1)&&(Get("Mode")!="west"||disk.checkpointRespawnSceneName=="Castle2"&&Vector2.Distance(disk.checkpointRespawnPosition,new Vector2(-75f,2.74f))<.1f),"Actual disk save preserves earned opening arena, original patrol and Crossroads visit.");
    }
    static IEnumerable<double> Capture(string name)
    {
        var path=Path.Combine(Get("Shots"),name+".png");ScreenCapture.CaptureScreenshot(path);double until=EditorApplication.timeSinceStartup+4;
        while(!File.Exists(path)&&EditorApplication.timeSinceStartup<until)yield return .05;
        if(File.Exists(path))Debug.Log(Result+": Actual capture "+path);else Debug.LogWarning(Result+": capture unavailable "+path);
    }
    // Continue the same menu-created slot and live character, with all
    // encounters enabled. Reuse the actual route witnesses instead of
    // teleporting or saving at the retired intermediate checkpoints.
    public static IEnumerable<double> FreshPrunedCrossing(Keyboard actualKeyboard,Gamepad actualPad,string root,string shots,bool strictDraft3=false)
    {
        Check(!Active&&root==PlayerSaveSystem.SaveDirectoryPath&&root==SessionState.GetString(RootKey,"")&&(Path.GetFileName(root).StartsWith("BreakfastWar-FreshTitleQA-",StringComparison.Ordinal)||(strictDraft3&&Path.GetFileName(root).StartsWith("BreakfastWar-Draft3EarnedAcreQA-",StringComparison.Ordinal)&&Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Contract)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre)&&PlayerData.HasInventoryItem("QuietAcreReturnPermit")))&&PlayerSaveSystem.ActiveSlotNumber==1&&Hero().CanWallJump&&!Hero().CanDoubleJump&&!Hero().CanDash,"Genuine fresh title route continues in the same isolated earned slot.");
        var oldShots=Get("Shots");kb=actualKeyboard;pad=actualPad;Set("Shots",shots);
        try
        {
            foreach(var w in Arc(-27.25f,12.74f,false))yield return w;
        foreach(var t in new[]{(-22f,7.74f,false),(-16f,10.74f,false)})foreach(var w in Arc(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Arc(-9.5f,6.74f,false))yield return w;
        foreach(var t in new[]{(-6.5f,4.74f,false),(-2.1f,7.74f,false),(-.4f,8.74f,false),(1.5f,9.74f,false),(3.15f,10.74f,false)})foreach(var w in Arc(t.Item1,t.Item2,t.Item3))yield return w;
        yield return .25;foreach(var w in FightParapet(true))yield return w;
        foreach(var w in DefendFerryLookout())yield return w;
        foreach(var w in Capture("CentralParapet"))yield return w;
        foreach(var w in Walk(9.1f,10.74f))yield return w;
        foreach(var m in UnityEngine.Object.FindObjectsByType<MovingPlatform2D>(FindObjectsSortMode.None))Debug.Log(Result+": actual original carrier "+m.name+" at "+m.CurrentPosition+", speed="+m.speed);
        MovingPlatform2D lift=null,ferry=null;
        foreach(var w in Board(()=>UnityEngine.Object.FindObjectsByType<MovingPlatform2D>(FindObjectsSortMode.None).Where(m=>m.name=="Moving Platform (1)").ToArray(),m=>lift=m))yield return w;
        foreach(var w in Ride(lift,p=>p.x>=12.8f&&p.y>=11.5f))yield return w;
        foreach(var w in Board(()=>UnityEngine.Object.FindObjectsByType<MovingPlatform2D>().Where(m=>m.name=="Moving Platform (2)"&&m.CurrentPosition.x<=19.1f&&m.CurrentPosition.y<=Hero().transform.position.y-.7f).ToArray(),m=>ferry=m,.75f))yield return w;
        foreach(var w in Ride(ferry,p=>p.x>=21.2f&&p.y>=10f))yield return w;
        foreach(var w in Arc(25.5f,11.74f,false))yield return w;
        var beforeEast=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(beforeEast);
        Check(Hero().isGrounded&&beforeEast.hasCheckpointRespawnPosition&&beforeEast.checkpointRespawnSceneName=="Castle6"&&UnityEngine.Object.FindObjectsByType<Checkpoint>().Count(CampaignCheckpointAudit.Enabled)==1,"Actual intermediate ferry landing is solid but cannot replace the Garrison checkpoint.");
        var partial=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(root,"player-slot-1.json")));
        Check(partial!=null&&partial.checkpointRespawnSceneName=="Castle6"&&!Has(partial,PlayerData.DoubleJumpPickupItemName),"No retired transfer autosave; original Garrison retry remains.");
        foreach(var w in Capture("FerryTransfer"))yield return w;
        foreach(var w in Walk(26.6f,11.74f))yield return w;
        foreach(var w in Board(()=>UnityEngine.Object.FindObjectsByType<MovingPlatform2D>().Where(m=>m.name=="Moving Platform").ToArray(),m=>ferry=m,2.2f))yield return w;
        foreach(var w in Ride(ferry,p=>p.x>=34.9f&&p.y>=10f&&Hero().transform.position.x>=34.2f))yield return w;
        Check(Hero().transform.position.x>=34.2f&&OnDeck(ferry),"Actual physically carried east ferry reaches its distinct high disembark position.");
        foreach(var w in Arc(39.65f,8.74f,false))yield return w;
        foreach(var w in Arc(44.2f,7.74f,false))yield return w;
        foreach(var w in Arc(47.5f,6.74f,false))yield return w;
        foreach(var w in Arc(49.55f,3.74f,false))yield return w;
        foreach(var w in Arc(54.2f,5.74f,false))yield return w;
        var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();double until=EditorApplication.timeSinceStartup+5;
        while(!gm.TryGetCurrentRespawnPosition(out var at)||at.x<53f){if(EditorApplication.timeSinceStartup>until||Hero().isDead)throw new InvalidOperationException("Eastern recovery approach timeout at "+Hero().transform.position);Keys(Key.D);yield return .04;}
        Keys();yield return .35;
        Check(Hero().isGrounded&&!Hero().isDead&&PlayerData.HP==PlayerData.MaxHP&&gm.TryGetCurrentRespawnPosition(out var finalAnchor)&&Mathf.Abs(finalAnchor.x-54.2f)<.15f&&PlayerSaveSystem.ActiveSlotNumber==1,"Earned save continues uninterrupted across original platforms and physical passenger carriers to the eastern recovery, enemies live.");
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(root,"player-slot-1.json")));Check(disk!=null&&disk.hasCheckpointRespawnPosition&&disk.checkpointRespawnSceneName=="CastleStart"&&gm.TryGetCurrentRespawnPosition(out var savedAnchor)&&Vector2.Distance(disk.checkpointRespawnPosition,savedAnchor)<.1f&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Actual eastern recovery auto-save persists the exact earned anchor and no premature Double Jump.");
        foreach(var w in Capture("EasternRest"))yield return w;
        }
        finally{kb=null;pad=null;Set("Shots",oldShots);}
    }
    static IEnumerable<double> Trial()
    {
        kb=InputSystem.AddDevice<Keyboard>("Earned route actual keyboard");pad=InputSystem.AddDevice<Gamepad>("Earned route actual controller");yield return .6;
        foreach(var w in Choose(n=>n=="PlayButton","Play"))yield return w;
        foreach(var w in Choose(n=>n.StartsWith("Load Game",StringComparison.Ordinal),"Load"))yield return w;
        foreach(var w in Choose(n=>n.StartsWith("Slot 1"+Environment.NewLine,StringComparison.Ordinal)||n.StartsWith("Slot 1\n",StringComparison.Ordinal),"Earned movement slot"))yield return w;
        foreach(var w in Arrival(Get("Mode")=="service-tunnel"?"SyrupworksServiceTunnel":Get("Mode")=="pump-hall"?"SyrupworksPumpHall":(Get("Mode")=="pressure-valve"||Get("Mode")=="pressure-gallery")?"SyrupworksPressureLock":Get("Mode")=="railhead"?"Castle12":Get("Mode")=="customs"?"Castle10":(Get("Mode")=="depot-permit"||Get("Mode")=="depot-hoist"||Get("Mode")=="cargo-lift")?"Castle9":(Get("Mode")=="signal-ascent"||Get("Mode")=="signal-summit")?"Castle4":Get("Mode")=="captain"||Get("Mode")=="signal-base"?"Castle3":Get("Mode")=="junction"||Get("Mode")=="lava"||Get("Mode")=="firststack"?"Castle2":"CastleStart"))yield return w;Guard();
        Check(Hero().CanWallJump&&!Hero().CanDoubleJump&&Hero().CanDash==(Get("Mode")=="signal-base"||Get("Mode")=="signal-ascent"||Get("Mode")=="signal-summit"||Get("Mode")=="depot-permit"||Get("Mode")=="depot-hoist"||Get("Mode")=="cargo-lift"||Get("Mode")=="customs"||Get("Mode")=="railhead"||Get("Mode")=="pressure-valve"||Get("Mode")=="pressure-gallery"||Get("Mode")=="pump-hall"||Get("Mode")=="service-tunnel")&&StoryJournal.IsRecorded("king-contract-letter")&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)>=1,"Actual Load Game retains the expected genuinely earned movement (Dash only after Captain), no Double Jump, contract and kill.");
        if(!string.IsNullOrEmpty(Get("StrictDigest")))Check(Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Contract)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre)&&PlayerData.HasInventoryItem("QuietAcreReturnPermit")&&PlayerData.Coins==int.Parse(Get("ExpectedCoins"))&&PlayerData.GetInventoryItemCount(PlayerData.WallJumpPickupItemName)==1,"Actual strict story snapshot retains earned state and exact coins.");
        if(Get("Mode")=="service-tunnel"){Check(PlayerData.HP==3&&PlayerData.Energy==11&&PlayerData.Coins==446,"Actual strict Service Tunnel witness preserves full health, 11 energy and 446 earned coins.");foreach(var w in EarnedServiceTunnel())yield return w;yield break;}
        if(Get("Mode")=="pump-hall"){Check(PlayerData.HP==3&&PlayerData.Energy==12&&PlayerData.Coins==426&&initialPumpItems(),"Actual strict Pump Hall witness retains full health, original sluice and cache, exact 426 coins.");foreach(var w in EarnedPumpHall())yield return w;yield break;}
        if(Get("Mode")=="pressure-gallery"){if(!string.IsNullOrEmpty(Get("StrictDigest")))Check(PlayerData.HP==3&&PlayerData.Energy==12&&PlayerData.GetInventoryItemCount(TransitSealPickup.ItemName)==1&&PlayerData.GetInventoryItemCount(SyrupworksSluiceControl.SluiceItemName)==1&&PlayerData.HasCollectedCoinPickup("syrupworks-pressure-cache")&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3CivilInterval.Finished),"Actual strict valve save retains exact earned sluice, cache, late story, and twelve energy.");foreach(var w in EarnedPressureGallery())yield return w;yield break;}
        if(Get("Mode")=="pressure-valve"){if(!string.IsNullOrEmpty(Get("StrictDigest")))Check(PlayerData.HP==3&&PlayerData.Energy==12&&PlayerData.GetInventoryItemCount(TransitSealPickup.ItemName)==1&&PlayerData.HasInventoryItem(FreightTransitStation.RegistrationItem("Castle12"))&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3CivilInterval.Finished)&&StoryJournal.IsRecorded("railhead-log")&&!PlayerData.HasInventoryItem(SyrupworksSluiceControl.SluiceItemName),"Actual strict Pressure Lock initial save retains exact railhead progression and twelve energy.");foreach(var w in EarnedPressureValve())yield return w;yield break;}
        if(Get("Mode")=="railhead"){if(!string.IsNullOrEmpty(Get("StrictDigest")))Check(PlayerData.HP==3&&PlayerData.Energy==14&&PlayerData.GetInventoryItemCount(TransitSealPickup.ItemName)==1&&PlayerData.GetInventoryItemCount("JulianGraveWarrant")==1&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3CivilInterval.Finished)&&PlayerData.HasCollectedCoinPickup("castle10-lift-cache-01")&&StoryJournal.IsRecorded("marn-account"),"Actual strict Neutral save retains all story progression, Transit Seal, and fourteen energy.");foreach(var w in EarnedRailhead())yield return w;yield break;}
        if(Get("Mode")=="customs"){if(!string.IsNullOrEmpty(Get("StrictDigest")))Check(PlayerData.HP==3&&PlayerData.Energy==5&&PlayerData.GetInventoryItemCount(FreightPermitTerminal.PermitItemName)==1&&PlayerData.GetInventoryItemCount("JulianGraveWarrant")==1&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3CivilInterval.Finished)&&PlayerData.HasCollectedCoinPickup("castle10-lift-cache-01")&&!PlayerData.HasInventoryItem(TransitSealPickup.ItemName),"Actual strict Cargo save retains exact late story, cache, and unspent five energy.");foreach(var w in EarnedCustoms())yield return w;yield break;}
        if(Get("Mode")=="cargo-lift"){foreach(var w in EarnedCargoLift())yield return w;yield break;}
        if(Get("Mode")=="depot-hoist"){
            if(!string.IsNullOrEmpty(Get("StrictDigest")))Check(PlayerData.GetInventoryItemCount(FreightPermitTerminal.PermitItemName)==1&&PlayerData.GetInventoryItemCount("WhiteCartRoadReturn")==1&&PlayerData.GetInventoryItemCount("JulianGraveWarrant")==1&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3CivilInterval.Finished)&&PlayerData.HasTriggeredDiscoverableVisibility(BrindleRoofWatchState.Courtesy)&&PlayerData.HP==3&&PlayerData.Energy==20,"Actual strict late story witness retains all civil and freight progression.");
            foreach(var w in EarnedDepotHoist())yield return w;yield break;}if(Get("Mode")=="depot-permit"){foreach(var w in EarnedDepotPermit())yield return w;yield break;}if(Get("Mode")=="signal-summit"){foreach(var w in EarnedSignalSummit())yield return w;yield break;}if(Get("Mode")=="signal-base"){foreach(var w in EarnedSignalBase())yield return w;yield break;}if(Get("Mode")=="signal-ascent"){foreach(var w in EarnedSignalAscent())yield return w;yield break;}
        if(Get("Mode")=="captain"){foreach(var w in EarnedCaptainDuel())yield return w;yield break;}
        if(Get("Mode")=="lava"||Get("Mode")=="firststack"){foreach(var w in CrossLava())yield return w;if(Get("Mode")=="firststack")foreach(var w in FirstStackArrival())yield return w;yield break;}
        if(Get("Mode")=="junction"){foreach(var w in JunctionRoute())yield return w;foreach(var w in CrossLava())yield return w;foreach(var w in FirstStackArrival())yield return w;yield break;}
        if(Get("Mode")=="east"||Get("Mode")=="gauntlet"||Get("Mode")=="crossroads"||Get("Mode")=="west")
        {
            
            var reloadMaster=UnityEngine.Object.FindAnyObjectByType<GameMaster>();var h=Hero();var cp=UnityEngine.Object.FindObjectsByType<Checkpoint>().Single(x=>x.name=="Eastern crossing recovery");
            var visual=cp.GetComponent<CheckpointBeaconVisual>();
            Check(h.isGrounded&&PlayerData.HP==PlayerData.MaxHP&&Mathf.Abs(h.transform.position.x-54.2f)<.65f&&reloadMaster.TryGetCurrentRespawnPosition(out var anchor)&&Vector2.Distance(anchor,new Vector2(54.2f,5.74f))<.1f,"Actual Load Game restores the genuinely earned eastern full-health rest anchor.");
            Check(visual!=null&&visual.Ready&&visual.IsRest&&visual.IsCurrentCheckpoint&&visual.VisibleRole.Contains("ACTIVE"),"Actual restored original eastern beacon visibly says REST | ACTIVE.");
            foreach(var w in Capture("VisibleEasternRestReload"))yield return w;
            if(Get("Mode")=="gauntlet")foreach(var w in FightEasternGauntlet())yield return w;
            if(Get("Mode")=="crossroads"||Get("Mode")=="west")foreach(var w in CrossroadsArrival())yield return w;
            yield break;
        }
        foreach(var w in Walk(-44.8f,6.74f))yield return w;foreach(var w in Arc(-39.25f,9.74f,false))yield return w;foreach(var w in Walk(-38.35f,9.74f))yield return w;
        foreach(var w in Arc(-32.5f,9.74f,false))yield return w;foreach(var w in Arc(-27.25f,12.74f,false))yield return w;
        foreach(var t in new[]{(-22f,7.74f,false),(-16f,10.74f,false)})foreach(var w in Arc(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Arc(-9.5f,6.74f,false))yield return w;
        foreach(var t in new[]{(-6.5f,4.74f,false),(-2.1f,7.74f,false),(-.4f,8.74f,false),(1.5f,9.74f,false),(3.15f,10.74f,false)})foreach(var w in Arc(t.Item1,t.Item2,t.Item3))yield return w;
        yield return .25;foreach(var w in FightParapet())yield return w;
        foreach(var w in DefendFerryLookout())yield return w;
        foreach(var w in Capture("CentralParapet"))yield return w;
        foreach(var w in Walk(9.1f,10.74f))yield return w;
        foreach(var m in UnityEngine.Object.FindObjectsByType<MovingPlatform2D>(FindObjectsSortMode.None))Debug.Log(Result+": actual original carrier "+m.name+" at "+m.CurrentPosition+", speed="+m.speed);
        MovingPlatform2D lift=null,ferry=null;
        foreach(var w in Board(()=>UnityEngine.Object.FindObjectsByType<MovingPlatform2D>(FindObjectsSortMode.None).Where(m=>m.name=="Moving Platform (1)").ToArray(),m=>lift=m))yield return w;
        foreach(var w in Ride(lift,p=>p.x>=12.8f&&p.y>=11.5f))yield return w;
        foreach(var w in Board(()=>UnityEngine.Object.FindObjectsByType<MovingPlatform2D>().Where(m=>m.name=="Moving Platform (2)"&&m.CurrentPosition.x<=19.1f&&m.CurrentPosition.y<=Hero().transform.position.y-.7f).ToArray(),m=>ferry=m,.75f))yield return w;
        foreach(var w in Ride(ferry,p=>p.x>=21.2f&&p.y>=10f))yield return w;
        foreach(var w in Arc(25.5f,11.74f,false))yield return w;
        var transferMaster=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        Check(transferMaster.TryGetCurrentRespawnPosition(out var transferAnchor)&&Mathf.Abs(transferAnchor.x-25.5f)<.15f&&Hero().isGrounded,"Actual new solid intermediate landing and recovery activated by physical entry.");
        var partial=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(partial!=null&&partial.checkpointRespawnSceneName=="CastleStart"&&Mathf.Abs(partial.checkpointRespawnPosition.x-25.5f)<.15f&&!Has(partial,PlayerData.DoubleJumpPickupItemName),"Actual new intermediate transfer recovery auto-saved without premature Double Jump.");
        foreach(var w in Capture("FerryTransfer"))yield return w;
        foreach(var w in Walk(26.6f,11.74f))yield return w;
        foreach(var w in Board(()=>UnityEngine.Object.FindObjectsByType<MovingPlatform2D>().Where(m=>m.name=="Moving Platform").ToArray(),m=>ferry=m,2.2f))yield return w;
        foreach(var w in Ride(ferry,p=>p.x>=34.9f&&p.y>=10f))yield return w;
        Check(Hero().transform.position.x>=34.2f&&OnDeck(ferry),"Actual physically carried east ferry reaches its distinct high disembark position.");
        foreach(var w in Arc(39.65f,8.74f,false))yield return w;
        foreach(var w in Arc(44.2f,7.74f,false))yield return w;
        foreach(var w in Arc(47.5f,6.74f,false))yield return w;
        foreach(var w in Arc(49.55f,3.74f,false))yield return w;
        foreach(var w in Arc(54.2f,5.74f,false))yield return w;
        var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();double until=EditorApplication.timeSinceStartup+5;
        while(!gm.TryGetCurrentRespawnPosition(out var at)||at.x<53f){if(EditorApplication.timeSinceStartup>until||Hero().isDead)throw new InvalidOperationException("Eastern recovery approach timeout at "+Hero().transform.position);Keys(Key.D);yield return .04;}
        Keys();yield return .35;
        Check(Hero().isGrounded&&!Hero().isDead&&PlayerData.HP==PlayerData.MaxHP&&gm.TryGetCurrentRespawnPosition(out var finalAnchor)&&Mathf.Abs(finalAnchor.x-54.2f)<.15f&&PlayerSaveSystem.ActiveSlotNumber==1,"Earned save continues uninterrupted across original platforms and physical passenger carriers to the eastern recovery, enemies live.");
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));Check(disk!=null&&disk.hasCheckpointRespawnPosition&&disk.checkpointRespawnSceneName=="CastleStart"&&gm.TryGetCurrentRespawnPosition(out var savedAnchor)&&Vector2.Distance(disk.checkpointRespawnPosition,savedAnchor)<.1f&&!Has(disk,PlayerData.DoubleJumpPickupItemName),"Actual eastern recovery auto-save persists the exact earned anchor and no premature Double Jump.");
        foreach(var w in Capture("EasternRest"))yield return w;
    }
}
#endif






