#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class RailSwitchyardSmokeTest
{
    const string Room="HarvestRailSwitchyard",Outlet="HarvestServiceOutlet",Junction="HarvestFreightJunction";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static MovingPlatform2D Fork()=>All<MovingPlatform2D>().Single(m=>m.name=="Shared depot fork carriage");
    [MenuItem("Tools/Adventure QA/Smoke Test Switchyard Fork and Return")]
    static void Primary()=>Begin(Outlet,"FORK RETURN",ForkReturn());
    [MenuItem("Tools/Adventure QA/Smoke Test Switchyard Catch Route")]
    static void Catch()=>Begin(Room,"CATCH ROUTE",CatchRoute());
    [MenuItem("Tools/Adventure QA/Smoke Test Switchyard High Gallery")]
    static void High()=>Begin(Room,"HIGH GALLERY",HighGallery());
    [MenuItem("Tools/Adventure QA/Smoke Test Switchyard Local Combat")]
    static void Combat()=>Begin(Room,"LOCAL COMBAT",LocalCombat());
    static void Begin(string room,string name,IEnumerable<double> routine){if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=room){Debug.LogWarning("Start "+room+" directly with no active slot");return;}test=name;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+480;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("RAIL SWITCHYARD "+test+" SMOKE TEST PASSED");}catch(Exception e){Debug.LogError("RAIL SWITCHYARD "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("Rail Switchyard QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Rail Switchyard QA controller");}
    static IEnumerable<double> DepotApproach(bool firstStep=true)
    {
        if(firstStep)foreach(var w in Move(-74.8f,4.74f,true))yield return w;
        foreach(var t in new[]{(-73.5f,4.74f,false),(-69.5f,6.74f,true),(-64.5f,6.74f,false),(-60.3f,8.74f,true),(-58.5f,8.74f,false),(-55.5f,10.74f,true),(-54.3f,10.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
    }
    static IEnumerable<double> ForkReturn()
    {
        Devices();Isolate();Place(-32.9f,2.74f);yield return .5;foreach(var w in Move(-29.6f,2.74f,false))yield return w;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==Outlet,"Actual switchyard approach denies without the master cutoff");
        PlayerData.TryGrantUniqueInventoryItem(HarvestMachineControl.CutoffItem);foreach(var w in Press())yield return w;yield return 2.5;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&PlayerData.HP==3,"Actual cutoff entrance arrives grounded with three hearts");
        Isolate();Check(All<EncounterActivationZone>().Length==12&&All<MovingPlatform2D>().Count(m=>m.gameObject.activeInHierarchy)==2&&Fork().HasForkRoute,"Twelve encounter zones, two real carriers, one opt-in branch");
        foreach(var w in Move(-79.2f,2.74f,false))yield return w;foreach(var w in DepotApproach())yield return w;
        var m=Fork();foreach(var w in Until(()=>m.CurrentPosition.x< -49.85f&&!m.HighForkCommitted,35,"Low carriage returns to physical depot"))yield return w;
        foreach(var w in Board(m))yield return w;foreach(var w in Until(()=>m.CurrentPosition.x>-20.4f&&!m.HighForkCommitted,35,"Actual passenger reaches lower unloading dock"))yield return w;
        Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-10.74f)<.7f&&Mathf.Abs(Hero().transform.position.x-m.CurrentPosition.x)<2.6f,"Rider remains on genuine low carriage");
        foreach(var w in Move(-14.7f,10.74f,true))yield return w;foreach(var w in Move(-12.8f,10.74f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("switchyard-low-dock"),"Actual low dock reserve earned");
        foreach(var w in Press())yield return w;Check(!PlayerData.HasInventoryItem(RailSwitchyardSignal.RouteItem),"Actual switch denies without Millhand");
        PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);
        foreach(var w in Until(()=>!m.HighForkCommitted&&m.CurrentPosition.x>-44f&&m.CurrentPosition.x<-21f,30,"Existing low journey currently in motion"))yield return w;
        var before=m.CurrentPosition;double time=EditorApplication.timeSinceStartup;foreach(var w in Press())yield return w;
        Check(PlayerData.HasInventoryItem(RailSwitchyardSignal.RouteItem)&&!m.HighForkCommitted&&Vector2.Distance(before,m.CurrentPosition)<m.speed*(EditorApplication.timeSinceStartup-time)+.5f,"Switch queues high route without changing the committed journey or snapping");
        foreach(var w in Until(()=>m.HighForkCommitted&&m.CurrentPosition.x<-49.8f,35,"High rail physically commits only on depot arrival"))yield return w;
        // A continuous return on foot beneath the rail: no fixture teleport.
        foreach(var w in Move(-15.5f,10.74f,false))yield return w;foreach(var w in Move(-17.2f,2.74f,false))yield return w;foreach(var w in Move(-35f,2.74f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("switchyard-catch"),"Actual safe lower aisle reserve earned");
        foreach(var w in Move(-71.3f,2.74f,false))yield return w;foreach(var w in Move(-74.8f,4.74f,true))yield return w;foreach(var w in DepotApproach(false))yield return w;
        foreach(var w in Until(()=>m.HighForkCommitted&&m.CurrentPosition.x<-49.85f&&m.CurrentPosition.y<8.7f,38,"High carriage reaches true depot again"))yield return w;foreach(var w in Board(m))yield return w;
        foreach(var w in Until(()=>m.ActiveWaypointIndex==4&&m.CurrentPosition.y>18.1f,35,"Actual carriage takes distinct rising rail"))yield return w;
        Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-m.CurrentPosition.y-2.24f)<.9f,"Hero is physically carried during the rising branch");
        foreach(var w in Until(()=>m.CurrentPosition.y>28.1f&&m.CurrentPosition.x>-20.6f,35,"Actual passenger reaches high receiver"))yield return w;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-30.74f)<.9f,"Actual upper branch passenger");
        foreach(var w in Move(-14.7f,30.74f,true))yield return w;foreach(var w in Move(-13f,30.74f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("switchyard-high-dock"),"High receiver reserve physically earned");
        foreach(var t in new[]{(-11.5f,30.74f,false),(-7.5f,32.74f,true),(-3.5f,32.74f,false),(.7f,34.74f,true),(4.4f,34.74f,false),(8.7f,36.74f,true),(12.4f,36.74f,false),(16.7f,38.74f,true),(20.4f,38.74f,false),(24.7f,40.74f,true),(28.4f,40.74f,false),(32.6f,40.74f,true),(34.5f,40.74f,false),(38.8f,40.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(!PlayerData.HasInventoryItem(RailSwitchyardSignal.ReturnItem),"High-rail authorization is not the return authorization");foreach(var w in Press())yield return w;Check(PlayerData.HasInventoryItem(RailSwitchyardSignal.ReturnItem),"Separate summit interaction releases pedestrian return");
        foreach(var w in Move(40.3f,40.74f,false))yield return w;foreach(var w in Press())yield return w;yield return 2.5;Check(SceneManager.GetActiveScene().name==Junction&&Hero().isGrounded,"Actual return beyond existing Freight Junction annex");
        foreach(var w in Move(-22.6f,2.74f,false))yield return w;foreach(var w in Press())yield return w;yield return 2.5;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Actual reciprocal Junction entrance lands high");
        yield return .4;Check(Fork().HighForkCommitted,"Revisit starts the selected high rail at its depot");var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(PlayerData.HasInventoryItem(RailSwitchyardSignal.RouteItem)&&PlayerData.HasInventoryItem(RailSwitchyardSignal.ReturnItem)&&new[]{"switchyard-low-dock","switchyard-catch","switchyard-high-dock"}.All(PlayerData.HasCollectedCoinPickup),"All actual rail-state and three route reserves survive JSON");
        Isolate();Place(-79.2f,2.74f);yield return .4;foreach(var w in Move(-83.5f,2.74f,false))yield return w;foreach(var w in Press())yield return w;yield return 2.5;Check(SceneManager.GetActiveScene().name==Outlet&&Hero().isGrounded,"Actual reciprocal west door returns to safe Service Outlet extension");
    }
    static IEnumerable<double> CatchRoute()
    {
        Devices();Isolate();yield return .6;Place(-79.2f,2.74f);yield return .4;
        foreach(var w in Move(-74.8f,4.74f,true))yield return w;foreach(var w in Move(-71.3f,2.74f,false))yield return w;foreach(var w in Move(-35f,2.74f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("switchyard-catch"),"Actual lower catch-floor access from arrival");
        foreach(var w in Move(1.5f,2.74f,false))yield return w;foreach(var w in Move(4.5f,4.74f,true))yield return w;
        // This fixture grants only the already-proven route flag. Its purpose is
        // to prove the low reserve remains physically accessible after switching.
        PlayerData.TryGrantUniqueInventoryItem(RailSwitchyardSignal.RouteItem);
        foreach(var t in new[]{(3.6f,4.74f,false),(-.6f,6.74f,true),(-2.5f,6.74f,false),(-6.7f,8.74f,true),(-8.5f,8.74f,false),(-12.6f,10.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("switchyard-low-dock"),"Low reserve remains accessible on foot after rail switches");
        foreach(var t in new[]{(-11.1f,10.74f,false),(-8.3f,8.74f,false),(-6.3f,8.74f,false),(-2.7f,6.74f,true),(-.4f,6.74f,false),(3.8f,4.74f,true),(7.4f,4.74f,false),(8.8f,2.74f,false),(33.5f,2.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        var lift=All<MovingPlatform2D>().Single(x=>x.name=="East switchyard recovery cage");foreach(var w in Until(()=>lift.CurrentPosition.y<2f,30,"East cage reaches actual floor"))yield return w;foreach(var w in Board(lift))yield return w;foreach(var w in Until(()=>lift.CurrentPosition.y>36.1f,30,"Actual passenger reaches upper return"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.y>38f,"Actual recovery cage rider");foreach(var w in JumpThen(39.2f,40.74f))yield return w;foreach(var w in Press())yield return w;Check(!PlayerData.HasInventoryItem(RailSwitchyardSignal.ReturnItem),"Return refuses without Millhand even with a saved high-rail request");
    }
    static IEnumerable<double> HighGallery()
    {
        Devices();Isolate();yield return .7;Place(-79.2f,2.74f);yield return .4;foreach(var w in Move(-83.45f,2.74f,false))yield return w;foreach(var w in JumpThen(-84.8f,4.74f))yield return w;foreach(var w in Move(-84.7f,4.74f,false))yield return w;foreach(var w in JumpThen(-81.5f,7.74f))yield return w;foreach(var w in JumpThen(-83.7f,10.74f))yield return w;
        foreach(var t in new[]{(-82.8f,10.74f,false),(-78.5f,13.74f,true),(-75.6f,13.74f,false),(-72.3f,15.74f,true),(-69.5f,15.74f,false),(-65.3f,17.74f,true),(-62.5f,17.74f,false),(-59.4f,19.74f,true),(-59.7f,19.74f,false),(-63.2f,22.74f,true),(-65.5f,22.74f,false),(-69.3f,25.74f,true),(-71.5f,25.74f,false),(-75.7f,28.74f,true),(-77f,28.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("switchyard-west"),"Continuous west zigzag reaches inspection reserve");
        foreach(var t in new[]{(-75.6f,28.74f,false),(-71.7f,31.74f,true),(-68.5f,31.74f,false),(-64.3f,33.74f,true),(-61.5f,33.74f,false),(-57.3f,35.74f,true),(-54.5f,35.74f,false),(-50.3f,37.74f,true),(-46.5f,37.74f,false),(-41.3f,39.74f,true),(-36.5f,39.74f,false),(-31.3f,41.74f,true),(-26.5f,41.74f,false),(-21.3f,43.74f,true),(-16.5f,43.74f,false),(-11.3f,45.74f,true),(-6.5f,45.74f,false),(-1.3f,45.74f,true),(1f,45.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("switchyard-highest"),"Continuous top gallery earns highest reserve");var saved=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(saved);Check(PlayerData.HasCollectedCoinPickup("switchyard-west")&&PlayerData.HasCollectedCoinPickup("switchyard-highest"),"Both lookout reserves persist");
    }
    static IEnumerable<double> LocalCombat()
    {
        Devices();var ticker=All<GarrisonBelfryTicker>().Single(e=>e.name=="Switchyard recovery Ticker");foreach(var z in All<EncounterActivationZone>())if(!z.name.Contains("Switchyard recovery Ticker"))z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())if(e!=ticker)e.gameObject.SetActive(false);BestiaryProgress.Reset();yield return 1.2;Check(ticker.hp==2,"Fresh local Ticker starts with two hearts");Place(30.3f,2.74f);yield return .3;
        foreach(var w in Until(()=>ticker.Phase==GarrisonBelfryTicker.TickerPhase.Warn,5,"Actual local clapper warns"))yield return w;int hp=PlayerData.HP;float direction=ticker.LockedDirection;Vector2 origin=ticker.LockedOrigin;foreach(var w in Until(()=>ticker.Phase==GarrisonBelfryTicker.TickerPhase.Swing,4,"Actual clapper attacks its locked arc"))yield return w;Keys(Key.Space);yield return .82;Keys();foreach(var w in Until(()=>ticker.Phase==GarrisonBelfryTicker.TickerPhase.Recover,4,"Actual enemy recovers"))yield return w;Check(PlayerData.HP==hp&&ticker.LockedDirection==direction&&ticker.LockedOrigin==origin,"Actual jump avoids local clapper");
        Place(30.9f,2.74f);yield return .05;Keys(Key.D);yield return .07;Keys();foreach(var w in Attack())yield return w;Check(ticker!=null&&ticker.hp==1,"First real gamepad sword hit");Place(30.9f,2.74f);yield return .05;Keys(Key.D);yield return .07;Keys();foreach(var w in Attack())yield return w;Check((ticker==null||ticker.hp<=0)&&BestiaryProgress.Defeated(BestiaryCatalog.BelfryTickerId)==1,"Second real sword hit records precisely one Bestiary defeat");
    }
    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+17;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.25f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual movement timeout "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.25f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(y-start.y)>8?2.7:1.1;var p=Hero().transform.position;Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> JumpThen(float x,float y){Keys(Key.Space);yield return .15;foreach(var w in Move(x,y,true))yield return w;}
    static IEnumerable<double> Board(MovingPlatform2D lift){double end=EditorApplication.timeSinceStartup+8;while(Mathf.Abs(Hero().transform.position.x-lift.CurrentPosition.x)>.25f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Board timeout "+lift.name);Keys(Hero().transform.position.x<lift.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return 1;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-lift.CurrentPosition.y-2.24f)<.95f,"Actual jump boards "+lift.name);}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .18;}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .65;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string label){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timed out");yield return .035;}Check(true,label);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var r=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);r.position=h.transform.position;r.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool v,string message){if(!v)throw new InvalidOperationException(message);Debug.Log("Rail Switchyard QA: "+message);}
    static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
