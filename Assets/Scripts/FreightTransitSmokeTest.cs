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

public static class FreightTransitSmokeTest
{
    const string Garrison="Castle6",Neutral="Castle12",Court="ArchiveQuillCourt",Office="HarvestInspectionOffice";
    static Keyboard keyboard;static Gamepad gamepad;static IEnumerator<double> run;static double next,deadline;static string testName;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static FreightTransitStation Post()=>UnityEngine.Object.FindAnyObjectByType<FreightTransitStation>();
    static VisualElement Overlay()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("FreightTransitOverlay");
    [MenuItem("Tools/Travel/Smoke Test Freight Travel")]
    static void Begin()
    {
        Start(Garrison,"FREIGHT TRANSIT",Test());
    }
    [MenuItem("Tools/Travel/Smoke Test All Freight Arrivals")]
    static void BeginAll()
    {
        Start(Neutral,"ALL FREIGHT ARRIVALS",TestAll());
    }
    static void Start(string scene,string name,IEnumerable<double> routine)
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=scene){Debug.LogWarning("Start "+scene+" directly in Play Mode without a save slot.");return;}
        testName=name;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.8;deadline=next+240;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timed out");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log(testName+" SMOKE TEST PASSED");}
        catch(Exception ex){Debug.LogError(testName+" SMOKE TEST FAILED: "+ex+" hero="+Hero()?.transform.position);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static IEnumerable<double> TestAll()
    {
        keyboard=InputSystem.AddDevice<Keyboard>("AllFreightQAKeyboard");gamepad=InputSystem.AddDevice<Gamepad>("AllFreightQAGamepad");yield return .4;
        // Only pre-existing, separately tested story rewards are simulated.
        foreach(string s in new[]{PlayerData.DashPickupItemName,FreightPermitTerminal.PermitItemName,TransitSealPickup.ItemName,SyrupworksSluiceControl.SluiceItemName,PressureRegulator.OverrideItemName,MillhandPullSwitch.AbilityItemName,PlayerData.SecondWindItemName,WindspanReturnControl.PermitItemName,HarvestMachineControl.CutoffItem,HarvestMachineControl.ShortcutItem})PlayerData.TryGrantUniqueInventoryItem(s);
        NearPost();yield return .3;foreach(var w in KeyPress(Key.T))yield return w;Check(Post().Registered&&Overlay()!=null&&Post().Destinations().Count==0,"Neutral registered without auto-discovering any other stop");foreach(var w in KeyPress(Key.T))yield return w;
        foreach(var stop in FreightTransitStation.Stops.Where(s=>s.Scene!=Neutral))
        {
            // Normal approach scenes are fixtures, but each registration and
            // each trip back to Neutral uses the actual on-screen controls.
            SceneManager.LoadScene(stop.Scene);yield return 1.7;NearPost();yield return .35;foreach(var w in KeyPress(Key.T))yield return w;
            Check(Post().Registered&&Overlay()!=null,"Physically registered "+stop.Scene);
            foreach(var w in TravelTo(Neutral))yield return w;CheckArrival(Neutral);
        }
        Check(FreightTransitStation.Stops.All(s=>FreightTransitStation.IsRegistered(s.Scene))&&Post().Destinations().Count==7,"All eight registered; seven alternate destinations visible");
        foreach(var stop in FreightTransitStation.Stops.Where(s=>s.Scene!=Neutral))
        {
            foreach(var w in KeyPress(Key.T))yield return w;foreach(var w in TravelTo(stop.Scene))yield return w;CheckArrival(stop.Scene);
            foreach(var w in KeyPress(Key.T))yield return w;foreach(var w in TravelTo(Neutral))yield return w;CheckArrival(Neutral);
        }
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(FreightTransitStation.Stops.All(s=>FreightTransitStation.IsRegistered(s.Scene))&&Post().Destinations().Count==7,"All eight registration flags and seven choices survive round trip");
    }
    static IEnumerable<double> TravelTo(string destination)
    {
        Check(Overlay()!=null,"Travel ledger opened");int desired=Post().Destinations().ToList().FindIndex(s=>s.Scene==destination);Check(desired>=0,"Earned destination offered: "+destination);
        for(int i=0;i<desired;i++)foreach(var w in KeyPress(Key.DownArrow))yield return w;
        Check(Overlay().Q<Button>("FreightDepart").text.Contains(FreightTransitStation.Get(destination).Name),"Actual choice points to "+destination);
        foreach(var w in KeyPress(Key.E))yield return w;yield return 1.8;
    }
    static IEnumerable<double> Test()
    {
        keyboard=InputSystem.AddDevice<Keyboard>("FreightQAKeyboard");gamepad=InputSystem.AddDevice<Gamepad>("FreightQAGamepad");yield return .4;
        var graph=SceneMapDataLoader.Load();var fresh=FreightTransitStation.ReachableWithInventory(graph,_=>false);Check(fresh.Contains(Garrison)&&!fresh.Contains(Neutral)&&!fresh.Contains(Office),"Fresh graph cannot access late posts");
        Check(FreightTransitStation.Stops.Count==8&&FreightTransitStation.Stops.All(s=>RoomMapAtlas.Get(s.Scene)?.landmarks.Count(l=>l.kind=="transit"&&l.requiredItem==s.Registration)==1),"All eight actual map landmarks match physical registers");
        Place(-65,2.74f);yield return .3;foreach(var w in KeyPress(Key.T))yield return w;Check(Overlay()==null&&!Post().Registered,"Distant T neither opens nor registers");
        NearPost();yield return .3;foreach(var w in KeyPress(Key.T))yield return w;Check(Overlay()!=null&&Time.timeScale==0&&Post().Registered,"Actual T physically registers Garrison and pauses");
        Check(Overlay().Q<Label>("FreightTravelStatus").text.Contains("Transit Seal")&&Post().Destinations().Count==0,"Network remains disabled before Transit Seal");foreach(var w in KeyPress(Key.E))yield return w;Check(SceneManager.GetActiveScene().name==Garrison&&Overlay()!=null,"Actual confirm does not depart without available destination");
        foreach(var w in KeyPress(Key.Escape))yield return w;Check(Overlay()==null&&Time.timeScale>0,"Escape closes and resumes");
        // Existing abilities were tested separately. Fixture awards simulate the
        // earned opening chapter, without touching or advancing an active save.
        foreach(string s in new[]{PlayerData.DashPickupItemName,FreightPermitTerminal.PermitItemName,TransitSealPickup.ItemName})PlayerData.TryGrantUniqueInventoryItem(s);
        PlayerData.MarkSceneVisited(Office);PlayerData.TryGrantUniqueInventoryItem(FreightTransitStation.RegistrationItem(Office));
        Check(!Post().Destinations().Any(s=>s.Scene==Office),"Even a malformed late registration cannot bypass Windspan permit");
        Check(Post().Destinations().Count==0&&!FreightTransitStation.IsRegistered(Neutral),"A known build scene is not a registered destination");
        SceneManager.LoadScene(Neutral);yield return 2.0;NearPost();yield return .35;
        foreach(var w in PadPress(GamepadButton.RightStick))yield return w;
        Check(Overlay()!=null&&Time.timeScale==0&&Post().Registered&&Post().Destinations().Count==1,"Actual R3 registers Neutral Station and lists exactly the earned Garrison");
        Check(Overlay().Q<Label>("freight-stop-"+Garrison)!=null&&Overlay().Q<Label>("freight-stop-"+Office)==null,"Visible panel withholds unearned late stop");
        Debug.Log("FREIGHT REGISTER PREVIEW READY");yield return 10;
        foreach(var w in PadPress(GamepadButton.North))yield return w;yield return 2.2;CheckArrival(Garrison);
        foreach(var w in KeyPress(Key.T))yield return w;Check(Overlay()!=null&&Overlay().Q<Label>("freight-stop-"+Neutral)!=null,"Return ledger lists registered Neutral Station");foreach(var w in KeyPress(Key.E))yield return w;yield return 2.2;CheckArrival(Neutral);
        // Register a second destination by the same real input at its own
        // physically reached-safe-arrival fixture, then select with D-pad.
        SceneManager.LoadScene(Court);yield return 2.0;NearPost();yield return .3;foreach(var w in KeyPress(Key.T))yield return w;
        Check(Overlay()!=null&&Post().Registered&&Post().Destinations().Count==2,"Reading Court actual registration lists two earned refuges");
        foreach(var w in PadPress(GamepadButton.DpadDown))yield return w;Check(Overlay().Q<Button>("FreightDepart").text.Contains("Neutral Station"),"D-pad changes selected destination");foreach(var w in KeyPress(Key.E))yield return w;yield return 2.2;CheckArrival(Neutral);
        foreach(var w in KeyPress(Key.T))yield return w;Check(Overlay()!=null&&Post().Destinations().Count==2,"All three genuine registrations persist through room loads");foreach(var w in PadPress(GamepadButton.East))yield return w;Check(Overlay()==null&&Time.timeScale>0&&SceneManager.GetActiveScene().name==Neutral,"Controller B cancels without travel");
        var save=PlayerData.CreateSaveData();GameMaster.WriteCheckpointSaveData(save);var json=JsonUtility.ToJson(save);var roundTrip=JsonUtility.FromJson<PlayerSaveData>(json);PlayerData.Reset();Check(!FreightTransitStation.IsRegistered(Garrison),"New save does not inherit freight registration");PlayerData.ApplySaveData(roundTrip);
        Check(FreightTransitStation.IsRegistered(Garrison)&&FreightTransitStation.IsRegistered(Neutral)&&FreightTransitStation.IsRegistered(Court)&&Post().Destinations().Count==2,"Registration and visit flags survive JSON; unreachable late registration still omitted");
        Check(roundTrip.hasCheckpointRespawnPosition&&roundTrip.checkpointRespawnSceneName==Neutral&&Vector2.Distance(roundTrip.checkpointRespawnPosition,Post().transform.position)<.1f,"Confirmed arrival recovery anchor persisted");
    }
    static void CheckArrival(string expected)
    {
        Check(SceneManager.GetActiveScene().name==expected&&Hero()!=null&&Post()!=null&&Hero().isGrounded&&Vector2.Distance(Hero().transform.position,Post().transform.position)<1.0f&&Time.timeScale>0&&Overlay()==null,"Actual travel reached safe grounded "+expected);
        var save=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(save);Check(save.hasCheckpointRespawnPosition&&save.checkpointRespawnSceneName==expected&&Vector2.Distance(save.checkpointRespawnPosition,Post().transform.position)<.1f,"Travel establishes real refuge recovery anchor");
    }
    static void NearPost()=>Place(Post().transform.position.x,Post().transform.position.y);
    static void Place(float x,float y){var hero=Hero();var rb=hero.GetComponent<Rigidbody2D>();rb.position=new Vector2(x,y);hero.transform.position=rb.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerable<double> KeyPress(Key k){InputSystem.QueueStateEvent(keyboard,new KeyboardState(k));yield return .25;InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return .25;}
    static IEnumerable<double> PadPress(GamepadButton b){InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(b));yield return .25;InputSystem.QueueStateEvent(gamepad,new GamepadState());yield return .25;}
    static void Check(bool yes,string label){if(!yes)throw new InvalidOperationException(label);Debug.Log("Freight QA: "+label);}
    static void OnPlay(PlayModeStateChange c){if(c==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);if(gamepad!=null&&gamepad.added)InputSystem.RemoveDevice(gamepad);keyboard=null;gamepad=null;run?.Dispose();run=null;}
}
#endif
