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
    [MenuItem("Tools/Adventure QA/Smoke Test Quiet Acre West Trench Rest")]
    static void WestTrenchRest()=>Begin(Room,"WEST TRENCH REST",TrenchRestSafety(true));
    [MenuItem("Tools/Adventure QA/Smoke Test Quiet Acre Second Trench Rest")]
    static void SecondTrenchRest()=>Begin(Room,"SECOND TRENCH REST",TrenchRestSafety(false));
    static int damageTaken,deathCount,previousHp,healthRecovered,handledDeaths,attackAttempts;static bool restartTrail;
    static void CountDeath(){deathCount++;}
    static void TrackDamage()
    {
        var now=PlayerData.HP;if(now<previousHp){damageTaken+=previousHp-now;var h=Hero();if(h!=null){var e=Threat(7);Debug.Log($"Quiet Acre QA: actual damage at {h.transform.position}, near {(e!=null?e.name:"no close enemy")}, hp {previousHp}->{now}.");}}else if(now>previousHp)healthRecovered+=now-previousHp;previousHp=now;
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
        Devices();Place(40.8f,2.74f);yield return .5;
        foreach(var w in Move(44.4f,2.74f,false))yield return w;
        foreach(var w in Press(false))yield return w;yield return 2.5;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Real entry to Quiet Acre with all encounters enabled.");
        Check(All<EncounterActivationZone>().All(z=>z.gameObject.activeInHierarchy),"No encounter zones disabled.");
        Check(!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName)&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"Base equipment only.");
        int initialDefeats=TotalDefeats();damageTaken=deathCount=healthRecovered=handledDeaths=attackAttempts=0;previousHp=PlayerData.HP;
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
            var route=new[]{(-58.5f,2.74f,false),(-56f,1.74f,false),(-52.5f,-.26f,true),(-51.2f,-.26f,false),(-49.4f,1.74f,true),(-46.5f,2.74f,true),(-15.4f,2.74f,false),(-13.1f,1.74f,false),(-8f,-.26f,true),(-6.3f,-.26f,false),(-4.3f,1.74f,true),(-1.4f,2.74f,true),(18.2f,2.74f,false),(20.2f,1.74f,false)};
            bool permitEarned=false,complete=false;
            while(!complete)
            {
                restartTrail=false;
                foreach(var t in route){foreach(var w in CombatMove(t.Item1,t.Item2,t.Item3))yield return w;if(restartTrail)break;}
                if(restartTrail){Debug.Log("Quiet Acre QA: replaying the complete route from the room's only checkpoint.");continue;}
                Check(PlayerData.HasCollectedCoinPickup("quiet-acre-west"),"Enemy-on traversal earns western reserve.");
                var lift=Lift();foreach(var w in Until(()=>lift.CurrentPosition.y>5,20,"Wait for actual empty east trench")){yield return w;TrackDamage();}
                foreach(var w in CombatMove(22.55f,-.26f,false))yield return w;if(restartTrail)continue;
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
        finally { PlayerData.PlayerDied-=CountDeath;Debug.Log($"QUIET ACRE ENEMY-ON FINAL: damage {damageTaken}, health regained {healthRecovered}, deaths {deathCount}, genuine retries {handledDeaths}, attack attempts {attackAttempts}, defeats {TotalDefeats()-initialDefeats}; no health/save fixture grants."); }
    }
    static IEnumerable<double> RetryGenuineDeath(bool requireClue=true)
    {
        Keys();InputSystem.QueueStateEvent(pad,new GamepadState());
        var gm=UnityEngine.Object.FindAnyObjectByType<GameMaster>();Vector3 anchor;
        if(gm==null||!gm.TryGetCurrentRespawnPosition(out anchor))throw new InvalidOperationException("No actual checkpoint after combat death.");
        int sceneHandle=SceneManager.GetActiveScene().handle;
        Debug.Log("Quiet Acre QA: Waiting for genuine death recovery from checkpoint "+anchor);
        double end=EditorApplication.timeSinceStartup+15;
        while(SceneManager.GetActiveScene().handle==sceneHandle||Hero()==null||Hero().isDead||PlayerData.HP<=0)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual death did not return control to player at checkpoint.");
            yield return .035;TrackDamage();
        }
        Check(SceneManager.GetActiveScene().name==Room&&Vector2.Distance(Hero().transform.position,anchor)<2f,"Natural death reload returns player to real checkpoint "+Hero().transform.position+" expected "+anchor);
        handledDeaths++;Check(handledDeaths<=3,"At most three genuine retries; do not conceal a death loop.");
        Check((!requireClue||StoryJournal.IsRecorded(Clue))&&!PlayerSaveSystem.HasActiveSlot,"Actual death preserves narrative and isolated save state.");
    }
    static IEnumerable<double> TrenchRestSafety(bool west)
    {
        // Independent isolated starting fixture at the authored bank. The
        // actual checkpoint trigger, movement, enemy contact, death and
        // real scene reload are observed without granting health or kills.
        Devices();float bank=west?-58.5f:-15.4f,old=west?-52.5f:-8f;
        string enemyName=west?"West dugout crawlers":"Second dugout crawlers";
        var cp=All<Checkpoint>().Single(CampaignCheckpointAudit.Enabled);var anchor=cp.FixedRespawnAnchor.position;
        Check(cp.RestoresHealth&&cp.name=="Arrival rest","Only the accepted entry rest remains.");
        yield return .7;Place(anchor.x,anchor.y);yield return .8;
        var stored=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(stored);
        Check(stored.hasCheckpointRespawnPosition&&stored.checkpointRespawnSceneName==Room&&Vector2.Distance(stored.checkpointRespawnPosition,anchor)<.1f,"Actual sole rest activation stores entry anchor.");
        Place(bank,2.74f);yield return .8;GameMaster.WriteCheckpointSaveData(stored);
        Check(Vector2.Distance(stored.checkpointRespawnPosition,anchor)<.1f&&!All<Checkpoint>().Any(c=>c.name==(west?"First trench rest":"Second trench rest")&&CampaignCheckpointAudit.Enabled(c)),"Former trench bank cannot overwrite the retained rest.");
        // The patrol may now prewarm outside the actual camera. Check the
        // real safety invariant instead of requiring enemies to be invisible.
        Keys();yield return 2.5;
        var patrol=All<EnemyBase>().Single(e=>e.name==enemyName);
        var body=patrol.GetComponent<Collider2D>();
        Check(PlayerData.HP==PlayerData.MaxHP&&Hero().isGrounded&&Vector2.Distance(Hero().transform.position,new Vector2(bank,2.74f))<.8f,
            "Actual starting bank remains safe for 2.5 seconds with the prewarmed patrol at "+patrol.transform.position+".");
        Check(!patrol.gameObject.activeInHierarchy||!body.bounds.Intersects(Hero().GetComponent<Collider2D>().bounds),
            "Prewarmed patrol does not overlap the hero at the bank.");
        damageTaken=deathCount=healthRecovered=handledDeaths=attackAttempts=0;previousHp=PlayerData.HP;PlayerData.PlayerDied+=CountDeath;
        try
        {
            double end=EditorApplication.timeSinceStartup+30;
            while(deathCount==0)
            {
                if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual hostile contact did not cause test death from safe bank.");
                var h=Hero();var enemy=All<EnemyBase>().Single(e=>e.name==enemyName);
                float target=enemy.gameObject.activeInHierarchy?enemy.transform.position.x:old;
                if(h.isGettingHit||Mathf.Abs(target-h.transform.position.x)<.2f)Keys();else Keys(h.transform.position.x<target?Key.D:Key.A);
                yield return .035;TrackDamage();
            }
            Check(damageTaken>=3,"Actual combat damage depleted the three-heart fixture without an injected kill.");
            foreach(var w in RetryGenuineDeath(false))yield return w;
            Keys();yield return 2;TrackDamage();
            Check(deathCount==1&&Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP&&Vector2.Distance(Hero().transform.position,anchor)<.8f,"Actual death returns to sole entry rest with all encounters enabled.");
            var reloaded=All<EnemyBase>().Single(e=>e.name==enemyName);
            var newBody=reloaded.GetComponent<Collider2D>();
            Check(!reloaded.gameObject.activeInHierarchy||!newBody.bounds.Intersects(Hero().GetComponent<Collider2D>().bounds),
                "Reloaded visible patrol cannot immediately contact the safe bank.");
            var previous=PlayerData.CreateSaveData();GameMaster.WriteCheckpointSaveData(previous);
            var legacy=new PlayerSaveData{hasCheckpointRespawnPosition=true,checkpointRespawnSceneName=Room,checkpointRespawnPosition=new Vector3(old,-.26f,0)};
            GameMaster.ApplyCheckpointSaveData(legacy);var migrated=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(migrated);
            Check(migrated.checkpointRespawnSceneName==Room&&Vector2.Distance(migrated.checkpointRespawnPosition,anchor)<.05f&&legacy.checkpointRespawnPosition==new Vector3(old,-.26f,0),"Legacy checkpoint safely migrates in memory without altering the supplied save object.");
            GameMaster.ApplyCheckpointSaveData(previous);
        }
        finally{Keys();PlayerData.PlayerDied-=CountDeath;}
    }
    // Observe the actual controller animation states, not a wall-clock guess.
    static readonly System.Reflection.FieldInfo SwordFlag=typeof(JonCharacterController).GetField("isAttacking",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic),PogoFlag=typeof(JonCharacterController).GetField("isPogoing",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static bool Performing(System.Reflection.FieldInfo flag)=>flag!=null&&Hero()!=null&&(bool)flag.GetValue(Hero());
    static bool InSwordReach(EnemyBase e,Vector2 p)
    {
        if(e==null)return false;var b=e.GetComponent<Collider2D>();if(b==null)return false;
        float dir=e.transform.position.x>=p.x?1:-1;
        // Compare against the authored hero prefab's existing real 3.2 x 1.5 blade rectangle.
        return b.bounds.Intersects(new Bounds(new Vector3(p.x+dir*1.5f,p.y-.4f,b.bounds.center.z),new Vector3(3.2f,1.5f,1)));
    }
    static IEnumerable<double> CombatMove(float x,float y,bool jump)
    {
        // Fight with ordinary sword input even during a short descent or
        // landing: waiting for isGrounded let the first beetle repeatedly
        // pin the player against a trench step. Never disable an encounter,
        // grant health/abilities or teleport between route waypoints.
        double end=EditorApplication.timeSinceStartup+42;bool started=false;double stable=-1;bool shortHop=jump&&Mathf.Abs(x+8f)<.05f&&y<0;float jumpBegin=-1;
        while(true)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Enemy-on movement timeout toward "+x+","+y);
            if(deathCount>handledDeaths){foreach(var w in RetryGenuineDeath())yield return w;restartTrail=true;yield break;}
            var h=Hero();var p=h.transform.position;var enemy=Threat();
            if(h.isGettingHit){Keys();stable=-1;yield return .035;TrackDamage();continue;}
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
                Keys();InputSystem.Update();yield return .03;TrackDamage();Debug.Log($"Quiet Acre QA: actual down-sword at {p}, target {target}, hp {oldHp}->{(below!=null?below.hp:0)}.");continue;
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
                Keys(Key.Enter);InputSystem.Update();attackAttempts++;float begin=Time.time+.14f;
                while(!Performing(SwordFlag)&&Time.time<begin&&deathCount==handledDeaths){yield return .012;TrackDamage();}
                Keys();InputSystem.Update();yield return .018;TrackDamage();
                Debug.Log($"Quiet Acre QA: actual sword at {Hero().transform.position}, target {name}, hp {old}->{(enemy!=null?enemy.hp:0)}.");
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
                    if(EditorApplication.timeSinceStartup-stable>.3)break;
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
