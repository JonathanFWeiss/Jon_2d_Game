#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class ProofingCarouselSmokeTest
{
    const string Room="YeastProofingCarousel",Nursery="YeastCultureNursery",Vault="YeastStarterVault",Return="YeastCarouselReturn";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static MovingPlatform2D Mover(string name)=>All<MovingPlatform2D>().Single(m=>m.name==name);
    [MenuItem("Tools/Adventure QA/Smoke Test Carousel Transfer and Return")]
    static void Primary()=>Begin(Nursery,"TRANSFER RETURN",Transfer());
    [MenuItem("Tools/Adventure QA/Smoke Test Carousel Catch Route")]
    static void Catch()=>Begin(Room,"CATCH ROUTE",CatchRoute());
    [MenuItem("Tools/Adventure QA/Smoke Test Carousel High Lookout")]
    static void High()=>Begin(Room,"HIGH LOOKOUT",HighRoute());
    [MenuItem("Tools/Adventure QA/Smoke Test Carousel Local Combat")]
    static void Combat()=>Begin(Room,"LOCAL COMBAT",LocalCombat());
    static void Begin(string room,string label,IEnumerable<double> routine)
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=room){Debug.LogWarning("Start "+room+" directly with no active save slot.");return;}
        test=label;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+480;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("PROOFING CAROUSEL "+test+" SMOKE TEST PASSED");}
        catch(Exception e){Debug.LogError("PROOFING CAROUSEL "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static IEnumerable<double> Transfer()
    {
        Devices();Isolate();Place(41.5f,18.74f);yield return .5;
        foreach(var w in Move(43.5f,18.74f,false))yield return w;foreach(var w in Press())yield return w;
        Check(SceneManager.GetActiveScene().name==Nursery,"Actual Nursery entrance denies before root release");
        PlayerData.TryGrantUniqueInventoryItem(CultureNurseryProgress.PassageItem);PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);
        foreach(var w in Press())yield return w;yield return 2.5;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&PlayerData.HP==3,"Actual authorized entrance reaches safe grounded arrival");
        Isolate();Check(All<EncounterActivationZone>().Length==12&&All<MovingPlatform2D>().Count(m=>m.gameObject.activeInHierarchy)==3,"Twelve local zones and three real passenger mechanisms");
        foreach(var t in new[]{(-79.2f,2.74f,false),(-74.8f,4.74f,true),(-70.7f,4.74f,false),(-67.2f,6.74f,true),(-62.5f,6.74f,false),(-58.3f,8.74f,true),(-54.5f,8.74f,false),(-50.2f,10.74f,true),(-46.7f,10.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        var a=Mover("First culture carousel");Check(!a.HasForkRoute&&a.waypoint3!=null&&a.waypoint4!=null,"First carousel uses a real continuous four-point loop, not a switch");
        foreach(var w in Until(()=>a.CurrentPosition.x< -41.6f&&a.CurrentPosition.y<8.85f,34,"First carrier returns to actual low west corner"))yield return w;
        foreach(var w in Board(a))yield return w;
        foreach(var w in Until(()=>a.CurrentPosition.x> -25.5f&&a.CurrentPosition.y<9.2f,25,"First carrier travels horizontally east"))yield return w;
        Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-10.74f)<1,"Passenger genuinely rides lower horizontal leg");
        foreach(var w in Until(()=>a.CurrentPosition.x> -25.6f&&a.CurrentPosition.y>24.0f,30,"First carrier rises to actual upper east corner"))yield return w;
        Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-26.74f)<1,"Passenger genuinely rides first rising leg");
        foreach(var w in Move(-19.5f,26.74f,true))yield return w;foreach(var w in Move(-17f,26.74f,false))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("carousel-transfer"),"Actual transfer station reserve earned");
        foreach(var w in Move(-13.5f,26.74f,false))yield return w;
        var b=Mover("Second culture carousel");Check(!b.HasForkRoute&&b.waypoint3!=null&&b.waypoint4!=null,"Second carousel independently cycles four real waypoints");
        foreach(var w in Until(()=>b.CurrentPosition.x< -9.1f&&b.CurrentPosition.y<24.8f,34,"Second cradle reaches actual west transfer corner"))yield return w;
        foreach(var w in Board(b))yield return w;
        foreach(var w in Until(()=>b.CurrentPosition.x>9.6f&&b.CurrentPosition.y<25.1f,27,"Second carrier genuinely traverses horizontal transfer leg"))yield return w;
        Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-26.74f)<1,"Second horizontal rider remains grounded");
        foreach(var w in Until(()=>b.CurrentPosition.x>9.5f&&b.CurrentPosition.y>38.0f,27,"Second carrier reaches actual high east receiver"))yield return w;
        Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-40.74f)<1,"Second actual vertical passenger");
        foreach(var t in new[]{(16.1f,40.74f,true),(19f,40.74f,false),(20.4f,40.74f,false),(24.7f,42.74f,true),(28.5f,42.74f,false),(31.6f,44.74f,true),(32.6f,44.74f,false),(38.3f,44.74f,true),(41f,44.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("carousel-receiver"),"Actual second receiver cache earned");
        foreach(var w in Press())yield return w;Check(!PlayerData.HasInventoryItem(Return),"Carousel latch still denies before actual Keeper reward");
        PlayerData.TryGrantUniqueInventoryItem(SourdoughKeeper.PassageItem);
        foreach(var w in Press())yield return w;Check(PlayerData.HasInventoryItem(Return),"Separate physical summit interaction releases return after Keeper reward");
        foreach(var w in Move(43.8f,44.74f,false))yield return w;foreach(var w in Press())yield return w;yield return 2.5;
        Check(SceneManager.GetActiveScene().name==Vault&&Hero().isGrounded,"Actual summit reaches existing safe Starter Vault high shelf");
        foreach(var w in Move(-26f,28.74f,false))yield return w;foreach(var w in Press())yield return w;yield return 2.5;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Hero().transform.position.y>43,"Actual reciprocal Vault entrance arrives safely");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
        Check(PlayerData.HasInventoryItem(Return)&&PlayerData.HasCollectedCoinPickup("carousel-transfer")&&PlayerData.HasCollectedCoinPickup("carousel-receiver"),"Distinct return and both actual passenger rewards survive JSON");
        Isolate();Place(-79.2f,2.74f);yield return .4;foreach(var w in Move(-83.5f,2.74f,false))yield return w;foreach(var w in Press())yield return w;yield return 2.5;
        Check(SceneManager.GetActiveScene().name==Nursery&&Hero().isGrounded&&Hero().transform.position.y>17,"Actual west door returns to original safe Nursery shelf");
    }
    static IEnumerable<double> CatchRoute()
    {
        Devices();Isolate();yield return .5;Place(-79.2f,2.74f);yield return .4;
        foreach(var w in Move(-74.8f,4.74f,true))yield return w;foreach(var w in Move(-68.5f,2.74f,false))yield return w;
        foreach(var w in Move(-32f,2.74f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("carousel-catch"),"Actual lower catch aisle reserve");
        foreach(var w in Move(31.8f,2.74f,false))yield return w;
        var lift=Mover("East culture recovery cage");foreach(var w in Until(()=>lift.CurrentPosition.y<2,34,"Recovery cage reaches actual lower terminal"))yield return w;
        foreach(var w in Board(lift))yield return w;foreach(var w in Until(()=>lift.CurrentPosition.y>40,30,"Recovery cage reaches actual upper terminal"))yield return w;
        Check(Hero().isGrounded&&Hero().transform.position.y>42,"Actual genuine cage passenger");
        foreach(var w in JumpThen(38.4f,44.74f))yield return w;foreach(var w in Move(41f,44.74f,false))yield return w;
        foreach(var w in Press())yield return w;Check(!PlayerData.HasInventoryItem(Return),"Independent recovery route does not grant unearned return");
    }
    static IEnumerable<double> HighRoute()
    {
        Devices();Isolate();yield return .6;Place(-79.2f,2.74f);yield return .4;
        foreach(var w in Move(-83.45f,2.74f,false))yield return w;foreach(var w in JumpThen(-84.8f,4.74f))yield return w;
        foreach(var w in Move(-84.7f,4.74f,false))yield return w;foreach(var w in JumpThen(-81.5f,7.74f))yield return w;foreach(var w in JumpThen(-83.7f,10.74f))yield return w;
        foreach(var t in new[]{(-82.8f,10.74f,false),(-78.5f,13.74f,true),(-75.6f,13.74f,false),(-72.3f,15.74f,true),(-69.5f,15.74f,false),(-65.3f,17.74f,true),(-62.5f,17.74f,false),(-59.4f,19.74f,true),(-59.7f,19.74f,false),(-63.2f,22.74f,true),(-65.5f,22.74f,false),(-69.3f,25.74f,true),(-71.5f,25.74f,false),(-75.7f,28.74f,true),(-77f,28.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("carousel-west"),"Continuous west zigzag reaches lookout reserve");
        foreach(var t in new[]{(-75.6f,28.74f,false),(-71.7f,31.74f,true),(-68.5f,31.74f,false),(-64.3f,33.74f,true),(-61.5f,33.74f,false),(-57.3f,35.74f,true),(-54.5f,35.74f,false),(-50.3f,37.74f,true),(-46.5f,37.74f,false),(-41.3f,39.74f,true),(-36.5f,39.74f,false),(-31.3f,41.74f,true),(-26.5f,41.74f,false),(-21.3f,43.74f,true),(-16.5f,43.74f,false),(-11.3f,46.74f,true),(-6.5f,46.74f,false),(-1.3f,48.74f,true),(1f,48.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("carousel-highest"),"Continuous high gallery earns highest reserve");
        var saved=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(saved);
        Check(PlayerData.HasCollectedCoinPickup("carousel-west")&&PlayerData.HasCollectedCoinPickup("carousel-highest"),"Both actual high reserves survive JSON");
    }
    static IEnumerable<double> LocalCombat()
    {
        Devices();var ticker=All<GarrisonBelfryTicker>().Single(e=>e.name=="Carousel recovery Ticker");
        foreach(var z in All<EncounterActivationZone>())if(!z.name.Contains("Carousel recovery Ticker"))z.gameObject.SetActive(false);
        foreach(var e in All<EnemyBase>())if(e!=ticker)e.gameObject.SetActive(false);
        BestiaryProgress.Reset();yield return 1.2;Check(ticker.hp==2,"Fresh local Ticker starts with two hearts");Place(ticker.transform.position.x-2.7f,ticker.transform.position.y+.49f);yield return .3;
        foreach(var w in Until(()=>ticker.Phase==GarrisonBelfryTicker.TickerPhase.Warn,5,"Actual clapper warns"))yield return w;
        int hp=PlayerData.HP;float direction=ticker.LockedDirection;Vector2 origin=ticker.LockedOrigin;
        foreach(var w in Until(()=>ticker.Phase==GarrisonBelfryTicker.TickerPhase.Swing,4,"Actual attacks locked arc"))yield return w;
        Keys(Key.Space);yield return .82;Keys();foreach(var w in Until(()=>ticker.Phase==GarrisonBelfryTicker.TickerPhase.Recover,4,"Actual enemy recovers"))yield return w;
        Check(PlayerData.HP==hp&&ticker.LockedDirection==direction&&ticker.LockedOrigin==origin,"Actual jump avoids the clapper");
        Place(ticker.transform.position.x-2.1f,ticker.transform.position.y+.49f);yield return .05;Keys(Key.D);yield return .07;Keys();foreach(var w in Attack())yield return w;
        Check(ticker!=null&&ticker.hp==1,"First real gamepad sword hit");
        Place(ticker.transform.position.x-2.1f,ticker.transform.position.y+.49f);yield return .05;Keys(Key.D);yield return .07;Keys();foreach(var w in Attack())yield return w;
        Check((ticker==null||ticker.hp<=0)&&BestiaryProgress.Defeated(BestiaryCatalog.BelfryTickerId)==1,"Second real sword hit records precisely one Bestiary defeat");
    }
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("Carousel QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Carousel QA controller");}
    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+17;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.25f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual movement timeout "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.25f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(y-start.y)>8?2.7:1.1;var p=Hero().transform.position;Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> JumpThen(float x,float y){Keys(Key.Space);yield return .15;foreach(var w in Move(x,y,true))yield return w;}
    static IEnumerable<double> Board(MovingPlatform2D lift){double end=EditorApplication.timeSinceStartup+8;while(Mathf.Abs(Hero().transform.position.x-lift.CurrentPosition.x)>.25f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Board timeout "+lift.name);Keys(Hero().transform.position.x<lift.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return 1;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-lift.CurrentPosition.y-2.24f)<.95f,"Actual jump boards "+lift.name);}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .18;}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .65;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string label){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timed out");yield return .035;}Check(true,label);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var r=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);r.position=h.transform.position;r.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool v,string message){if(!v)throw new InvalidOperationException(message);Debug.Log("Carousel QA: "+message);}
    static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
