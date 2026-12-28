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
using Stage=HarvestReclaimer.ReclaimerStage;

public static class HarvestRejectSmokeTest
{
    const string Room="HarvestRejectFoundry",Office="HarvestPersonnelOffice",Junction="HarvestFreightJunction";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static HarvestReclaimer Boss()=>All<HarvestReclaimer>().SingleOrDefault();
    [MenuItem("Tools/Scene Map/Smoke Test Reject Foundry Combat")]
    static void StartCombat()=>Begin(Office,"COMBAT",Fight());
    [MenuItem("Tools/Scene Map/Smoke Test Reject Foundry High Routes")]
    static void StartHigh()=>Begin(Room,"HIGH ROUTES",High());
    static void Begin(string requested,string label,IEnumerable<double> routine)
    {if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=requested){Debug.LogWarning("Start "+requested+" directly in Play Mode without active save.");return;}test=label;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.7;deadline=next+330;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("REJECT FOUNDRY "+test+" SMOKE TEST PASSED");}catch(Exception ex){Debug.LogError("REJECT FOUNDRY "+test+" SMOKE TEST FAILED: "+ex+" hero="+Hero()?.transform.position+" boss="+Boss()?.Stage);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("FoundryQAKeyboard");pad=InputSystem.AddDevice<Gamepad>("FoundryQAController");}
    static void FixtureAbilities(){PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);PlayerData.TryGrantUniqueInventoryItem(HarvestMachineControl.FreightWatchKey);}
    static IEnumerable<double> Fight()
    {
        Devices();Place(-40.4f,2.74f);yield return .45;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==Office,"Actual foundry door requires Millhand");FixtureAbilities();foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Actual Personnel Office passage arrives safely");var boss=Boss();Check(All<EncounterActivationZone>().Length==10&&boss!=null&&boss.Stage==Stage.Waiting&&!boss.leftArenaGate.activeInHierarchy&&boss.rightArenaGate.activeInHierarchy,"Ten ordinary encounters plus dormant guardian; physical far shutter blocks bypass");Isolate();BestiaryProgress.Reset();Check(!PlayerData.HasInventoryItem(BossRewardUpgrades.ReclaimerHeart)&&All<BossRewardToken>().Length==0,"No boss trophy prior to actual victory.");
        Place(28.7f,34.74f);yield return .35;foreach(var w in Press())yield return w;yield return .35;Check(SceneManager.GetActiveScene().name==Room&&!PlayerData.HasInventoryItem(HarvestReclaimer.PassageItem),"Actual far doorway denies exit before victory");Place(-79.2f,2.74f);yield return .5;
        foreach(var t in new[]{(-78f,2.74f,false),(-74.5f,4.74f,true),(-71.3f,4.74f,false),(-69.3f,2.74f,false),(-46.5f,2.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;var anchor=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(anchor);Check(anchor.hasCheckpointRespawnPosition&&Mathf.Abs(anchor.checkpointRespawnPosition.x+46.5f)<.35f,"Actual lower route arrives at pre-arena recovery anchor");
        foreach(var w in Move(-39.6f,2.74f,false))yield return w;Check(boss.Stage!=Stage.Waiting&&boss.leftArenaGate.activeInHierarchy&&boss.rightArenaGate.activeInHierarchy,"Actual arena entry closes both physical shutters");float locked=boss.LockedX;int hp=PlayerData.HP;Keys(Key.D);yield return .75;Keys();foreach(var w in Until(()=>boss.Stage==Stage.BrakeWindow,5,"First falling weight ends at calibration window"))yield return w;Check(PlayerData.HP==hp&&Mathf.Abs(boss.LockedX-locked)<.01f&&boss.DropsLaunched==1,"Actual movement escapes a committed fixed counterweight");
        foreach(var w in Until(()=>boss.Stage==Stage.Warning,13,"Unpulled brake times out and new marked column starts"))yield return w;foreach(var w in Until(()=>PlayerData.HP<hp,5,"Actual stationary player is hit by falling counterweight"))yield return w;Check(PlayerData.HP==hp-1&&boss.HasDamagedDrop,"Committed weight costs exactly one heart");yield return 1.15;if(PlayerData.HP>1)PlayerData.RemoveEnvironmentalHP(PlayerData.HP-1);Check(PlayerData.HP==1,"Isolated one-heart death fixture prepared");foreach(var w in Until(()=>boss.Stage==Stage.Waiting,18,"Actual subsequent weight kills player and resets arena"))yield return w;yield return 3.5;boss=Boss();Isolate();Check(boss!=null&&boss.Stage==Stage.Waiting&&boss.hp==boss.InitialHealth&&!boss.leftArenaGate.activeInHierarchy&&boss.rightArenaGate.activeInHierarchy&&PlayerData.HP==PlayerData.MaxHP&&Hero().transform.position.x<-43,"Real death returns to retry anchor with guardian fully reset and far shield still locked");Check(!PlayerData.HasInventoryItem(HarvestReclaimer.PassageItem)&&BestiaryProgress.Defeated(BestiaryCatalog.ReclaimerId)==0,"Failed trial grants no passage or defeat");
        foreach(var w in Move(-39.6f,2.74f,false))yield return w;Place(-29.1f,2.74f);Keys(Key.D);yield return .08;Keys();foreach(var w in Attack())yield return w;Check(boss.hp==boss.InitialHealth,"Actual sword hit against armored engine is ignored");
        bool half=false,doubleDrop=false,doubleBrake=false,wrongDenied=false;int hits=0;
        while(boss!=null&&boss.hp>0)
        {
            if(boss.Stage==Stage.Exposed){foreach(var w in Until(()=>boss.Stage!=Stage.Exposed,9,"Wait for next calibration cycle"))yield return w;}
            int before=PlayerData.HP;foreach(var w in DodgeToBrake(boss))yield return w;Check(PlayerData.HP==before,"Actual successive weight dodges cost no hearts");
            if(boss.Enraged&&!doubleDrop){Check(boss.DropsLaunched==2,"Half health creates two genuine marked falling weights");doubleDrop=true;}
            if(!wrongDenied)
            {
                int wrong=1-boss.RequiredBrake;foreach(var w in Move(boss.brakes[wrong].position.x,2.74f,false))yield return w;int remain=boss.RemainingBrakes;foreach(var w in Press())yield return w;Check(boss.Stage==Stage.BrakeWindow&&boss.RemainingBrakes==remain,"Actual wrong brake interaction cannot expose armor");wrongDenied=true;
            }
            bool doubleNow=boss.RemainingBrakes==2;int count=0;
            while(boss.Stage==Stage.BrakeWindow)
            {
                int b=boss.RequiredBrake;int remaining=boss.RemainingBrakes;foreach(var w in Move(boss.brakes[b].position.x,2.74f,false))yield return w;foreach(var w in Press())yield return w;Check(boss.RemainingBrakes==remaining-1,"Actual Millhand pulls lit calibration brake "+b);count++;if(remaining>1)Check(boss.Stage==Stage.BrakeWindow&&boss.RequiredBrake==1-b,"First half-phase brake lights the opposite side instead of releasing armor");
            }
            Check(boss.Stage==Stage.Exposed,"Only completed real brake sequence opens shield");if(doubleNow){Check(count==2,"Both real opposite brakes required in phase two");doubleBrake=true;}
            float strikeX=Hero().transform.position.x<boss.transform.position.x?-29.1f:-21.9f;foreach(var w in Move(strikeX,2.74f,false))yield return w;
            for(int i=0;i<3&&boss!=null&&boss.hp>0&&boss.Stage==Stage.Exposed&&boss.StageRemaining>1.05f;i++)
            {
                int old=boss.hp;foreach(var w in Attack())yield return w;hits++;Check(boss==null||boss.hp==old-1,"Actual sword strike "+hits+" lowers exposed Reclaimer health");
                if(boss!=null&&boss.Enraged&&!half){half=true;break;}
            }
        }
        yield return .45;Check(hits==10&&half&&doubleDrop&&doubleBrake&&PlayerData.HasInventoryItem(HarvestReclaimer.PassageItem)&&PlayerData.HasCompletedGauntlet(new[]{HarvestReclaimer.CompletionKey})&&BestiaryProgress.Defeated(BestiaryCatalog.ReclaimerId)==1,"Ten genuine sword hits, both phases and permanent unique defeat reward");Check(BestiaryPortraits.Get(BestiaryCatalog.ReclaimerId)!=null,"Original Reclaimer portrait exists");
        if(!PlayerData.HasInventoryItem(BossRewardUpgrades.ReclaimerHeart)){var trophy=All<BossRewardToken>().SingleOrDefault();Check(trophy!=null&&trophy.Item==BossRewardUpgrades.ReclaimerHeart,"Actual victory produces physical unique boss trophy, not an automatic grant.");foreach(var w in Move(-25.5f,2.74f,false))yield return w;yield return .2;}
        Check(PlayerData.GetInventoryItemCount(BossRewardUpgrades.ReclaimerHeart)==1&&TravelEquipment.Manifest().Contains(BossRewardUpgrades.Rewards.Single(x=>x.Item==BossRewardUpgrades.ReclaimerHeart).Name),"Actual walk collects unique boss trophy with equipment entry.");
        Keys(Key.P);yield return .3;Keys();yield return .15;Keys(Key.B);yield return .4;Keys();var ui=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement;Check(Time.timeScale==0&&ui.Q("BestiaryOverlay")!=null&&ui.Q("bestiarystep-"+BestiaryCatalog.ReclaimerId)!=null,"Paused guide contains the discovered target row; initial selection="+ui.Q<Label>("BestiarySelectedName")?.text);
        // Other visible species can be legitimately discovered during prewarmed arrival or retry. Browse the actual menu rather than requiring the target to be its initial row.
        for(int i=0;i<BestiaryCatalog.Species.Count&&ui.Q<Label>("BestiarySelectedName")?.text!="The Reclaimer";i++){Keys(Key.DownArrow);yield return .22;Keys();yield return .15;}
        Check(Time.timeScale==0&&ui.Q<Label>("BestiarySelectedName")?.text=="The Reclaimer"&&ui.Q<Label>("BestiaryDefeatedCount")?.text=="DEFEATED  1","Pause Bestiary shows original guardian and one defeated count");Keys(Key.Escape);yield return .25;Keys();yield return .15;Keys(Key.P);yield return .25;Keys();Check(Time.timeScale>0,"Pause returns to gameplay");
        foreach(var w in Move(-6.6f,2.74f,false))yield return w;foreach(var w in RightRoute())yield return w;
        foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Junction&&Hero().isGrounded,"Actual earned exit reaches Freight Junction");Place(-36.4f,2.74f);yield return .45;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Hero().transform.position.y>33&&Boss()!=null&&Boss().Stage==Stage.Defeated&&!Boss().gameObject.activeInHierarchy,"Actual reciprocal return reaches high shelf, guardian remains defeated");
        Isolate();Place(-83.84f,2.74f);yield return .45;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Office&&Hero().isGrounded,"Original reciprocal door returns to Personnel Office");var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(PlayerData.GetInventoryItemCount(BossRewardUpgrades.ReclaimerHeart)==1&&PlayerData.HasInventoryItem(HarvestReclaimer.PassageItem)&&BestiaryProgress.Defeated(BestiaryCatalog.ReclaimerId)==1&&PlayerData.HasCollectedHealthPickup("harvest-foundry-heart-01")&&PlayerData.HasCollectedCoinPickup("foundry-floor-reserve")&&PlayerData.HasCollectedCoinPickup("foundry-high-reserve"),"Victory, one-time heart and earned caches survive JSON");
    }
    static IEnumerable<double> DodgeToBrake(HarvestReclaimer boss)
    {
        double end=EditorApplication.timeSinceStartup+13;while(boss.Stage!=Stage.BrakeWindow)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Counterweight dodge timed out");
            if((boss.Stage==Stage.Warning||boss.Stage==Stage.Falling)&&Mathf.Abs(Hero().transform.position.x-boss.LockedX)<2.1f)
            {Keys(Hero().transform.position.x<-25.5f?Key.D:Key.A);yield return .62;Keys();}else yield return .04;
        }
    }
    static IEnumerable<double> High()
    {
        Devices();FixtureAbilities();Isolate();Place(-78.4f,2.74f);yield return .4;var lift=All<MovingPlatform2D>().Single(m=>m.name=="West inspection lift");foreach(var w in Until(()=>Mathf.Abs(lift.CurrentPosition.y-2.5f)<.35f,27,"West inspection lift returns to floor"))yield return w;foreach(var w in Board(lift))yield return w;foreach(var w in Until(()=>lift.CurrentPosition.y>=13.1f,25,"West inspection lift reaches upper gallery"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.y>14.5f&&Mathf.Abs(Hero().transform.position.y-lift.CurrentPosition.y-2.24f)<.9f,"Physical west lift carries passenger");
        foreach(var t in new[]{(-73.6f,16.74f,true),(-70.8f,16.74f,false),(-64f,18.74f,true),(-61.6f,18.74f,false),(-55.5f,20.74f,true),(-52.6f,20.74f,false),(-47.5f,22.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("foundry-west-payroll"),"Actual high gallery collects payroll reserve");
        foreach(var w in Move(-43.6f,2.74f,false))yield return w;Check(Hero().isGrounded&&Boss().Stage==Stage.Waiting,"Actual recoverable drop reaches even floor before arena");
        // Section fixture: the separate actual combat trial must earn this flag.
        PlayerData.TryGrantUniqueInventoryItem(HarvestReclaimer.PassageItem);SceneManager.LoadScene(Room);yield return 2.1;Isolate();Check(Boss().Stage==Stage.Defeated,"Verified victory fixture opens both shields for isolated upper geometry trial");Place(-6.6f,2.74f);yield return .6;foreach(var w in RightRoute())yield return w;Check(PlayerData.HasCollectedCoinPickup("foundry-west-payroll"),"West reserve survives actual room reload");
    }
    static IEnumerable<double> RightRoute()
    {
        foreach(var t in new[]{(-2.5f,4.74f,true),(1.2f,4.74f,false),(3.2f,2.74f,false),(21f,2.74f,false),(3.2f,2.74f,false),(-1f,4.74f,true),(1.2f,4.74f,false),(6.5f,6.74f,true),(9.5f,6.74f,false),(15.5f,8.74f,true),(18.5f,8.74f,false),(24.5f,10.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("foundry-floor-reserve"),"Actual alternate east floor earns reject cache");
        var lift=All<MovingPlatform2D>().Single(m=>m.name=="East reject cargo lift");foreach(var w in Until(()=>Mathf.Abs(lift.CurrentPosition.y-8.5f)<.35f,30,"East lift reaches lower deck"))yield return w;foreach(var w in Board(lift))yield return w;foreach(var w in Until(()=>lift.CurrentPosition.y>=21.1f,28,"East lift reaches upper deck"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.y>22.8f&&Mathf.Abs(Hero().transform.position.y-lift.CurrentPosition.y-2.24f)<.9f,"Actual east cargo lift carries passenger to high deck");
        foreach(var t in new[]{(23.7f,22.74f,true),(22.5f,22.74f,false),(16.5f,24.74f,true),(13.5f,24.74f,false),(7.5f,26.74f,true),(8f,26.74f,false),(4.5f,26.74f,false),(-2f,28.74f,true),(1.4f,28.74f,false),(8f,30.74f,true),(10.5f,30.74f,false),(15.5f,32.74f,true),(18.5f,32.74f,false),(24.3f,34.74f,true),(25.2f,34.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("foundry-high-reserve")&&PlayerData.HasCollectedHealthPickup("harvest-foundry-heart-01")&&PlayerData.MaxHP==4,"Actual upper loop earns high reserve and one permanent heart");foreach(var w in Move(28.7f,34.74f,false))yield return w;
    }
    static IEnumerable<double> Board(MovingPlatform2D mover){double end=EditorApplication.timeSinceStartup+5;while(Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)>.28f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Board timeout");Keys(Hero().transform.position.x<mover.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return .85;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-mover.CurrentPosition.y-2.24f)<.9f,"Actual jump boards "+mover.name);}
    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+18;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.28f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual movement timeout "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.28f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(y-start.y)>9?2.7:1.05;var p=Hero().transform.position;if(Hero().isGrounded&&Mathf.Abs(p.y-y)<.5f&&Mathf.Abs(p.x-x)>=1&&Mathf.Abs(p.x-x)<2.1f){double settle=EditorApplication.timeSinceStartup+2;while(Mathf.Abs(Hero().transform.position.x-x)>.30f){if(EditorApplication.timeSinceStartup>settle)throw new InvalidOperationException("Actual same-platform corrective motion timeout");Keys(Hero().transform.position.x<x?Key.D:Key.A);InputSystem.Update();yield return .02;}Keys();InputSystem.Update();yield return .15;p=Hero().transform.position;}Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual movement landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .18;}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();foreach(var w in AttackState(true))yield return w;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();foreach(var w in AttackState(false))yield return w;}
    static IEnumerable<double> Until(Func<bool> cond,double duration,string s){double end=EditorApplication.timeSinceStartup+duration;while(!cond()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(s+" timeout");yield return .04;}Check(true,s);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())if(!(e is HarvestReclaimer))e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    // Test only: wait for the actual gameplay attack to begin and finish, rather
    // than assuming that a wall-clock delay equals simulated seconds.
    static readonly System.Reflection.FieldInfo AttackFlag=typeof(JonCharacterController).GetField("isAttacking",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static readonly System.Reflection.FieldInfo UpwardFlag=typeof(JonCharacterController).GetField("isUpSlashing",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic);
    static bool ActualAttackActive()=>Hero()!=null&&((bool)AttackFlag.GetValue(Hero())||(bool)UpwardFlag.GetValue(Hero()));
    static IEnumerable<double> AttackState(bool active){double end=EditorApplication.timeSinceStartup+3;while(ActualAttackActive()!=active){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual sword state did not become "+active);yield return .016;}}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool yes,string label){if(!yes)throw new InvalidOperationException(label);Debug.Log("Foundry QA: "+label);}
    static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
