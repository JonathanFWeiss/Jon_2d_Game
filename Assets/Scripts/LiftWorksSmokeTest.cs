#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class LiftWorksSmokeTest
{
    private const string Works="DropfieldLiftWorks",Post="DropfieldWatchPost",Landing="DropfieldDispatchLanding";
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static Segment S(float x,float y,bool jump=false)=>new Segment(x,y,jump);
    private static Segment[] route;private static Keyboard kb;private static Gamepad pad;private static EnemyBase guard;private static MovingPlatform2D mover;
    private static bool lowerOnly;private static int phase,idx;private static double next,deadline,segmentDeadline,settle,waitDeadline;private static bool running,routing,arrived,boarding,boarded,edgeMoving,horizontal;private static float endpoint,edgeOffset,boardX,boardY;
    [MenuItem("Tools/Room Design/Smoke Test Lift Works")]
    private static void Begin(){if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Post||running){Debug.LogWarning("Start DropfieldWatchPost directly without a save slot.");return;}lowerOnly=false;running=true;phase=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+300;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    [MenuItem("Tools/Room Design/Smoke Test Lift Works Lower Return")]
    private static void BeginLower(){if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Works||running){Debug.LogWarning("Start DropfieldLiftWorks directly without a save slot.");return;}lowerOnly=true;running=true;phase=40;next=EditorApplication.timeSinceStartup+1.2;deadline=next+135;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    private static void Tick(){double now=EditorApplication.timeSinceStartup;if(now<next)return;try{
        if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Lost isolation or timed out");if(routing){RouteStep(now);return;}if(boarding){BoardStep(now);return;}if(edgeMoving){EdgeStep(now);return;}
        switch(phase){
            case 0:kb=InputSystem.AddDevice<Keyboard>("LiftWorksTraversal");pad=InputSystem.AddDevice<Gamepad>("LiftWorksCombat");Place(-57,2.74f);Advance(.45);break;
            case 1:Keys(Key.E);Advance(.3);break;
            case 2:Keys();Advance(2.4);break;
            case 3:Check(SceneManager.GetActiveScene().name==Works&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Watch Post enters Lift Works safely");Check(All<MovingPlatform2D>().Count(x=>x.gameObject.activeInHierarchy)==2,"Two working transports");Check(All<EncounterActivationZone>().Length==9,"Nine original local encounters remain");Check(All<EnemyBase>().Where(e=>BestiaryCatalog.Resolve(e)!=null&&EncounterActivationZone.IsWithinCameraLead(Camera.main,e.transform.position)).All(e=>e.gameObject.activeInHierarchy)&&!Find("High lift patrol").activeInHierarchy&&PlayerData.HP==3&&!Player().isDead,"All camera-lead opponents prewarmed, distant patrol dormant and arrival healthy");Place(-73,4.74f);Advance(.45);break;
            case 4:guard=Find("Loading gang guard").GetComponent<EnemyBase>();Check(guard.gameObject.activeInHierarchy&&!Find("High lift patrol").activeInHierarchy,"Only nearby loading guard wakes");Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);Advance(.08);break;
            case 5:Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.3);break;
            case 6:InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.55);break;
            case 7:Check(guard==null||guard.hp<=0,"Actual controller sword defeats loading gang guard");IsolateEnemies();PlayerData.RestoreFullHP();Place(-79.2f,2.74f);Advance(.5);break;
            case 8:Debug.Log("Lift Works continuous geometry QA; enemies explicitly isolated after real combat. No Second Wind or Dash fixture granted.");StartRoute(S(-76.4f,2.74f),S(-73.4f,4.74f,true),S(-69.7f,4.74f),S(-65.8f,6.74f,true),S(-61.7f,6.74f),S(-57.8f,8.74f,true),S(-53.7f,8.74f));break;
            case 9:mover=Find("Suspended loading trolley").GetComponent<MovingPlatform2D>();StartBoard(now,true,-51.5f);break;
            case 10:StartEdge(1.65f);break;
            case 11:if(mover.CurrentPosition.x<-36.1f){if(now>waitDeadline)throw new InvalidOperationException("Trolley did not reach east terminal");next=now+.05;break;}Check(Player().isGrounded&&Player().transform.position.x>boardX+9,"Player actually rides suspended trolley across cut");StartRoute(S(-30.7f,8.74f,true),S(-25.1f,8.74f),S(-21.6f,10.74f,true),S(-16.7f,10.74f));break;
            case 12:mover=Find("Dispatch counterweight lift").GetComponent<MovingPlatform2D>();StartBoard(now,false,9.5f);break;
            case 13:StartEdge(-1.65f);break;
            case 14:if(mover.CurrentPosition.y<18.9f){if(now>waitDeadline)throw new InvalidOperationException("Counterweight did not rise");next=now+.05;break;}Check(Player().isGrounded&&Player().transform.position.y>boardY+6,"Player actually rides counterweight lift upward");StartRoute(S(-17.7f,21.74f,true),S(-20f,21.74f),S(-17.7f,21.74f));break;
            case 15:Check(PlayerData.HasCollectedCoinPickup("dropfields-crane-shelf-cache"),"Optional crane shelf reward earned");StartBoard(now,false,19.5f);break;
            case 16:StartEdge(1.65f);break;
            case 17:if(mover.CurrentPosition.y<18.9f){if(now>waitDeadline)throw new InvalidOperationException("Upper lift did not return");next=now+.05;break;}StartRoute(S(-7.7f,21.74f,true),S(-.7f,21.74f),S(2.7f,23.74f,true),S(7.2f,23.74f),S(10.5f,21.74f,true),S(15.2f,21.74f),S(18.5f,19.74f,true),S(24.2f,19.74f),S(27.4f,21.74f,true),S(29,21.74f));break;
            case 18:Check(!PlayerData.HasInventoryItem(PlayerData.SecondWindItemName)&&!PlayerData.HasInventoryItem(PlayerData.DashPickupItemName),"Main route does not require any unearned movement upgrades");Keys(Key.E);Advance(.3);break;
            case 19:Keys();Advance(2.4);break;
            case 20:Check(SceneManager.GetActiveScene().name==Landing&&!All<EnemyBase>().Any(e=>e.gameObject.activeInHierarchy),"Dispatch Landing is a safe refuge");StartRoute(S(-59,2.74f),S(-83.7f,2.74f));break;
            case 21:Check(PlayerData.HasCollectedCoinPickup("dropfields-dispatch-landing-cache"),"Landing cache earned");Keys(Key.E);Advance(.3);break;
            case 22:Keys();Advance(2.4);break;
            case 23:Check(SceneManager.GetActiveScene().name==Works&&Player().transform.position.y>20,"Safe reciprocal upper return");Check(Find("Crane service cache")==null,"Crane cache stays earned");IsolateEnemies();StartRoute(S(26.4f,2.74f),S(19.3f,2.74f),S(13.4f,2.74f));break;
            case 24:Check(!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"No early Millhand fixture");Keys(Key.E);Advance(.3);break;
            case 25:Keys();Check(!Find("Lift works service chain").GetComponent<MillhandPullSwitch>().IsPulled,"Service chain stays locked without glove");PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);Advance(.3);break;
            case 26:Keys(Key.E);Advance(.3);break;
            case 27:Keys();Advance(2.0);break;
            case 28:Check(Find("Lift works service chain").GetComponent<MillhandPullSwitch>().MotionComplete&&Find("Winch cargo cache").activeInHierarchy,"Real Millhand interaction lowers cargo and reveals reward");StartRoute(S(12.2f,4.74f,true),S(16.2f,6.74f,true),S(18.3f,6.74f),S(21.3f,8.74f,true),S(22.5f,8.74f),S(20.3f,8.74f),S(17.6f,6.74f,true),S(14.7f,6.74f),S(12.4f,4.74f,true),S(8.5f,4.74f),S(7.2f,2.74f));break;
            case 40:kb=InputSystem.AddDevice<Keyboard>("LiftWorksLowerTraversal");IsolateEnemies();Place(7.2f,2.74f);phase=29;next=now+.6;break;
            case 29:if(!lowerOnly)Check(PlayerData.HasCollectedCoinPickup("dropfields-winch-cargo-cache"),"Optional Millhand cargo shelf collected continuously");StartRoute(S(3.6f,2.74f),S(1.9f,4.74f,true),S(-2.6f,4.74f),S(-4.2f,2.74f),S(-10.6f,2.74f),S(-13.5f,4.74f,true),S(-14.5f,4.74f),S(-18.4f,6.74f,true),S(-20.1f,6.74f),S(-21.7f,2.74f),S(-27.5f,2.74f),S(-30.7f,4.74f,true),S(-31.8f,4.74f),S(-35.0f,1.74f),S(-38.2f,1.74f),S(-43.9f,-.26f),S(-46.7f,-.26f),S(-49.6f,1.74f,true),S(-53.5f,2.74f,true),S(-68.6f,2.74f),S(-71.8f,4.74f,true),S(-74.8f,4.74f),S(-76.2f,2.74f),S(-83.7f,2.74f));break;
            case 30:Check(PlayerData.HasCollectedCoinPickup("dropfields-loading-cut-cache"),"Lower loading cut treasure collected");Keys(Key.E);Advance(.3);break;
            case 31:Keys();Advance(2.4);break;
            case 32:Check(SceneManager.GetActiveScene().name==Post&&Mathf.Abs(Player().transform.position.x+60.5f)<2,"Actual reciprocal Watch Post return");if(!lowerOnly)Check(PlayerData.HasTriggeredDiscoverableVisibility("millhand-chain:dropfield-service-load"),"Service chain state persists across scenes");Debug.Log(lowerOnly?"LIFT WORKS LOWER SMOKE TEST PASSED: continuous lower return and cache.":"LIFT WORKS SMOKE TEST PASSED: nine encounters, real sword, two continuous rides, upper and lower routes, Millhand cargo, four rewards and both return doors.");Stop();EditorApplication.ExitPlaymode();break;
        }
    }catch(Exception e){Debug.LogError("LIFT WORKS SMOKE TEST FAILED phase "+phase+" segment "+idx+": "+e);Stop();EditorApplication.ExitPlaymode();}}
    private static void StartRoute(params Segment[] segments){route=segments;idx=0;routing=true;arrived=false;segmentDeadline=0;next=EditorApplication.timeSinceStartup+.05;phase++;}
    private static void RouteStep(double now){var t=route[idx];var h=Player();var p=h.transform.position;if(segmentDeadline==0){segmentDeadline=now+(t.jump?5:Math.Max(6,Math.Abs(t.x-p.x)/4+4));arrived=false;}if(now>segmentDeadline)throw new InvalidOperationException($"Route failed toward ({t.x},{t.y}) actual {p}");if(!arrived){float dx=t.x-p.x;if(Mathf.Abs(dx)<.26f){Keys();arrived=true;settle=now+(Math.Abs(t.y-p.y)>10?2.5:1);}else{Key dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}next=now+.035;return;}if(now<settle){next=now+.05;return;}Check(Mathf.Abs(p.x-t.x)<.85f&&Mathf.Abs(p.y-t.y)<.85f&&h.isGrounded,$"Actual segment landed {p} expected ({t.x},{t.y})");idx++;segmentDeadline=0;arrived=false;if(idx>=route.Length){routing=false;next=now+.25;}else next=now+.08;}
    private static void StartBoard(double now,bool isHorizontal,float end){horizontal=isHorizontal;endpoint=end;boarding=true;boarded=false;arrived=false;waitDeadline=now+24;next=now+.04;}
    private static void BoardStep(double now){if(now>waitDeadline)throw new InvalidOperationException("Timed boarding failed: player="+Player().transform.position+" platform="+mover.CurrentPosition);var pos=mover.CurrentPosition;if(!boarded){float value=horizontal?pos.x:pos.y;if(Mathf.Abs(value-endpoint)>.4f){next=now+.045;return;}boarded=true;arrived=false;}if(!arrived){float dx=pos.x-Player().transform.position.x;if(Mathf.Abs(dx)<.28f){Keys();arrived=true;settle=now+.85;}else Keys(dx>0?Key.D:Key.A,Key.Space);next=now+.035;return;}if(now<settle){next=now+.05;return;}var h=Player();var p=h.transform.position;Check(h.isGrounded&&Mathf.Abs(p.y-mover.CurrentPosition.y-2.24f)<.9f&&Mathf.Abs(p.x-mover.CurrentPosition.x)<2,$"Real jump boards {mover.name} at {p}, mover {mover.CurrentPosition}");boardX=p.x;boardY=p.y;boarding=false;phase++;next=now+.05;}
    private static void StartEdge(float offset){edgeOffset=offset;edgeMoving=true;arrived=false;waitDeadline=EditorApplication.timeSinceStartup+4;next=EditorApplication.timeSinceStartup+.04;}
    private static void EdgeStep(double now){float dx=mover.CurrentPosition.x+edgeOffset-Player().transform.position.x;if(now>waitDeadline)throw new InvalidOperationException("Could not reach platform edge");if(!arrived){if(Mathf.Abs(dx)<.27f){Keys();arrived=true;settle=now+.12;}else Keys(dx>0?Key.D:Key.A);next=now+.035;return;}if(now<settle){next=now+.045;return;}Check(Player().isGrounded,"Player moves toward boarding deck edge safely");edgeMoving=false;phase++;waitDeadline=now+24;next=now+.04;}
    private static void IsolateEnemies(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();private static GameObject Find(string name)=>All<Transform>().FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();private static void Place(float x,float y){var h=Player();h.transform.position=new Vector3(x,y,0);var rb=h.GetComponent<Rigidbody2D>();rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));private static void Advance(double sec){phase++;next=EditorApplication.timeSinceStartup+sec;}private static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);Debug.Log("Lift Works test: "+msg);}
    private static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;routing=false;boarding=false;edgeMoving=false;}
}
#endif
