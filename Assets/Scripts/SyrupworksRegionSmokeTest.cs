#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class SyrupworksRegionSmokeTest
{
    private static Keyboard keyboard;
    private static int step;
    private static double next;
    private static bool running;
    private static Vector3 swimStart;

    [MenuItem("Tools/Scene Map/Smoke Test Syrupworks Region")]
    private static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||
            SceneManager.GetActiveScene().name!="Castle12"||!Application.CanStreamedLevelBeLoaded("SyrupworksPressureLock"))
        {Debug.LogWarning("Open Castle12 directly in Play Mode, no active slot, with both Syrupworks rooms enabled.");return;}
        running=true;step=0;next=EditorApplication.timeSinceStartup+1.2;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlayMode;
    }
    private static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot)throw new InvalidOperationException("Test lost isolation");
            switch(step++)
            {
                case 0:
                    keyboard=InputSystem.AddDevice<Keyboard>("StickmanSyrupworksRegionKeyboard");
                    PlayerData.TryGrantUniqueInventoryItem(TransitSealPickup.ItemName);
                    PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);
                    Place(-57.2f,3f);Wait(.5);break;
                case 1: Keys(Key.E);Wait(.35);break;
                case 2: Keys();Wait(2.4);break;
                case 3:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksRailhead","Northbound passage enters the new region");
                    Check(Mathf.Abs(Player().transform.position.x+79.2f)<2,"Railhead entry is safe");
                    Check(GameObject.Find("Original Syrupworks panorama")!=null,"New region renders distinct backdrop");
                    Check(PlayerData.HasVisitedScene("SyrupworksRailhead"),"New region visit recorded");
                    Check(!Find("Railhead ground patrol").activeInHierarchy&&!Find("Railhead overhead guard").activeInHierarchy,"Railhead entry is outside both encounter zones");
                    Place(-70f,2.75f);Wait(.7);break;
                case 4:
                    Check(StoryJournal.IsRecorded("railhead-log"),"Railhead transfer clue recorded");
                    Debug.Log("Syrupworks railhead preview ready.");
                    Wait(12);break;
                case 5: Place(12.5f,2.75f);Wait(.5);break;
                case 6: Keys(Key.E);Wait(.35);break;
                case 7: Keys();Wait(2.4);break;
                case 8:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksPressureLock","Railhead enters pressure lock");
                    Check(Mathf.Abs(Player().transform.position.x+79.2f)<2,"Pressure lock arrival safe");
                    Check(!Control().IsOpen,"Fresh pressure control closed");
                    Check(!Find("Raised pressure decks").activeInHierarchy,"Bridge decks start lowered");
                    var gate=Door("Castle7");
                    Check(gate.GetComponent<RoomDoorVisual>()?.RenderedLocked==true,"Closed bypass visibly barred");
                    gate.ChangeSceneNow();
                    Check(SceneManager.GetActiveScene().name=="SyrupworksPressureLock","Locked bypass cannot be skipped");
                    Place(-61.5f,-.6f);Wait(.4);break;
                case 9:
                    Check(Player().isSwimming,"Entering pressure basin activates swimming");
                    swimStart=Player().transform.position;Keys(Key.D,Key.S);Wait(.55);break;
                case 10:
                    Keys();
                    Check(Player().transform.position.x>swimStart.x+.5f&&Player().transform.position.y<swimStart.y-.5f,"Directional swimming works in new basin");
                    Place(-54f,-1.85f);Wait(.7);break;
                case 11:
                    Check(PlayerData.HasCollectedCoinPickup("syrupworks-pressure-cache"),"Pressure basin cache collected");
                    Place(-46.4f,2.25f);Wait(.25);break;
                case 12:
                    Check(Player().isSwimming,"Traveler reaches swimming surface beside bank");
                    Keys(Key.D,Key.Space);Wait(.65);break;
                case 13:
                    Keys();
                    Check(Player().transform.position.x>-45f&&!Player().isSwimming,"Real swim-jump clears the far bank");
                    Place(-40.5f,2.75f);Wait(.7);break;
                case 14:
                    Check(StoryJournal.IsRecorded("sluice-record"),"Altered sluice evidence recorded");
                    Place(-33f,2.75f);Wait(.4);break;
                case 15: Keys(Key.E);Wait(.35);break;
                case 16:
                    Keys();
                    Check(Control().IsOpen&&Find("Raised pressure decks").activeInHierarchy,"Interaction permanently raises pressure decks");
                    Check(Door("Castle7").GetComponent<RoomDoorVisual>()?.RenderedLocked==false,"Intake bypass visibly opens");
                    Debug.Log("Pressure control preview ready.");
                    Wait(12);break;
                case 17: Place(-50.5f,4.1f);Wait(.85);break;
                case 18: Check(Player().transform.position.y>2.5f&&!Player().isSwimming,"Raised deck supports traveler above syrup");Place(-21.5f,2.75f);Wait(.4);break;
                case 19: Keys(Key.E);Wait(.35);break;
                case 20: Keys();Wait(2.4);break;
                case 21:
                    Check(SceneManager.GetActiveScene().name=="Castle7","New shortcut returns to the old intake");
                    Check(Mathf.Abs(Player().transform.position.x+67f)<2,"Shortcut entry is safe");
                    Place(-69.6f,2.75f);Wait(.4);break;
                case 22: Keys(Key.E);Wait(.35);break;
                case 23: Keys();Wait(2.4);break;
                case 24:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksPressureLock","Old intake shortcut returns to pressure lock");
                    Check(Mathf.Abs(Player().transform.position.x+25.9f)<2,"Pressure unlock return entry safe");
                    Check(Control().IsOpen&&Find("Raised pressure decks").activeInHierarchy,"Raised platforms persist across room visits");
                    Check(PlayerData.HasCollectedCoinPickup("syrupworks-pressure-cache"),"Underwater reward remains recorded");
                    Place(-83.84f,3f);Wait(.4);break;
                case 25: Keys(Key.E);Wait(.35);break;
                case 26: Keys();Wait(2.4);break;
                case 27:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksRailhead","Pressure lock returns to North Railhead");
                    Check(Mathf.Abs(Player().transform.position.x-7.5f)<2&&!Find("Railhead ground patrol").activeInHierarchy&&PlayerData.HP>0,"Far railhead arrival is safe from patrol");
                    Place(-83.84f,3f);Wait(.4);break;
                case 28: Keys(Key.E);Wait(.35);break;
                case 29: Keys();Wait(2.4);break;
                case 30:
                    Check(SceneManager.GetActiveScene().name=="Castle12","North Railhead returns to Neutral Station");
                    Check(PlayerData.HasInventoryItem(SyrupworksSluiceControl.SluiceItemName),"Permanent world state retained");
                    Debug.Log("SYRUPWORKS REGION SMOKE TEST PASSED.");
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception error)
        {
            Debug.LogError("SYRUPWORKS REGION SMOKE TEST FAILED: "+error);Stop();EditorApplication.ExitPlaymode();
        }
    }
    private static SyrupworksSluiceControl Control()=>UnityEngine.Object.FindAnyObjectByType<SyrupworksSluiceControl>();
    private static RoomTransition Door(string destination)=>UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(x=>x.sceneToLoad==destination);
    private static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).Single(x=>x.name==name).gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y)
    {
        var player=Player();player.transform.position=new Vector3(x,y,0);var body=player.GetComponent<Rigidbody2D>();
        body.position=player.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
    }
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    private static void Wait(double seconds)=>next=EditorApplication.timeSinceStartup+seconds;
    private static void Check(bool valid,string desc)
    {if(!valid)throw new InvalidOperationException(desc);Debug.Log("Syrupworks region test: "+desc);}
    private static void OnPlayMode(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop()
    {
        EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlayMode;
        if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);keyboard=null;running=false;
    }
}
#endif
