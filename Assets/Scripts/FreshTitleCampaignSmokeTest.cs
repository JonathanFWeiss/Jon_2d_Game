#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

/// <summary>One genuine menu-created isolated save. Unlike the independent
/// no-slot suite, it intentionally writes exactly one disposable slot, using
/// the real New Game, first room, Garrison, conversation, Save & Quit and Load
/// Game path. No ability, health, position, clue or money fixture grants.</summary>
[InitializeOnLoad]
public static class FreshTitleCampaignSmokeTest
{
    const string Prefix="BreakfastWar.FreshTitleQA.",RootKey="BreakfastWar.QA.SaveRoot";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> routine;static double next,deadline;
    static string Get(string k)=>SessionState.GetString(Prefix+k,"");
    static void Set(string k,string v)=>SessionState.SetString(Prefix+k,v);
    static bool Active=>Get("Stage")!="";
    static FreshTitleCampaignSmokeTest(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=PlayState;}
    [MenuItem("Tools/Adventure QA/Run Isolated Fresh Title and Garrison Save Loop")]
    static void Start(){Set("OpeningSwat","");Begin(false);}
    [MenuItem("Tools/Draft 3 Opening/Run Isolated Sword Deflection")]
    static void StartOpeningSwat(){Set("OpeningSwat","yes");Begin(false);}
    [MenuItem("Tools/Draft 3 Opening/Run Isolated Missed Ball and Contract")]
    static void StartOpeningMiss()=>Start();
    [MenuItem("Tools/Adventure QA/Run Isolated Fresh Opening Combat Walk")]
    static void StartCombat()=>Begin(true);
    [MenuItem("Tools/Adventure QA/Run Isolated Fresh Opening Movement Progression")]
    static void StartMovement()=>Begin(true,true);
    [MenuItem("Tools/Opening Chapter/Run Isolated Fresh Opening Without Double Jump")]
    static void StartNoDouble()=>Begin(true,true);
    static void Begin(bool combat,bool movement=false)
    {
        var old=SceneManager.GetActiveScene();
        if(Active||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||old.isDirty||SceneManager.sceneCount!=1||EditorSceneManager.playModeStartScene!=null||!string.IsNullOrEmpty(SessionState.GetString(RootKey,""))){Debug.LogWarning("Start in a clean saved Edit Mode scene with no other QA coordinator.");return;}
        string root=Path.GetFullPath(Path.Combine(Path.GetTempPath(),"BreakfastWar-FreshTitleQA-"+Guid.NewGuid().ToString("N")));
        if(Directory.Exists(root))throw new InvalidOperationException("Unexpected existing temporary save root.");
        Set("Movement",movement?"yes":"no");Set("Combat",combat?"yes":"no");Set("Root",root);Set("Original",old.path);Set("Result","");Set("Stage","enter");Set("EntryDeadline",(EditorApplication.timeSinceStartup+90).ToString("R",System.Globalization.CultureInfo.InvariantCulture));SessionState.SetString(RootKey,root);
        try{EditorSceneManager.OpenScene("Assets/MainMenu.unity",OpenSceneMode.Single);EditorApplication.EnterPlaymode();}
        catch(Exception ex){Set("Result","FAILED: "+ex);Finish();}
    }
    static void Guard()
    {
        string root=Get("Root");
        if(string.IsNullOrWhiteSpace(root)||!root.StartsWith(Path.GetFullPath(Path.GetTempPath()),StringComparison.OrdinalIgnoreCase)||Path.GetFileName(root).IndexOf("BreakfastWar-FreshTitleQA-",StringComparison.Ordinal)!=0||
            !string.Equals(root,SessionState.GetString(RootKey,""),StringComparison.Ordinal)||!string.Equals(root,PlayerSaveSystem.SaveDirectoryPath,StringComparison.Ordinal)||PlayerSaveSystem.ActiveSlotNumber>1)throw new InvalidOperationException("Isolated temporary save guard failed.");
    }
    static void Tick()
    {
        if(!Active||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        if(Get("Stage")=="exit"){if(!EditorApplication.isPlayingOrWillChangePlaymode)Finish();return;}
        if(Get("Stage")=="enter"&&double.TryParse(Get("EntryDeadline"),System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out var enterLimit)&&EditorApplication.timeSinceStartup>enterLimit){Set("Result","FAILED: Title scene entry timeout.");Exit();return;}
        if(!EditorApplication.isPlaying)return;
        try
        {
            Guard();
            if(Get("Stage")=="enter")
            {
                if(SceneManager.GetActiveScene().name!="MainMenu")throw new InvalidOperationException("Fresh title fixture did not open MainMenu.");
                if(FindMenu()==null||EventSystem.current==null)return;
                if(PlayerSaveSystem.HasActiveSlot||Enumerable.Range(1,4).Any(PlayerSaveSystem.SlotExists))throw new InvalidOperationException("New isolated slot root not empty.");
                routine=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+.8;deadline=next+(Get("Movement")=="yes"?900:Get("Combat")=="yes"?420:240);Set("Stage","run");
            }
            if(EditorApplication.timeSinceStartup<next)return;
            if(EditorApplication.timeSinceStartup>deadline||routine==null)throw new InvalidOperationException("Fresh title fixture timeout.");
            if(routine.MoveNext()){next=EditorApplication.timeSinceStartup+routine.Current;return;}
            Set("Result","PASSED");Exit();
        }
        catch(Exception e){Set("Result","FAILED: "+e);Exit();}
    }
    static void Exit()
    {
        if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;routine=null;Set("Stage","exit");
        if(EditorApplication.isPlayingOrWillChangePlaymode)EditorApplication.ExitPlaymode();
    }
    static void PlayState(PlayModeStateChange state)
    {
        if(!Active)return;
        if(state==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Result","FAILED: Unexpected Play Mode exit.");Set("Stage","exit");}
        if(state==PlayModeStateChange.EnteredEditMode&&Get("Stage")=="exit")Finish();
    }
    static void Finish()
    {
        string root=Get("Root"),original=Get("Original"),result=Get("Result");bool combat=Get("Combat")=="yes",movement=Get("Movement")=="yes";Set("Movement","");Set("Combat","");Set("OpeningSwat","");
        if(SessionState.GetString(RootKey,"")==root)SessionState.SetString(RootKey,"");
        Set("Stage","");Set("Root","");
        if(!string.IsNullOrEmpty(original)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original,OpenSceneMode.Single);
        string report=Path.Combine("Docs",(movement?"QA-FreshOpeningMovement-":combat?"QA-FreshOpeningCombat-":"QA-FreshTitle-")+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md");
        Directory.CreateDirectory("Docs");
        File.WriteAllText(report,(movement?"# Fresh enemy-on opening movement progression\n\n":combat?"# Fresh enemy-on opening combat walk\n\n":"# Fresh title to Garrison save loop\n\n")+result+"\n\nAttempted one disposable slot only; personal slots untouched. A pass certifies actual game menu, movement, coin, Garrison, checkpoint, original contract and save/reload."+(combat?" Also certifies uninterrupted actual input return across initial spike, recruit sword combat, Bestiary and former recovery shelf with no extra checkpoint; no enemy/terrain fixture changes.":"")+(movement?" Includes actual physical acquisition of Wall Jump only, ordinary jumps onto the former Double Jump shelf, explicit absence of Double Jump in CastleStart, and continuous enemy-on three-carrier crossing to the sole eastern REST, and actual menu save/reload preserving that restricted ability set.":"")+" See editor log for each explicit assertion.\n");
        string label=movement?"FRESH OPENING MOVEMENT PROGRESSION SMOKE TEST":combat?"FRESH OPENING COMBAT WALK SMOKE TEST":"FRESH TITLE CAMPAIGN SAVE LOOP SMOKE TEST";if(result=="PASSED")Debug.Log(label+" PASSED: "+report);else Debug.LogError(label+" "+result+" "+report);
    }
    static MainMenu FindMenu()=>UnityEngine.Object.FindAnyObjectByType<MainMenu>();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static string Selected()=>EventSystem.current?.currentSelectedGameObject?.name??"";
    static IEnumerable<double> Pad(GamepadButton button)
    {InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(button));yield return .2;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .24;}
    static IEnumerable<double> Choose(Func<string,bool> expect,string label)
    {
        int attempts=0;
        while(!expect(Selected())){if(attempts++>7)throw new InvalidOperationException("Real menu navigation could not select "+label+"; currently "+Selected());foreach(var w in Pad(GamepadButton.DpadDown))yield return w;}
        Check(expect(Selected()),"Actual selected menu control "+label);foreach(var w in Pad(GamepadButton.South))yield return w;yield return .45;
    }
    static IEnumerable<double> NextScene(string scene)
    {double end=EditorApplication.timeSinceStartup+18;while(SceneManager.GetActiveScene().name!=scene||(scene!="MainMenu"&&(Hero()==null||!Hero().isGrounded))){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual scene or grounded arrival timeout "+scene);yield return .05;}yield return .6;Check(SceneManager.GetActiveScene().name==scene,"Actual scene arrival "+scene);}
    static IEnumerable<double> Walk(float x)
    {
        double end=EditorApplication.timeSinceStartup+16;
        for(int correction=0;correction<4;correction++)
        {
            while(Mathf.Abs(Hero().transform.position.x-x)>.25f)
            {if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual opening walking timeout "+x+" at "+Hero().transform.position);Keys(Hero().transform.position.x<x?Key.D:Key.A);yield return .025;}
            Keys();yield return .35;
            while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .045;
            if(Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(Hero().transform.position.x-x)<.8f){Check(true,"Actual grounded walking to "+x+" at "+Hero().transform.position);yield break;}
        }
        Check(false,"Actual grounded walking to "+x+" at "+Hero().transform.position+" grounded="+Hero().isGrounded);
    }
    static IEnumerable<double> Interact(){Keys(Key.E);yield return .22;Keys();yield return .22;}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool cond,string message){if(!cond)throw new InvalidOperationException(message);Debug.Log("Fresh title QA: "+message);}
    // This extends the genuine title-created and reloaded slot. Unlike local
    // unpopulated geometry trials, all encounter zones/enemies are left enabled.
    // The only commands applied to the actual game are ordinary input states.
    static IEnumerable<double> TraverseOpeningLeg()
    {
        var entrance=UnityEngine.Object.FindObjectsByType<RoomTransition>(FindObjectsSortMode.None).Single(d=>d.sceneToLoad=="CastleStart");
        double end=EditorApplication.timeSinceStartup+18;
        while(SceneManager.GetActiveScene().name=="Castle6"&&!entrance.IsTransitioning)
        {
            var p=Hero().transform.position;
            if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Garrison return walking timeout at "+p);
            float dx=entrance.transform.position.x-p.x;
            if(entrance.RequiresInteraction&&Mathf.Abs(dx)<.9f)
            {Keys();InputSystem.Update();yield return .03;foreach(var w in Interact())yield return w;}
            else{Keys(dx<0?Key.A:Key.D);InputSystem.Update();yield return .008;}
        }
        Keys();foreach(var w in NextScene("CastleStart"))yield return w;
        Check(StoryJournal.IsRecorded("king-contract-letter")&&!Hero().CanDash&&!Hero().CanDoubleJump&&!Hero().CanWallJump,"Actual contract return; base kit and earlier coin retained.");
        int hp=PlayerData.HP, defeats=BestiaryProgress.Defeated(BestiaryCatalog.WarriorId);
        var recruit=SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<EnemyBase>(true)).Single(e=>e.name=="Recruit pancake");
        Check(recruit.hp==1&&Vector2.Distance(recruit.transform.position,Hero().transform.position)>3f&&PlayerData.HP==hp,"First one-HP recruit is physically away from the safe return, even if prewarmed.");
        foreach(var w in Walk(-74.7f))yield return w;
        foreach(var w in CombatLegJump(-69.2f,2.74f))yield return w;
        Check(PlayerData.HP==hp,"Actual base jump over first spike with all hazards enabled, without losing a heart.");
        yield return .35;Check(PlayerData.HP==hp,"Readable first landing allows a brief observation without contact damage.");
        end=EditorApplication.timeSinceStartup+10;
        while(recruit!=null&&recruit.hp>0&&Mathf.Abs(recruit.transform.position.x-Hero().transform.position.x)>3.35f)
        {
            if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual recruit approach timeout at "+Hero().transform.position);
            Keys(Hero().transform.position.x<recruit.transform.position.x?Key.D:Key.A);yield return .035;
        }
        Keys();yield return .08;
        if(recruit!=null&&recruit.hp>0)
        {
            var dir=Hero().transform.position.x<recruit.transform.position.x?Key.D:Key.A;
            Keys(dir);yield return .035;Keys();yield return .035;
            var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;
            InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .55;
        }
        Check((recruit==null||recruit.hp<=0)&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==defeats+1&&PlayerData.HP==hp,
            "Actual sword defeats original recruit and Bestiary counts one. HP="+PlayerData.HP);
        foreach(var w in Walk(-64f))yield return w;
        foreach(var w in CombatLegJump(-59f,2.74f))yield return w;
        foreach(var w in Walk(-56f))yield return w;
        foreach(var w in CombatLegJump(-51f,2.74f))yield return w;
        foreach(var w in CombatLegJump(-49.2f,4.74f))yield return w;
        foreach(var w in CombatLegJump(-46f,6.74f))yield return w;
        var anchorData=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(anchorData);
        var disk=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        var hero=Hero();
        Check(!hero.isDead&&hero.isGrounded&&PlayerData.HP>0&&anchorData.hasCheckpointRespawnPosition&&anchorData.checkpointRespawnSceneName=="Castle6"&&
            disk.hasCheckpointRespawnPosition&&disk.checkpointRespawnSceneName=="Castle6"&&Vector3.Distance(disk.checkpointRespawnPosition,anchorData.checkpointRespawnPosition)<.05f&&
            UnityEngine.Object.FindObjectsByType<Checkpoint>().Count(CampaignCheckpointAudit.Enabled)==1,
            "Actual live climb reaches the former first recovery shelf without overwriting the earlier Garrison checkpoint; HP="+PlayerData.HP+", anchor="+anchorData.checkpointRespawnPosition);
    }
    static IEnumerable<double> CombatLegJump(float x,float y)
    {
        var start=Hero().transform.position;
        Check(Hero().isGrounded&&!Hero().isDead,"Actual jump started grounded at "+start);
        double end=EditorApplication.timeSinceStartup+5;
        bool started=false;
        while(Mathf.Abs(Hero().transform.position.x-x)>.25f||!started)
        {
            var p=Hero().transform.position;
            if(EditorApplication.timeSinceStartup>end||Hero().isDead)throw new InvalidOperationException("Actual enemy-on jump timeout at "+p+" toward "+x+","+y+" HP="+PlayerData.HP);
            Keys(p.x<x?Key.D:Key.A,Key.Space);started=true;yield return .035;
        }
        Keys();double landingDeadline=EditorApplication.timeSinceStartup+2.5;
        while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<landingDeadline)yield return .035;
        var dest=Hero().transform.position;
        Check(!Hero().isDead&&Hero().isGrounded&&Mathf.Abs(dest.x-x)<1f&&Mathf.Abs(dest.y-y)<.9f,
            "Actual jump from "+start+" to "+dest+", target="+x+","+y+"; HP="+PlayerData.HP);
    }

    public static IEnumerable<double> StrictEarnedShelfBridge(Keyboard actualKeyboard,string root)
    {
        Check(!Active&&root==PlayerSaveSystem.SaveDirectoryPath&&root==SessionState.GetString(RootKey,"")&&
            Path.GetFileName(root).StartsWith("BreakfastWar-Draft3EarnedAcreQA-",StringComparison.Ordinal)&&PlayerSaveSystem.ActiveSlotNumber==1&&
            Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre)&&
            Hero().CanWallJump&&!Hero().CanDash&&!Hero().CanDoubleJump,"Actual strict earned route uses the original tighter shelf jumps, no state changes.");
        var previous=kb;kb=actualKeyboard;
        try{
            foreach(var w in Walk(-44.8f))yield return w;
            foreach(var w in CombatLegJump(-39.25f,9.74f))yield return w;
            // Original successful route used a precise toe position before the long gap.
            foreach(var w in Walk(-38.35f))yield return w;
            foreach(var w in CombatLegJump(-32.5f,9.74f))yield return w;
            foreach(var w in Walk(-32f))yield return w;
        }finally{kb=previous;}
    }
    static IEnumerable<double> TraverseMovementLeg()
    {
        Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x+46)<.9f&&StoryJournal.IsRecorded("king-contract-letter"),"Actual uninterrupted movement trial begins on the former recovery shelf.");
        foreach(var w in Walk(-44.8f))yield return w;
        Check(Hero().CanWallJump&&PlayerData.GetInventoryItemCount(PlayerData.WallJumpPickupItemName)==1&&!Hero().CanDoubleJump,
            "Actual walk collects the original visible Wall Jump exactly once; Double Jump is still unearned.");
        foreach(var w in CombatLegJump(-39.25f,9.74f))yield return w;
        foreach(var w in Walk(-38.35f))yield return w;
        foreach(var w in CombatLegJump(-32.5f,9.74f))yield return w;
        foreach(var w in Walk(-32f))yield return w;
        Check(Hero().CanWallJump&&!Hero().CanDoubleJump&&!PlayerData.HasInventoryItem(PlayerData.DoubleJumpPickupItemName)&&
            UnityEngine.Object.FindAnyObjectByType<DoubleJumpPickup>()==null,
            "Former opening Double Jump shelf is reachable by ordinary jumps but no longer awards the later ability.");
        string folder=Path.Combine("Docs","FreshPrunedOpeningQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(folder);
        foreach(var w in EarnedOpeningContinuationQA.FreshPrunedCrossing(kb,pad,Get("Root"),folder))yield return w;
        int earnedCoins=PlayerData.Coins;
        // Actual player menu save and reload, not an inventory fixture.
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual pause control available after earned Wall Jump.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        foreach(var w in NextScene("MainMenu"))yield return w;
        foreach(var w in Choose(n=>n=="PlayButton","Play after movement save"))yield return w;
        foreach(var w in Choose(n=>n.StartsWith("Load Game",StringComparison.Ordinal),"Load Game after movement save"))yield return w;
        foreach(var w in Choose(n=>n.StartsWith("Slot 1"+Environment.NewLine,StringComparison.Ordinal)||n.StartsWith("Slot 1\n",StringComparison.Ordinal),"earned movement slot"))yield return w;
        foreach(var w in NextScene("CastleStart"))yield return w;
        Check(PlayerSaveSystem.ActiveSlotNumber==1&&Hero().CanWallJump&&!Hero().CanDoubleJump&&
            PlayerData.GetInventoryItemCount(PlayerData.WallJumpPickupItemName)==1&&!PlayerData.HasInventoryItem(PlayerData.DoubleJumpPickupItemName)&&
            StoryJournal.IsRecorded("king-contract-letter")&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)>=1&&PlayerData.Coins==earnedCoins&&Mathf.Abs(Hero().transform.position.x-54.2f)<1.3f,
            "Actual menu reload retains Wall Jump, no premature Double Jump, contract, Bestiary kill and the sole eastern rest.");
        Check(UnityEngine.Object.FindAnyObjectByType<WallJumpPickup>()==null&&UnityEngine.Object.FindAnyObjectByType<DoubleJumpPickup>()==null,"Owned wall reward not recreated; no opening Double Jump exists.");
    }

    static IEnumerable<double> OpeningCinematic(string folder)
    {
        var stop=EditorApplication.timeSinceStartup+18;
        Draft3OpeningCinematic cinema=null;
        while((cinema=UnityEngine.Object.FindAnyObjectByType<Draft3OpeningCinematic>())==null||!Draft3OpeningCinematic.InputLocked)
        {if(EditorApplication.timeSinceStartup>stop)throw new InvalidOperationException("Actual title did not start the Draft 3 opening.");yield return .05;}
        Check(Time.timeScale==0&&cinema.Stage==0&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3OpeningCinematic.Pending),"Opening begins on black with the pending marker, real control locked.");
        Check(UnityEngine.Object.FindObjectsByType<RoomTransition>(FindObjectsSortMode.None).All(d=>d.RouteLocked),"All approach doorways are protected until the intro finishes.");
        int coins=PlayerData.Coins,energy=PlayerData.Energy,hp=PlayerData.HP;
        for(int stage=0;stage<=10;stage++)
        {
            Check(cinema.Stage==stage,"Actual current opening beat "+stage+": "+Draft3OpeningCinematic.Speakers[stage]+" "+Draft3OpeningCinematic.Lines[stage]);
            if(stage==0||stage==1||stage==2||stage==3||stage==6||stage==7||stage==9)ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Opening-"+stage.ToString("00")+".png"));
            yield return stage==3?1.56:stage==7?.66:.30;
            if(stage==3||stage==7)ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Opening-settled-"+stage.ToString("00")+".png"));
            if(stage%2==0)foreach(var w in Interact())yield return w;
            else foreach(var w in Pad(GamepadButton.North))yield return w;
        }
        Check(cinema.Stage==11,"All eleven source lines were advanced once with real E/Y input.");
        yield return 1.2;ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Opening-drops.png"));
        stop=EditorApplication.timeSinceStartup+7;
        while(cinema!=null&&cinema.Stage<12){if(EditorApplication.timeSinceStartup>stop)throw new InvalidOperationException("Drop sequence timed out.");yield return .015;}
        Check(cinema!=null&&cinema.DropCount==40&&cinema.RealAirborneHandoff&&!Draft3OpeningCinematic.InputLocked&&Time.timeScale>0,"40 staggered drops, real airborne handoff, normal physics and control restored.");
        if(Get("OpeningSwat")=="yes")
        {
            // Real attack via the project's normal input action, while airborne.
            var h=Hero();
            var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
            var center=typeof(JonCharacterController).GetMethod("GetAttackCenter",flags);
            var box=(Vector2)typeof(JonCharacterController).GetField("attackBoxSize",flags).GetValue(h);
            var mask=(LayerMask)typeof(JonCharacterController).GetField("attackLayerMask",flags).GetValue(h);
            double attemptDeadline=EditorApplication.timeSinceStartup+1.0;
            bool witnessed=false;int sample=0;
            while(EditorApplication.timeSinceStartup<attemptDeadline)
            {
                var projectile=UnityEngine.Object.FindAnyObjectByType<Draft3OpeningBall>();
                var actualCenter=(Vector2)center.Invoke(h,null);
                if(projectile==null)break;
                if(sample++%5==0)Debug.Log("Opening QA sword sample: hero="+h.transform.position+" center="+actualCenter+" projectile="+projectile.transform.position+" mask="+mask.value+" layer="+projectile.gameObject.layer);
                if(Physics2D.OverlapBoxAll(actualCenter,box,0f,mask).Any(c=>c.GetComponent<Draft3OpeningBall>()==projectile)){witnessed=true;break;}
                yield return .018;
            }
            Check(witnessed,"Real projectile entered the existing sword hit box before the attack.");
            var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
            InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .22;
            InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .10;
            Check(cinema.Deflected,"Actual sword overlap deflects the last spiked ball.");
        }
        stop=EditorApplication.timeSinceStartup+5;while(cinema!=null&&!cinema.ImpactSeen){if(EditorApplication.timeSinceStartup>stop)throw new InvalidOperationException("Actual title landing impact not observed.");yield return .04;}Check(cinema!=null&&cinema.ImpactSeen,"The title is triggered by the actual grounded impact.");yield return .1;ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Opening-title.png"));foreach(var w in Interact())yield return w;Check(UnityEngine.Object.FindObjectsByType<PersistentConversation>(FindObjectsSortMode.None).All(n=>n.ActiveBeatId==null)&&SceneManager.GetActiveScene().name=="CastleStart","A real E press during the closing shot cannot start Agnes dialogue or leave early.");
        stop=EditorApplication.timeSinceStartup+10;
        while(cinema!=null&&cinema.Stage<13){if(EditorApplication.timeSinceStartup>stop)throw new InvalidOperationException("Closing subtitle timed out.");yield return .05;}
        Check(cinema!=null&&cinema.Stage==13,"Source closing bridge line and paper/arrow staging.");
        yield return 1.05;ScreenCapture.CaptureScreenshot(Path.Combine(folder,"Opening-paper.png"));
        if(Get("OpeningSwat")!="yes")Check(!cinema.Deflected,"Optional missed-ball branch does not assert a deflection.");
        while(UnityEngine.Object.FindAnyObjectByType<Draft3OpeningCinematic>()!=null){if(EditorApplication.timeSinceStartup>stop)throw new InvalidOperationException("Opening did not complete.");yield return .08;}
        Check(PlayerData.HasTriggeredDiscoverableVisibility(Draft3OpeningCinematic.Complete)&&!PlayerData.HasTriggeredDiscoverableVisibility(Draft3OpeningCinematic.Pending)
            &&PlayerData.Coins==coins&&PlayerData.Energy==energy&&PlayerData.HP==hp,"Opening completed exactly once with no changes to HP, coins or energy.");
    }
    static IEnumerable<double> Trial()
    {
        Debug.Log("Fresh title QA: selected before fixture input devices: "+Selected());
        kb=InputSystem.AddDevice<Keyboard>("Isolated fresh title QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Isolated fresh title QA controller");
        yield return .7;Guard();
        Debug.Log("Fresh title QA: selected after fixture input devices: "+Selected()+", event system="+EventSystem.current?.name+", module="+EventSystem.current?.currentInputModule?.GetType().Name);
        string visualFolder=Path.GetFullPath(Path.Combine("Docs","TitleQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")));
        Directory.CreateDirectory(visualFolder);string titleImage=Path.Combine(visualFolder,"MainMenu.png");
        ScreenCapture.CaptureScreenshot(titleImage);double captureEnd=EditorApplication.timeSinceStartup+8;
        while(!File.Exists(titleImage)||new FileInfo(titleImage).Length<4096){if(EditorApplication.timeSinceStartup>captureEnd)throw new InvalidOperationException("Title capture missing.");yield return .1;}
        Debug.Log("Fresh title QA: Actual title image "+titleImage);
        foreach(var w in Choose(n=>n=="PlayButton","Play"))yield return w;
        foreach(var w in Choose(n=>n.StartsWith("New Game",StringComparison.Ordinal),"New Game"))yield return w;
        foreach(var w in Choose(n=>n.StartsWith("Slot 1: New Game",StringComparison.Ordinal),"empty slot 1"))yield return w;
        foreach(var w in OpeningCinematic(visualFolder))yield return w;
        foreach(var w in NextScene("CastleStart"))yield return w;
        Check(PlayerSaveSystem.ActiveSlotNumber==1&&PlayerSaveSystem.SlotExists(1)&&PlayerData.HP==3&&!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName),"Actual title creates one empty slot and base kit.");
        Check(Draft3StoryRoute.Enabled&&UnityEngine.Object.FindObjectsByType<RoomTransition>(FindObjectsSortMode.None).Single(d=>d.sceneToLoad=="Castle2").RouteLocked,"New Game enables strict Draft 3 route and blocks contract bypass.");
        var agnes=ConversationCatalog.Get("agnes-near-bank");Check(ConversationProgress.IsComplete(agnes,agnes.beats.Single(b=>b.id=="agnes-spur"))&&ConversationProgress.NextAvailable(agnes)==null,"Opening did not repeat the spur exchange; optional source 09 name beat waits for the signed contract.");
        foreach(var w in Walk(-79f))yield return w;
        foreach(var w in Walk(-76.3f))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("castle-arrival-coin-01")&&PlayerData.Coins>0,"Actual arrival coin was earned by walking.");
        foreach(var w in Interact())yield return w;foreach(var w in NextScene("Castle6"))yield return w;
        foreach(var w in Walk(-73f))yield return w;
        var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();
        var restData=new PlayerSaveData(); GameMaster.WriteCheckpointSaveData(restData);
        Check(gm.TryGetCurrentRespawnPosition(out var anchor)&&restData.hasCheckpointRespawnPosition&&restData.checkpointRespawnSceneName=="Castle6"&&
            Vector3.Distance(restData.checkpointRespawnPosition,anchor)<.05f&&Mathf.Abs(anchor.x+73f)<2.1f&&Mathf.Abs(anchor.y-2.74f)<.5f,
            "Actual Garrison rest becomes active at the real trigger entry: "+anchor);
        var diskAtRest=JsonUtility.FromJson<PlayerSaveData>(File.ReadAllText(Path.Combine(Get("Root"),"player-slot-1.json")));
        Check(diskAtRest.hasCheckpointRespawnPosition&&diskAtRest.checkpointRespawnSceneName=="Castle6"&&Vector3.Distance(anchor,diskAtRest.checkpointRespawnPosition)<.05f&&
            diskAtRest.coins==PlayerData.Coins,"Actual rest auto-saved the exact local checkpoint and earned coins.");
        foreach(var w in Walk(-39.3f))yield return w;
        var king=GameObject.Find("King of Donuts employer").GetComponent<PersistentConversation>();var employer=ConversationCatalog.Get("king-contract").beats.Single(b=>b.id=="the-employer");
        foreach(var w in Interact())yield return w;
        foreach(var line in employer.lines){Check(king.ActiveLineId==line.id,"Actual original contract line "+line.id);foreach(var w in Interact())yield return w;}
        int coins=PlayerData.Coins;
        Check(StoryJournal.IsRecorded("king-contract-letter")&&!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName),"Actual signed contract without fixture upgrades.");
        Check(ConversationProgress.NextAvailable(agnes)?.id=="agnes-name","Source 09 optional name beat becomes eligible after actual contract.");
        Keys(Key.P);yield return .3;Keys();yield return .15;
        var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var button=doc.rootVisualElement.Q<UnityEngine.UIElements.Button>("PauseMenuSaveAndQuitButton");
        Check(Time.timeScale==0&&button!=null,"Actual pause Save & Quit control is available.");
        using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
        foreach(var w in NextScene("MainMenu"))yield return w;
        Guard();Check(Time.timeScale>0&&PlayerSaveSystem.TryGetSlotInfo(1,out var info)&&info.coins==coins,"Actual Save & Quit returns unpaused, disk slot has earned coins.");
        foreach(var w in Choose(n=>n=="PlayButton","Play after save"))yield return w;
        foreach(var w in Choose(n=>n.StartsWith("Load Game",StringComparison.Ordinal),"Load Game"))yield return w;
        foreach(var w in Choose(n=>n.StartsWith("Slot 1"+Environment.NewLine,StringComparison.Ordinal)||n.StartsWith("Slot 1\n",StringComparison.Ordinal),"saved slot 1"))yield return w;
        foreach(var w in NextScene("Castle6"))yield return w;
        Check(PlayerSaveSystem.ActiveSlotNumber==1&&PlayerData.Coins==coins&&PlayerData.HasCollectedCoinPickup("castle-arrival-coin-01")&&StoryJournal.IsRecorded("king-contract-letter")&&Mathf.Abs(Hero().transform.position.x-anchor.x)<1.5f,"Actual menu load restores earned coin, clue and saved physical checkpoint.");
        Check(Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Contract)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3OpeningCinematic.Complete)&&!PlayerData.HasTriggeredDiscoverableVisibility(Draft3OpeningCinematic.Pending)&&!UnityEngine.Object.FindObjectsByType<RoomTransition>(FindObjectsSortMode.None).Single(d=>d.sceneToLoad=="CastleGarrisonBattlements").RouteLocked&&UnityEngine.Object.FindObjectsByType<RoomTransition>(FindObjectsSortMode.None).Single(d=>d.sceneToLoad=="CastleMillAnnex").RouteLocked,"Disk reload retains strict route, signed contract opens Battlements, Mill Annex remains locked.");
        foreach(var w in Walk(-39.3f))yield return w;foreach(var w in Interact())yield return w;
        Check(GameObject.Find("King of Donuts employer").GetComponent<PersistentConversation>().ActiveBeatId==null,"Actual reloaded contract cannot repeat or grant separate unavailable wage.");
        if(Get("Combat")=="yes")foreach(var w in TraverseOpeningLeg())yield return w;
        if(Get("Movement")=="yes")foreach(var w in TraverseMovementLeg())yield return w;
        var files=Directory.GetFiles(Get("Root"),"*",SearchOption.AllDirectories);
        Check(files.Length==1&&Path.GetFileName(files[0])=="player-slot-1.json","Exactly one isolated disposable slot written, no temporary partial files.");
    }
}
#endif
