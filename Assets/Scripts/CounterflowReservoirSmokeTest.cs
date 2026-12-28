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
using Phase=SyrupworksSiltLantern.LanternPhase;

public static class CounterflowReservoirSmokeTest
{
    const string Room="SyrupworksCounterflowReservoir",Pressure="SyrupworksPressureLock",Service="SyrupworksServiceTunnel";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    [MenuItem("Tools/Scene Map/Smoke Test Reservoir Current Combat and Dry Route")]
    static void Dry()=>Begin(Pressure,"CURRENT COMBAT DRY",DryCombat());
    [MenuItem("Tools/Scene Map/Smoke Test Reservoir Swim and Loft")]
    static void Wet()=>Begin(Room,"SWIM LOFT",WetLoft());
    static void Begin(string start,string name,IEnumerable<double> routine)
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=start){Debug.LogWarning("Start "+start+" directly in Play Mode without active save.");return;}
        test=name;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+270;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolated fixture or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("COUNTERFLOW RESERVOIR "+test+" SMOKE TEST PASSED");}
        catch(Exception ex){Debug.LogError("COUNTERFLOW RESERVOIR "+test+" SMOKE TEST FAILED: "+ex+" hero="+Hero()?.transform.position);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("ReservoirQAKeyboard");pad=InputSystem.AddDevice<Gamepad>("ReservoirQASword");}
    static IEnumerable<double> DryCombat()
    {
        Devices();Isolate();Place(-77,14.74f);yield return .55;foreach(var w in Press())yield return w;yield return 1.3;
        Check(SceneManager.GetActiveScene().name==Pressure,"Actual branch refuses before sluice opened");PlayerData.TryGrantUniqueInventoryItem(SyrupworksSluiceControl.SluiceItemName);PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);yield return .25;foreach(var w in Press())yield return w;yield return 2.3;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Actual unlocked reservoir arrival is safe");Check(All<SwimmingFlowField>().Length==3&&All<SyrupworksSiltLantern>().Length==4&&All<EncounterActivationZone>().Length==11,"Three actual flow fields and four original lanterns in eleven encounters");
        var target=All<SyrupworksSiltLantern>().Single(x=>x.name=="Inlet Silt Lantern");var view=Camera.main.WorldToViewportPoint(target.transform.position);
        Check(target.gameObject.activeInHierarchy&&target.Phase==Phase.Drift&&target.RippleRadius==0&&
            (view.x<0||view.x>1||view.y<0||view.y>1)&&Vector2.Distance(target.transform.position,Hero().transform.position)>target.alertRange+1&&
            Hero().isGrounded&&PlayerData.HP==PlayerData.MaxHP,"Actual offscreen lantern prewarms in safe drift, outside attack range");
        var arrival=Hero().transform.position;yield return .7;
        Check(PlayerData.HP==PlayerData.MaxHP&&Hero().isGrounded&&Vector2.Distance(arrival,Hero().transform.position)<.4f&&target.Phase==Phase.Drift,"Actual stationary arrival remains safe with prewarmed lantern");
        foreach(var z in All<EncounterActivationZone>())if(!z.name.Contains("Inlet Silt Lantern"))z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())if(e!=target)e.gameObject.SetActive(false);
        Place(-61.2f,-5.1f);yield return .2;Check(Hero().isSwimming,"Actual deep-water trigger");BestiaryProgress.Reset();
        foreach(var w in Until(()=>target.Phase==Phase.Glow,4,"Lantern glows before pressure ripple"))yield return w;int hp=PlayerData.HP;
        Keys(Key.D,Key.S);yield return 1.05;Keys();foreach(var w in Until(()=>target.Phase==Phase.Recover,4,"Physical ripple expands and recovers"))yield return w;
        Check(PlayerData.HP==hp,"Actual swim escapes marked ripple radius");yield return .4;Place(-60.9f,-5.0f);yield return .15;foreach(var w in Until(()=>target.Phase==Phase.Glow,5,"Second visible pressure warning"))yield return w;
        foreach(var w in Until(()=>PlayerData.HP<hp,4,"Actual expanding ripple reaches swimmer"))yield return w;Check(PlayerData.HP==hp-1,"Ripple costs exactly one heart");
        foreach(var w in Until(()=>target.Phase==Phase.Recover,3,"Lantern rests after pulse"))yield return w;PlayerData.RestoreFullHP();yield return .4;Place(-61.4f,-4.8f);yield return .12;Keys(Key.A);yield return .13;Keys();int enemyHp=target.hp;foreach(var w in Attack())yield return w;Check(target!=null&&target.hp==enemyHp-1,"First actual underwater sword strike");
        Place(-61.5f,-4.8f);yield return .12;Keys(Key.A);yield return .12;Keys();foreach(var w in Attack())yield return w;yield return .25;Check(target==null||target.hp<=0,"Second actual sword defeats lantern");Check(BestiaryProgress.Defeated(BestiaryCatalog.SiltLanternId)==1,"Actual lantern defeat count is one");
        Keys(Key.P);yield return .3;Keys();yield return .1;Keys(Key.B);yield return .35;Keys();var ui=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement;Check(Time.timeScale==0&&ui.Q<Label>("BestiarySelectedName")?.text=="Silt Lantern"&&ui.Q<Label>("BestiaryDefeatedCount")?.text=="DEFEATED  1","Paused guide shows Silt Lantern and real count");yield return .1;Keys(Key.Escape);yield return .3;Keys();yield return .1;Keys(Key.P);yield return .3;Keys();Check(Time.timeScale>0,"Resume after guide");Isolate();
        Place(-61,-1.8f);yield return .24;float start=Hero().transform.position.x;yield return .8;Check(Hero().isSwimming&&Hero().transform.position.x>start+1.5f,"Actual no-input swimming drifts east in inlet field");
        Place(-45,-7.2f);yield return .22;start=Hero().transform.position.x;Keys(Key.D);yield return .85;float normal=Hero().transform.position.x;Check(normal<start+.3f,"Normal swimming cannot overcome strong leftward current");Keys();yield return .12;start=Hero().transform.position.x;Keys(Key.D,Key.LeftShift);yield return 1.85;Check(Hero().transform.position.x>start+1.8f,"Actual held Dash sprint swims against stronger current");Keys();yield return .2;
        Place(-79.2f,2.74f);yield return .5;Check(SwimmingFlowField.At(Hero().transform.position)==Vector2.zero&&!Hero().isSwimming,"Dry floor unaffected by flow");
        foreach(var t in new[]{(-78f,2.74f,false),(-74.4f,4.74f,true),(-71.6f,4.74f,false),(-65f,6.74f,true),(-62.4f,6.74f,false),(-56.4f,8.74f,true),(-54.4f,8.74f,false),(-49f,10.74f,true),(-46.6f,10.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        var ferry=All<MovingPlatform2D>().Single(x=>x.name=="Counterflow dry shuttle");foreach(var w in Until(()=>Mathf.Abs(ferry.CurrentPosition.x+43.5f)<.4f,24,"Dry shuttle reaches west side"))yield return w;foreach(var w in Board(ferry))yield return w;float board=Hero().transform.position.x;foreach(var w in Edge(ferry,1.55f))yield return w;foreach(var w in Until(()=>ferry.CurrentPosition.x>=-29.1f,24,"Actual shuttle reaches east"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.x>board+10,"Actual ride spans broad tank");
        foreach(var t in new[]{(-23.7f,12.74f,true),(-20.7f,12.74f,false),(-14f,14.74f,true),(-11.4f,14.74f,false),(-5f,16.74f,true),(-2.5f,16.74f,false),(4f,18.74f,true),(7f,18.74f,false),(13.4f,20.74f,true),(16f,20.74f,false),(22f,22.74f,true),(23.5f,22.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        var control=All<HarvestMachineControl>().Single(x=>x.grantedItem==SwimmingFlowField.PassageItem);foreach(var w in Press())yield return w;Check(!control.IsAuthorized,"Real return control refuses without old Pump Override");PlayerData.TryGrantUniqueInventoryItem(PressureRegulator.OverrideItemName);foreach(var w in Press())yield return w;Check(!control.IsAuthorized,"Actual E still refuses before separate reversal");PlayerData.TryGrantUniqueInventoryItem(SwimmingFlowField.ReversalItem);foreach(var w in Press())yield return w;Check(control.IsAuthorized,"Actual return control opens only after both requirements");
        foreach(var w in Move(25.4f,22.74f,false))yield return w;foreach(var w in Move(29,24.74f,true))yield return w;Check(PlayerData.HasCollectedCoinPickup("syrup-reservoir-exit-cache"),"Actual summit cache collected");foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Service&&Hero().isGrounded,"Actual reciprocal shortcut reaches extended Service Tunnel");Place(-46.4f,2.74f);yield return .35;foreach(var w in Press())yield return w;yield return 2.2;Check(SceneManager.GetActiveScene().name==Room&&PlayerData.HasInventoryItem(SwimmingFlowField.PassageItem),"Actual return preserves permit");var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(PlayerData.HasInventoryItem(SwimmingFlowField.ReversalItem)&&PlayerData.HasInventoryItem(SwimmingFlowField.PassageItem)&&BestiaryProgress.Defeated(BestiaryCatalog.SiltLanternId)==1,"Current, passage, cache and defeat count persist through JSON");
    }
    static IEnumerable<double> WetLoft()
    {
        Devices();Isolate();PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);Hero().CanDash=true;Check(Hero().CanDash,"Fixture restores the previously earned Dash on direct scene start");Place(-67.4f,-1.6f);yield return .4;
        foreach(var p in new[]{new Vector2(-58,-3.8f),new Vector2(-54.5f,-4.2f),new Vector2(-49,-4),new Vector2(-45,-4),new Vector2(-39.5f,-8.15f),new Vector2(-30.7f,-8.0f),new Vector2(-20,-6),new Vector2(-9.5f,-2),new Vector2(-8.0f,1.95f)})foreach(var w in SwimTo(p))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("syrup-reservoir-deep-cache"),"Actual deep current route collects silt cache");Keys(Key.D,Key.Space);yield return .80;Keys();yield return 1.0;Check(!Hero().isSwimming&&Hero().isGrounded&&Hero().transform.position.x>-6,"Actual surface swim jump escapes tank to east bank");
        foreach(var w in Move(1.5f,4.74f,Hero().transform.position.y<3.6f))yield return w;var valve=All<HarvestMachineControl>().Single(x=>x.grantedItem==SwimmingFlowField.ReversalItem);foreach(var w in Press())yield return w;Check(!valve.IsAuthorized,"Actual valve refuses before Millhand");PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);foreach(var w in Press())yield return w;Check(valve.IsAuthorized&&All<SwimmingFlowField>().All(f=>f.IsReversed&&f.Velocity==-f.initialFlow),"Actual valve reverses all three physical current fields");
        foreach(var t in new[]{(2.9f,4.74f,false),(9.5f,6.74f,true),(12.4f,6.74f,false),(18f,8.74f,true),(21.6f,8.74f,false),(28f,10.74f,true),(24.6f,10.74f,false),(20.2f,12.74f,true),(18.5f,12.74f,false),(13f,14.74f,true),(10.7f,14.74f,false),(8.8f,16.74f,true),(5.1f,18.74f,true),(7f,18.74f,false),(13f,20.74f,true),(16f,20.74f,false),(22f,22.74f,true),(25.2f,22.74f,false),(29f,24.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Move(35.3f,24.74f,false))yield return w;float boardingLedgeY=Hero().transform.position.y;var lift=All<MovingPlatform2D>().Single(x=>x.name=="Upper clarifier lift");foreach(var w in Until(()=>Mathf.Abs(lift.CurrentPosition.y-23.5f)<.35f,24,"Upper lift reaches separate alcove boarding"))yield return w;foreach(var w in Board(lift))yield return w;foreach(var w in Until(()=>lift.CurrentPosition.y>=29.2f,24,"Lift reaches high shelves"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.y>boardingLedgeY+6f&&Mathf.Abs(Hero().transform.position.y-lift.CurrentPosition.y-2.24f)<.65f,"Actual passenger lift rises to loft from boarding ledge");
        foreach(var t in new[]{(32.7f,31.74f,true),(24.4f,31.74f,false),(20.8f,31.74f,false),(18.6f,31.74f,false),(12.6f,33.74f,true),(9.6f,33.74f,false),(3.4f,35.74f,true),(2.5f,35.74f,false),(.4f,35.74f,false),(-6f,33.74f,true),(-8.5f,33.74f,false),(-16f,31.74f,true),(-18.6f,31.74f,false),(-25f,29.74f,true),(-27.5f,29.74f,false),(-34f,27.74f,true),(-36.5f,27.74f,false),(-43f,25.74f,true),(-45.5f,25.74f,false),(-52f,23.74f,true),(-54.5f,23.74f,false),(-61f,20.74f,true),(-63.5f,20.74f,false),(-70f,17.74f,true),(-72.5f,17.74f,false),(-78f,2.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("syrup-reservoir-loft-cache"),"Actual upper return earned loft cache");Place(-60,-1.8f);yield return .22;float start=Hero().transform.position.x;yield return .7;Check(Hero().isSwimming&&Hero().transform.position.x<start-1.3f,"Actual no-input drift reverses after valve");
    }
    static IEnumerable<double> SwimTo(Vector2 target)
    {
        double end=EditorApplication.timeSinceStartup+13;while(true){var h=Hero();Vector2 p=h.transform.position,d=target-p;if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Swim failed toward "+target+" from "+p);if(Mathf.Abs(d.x)<.5f&&Mathf.Abs(d.y)<.5f){Keys();Check(true,"Actual swim reaches "+p+" near "+target);yield break;}var keys=new List<Key>();if(Mathf.Abs(d.x)>.25f)keys.Add(d.x>0?Key.D:Key.A);if(Mathf.Abs(d.y)>.25f)keys.Add(d.y>0?Key.W:Key.S);var current=SwimmingFlowField.At(p);if(Mathf.Abs(current.x)>5&&Mathf.Sign(current.x)!=Mathf.Sign(d.x)&&Mathf.Abs(d.x)>.4f)keys.Add(Key.LeftShift);Keys(keys.ToArray());yield return .04;}
    }
    static IEnumerable<double> Board(MovingPlatform2D mover){double end=EditorApplication.timeSinceStartup+4;while(Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)>.28f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Boarding timeout");Keys(Hero().transform.position.x<mover.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return .85;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-mover.CurrentPosition.y-2.24f)<.9f,"Actual jump boards "+mover.name);}
    static IEnumerable<double> Edge(MovingPlatform2D mover,float offset){double end=EditorApplication.timeSinceStartup+4;while(Mathf.Abs(Hero().transform.position.x-(mover.CurrentPosition.x+offset))>.27f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Edge timeout");Keys(Hero().transform.position.x<mover.CurrentPosition.x+offset?Key.D:Key.A);yield return .035;}Keys();yield return .12;Check(Hero().isGrounded,"Actual movement to platform edge");}
    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+8;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.28f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Movement timeout "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.28f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});InputSystem.Update();started=true;yield return .02;}Keys();InputSystem.Update();yield return Mathf.Abs(y-start.y)>9?2.5:1.05;var p=Hero().transform.position;if(Hero().isGrounded&&Mathf.Abs(p.y-y)<.45f&&Mathf.Abs(p.x-x)>=1&&Mathf.Abs(p.x-x)<2.1f){double settle=EditorApplication.timeSinceStartup+2;while(Mathf.Abs(Hero().transform.position.x-x)>.28f){if(EditorApplication.timeSinceStartup>settle)throw new InvalidOperationException("Actual same-shelf correction timeout");Keys(Hero().transform.position.x<x?Key.D:Key.A);InputSystem.Update();yield return .025;}Keys();InputSystem.Update();yield return .2;p=Hero().transform.position;}Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual movement landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .15;}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .55;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string label){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timed out");yield return .04;}Check(true,label);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool yes,string label){if(!yes)throw new InvalidOperationException(label);Debug.Log("Reservoir QA: "+label);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif

