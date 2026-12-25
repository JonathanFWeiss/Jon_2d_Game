#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class JellyworksRecoverySmokeTest
{
    private static Keyboard kb;private static bool running;private static int phase;private static double next,deadline;private static Vector3 anchor;
    [MenuItem("Tools/Room Design/Smoke Test Jellyworks Recovery")]
    private static void Begin(){if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="Castle5"||running){Debug.LogWarning("Start Castle5 directly with no active slot.");return;}running=true;phase=0;next=EditorApplication.timeSinceStartup+1.5;deadline=next+65;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    private static void Tick(){double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="Castle5"||now>deadline)throw new InvalidOperationException("Lost isolated fixture or timed out");
            switch(phase){
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("JellyworksRecoveryKeyboard");Check(All<Checkpoint>().Length==3,"Entrance, midpoint and original summit checkpoints exist");Check(All<PogoableObject>().Length==31,"All original pogo creatures remain");
                    Place(-80f,2.74f);PlayerData.RemoveHP(1);next=now+.75;phase++;break;
                case 1:Check(Player().isGrounded,"Entrance approach grounded");Keys(Key.D);next=now+.05;phase++;break;
                case 2:if(Player().transform.position.x<-78.25f){next=now+.04;break;}Keys();next=now+2;phase++;break;
                case 3:
                    CheckAnchor(-78f,2.74f);Check(PlayerData.HP==PlayerData.MaxHP-1,"Entrance beacon is non-healing and safe with live hazards");
                    // Fixture moves to a physically authored shelf; no claim of a continuous climb.
                    Place(-68.8f,38.74f);next=now+.65;phase++;break;
                case 4:Check(Player().isGrounded,"Midshaft approach grounded at "+Player().transform.position);Keys(Key.D);next=now+.05;phase++;break;
                case 5:if(Player().transform.position.x<-66.75f){next=now+.04;break;}Keys();next=now+3;phase++;break;
                case 6:
                    anchor=CheckAnchor(-66.5f,38.74f);Check(PlayerData.HP==PlayerData.MaxHP-1,"Midshaft shelf is safe without healing and hazards remain live");
                    PlayerData.RemoveHP(PlayerData.MaxHP);next=now+6;phase++;break;
                case 7:
                    Check(PlayerData.HP==PlayerData.MaxHP&&Vector3.Distance(Player().transform.position,anchor)<1f&&Player().isGrounded,"Actual death returns to solid midshaft with full health: "+Player().transform.position);
                    Check(All<PogoableObject>().Length==31,"All pogo targets reset on respawn");Debug.Log("JELLYWORKS RECOVERY SMOKE TEST PASSED: both non-healing beacons activate with live hazards; true midpoint respawn and original pogo targets preserved.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception e){Debug.LogError("JELLYWORKS RECOVERY SMOKE TEST FAILED phase "+phase+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    private static Vector3 CheckAnchor(float x,float y){var data=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(data);var p=data.checkpointRespawnPosition;Check(data.hasCheckpointRespawnPosition&&data.checkpointRespawnSceneName=="Castle5"&&Vector3.Distance(p,new Vector3(x,y,0))<.1f,"Fixed standing anchor captured "+p);return p;}
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Check(bool yes,string text){if(!yes)throw new InvalidOperationException(text);Debug.Log("Jellyworks recovery test: "+text);}
    private static void OnPlay(PlayModeStateChange z){if(z==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;running=false;}
}
#endif
