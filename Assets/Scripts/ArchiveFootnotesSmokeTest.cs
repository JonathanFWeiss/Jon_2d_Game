#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class ArchiveFootnotesSmokeTest
{
    private const string Works="ArchiveFootnotes",Post="Castle12",Landing="ArchiveQuillCourt";
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static Segment S(float x,float y,bool jump=false)=>new Segment(x,y,jump);
    private static Segment[] route;private static Keyboard kb;private static Gamepad pad;private static EnemyBase guard;private static MovingPlatform2D mover;
    private static int phase,idx;private static double next,deadline,segmentDeadline,settle,waitDeadline;private static bool running,routing,arrived,boarding,boarded,edgeMoving,horizontal;private static float endpoint,edgeOffset,boardX,boardY;
    [MenuItem("Tools/Archive/Smoke Test Footnotes Traversal")]
    private static void Begin(){if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Post||running){Debug.LogWarning("Start Castle12 directly without a save slot.");return;}running=true;phase=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+230;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    private static void Tick(){double now=EditorApplication.timeSinceStartup;if(now<next)return;try{
        if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Lost isolation or timed out");if(routing){RouteStep(now);return;}if(boarding){BoardStep(now);return;}if(edgeMoving){EdgeStep(now);return;}
        switch(phase){
            case 0:kb=InputSystem.AddDevice<Keyboard>("FootnotesTraversal");pad=InputSystem.AddDevice<Gamepad>("FootnotesCombat");Place(-69.2f,2.74f);Advance(.45);break;
            case 1:Keys(Key.E);Advance(.3);break;
            case 2:Keys();Advance(2.4);break;
            case 3:Check(SceneManager.GetActiveScene().name==Works&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Neutral station enters Footnotes safely");Check(All<MovingPlatform2D>().Count(x=>x.gameObject.activeInHierarchy)==2,"Two working transports");Check(All<EncounterActivationZone>().Length==10,"Ten local encounters");Place(-73,4.74f);Advance(.45);break;
            case 4:guard=Find("Archive entrance guard").GetComponent<EnemyBase>();Check(guard.gameObject.activeInHierarchy&&!Find("Reading court sentry").activeInHierarchy,"Only nearby guard wakes");Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);Advance(.08);break;
            case 5:Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.3);break;
            case 6:InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.55);break;
            case 7:Check(guard==null||guard.hp<=0,"Actual controller sword defeats entrance guard");IsolateEnemies();PlayerData.RestoreFullHP();Place(-79.2f,2.74f);Advance(.5);break;
            case 8:Debug.Log("Archive Footnotes geometry QA: enemies isolated after real combat; no ability fixture granted.");StartRoute(S(-78,2.74f),S(-74.4f,4.74f,true),S(-72.2f,4.74f),S(-67.5f,6.74f,true),S(-64.2f,6.74f),S(-59.5f,8.74f,true),S(-56.8f,8.74f));break;
            case 9:mover=Find("Suspended folio ferry").GetComponent<MovingPlatform2D>();StartBoard(now,true,-52.5f);break;
            case 10:StartEdge(1.65f);break;
            case 11:if(mover.CurrentPosition.x<-36.6f){if(now>waitDeadline)throw new InvalidOperationException("Ferry did not arrive");next=now+.05;break;}Check(Player().isGrounded&&Player().transform.position.x>boardX+9,"Player rides folio ferry across moat");StartRoute(S(-31.5f,8.74f,true),S(-27,8.74f),S(-20.5f,10.74f,true),S(-17.8f,10.74f));break;
            case 12:mover=Find("Map roller lift").GetComponent<MovingPlatform2D>();StartBoard(now,false,9.5f);break;
            case 13:StartEdge(1.65f);break;
            case 14:if(mover.CurrentPosition.y<21.0f){if(now>waitDeadline)throw new InvalidOperationException("Map roller did not rise");next=now+.05;break;}Check(Player().isGrounded&&Player().transform.position.y>boardY+8,"Player rides map roller upward");StartRoute(S(-7.5f,23.74f,true),S(-3,23.74f),S(2.7f,25.74f,true),S(5.8f,25.74f),S(11.5f,27.74f,true),S(13,27.74f),S(15.5f,27.74f),S(20.5f,25.74f,true),S(24.8f,25.74f),S(28.5f,27.74f,true),S(29,27.74f));break;
            case 15:Check(PlayerData.HasCollectedCoinPickup("archive-high-shelf-cache")&&!PlayerData.HasInventoryItem(MarginLensPickup.ItemName),"High shelf reward earned without early lens");Keys(Key.E);Advance(.3);break;
            case 16:Keys();Advance(2.4);break;
            case 17:Check(SceneManager.GetActiveScene().name==Landing&&!All<EnemyBase>().Any(e=>e.gameObject.activeInHierarchy),"Real upper door enters safe reading court");StartRoute(S(-75,2.74f),S(-68,2.74f));break;
            case 18:Keys(Key.E);Advance(.25);break;
            case 19:Keys();Check(All<PersistentConversation>().Single(x=>x.name=="Professor Quill").ActiveBeatId=="quill-city-of-footnotes","Actual E opens original Quill conversation");Debug.Log("ARCHIVE FOOTNOTES SMOKE TEST PASSED: ten encounters, actual sword, continuous shelf jumps, horizontal folio ferry, vertical map roller, high cache, upper reading court door and Quill greeting.");Stop();EditorApplication.ExitPlaymode();break;
        }
    }catch(Exception e){Debug.LogError("ARCHIVE FOOTNOTES SMOKE TEST FAILED phase "+phase+" segment "+idx+": "+e);Stop();EditorApplication.ExitPlaymode();}}
    private static void StartRoute(params Segment[] segments){route=segments;idx=0;routing=true;arrived=false;segmentDeadline=0;next=EditorApplication.timeSinceStartup+.05;phase++;}
    private static void RouteStep(double now){var t=route[idx];var h=Player();var p=h.transform.position;if(segmentDeadline==0){segmentDeadline=now+(t.jump?5:Math.Max(6,Math.Abs(t.x-p.x)/4+4));arrived=false;}if(now>segmentDeadline)throw new InvalidOperationException($"Route failed toward ({t.x},{t.y}) actual {p}");if(!arrived){float dx=t.x-p.x;if(Mathf.Abs(dx)<.26f){Keys();arrived=true;settle=now+(Math.Abs(t.y-p.y)>10?2.5:1);}else{Key dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}next=now+.035;return;}if(now<settle){next=now+.05;return;}Check(Mathf.Abs(p.x-t.x)<.85f&&Mathf.Abs(p.y-t.y)<.85f&&h.isGrounded,$"Actual segment landed {p} expected ({t.x},{t.y})");idx++;segmentDeadline=0;arrived=false;if(idx>=route.Length){routing=false;next=now+.25;}else next=now+.08;}
    private static void StartBoard(double now,bool isHorizontal,float end){horizontal=isHorizontal;endpoint=end;boarding=true;boarded=false;arrived=false;waitDeadline=now+24;next=now+.04;}
    private static void BoardStep(double now){if(now>waitDeadline)throw new InvalidOperationException("Timed boarding failed: player="+Player().transform.position+" platform="+mover.CurrentPosition);var pos=mover.CurrentPosition;if(!boarded){float value=horizontal?pos.x:pos.y;if(Mathf.Abs(value-endpoint)>.4f){next=now+.045;return;}boarded=true;arrived=false;}if(!arrived){float dx=pos.x-Player().transform.position.x;if(Mathf.Abs(dx)<.28f){Keys();arrived=true;settle=now+.85;}else Keys(dx>0?Key.D:Key.A,Key.Space);next=now+.035;return;}if(now<settle){next=now+.05;return;}var h=Player();var p=h.transform.position;Check(h.isGrounded&&Mathf.Abs(p.y-mover.CurrentPosition.y-2.24f)<.9f&&Mathf.Abs(p.x-mover.CurrentPosition.x)<2,$"Real jump boards {mover.name} at {p}, mover {mover.CurrentPosition}");boardX=p.x;boardY=p.y;boarding=false;phase++;next=now+.05;}
    private static void StartEdge(float offset){edgeOffset=offset;edgeMoving=true;arrived=false;waitDeadline=EditorApplication.timeSinceStartup+4;next=EditorApplication.timeSinceStartup+.04;}
    private static void EdgeStep(double now){float dx=mover.CurrentPosition.x+edgeOffset-Player().transform.position.x;if(now>waitDeadline)throw new InvalidOperationException("Could not reach platform edge");if(!arrived){if(Mathf.Abs(dx)<.27f){Keys();arrived=true;settle=now+.12;}else Keys(dx>0?Key.D:Key.A);next=now+.035;return;}if(now<settle){next=now+.045;return;}Check(Player().isGrounded,"Player moves toward boarding deck edge safely");edgeMoving=false;phase++;waitDeadline=now+24;next=now+.04;}
    private static void IsolateEnemies(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();private static GameObject Find(string name)=>All<Transform>().FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();private static void Place(float x,float y){var h=Player();h.transform.position=new Vector3(x,y,0);var rb=h.GetComponent<Rigidbody2D>();rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));private static void Advance(double sec){phase++;next=EditorApplication.timeSinceStartup+sec;}private static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);Debug.Log("Archive Footnotes test: "+msg);}
    private static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;routing=false;boarding=false;edgeMoving=false;}
}
#endif

