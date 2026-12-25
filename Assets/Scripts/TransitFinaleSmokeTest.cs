#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class TransitFinaleSmokeTest
{
    private static Keyboard keyboard;
    private static int step;
    private static double next;
    private static bool running;

    [MenuItem("Tools/Opening Chapter/Smoke Test Transit Finale")]
    private static void Begin()
    {
        if (!EditorApplication.isPlaying || PlayerSaveSystem.HasActiveSlot || running ||
            SceneManager.GetActiveScene().name != "Castle10" || !Application.CanStreamedLevelBeLoaded("Castle12"))
        {
            Debug.LogWarning("Start Castle10 directly in Play Mode, no active save slot.");
            return;
        }
        running = true; step = 0; next = EditorApplication.timeSinceStartup + 1.1;
        EditorApplication.update += Tick;
        EditorApplication.playModeStateChanged += OnPlayMode;
    }
    private static void Tick()
    {
        if (EditorApplication.timeSinceStartup < next) return;
        try
        {
            if (PlayerSaveSystem.HasActiveSlot) throw new InvalidOperationException("Test must remain isolated");
            switch (step++)
            {
                case 0:
                    keyboard = InputSystem.AddDevice<Keyboard>("StickmanTransitTestKeyboard");
                    Place(-55.7f,18.8f);
                    Wait(.4);
                    break;
                case 1:
                    KeyE(true); Wait(.3); break;
                case 2:
                    KeyE(false); Wait(2.3); break;
                case 3:
                    Check(SceneManager.GetActiveScene().name=="Castle11","Upper transit station enters Customs");
                    Check(Mathf.Abs(Player().transform.position.x+79.2f)<2,"Safe Customs arrival");
                    Check(!PlayerData.HasInventoryItem(TransitSealPickup.ItemName),"Fresh traveler lacks transit seal");
                    var gate=UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(route=>route.sceneToLoad=="Castle12");
                    Check(gate.GetComponent<RoomDoorVisual>()?.RenderedLocked==true,"Locked doorway shows bars");
                    gate.ChangeSceneNow();
                    Check(SceneManager.GetActiveScene().name=="Castle11","Locked neutral station cannot be bypassed");
                    Place(-64.5f,3f);
                    Wait(1);
                    break;
                case 4:
                    var warrior=UnityEngine.Object.FindAnyObjectByType<GroundPersuerEnemy>();
                    Check(warrior!=null,"Customs wave one spawns guard");
                    Check(Reward()!=null&&!Reward().gameObject.activeInHierarchy,"Seal hidden during combat");
                    Check(Doors().All(door=>door.activeInHierarchy),"Both inspection gates close during arena");
                    warrior.TakeDamage(warrior.hp+1);
                    Wait(1.3);
                    break;
                case 5:
                    var thrower=UnityEngine.Object.FindAnyObjectByType<Thrower>();
                    var shouter=UnityEngine.Object.FindAnyObjectByType<Shouter>();
                    Check(thrower!=null&&shouter!=null,"Second wave spawns both ranged and support guards");
                    thrower.TakeDamage(thrower.hp+1);
                    shouter.TakeDamage(shouter.hp+1);
                    Wait(1.2);
                    break;
                case 6:
                    Check(PlayerData.HasCompletedGauntlet(new[]{"castle11-transit-customs"}),"Customs completion logged");
                    Check(Doors().All(door=>!door.activeInHierarchy),"Both arena gates reopen");
                    Check(Reward()!=null&&Reward().gameObject.activeInHierarchy,"Seal reward revealed");
                    Place(-30,2.75f);
                    Wait(.7);
                    break;
                case 7:
                    Check(PlayerData.HasInventoryItem(TransitSealPickup.ItemName),"Seal collected once");
                    Check(StoryJournal.IsRecorded("customs-warrant"),"Warrant recorded near released cargo");
                    var unlockedGate=UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(route=>route.sceneToLoad=="Castle12");
                    Check(unlockedGate.GetComponent<RoomDoorVisual>()?.Ready==true&&!unlockedGate.GetComponent<RoomDoorVisual>().RenderedLocked,"Seal removes doorway bars without reloading");
                    Place(-21.5f,3f);
                    Wait(.4);
                    break;
                case 8:
                    KeyE(true); Wait(.3); break;
                case 9:
                    KeyE(false); Wait(2.3); break;
                case 10:
                    Check(SceneManager.GetActiveScene().name=="Castle12","Transit Seal opens Neutral Station");
                    Check(Mathf.Abs(Player().transform.position.x+79.2f)<2,"Safe neutral station arrival");
                    Check(!StoryJournal.IsRecorded("marn-account"),"Courier's testimony not recorded at entrance");
                    if (PlayerData.HP == PlayerData.MaxHP) PlayerData.RemoveHP();
                    Check(PlayerData.HP < PlayerData.MaxHP,"Test traveler is injured before reaching the safe station");
                    Place(-73,2.75f); Wait(.8); break;
                case 11:
                    var beacon = GameObject.Find("Neutral station checkpoint")?.GetComponent<CheckpointBeaconVisual>();
                    Check(beacon != null && beacon.Ready,"Safe station renders original checkpoint beacon");
                    Check(PlayerData.HP == PlayerData.MaxHP,"Rest beacon restores traveler health");
                    Place(-65,2.75f);
                    Wait(.8);
                    break;
                case 12:
                    Check(StoryJournal.IsRecorded("marn-account"),"Courier testimony automatically recorded");
                    Check(GameObject.Find("Courier dialogue")!=null,"Courier dialogue visible on approach");
                    Debug.Log("Neutral station preview ready.");
                    Wait(14);
                    break;
                case 13:
                    Place(-83.84f,3f);
                    Wait(.4);
                    break;
                case 14:
                    KeyE(true); Wait(.3); break;
                case 15:
                    KeyE(false); Wait(2.3); break;
                case 16:
                    Check(SceneManager.GetActiveScene().name=="Castle11","Neutral station returns to Customs");
                    Check(Mathf.Abs(Player().transform.position.x+25.9f)<2,"Correct safe Customs return");
                    Check(UnityEngine.Object.FindAnyObjectByType<GroundPersuerEnemy>()==null,"Completed customs patrol does not respawn");
                    Check(PlayerData.HasInventoryItem(TransitSealPickup.ItemName)&&Reward()==null,"Permanent seal does not respawn");
                    Debug.Log("TRANSIT FINALE SMOKE TEST PASSED.");
                    Stop(); EditorApplication.ExitPlaymode(); break;
            }
        }
        catch(Exception ex)
        {
            Debug.LogError("TRANSIT FINALE SMOKE TEST FAILED: "+ex);
            Stop(); EditorApplication.ExitPlaymode();
        }
    }
    private static TransitSealPickup Reward()=>UnityEngine.Object.FindObjectsByType<TransitSealPickup>(FindObjectsInactive.Include).FirstOrDefault();
    private static GameObject[] Doors()=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(root=>root.GetComponentsInChildren<Transform>(true)).Where(t=>t.name=="Customs inspection barrier").Select(t=>t.gameObject).ToArray();
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y)
    {
        var player=Player(); player.transform.position=new Vector3(x,y,0);
        var rb=player.GetComponent<Rigidbody2D>(); rb.position=player.transform.position; rb.linearVelocity=Vector2.zero;
        Physics2D.SyncTransforms();
    }
    private static void KeyE(bool down)=>InputSystem.QueueStateEvent(keyboard,down?new KeyboardState(Key.E):new KeyboardState());
    private static void Wait(double seconds)=>next=EditorApplication.timeSinceStartup+seconds;
    private static void Check(bool valid,string desc)
    {
        if(!valid)throw new InvalidOperationException(desc);
        Debug.Log("Finale test: "+desc);
    }
    private static void OnPlayMode(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop()
    {
        EditorApplication.update-=Tick; EditorApplication.playModeStateChanged-=OnPlayMode;
        if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);
        keyboard=null; running=false;
    }
}
#endif