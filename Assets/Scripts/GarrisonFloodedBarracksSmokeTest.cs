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
using Phase=GarrisonCisternSkater.SkaterPhase;

public static class GarrisonFloodedBarracksSmokeTest
{
    const string Room="GarrisonFloodedBarracks",Annex="CastleMillAnnex",Battlements="CastleGarrisonBattlements";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>() where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    [MenuItem("Tools/Scene Map/Smoke Test Flooded Barracks Dry and Combat")]
    static void Dry()=>Begin(Annex,"DRY COMBAT",DryCombat());
    [MenuItem("Tools/Scene Map/Smoke Test Flooded Barracks Swim and Loft")]
    static void Swim()=>Begin(Room,"SWIM LOFT",SwimLoft());
    static void Begin(string room,string name,IEnumerable<double> routine)
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=room){Debug.LogWarning("Start "+room+" directly without an active save slot.");return;}
        test=name;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+240;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost fixture or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("FLOODED BARRACKS "+test+" SMOKE TEST PASSED");}
        catch(Exception e){Debug.LogError("FLOODED BARRACKS "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("BarracksQaKeys");pad=InputSystem.AddDevice<Gamepad>("BarracksQaSword");}
    static IEnumerable<double> DryCombat()
    {
        Devices();Place(-43.2f,2.74f);yield return .6;foreach(var w in Press())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded,"Actual extended Mill Annex entrance arrives safely");
        Check(All<EncounterActivationZone>().Length==10&&All<GarrisonCisternSkater>().Length==2,"Ten encounter zones including two original aquatic skaters");
        var skater=All<GarrisonCisternSkater>().Single(e=>e.name=="West Cistern Skater");Check(!skater.gameObject.activeInHierarchy,"Distant skater remains dormant");
        foreach(var z in All<EncounterActivationZone>())if(!z.name.Contains("West Cistern Skater"))z.gameObject.SetActive(false);
        foreach(var e in All<EnemyBase>())if(e!=skater)e.gameObject.SetActive(false);
        BestiaryProgress.Reset();Place(-54.7f,1.9f);yield return .25;
        Check(Hero().isSwimming,"Actual water trigger makes player swim at waterline");
        foreach(var w in Until(()=>skater.Phase==Phase.Tuck,3,"Skater tucks visibly before sprung leap"))yield return w;
        float locked=skater.LockedLandingX;int hp=PlayerData.HP;
        foreach(var w in SwimTo(-54.7f,-2.55f))yield return w;
        foreach(var w in Until(()=>skater.Phase==Phase.Recover,4,"Skater lands after genuine fixed arc"))yield return w;
        Check(PlayerData.HP==hp&&Mathf.Abs(skater.transform.position.x-locked)<.65f,"Actual diving evades leap; target does not track player");
        yield return .5;Place(skater.transform.position.x+3.4f,1.9f);yield return .25;
        foreach(var w in Until(()=>skater.Phase==Phase.Tuck,5,"Second leap targets surface swimmer"))yield return w;
        foreach(var w in Until(()=>PlayerData.HP<hp,4,"Actual airborne contact costs health"))yield return w;
        Check(PlayerData.HP==hp-1,"Leap damage costs exactly one heart");
        foreach(var w in Until(()=>skater.Phase==Phase.Recover,3,"Skater recovers after leap"))yield return w;PlayerData.RestoreFullHP();yield return .55;
        Place(skater.transform.position.x+2.4f,2.2f);yield return .13;Keys(Key.A);yield return .14;Keys();yield return .04;Check(Hero().transform.localScale.x<0,"Actual swim input faces the skater");foreach(var w in Attack())yield return w;
        Check(skater!=null&&skater.hp==1&&BestiaryProgress.Defeated(BestiaryCatalog.CisternSkaterId)==0,"Actual first swimming sword strike does not increment count; hp="+(skater!=null?skater.hp:-1)+" skater="+skater?.transform.position);
        Place(skater.transform.position.x+2.4f,2.2f);yield return .13;Keys(Key.A);yield return .14;Keys();yield return .04;foreach(var w in Attack())yield return w;
        Check(skater==null&&BestiaryProgress.Defeated(BestiaryCatalog.CisternSkaterId)==1,"Actual second swimming sword strike increments species exactly once");
        Check(BestiaryPortraits.Get(BestiaryCatalog.CisternSkaterId)!=null,"Original skater portrait available");
        Keys(Key.P);yield return .3;Keys();yield return .12;Keys(Key.B);yield return .35;Keys();var ui=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
        Check(Time.timeScale==0&&ui.Q<Label>("BestiarySelectedName")?.text=="Cistern Skater"&&ui.Q<Label>("BestiaryDefeatedCount")?.text=="DEFEATED  1"&&!string.IsNullOrEmpty(ui.Q<Label>("BestiaryLore")?.text),"Actual paused Bestiary shows original skater lore and count");
        yield return .12;Keys(Key.Escape);yield return .3;Keys();yield return .12;Keys(Key.P);yield return .3;Keys();Check(Time.timeScale>0,"Field guide closes and resumes water gameplay");
        Isolate();Place(-79.2f,2.74f);yield return .5;
        foreach(var t in new[]{(-78f,2.74f,false),(-74.4f,4.74f,true),(-72.2f,4.74f,false),(-67.5f,6.74f,true),(-63.2f,6.74f,false),(-58.5f,8.74f,true),(-55.3f,8.74f,false),(-49f,10.74f,true),(-46.5f,10.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        var ferry=All<MovingPlatform2D>().Single(m=>m.name=="Barracks ferry");foreach(var w in Until(()=>Mathf.Abs(ferry.CurrentPosition.x+41.5f)<.4f,24,"Real ferry reaches west landing"))yield return w;
        foreach(var w in Board(ferry))yield return w;float boardX=Hero().transform.position.x;foreach(var w in Edge(ferry,1.55f))yield return w;
        foreach(var w in Until(()=>ferry.CurrentPosition.x>=-25.4f,24,"Ferry reaches east receiver"))yield return w;Check(Hero().isGrounded&&Hero().transform.position.x>boardX+10,"Actual horizontal ferry ride spans cistern");
        foreach(var t in new[]{(-19.7f,12.74f,true),(-16.3f,12.74f,false),(-9f,14.74f,true),(-6.3f,14.74f,false),(1f,16.74f,true),(4.5f,16.74f,false),(10f,18.74f,true),(13.4f,18.74f,false),(19f,20.74f,true),(20.6f,20.74f,false),(24.8f,22.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        var control=All<HarvestMachineControl>().Single();foreach(var w in Press())yield return w;Check(!control.IsAuthorized,"Real E cannot pull sluice without Millhand");PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);yield return .25;foreach(var w in Press())yield return w;
        Check(control.IsAuthorized&&PlayerData.HasInventoryItem(GarrisonCisternProgress.SluicePassage),"Actual Millhand pull opens both sluice directions");
        foreach(var w in Move(27.6f,22.74f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("garrison-cistern-exit-cache"),"Actual upper gantry cache collected");
        foreach(var w in Move(29,22.74f,false))yield return w;foreach(var w in Press())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Battlements&&Hero().isGrounded&&Hero().transform.position.y<4,"Actual sluice connects lower Ruined Battlements");
        Isolate();Place(5.3f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&All<HarvestMachineControl>().Single().IsAuthorized,"Actual reciprocal return remembers authorization");
        Isolate();Place(-83.84f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Annex&&Hero().isGrounded&&Hero().transform.position.x>-49,"Actual original door returns safely to Mill Annex extension");
        var data=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(data);Check(PlayerData.HasInventoryItem(GarrisonCisternProgress.SluicePassage)&&BestiaryProgress.Defeated(BestiaryCatalog.CisternSkaterId)==1,"Earned sluice and real skater tally survive JSON");
    }
    static IEnumerable<double> SwimLoft()
    {
        Devices();Isolate();Place(-59.4f,2.74f);yield return .45;Keys(Key.D);yield return .65;Keys();yield return .35;
        Check(Hero().isSwimming,"Actual walk off western bank enters deep cistern");
        foreach(var p in new[]{new Vector2(-52.5f,-2.7f),new Vector2(-48.5f,-3.7f)})foreach(var w in SwimTo(p.x,p.y))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("garrison-cistern-payroll"),"Actual underwater route collects old payroll");
        foreach(var p in new[]{new Vector2(-45,0.2f),new Vector2(-39,0.2f),new Vector2(-36,-3.65f),new Vector2(-27.5f,-3.65f),new Vector2(-24,1.75f),new Vector2(-20.8f,2.05f)})foreach(var w in SwimTo(p.x,p.y))yield return w;
        Check(PlayerData.HP==PlayerData.MaxHP,"Actual swim goes over the first baffle and under the hanging grate");
        Keys(Key.D,Key.Space);yield return .80;Keys();yield return 1.0;Check(!Hero().isSwimming&&Hero().isGrounded&&Hero().transform.position.x>-19,"Actual swim jump exits east bank");
        if(Hero().transform.position.y<4)foreach(var w in Move(-14.5f,4.74f,true))yield return w;
        foreach(var t in new[]{(-11.3f,4.74f,false),(-6f,6.74f,true),(-3.4f,6.74f,false),(3f,8.74f,true),(6.4f,8.74f,false),(12f,10.74f,true),(15.4f,10.74f,false),(21f,12.74f,true),(24.3f,12.74f,false),(28f,14.74f,true),(25.4f,14.74f,false),(23.3f,17.74f,true),(23.45f,17.74f,false),(19.1f,20.74f,true),(20.6f,20.74f,false),(25.3f,22.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(Hero().isGrounded,"Continuous alternate lower ascent reaches sluice ridge without ferry");
        foreach(var t in new[]{(25.7f,22.74f,false),(20.2f,25.74f,true),(17.3f,25.74f,false),(13f,27.74f,true),(9.4f,27.74f,false),(4f,29.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("garrison-cistern-loft-cache"),"Actual optional lookout platforming earns reserve cache");
        foreach(var t in new[]{(6.7f,29.74f,false),(12f,27.74f,true),(15.5f,27.74f,false),(20f,25.74f,true),(22.5f,25.74f,false),(28f,22.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        Check(Hero().isGrounded,"Actual loft route safely returns to the far exit");
    }
    static IEnumerable<double> SwimTo(float x,float y)
    {
        double end=EditorApplication.timeSinceStartup+11;var goal=new Vector2(x,y);
        while(true)
        {
            var h=Hero();Vector2 p=h.transform.position,d=goal-p;
            if(!h.isSwimming||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Swim toward "+goal+" failed at "+p+" swimming="+h.isSwimming);
            if(Mathf.Abs(d.x)<.35f&&Mathf.Abs(d.y)<.35f){Keys();yield return .22;if(Vector2.Distance(Hero().transform.position,goal)<.85f){Check(true,"Actual swim reaches "+Hero().transform.position+" near "+goal);yield break;}}
            var keys=new List<Key>();if(Mathf.Abs(d.x)>.24f)keys.Add(d.x>0?Key.D:Key.A);if(Mathf.Abs(d.y)>.24f)keys.Add(d.y>0?Key.W:Key.S);Keys(keys.ToArray());yield return .04;
        }
    }
    static IEnumerable<double> Board(MovingPlatform2D mover){double end=EditorApplication.timeSinceStartup+4;while(Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)>.28f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Boarding timed out");Keys(Hero().transform.position.x<mover.CurrentPosition.x?Key.D:Key.A,Key.Space);yield return .035;}Keys();yield return .85;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-mover.CurrentPosition.y-2.24f)<.9f,"Real jump boards "+mover.name);}
    static IEnumerable<double> Edge(MovingPlatform2D mover,float offset){double end=EditorApplication.timeSinceStartup+4;while(Mathf.Abs(Hero().transform.position.x-(mover.CurrentPosition.x+offset))>.27f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Ferry edge timed out");Keys(Hero().transform.position.x<mover.CurrentPosition.x+offset?Key.D:Key.A);yield return .035;}Keys();yield return .12;Check(Hero().isGrounded,"Actual walk to ferry edge");}
    static IEnumerable<double> Move(float x,float y,bool jump){double end=EditorApplication.timeSinceStartup+8;var start=Hero().transform.position;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.28f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Movement timeout toward "+x+","+y);if(Mathf.Abs(Hero().transform.position.x-x)<.28f){Keys(Key.Space);started=true;yield return .18;break;}var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(y-start.y)>9?2.5:1.05;var p=Hero().transform.position;Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual movement landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .15;}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .55;}
    static IEnumerable<double> Until(Func<bool> condition,double timeout,string title){double end=EditorApplication.timeSinceStartup+timeout;while(!condition()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(title+" timed out");yield return .04;}Check(true,title);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool yes,string msg){if(!yes)throw new InvalidOperationException(msg);Debug.Log("Barracks QA: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
