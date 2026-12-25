#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

/// <summary>Checks recovery placement and real checkpoint/death flow with no active save slot.
/// Placement between test areas is a fixture, not an end-to-end route test.</summary>
public static class CrossroadsRecoverySmokeTest
{
    private static Keyboard kb;private static int phase;private static double next,deadline;private static bool running;
    private static Vector3 saved;private static int junctionHp;
    [MenuItem("Tools/Room Design/Smoke Test Crossroads Recovery")]
    private static void Begin(){
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="Castle2"||running){Debug.LogWarning("Start Castle2 directly in Play Mode without an active slot.");return;}
        running=true;phase=0;next=EditorApplication.timeSinceStartup+1.5;deadline=next+85;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick(){double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{
            Check(!PlayerSaveSystem.HasActiveSlot&&now<deadline&&SceneManager.GetActiveScene().name=="Castle2", "Isolated Crossroads fixture retained",false);
            switch(phase){
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("CrossroadsRecoveryKeyboard");
                    Check(All<Checkpoint>().Length==3,"Three authored recovery beacons");
                    Check(!All<RocketPack>().Single().gameObject.activeInHierarchy,"Aerial encounter dormant at room start");
                    Place(-81.94f,2.25f);PlayerData.RemoveHP(1);next=now+1.1;phase++;break;
                case 1:
                    Check(Player().isGrounded&&PlayerData.HP==PlayerData.MaxHP-1,"Western entry stands on safe ground with one missing heart");Keys(Key.D);phase++;next=now+.05;break;
                case 2:
                    if(Player().transform.position.x<-75.2f){next=now+.04;break;}
                    Keys();phase++;next=now+.7;break;
                case 3:
                    CheckCheckpoint(-75f,2.74f);Check(PlayerData.HP==PlayerData.MaxHP-1,"Western checkpoint does not heal");
                    Check(!All<RocketPack>().Single().gameObject.activeInHierarchy,"Western beacon does not activate distant flyer");
                    Place(-68.6f,5f);phase++;next=now+.35;break;
                case 4:
                    Check(All<RocketPack>().Single().gameObject.activeInHierarchy,"Entering aerial encounter activates original flyer");
                    // Isolate the aerial foe just for the mid-shelf trigger test; it was verified above.
                    All<RocketPack>().Single().gameObject.SetActive(false);Place(-49.85f,10.74f);phase++;next=now+.65;break;
                case 5:
                    Check(Player().isGrounded,"Junction shelf start is solid: "+Player().transform.position);junctionHp=PlayerData.HP;Check(junctionHp>0&&junctionHp<PlayerData.MaxHP,"Junction approach has missing health: "+junctionHp);Keys(Key.D);phase++;next=now+.05;break;
                case 6:
                    if(Player().transform.position.x<-49.25f){next=now+.04;break;}
                    Keys();phase++;next=now+.5;break;
                case 7:
                    saved=CheckCheckpoint(-49.1f,10.74f);Check(PlayerData.HP==junctionHp,"Junction checkpoint does not heal: "+junctionHp+" -> "+PlayerData.HP);
                    var stale=new PlayerSaveData{hasCheckpointRespawnPosition=true,checkpointRespawnSceneName="Castle2",checkpointRespawnPosition=new Vector3(-45.4f,8.74f,0)};GameMaster.ApplyCheckpointSaveData(stale);
                    Check(Vector3.Distance(CheckCheckpoint(-49.1f,10.74f),saved)<.1f,"Exact old lava-overlapping save anchor migrates to safe ledge.");PlayerData.RemoveHP(PlayerData.MaxHP);phase++;next=now+5.5;break;
                case 8:
                    Check(PlayerData.HP==PlayerData.MaxHP&&Vector3.Distance(Player().transform.position,saved)<1f&&Player().isGrounded,"Real death returns to the junction shelf at full health");
                    Check(!All<RocketPack>().Single().gameObject.activeInHierarchy,"Flyer is dormant after the junction respawn");
                    RoomTransitionData.SetTarget("Castle2","Castle5toCastle2");SceneManager.LoadScene("Castle2");phase++;next=now+2;break;
                case 9:
                    Check(Player().isGrounded&&Mathf.Abs(Player().transform.position.x-49.12f)<1f,"Eastern reciprocal entry remains safely on its ledge");
                    saved=CheckCheckpoint(50.25f,8.74f);Check(!All<RoomTransition>().Any(d=>d.IsTransitioning),"Eastern checkpoint is outside automatic doorway activation");
                    PlayerData.RemoveHP(PlayerData.MaxHP);phase++;next=now+5.5;break;
                case 10:
                    Check(PlayerData.HP==PlayerData.MaxHP&&Vector3.Distance(Player().transform.position,saved)<1f&&Player().isGrounded,"Real death returns to east ledge without accidental transition: HP="+PlayerData.HP+", actual="+Player().transform.position+", expected="+saved+", grounded="+Player().isGrounded);
                    Debug.Log("CROSSROADS RECOVERY SMOKE TEST PASSED: three non-healing beacons, safe western arrival, local flyer, actual middle and eastern respawns.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception e){Debug.LogError("CROSSROADS RECOVERY SMOKE TEST FAILED phase "+phase+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    private static Vector3 CheckCheckpoint(float x,float y){var fixture=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(fixture);var p=fixture.checkpointRespawnPosition;Check(fixture.hasCheckpointRespawnPosition&&fixture.checkpointRespawnSceneName=="Castle2"&&Mathf.Abs(p.x-x)<1.65f&&Mathf.Abs(p.y-y)<1f,$"Checkpoint captured solid local position {p} near ({x},{y})");return p;}
    private static T[] All<T>() where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Check(bool ok,string message,bool log=true){if(!ok)throw new InvalidOperationException(message);if(log)Debug.Log("Crossroads recovery test: "+message);}
    private static void OnPlay(PlayModeStateChange z){if(z==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;running=false;}
}
#endif
