#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Phase=YeastSailback.SailbackPhase;

public static class YeastChimneysSmokeTest
{
    const string Room="YeastFermentationChimneys",Oven="YeastRestOven",Vault="YeastStarterVault";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double deadline,next;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(r=>r.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static FermentationUpdraft West()=>All<FermentationUpdraft>().Single(v=>string.IsNullOrEmpty(v.requiredItem));
    static FermentationUpdraft East()=>All<FermentationUpdraft>().Single(v=>v.requiredItem==YeastChimneyProgress.VentItem);
    [MenuItem("Tools/Adventure QA/Smoke Test Chimneys Primary")]
    static void Primary()=>Begin(Oven,"PRIMARY",Trial());
    [MenuItem("Tools/Adventure QA/Smoke Test Chimneys Branches")]
    static void Branches()=>Begin(Room,"BRANCHES",Routes());
    static void Begin(string scene,string label,IEnumerable<double> seq){if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=scene){Debug.LogWarning("Start "+scene+" directly in Play Mode without an active slot.");return;}test=label;run=seq.GetEnumerator();next=EditorApplication.timeSinceStartup+.7;deadline=next+420;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("CHIMNEYS "+test+" SMOKE TEST PASSED");}catch(Exception e){Debug.LogError("CHIMNEYS "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("Chimney QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Chimney QA controller");}
    static IEnumerable<double> Trial()
    {
        Devices();Place(-34.5f,2.74f);yield return .45;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==Oven,"Actual rest-oven door denies before earned Spore ventilation");PlayerData.TryGrantUniqueInventoryItem(YeastSporeHollowsProgress.VentPermit);foreach(var w in Press())yield return w;yield return 2.1;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&All<EncounterActivationZone>().Length==11&&West().Active&&!East().Active,"Actual entrance reaches safe floor; 11 encounters and capped east chimney");
        var sail=All<YeastSailback>().Single(e=>e.name=="Arrival Sailback");foreach(var zone in All<EncounterActivationZone>())if(!zone.name.Contains("Arrival Sailback"))zone.gameObject.SetActive(false);BestiaryProgress.Reset();int arrivalHp=PlayerData.HP;foreach(var w in Until(()=>!RoomTransition.IsRoomTransitionInProgress&&Hero().isGrounded,5,"Actual room transition fully clears before combat"))yield return w;yield return .35;foreach(var w in Until(()=>!sail.isActiveAndEnabled||sail.Phase==Phase.Hover,8,"Wait for real neutral Sailback cycle at safe arrival"))yield return w;Check(PlayerData.HP==arrivalHp,"Safe arrival remains undamaged before the focused dodge");Place(-75.3f,4.74f);yield return .12;
        foreach(var w in Until(()=>sail.isActiveAndEnabled&&sail.Phase==Phase.Warning,5,"Local Sailback activation and visible committed dive"))yield return w;int hp=PlayerData.HP;Vector2 locked=sail.LockedTarget;
        foreach(var w in TravelX(-70.2f,false))yield return w;Check(Vector2.Distance(locked,sail.LockedTarget)<.01f,"Actual dodge does not alter dive endpoint");foreach(var w in Until(()=>sail.Phase==Phase.Recovery,4,"Sailback physically dives to marked landing"))yield return w;Check(PlayerData.HP==hp&&Vector2.Distance(sail.transform.position,locked)<.2f,"Actual side dodge avoids dive contact");
        Place(-73.5f,4.74f);yield return .15;foreach(var w in Until(()=>sail.Phase==Phase.Warning,8,"Second Sailback warning"))yield return w;foreach(var w in Until(()=>PlayerData.HP<hp,4,"Actual stationary hero hit by dive"))yield return w;Check(PlayerData.HP==hp-1,"Dive costs one heart");foreach(var w in Until(()=>sail.Phase==Phase.Recovery,3,"Creature settles after physical dive"))yield return w;
        Place(sail.transform.position.x+2.5f,4.74f);Keys(Key.A);yield return .12;Keys();foreach(var w in Attack())yield return w;Check(sail!=null&&sail.hp==1,"First genuine sword strike damages recovering Sailback");foreach(var w in Attack())yield return w;Check(BestiaryProgress.Defeated(BestiaryCatalog.SailbackId)==1&&BestiaryPortraits.Get(BestiaryCatalog.SailbackId)!=null,"Second actual sword strike records one original Sailback defeat and portrait");
        Isolate();Place(-79.4f,2.74f);yield return .55;foreach(var t in new[]{(-73.5f,4.74f,true),(-70.3f,4.74f,false),(-66.4f,6.74f,true),(-64.3f,6.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Lift(West(),-58.1f,29.6f,-51f,27.74f))yield return w;
        foreach(var t in new[]{(-46.4f,27.74f,false),(-41.1f,29.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Press())yield return w;Check(!East().Active&&!PlayerData.HasInventoryItem(YeastChimneyProgress.VentItem),"Actual cap refuses without Millhand");PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);
        Place(21.1f,52.74f);yield return .45;foreach(var w in Press())yield return w;Check(!PlayerData.HasInventoryItem(YeastChimneyProgress.PassageItem),"Actual summit latch still denies while east cap is closed");Place(29.5f,52.74f);yield return .45;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==Room,"Actual far door denied before summit release");Place(-41.1f,29.74f);yield return .45;foreach(var w in Press())yield return w;Check(East().Active&&All<MillhandPullSwitch>().Single(s=>s.PersistentId=="yeast-chimney-cap").IsPulled,"Actual Millhand cap permanently opens physical east stream");
        foreach(var t in new[]{(-39.4f,29.74f,false),(-33.1f,31.74f,true),(-29.4f,31.74f,false),(-23.5f,33.74f,true),(-20.4f,33.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("yeast-chimney-middle-cache"),"Actual middle ledges recover valve-gallery reserve");
        foreach(var w in Lift(East(),-14.1f,48.5f,-7f,46.74f))yield return w;
        foreach(var t in new[]{(-3.4f,46.74f,false),(3.1f,48.74f,true),(5.5f,48.74f,false),(12f,50.74f,true),(15.3f,50.74f,false),(21.1f,52.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;foreach(var w in Press())yield return w;Check(PlayerData.HasInventoryItem(YeastChimneyProgress.PassageItem),"Actual separate summit release grants cellar passage after both currents");foreach(var w in Move(29.5f,52.74f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("yeast-chimney-summit-cache"),"Actual summit reserve recovered");foreach(var w in Press())yield return w;yield return 2.1;Check(SceneManager.GetActiveScene().name==Vault&&Hero().isGrounded&&Hero().transform.position.y>12,"Actual door reaches Starter Vault high return shelf without awarding Keeper victory");Check(!PlayerData.HasInventoryItem(SourdoughKeeper.PassageItem),"Chimney passage is not a substitute for Keeper victory");
        Place(-73.2f,12.74f);yield return .35;foreach(var w in Press())yield return w;yield return 2.1;Check(SceneManager.GetActiveScene().name==Room&&Hero().isGrounded&&Hero().transform.position.y>52&&East().Active,"Actual reciprocal summit door, east current active on revisit");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(PlayerData.HasInventoryItem(YeastChimneyProgress.PassageItem)&&East().Active&&BestiaryProgress.Defeated(BestiaryCatalog.SailbackId)==1&&PlayerData.HasCollectedCoinPickup("yeast-chimney-summit-cache"),"Two earned controls, original Bestiary tally and cache persist in JSON");
        Isolate();Place(-83.8f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.1;Check(SceneManager.GetActiveScene().name==Oven&&Hero().isGrounded,"Actual original reciprocal door returns to Rest Oven vestibule");
    }
    static IEnumerable<double> Routes()
    {
        Devices();Isolate();PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);PlayerData.TryGrantUniqueInventoryItem(YeastChimneyProgress.VentItem); // independently earned in primary test
        Place(-44.6f,7.74f);yield return .55;var raft=All<MovingPlatform2D>().Single(m=>m.name=="Fermentation basin raft");foreach(var w in Until(()=>raft.CurrentPosition.x<-39.8f,25,"Raft arrives at west embarkation shelf"))yield return w;foreach(var w in Board(raft))yield return w;foreach(var w in Until(()=>raft.CurrentPosition.x>-27.2f,25,"Raft physically crosses wide basin"))yield return w;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-raft.CurrentPosition.x)<2.5f,"Actual raft carries genuine passenger");foreach(var w in Move(-21.5f,7.74f,true))yield return w;
        // Separately exercise the recoverable lower cavern without seeding its treasure.
        Place(-36f,-1.26f);yield return .6;foreach(var w in Move(-34f,-1.26f,false))yield return w;Check(PlayerData.HasCollectedCoinPickup("yeast-chimney-basin-cache"),"Actual basin cache at safe deep landing");foreach(var t in new[]{(-30.1f,-1.26f,false),(-26.4f,.74f,true),(-24.8f,.74f,false),(-21.2f,2.74f,true),(-18.4f,2.74f,false),(-16.6f,2.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Lift(East(),-14.1f,12.1f,-7.4f,10.74f))yield return w;foreach(var t in new[]{(-4.4f,10.74f,false),(2.8f,12.74f,true),(5.2f,12.74f,false),(12.1f,14.74f,true),(15.1f,14.74f,false),(21f,16.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;Check(PlayerData.HasCollectedCoinPickup("yeast-chimney-east-cache"),"Actual east low shelf circuit earns separate reserve");
        foreach(var t in new[]{(18.4f,16.74f,false),(12.1f,14.74f,true),(9.4f,14.74f,false),(2.8f,12.74f,true),(-.7f,12.74f,false),(-7.4f,10.74f,true),(-9.6f,10.74f,false)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Lift(East(),-14.1f,48.4f,-23.4f,45.74f))yield return w;
        foreach(var t in new[]{(-25.6f,45.74f,false),(-31.4f,47.74f,true),(-33.6f,47.74f,false),(-39.1f,49.74f,true),(-41.6f,49.74f,false),(-47.1f,51.74f,true),(-49.6f,51.74f,false),(-55.3f,53.74f,true),(-57.6f,53.74f,false),(-63.4f,51.74f,true),(-65.6f,51.74f,false),(-71.3f,49.74f,true),(-73.6f,49.74f,false),(-79.3f,46.74f,true)})foreach(var w in Move(t.Item1,t.Item2,t.Item3))yield return w;
        foreach(var w in Move(-80.1f,46.74f,false))yield return w;
        Check(PlayerData.HasCollectedCoinPickup("yeast-chimney-west-cache"),"Actual walk to oldest culture reserve collects it");Check(PlayerData.HasCollectedCoinPickup("yeast-chimney-east-cache")&&PlayerData.HasCollectedCoinPickup("yeast-chimney-basin-cache"),"Both earlier branch reserves remain collected");
    }
    static IEnumerable<double> Lift(FermentationUpdraft field,float x,float height,float exitX,float landY)
    {
        int before=field.AppliedFrames;float start=Hero().transform.position.y;foreach(var w in TravelX(x,true))yield return w;Check(field.Contains(Hero().transform.position),"Actual jump enters the physical current");foreach(var w in Until(()=>Hero().transform.position.y>=height,12,"Warm current accelerates actual rigidbody upward"))yield return w;Check(field.AppliedFrames>before+8&&Hero().transform.position.y>start+2&&Hero().GetComponent<Rigidbody2D>().linearVelocity.y>0,"Genuine sustained upward acceleration without teleport");foreach(var w in TravelX(exitX,false))yield return w;yield return 2.5;Vector3 p=Hero().transform.position;Check(Hero().isGrounded&&Mathf.Abs(p.x-exitX)<1&&Mathf.Abs(p.y-landY)<.9f,"Actual lateral current exit lands "+p+" expected "+exitX+","+landY);
    }
    static IEnumerable<double> TravelX(float x,bool jump){double end=EditorApplication.timeSinceStartup+8;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.28f||jump&&!started){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual horizontal input timed out "+x);var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();}
    static IEnumerable<double> Move(float x,float y,bool jump){float start=Hero().transform.position.y;foreach(var w in TravelX(x,jump))yield return w;yield return Mathf.Abs(y-start)>9?2.7:1.12;var p=Hero().transform.position;Check(Hero().isGrounded&&Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f,"Actual landed "+p+" expected "+x+","+y);}
    static IEnumerable<double> Board(MovingPlatform2D m){foreach(var w in TravelX(m.CurrentPosition.x,true))yield return w;yield return .75;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.y-m.CurrentPosition.y-2.24f)<.9f,"Actual jump boards basin raft");}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .18;}
    static IEnumerable<double> Attack(){var a=InputSystem.actions.FindAction("Attack");a.Disable();a.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();yield return .24;InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();yield return .65;}
    static IEnumerable<double> Until(Func<bool> c,double timeout,string title){double end=EditorApplication.timeSinceStartup+timeout;while(!c()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(title+" timed out");yield return .035;}Check(true,title);}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static void Check(bool ok,string title){if(!ok)throw new InvalidOperationException(title);Debug.Log("Chimneys QA: "+title);}
    static void OnPlay(PlayModeStateChange c){if(c==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
