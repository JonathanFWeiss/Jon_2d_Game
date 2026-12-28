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
using Stage=GarrisonBellwright.BellwrightStage;

public static class GarrisonBellFoundrySmokeTest
{
    const string Room="GarrisonBellFoundry",Hub="Castle6",Wall="CastleGarrisonBattlements";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double deadline,next;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static GarrisonBellwright Boss()=>All<GarrisonBellwright>().SingleOrDefault();
    [MenuItem("Tools/Adventure QA/Smoke Test Bell Foundry Combat")]
    static void Combat()=>Begin(Hub,"COMBAT",Fight());
    [MenuItem("Tools/Adventure QA/Smoke Test Bell Foundry Routes")]
    static void Routes()=>Begin(Room,"ROUTES",Travel());
    static void Begin(string scene,string label,IEnumerable<double> sequence){if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=scene){Debug.LogWarning("Start "+scene+" directly in Play Mode without an active slot.");return;}test=label;run=sequence.GetEnumerator();next=EditorApplication.timeSinceStartup+.7;deadline=next+400;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("BELL FOUNDRY "+test+" SMOKE TEST PASSED");}catch(Exception e){Debug.LogError("BELL FOUNDRY "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position+" boss="+Boss()?.Stage);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("BellFoundry QA keyboard");pad=InputSystem.AddDevice<Gamepad>("BellFoundry QA controller");}
    static void Abilities(){PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);PlayerData.TryGrantUniqueInventoryItem(GarrisonCisternProgress.SluicePassage);PlayerData.TryGrantUniqueInventoryItem(RoofworksDrawbridge.BridgeItem);PlayerData.TryGrantUniqueInventoryItem(RoofworksDrawbridge.PassageItem);}
    static IEnumerable<double> Fight()
    {
        Devices();Place(26.6f,2.74f);yield return .45;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==Hub,"Actual Bell Foundry entrance denies before the earned Roofworks summit release");Abilities();foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Hero().transform.position.y>23,"Actual Garrison door reaches high casting balcony safely");var boss=Boss();Check(boss!=null&&boss.Stage==Stage.Waiting&&All<EncounterActivationZone>().Length==10&&All<BellwrightTuningPeg>().Length==2&&!boss.leftArenaGate.activeInHierarchy&&boss.rightArenaGate.activeInHierarchy,"Ten ordinary encounters, two real pegs and full-height far seal");Isolate();BestiaryProgress.Reset();Check(!PlayerData.HasInventoryItem(BossRewardUpgrades.GuardBell)&&All<BossRewardToken>().Length==0,"No boss trophy prior to actual victory.");
        Place(28.7f,35.74f);yield return .4;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==Room&&!PlayerData.HasInventoryItem(GarrisonBellwright.PassageItem),"Actual far passage denied without victory");Place(-72.2f,24.74f);yield return .55;
        foreach(var t in new[]{(-70.5f,24.74f,false),(-64f,22.74f,true),(-61.4f,22.74f,false),(-55f,20.74f,true),(-52.4f,20.74f,false),(-47.5f,18.74f,true),(-43.2f,2.74f,false),(-46.5f,2.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("bell-foundry-mold-cache"),"Actual high arrival and descending mold loft recover cache");var anchor=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(anchor);Check(anchor.hasCheckpointRespawnPosition&&Mathf.Abs(anchor.checkpointRespawnPosition.x+46.5f)<.35f,"Actual retry checkpoint established");
        foreach(var w in EnterArena())yield return w;Check(boss.Stage!=Stage.Waiting&&boss.leftArenaGate.activeInHierarchy&&boss.rightArenaGate.activeInHierarchy,"Actual arena entry seals both sides");int hp=PlayerData.HP;foreach(var w in DodgeArcs(boss))yield return w;Check(PlayerData.HP==hp&&boss.ArcsLaunched==1,"Actual movement escapes the locked physical pendulum arc");
        Place(-25.5f,2.74f);yield return .2;foreach(var w in Until(()=>boss.Stage==Stage.ArcWarning,17,"Unstruck tuning pegs expire naturally"))yield return w;foreach(var w in Until(()=>PlayerData.HP<hp,5,"Actual stationary hero is hit by marked pendulum"))yield return w;Check(PlayerData.HP==hp-1&&boss.ArcDamaged,"Committed pendulum costs exactly one heart");yield return 1.25;if(PlayerData.HP>1)PlayerData.RemoveEnvironmentalHP(PlayerData.HP-1);Check(PlayerData.HP==1,"Isolated one-heart fatal retry fixture");foreach(var w in Until(()=>boss.Stage==Stage.Waiting,25,"Actual next arc kills hero and resets guardian"))yield return w;yield return 3.4;boss=Boss();Isolate();Check(boss!=null&&boss.Stage==Stage.Waiting&&boss.hp==boss.InitialHealth&&!boss.leftArenaGate.activeInHierarchy&&boss.rightArenaGate.activeInHierarchy&&PlayerData.HP==PlayerData.MaxHP&&Hero().transform.position.x<-44,"Actual death restores retry anchor, pegs, health and seals");Check(!PlayerData.HasInventoryItem(GarrisonBellwright.PassageItem)&&BestiaryProgress.Defeated(BestiaryCatalog.BellwrightId)==0,"No reward or defeat granted on failed trial");
        foreach(var w in EnterArena())yield return w;bool half=false,doubleArcs=false,doublePegs=false,wrong=false,guard=false;int strikes=0;
        while(boss!=null&&boss.hp>0)
        {
            if(boss.Stage==Stage.Exposed){foreach(var w in Until(()=>boss.Stage!=Stage.Exposed,8,"Wait out exposed window"))yield return w;}
            int before=PlayerData.HP;foreach(var w in DodgeArcs(boss))yield return w;Check(PlayerData.HP==before,"Actual successful pendulum avoidance preserves hearts");if(boss.Enraged&&!doubleArcs){Check(boss.ArcsLaunched==2,"Half health adds two separately locked physical arcs");doubleArcs=true;}
            if(!wrong)
            {
                foreach(var w in Move(-28.6f,2.74f,false))yield return w;foreach(var w in Face(boss.transform.position.x))yield return w;int old=boss.hp;foreach(var w in Attack(false))yield return w;Check(boss.hp==old&&boss.Stage==Stage.TuneWindow,"Actual sword at guarded core is ignored until correctly tuned");foreach(var w in Move(-18.4f,2.74f,false))yield return w;foreach(var w in Face(boss.pegs[1].transform.position.x))yield return w;int remain=boss.RemainingPegs,oldEnergy=PlayerData.Energy;foreach(var w in Attack(false))yield return w;Check(boss.Stage==Stage.TuneWindow&&boss.RemainingPegs==remain&&boss.pegs[1].hp==1&&PlayerData.Energy==oldEnergy,"Actual sword hits unlit lower peg without consuming HP, granting energy or exposing core");wrong=true;
            }
            foreach(var w in Move(-35.5f,2.74f,false))yield return w;int oldPeg=boss.pegs[0].hp,oldBoss=boss.hp;
            if(!guard){foreach(var w in Attack(false))yield return w;Check(boss.pegs[0].hp==oldPeg&&boss.hp==oldBoss&&boss.Stage==Stage.TuneWindow,"Ordinary grounded horizontal sword cannot reach elevated peg");guard=true;}
            int remaining=boss.RemainingPegs;foreach(var w in Attack(true))yield return w;Check(boss.pegs[0].hp==0&&boss.RemainingPegs==remaining-1,"Actual controller upward slash strikes elevated tuning peg");
            if(remaining==2)
            {
                Check(boss.Stage==Stage.TuneWindow&&boss.RequiredPeg==1,"Phase-two upper peg lights opposite lower peg, armor stays locked");foreach(var w in Move(-18.4f,2.74f,false))yield return w;foreach(var w in Face(boss.pegs[1].transform.position.x))yield return w;foreach(var w in Attack(false))yield return w;Check(boss.pegs[1].hp==0&&boss.RemainingPegs==0&&boss.Stage==Stage.Exposed,"Actual ordinary sword on opposite low peg completes tuning");doublePegs=true;
            }
            Check(boss.Stage==Stage.Exposed,"Only real required sword tuning exposes armor");float strikeX=Hero().transform.position.x<boss.transform.position.x?-28.6f:-22.4f;foreach(var w in Move(strikeX,2.74f,false))yield return w;foreach(var w in Face(boss.transform.position.x))yield return w;
            for(int i=0;i<3&&boss!=null&&boss.hp>0&&boss.Stage==Stage.Exposed&&boss.StageRemaining>1.1f;i++)
            {int old=boss.hp;foreach(var w in Attack(false))yield return w;strikes++;Check(boss==null||boss.hp==old-1,"Actual exposed core sword hit "+strikes);if(boss!=null&&boss.Enraged&&!half){half=true;break;}}
        }
        yield return .5;Check(strikes==10&&half&&doubleArcs&&doublePegs&&wrong&&guard&&PlayerData.HasInventoryItem(GarrisonBellwright.PassageItem)&&PlayerData.HasCompletedGauntlet(new[]{GarrisonBellwright.CompletionKey})&&BestiaryProgress.Defeated(BestiaryCatalog.BellwrightId)==1,"Ten actual swords, upward and horizontal tuning, both phases, unique victory and passage");Check(BestiaryPortraits.Get(BestiaryCatalog.BellwrightId)!=null,"Original Bellwright portrait imported");
        if(!PlayerData.HasInventoryItem(BossRewardUpgrades.GuardBell)){var trophy=All<BossRewardToken>().SingleOrDefault();Check(trophy!=null&&trophy.Item==BossRewardUpgrades.GuardBell,"Actual victory produces physical unique boss trophy, not an automatic grant.");foreach(var w in Move(-25.5f,2.74f,false))yield return w;yield return .2;}
        Check(PlayerData.GetInventoryItemCount(BossRewardUpgrades.GuardBell)==1&&TravelEquipment.Manifest().Contains(BossRewardUpgrades.Rewards.Single(x=>x.Item==BossRewardUpgrades.GuardBell).Name),"Actual walk collects unique boss trophy with equipment entry.");
        Keys(Key.P);yield return .3;Keys();yield return .15;Keys(Key.B);yield return .4;Keys();var ui=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement;Check(Time.timeScale==0&&ui.Q("BestiaryOverlay")!=null&&ui.Q("bestiarystep-"+BestiaryCatalog.BellwrightId)!=null,"Paused guide contains the discovered target row; initial selection="+ui.Q<Label>("BestiarySelectedName")?.text);
        // Other visible species can be legitimately discovered during prewarmed arrival or retry. Browse the actual menu rather than requiring the target to be its initial row.
        for(int i=0;i<BestiaryCatalog.Species.Count&&ui.Q<Label>("BestiarySelectedName")?.text!="The Bellwright";i++){Keys(Key.DownArrow);yield return .22;Keys();yield return .15;}
        Check(Time.timeScale==0&&ui.Q<Label>("BestiarySelectedName")?.text=="The Bellwright"&&ui.Q<Label>("BestiaryDefeatedCount")?.text=="DEFEATED  1","Pause Bestiary records original guardian and only one defeat");Keys(Key.Escape);yield return .25;Keys();yield return .15;Keys(Key.P);yield return .3;Keys();
        Place(28.7f,35.74f);yield return .45;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Wall&&Hero().isGrounded,"Actual earned Bell Foundry passage reaches Battlements annex");Place(16.6f,2.74f);yield return .45;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Hero().transform.position.y>34&&Boss()!=null&&Boss().Stage==Stage.Defeated&&!Boss().gameObject.activeInHierarchy,"Actual reciprocal door reaches high gallery and guardian remains defeated");Isolate();Place(-75.5f,24.74f);yield return .45;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Hub&&Hero().isGrounded,"Original reciprocal door returns to Garrison");var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(PlayerData.GetInventoryItemCount(BossRewardUpgrades.GuardBell)==1&&PlayerData.HasInventoryItem(GarrisonBellwright.PassageItem)&&PlayerData.HasCollectedCoinPickup("bell-foundry-mold-cache")&&BestiaryProgress.Defeated(BestiaryCatalog.BellwrightId)==1,"Actual passage, cache and one-time Bestiary count persist across JSON");
    }
    static IEnumerable<double> DodgeArcs(GarrisonBellwright boss)
    {
        foreach(var w in Until(()=>boss.Stage==Stage.ArcWarning||boss.Stage==Stage.ArcSwing,4,"Pendulum warns of its next fixed arc"))yield return w;
        while(boss.Stage!=Stage.TuneWindow)
        {
            Vector2 locked=boss.LockedPivot;int launched=boss.ArcsLaunched;float target=locked.x<-25.5f?locked.x+7.6f:locked.x-7.6f;double end=EditorApplication.timeSinceStartup+3;
            while(Mathf.Abs(Hero().transform.position.x-target)>.38f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Pendulum dodge path blocked");Keys(Hero().transform.position.x<target?Key.D:Key.A);yield return .035;}
            Keys();Check(Vector2.Distance(boss.LockedPivot,locked)<.01f,"Actual movement never retargets the committed arc");
            foreach(var w in Until(()=>boss.Stage==Stage.TuneWindow||(boss.Stage==Stage.ArcWarning&&boss.ArcsLaunched>launched),5,"Physical pendulum finishes its marked arc"))yield return w;
        }
        Check(boss.RequiredPeg==0&&boss.pegs[0].hp==1,"Real upper peg enabled for new tuning window");
    }
    static IEnumerable<double> EnterArena(){double end=EditorApplication.timeSinceStartup+5;while(Hero().transform.position.x<-40.3f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual walk into Bellwright arena blocked");Keys(Key.D);yield return .035;}Keys();yield return .06;}
    static IEnumerable<double> Travel()
    {
        Devices();Abilities();Isolate();Place(-75.8f,24.74f);yield return .5;var lift=All<MovingPlatform2D>().Single(m=>m.name=="Casting floor service hoist");foreach(var w in Until(()=>lift.CurrentPosition.y>=21.1f,30,"West casting hoist reaches high arrival deck"))yield return w;foreach(var w in Board(lift))yield return w;foreach(var w in Until(()=>lift.CurrentPosition.y<2.9f,30,"West casting hoist reaches shop floor"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.y<5.3f,"Actual downward hoist carries passenger to shop floor");
        foreach(var t in new[]{(-74.5f,4.74f,true),(-71.3f,4.74f,false),(-69.3f,2.74f,false),(-58f,2.74f,false),(-46.5f,2.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("bell-foundry-floor-west"),"Actual continuous lower shop floor earns reserve");
        // Combat independently earns and tests this exact permit. Seed only in
        // this geometry fixture to avoid replaying the entire boss encounter.
        PlayerData.TryGrantUniqueInventoryItem(GarrisonBellwright.PassageItem);SceneManager.LoadScene(Room);yield return 2.4;Isolate();Check(Boss()!=null&&Boss().Stage==Stage.Defeated,"Verified victory fixture opens physical shutters for alternative route");Place(-5.5f,2.74f);yield return .5;
        foreach(var t in new[]{(-2.5f,4.74f,true),(1.2f,4.74f,false),(3.2f,2.74f,false),(21f,2.74f,false),(3.2f,2.74f,false),(-1f,4.74f,true),(1.2f,4.74f,false),(6.5f,6.74f,true),(9.5f,6.74f,false),(15.5f,8.74f,true),(18.5f,8.74f,false),(24.5f,10.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("bell-foundry-floor-east"),"Actual far casting floor earns reserve");
        var carriage=All<MovingPlatform2D>().Single(m=>m.name=="Three-point casting carriage");foreach(var w in Until(()=>Vector2.Distance(carriage.CurrentPosition,new Vector2(29,8.5f))<.35f,32,"Casting carriage arrives at low berth"))yield return w;foreach(var w in Board(carriage))yield return w;foreach(var w in Until(()=>carriage.CurrentPosition.y>=15.1f&&carriage.CurrentPosition.x>28.6f,18,"Carriage lifts vertically to bend in its route"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.y>17,"Actual passenger survives vertical portion");foreach(var w in Until(()=>carriage.CurrentPosition.y>21.1f&&carriage.CurrentPosition.x<21.7f,18,"Carriage traverses diagonal to actual high berth"))yield return w;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-carriage.CurrentPosition.x)<2.6f&&Hero().transform.position.y>22.7f,"Real angled passenger ride reaches high mold gallery");
        foreach(var t in new[]{(18.2f,24.74f,true),(14.5f,24.74f,false),(7.3f,26.74f,true),(5.4f,26.74f,false),(-1f,28.74f,true),(.8f,28.74f,false),(6.5f,31.74f,true),(9.5f,31.74f,false),(15.5f,33.74f,true),(18.5f,33.74f,false),(24.5f,35.74f,true),(28.7f,35.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("bell-foundry-high-cache")&&PlayerData.HasCollectedCoinPickup("bell-foundry-floor-west"),"Actual upper switchback earns alarm reserve and earlier reserve persists");foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Wall&&Hero().isGrounded,"Entire continuous far route reaches true earned exit");
    }
    static IEnumerable<double> Board(MovingPlatform2D mover){double end=EditorApplication.timeSinceStartup+6;while(Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)>.28f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Board timeout: "+mover.name);Keys(Hero().transform.position.x<mover.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return .85;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-mover.CurrentPosition.y-2.24f)<.9f,"Actual jump boards "+mover.name);}
    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+18;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.28f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual movement timeout "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.28f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(y-start.y)>9?2.7:1.05;var p=Hero().transform.position;if(Hero().isGrounded&&Mathf.Abs(p.y-y)<.5f&&Mathf.Abs(p.x-x)>=1&&Mathf.Abs(p.x-x)<2.1f){double settle=EditorApplication.timeSinceStartup+2;while(Mathf.Abs(Hero().transform.position.x-x)>.30f){if(EditorApplication.timeSinceStartup>settle)throw new InvalidOperationException("Actual same-platform corrective motion timeout");Keys(Hero().transform.position.x<x?Key.D:Key.A);InputSystem.Update();yield return .02;}Keys();InputSystem.Update();yield return .15;p=Hero().transform.position;}Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual movement landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .18;}
    static IEnumerable<double> Attack(bool upward){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();var s=new GamepadState{leftStick=upward?Vector2.up:Vector2.zero}.WithButton(GamepadButton.West);InputSystem.QueueStateEvent(pad,s);InputSystem.Update();foreach(var w in AttackState(true))yield return w;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();foreach(var w in AttackState(false))yield return w;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string title){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(title+" timed out");yield return .035;}Check(true,title);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())if(!(e is GarrisonBellwright))e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    // Test only: wait for the actual gameplay attack to begin and finish, rather
    // than assuming that a wall-clock delay equals simulated seconds.
    static readonly System.Reflection.FieldInfo AttackFlag=typeof(JonCharacterController).GetField("isAttacking",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static readonly System.Reflection.FieldInfo UpwardFlag=typeof(JonCharacterController).GetField("isUpSlashing",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    // At a sub-unit stopping tolerance the last movement correction might face
    // away. Turn toward the actual target via real input, not transform writes.
    static IEnumerable<double> Face(float target)
    {
        float dir=Mathf.Sign(target-Hero().transform.position.x);
        if(Mathf.Abs(target-Hero().transform.position.x)<.05f)yield break;
        if(Mathf.Sign(Hero().transform.localScale.x)==dir)yield break;
        Keys(dir>0?Key.D:Key.A);InputSystem.Update();double end=EditorApplication.timeSinceStartup+.6;
        while(Mathf.Sign(Hero().transform.localScale.x)!=dir){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Real facing input did not turn Robin");yield return .016;}
        Keys();InputSystem.Update();yield return .08;Check(Mathf.Sign(Hero().transform.localScale.x)==dir,"Actual directional input faces intended sword target");
    }
    static bool ActualAttackActive()=>Hero()!=null&&((bool)AttackFlag.GetValue(Hero())||(bool)UpwardFlag.GetValue(Hero()));
    static IEnumerable<double> AttackState(bool active){double end=EditorApplication.timeSinceStartup+3;while(ActualAttackActive()!=active){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual sword state did not become "+active);yield return .016;}}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool yes,string title){if(!yes)throw new InvalidOperationException(title);Debug.Log("Bell Foundry QA: "+title);}
    static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
