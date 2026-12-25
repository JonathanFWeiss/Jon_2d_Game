#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class OuterApproachRecoverySmokeTest
{
    private static Keyboard kb;private static int step;private static bool running;private static double next,deadline;
    private static readonly Vector3 Anchor=new Vector3(-46f,6.74f,0);
    [MenuItem("Tools/Room Design/Smoke Test Outer Approach Recovery")]
    private static void Begin(){if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="CastleStart"||running){Debug.LogWarning("Start CastleStart directly without an active slot.");return;}running=true;step=0;next=EditorApplication.timeSinceStartup+1.5;deadline=next+40;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    private static void Tick(){double now=EditorApplication.timeSinceStartup;if(now<next)return;try{
        if(PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="CastleStart"||now>deadline)throw new InvalidOperationException("Lost isolated fixture or timed out");
        switch(step){
            case 0:kb=InputSystem.AddDevice<Keyboard>("OuterRecoveryKeyboard");Check(All<Checkpoint>().Length==2,"Existing eastern and new middle checkpoints exist");
                // Place only for local recovery verification; the original route is preserved.
                Place(-47.55f,6.74f);PlayerData.RemoveHP(1);step++;next=now+.75;break;
            case 1:Check(Player().isGrounded,"Recovery shelf approach is grounded at "+Player().transform.position);Keys(Key.D);step++;next=now+.04;break;
            case 2:if(Player().transform.position.x<-46.2f){next=now+.04;break;}Keys();step++;next=now+3;break;
            case 3:var data=new PlayerSaveData();GameMaster.WriteCheckpointSaveData(data);Check(data.hasCheckpointRespawnPosition&&data.checkpointRespawnSceneName=="CastleStart"&&Vector3.Distance(data.checkpointRespawnPosition,Anchor)<.1f,"Middle beacon records fixed safe standing point");Check(PlayerData.HP==PlayerData.MaxHP-1,"Safe recovery shelf does not heal with live enemies and hazards");PlayerData.RemoveHP(PlayerData.MaxHP);step++;next=now+6;break;
            case 4:Check(Player().isGrounded&&Vector3.Distance(Player().transform.position,Anchor)<1f&&PlayerData.HP==PlayerData.MaxHP,"Actual death recovers to new shelf: "+Player().transform.position+", HP="+PlayerData.HP);Debug.Log("OUTER APPROACH RECOVERY SMOKE TEST PASSED: middle beacon preserves health and safely respawns; original eastern checkpoint retained.");Stop();EditorApplication.ExitPlaymode();break;
        }
    }catch(Exception e){Debug.LogError("OUTER APPROACH RECOVERY SMOKE TEST FAILED step "+step+": "+e);Stop();EditorApplication.ExitPlaymode();}}
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var p=Player();p.transform.position=new Vector3(x,y,0);var rb=p.GetComponent<Rigidbody2D>();rb.position=p.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Check(bool yes,string msg){if(!yes)throw new InvalidOperationException(msg);Debug.Log("Outer Approach recovery test: "+msg);}
    private static void OnPlay(PlayModeStateChange z){if(z==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;running=false;}
}
#endif
