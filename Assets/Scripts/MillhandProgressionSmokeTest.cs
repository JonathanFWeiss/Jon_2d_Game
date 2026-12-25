#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class MillhandProgressionSmokeTest
{
    private static Keyboard keyboard;
    private static int step;
    private static double next, deadline;
    private static bool running;
    [MenuItem("Tools/Scene Map/Smoke Test Millhand Progression")]
    private static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||SceneManager.GetActiveScene().name!="Castle6"||!Application.CanStreamedLevelBeLoaded("CastleMillAnnex"))
        {Debug.LogWarning("Open Castle6 directly in Play Mode with no active slot.");return;}
        running=true;step=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+100;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlayMode;
    }
    private static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Test lost isolation or timed out");
            switch(step)
            {
                case 0:
                    keyboard=InputSystem.AddDevice<Keyboard>("MillhandTestKeyboard");
                    Check(!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName)&&!Switch().IsPulled,"Fresh traveler lacks Millhand and annex latch");
                    Door("CastleMillAnnex").ChangeSceneNow();
                    Check(SceneManager.GetActiveScene().name=="Castle6","Annex door refuses travel before chain is released");
                    Place(-67f,2.75f);Advance(.4);break;
                case 1:Keys(Key.E);Advance(.35);break;
                case 2:
                    Keys();Check(!Switch().IsPulled&&!PlayerData.HasInventoryItem(MillhandPullSwitch.AnnexLatchItemName),"Without glove chain interaction does not unlock anything");
                    // Explicit test-only scene staging avoids replaying the entire established castle circuit.
                    SceneManager.LoadScene("Castle3");Advance(2.4);break;
                case 3:
                    Check(!Find("Miller after the First Stack").activeInHierarchy,"Miller waits until the First Stack is defeated");
                    Place(-40f,3f);Advance(1.2);break;
                case 4:
                    BossBase boss=UnityEngine.Object.FindAnyObjectByType<BossBase>();
                    Check(boss!=null,"First Stack encounter spawns");
                    boss.TakeDamage(boss.hp+1);Advance(1.1);break;
                case 5:
                    Check(PlayerData.HasCompletedGauntlet(new[]{"castle3-first-stack"})&&Find("Miller after the First Stack").activeInHierarchy,
                        "Victory reveals the miller");
                    Place(-34.3f,2.75f);Advance(.6);break;
                case 6:Keys(Key.E);Advance(.35);break;
                case 7:
                    Keys();Check(Miller().ActiveBeatId=="miller-millhand","Miller presents scripted equipment dialogue");
                    Debug.Log("Miller dialogue preview ready.");Advance(10);break;
                case 8:Keys(Key.E);Advance(.35);break;
                case 9:
                    Keys();
                    if(Miller().ActiveBeatId!=null){step=8;next=EditorApplication.timeSinceStartup+.3;break;}
                    Check(PlayerData.GetInventoryItemCount(MillhandPullSwitch.AbilityItemName)==1,"Finishing miller dialogue grants permanent Millhand");
                    SceneManager.LoadScene("Castle6");Advance(2.4);break;
                case 10:
                    Check(PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName)&&!Switch().IsPulled,"Glove persists and latch still awaits pull");
                    Place(-67f,2.75f);Advance(.5);break;
                case 11:Keys(Key.E);Advance(.35);break;
                case 12:
                    Keys();
                    Check(Switch().IsPulled&&PlayerData.HasInventoryItem(MillhandPullSwitch.AnnexLatchItemName),"Real interaction releases annex latch");
                    Check(Door("CastleMillAnnex").GetComponent<RoomDoorVisual>()?.RenderedLocked==false,"Pulled latch removes doorway bars");
                    Place(-62f,3f);Advance(.4);break;
                case 13:Keys(Key.E);Advance(.35);break;
                case 14:Keys();Advance(2.4);break;
                case 15:
                    Check(SceneManager.GetActiveScene().name=="CastleMillAnnex"&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Mill Annex opens at safe arrival");
                    Check(!Switch().IsPulled&&Find("Hanging mill platform").transform.position.y>8f&&!Find("Mill annex loft cache").activeInHierarchy,"Platform starts raised and reward concealed");
                    Place(-73f,2.75f);Advance(.5);break;
                case 16:Keys(Key.E);Advance(.35);break;
                case 17:Keys();Advance(1.7);break;
                case 18:
                    Check(Switch().IsPulled&&Switch().MotionComplete&&Mathf.Abs(Find("Hanging mill platform").transform.position.y-3f)<.1f,"Millhand lowers real platform to accessible position");
                    Check(Find("Mill annex loft cache").activeInHierarchy&&Find("Seed ledger").activeInHierarchy,"Platform pull reveals cache and optional ledger");
                    Place(-70.3f,2.75f);Advance(.35);break;
                case 19:Keys(Key.Space);Advance(.18);break;
                case 20:Keys(Key.D,Key.Space);Advance(.42);break;
                case 21:Keys();Advance(.65);break;
                case 22:
                    Check(Player().transform.position.y>4.2f&&Player().transform.position.x>-68f&&Player().transform.position.x<-63f,"Actual jump lands on lowered platform");
                    Debug.Log("Millhand platform preview ready.");Advance(8);break;
                case 23:
                    Place(-64.5f,5.1f);Advance(.6);break;
                case 24:Keys(Key.D,Key.Space);Advance(.65);break;
                case 25:Keys();Advance(.8);break;
                case 26:
                    Debug.Log("Loft jump landing: "+Player().transform.position);
                    Check(Player().transform.position.y>5.8f&&Player().transform.position.x>-62.4f,"A second real jump reaches the seed-ledger loft");
                    Place(-58.3f,6.7f);Advance(.8);break;
                case 27:
                    Check(PlayerData.HasCollectedCoinPickup("castle-mill-annex-cache")&&PlayerData.Coins>=15,"Annex coin cache collected once");
                    Check(StoryJournal.IsRecorded("mill-seed-ledger"),"Optional seed ledger recorded");
                    Place(-83.84f,3f);Advance(.4);break;
                case 28:Keys(Key.E);Advance(.35);break;
                case 29:Keys();Advance(2.4);break;
                case 30:
                    Check(SceneManager.GetActiveScene().name=="Castle6"&&Switch().IsPulled,"Garrison return preserves latch");
                    Place(-62f,3f);Advance(.4);break;
                case 31:Keys(Key.E);Advance(.35);break;
                case 32:Keys();Advance(2.4);break;
                case 33:
                    Check(SceneManager.GetActiveScene().name=="CastleMillAnnex"&&Switch().MotionComplete&&Mathf.Abs(Find("Hanging mill platform").transform.position.y-3f)<.1f,"Revisit restores final physical platform state");
                    Check(PlayerData.HasCollectedCoinPickup("castle-mill-annex-cache")&&GameObject.Find("Mill annex loft cache")==null,"Optional coin cannot be collected again");
                    Debug.Log("MILLHAND PROGRESSION SMOKE TEST PASSED.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("MILLHAND PROGRESSION SMOKE TEST FAILED at step "+step+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    private static MillhandPullSwitch Switch()=>UnityEngine.Object.FindAnyObjectByType<MillhandPullSwitch>();
    private static PersistentConversation Miller()=>UnityEngine.Object.FindAnyObjectByType<PersistentConversation>();
    private static RoomTransition Door(string name)=>UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(x=>x.sceneToLoad==name);
    private static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).Single(x=>x.name==name).gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var p=Player();p.transform.position=new Vector3(x,y,0);Rigidbody2D body=p.GetComponent<Rigidbody2D>();body.position=p.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    private static void Advance(double seconds){step++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool valid,string desc){if(!valid)throw new InvalidOperationException(desc);Debug.Log("Millhand test: "+desc);}
    private static void OnPlayMode(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlayMode;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);keyboard=null;running=false;}
}
#endif
