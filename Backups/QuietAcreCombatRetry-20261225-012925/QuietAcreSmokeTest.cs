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

public static class QuietAcreSmokeTest
{
    const string Room="GarrisonQuietAcre",Battlements="CastleGarrisonBattlements",Cross="Castle2",Permit="QuietAcreReturnPermit",Clue="quiet-acre-missing-fallen";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static MovingPlatform2D Lift()=>All<MovingPlatform2D>().Single(x=>x.name=="Old earthworks haulage lift");
    static PersistentConversation Pip()=>All<PersistentConversation>().Single(x=>x.name=="Pip at the Quiet Acre");
    static VisualElement Panel()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("ConversationPanel");
    [MenuItem("Tools/Adventure QA/Smoke Test Quiet Acre Low Route and Story")]
    static void Low()=>Begin(Battlements,"LOW STORY RETURN",LowTrail());
    [MenuItem("Tools/Adventure QA/Smoke Test Quiet Acre High Lookout")]
    static void High()=>Begin(Room,"HIGH LOOKOUT",HighTrail());
    [MenuItem("Tools/Adventure QA/Smoke Test Quiet Acre Local Combat")]
    static void Combat()=>Begin(Room,"LOCAL COMBAT",LocalCombat());
    static void Begin(string room,string name,IEnumerable<double> routine){if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=room){Debug.LogWarning("Start "+room+" directly with no active slot");return;}test=name;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+430;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("QUIET ACRE "+test+" SMOKE TEST PASSED");}catch(Exception e){Debug.LogError("QUIET ACRE "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("Quiet Acre QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Quiet Acre QA controller");}
// Staged additions to QuietAcreSmokeTest (do not import as an independent class).
// This is an extra fixture, not a replacement for the existing isolated routes.
// Start in the same disposable suite save root and never disable any encounters
// in either prior room or Quiet Acre; initial Place is only the documented
// fixture start at the far Battlements connector.
    [MenuItem("Tools/Adventure QA/Smoke Test Quiet Acre Continuous Combat")]
    static void EnemyOn()=>Begin(Battlements,"CONTINUOUS COMBAT",EnemyOnTrail());
    static int damageTaken,deathCount,previousHp;
    static void CountDeath(){deathCount++;}
    static void TrackDamage()
    {
        var now=PlayerData.HP;if(now<previousHp)damageTaken+=previousHp-now;previousHp=now;
    }
    static int TotalDefeats()=>BestiaryCatalog.Species.Sum(s=>BestiaryProgress.Defeated(s.Id));
    static EnemyBase Threat(float maxX=4.5f)
    {
        var p=Hero().transform.position;
        return All<EnemyBase>().Where(e=>e!=null&&e.gameObject.activeInHierarchy&&e.hp>0&&
            BestiaryCatalog.Resolve(e)!=null&&
            Mathf.Abs(e.transform.position.y-p.y)<1.8f&&Mathf.Abs(e.transform.position.x-p.x)<maxX)
            .OrderBy(e=>Mathf.Abs(e.transform.position.x-p.x)).FirstOrDefault();
    }
    static IEnumerable<double> EnemyOnTrail()
    {
        Devices();Place(40.8f,2.74f);yield return .5;
        foreach(var w in Move(44.4f,2.74f,false))yield return w;
        foreach(var w in Press(false))yield return w;yield return 2.5;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Real entry to Quiet Acre with all encounters enabled.");
        Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"No encounter zones disabled.");
        Check(!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName)&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"Base equipment only.");
        int initialDefeats=TotalDefeats();damageTaken=deathCount=0;previousHp=PlayerData.HP;
        PlayerData.PlayerDied+=CountDeath;
        try
        {
            // Meet Pip normally to test the quiet portion even with all later
            // combat present; this is not a fixture grant of the journal item.
            foreach(var w in Move(-73.8f,2.74f,false)){yield return w;TrackDamage();}
            foreach(var w in Press(false)){yield return w;TrackDamage();}
            for(int i=0;i<6;i++)foreach(var w in Press(i%2==0)){yield return w;TrackDamage();}
            Check(StoryJournal.IsRecorded(Clue)&&deathCount==0,"Actual field conversation ends safely.");
            var inRoom=All<EncounterActivationZone>().Length;
            var route=new[]{(-58.5f,2.74f,false),(-56f,1.74f,false),(-52.5f,-.26f,false),(-51.2f,-.26f,false),(-49.4f,1.74f,true),(-46.5f,2.74f,true),(-15.4f,2.74f,false),(-13.1f,1.74f,false),(-8f,-.26f,false),(-6.3f,-.26f,false),(-4.3f,1.74f,true),(-1.4f,2.74f,true),(18.2f,2.74f,false),(20.2f,1.74f,false)};
            foreach(var t in route)foreach(var w in CombatMove(t.Item1,t.Item2,t.Item3))yield return w;
            Check(PlayerData.HasCollectedCoinPickup("quiet-acre-west"),"Enemy-on traversal earns western reserve.");
            var lift=Lift();foreach(var w in Until(()=>lift.CurrentPosition.y>5,20,"Wait for actual empty east trench")){yield return w;TrackDamage();}
            foreach(var w in CombatMove(22.55f,-.26f,false))yield return w;
            Check(PlayerData.HasCollectedCoinPickup("quiet-acre-east"),"Enemy-on descent earns eastern reserve.");
            foreach(var w in Until(()=>lift.CurrentPosition.y<-1.0f,22,"Actual lower lift arrival")){yield return w;TrackDamage();}
            foreach(var w in Board(lift)){yield return w;TrackDamage();}
            foreach(var w in Until(()=>lift.CurrentPosition.y>14,25,"Actual ride to upper ledge")){yield return w;TrackDamage();}
            Check(Mathf.Abs(Hero().transform.position.y-lift.CurrentPosition.y-2.24f)<.95f,"Actual passenger remains on moving deck.");
            foreach(var w in JumpThen(27.6f,18.74f)){yield return w;TrackDamage();}
            foreach(var t in new[]{(30.5f,18.74f,false),(31.8f,6.74f,false),(34.8f,2.74f,false)})foreach(var w in CombatMove(t.Item1,t.Item2,t.Item3))yield return w;
            Check(!PlayerData.HasInventoryItem(Permit)&&All<EncounterActivationZone>().Length==inRoom&&All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"All encounter zones remain enabled, return unearned.");
            foreach(var w in Press(false))yield return w;Check(PlayerData.HasInventoryItem(Permit),"Real lever grants return.");
            foreach(var w in CombatMove(39.4f,2.74f,false))yield return w;
            Check(TotalDefeats()>initialDefeats,"At least one real local enemy defeat is recorded in Bestiary.");
            Debug.Log($"QUIET ACRE ENEMY-ON MEASUREMENTS: damage {damageTaken}, deaths {deathCount}, defeats {TotalDefeats()-initialDefeats} before actual exit.");
            foreach(var w in Press(false))yield return w;yield return 2.5;
            Check(SceneManager.GetActiveScene().name==Cross&&Hero().isGrounded,"Actual continuous enemy-on route reaches Castle Crossroads.");
        }
        finally { PlayerData.PlayerDied-=CountDeath;Debug.Log($"QUIET ACRE ENEMY-ON FINAL: damage {damageTaken}, deaths {deathCount}, defeats {TotalDefeats()-initialDefeats}; no health/save fixture grants."); }
    }
    static IEnumerable<double> CombatMove(float x,float y,bool jump)
    {
        // Fight only ordinary same-level enemies within actual horizontal
        // sword reach; use the existing movement fixture for platform jumps.
        // Do not pause, change health, disable entities or teleport.
        double end=EditorApplication.timeSinceStartup+35;bool started=false;
        while(Mathf.Abs(Hero().transform.position.x-x)>.25f||(jump&&!started))
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Enemy-on movement timeout toward "+x+","+y);
            if(deathCount>0)throw new InvalidOperationException("Enemy-on death; inspect actual checkpoint recovery before retrying. "+Hero().transform.position);
            var h=Hero();var enemy=h.isGrounded?Threat():null;
            if(enemy!=null)
            {
                var direction=enemy.transform.position.x>=h.transform.position.x?Key.D:Key.A;
                Keys(direction);yield return .055;TrackDamage();Keys(Key.Enter);yield return .22;TrackDamage();Keys();yield return .32;TrackDamage();continue;
            }
            var dir=h.transform.position.x<x?Key.D:Key.A;
            Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;TrackDamage();
        }
        Keys();double settle=EditorApplication.timeSinceStartup+1.1;
        while(EditorApplication.timeSinceStartup<settle){yield return .035;TrackDamage();}
        var p=Hero().transform.position;Check(deathCount==0&&Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Enemy-on actual landing "+p+" expected "+x+","+y);
    }

    static IEnumerable<double> LowTrail()
    {
        Devices();Isolate();Place(40.8f,2.74f);yield return .5;
        foreach(var w in Move(44.4f,2.74f,false))yield return w;foreach(var w in Press(false))yield return w;yield return 2.5;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Hero().transform.position.x<-77,"Real early Battlements entrance reaches safe Quiet Acre arrival");
        Check(!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName)&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName)&&!PlayerData.HasInventoryItem(Permit),"Fresh room route has no Dash, Millhand or earned return");
        Check(All<EncounterActivationZone>().Length==11&&All<EnemyBase>().All(e=>!e.gameObject.activeInHierarchy)&&All<MovingPlatform2D>().Count(m=>m.gameObject.activeInHierarchy)==1,"Genuinely quiet safe arrival, eleven designed encounter zones, one working lift");
        var track=ConversationCatalog.Get("pip-quiet-acre");Check(track!=null&&track.beats[0].lines.Length==6&&!StoryJournal.IsRecorded(Clue),"Original five source lines plus crow beat loaded");
        foreach(var w in Move(-73.8f,2.74f,false))yield return w;foreach(var w in Press(false))yield return w;
        string[] spoken={"How long ago was this?","Just now. You heard us, didn't you? I got three. I think three. Two for certain.","Who cleared the field?","We held it. They went back up. See, there's one of my arrows.","Pip. Where's the fellow on the end of it?","Pip looks behind her. The crow tries the string again."};
        string[] speakers={"Robin","Pip","Robin","Pip","Robin","The crow"};
        for(int i=0;i<spoken.Length;i++){Check(Pip().ActiveLineId==(i+1).ToString("D2")&&Panel().Q<Label>("ConversationSpeaker").text==speakers[i]&&Panel().Q<Label>("ConversationLine").text==spoken[i]&&!StoryJournal.IsRecorded(Clue),"Actual exact field line "+(i+1)+", clue remains unearned");foreach(var w in Press(i%2==0))yield return w;}
        Check(StoryJournal.IsRecorded(Clue)&&ConversationProgress.IsComplete(track,track.beats[0])&&PlayerData.HP==PlayerData.MaxHP,"Original conversation ends with persistent clue and no ambush");
        // Layout isolation only after real arrival, story and local safety have been tested.
        Isolate();
        foreach(var t in new[]{(-58.5f,2.74f,false),(-56f,1.74f,false),(-52.5f,-.26f,false),(-51.2f,-.26f,false),(-49.4f,1.74f,true),(-46.5f,2.74f,true),(-15.4f,2.74f,false),(-13.1f,1.74f,false),(-8f,-.26f,false),(-6.3f,-.26f,false),(-4.3f,1.74f,true),(-1.4f,2.74f,true),(18.2f,2.74f,false),(20.2f,1.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("quiet-acre-west"),"Genuine low west reserve earned without upgrades");
        var lift=Lift();foreach(var w in Until(()=>lift.CurrentPosition.y>5,20,"Wait for clear east pit floor"))yield return w;
        foreach(var w in Move(22.55f,-.26f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("quiet-acre-east"),"Actual descent earns the eastern trench reserve");
        foreach(var w in Until(()=>lift.CurrentPosition.y<-1.0f,22,"Genuine haulage lift reaches low trench"))yield return w;foreach(var w in Board(lift))yield return w;
        foreach(var w in Until(()=>lift.CurrentPosition.y>14,25,"Actual boarded lift rises to palisade"))yield return w;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-lift.CurrentPosition.y-2.24f)<.95f,"Real player remained a passenger");
        foreach(var w in JumpThen(27.6f,18.74f))yield return w;
        foreach(var w in Move(30.5f,18.74f,false))yield return w;
        foreach(var w in Move(31.8f,6.74f,false))yield return w;
        foreach(var w in Move(34.8f,2.74f,false))yield return w;
        Check(!PlayerData.HasInventoryItem(Permit),"Ordinary exploration does not silently award the return");
        foreach(var w in Press(false))yield return w;Check(PlayerData.HasInventoryItem(Permit),"Actual pedestrian lever releases Crossroads route with base Interact");
        foreach(var w in Move(39.4f,2.74f,false))yield return w;foreach(var w in Press(false))yield return w;yield return 2.5;
        Check(SceneManager.GetActiveScene().name==Cross&&Mathf.Abs(Hero().transform.position.x+78.6f)<2&&Hero().isGrounded,"Actual earned entry into the untouched legacy Crossroads shelf");
        Isolate();foreach(var w in Move(-81.2f,2.74f,false))yield return w;foreach(var w in Press(false))yield return w;yield return 2.5;
        Check(SceneManager.GetActiveScene().name==Room&&Mathf.Abs(Hero().transform.position.x-36.1f)<2,"Actual reciprocal Crossroads return");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
        Check(PlayerData.HasInventoryItem(Permit)&&StoryJournal.IsRecorded(Clue)&&PlayerData.HasCollectedCoinPickup("quiet-acre-west")&&PlayerData.HasCollectedCoinPickup("quiet-acre-east"),"Story, both caches and route survive isolated JSON");
        Check(!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName)&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"No upgrade was needed anywhere in actual low fixture");
        // Fixture places at the western arrival solely to verify separate reciprocal door; continuous west-east route already tested.
        Isolate();Place(-79.2f,2.74f);yield return .5;foreach(var w in Move(-83.8f,2.74f,false))yield return w;foreach(var w in Press(false))yield return w;yield return 2.5;Check(SceneManager.GetActiveScene().name==Battlements&&Hero().isGrounded,"Actual reciprocal Battlements entrance lands on safe new extension");
    }
    static IEnumerable<double> HighTrail()
    {
        Devices();Isolate();yield return .8;Place(-79.2f,2.74f);yield return .5;
        foreach(var t in new[]{(-72.1f,2.74f,false),(-68.5f,5.74f,true),(-65.6f,5.74f,false),(-62.3f,7.74f,true),(-59.6f,7.74f,false),(-55.2f,9.74f,true),(-52.5f,9.74f,false),(-48.7f,11.74f,true),(-44.5f,11.74f,false),(-40.8f,13.74f,true),(-35.5f,13.74f,false),(-31.5f,15.74f,true),(-29f,15.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("quiet-acre-palisade"),"Independent palisade route actually earns the middle reserve");
        foreach(var w in JumpThen(-25.8f,18.74f))yield return w;
        foreach(var w in JumpThen(-29.6f,21.74f))yield return w;
        foreach(var t in new[]{(-27.5f,21.74f,false),(-24.6f,23.74f,true),(-20.6f,23.74f,false),(-17.6f,25.74f,true),(-13.6f,25.74f,false),(-10.6f,27.74f,true),(-6.6f,27.74f,false),(-3.5f,29.74f,true),(.4f,29.74f,false),(3.5f,31.74f,true),(7.4f,31.74f,false),(10.5f,33.74f,true),(14.4f,33.74f,false),(17.5f,35.74f,true),(21.5f,35.74f,false),(25.6f,37.74f,true),(27f,37.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("quiet-acre-lookout"),"Actual high lookout route earns highest reserve");
        var saved=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(saved);Check(PlayerData.HasCollectedCoinPickup("quiet-acre-palisade")&&PlayerData.HasCollectedCoinPickup("quiet-acre-lookout"),"Both independent upper reserves persist");
    }
    static IEnumerable<double> LocalCombat()
    {
        Devices();var guard=All<EnemyBase>().Single(e=>e.name=="Low earthworks patrol");
        foreach(var z in All<EncounterActivationZone>())if(!z.name.Contains("Low earthworks patrol"))z.gameObject.SetActive(false);
        foreach(var e in All<EnemyBase>())if(e!=guard)e.gameObject.SetActive(false);
        BestiaryProgress.Reset();yield return 1.1;Check(!guard.gameObject.activeInHierarchy,"Fresh distant patrol dormant");
        Place(-41.2f,2.74f);yield return .45;Check(guard.gameObject.activeInHierarchy&&guard.hp==1,"Only nearby local patrol wakes with expected health");
        Place(guard.transform.position.x-3.55f,2.74f);Keys(Key.D);yield return .08;Keys();foreach(var w in Attack())yield return w;
        Check((guard==null||guard.hp<=0)&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==1,"Actual local sword defeats one patrol and updates Bestiary");
    }
    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+17;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.25f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual movement timeout "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.25f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(y-start.y)>8?2.7:1.1;var p=Hero().transform.position;Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> JumpThen(float x,float y){Keys(Key.Space);yield return .15;foreach(var w in Move(x,y,true))yield return w;}
    static IEnumerable<double> Board(MovingPlatform2D lift){double end=EditorApplication.timeSinceStartup+8;while(Mathf.Abs(Hero().transform.position.x-lift.CurrentPosition.x)>.25f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Board timeout "+lift.name);Keys(Hero().transform.position.x<lift.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return 1;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-lift.CurrentPosition.y-2.24f)<.95f,"Actual jump boards "+lift.name);}
    static IEnumerable<double> Press(bool controller){if(controller){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));yield return .25;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .22;}else{Keys(Key.E);yield return .25;Keys();yield return .22;}}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .65;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string label){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timed out");yield return .035;}Check(true,label);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var r=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);r.position=h.transform.position;r.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool v,string msg){if(!v)throw new InvalidOperationException(msg);Debug.Log("Quiet Acre QA: "+msg);}
    static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
