#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
/// <summary>Validates the advertised ground fallback in both cuts without the Dash upgrade.
/// Enemy and timed projectile mechanics are independently tested by DropfieldsSmokeTest.</summary>
public static class DropfieldsFallbackSmokeTest
{
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static Segment S(float x,float y,bool jump=false)=>new Segment(x,y,jump);
    private static readonly Segment[] Route={
        S(-76.5f,2.74f),S(-73.1f,4.74f,true),S(-69.7f,4.74f),S(-68.4f,2.74f),
        S(-52.5f,2.74f),S(-49.5f,.74f),S(-47.3f,.74f),S(-43.5f,-1.26f),
        S(-39.3f,.74f,true),S(-35.4f,.74f),S(-33.65f,2.74f,true),S(-31.0f,4.74f,true),
        S(-28.3f,4.74f),S(-24.5f,6.74f,true),S(-23.3f,6.74f),S(-21.3f,8.74f,true),S(-18.6f,10.74f,true),
        S(-15.3f,10.74f),S(-11.7f,8.74f,true),S(-7.3f,8.74f),S(-3.8f,1.74f),S(-2.3f,1.74f),
        S(0,-.26f),S(3.5f,1.74f,true),S(5.1f,1.74f),S(6.85f,2.74f,true),
        S(9.2f,4.74f,true),S(12.4f,4.74f),S(15.6f,6.74f,true),S(21.35f,6.74f),
        S(22.4f,8.74f,true),S(25.3f,10.74f,true),S(29,10.74f)
    };
    private static Keyboard kb;private static bool running,routing,arrived;private static int idx,phase;
    private static double next,deadline,segmentDeadline,settle;
    [MenuItem("Tools/Room Design/Smoke Test Dropfields Fallback")]
    private static void Begin(){
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="DropfieldCrosswind"||running){Debug.LogWarning("Start DropfieldCrosswind directly without an active slot.");return;}
        running=true;phase=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+135;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick(){
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Test lost isolation or timed out");
            if(routing){RouteStep(now);return;}
            switch(phase){
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("DropfieldsFallbackKeyboard");
                    Check(!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName),"Fresh player has no Dash");
                    foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);
                    foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);
                    foreach(var portal in All<TimedPortalDrop>())portal.gameObject.SetActive(false);
                    Place(-79.2f,2.74f);next=now+.55;phase++;break;
                case 1:
                    Debug.Log("Continuous Dropfields fallback physics without Dash; enemies and hazardous portal timing isolated.");idx=0;routing=true;arrived=false;segmentDeadline=0;phase++;next=now+.05;break;
                case 2:
                    Check(PlayerData.HasCollectedCoinPickup("dropfield-trench-cache"),"First lower trench reward collected without Dash");
                    Check(!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName),"Both fallback climbs pass without granting Dash");
                    Keys(Key.E);phase++;next=now+.3;break;
                case 3:Keys();phase++;next=now+2.4;break;
                case 4:
                    Check(SceneManager.GetActiveScene().name=="DropfieldWatchPost","Lower alternatives lead to real summit door");
                    Debug.Log("DROPFIELDS FALLBACK SMOKE TEST PASSED: continuous route through both cuts and recovery ramps without Dash.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception e){Debug.LogError("DROPFIELDS FALLBACK SMOKE TEST FAILED phase "+phase+" route "+idx+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    private static void RouteStep(double now){
        var t=Route[idx];var hero=Player();Vector3 p=hero.transform.position;
        if(segmentDeadline==0){segmentDeadline=now+(t.jump?4.5:Math.Max(5,Math.Abs(t.x-p.x)/4+4));arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException("Fallback route failed toward ("+t.x+","+t.y+"), actual "+p);
        if(!arrived){float dx=t.x-p.x;if(Mathf.Abs(dx)<.27f){Keys();arrived=true;settle=now+(Math.Abs(t.y-p.y)>6?2:1);}
            else{Key dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}next=now+.035;return;}
        if(now<settle){next=now+.05;return;}
        Check(Mathf.Abs(p.x-t.x)<.8f&&Mathf.Abs(p.y-t.y)<.85f&&hero.isGrounded,"Fallback route "+idx+" landed at "+p+" expected ("+t.x+","+t.y+")");
        idx++;segmentDeadline=0;arrived=false;if(idx>=Route.Length){routing=false;next=now+.25;}else next=now+.08;
    }
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Dropfields fallback test: "+message);}
    private static void OnPlay(PlayModeStateChange z){if(z==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;routing=false;running=false;}
}
#endif
