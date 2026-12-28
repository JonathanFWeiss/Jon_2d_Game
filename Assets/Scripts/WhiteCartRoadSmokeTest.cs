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

public static class WhiteCartRoadSmokeTest
{
    const string Road="GarrisonWhiteCartRoad",Acre="GarrisonQuietAcre",Depot="Castle9",Open="WhiteCartRoadOpen",Return="WhiteCartRoadReturn";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static bool MapHasRoad()=>WorldRegionCatalog.GetRegionGraph(SceneMapDataLoader.Load(),"Donut Garrison").GetReachableSceneNames().Contains(Road);
    [MenuItem("Tools/Adventure QA/Smoke Test Draft 3 Civil Interval Courtesy")]
    static void CivilCourtesy()=>Begin(Acre,"DRAFT 3 CIVIL COURTESY",LowerTrail(true,false));
    [MenuItem("Tools/Adventure QA/Smoke Test Draft 3 Civil Interval Copy")]
    static void CivilCopy()=>Begin(Acre,"DRAFT 3 CIVIL COPY",LowerTrail(true,true));
    [MenuItem("Tools/Adventure QA/Smoke Test White Cart Road Entry and Lower Route")]
    static void Lower()=>Begin(Acre,"ENTRY LOWER RETURN",LowerTrail());
    [MenuItem("Tools/Adventure QA/Smoke Test White Cart Paired Decks and Gallery")]
    static void Paired()=>Begin(Road,"PAIRED GALLERY",PairedTrail());
    [MenuItem("Tools/Adventure QA/Smoke Test White Cart Local Sword Combat")]
    static void Combat()=>Begin(Road,"LOCAL COMBAT",CombatTrail());
    [MenuItem("Tools/Adventure QA/Smoke Test White Cart West Trench Safe Rest")]
    static void WestRest()=>Begin(Road,"WEST TRENCH REST",TrenchRestSafety(true));
    [MenuItem("Tools/Adventure QA/Smoke Test White Cart East Trench Safe Rest")]
    static void EastRest()=>Begin(Road,"EAST TRENCH REST",TrenchRestSafety(false));
    static void Begin(string scene,string mode,IEnumerable<double> routine){if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=scene){Debug.LogWarning("Start isolated "+scene+" with no active slot.");return;}test=mode;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+480;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("WHITE CART "+test+" SMOKE TEST PASSED");}catch(Exception e){Debug.LogError("WHITE CART "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("White Cart QA keyboard");pad=InputSystem.AddDevice<Gamepad>("White Cart QA controller");}
    static int contactDeaths;
    static void CountDeath(){contactDeaths++;}
    static IEnumerable<double> TrenchRestSafety(bool west)
    {
        // Direct fixture at the proposed safe bank, with every encounter enabled.
        // All following movement, damage, checkpoint trigger and respawn are real.
        Devices();float bank=west?-71.6f:-10.6f,inside=west?-65f:-3f;
        string enemyName=west?"West cart trench crawlers":"East cart trench crawlers";
        string restName=west?"First trench recovery":"Second trench recovery";
        var cp=All<Checkpoint>().Single(CampaignCheckpointAudit.Enabled);var anchor=cp.FixedRespawnAnchor.position;
        Check(cp.RestoresHealth&&cp.name=="Arrival rest","Only the accepted entry rest remains.");
        yield return .7;Place(anchor.x,anchor.y);yield return .8;var stored=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(stored);
        Check(stored.hasCheckpointRespawnPosition&&stored.checkpointRespawnSceneName==Road&&Vector2.Distance(stored.checkpointRespawnPosition,anchor)<.1f,"Actual entry checkpoint records its fixed anchor.");
        Place(bank,2.74f);yield return .8;GameMaster.WriteCheckpointSaveData(stored);
        Check(Vector2.Distance(stored.checkpointRespawnPosition,anchor)<.1f&&!All<Checkpoint>().Any(c=>c.name==restName&&CampaignCheckpointAudit.Enabled(c)),"Retired trench bank cannot overwrite checkpoint.");
        Keys();yield return 2.5;var patrol=All<EnemyBase>().Single(e=>e.name==enemyName);var body=patrol.GetComponent<Collider2D>();Check(Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP&&Vector2.Distance(Hero().transform.position,new Vector2(bank,2.74f))<.8f,"Actual bank stays grounded and full health with encounters enabled for 2.5 seconds.");Check(!patrol.gameObject.activeInHierarchy||!body.bounds.Intersects(Hero().GetComponent<Collider2D>().bounds),"The prewarmed trench patrol does not overlap the grounded player.");
        int damage=0,previous=PlayerData.HP;contactDeaths=0;PlayerData.PlayerDied+=CountDeath;
        try
        {
            double end=EditorApplication.timeSinceStartup+40;
            while(contactDeaths==0)
            {
                if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual hostile contact did not cause death from the bank.");
                var hero=Hero();var enemy=All<EnemyBase>().Single(e=>e.name==enemyName);float x=enemy.gameObject.activeInHierarchy?enemy.transform.position.x:inside;
                if(hero.isGettingHit||Mathf.Abs(hero.transform.position.x-x)<.2f)Keys();else Keys(hero.transform.position.x<x?Key.D:Key.A);
                yield return .035;int hp=PlayerData.HP;if(hp<previous)damage+=previous-hp;previous=hp;
            }
            Keys();Check(damage>=3,"Actual contact depletes all three hearts without direct damage or kill injection.");
            int handle=SceneManager.GetActiveScene().handle;end=EditorApplication.timeSinceStartup+15;
            while(SceneManager.GetActiveScene().handle==handle||Hero()==null||Hero().isDead||PlayerData.HP<=0){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual death did not reload room.");yield return .035;}
            yield return 2;Check(SceneManager.GetActiveScene().name==Road&&contactDeaths==1&&Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP&&Vector2.Distance(Hero().transform.position,anchor)<.8f,"Natural room retry returns to sole entry rest without repeated injury.");
            var reloaded=All<EnemyBase>().Single(e=>e.name==enemyName);Check(!reloaded.gameObject.activeInHierarchy||!reloaded.GetComponent<Collider2D>().bounds.Intersects(Hero().GetComponent<Collider2D>().bounds),"Reloaded prewarmed trench patrol cannot immediately touch the protected bank.");
        }
        finally{Keys();PlayerData.PlayerDied-=CountDeath;}
    }
    static IEnumerable<double> LowerTrail(bool strict=false,bool copy=false)
    {
        Devices();Isolate();if(strict)PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.RouteFlag);yield return .5;
        var story=All<CleanPlateScene>().Single();var hiddenDoor=All<RoomTransition>().Single(t=>t.sceneToLoad==Road);
        Check(MarginLensReveal.IsHiddenScene(Road)&&MarginLensReveal.IsHiddenRoute(Open)&&!story.RingExposed&&!MapHasRoad()&&hiddenDoor.GetComponent<RoomDoorVisual>().RenderedHidden,"Unseen road, actual regional map, doorway art and ring are hidden on a first visit.");
        hiddenDoor.ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Acre,"Hidden locked route cannot bypass original story even through direct transition.");
        Place(-65.1f,2.74f);yield return .4;foreach(var w in Interact(false))yield return w;Check(!PlayerData.HasInventoryItem(Open),"Ordinary interaction cannot reveal road without story.");
        // Independent fixture restores only the already tested original Pip,
        // Millhand and Collector completion, never the new route token.
        PlayerData.MarkDiscoverableVisibilityTriggered(CleanPlateScene.PipComplete);PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);
        PlayerData.MarkDiscoverableVisibilityTriggered(CleanPlateScene.CompleteFlag);StoryJournal.Record("clean-plate-under-road");yield return 3;
        Check(story.RingExposed&&MarginLensReveal.IsHiddenScene(Road),"Collector completion exposes ring but does not award or reveal door.");
        if(strict)
        {
            foreach(string flag in new[]{Draft3StoryRoute.Contract,Draft3StoryRoute.Acre,Draft3StoryRoute.Yield,Draft3StoryRoute.Glove,Draft3StoryRoute.Wrapper,Draft3StoryRoute.Watch,copy?BrindleRoofWatchState.Copy:BrindleRoofWatchState.Courtesy})PlayerData.MarkDiscoverableVisibilityTriggered(flag);
            foreach(string item in new[]{PlayerData.WallJumpPickupItemName,PlayerData.DashPickupItemName,BrindleDropCaptain.DuelItem})PlayerData.TryGrantUniqueInventoryItem(item);
            foreach(var w in Interact(false))yield return w;
            Check(!PlayerData.HasInventoryItem(Open)&&hiddenDoor.RouteLocked,"Exposed ring cannot be pulled until actual second wage prerequisite.");
            // Prior wage tested independently. Seed only preexisting story prerequisites.
            PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Wage);PlayerData.TryGrantUniqueInventoryItem("JulianGraveWarrant");
        }
        foreach(var w in Interact(true))yield return w;
        Check(PlayerData.HasInventoryItem(Open)&&!MarginLensReveal.IsHiddenScene(Road)&&MapHasRoad()&&!hiddenDoor.GetComponent<RoomDoorVisual>().RenderedHidden&&SceneManager.GetActiveScene().name==Acre,"Actual ring reveals the regional map and distinct doorway without automatically transporting player.");
        foreach(var w in Move(-61.3f,2.74f,false))yield return w;foreach(var w in Interact(false))yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Road&&Hero().isGrounded&&Hero().transform.position.x<-77,"Actual safe arrival from hidden road.");
        Check(All<EncounterActivationZone>().Length==11&&All<EnemyBase>().Any(e=>e.gameObject.activeInHierarchy)&&All<EnemyBase>().Any(e=>!e.gameObject.activeInHierarchy),"Eleven actual encounter bands: near enemies prewarm and distant encounters remain dormant.");Keys();yield return 2.5;Check(Hero().isGrounded&&Hero().transform.position.x<-77&&PlayerData.HP==PlayerData.MaxHP,"Actual fresh arrival remains safe with prewarmed encounters for an additional 2.5 seconds.");
        Isolate();
        if(strict)
        {
            var stage=All<Draft3CivilInterval>().Single();var actor=stage.cast.GetComponent<PersistentConversation>();var scenic=stage.cast.GetComponent<Draft3CivilScenicActions>();Check(scenic!=null,"Civil scenic acting installed.");
            var track=ConversationCatalog.Get(Draft3CivilInterval.Track);var first=track.beats[0];var second=track.beats[1];
            string shots=System.IO.Path.Combine("Docs","Draft3CivilScenicIsolated-"+(copy?"Copy-":"Courtesy-")+DateTime.Now.ToString("yyyyMMdd-HHmmss"));System.IO.Directory.CreateDirectory(shots);Debug.Log("Civil scenic isolated captures: "+shots);
            var door=All<RoomTransition>().Single(t=>t.sceneToLoad==Depot);
            Check(stage.gameObject.activeInHierarchy&&door.RouteLocked&&!stage.Lowered&&!stage.grateCollider.enabled,"Actual new fork scene appears without premature physical gate/reward.");
            foreach(var w in Move(-73f,2.74f,false))yield return w;
            foreach(var w in Interact(false))yield return w;
            foreach(var line in first.lines)
            {
                var panel=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<VisualElement>("ConversationPanel");
                Check(actor.ActiveBeatId==first.id&&actor.ActiveLineId==line.id&&panel.Q<Label>("ConversationSpeaker").text==line.speaker&&panel.Q<Label>("ConversationLine").text==line.text,"Actual exact civil interval "+first.id+"/"+line.id);
                Check(!stage.Lowered&&door.RouteLocked,"No premature hinge or onward door.");
                foreach(var w in Until(()=>scenic.CanAdvance(actor.ActiveBeatId,actor.ActiveLineId),5,"Actual source scenic action complete"))yield return w;
                ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(shots,"Civil-"+first.id+"-"+line.id+".png"));yield return .12;
                if(line.id=="01")Check(scenic.ReachedWeapons,"Actual paired weapons");if(line.id=="05")Check(scenic.OfferedHand,"Actual offered hand");if(line.id=="06")Check(scenic.WarrantTaken,"Actual scenic warrant taken");if(line.id=="10")Check(scenic.ReceiptSlid,"Actual receipt slide");if(line.id=="12")Check(scenic.ReceiptFolded,"Actual receipt folded");
                foreach(var w in Interact(false))yield return w;
                if(line.id=="05"){yield return .7;Check(stage.grateCollider.enabled&&stage.warrant.activeSelf,"Actual taken hand drops solid grate behind player and shows held warrant.");}
                if(line.id=="09")Check(stage.receipt.activeSelf,"Actual guard's receipt appears.");
                if(line.id=="12")Check(!stage.guard.activeSelf,"Actual portal cue removes guard from scene.");
            }
            Check(PlayerData.HasTriggeredDiscoverableVisibility(Draft3CivilInterval.HingeReady)&&!PlayerData.HasInventoryItem(Draft3CivilInterval.HingeItem),"Actual final line asks for separately operated hinge.");
            foreach(var w in Move(-73.1f,2.74f,false))yield return w;
            foreach(var w in Interact(true))yield return w;
            foreach(var w in Until(()=>stage.Lowered,5,"Actual Millhand input fully lowers grate before awarding passage state."))yield return w;
            Check(stage.grateCollider.enabled&&stage.grateCollider.usedByEffector&&Mathf.Abs(Mathf.DeltaAngle(stage.grate.localEulerAngles.z,-90f))<.2f&&door.RouteLocked,"Grate becomes actual solid ramp; still complete Brindle's farewell.");
            // Measure the actual crossing over the lowered grate during held
            // movement, movement instead of imposing a precise idle coordinate.
            float rampBegin=Hero().transform.position.x;
            double walkLimit=EditorApplication.timeSinceStartup+10;
            while(Hero().transform.position.x<-72.35f)
            {
                if(EditorApplication.timeSinceStartup>walkLimit)throw new InvalidOperationException("Actual lowered ramp could not be walked.");
                Keys(Key.D);yield return .035;
            }
            Check(Hero().transform.position.x>rampBegin+.2f,"Actual held movement climbs along the lowered physical grate.");
            Keys();yield return .12;
            Check(Vector2.Distance(Hero().transform.position,stage.cast.transform.position)<2.4f,"Actual ramp approach remains within Brindle interaction distance.");
            foreach(var w in Interact(false))yield return w;
            int spoken=0;
            while(actor.ActiveLineId!=null)
            {
                var line=second.lines.Single(x=>x.id==actor.ActiveLineId);
                var panel=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<VisualElement>("ConversationPanel");
                Check(panel.Q<Label>("ConversationSpeaker").text==line.speaker&&panel.Q<Label>("ConversationLine").text==line.text,"Actual exact civil interval "+second.id+"/"+line.id);
                Check(line.id!=(copy?"02":"03"),"Only prior watch choice's matching source line may appear.");
                foreach(var w in Until(()=>scenic.CanAdvance(actor.ActiveBeatId,actor.ActiveLineId),5,"Actual farewell scenic action complete"))yield return w;
                ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(shots,"Civil-"+second.id+"-"+line.id+".png"));yield return .12;
                if(line.id=="01")Check(scenic.WarrantReturned,"Actual returned warrant");if(line.id=="04")Check(scenic.ReachedLadder,"Actual ladder pose");if(line.id=="07")Check(scenic.FinalPalm,"Actual final offered palm");
                foreach(var w in Interact(false))yield return w;
                if(++spoken>second.lines.Length)throw new InvalidOperationException("Civil interval did not finish.");
            }
            Check(spoken==second.lines.Length-1&&stage.FinishedBeat&&stage.Lowered&&!stage.cast.activeSelf&&!stage.warrant.activeSelf&&StoryJournal.IsRecorded("civil-interval-receipt")&&PlayerData.GetInventoryItemCount("JulianGraveWarrant")==1,"Actual farewell persists correct choice, returned warrant, clue and physical ramp.");
            Check(door.RouteLocked&&!PlayerData.HasInventoryItem(Return),"Far hatch is still a distinct necessary actual interaction.");
        }
        // The real farewell crossing can coast Robin onto the next lower
        // step. If already there, continue east instead of walking back
        // into the taller ledge and waiting for impossible horizontal input.
        var lowerStep=Hero().transform.position;
        if(strict&&Hero().isGrounded&&lowerStep.x>=-70.2f&&lowerStep.x<=-68.5f&&Mathf.Abs(lowerStep.y-1.74f)<.3f)
            Check(true,"Actual farewell ended on original lower east step; continue from there.");
        else foreach(var w in Move(-71.3f,2.74f,false))yield return w;
        foreach(var t in new[]{(-69.3f,1.74f,false),(-65.1f,-.26f,false),(-62.3f,1.74f,true),(-59.8f,2.74f,true),(-9.6f,2.74f,false),(-7.1f,1.74f,false),(-2f,-.26f,false),(1.2f,1.74f,true),(4.3f,2.74f,true),(37.8f,2.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("white-cart-west")&&PlayerData.HasCollectedCoinPickup("white-cart-east"),"Actual contiguous low route earns both trench reserves.");
        if(strict)
        {
            Check(!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName),"Strict route still lacks Depot permit; civil story and Millhand allow only physical hatch release.");
            foreach(var w in Interact(false))yield return w;
            Check(PlayerData.HasInventoryItem(Return)&&!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName),"Actual hatch grants only White Cart connection, no Freight Permit.");
        }
        else
        {
            foreach(var w in Interact(false))yield return w;Check(!PlayerData.HasInventoryItem(Return),"Cannot release Depot return without actual prior freight permit.");
            PlayerData.TryGrantUniqueInventoryItem(FreightPermitTerminal.PermitItemName);foreach(var w in Interact(true))yield return w;
        }
        Check(PlayerData.HasInventoryItem(Return),"Actual separate hatch control authorizes reciprocal return.");
        foreach(var w in Move(44f,2.74f,false))yield return w;foreach(var w in Interact(false))yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Depot&&Hero().isGrounded,"Actual unchanged Depot lower-floor landing.");
        Isolate();foreach(var w in Move(3.4f,2.74f,false))yield return w;foreach(var w in Interact(false))yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Road&&Hero().isGrounded,"Actual reciprocal Depot doorway works.");if(strict){var stage=All<Draft3CivilInterval>().Single();Check(stage.FinishedBeat&&stage.Lowered&&!stage.cast.activeSelf&&stage.grateCollider.enabled,"Actual reentry restores completed civil interval and solid ramp.");}
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
        Check(PlayerData.HasInventoryItem(Open)&&PlayerData.HasInventoryItem(Return)&&PlayerData.HasCollectedCoinPickup("white-cart-west")&&PlayerData.HasCollectedCoinPickup("white-cart-east"),"Separate opened ring, hatch and reserves persist.");
        Isolate();Place(-79.2f,2.74f);yield return .5;foreach(var w in Move(-83.8f,2.74f,false))yield return w;foreach(var w in Interact(false))yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Acre&&Hero().isGrounded,"Actual independent retreat reaches Acre.");
    }
    static void VerifyPair(CounterweightDeckDrive d){Physics2D.SyncTransforms();Check(d.Ready&&d.westDeck.pairedDrive==d&&d.eastDeck.pairedDrive==d&&d.westDeck.GetComponent<BoxCollider2D>().enabled&&d.eastDeck.GetComponent<BoxCollider2D>().enabled,"Opposed real solid decks are owned by same drive.");Check(Mathf.Abs(d.westDeck.CurrentPosition.y+d.eastDeck.CurrentPosition.y-d.westLow.y-d.eastHigh.y)<.12f,"Actual rigidbody deck heights conserve their sum.");}
    static IEnumerable<double> PairedTrail()
    {
        Devices();Isolate();yield return .6;var d=All<CounterweightDeckDrive>().Single();VerifyPair(d);
        foreach(var w in Until(()=>d.Fraction>.2f&&d.Fraction<.8f,18,"Drive reaches intermediate physical phase."))yield return w;VerifyPair(d);
        Keys(Key.P);yield return .3;Keys();yield return .15;float phase=d.Fraction;var a=d.westDeck.CurrentPosition;var b=d.eastDeck.CurrentPosition;yield return 1.2;
        Check(Time.timeScale==0&&Mathf.Abs(d.Fraction-phase)<.001f&&Vector2.Distance(d.westDeck.CurrentPosition,a)<.02f&&Vector2.Distance(d.eastDeck.CurrentPosition,b)<.02f,"Actual pause freezes both physical counterweights.");
        Keys(Key.P);yield return .3;Keys();yield return .15;
        Place(-53.3f,2.74f);yield return .4;
        foreach(var w in Until(()=>d.Fraction<.03f,22,"West deck visits real low endpoint."))yield return w;
        foreach(var w in Board(d.westDeck))yield return w;
        float start=Hero().transform.position.y;
        foreach(var w in Ride(d,d.westDeck,19.1f,true))yield return w;
        Check(Hero().transform.position.y>start+11&&Hero().transform.position.y>=21.3f,"Actual west deck lifts passenger by substantial height.");
        foreach(var t in new[]{(-45.6f,21.74f,true),(-44.5f,21.74f,false),(-39.8f,23.74f,true),(-38.6f,23.74f,false),(-34.3f,25.74f,true),(-32.6f,25.74f,false),(-28.5f,27.74f,true),(-25.7f,27.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("white-cart-upper"),"Upper galleries earn separate reserve by actual ledge traversal.");
        var ferry=All<MovingPlatform2D>().Single(m=>m.name=="White Cart upper inspection ferry");foreach(var w in Until(()=>ferry.CurrentPosition.x<-22.5f,24,"Actual inspection ferry reaches western dock"))yield return w;
        foreach(var w in Board(ferry))yield return w;foreach(var w in Until(()=>ferry.CurrentPosition.x>-2.5f,24,"Actual passenger ferry crosses the high gap"))yield return w;
        Check(Mathf.Abs(Hero().transform.position.x-ferry.CurrentPosition.x)<1.6f,"Actual upper ferry carries player horizontally.");
        foreach(var t in new[]{(2.4f,25.74f,true),(4.3f,25.74f,false),(10.3f,23.74f,true),(12.5f,23.74f,false),(15.5f,21.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Until(()=>d.Fraction<.03f,22,"East paired deck visits upper endpoint."))yield return w;
        foreach(var w in Board(d.eastDeck))yield return w;start=Hero().transform.position.y;
        foreach(var w in Ride(d,d.eastDeck,2.9f,false))yield return w;
        Check(start-Hero().transform.position.y>11,"Actual east deck lowers passenger while west rises.");
        foreach(var w in Move(21.2f,6.74f,true))yield return w;
        VerifyPair(d);Check(!PlayerData.HasInventoryItem(Return),"Riding both decks never grants an unrelated return.");
    }
    static IEnumerable<double> Ride(CounterweightDeckDrive d,MovingPlatform2D deck,float target,bool rising)
    {
        double end=EditorApplication.timeSinceStartup+28;
        while(rising?deck.CurrentPosition.y<target:deck.CurrentPosition.y>target){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Counterweight ride timeout");VerifyPair(d);var p=Hero().transform.position;var pos=deck.CurrentPosition;Check(Mathf.Abs(p.x-pos.x)<1.3f&&Mathf.Abs(p.y-pos.y-2.24f)<.95f,"Continuous actual counterweight passenger alignment");yield return .25;}
    }
    static IEnumerable<double> CombatTrail(){Devices();var guard=All<EnemyBase>().Single(e=>e.name=="West road sentry");foreach(var z in All<EncounterActivationZone>())if(!z.name.Contains("West road sentry"))z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())if(e!=guard)e.gameObject.SetActive(false);BestiaryProgress.Reset();yield return .7;Check(guard.gameObject.activeInHierarchy&&Vector2.Distance(guard.transform.position,Hero().transform.position)>15,"Distant road sentry prewarms ahead of the player without moving into arrival.");Keys();yield return 1.5;Check(Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP&&Vector2.Distance(guard.transform.position,Hero().transform.position)>15,"Actual distant patrol remains separated from safe arrival.");Place(-61.1f,2.74f);yield return .45;Check(guard.gameObject.activeInHierarchy&&PlayerData.HP==PlayerData.MaxHP,"Actual isolated local approach to the live sentry remains fair.");Place(guard.transform.position.x-3.5f,guard.transform.position.y);Keys(Key.D);yield return .08;Keys();var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .25;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .75;Check((guard==null||guard.hp<=0)&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==1,"Actual sword defeat counts exact species.");}
    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+17;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.25f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual move timeout "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.25f){Keys(Key.Space);started=true;yield return .15;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(y-start.y)>8?2.7:1.1;var p=Hero().transform.position;Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual landing "+p+" expected "+x+","+y);}
    static IEnumerable<double> Board(MovingPlatform2D deck){double end=EditorApplication.timeSinceStartup+8;while(Mathf.Abs(Hero().transform.position.x-deck.CurrentPosition.x)>.25f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Board timeout "+deck.name);Keys(Hero().transform.position.x<deck.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return 1;Check(Mathf.Abs(Hero().transform.position.x-deck.CurrentPosition.x)<1.5f&&Mathf.Abs(Hero().transform.position.y-deck.CurrentPosition.y-2.24f)<.95f,"Actual boarded "+deck.name);}
    static IEnumerable<double> Interact(bool controller){if(controller){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));yield return .25;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .22;}else{Keys(Key.E);yield return .25;Keys();yield return .22;}}
    static IEnumerable<double> Until(Func<bool> c,double timeout,string label){double end=EditorApplication.timeSinceStartup+timeout;while(!c()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timeout");yield return .035;}Check(true,label);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var r=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);r.position=h.transform.position;r.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool c,string msg){if(!c)throw new InvalidOperationException(msg);Debug.Log("White Cart QA: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
