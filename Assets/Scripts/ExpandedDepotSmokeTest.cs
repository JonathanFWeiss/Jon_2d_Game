#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
public static class ExpandedDepotSmokeTest
{
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static Segment S(float x,float y,bool jump=false)=>new Segment(x,y,jump);
    private static Keyboard kb;private static Gamepad pad;private static EnemyBase guard;private static MovingPlatform2D hoist;
    private static int phase,idx;private static double next,deadline,segmentDeadline,settle,waitUntil;
    private static bool running,routing,arrived,boarding,startedBoard;private static float boardX,boardY;private static Segment[] route;
    [MenuItem("Tools/Room Design/Smoke Test Expanded Freight Depot")]
    private static void Begin(){
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="Castle9"||running){Debug.LogWarning("Start Castle9 directly with no active save.");return;}
        running=true;phase=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+260;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick(){
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Test lost isolation or timed out");
            if(routing){RouteStep(now);return;}if(boarding){BoardStep(now);return;}
            switch(phase){
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("SortingHallTraversal");pad=InputSystem.AddDevice<Gamepad>("SortingHallCombat");
                    string[] names={"Loading stack guard","Sorting stack thrower","Hoist lookout crow","Inventory shelf guard","Overhead crane scout","Cargo east lookout","Maintenance floor raider"};
                    Check(names.All(n=>Find(n)!=null&&!Find(n).activeInHierarchy),"Seven new warehouse placements dormant on arrival");
                    var door=All<RoomTransition>().Single(x=>x.sceneToLoad=="Castle10");
                    Check(door.transform.position.y>19&&!PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName),"Existing Cargo Lift now at summit, still requires permit");
                    Place(-24,4.74f);Advance(.45);break;
                case 1:
                    guard=Find("Loading stack guard").GetComponent<EnemyBase>();Check(guard.gameObject.activeInHierarchy&&!Find("Cargo east lookout").activeInHierarchy,"Nearby enemy activates but distant lookout does not");
                    Place(Mathf.Clamp(guard.transform.position.x+2.8f,-25.8f,-20.35f),4.74f);Keys(Key.A);Advance(.08);break;
                case 2:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                    InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.3);break;
                case 3:InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.55);break;
                case 4:
                    Check(guard==null||guard.hp<=0,"Real controller sword defeats loading-stack guard");IsolateEnemies();PlayerData.RestoreFullHP();
                    Place(-43.5f,2.74f);Advance(.5);break;
                case 5:Keys(Key.E);Advance(.3);break;
                case 6:
                    Keys();Check(PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName),"Actual terminal interaction grants permit");Advance(.25);break;
                case 7:
                    Debug.Log("Warehouse geometry audit from existing control terminal, enemies isolated for route physics.");
                    StartRoute(S(-27.2f,2.74f),S(-23.5f,4.74f,true),S(-20.4f,4.74f),S(-16.7f,6.74f,true),S(-12.3f,6.74f),S(-8.5f,8.74f,true),S(-5.4f,8.74f));break;
                case 8:hoist=Find("Cargo sorting hoist").GetComponent<MovingPlatform2D>();StartBoard(now);break;
                case 9:Keys(Key.A);Advance(.25);break;
                case 10:Keys();waitUntil=now+10;Advance(.15);break;
                case 11:
                    if(hoist.CurrentPosition.y<15.9f){if(now>waitUntil)throw new InvalidOperationException("Hoist never reached upper west");next=now+.05;break;}
                    Check(Player().isGrounded&&Player().transform.position.y>boardY+5,"Player is carried vertically by the four-way hoist");
                    StartRoute(S(-7.2f,18.74f,true),S(-8.7f,18.74f),S(-12.6f,20.74f,true),S(-13.6f,20.74f));break;
                case 12:
                    Check(PlayerData.HasCollectedCoinPickup("castle9-inventory-shelf"),"Optional west shelf cache earned");
                    StartRoute(S(-15.8f,6.74f),S(-12.3f,6.74f),S(-8.5f,8.74f,true),S(-5.4f,8.74f));break;
                case 13:StartBoard(now);break;
                case 14:Keys(Key.D);Advance(.28);break;
                case 15:Keys();waitUntil=now+15;Advance(.15);break;
                case 16:
                    if(hoist.CurrentPosition.x<8.65f||hoist.CurrentPosition.y<16f){if(now>waitUntil)throw new InvalidOperationException("Hoist never reached upper east");next=now+.05;break;}
                    Check(Player().isGrounded&&Player().transform.position.x>boardX+7&&Player().transform.position.y>boardY+5,"Hoist actually carries player both up and across");
                    StartRoute(S(14.5f,18.74f,true),S(16.6f,18.74f));break;
                case 17:Debug.Log("Warehouse summit preview ready.");Advance(7);break;
                case 18:Keys(Key.E);Advance(.3);break;
                case 19:Keys();Advance(2.4);break;
                case 20:
                    Check(SceneManager.GetActiveScene().name=="Castle10"&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Existing permit-gated summit door enters Cargo Lift");
                    Place(-83.84f,2.74f);Advance(.45);break;
                case 21:Keys(Key.E);Advance(.3);break;
                case 22:Keys();Advance(2.4);break;
                case 23:
                    Check(SceneManager.GetActiveScene().name=="Castle9"&&Mathf.Abs(Player().transform.position.x-18.8f)<2&&Player().transform.position.y>18,"Actual return arrives safely at upper sorting deck");
                    Check(!Find("Cargo east lookout").activeInHierarchy,"Summit arrival does not wake adjacent guard");
                    Check(PlayerData.HasCollectedCoinPickup("castle9-inventory-shelf")&&Find("Abandoned inventory cache")==null,"Shelf reward stays claimed on reload");
                    IsolateEnemies();StartRoute(S(12.5f,2.74f),S(17.8f,2.74f),S(12.4f,2.74f),S(9.2f,4.74f,true),S(7.1f,4.74f),S(3.5f,2.74f,true),S(.4f,2.74f),S(-3f,4.74f,true),S(-4.8f,4.74f),S(-8.5f,2.74f,true),S(-19.7f,2.74f),S(-23.3f,4.74f,true),S(-25.8f,4.74f),S(-29.3f,2.74f,true),S(-43.5f,2.74f));break;
                case 24:
                    Check(PlayerData.HasCollectedCoinPickup("castle9-service-floor"),"Lower service floor cache earned on continuous return");
                    SceneManager.LoadScene("Castle9");Advance(1.5);break;
                case 25:
                    Check(PlayerData.HasInventoryItem(FreightPermitTerminal.PermitItemName)&&Find("Service floor cache")==null&&Find("Abandoned inventory cache")==null,"Permit and both caches persist across revisit");
                    Debug.Log("EXPANDED FREIGHT DEPOT SMOKE TEST PASSED: seven enemies, real sword, terminal permit, rectangular hoist vertically and horizontally, optional upper shelf, summit Cargo Lift and lower return loop.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception e){Debug.LogError("EXPANDED FREIGHT DEPOT SMOKE TEST FAILED phase "+phase+" segment "+idx+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    private static void StartRoute(params Segment[] segments){route=segments;idx=0;routing=true;arrived=false;segmentDeadline=0;phase++;next=EditorApplication.timeSinceStartup+.05;}
    private static void RouteStep(double now){
        var t=route[idx];var hero=Player();Vector3 p=hero.transform.position;
        if(segmentDeadline==0){segmentDeadline=now+(t.jump?4.5:Math.Max(5,Math.Abs(t.x-p.x)/4+4));arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException("Route failed toward ("+t.x+","+t.y+"), actual "+p);
        if(!arrived){float dx=t.x-p.x;if(Mathf.Abs(dx)<.27f){Keys();arrived=true;settle=now+(Math.Abs(t.y-p.y)>8?2.4:1);}
            else{Key dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}next=now+.035;return;}
        if(now<settle){next=now+.05;return;}
        Check(Mathf.Abs(p.x-t.x)<.8f&&Mathf.Abs(p.y-t.y)<.85f&&hero.isGrounded,"Actual route landed at "+p+" expected ("+t.x+","+t.y+")");
        idx++;segmentDeadline=0;arrived=false;if(idx>=route.Length){routing=false;next=now+.25;}else next=now+.08;
    }
    private static void StartBoard(double now){waitUntil=now+22;boarding=true;startedBoard=false;arrived=false;next=now+.05;}
    private static void BoardStep(double now){
        if(now>waitUntil)throw new InvalidOperationException("Timed hoist boarding failed: hero="+Player().transform.position+" hoist="+hoist.CurrentPosition);
        if(!startedBoard){if(Vector2.Distance(hoist.CurrentPosition,new Vector2(-2.5f,7.5f))>.5f){next=now+.05;return;}startedBoard=true;}
        if(!arrived){float dx=hoist.CurrentPosition.x-Player().transform.position.x;if(Mathf.Abs(dx)<.28f){Keys();arrived=true;settle=now+.8;}else Keys(dx>0?Key.D:Key.A,Key.Space);next=now+.035;return;}
        if(now<settle){next=now+.05;return;}
        var hero=Player();var p=hero.transform.position;
        Check(hero.isGrounded&&Mathf.Abs(p.y-hoist.CurrentPosition.y-2.24f)<.8f&&Mathf.Abs(p.x-hoist.CurrentPosition.x)<1,"Real jump boards cargo hoist: player="+p+" hoist="+hoist.CurrentPosition);
        boardX=p.x;boardY=p.y;boarding=false;phase++;next=now+.05;
    }
    private static void IsolateEnemies(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Advance(double seconds){phase++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Depot sorting test: "+message);}
    private static void OnPlay(PlayModeStateChange z){if(z==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;routing=false;boarding=false;running=false;}
}
#endif
