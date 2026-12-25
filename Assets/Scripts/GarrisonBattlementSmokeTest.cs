#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class GarrisonBattlementSmokeTest
{
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static readonly Segment[] Route={
        new Segment(-76.5f,2.74f),new Segment(-73.2f,4.74f,true),new Segment(-69.8f,4.74f),
        new Segment(-65.7f,6.74f,true),new Segment(-61.2f,6.74f),new Segment(-57.3f,8.74f,true),
        new Segment(-53.2f,8.74f),new Segment(-49.3f,10.74f,true),new Segment(-45.2f,10.74f),
        new Segment(-41.3f,12.74f,true),new Segment(-37.2f,12.74f),new Segment(-33.3f,14.74f,true),
        new Segment(-28.5f,14.74f),new Segment(-24.4f,12.74f,true),new Segment(-19.3f,12.74f),
        new Segment(-15.3f,10.74f,true),new Segment(-11.2f,10.74f),new Segment(-7.3f,12.74f,true),
        new Segment(-3.2f,12.74f),new Segment(.7f,14.74f,true),new Segment(2.3f,14.74f),
        new Segment(6.6f,2.74f),new Segment(-5.9f,2.74f),new Segment(-9f,4.74f,true),
        new Segment(-11f,4.74f),new Segment(-14.5f,2.74f,true),new Segment(-17.7f,2.74f),
        new Segment(-21.2f,4.74f,true),new Segment(-23.7f,4.74f),new Segment(-27.2f,2.74f,true),
        new Segment(-29.8f,2.74f),new Segment(-33.5f,4.74f,true),new Segment(-36.8f,4.74f),
        new Segment(-40.3f,2.74f,true),new Segment(-42.1f,2.74f),new Segment(-45.3f,1.74f),
        new Segment(-47.6f,1.74f),new Segment(-50.5f,-.26f),new Segment(-54.2f,1.74f,true),
        new Segment(-55.1f,1.74f),new Segment(-58.7f,2.74f,true),new Segment(-68.5f,2.74f),
        new Segment(-72.0f,4.74f,true),new Segment(-74.8f,4.74f),new Segment(-78.5f,2.74f,true),
        new Segment(-83.7f,2.74f)
    };
    private static int phase,index;private static double next,deadline,segmentDeadline,settle;
    private static bool running,arrived,routing;private static Keyboard kb;private static Gamepad pad;private static EnemyBase guard;
    private const string SceneName="CastleGarrisonBattlements";
    [MenuItem("Tools/Scene Map/Smoke Test Garrison Battlements")]
    private static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=SceneName||running)
        {Debug.LogWarning("Start the battlements directly in Play Mode with no active save slot.");return;}
        running=true;phase=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+235;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick(){
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{
            CheckIsolation(now);
            if(routing){RouteStep(now);return;}
            switch(phase){
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("BattlementsTraversalTest");pad=InputSystem.AddDevice<Gamepad>("BattlementsCombatTest");
                    Check(!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName),"Fresh player starts without Dash");
                    string[] enemies={"Courtyard raider","Broken rampart skirmisher","Trench raider","Wall rook","Watch deck skirmisher","Far wall sentry","Far battlement scout","Lower wall raider"};
                    Check(enemies.All(n=>Find(n)!=null&&!Find(n).activeInHierarchy),"Eight placed enemies dormant on arrival");
                    Place(-68.4f,2.74f);Advance(.45);break;
                case 1:
                    guard=Find("Courtyard raider").GetComponent<EnemyBase>();
                    Check(guard.gameObject.activeInHierarchy&&!Find("Far battlement scout").activeInHierarchy,"Approach wakes local raider, not distant scout");
                    Place(guard.transform.position.x+3.55f,2.74f);Keys(Key.A);Advance(.08);break;
                case 2:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                    InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.3);break;
                case 3:InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.55);break;
                case 4:
                    Check(guard==null||guard.hp<=0,"Real controller sword defeats courtyard raider");
                    foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);
                    foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);
                    Place(-79.2f,2.74f);PlayerData.RestoreFullHP();Advance(.55);break;
                case 5:
                    Debug.Log("Battlements continuous basic movement and jumps; enemies isolated for geometry.");
                    index=0;routing=true;arrived=false;segmentDeadline=0;Advance(.05);break;
                case 6:
                    Check(PlayerData.HasCollectedCoinPickup("garrison-battlement-payroll"),"Upper rampart reward collected");
                    Check(PlayerData.HasCollectedCoinPickup("garrison-battlement-trench"),"Lower trench reward collected");
                    Check(PlayerData.HP>0&&Player().isGrounded,"Full upper/lower loop completes safely");
                    Keys(Key.E);Advance(.3);break;
                case 7:Keys();Advance(2.4);break;
                case 8:
                    Check(SceneManager.GetActiveScene().name=="Castle6"&&Mathf.Abs(Player().transform.position.x+14.7f)<2,"Returns safely to Garrison");
                    Check(!All<EnemyBase>().Any(e=>e.gameObject.activeInHierarchy),"Garrison remains a safe refuge");
                    Keys(Key.D);Advance(.65);break;
                case 9:Keys();Advance(.35);break;
                case 10:Keys(Key.E);Advance(.3);break;
                case 11:Keys();Advance(2.4);break;
                case 12:
                    Check(SceneManager.GetActiveScene().name==SceneName&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Actual safe-hub door re-enters battle room");
                    Check(PlayerData.HasCollectedCoinPickup("garrison-battlement-payroll")&&PlayerData.HasCollectedCoinPickup("garrison-battlement-trench"),"Both one-time caches remain claimed");
                    Check(Find("Abandoned payroll")==null&&Find("Trench supply cache")==null,"Reloaded caches cannot be farmed");
                    Debug.Log("GARRISON BATTLEMENT SMOKE TEST PASSED: safe hub, real sword, continuous upper and lower geometry, both caches and return.");
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception ex){Debug.LogError("GARRISON BATTLEMENT SMOKE TEST FAILED phase "+phase+" route "+index+": "+ex);Stop();EditorApplication.ExitPlaymode();}
    }
    private static void RouteStep(double now){
        Segment target=Route[index];var hero=Player();Vector3 p=hero.transform.position;
        if(segmentDeadline==0){segmentDeadline=now+(target.jump?4.5:Math.Max(4,Math.Abs(target.x-p.x)/4+3));arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException("Route failed toward ("+target.x+","+target.y+"), actual "+p);
        if(!arrived){
            float dx=target.x-p.x;
            if(Mathf.Abs(dx)<.28f){Keys();arrived=true;settle=now+(index==21?2:1);}
            else{Key direction=dx>0?Key.D:Key.A;if(target.jump)Keys(direction,Key.Space);else Keys(direction);}
            next=now+.035;return;
        }
        if(now<settle){next=now+.05;return;}
        Check(Mathf.Abs(p.x-target.x)<.8f&&Mathf.Abs(p.y-target.y)<.85f&&hero.isGrounded,"Actual route "+index+" landed at "+p+" expected ("+target.x+","+target.y+")");
        if(index==20){Debug.Log("Battlement summit preview ready");next=now+8;}else next=now+.08;
        index++;segmentDeadline=0;arrived=false;
        if(index>=Route.Length){routing=false;next=now+.3;}
    }
    private static void CheckIsolation(double now){if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Test lost isolation or timed out.");}
    private static T[] All<T>() where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Advance(double seconds){phase++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Battlements test: "+message);}
    private static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;routing=false;running=false;}
}
#endif
