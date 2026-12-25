#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
public static class DropfieldsSmokeTest
{
    private const string Room="DropfieldCrosswind",Post="DropfieldWatchPost";
    private struct Segment{public float x,y;public bool jump,dash;public Segment(float x,float y,bool jump=false,bool dash=false){this.x=x;this.y=y;this.jump=jump;this.dash=dash;}}
    private static Segment S(float x,float y,bool jump=false,bool dash=false)=>new Segment(x,y,jump,dash);
    private static Keyboard kb;private static Gamepad pad;private static EnemyBase guard;private static TimedPortalDrop ridge,lower,west;
    private static int phase,idx,hp,dashCount;private static double next,deadline,segmentDeadline,settle,waitUntil,jumpAt;
    private static bool running,routing,arrived,sentDash,sawDash;private static Segment[] route;
    [MenuItem("Tools/Room Design/Smoke Test Pancake Dropfields")]
    private static void Begin(){
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="YeastRestOven"||running){Debug.LogWarning("Start YeastRestOven directly with no active slot.");return;}
        running=true;phase=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+300;dashCount=0;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick(){
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Test lost isolation or timed out");
            if(routing){RouteStep(now);return;}
            switch(phase){
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("CrosswindTraversal");pad=InputSystem.AddDevice<Gamepad>("CrosswindCombat");
                    PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);Player().CanDash=true;
                    Place(-58.1f,2.74f);Advance(.4);break;
                case 1:Keys(Key.E);Advance(.3);break;
                case 2:Keys();Advance(2.4);break;
                case 3:
                    Check(SceneManager.GetActiveScene().name==Room&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Old Rest Oven reaches fourth world-map region");
                    Check(WorldRegionCatalog.RegionFor(Room)=="Pancake Dropfields","Dropfields region recognized");
                    string[] names={"Outpost raider","Mesa skirmisher","First gap air patrol","Trench raider","Ridge skirmisher","Crosswind air scout","Lower plateau guard","Watchline thrower","Far watch area scout"};
                    Check(names.All(n=>Find(n)!=null&&!Find(n).activeInHierarchy),"Nine local enemy placements dormant on arrival");
                    Check(All<TimedPortalDrop>().Length==3,"Three live telegraphed portal drops");
                    ridge=Find("Ridge portal drop").GetComponent<TimedPortalDrop>();
                    Place(-73f,4.74f);Advance(.4);break;
                case 4:
                    guard=Find("Outpost raider").GetComponent<EnemyBase>();Check(guard.gameObject.activeInHierarchy&&!Find("Far watch area scout").activeInHierarchy,"Nearby fighter wakes but far lookout stays dormant");
                    Place(Mathf.Clamp(guard.transform.position.x+2.8f,-74.8f,-69.45f),4.74f);Keys(Key.A);Advance(.08);break;
                case 5:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                    InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.3);break;
                case 6:InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.55);break;
                case 7:
                    Check(guard==null||guard.hp<=0,"Actual controller sword defeats outpost raider");IsolateEnemies();
                    PlayerData.RestoreFullHP();hp=PlayerData.HP;waitUntil=now+10;Advance(.05);break;
                case 8:
                    if(ridge.Stage!=TimedPortalDrop.DropStage.Warning||ridge.StageRemaining<.65f){if(now>waitUntil)throw new InvalidOperationException("No readable drop warning");next=now+.05;break;}
                    Place(-27,12.74f);Advance(.2);break;
                case 9:
                    Check(PlayerData.HP==hp,"Portal and amber floor mark warn without damage");waitUntil=now+3;Advance(.05);break;
                case 10:
                    if(ridge.Stage!=TimedPortalDrop.DropStage.Falling){if(now>waitUntil)throw new InvalidOperationException("Portal orb never began falling");next=now+.04;break;}
                    Advance(.75);break;
                case 11:
                    Check(PlayerData.HP==hp-1,"Visible falling orb damages standing target exactly once");
                    Place(-79.2f,2.74f);PlayerData.RestoreFullHP();Advance(.55);break;
                case 12:
                    Debug.Log("Crosswind continuous high route: enemy placements isolated, portal hazards live.");
                    StartRoute(S(-76.5f,2.74f),S(-73.1f,4.74f,true),S(-69.7f,4.74f),S(-65.6f,6.74f,true),S(-61.2f,6.74f),S(-57.3f,8.74f,true),S(-53.3f,8.74f),S(-46.4f,8.74f,true,true),S(-40.2f,8.74f),S(-36.5f,10.74f,true),S(-32.1f,10.74f),S(-28.7f,12.74f,true));break;
                case 13:
                    Check(dashCount==1,"First long gap crossed using actual air Dash");
                    waitUntil=now+10;Advance(.05);break;
                case 14:
                    if(ridge.Stage!=TimedPortalDrop.DropStage.Quiet||ridge.StageRemaining<1.1f){if(now>waitUntil)throw new InvalidOperationException("No safe ridge crossing");next=now+.05;break;}
                    StartRoute(S(-24.8f,12.74f),S(-23.5f,12.74f),S(-19.4f,10.74f,true),S(-15.3f,10.74f),S(-11.7f,8.74f,true),S(-7.2f,8.74f),S(-.5f,8.74f,true,true),S(5.4f,8.74f),S(9.1f,10.74f,true),S(13.4f,10.74f),S(16.9f,10.74f,true),S(20.6f,10.74f),S(24.7f,10.74f,true),S(29,10.74f));break;
                case 15:
                    Check(dashCount==2&&PlayerData.HP==PlayerData.MaxHP,"Both long crossings and timed ridge warning passed unharmed");
                    Check(PlayerData.HasCollectedCoinPickup("dropfield-ridge-cache"),"Exposed ridge cache earned");
                    Debug.Log("Crosswind summit preview ready.");Advance(7);break;
                case 16:Keys(Key.E);Advance(.3);break;
                case 17:Keys();Advance(2.4);break;
                case 18:
                    Check(SceneManager.GetActiveScene().name==Post&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Actual exit reaches safe Watch Post");
                    Check(!All<EnemyBase>().Any(x=>x.gameObject.activeInHierarchy),"Watch Post is a refuge");
                    StartRoute(S(-59f,2.74f),S(-83.7f,2.74f));break;
                case 19:Check(PlayerData.HasCollectedCoinPickup("dropfields-watch-post-cache"),"Watch Post reward earned");Keys(Key.E);Advance(.3);break;
                case 20:Keys();Advance(2.4);break;
                case 21:
                    Check(SceneManager.GetActiveScene().name==Room&&Mathf.Abs(Player().transform.position.x-30.5f)<2,"Safe summit return");
                    Check(!Find("Far watch area scout").activeInHierarchy,"Far entry outside local scout activation");
                    Check(PlayerData.HasCollectedCoinPickup("dropfield-ridge-cache")&&Find("Exposed ridge cache")==null,"Ridge reward stays collected");
                    IsolateEnemies();lower=Find("Crosswind low portal drop").GetComponent<TimedPortalDrop>();west=Find("Trench portal drop").GetComponent<TimedPortalDrop>();
                    StartRoute(S(23.3f,8.74f),S(22.4f,8.74f),S(19.0f,6.74f),S(15.1f,6.74f),S(11.5f,4.74f),S(8.1f,4.74f),S(6.9f,2.74f),S(4.3f,1.74f),S(2.1f,1.74f));break;
                case 22:waitUntil=now+12;Advance(.05);break;
                case 23:
                    if(lower.Stage!=TimedPortalDrop.DropStage.Quiet||lower.StageRemaining<3.2f){if(now>waitUntil)throw new InvalidOperationException("No safe lower portal window");next=now+.05;break;}
                    StartRoute(S(0,-.26f),S(-3f,1.74f,true),S(-6.7f,2.74f,true),S(-27.6f,2.74f),S(-31.3f,4.74f,true),S(-32.8f,4.74f),S(-36f,.74f,true),S(-39.7f,.74f),S(-43.5f,-1.26f));break;
                case 24:
                    Check(PlayerData.HasCollectedCoinPickup("dropfield-trench-cache"),"Abandoned lower trench cache earned");
                    waitUntil=now+10;Advance(.05);break;
                case 25:
                    if(west.Stage!=TimedPortalDrop.DropStage.Quiet||west.StageRemaining<2.7f){if(now>waitUntil)throw new InvalidOperationException("No safe trench portal window");next=now+.05;break;}
                    StartRoute(S(-47.8f,.74f,true),S(-49.7f,.74f),S(-53.7f,2.74f,true),S(-68.5f,2.74f),S(-72.1f,4.74f,true),S(-74.8f,4.74f),S(-78.2f,2.74f,true),S(-83.7f,2.74f));break;
                case 26:
                    Check(PlayerData.HP==PlayerData.MaxHP&&PlayerData.HasCollectedCoinPickup("dropfield-trench-cache"),"Lower return traverses both timed portal cuts safely");
                    Keys(Key.E);Advance(.3);break;
                case 27:Keys();Advance(2.4);break;
                case 28:
                    Check(SceneManager.GetActiveScene().name=="YeastRestOven"&&Mathf.Abs(Player().transform.position.x+62.1f)<2,"Actual two-way region link returns to Yeast Warrens");
                    Debug.Log("DROPFIELDS SMOKE TEST PASSED: nine encounters, actual sword, visible portal warning/single hit, two real air Dashes, upper and lower routes, safe post and both return links.");
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception e){Debug.LogError("DROPFIELDS SMOKE TEST FAILED phase "+phase+" segment "+idx+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    private static void StartRoute(params Segment[] segments){route=segments;idx=0;routing=true;arrived=false;segmentDeadline=0;phase++;next=EditorApplication.timeSinceStartup+.05;}
    private static void RouteStep(double now){
        var t=route[idx];var hero=Player();Vector3 p=hero.transform.position;
        if(segmentDeadline==0){segmentDeadline=now+(t.jump?5:Math.Max(5,Math.Abs(t.x-p.x)/4+4));arrived=false;sentDash=false;sawDash=false;jumpAt=now;}
        if(hero.IsDashing)sawDash=true;
        if(now>segmentDeadline)throw new InvalidOperationException("Route failed toward ("+t.x+","+t.y+"), actual "+p+" dash="+sawDash);
        if(!arrived){
            float dx=t.x-p.x;
            if(Mathf.Abs(dx)<(t.dash?.55f:.27f)||(t.dash&&sentDash&&dx<0)){
                Keys();arrived=true;settle=now+(Math.Abs(t.y-p.y)>8?2.4:1.1);
            }else{
                Key dir=dx>0?Key.D:Key.A;
                if(t.dash&&now-jumpAt>=.15){sentDash=true;Keys(dir,Key.Space,Key.LeftShift);}
                else if(t.jump)Keys(dir,Key.Space);else Keys(dir);
            }
            next=now+.035;return;
        }
        if(now<settle){next=now+.05;return;}
        Check(Mathf.Abs(p.x-t.x)<(t.dash?1.7f:.8f)&&Mathf.Abs(p.y-t.y)<.85f&&hero.isGrounded,"Actual route landed at "+p+" expected ("+t.x+","+t.y+")");
        if(t.dash){Check(sawDash,"Real air Dash fired during gap crossing");dashCount++;}
        idx++;segmentDeadline=0;arrived=false;if(idx>=route.Length){routing=false;next=now+.25;}else next=now+.08;
    }
    private static void IsolateEnemies(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Advance(double seconds){phase++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Dropfields test: "+message);}
    private static void OnPlay(PlayModeStateChange z){if(z==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;routing=false;running=false;}
}
#endif
