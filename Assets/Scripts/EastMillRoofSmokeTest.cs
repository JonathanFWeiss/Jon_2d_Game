#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class EastMillRoofSmokeTest
{
    const string Room="GarrisonEastMillRoof",Return="BrindleRoofReturn",Battlements="CastleGarrisonBattlements";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string mode;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static BrindleDropCaptain Boss()=>All<BrindleDropCaptain>().Single();
    static VisualElement Panel()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("ConversationPanel");
    [MenuItem("Tools/Adventure QA/Smoke Test Draft 3 Brindle and Bess")]static void Draft3Duel()=>Begin("DRAFT 3 BRINDLE AND BESS",DuelTrail(true));
    [MenuItem("Tools/Adventure QA/Smoke Test East Mill Brindle Duel")]static void Duel()=>Begin("BRINDLE DUEL",DuelTrail());
    [MenuItem("Tools/Adventure QA/Smoke Test East Mill Brindle Watch Courtesy")]static void Courtesy()=>Begin("WATCH COURTESY",WatchTrail(false));
    [MenuItem("Tools/Adventure QA/Smoke Test East Mill Brindle Watch Copy")]static void Copy()=>Begin("WATCH COPY",WatchTrail(true));
    [MenuItem("Tools/Adventure QA/Smoke Test East Mill Lower Flour Road")]static void Lower()=>Begin("LOWER FLOUR ROAD",LowerRoute());
    [MenuItem("Tools/Adventure QA/Smoke Test East Mill High Rafter Circuit")]static void High()=>Begin("HIGH RAFTER CIRCUIT",HighRoute());
    [MenuItem("Tools/Adventure QA/Smoke Test East Mill West Trough Rest")]static void WestRest()=>Begin("WEST TROUGH REST",TrenchRest(true));
    [MenuItem("Tools/Adventure QA/Smoke Test East Mill East Trough Rest")]static void EastRest()=>Begin("EAST TROUGH REST",TrenchRest(false));
    [MenuItem("Tools/Adventure QA/Smoke Test East Mill Local Sword Combat")]static void LocalCombat()=>Begin("LOCAL COMBAT",CombatTrail());
    [MenuItem("Tools/Adventure QA/Smoke Test East Mill Annex Entry")]static void Entry()=>Begin("ANNEX ENTRY",EntryTrail(),"CastleMillAnnex");
    static void Begin(string m,IEnumerable<double> routine,string initialScene=Room){if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=initialScene){Debug.LogWarning("Use isolated East Mill direct scene without an active slot.");return;}mode=m;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+480;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("EAST MILL "+mode+" SMOKE TEST PASSED");}catch(Exception e){Debug.LogError("EAST MILL "+mode+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("East Mill QA keyboard");pad=InputSystem.AddDevice<Gamepad>("East Mill QA controller");}
    static int contactDeaths;
    static void ContactDeath()=>contactDeaths++;
    static IEnumerable<double> TrenchRest(bool west)
    {
        Devices();float bank=west?-72.5f:13f,inside=west?-67f:20f;
        string enemyName=west?"West flour trough crawlers":"East flour trough crawlers";
        string checkpointName=west?"Flour trough recovery":"East trough rest";
        var cp=All<Checkpoint>().Single(CampaignCheckpointAudit.Enabled);var anchor=cp.FixedRespawnAnchor.position;
        Check(cp.RestoresHealth&&cp.name=="Brindle retry rest","Only the accepted pre-duel rest remains.");
        yield return .7;Place(anchor.x,anchor.y);yield return .8;var stored=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(stored);
        Check(stored.hasCheckpointRespawnPosition&&stored.checkpointRespawnSceneName==Room&&Vector2.Distance(stored.checkpointRespawnPosition,anchor)<.1f,"Actual retained checkpoint records its fixed anchor.");
        Place(bank,2.74f);yield return .8;GameMaster.WriteCheckpointSaveData(stored);
        Check(Vector2.Distance(stored.checkpointRespawnPosition,anchor)<.1f&&!All<Checkpoint>().Any(c=>c.name==checkpointName&&CampaignCheckpointAudit.Enabled(c)),"Former trough bank cannot overwrite retained checkpoint.");
        Keys();yield return 2.5;var patrol=All<EnemyBase>().Single(e=>e.name==enemyName);Check(Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP&&Vector2.Distance(Hero().transform.position,new Vector2(bank,2.74f))<.8f&&(!patrol.gameObject.activeInHierarchy||!patrol.GetComponent<Collider2D>().bounds.Intersects(Hero().GetComponent<Collider2D>().bounds)),"Grounded bank remains safe even when patrol prewarms.");
        int damage=0,previous=PlayerData.HP;contactDeaths=0;PlayerData.PlayerDied+=ContactDeath;
        try
        {
            double end=EditorApplication.timeSinceStartup+40;
            while(contactDeaths==0)
            {
                if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("No actual hostile contact death from bank.");
                var h=Hero();var enemy=All<EnemyBase>().Single(e=>e.name==enemyName);float x=enemy.gameObject.activeInHierarchy?enemy.transform.position.x:inside;
                if(h.isGettingHit||Mathf.Abs(h.transform.position.x-x)<.2f)Keys();else Keys(h.transform.position.x<x?Key.D:Key.A);
                yield return .035;int hp=PlayerData.HP;if(hp<previous)damage+=previous-hp;previous=hp;
            }
            Keys();Check(damage>=3,"Three hearts depleted by actual contact without direct damage injection.");
            int handle=SceneManager.GetActiveScene().handle;end=EditorApplication.timeSinceStartup+15;
            while(SceneManager.GetActiveScene().handle==handle||Hero()==null||Hero().isDead||PlayerData.HP<=0){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Real contact death did not reload.");yield return .035;}
            yield return 2;Check(SceneManager.GetActiveScene().name==Room&&contactDeaths==1&&Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP&&Vector2.Distance(Hero().transform.position,anchor)<.8f,"Actual natural retry returns safely to sole Brindle rest without repeated injury.");
            var reloaded=All<EnemyBase>().Single(e=>e.name==enemyName);Check((!reloaded.gameObject.activeInHierarchy||!reloaded.GetComponent<Collider2D>().bounds.Intersects(Hero().GetComponent<Collider2D>().bounds))&&Boss().Stage==BrindleDropCaptain.DuelStage.Waiting,"Trench cannot touch retained rest and unrelated duel remains unstarted.");
        }
        finally{Keys();PlayerData.PlayerDied-=ContactDeath;}
    }
    static IEnumerable<double> CombatTrail()
    {
        Devices();var guard=All<EnemyBase>().Single(e=>e.name=="West roof patrol");
        foreach(var z in All<EncounterActivationZone>())if(!z.name.Contains("West roof patrol"))z.gameObject.SetActive(false);
        foreach(var e in All<EnemyBase>())if(e!=guard&&!(e is BrindleDropCaptain))e.gameObject.SetActive(false);
        BestiaryProgress.Reset();yield return .7;Check(!guard.gameObject.activeInHierarchy,"Patrol dormant on arrival.");
        Place(-56f,2.74f);yield return .45;Check(guard.gameObject.activeInHierarchy,"Actual ordinary approach activates west patrol.");
        Place(Mathf.Clamp(guard.transform.position.x+3.2f,-60.8f,-53f),2.74f);Keys(Key.A);yield return .08;Keys();
        foreach(var w in Attack())yield return w;yield return .55;
        Check((guard==null||guard.hp<=0)&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==1,"Actual sword defeats patrol and records its species, not Brindle.");
        Check(BestiaryProgress.Defeated(BestiaryCatalog.BrindleRoofId)==0&&!Boss().Completed,"Patrol is independent of duel.");
    }
    static IEnumerable<double> EntryTrail()
    {
        Devices();Isolate();yield return .6;
        var door=All<RoomTransition>().Single(t=>t.sceneToLoad==Room);
        Place(-43.2f,2.74f);yield return .5;
        foreach(var w in RouteMove(-29.5f,2.74f,false))yield return w;
        foreach(var w in Press(false))yield return w;
        Check(SceneManager.GetActiveScene().name=="CastleMillAnnex","Actual roof entrance refuses before Millhand.");
        PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);
        foreach(var w in Press(true))yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Hero().transform.position.x<-77,"Actual scoped annex extension and separate doorway lead to safe roof arrival.");
        Isolate();foreach(var w in RouteMove(-83.8f,2.74f,false))yield return w;foreach(var w in Press(false))yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name=="CastleMillAnnex"&&Hero().isGrounded&&!PlayerData.HasInventoryItem(Return),"Independent actual retreat reaches annex without awarding an unrelated shortcut.");
    }
    static IEnumerable<double> LowerRoute()
    {
        Devices();Isolate();yield return .6;Place(-79.2f,2.74f);yield return .5;
        foreach(var p in new[]{(-72.3f,2.74f,false),(-69.3f,1.74f,false),(-67f,-.26f,false),(-63.5f,1.74f,true),(-60.5f,2.74f,true),(-49.5f,2.74f,false),(-20f,2.74f,false),(-8.9f,2.74f,false),(15.3f,2.74f,false),(17.2f,1.74f,false),(20f,-.26f,false),(23.2f,1.74f,true),(25.4f,2.74f,true),(37.8f,2.74f,false)})foreach(var w in RouteMove(p.Item1,p.Item2,p.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("east-mill-west")&&PlayerData.HasCollectedCoinPickup("east-mill-east"),"Actual contiguous lower flour route collects both trench reserves.");
        Check(Boss().Stage==BrindleDropCaptain.DuelStage.Waiting&&!Boss().Completed,"Travel alone has not started or won the spoken duel.");
        foreach(var w in Press(false))yield return w;Check(!PlayerData.HasInventoryItem(Return),"Reaching the far side does not bypass the duel, clue or Millhand return.");
    }
    static IEnumerable<double> HighRoute()
    {
        Devices();Isolate();yield return .6;Place(-57.7f,2.74f);yield return .5;
        var west=All<MovingPlatform2D>().Single(m=>m.name=="East Mill west flour hoist");var east=All<MovingPlatform2D>().Single(m=>m.name=="East Mill eastern recovery cage");
        foreach(var w in Until(()=>west.CurrentPosition.y<2.8f,24,"West passenger hoist reaches its actual low position"))yield return w;
        foreach(var w in Board(west))yield return w;float y0=Hero().transform.position.y;
        foreach(var w in Ride(west,19.1f,true))yield return w;Check(Hero().transform.position.y-y0>12,"Actual western hoist carries hero to rafters");
        foreach(var p in new[]{(-51.6f,21.74f,true),(-49.5f,21.74f,false),(-44.5f,23.74f,true),(-42.4f,23.74f,false),(-37.4f,25.74f,true),(-35.5f,25.74f,false),(-30.5f,27.74f,true),(-28.6f,27.74f,false),(-23.4f,29.74f,true),(-21.4f,29.74f,false),(-16.4f,31.74f,true),(-14.4f,31.74f,false),(-9.4f,33.74f,true),(-7.4f,33.74f,false),(-2.4f,35.74f,true),(-.4f,35.74f,false),(4.5f,37.74f,true),(6.6f,37.74f,false),(11.4f,39.74f,true),(13.6f,39.74f,false),(19f,41.74f,true)})foreach(var w in RouteMove(p.Item1,p.Item2,p.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("east-mill-upper")&&PlayerData.HasCollectedCoinPickup("east-mill-roof"),"Genuine distinct high rafter circuit earns both elevated reserves.");
        foreach(var p in new[]{(20.6f,41.74f,false),(26f,39.74f,true),(28.2f,39.74f,false),(33f,37.74f,true),(35.2f,37.74f,false),(40f,35.74f,true),(42.6f,35.74f,false),(44f,31.74f,false),(40f,27.74f,false),(35f,23.74f,false),(29.5f,21.74f,false)})foreach(var w in RouteMove(p.Item1,p.Item2,p.Item3))yield return w;
        foreach(var w in Until(()=>east.CurrentPosition.y>19.1f,24,"Eastern cage reaches actual upper berth"))yield return w;
        foreach(var w in Board(east))yield return w;y0=Hero().transform.position.y;
        foreach(var w in Ride(east,2.9f,false))yield return w;Check(y0-Hero().transform.position.y>12,"Actual eastern recovery cage carries hero down to floor");
        foreach(var w in RouteMove(29.2f,2.74f,true))yield return w;
        Check(!PlayerData.HasInventoryItem(Return)&&Boss().Stage==BrindleDropCaptain.DuelStage.Waiting,"High traversal cannot award the independent story return.");
    }
    static IEnumerable<double> RouteMove(float x,float y,bool jump)
    {
        double end=EditorApplication.timeSinceStartup+19;var start=Hero().transform.position;bool started=false;
        while(Mathf.Abs(Hero().transform.position.x-x)>.25f||(jump&&!started))
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual platform move timeout "+x+","+y);
            if(Mathf.Abs(Hero().transform.position.x-x)<.25f){Keys(Key.Space);started=true;yield return .15;break;}
            var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;
        }
        Keys();yield return Mathf.Abs(y-start.y)>8?2.7:1.1;var p=Hero().transform.position;
        Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual route landing "+p+" expected "+x+","+y);
    }
    static IEnumerable<double> Board(MovingPlatform2D deck)
    {
        double end=EditorApplication.timeSinceStartup+8;while(Mathf.Abs(Hero().transform.position.x-deck.CurrentPosition.x)>.25f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Board timeout "+deck.name);Keys(Hero().transform.position.x<deck.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}
        Keys();yield return 1;Check(Mathf.Abs(Hero().transform.position.x-deck.CurrentPosition.x)<1.5f&&Mathf.Abs(Hero().transform.position.y-deck.CurrentPosition.y-2.24f)<.95f,"Actual boarded "+deck.name);
    }
    static IEnumerable<double> Ride(MovingPlatform2D deck,float target,bool rising)
    {
        double end=EditorApplication.timeSinceStartup+28;while(rising?deck.CurrentPosition.y<target:deck.CurrentPosition.y>target){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Passenger ride timeout");var p=Hero().transform.position;var d=deck.CurrentPosition;Check(Mathf.Abs(p.x-d.x)<1.3f&&Mathf.Abs(p.y-d.y-2.24f)<.95f,"Actual continuous passenger alignment");yield return .25;}
    }
    static IEnumerable<double> SpeakBeat(BrindleDropCaptain boss,string beatId)
    {
        var actor=boss.conversationRoot.GetComponent<PersistentConversation>();var beat=ConversationCatalog.Get("brindle-roof-duel").beats.Single(b=>b.id==beatId);
        foreach(var w in Walk(boss.conversationRoot.transform.position.x))yield return w;
        foreach(var w in Press(false))yield return w;
        foreach(var line in beat.lines)
        {
            Check(actor.ActiveBeatId==beatId&&actor.ActiveLineId==line.id&&Panel()?.Q<Label>("ConversationLine")?.text==line.text&&Panel()?.Q<Label>("ConversationSpeaker")?.text==line.speaker,"Actual source duel line "+beatId+"/"+line.id);
            if(!string.IsNullOrEmpty(earnedShotDir)){Debug.Log("EARNED SOURCE DUEL "+line.speaker+": "+line.text);foreach(var w in EarnedCapture("Duel-"+beatId+"-"+line.id))yield return w;}
            foreach(var w in Press(false))yield return w;
        }
    }
    public static IEnumerable<double> EarnedDuelAndMiller(Keyboard actualKeyboard,Gamepad actualPad,string root,string shots)
    {
        Check(run==null&&root==SessionState.GetString("BreakfastWar.QA.SaveRoot","")&&root==PlayerSaveSystem.SaveDirectoryPath&&
            System.IO.Path.GetFileName(root).StartsWith("BreakfastWar-Draft3EarnedAcreQA-",StringComparison.Ordinal)&&PlayerSaveSystem.ActiveSlotNumber==1&&
            SceneManager.GetActiveScene().name==Room&&Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Acre)&&
            Hero().CanWallJump&&Hero().CanDash&&!Hero().CanDoubleJump&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName)&&
            BestiaryProgress.Defeated(BestiaryCatalog.BrindleRoofId)==0,"Exact actual earned East Mill checkpoint, all enemies live, no fixture grants or reset.");
        var oldKb=kb;var oldPad=pad;kb=actualKeyboard;pad=actualPad;earnedShotDir=shots;
        try{foreach(var w in DuelTrail(true,true))yield return w;}
        finally{earnedShotDir=null;kb=oldKb;pad=oldPad;}
    }
    static string earnedShotDir;
    static IEnumerable<double> EarnedCapture(string name)
    {
        if(string.IsNullOrEmpty(earnedShotDir))yield break;
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(earnedShotDir,name+".png"));yield return .12;
    }

    static IEnumerable<double> DuelTrail(bool strict=false,bool earned=false)
    {
        if(!earned){Devices();Isolate();BestiaryProgress.Reset();}
        if(strict&&!earned)
        {
            // Isolated prerequisite fixture only. Brindle, glove, wrapper, and watch are all actually earned via input.
            Check(!PlayerSaveSystem.HasActiveSlot,"Strict focused duel fixture has no active save.");
            PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.RouteFlag);
            PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Contract);
            PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Acre);
            PlayerData.TryGrantUniqueInventoryItem(PlayerData.WallJumpPickupItemName);
            PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);
            Check(!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName)&&!All<Draft3MillerPresence>().Single().actor.activeSelf,"Fixture starts before duel and glove.");
        }
        if(!earned)Place(-49.5f,2.74f);yield return .65;
        var boss=Boss();Check(boss.Stage==BrindleDropCaptain.DuelStage.Waiting&&!boss.Completed&&!boss.westGate.activeSelf&&!boss.eastGate.activeSelf,"Fresh captain waits for spoken intro.");
        var anchor=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(anchor);Check(anchor.hasCheckpointRespawnPosition&&Mathf.Abs(anchor.checkpointRespawnPosition.x+49.5f)<.6f,"Actual retry beacon touched.");
        foreach(var w in SpeakBeat(boss,"first-chalk"))yield return w;
        foreach(var w in Until(()=>boss.Stage==BrindleDropCaptain.DuelStage.Chalk,5,"Actual intro completes and arena starts."))yield return w;
        Check(boss.westGate.activeInHierarchy&&boss.eastGate.activeInHierarchy&&boss.chalkTile.hp==1&&!boss.Completed,"Real sealed chalk arena before impact.");
        if(earned)foreach(var w in EarnedCapture("Actual-Chalk-Warning"))yield return w;
        float original=boss.MarkX;int originalEnergy=PlayerData.Energy;foreach(var w in Walk(original-2.2f))yield return w;Keys(Key.D);float faceBy=Time.time+.04f;while(Time.time<faceBy)yield return .012;Keys();Check(boss.Stage==BrindleDropCaptain.DuelStage.Chalk&&boss.chalkTile.hp==1,"Chalk remains physically strikeable when real sword input begins.");foreach(var w in Attack())yield return w;
        Check(boss.MarkShifted&&boss.chalkTile.hp==0&&Mathf.Abs(original-boss.MarkX)>1,"Actual sword strike moved chalk before lock.");if(earned)foreach(var w in EarnedCapture("Actual-Chalk-Moved"))yield return w;Check(PlayerData.Energy==originalEnergy&&BestiaryProgress.Defeated(BestiaryCatalog.BrindleRoofId)==0,"Environmental chalk movement yields neither energy nor enemy defeat.");
        float locked=boss.MarkX;int health=PlayerData.HP;foreach(var w in Until(()=>boss.Stage==BrindleDropCaptain.DuelStage.Exposed,7,"First committed mark lands and exposes captain"))yield return w;
        Check(Mathf.Abs(boss.MarkX-locked)<.02f&&PlayerData.HP==health,"Locked landing never retargets dodging hero.");
        // Two deliberately bounded one-heart death fixtures; the fatal damage
        // itself comes only from the actual committed drop, not a direct KO.
        if(!earned)for(int attempt=2;attempt<=3;attempt++)
        {
            PlayerData.RemoveHP(PlayerData.HP-1);Check(PlayerData.HP==1,"Isolated fatal landing fixture starts at one heart.");
            foreach(var w in Until(()=>boss.Stage==BrindleDropCaptain.DuelStage.Chalk,10,"Next real chalk warning.") )yield return w;
            // The captain marks the actual current position at each warning.
            Keys();foreach(var w in Until(()=>boss.Attempt==attempt&&boss.Stage==BrindleDropCaptain.DuelStage.Waiting,11,"Real stationary marked landing causes death and retry."))yield return w;
            yield return 3.5;boss=Boss();Isolate();Check(PlayerData.HP==PlayerData.MaxHP&&!boss.Completed&&boss.hp==boss.InitialDuelStrikes&&BestiaryProgress.Defeated(BestiaryCatalog.BrindleRoofId)==0,"Death restores actual retry state, no reward or count.");
            if(attempt==3)Check(PlayerData.HasTriggeredDiscoverableVisibility("brindle-attempt-3-fatal")&&!PlayerData.HasTriggeredDiscoverableVisibility("brindle-attempt-3-other"),"Third greeting records actual fatal drop, not an invented cause.");
            foreach(var w in SpeakBeat(boss,attempt==2?"second-attempt":"third-attempt-drop"))yield return w;
        }
        int hits=0;bool enraged=false,twoDrops=false;
        while(!boss.Completed)
        {
            if(earned)Check(!Hero().isDead&&PlayerData.HP>0,"Actual earned Brindle fight is still alive; no artificial retries.");
            if(boss.Stage==BrindleDropCaptain.DuelStage.Exposed)foreach(var w in Until(()=>boss.Stage!=BrindleDropCaptain.DuelStage.Exposed,7,"Open window expires before next measured cycle"))yield return w;
            foreach(var w in Until(()=>boss.Stage==BrindleDropCaptain.DuelStage.Chalk,8,"Next actual warning"))yield return w;
            while(boss.Stage!=BrindleDropCaptain.DuelStage.Exposed)
            {
                if(boss.Stage==BrindleDropCaptain.DuelStage.Chalk)
                {
                    float mark=boss.MarkX;float escape=mark<((boss.left+boss.right)*.5f)?mark+5:mark-5;
                    foreach(var w in Walk(escape))yield return w;
                    Check(Mathf.Abs(Hero().transform.position.x-mark)>boss.impactHalfWidth,"Actual movement cleared committed landing square.");
                    foreach(var w in Until(()=>boss.Stage==BrindleDropCaptain.DuelStage.Exposed||(boss.Stage==BrindleDropCaptain.DuelStage.Chalk&&Mathf.Abs(boss.MarkX-mark)>1),7,"Actual committed drop ends or starts separate next mark"))yield return w;
                }
                else yield return .04;
            }
            if(boss.Enraged){enraged=true;twoDrops|=boss.DropsThisCycle==2;}
            float side=Hero().transform.position.x<boss.transform.position.x?-1:1;float target=Mathf.Clamp(boss.transform.position.x+side*3f,boss.left+1.5f,boss.right-1.5f);
            foreach(var w in Walk(target))yield return w;Keys(side<0?Key.D:Key.A);yield return .08;Keys();
            if(boss.Stage!=BrindleDropCaptain.DuelStage.Exposed)continue;
            int before=boss.hp;foreach(var w in Attack())yield return w;Check(boss.hp<before,"Actual sword accepts hit only when guard is open.");hits+=before-boss.hp;
        }
        Check(enraged&&twoDrops&&hits==boss.InitialDuelStrikes&&boss.Stage==BrindleDropCaptain.DuelStage.Yielded&&boss.VisiblePips==1&&boss.gameObject.activeInHierarchy&&!boss.westGate.activeSelf&&!boss.eastGate.activeSelf,"Actual both-phase duel yields alive at one visible pip, gates open.");
        Check(PlayerData.HasInventoryItem(BrindleDropCaptain.DuelItem)&&BestiaryProgress.Defeated(BestiaryCatalog.BrindleRoofId)==1&&!PlayerData.HasInventoryItem(Return),"Actual victory earns unique duel state and exact Bestiary count, no unrelated return.");
        if(earned)foreach(var w in EarnedCapture("Actual-Brindle-Yield"))yield return w;
        foreach(var w in SpeakBeat(boss,"yield"))yield return w;
        if(!strict){Check(All<BrindleRoofWatchState>().Single().WatchAvailable,"Actual source yield lines expose distinct watch prop.");yield break;}
        var state=All<BrindleRoofWatchState>().Single();
        var presence=All<Draft3MillerPresence>().Single();
        yield return .35;
        Check(presence.actor.activeSelf&&!state.WatchAvailable&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"Real duel and source yield exposes Bess, not watch or glove prematurely.");
        foreach(var w in Walk(presence.actor.transform.position.x))yield return w;
        int conversationHP=PlayerData.HP;var actor=presence.actor.GetComponent<PersistentConversation>();var track=ConversationCatalog.Get(Draft3StoryRoute.MillerTrack);
        foreach(var beat in track.beats)
        {
            foreach(var w in Press(false))yield return w;
            foreach(var line in beat.lines)
            {
                Check(actor.ActiveBeatId==beat.id&&actor.ActiveLineId==line.id&&Panel()?.Q<Label>("ConversationLine")?.text==line.text&&Panel()?.Q<Label>("ConversationSpeaker")?.text==line.speaker,"Actual Draft 3 mill line "+beat.id+"/"+line.id);
                var staging=presence.actor.GetComponent<Draft3MillerStaging>();
                Check(staging!=null,"Physical original mill staging attached.");
                if(earned&&beat.id=="millhand"&&line.id=="01"){yield return .95;foreach(var w in EarnedCapture("Actual-Portal-Injured-Company"))yield return w;}
                if(earned&&beat.id=="millhand"&&line.id=="03"){yield return .42;foreach(var w in EarnedCapture("Actual-Hob-Tumbles"))yield return w;}
                if(earned&&beat.id=="wrapper"&&line.id=="03"){yield return .32;foreach(var w in EarnedCapture("Actual-Wall-Rap"))yield return w;}
                foreach(var w in Until(()=>staging.CanAdvance(beat.id,line.id),5,"Actual scenic action presentation "+beat.id+"/"+line.id))yield return w;
                if(beat.id=="millhand"&&line.id=="02")Check(staging.MenThrough==12&&staging.WhistleWaves==3,"Twelve scenic figures processed through portal; three visible whistle ripples.");
                if(beat.id=="millhand"&&line.id=="03")Check(staging.HatchOpened,"Actual scenic hatch opens and Hob tumbles.");
                if(beat.id=="millhand"&&line.id=="06")Check(staging.HobAtBelt,"Actual scenic Hob reaches belt.");
                if(beat.id=="millhand"&&line.id=="07")Check(staging.GloveOffered&&staging.CaptainDeparted,"Actual scenic captain vanishes and brass glove offered.");
                if(beat.id=="wrapper"&&line.id=="01")Check(staging.WrapperShown,"Actual two-hole wrapper prop shown.");
                if(beat.id=="wrapper"&&line.id=="03")Check(staging.SecondEngineAnswered&&staging.EngineStopped,"Actual larger answering engine and wall rap stops scenic rotation.");
                if(beat.id=="wrapper"&&line.id=="08")Check(staging.GloveWiped,"Actual scenic glove wipe.");
                if(earned){Debug.Log("EARNED SOURCE MILL "+line.speaker+": "+line.text);foreach(var w in EarnedCapture("Miller-"+beat.id+"-"+line.id))yield return w;}
                Check(PlayerData.HP==conversationHP,"Miller conversation remains naturally safe, no patrol contact.");
                Check(!state.WatchAvailable,"Watch cannot precede wrapper completion.");
                if(beat.id=="millhand")Check(!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"Millhand not awarded before final source line.");
                foreach(var w in Press(false))yield return w;
            }
            Check(ConversationProgress.IsComplete(track,beat),"Actual source beat completed "+beat.id);
            Check(PlayerData.GetInventoryItemCount(MillhandPullSwitch.AbilityItemName)==1,"Exactly one glove after actual farewell instruction.");
        }
        yield return .35;
        Check(StoryJournal.IsRecorded("miller-wrapper-packing")&&state.WatchAvailable&&state.watchProp.activeSelf,"Wrapper clue and separate watch unlocked in correct order.");
        if(earned)yield break;
        foreach(var w in Walk(state.watchConversation.transform.position.x))yield return w;
        foreach(var w in Press(false))yield return w;
        var watchActor=state.watchConversation.GetComponent<PersistentConversation>();
        var watchBeat=ConversationCatalog.Get("brindle-roof-watch").beats.Single();int count=0;
        while(watchActor.ActiveLineId!=null)
        {
            var line=watchBeat.lines.Single(l=>l.id==watchActor.ActiveLineId);
            Check(Panel()?.Q<Label>("ConversationLine")?.text==line.text&&Panel()?.Q<Label>("ConversationSpeaker")?.text==line.speaker,"Actual Draft 3 watch line "+line.id);
            var staged=state.watchConversation.GetComponent<Draft3WatchStaging>();if(staged!=null)foreach(var w in Until(()=>staged.CanAdvance(watchBeat.id,line.id),5,"Actual watch scenic action"))yield return w;
            foreach(var w in Press(count%2==0))yield return w;
            if(++count>20)throw new InvalidOperationException("Draft 3 watch did not finish.");
        }
        Check(state.ReturnedWatch&&StoryJournal.IsRecorded("brindle-watch-timetable")&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Watch),"Actual watch choice persists and opens Collector.");
        var data=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));
        PlayerData.ApplySaveData(data);
        Check(Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Glove)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Wrapper)&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Watch)&&PlayerData.GetInventoryItemCount(MillhandPullSwitch.AbilityItemName)==1,"Strict route and all real earned scene outcomes survive isolated JSON.");

    }
    public static IEnumerable<double> EarnedWatchChoice(Keyboard actualKeyboard,Gamepad actualPad,string root,string shots,bool copy)
    {
        Check(run==null&&root==SessionState.GetString("BreakfastWar.QA.SaveRoot","")&&root==PlayerSaveSystem.SaveDirectoryPath&&System.IO.Path.GetFileName(root).StartsWith("BreakfastWar-Draft3EarnedAcreQA-",StringComparison.Ordinal)&&PlayerSaveSystem.ActiveSlotNumber==1&&SceneManager.GetActiveScene().name==Room&&Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Wrapper)&&!PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Watch),"Actual earned watch checkpoint, no fixture grants or teleports.");
        var oldKb=kb;var oldPad=pad;kb=actualKeyboard;pad=actualPad;earnedShotDir=shots;
        try
        {
            var state=All<BrindleRoofWatchState>().Single();Check(state.WatchAvailable&&state.watchProp.activeInHierarchy&&Boss().Completed,"Genuinely earned watch is present beside flour hatch.");
            int hp=PlayerData.HP;foreach(var w in Walk(state.watchConversation.transform.position.x))yield return w;
            foreach(var w in Press(false))yield return w;var actor=state.watchConversation.GetComponent<PersistentConversation>();var beat=ConversationCatalog.Get("brindle-roof-watch").beats.Single();var observed=new List<string>();
            var staging=state.watchConversation.GetComponent<Draft3WatchStaging>();Check(staging!=null,"Actual original watch scene staging attached.");
            while(actor.ActiveLineId!=null)
            {
                var line=beat.lines.Single(l=>l.id==actor.ActiveLineId);observed.Add(line.id);
                Check(Panel()?.Q<Label>("ConversationLine")?.text==line.text&&Panel()?.Q<Label>("ConversationSpeaker")?.text==line.speaker&&!state.ReturnedWatch,"Actual exact earned watch dialogue "+line.id);
                foreach(var w in Until(()=>staging.CanAdvance(beat.id,line.id),5,"Actual watch physical action "+line.id))yield return w;
                if(line.id=="01")Check(staging.PortalVisible,"Eye-level portal and original captain head visible.");
                if(line.id=="02")Check(staging.TimetableVisible,"Physical opened timetable and clock shown.");
                if(line.id=="07")Check(staging.HelmetTurned,"Actual courtesy helmet turn.");
                if(line.id=="08")Check(staging.RubbingShown,"Actual rubbing branch displays two columns.");
                if(line.id=="11")Check(staging.WatchWound,"Visible watch winding.");
                if(line.id=="16")Check(staging.ReportRuled,"Visible report ruling.");
                if(line.choices!=null&&line.choices.Length>0&&copy){Keys(Key.Tab);yield return .25;Keys();yield return .15;Check(actor.ActiveChoiceIndex==1,"Actual Tab selects Take a rubbing first.");}
                if(line.choices!=null&&line.choices.Length>0&&!copy)Check(actor.ActiveChoiceIndex==0,"Actual explicit Hand it back choice.");
                Debug.Log("EARNED SOURCE WATCH "+line.speaker+": "+line.text);
                foreach(var w in EarnedCapture("Watch-"+(copy?"rubbing":"courtesy")+"-"+line.id))yield return w;
                Check(PlayerData.HP==hp,"Actual watch scene remains naturally safe.");
                foreach(var w in Press(observed.Count%2==0))yield return w;if(observed.Count>20)throw new InvalidOperationException("Earned watch dialogue did not finish.");
            }
            Check(observed.SequenceEqual(copy?new[]{"01","02","03","04","08","09","10","11","12","13","14","15","16"}:new[]{"01","02","03","04","05","06","07","11","12","13","14","15","16"}),"Actual watch only selected source branch and shared lines in order.");
            Check(state.ReturnedWatch&&StoryJournal.IsRecorded("brindle-watch-timetable")&&PlayerData.HasTriggeredDiscoverableVisibility(copy?BrindleRoofWatchState.Copy:BrindleRoofWatchState.Courtesy)&&!PlayerData.HasTriggeredDiscoverableVisibility(copy?BrindleRoofWatchState.Courtesy:BrindleRoofWatchState.Copy),"Actual chosen watch route and durable evidence.");
            yield return 1;Check(!state.watchProp.activeSelf&&!state.watchConversation.activeSelf&&Boss().art.color.a<.03f,"Actual portal, captain and watch dismissed after exchange.");
        }
        finally{earnedShotDir=null;kb=oldKb;pad=oldPad;}
    }
    static IEnumerable<double> WatchTrail(bool copy)
    {
        Devices();Isolate();PlayerData.TryGrantUniqueInventoryItem(BrindleDropCaptain.DuelItem);PlayerData.MarkGauntletCompleted(new[]{BrindleDropCaptain.CompletionKey});PlayerData.MarkDiscoverableVisibilityTriggered("brindle-roof-yield-heard");SceneManager.LoadScene(Room);yield return 2.2;Isolate();
        var state=All<BrindleRoofWatchState>().Single();Check(state.WatchAvailable&&state.watchProp.activeInHierarchy&&Boss().Stage==BrindleDropCaptain.DuelStage.Yielded,"Independent saved victory fixture shows actual original watch and live yielded actor.");
        Place(state.watchConversation.transform.position.x,2.74f);yield return .45;foreach(var w in Press(false))yield return w;var actor=state.watchConversation.GetComponent<PersistentConversation>();var beat=ConversationCatalog.Get("brindle-roof-watch").beats.Single();int lines=0;
        while(actor.ActiveLineId!=null)
        {
            var line=beat.lines.Single(l=>l.id==actor.ActiveLineId);Check(Panel()?.Q<Label>("ConversationLine")?.text==line.text&&Panel()?.Q<Label>("ConversationSpeaker")?.text==line.speaker&&!state.ReturnedWatch,"Actual exact watch dialogue "+line.id);
            if(line.choices!=null&&line.choices.Length>0&&copy){Keys(Key.Tab);yield return .25;Keys();yield return .15;Check(actor.ActiveChoiceIndex==1,"Actual Tab selects Take a rubbing first.");}
            if(line.choices!=null&&line.choices.Length>0&&!copy)Check(actor.ActiveChoiceIndex==0,"Actual default explicit Hand it back choice.");
            foreach(var w in Press(lines%2==0))yield return w;lines++;if(lines>20)throw new InvalidOperationException("Watch dialogue did not finish.");
        }
        Check(state.ReturnedWatch&&StoryJournal.IsRecorded("brindle-watch-timetable")&&PlayerData.HasTriggeredDiscoverableVisibility(copy?BrindleRoofWatchState.Copy:BrindleRoofWatchState.Courtesy)&&!PlayerData.HasTriggeredDiscoverableVisibility(copy?BrindleRoofWatchState.Courtesy:BrindleRoofWatchState.Copy),"Actual chosen route records only its durable disposition and watch evidence.");
        yield return 1;Check(!state.watchProp.activeSelf&&!Boss().art.enabled,"Actual completed exchange dismisses original watch and captain, not a killed corpse.");
        Place(38f,2.74f);yield return .45;foreach(var w in Press(false))yield return w;Check(!PlayerData.HasInventoryItem(Return),"Roof latch refuses without already earned Millhand.");
        PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);foreach(var w in Press(true))yield return w;Check(PlayerData.HasInventoryItem(Return),"Actual independent roof latch grants reciprocal return.");
        foreach(var w in Walk(44))yield return w;foreach(var w in Press(false))yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Battlements&&Hero().isGrounded,"Actual Battlements exit lands on untouched lower floor.");
        Isolate();foreach(var w in Walk(37.4f))yield return w;foreach(var w in Press(true))yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Actual reciprocal roof entry.");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(PlayerData.HasInventoryItem(Return)&&PlayerData.HasInventoryItem(BrindleDropCaptain.DuelItem)&&StoryJournal.IsRecorded("brindle-watch-timetable"),"Actual choice, duel and separate passage persist in isolated JSON.");
    }
    static IEnumerable<double> Walk(float x){double end=EditorApplication.timeSinceStartup+14;while(Mathf.Abs(Hero().transform.position.x-x)>.25f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual walk timeout to "+x);Keys(Hero().transform.position.x<x?Key.D:Key.A);InputSystem.Update();yield return .02;}Keys();InputSystem.Update();yield return .10;if(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-x)>=.9f&&Mathf.Abs(Hero().transform.position.x-x)<2.1f){double settle=EditorApplication.timeSinceStartup+2;while(Mathf.Abs(Hero().transform.position.x-x)>.30f){if(EditorApplication.timeSinceStartup>settle)throw new InvalidOperationException("Actual same-platform corrective motion timeout");Keys(Hero().transform.position.x<x?Key.D:Key.A);InputSystem.Update();yield return .02;}Keys();InputSystem.Update();yield return .10;}Check(Mathf.Abs(Hero().transform.position.x-x)<.9f,"Actual walk reaches "+x);}
    static IEnumerable<double> Press(bool controller){if(controller){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));yield return .25;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .22;}else{Keys(Key.E);yield return .25;Keys();yield return .22;}}
    static readonly System.Reflection.FieldInfo AttackFlag=typeof(JonCharacterController).GetField("isAttacking",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static bool ActualAttack()=>AttackFlag!=null&&(bool)AttackFlag.GetValue(Hero());
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();double end=EditorApplication.timeSinceStartup+3;while(!ActualAttack()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual sword action did not begin");yield return .012;}InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();while(ActualAttack()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual sword action did not recover");yield return .012;}}
    static IEnumerable<double> Until(Func<bool> c,double timeout,string label){double end=EditorApplication.timeSinceStartup+timeout;while(!c()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timeout");yield return .035;}Check(true,label);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())if(!(e is BrindleDropCaptain))e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var r=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);r.position=h.transform.position;r.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool v,string msg){if(!v)throw new InvalidOperationException(msg);Debug.Log("East Mill QA: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif




