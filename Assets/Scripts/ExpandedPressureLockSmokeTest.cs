#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
public static class ExpandedPressureLockSmokeTest
{
    private const string Pressure="SyrupworksPressureLock", Pump="SyrupworksPumpHall";
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static Segment S(float x,float y,bool jump=false)=>new Segment(x,y,jump);
    private static Keyboard kb;private static Gamepad pad;private static EnemyBase guard;private static MovingPlatform2D lift;
    private static TimedSteamVent first,second;private static int phase,idx,originalHP;
    private static double next,deadline,segmentDeadline,settle,waitUntil;private static bool running,routing,arrived,boarding,startedBoard;
    private static float boardY;private static Segment[] route;
    [MenuItem("Tools/Room Design/Smoke Test Expanded Pressure Lock")]
    private static void Begin(){
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Pressure||running){Debug.LogWarning("Start Pressure Lock directly with no active save.");return;}
        running=true;phase=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+255;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick(){
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Test lost isolation or timed out");
            if(routing){RouteStep(now);return;}if(boarding){BoardStep(now);return;}
            switch(phase){
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("PressureGalleryTraversal");pad=InputSystem.AddDevice<Gamepad>("PressureGalleryCombat");
                    first=Find("Lower pressure vent").GetComponent<TimedSteamVent>();second=Find("Upper pressure vent").GetComponent<TimedSteamVent>();
                    Check(first!=null&&second!=null,"Two actual steam hazards exist");
                    Check(!Find("Sluice-powered pressure lift").activeInHierarchy&&!PlayerData.HasInventoryItem(SyrupworksSluiceControl.SluiceItemName),"New lift starts disabled with original valve closed");
                    string[] names={"Overflow ledge guard","West riser crow","Steam gallery skirmisher","Upper pressure guard","Far pressure scout"};
                    Check(names.All(n=>Find(n)!=null&&!Find(n).activeInHierarchy),"Five local gallery encounters dormant on arrival");
                    Door(Pump).ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Pressure&&Door(Pump).GetComponent<RoomDoorVisual>().RenderedLocked,"Existing pump gate still locked before sluice");
                    Place(-65.5f,16.74f);Advance(.4);break;
                case 1:
                    guard=Find("Overflow ledge guard").GetComponent<EnemyBase>();Check(guard.gameObject.activeInHierarchy&&!Find("Far pressure scout").activeInHierarchy,"Only nearby overflow guard activates");
                    Place(Mathf.Clamp(guard.transform.position.x+2.8f,-67.75f,-63.4f),16.74f);Keys(Key.A);Advance(.08);break;
                case 2:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                    InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.3);break;
                case 3:InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.55);break;
                case 4:
                    Check(guard==null||guard.hp<=0,"Actual sword defeats overflow guard");IsolateEnemies();Place(-33f,2.74f);Advance(.5);break;
                case 5:Keys(Key.E);Advance(.3);break;
                case 6:
                    Keys();Check(PlayerData.HasInventoryItem(SyrupworksSluiceControl.SluiceItemName)&&Find("Sluice-powered pressure lift").activeInHierarchy,"Actual valve powers the new physical lift");
                    Check(!Door(Pump).GetComponent<RoomDoorVisual>().RenderedLocked,"Original pump gate opens with sluice");lift=Find("Sluice-powered pressure lift").GetComponent<MovingPlatform2D>();
                    originalHP=PlayerData.HP;waitUntil=now+9;Advance(.05);break;
                case 7:
                    if(first.Stage!=TimedSteamVent.VentStage.Warning||first.StageRemaining<.55f){if(now>waitUntil)throw new InvalidOperationException("No readable pressure warning");next=now+.05;break;}
                    Place(-47.4f,14.74f);Advance(.18);break;
                case 8:Check(PlayerData.HP==originalHP,"Amber warning is harmless while player stands in lane");waitUntil=now+3;Advance(.05);break;
                case 9:
                    if(first.Stage!=TimedSteamVent.VentStage.Active){if(now>waitUntil)throw new InvalidOperationException("Vent never activated");next=now+.04;break;}
                    Advance(.19);break;
                case 10:
                    Check(PlayerData.HP==originalHP-1,"Active vent deals exactly one damage per burst");
                    Debug.Log("Isolated steam damage test complete; start continuous platform-route fixture.");
                    Place(-33f,2.74f);PlayerData.RestoreFullHP();Advance(.65);break;
                case 11:
                    StartRoute(S(-44.2f,2.74f),S(-48.4f,3.42f,true),S(-53.2f,3.42f));break;
                case 12:StartBoard(now);break;
                case 13:
                    if(lift.CurrentPosition.y<11.9f){if(now>waitUntil)throw new InvalidOperationException("Pressure lift never reached upper stop");next=now+.05;break;}
                    Check(Player().isGrounded&&Player().transform.position.y>boardY+6,"Valve-powered lift carries player vertically");
                    StartRoute(S(-59.4f,14.74f,true),S(-60.8f,14.74f),S(-64.6f,16.74f,true),S(-66,16.74f));break;
                case 14:
                    Check(PlayerData.HasCollectedCoinPickup("pressure-overflow-cache"),"Upper west overflow reward earned");
                    StartRoute(S(-69.5f,2.74f),S(-65.7f,2.74f),S(-61.8f,3.42f,true),S(-57.6f,3.42f));break;
                case 15:StartBoard(now);break;
                case 16:Keys(Key.D);Advance(.13);break;
                case 17:Keys();waitUntil=now+9;Advance(.15);break;
                case 18:
                    if(lift.CurrentPosition.y<11.9f){if(now>waitUntil)throw new InvalidOperationException("Second lift ride never reached upper stop");next=now+.05;break;}
                    Check(Player().isGrounded&&Player().transform.position.y>boardY+6,"Second real lift ride reaches eastern gallery");
                    StartRoute(S(-50.8f,14.74f,true));break;
                case 19:waitUntil=now+8;Advance(.05);break;
                case 20:
                    if(first.Stage!=TimedSteamVent.VentStage.Quiet||first.StageRemaining<1.1f){if(now>waitUntil)throw new InvalidOperationException("No safe crossing interval in first vent");next=now+.05;break;}
                    StartRoute(S(-44.6f,14.74f),S(-41.2f,16.74f,true),S(-37.2f,16.74f),S(-33.3f,18.74f,true));break;
                case 21:
                    Check(PlayerData.HP==PlayerData.MaxHP,"Actual movement crosses first vent during safe interval without damage");
                    waitUntil=now+8;Advance(.05);break;
                case 22:
                    if(second.Stage!=TimedSteamVent.VentStage.Quiet||second.StageRemaining<1.1f){if(now>waitUntil)throw new InvalidOperationException("No safe crossing interval in second vent");next=now+.05;break;}
                    StartRoute(S(-28.5f,18.74f),S(-25.3f,20.74f,true),S(-23.2f,20.74f));break;
                case 23:
                    Check(PlayerData.HP==PlayerData.MaxHP,"Actual movement crosses second vent during safe interval without damage");
                    Debug.Log("Pressure gallery summit preview ready.");Advance(7);break;
                case 24:Keys(Key.E);Advance(.3);break;
                case 25:Keys();Advance(2.4);break;
                case 26:
                    Check(SceneManager.GetActiveScene().name==Pump&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Existing pump gate now enters safely from gallery summit");
                    Place(-83.84f,2.74f);Advance(.45);break;
                case 27:Keys(Key.E);Advance(.3);break;
                case 28:Keys();Advance(2.4);break;
                case 29:
                    Check(SceneManager.GetActiveScene().name==Pressure&&Mathf.Abs(Player().transform.position.x+25.7f)<2&&Player().transform.position.y>20,"Actual reciprocal door lands on upper sorting deck");
                    Check(!Find("Far pressure scout").activeInHierarchy,"Summit return stays safe from adjacent enemy");
                    Check(Find("Sluice-powered pressure lift").activeInHierarchy&&PlayerData.HasCollectedCoinPickup("pressure-overflow-cache")&&Find("Overflow ledger cache")==null,"Valve-powered lift and reward persist across reload");
                    IsolateEnemies();StartRoute(S(-27.5f,2.74f),S(-33f,2.74f));break;
                case 30:
                    Check(PlayerData.HP>0&&PlayerData.HasInventoryItem(SyrupworksSluiceControl.SluiceItemName),"Safe drop returns to valve while shortcut stays unlocked");
                    Debug.Log("EXPANDED PRESSURE LOCK SMOKE TEST PASSED: five enemies, real sword, persistent valve-powered lift, harmless steam warnings and single hit burst, actual timed crossings, overflow cache, summit Pump Hall and return.");
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception e){Debug.LogError("EXPANDED PRESSURE LOCK SMOKE TEST FAILED phase "+phase+" segment "+idx+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    private static void StartRoute(params Segment[] segments){route=segments;idx=0;routing=true;arrived=false;segmentDeadline=0;phase++;next=EditorApplication.timeSinceStartup+.05;}
    private static void RouteStep(double now){
        var t=route[idx];var hero=Player();Vector3 p=hero.transform.position;if(segmentDeadline==0){segmentDeadline=now+(t.jump?4.5:Math.Max(5,Math.Abs(t.x-p.x)/4+4));arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException("Route failed toward ("+t.x+","+t.y+"), actual "+p);
        if(!arrived){float dx=t.x-p.x;if(Mathf.Abs(dx)<.27f){Keys();arrived=true;settle=now+(Math.Abs(t.y-p.y)>8?2.4:1);}
            else{Key dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}next=now+.035;return;}
        if(now<settle){next=now+.05;return;}
        Check(Mathf.Abs(p.x-t.x)<.8f&&Mathf.Abs(p.y-t.y)<.85f&&hero.isGrounded,"Actual route landed at "+p+" expected ("+t.x+","+t.y+")");
        idx++;segmentDeadline=0;arrived=false;if(idx>=route.Length){routing=false;next=now+.25;}else next=now+.08;
    }
    private static void StartBoard(double now){waitUntil=now+18;boarding=true;startedBoard=false;arrived=false;next=now+.05;}
    private static void BoardStep(double now){
        if(now>waitUntil)throw new InvalidOperationException("Timed pressure lift boarding failed: hero="+Player().transform.position+" lift="+lift.CurrentPosition);
        if(!startedBoard){if(lift.CurrentPosition.y>2.4f){next=now+.05;return;}startedBoard=true;}
        if(!arrived){float dx=lift.CurrentPosition.x-Player().transform.position.x;if(Mathf.Abs(dx)<.23f){Keys();arrived=true;settle=now+.75;}else Keys(dx>0?Key.D:Key.A,Key.Space);next=now+.035;return;}
        if(now<settle){next=now+.05;return;}
        var hero=Player();var p=hero.transform.position;
        Check(hero.isGrounded&&Mathf.Abs(p.y-lift.CurrentPosition.y-2.11f)<.85f&&Mathf.Abs(p.x-lift.CurrentPosition.x)<.75f,"Actual jump boards powered lift: player="+p+" lift="+lift.CurrentPosition);
        boardY=p.y;boarding=false;phase++;waitUntil=now+9;next=now+.05;
    }
    private static RoomTransition Door(string destination)=>All<RoomTransition>().Single(x=>x.sceneToLoad==destination);
    private static void IsolateEnemies(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Advance(double seconds){phase++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Pressure gallery test: "+message);}
    private static void OnPlay(PlayModeStateChange z){if(z==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;routing=false;boarding=false;running=false;}
}
#endif
