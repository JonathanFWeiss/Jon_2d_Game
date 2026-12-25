#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class SortingBellClimbSmokeTest
{
    private const string Works="HarvestSortingGallery";
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static Segment S(float x,float y,bool jump=false)=>new Segment(x,y,jump);
    private static Segment[] route;private static Keyboard kb;private static Gamepad pad;private static EnemyBase guard;private static MovingPlatform2D mover;
    private static int phase,idx;private static double next,deadline,segmentDeadline,settle,waitDeadline;private static bool running,routing,arrived,boarding,boarded,edgeMoving,horizontal;private static float endpoint,edgeOffset,boardX,boardY;
    [MenuItem("Tools/Archive/Smoke Test Bell Climb")]
    private static void Begin(){if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Works||running){Debug.LogWarning("Start HarvestSortingGallery directly without a save slot.");return;}running=true;phase=0;next=EditorApplication.timeSinceStartup+1.3;deadline=next+125;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    private static void Tick(){double now=EditorApplication.timeSinceStartup;if(now<next)return;try{
        if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Lost isolated fixture or timed out");if(routing){RouteStep(now);return;}if(boarding){BoardStep(now);return;}if(edgeMoving){EdgeStep(now);return;}
        switch(phase){
            case 0:
                kb=InputSystem.AddDevice<Keyboard>("BellClimbKeyboard");IsolateEnemies();foreach(var p in All<TimedStampPress>())p.enabled=false;
                PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName);PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);Player().CanDash=true;
                Place(-38.1f,10.74f);Advance(.6);break;
            case 1:mover=Find("Bell service lift").GetComponent<MovingPlatform2D>();StartBoard(now,false,8.5f);break;
            case 2:StartEdge(1.55f);break;
            case 3:
                if(mover.CurrentPosition.y<21f){if(now>waitDeadline)throw new InvalidOperationException("Bell lift did not rise");next=now+.05;break;}
                Check(Player().isGrounded&&Player().transform.position.y>boardY+8,"Actual passenger service lift carries Robin upward");
                StartRoute(S(-34.2f,23.74f,true),S(-28.8f,23.74f),S(-23.8f,25.74f,true),S(-19.7f,25.74f),S(-14.5f,27.74f,true),S(-10.5f,27.74f));break;
            case 4:
                Check(PlayerData.HasCollectedCoinPickup("harvest-sorting-upper-cache")&&Player().SecondWindAvailable,"High shelf treasure and charged burst");Keys(Key.D,Key.Space);Advance(.18);break;
            case 5:Keys(Key.D,Key.LeftShift);Advance(.08);break;
            case 6:Check(Player().IsDashing&&!Player().IsSecondWindBurst,"First ordinary air Dash");Keys(Key.D);Advance(.19);break;
            case 7:Keys(Key.D,Key.LeftShift);Advance(.09);break;
            case 8:Check(Player().IsSecondWindBurst,"Actual rising Second Wind across high gap");Keys(Key.D);waitDeadline=now+4;Advance(.02);break;
            case 9:
                if(Player().transform.position.x<1.2f){if(now>waitDeadline)throw new InvalidOperationException("Did not reach high bell shelf");next=now+.035;break;}
                Keys();Advance(1.3);break;
            case 10:Check(Player().isGrounded&&Mathf.Abs(Player().transform.position.y-30.74f)<.85f,"Actual high-gap landing on bell shelf");foreach(var p in All<TimedStampPress>())p.enabled=true;Advance(.3);break;
            case 11:Keys(Key.E);Advance(.3);break;
            case 12:Keys();Check(All<HarvestMachineControl>().Single().IsAuthorized&&All<TimedStampPress>().All(p=>p.IsParked)&&StoryJournal.IsRecorded("living-bell"),"Actual reachable high bell parks machinery and records rescue");Debug.Log("BELL CLIMB SMOKE TEST PASSED: real lift ride, six continuous ledges, high cache, actual Second Wind landing and actual bell rescue.");Stop();EditorApplication.ExitPlaymode();break;
        }
    }catch(Exception e){Debug.LogError("BELL CLIMB SMOKE TEST FAILED phase "+phase+" segment "+idx+": "+e+" at "+Player()?.transform.position);Stop();EditorApplication.ExitPlaymode();}}
    private static void StartRoute(params Segment[] segments){route=segments;idx=0;routing=true;arrived=false;segmentDeadline=0;next=EditorApplication.timeSinceStartup+.05;phase++;}
    private static void RouteStep(double now){var t=route[idx];var h=Player();var p=h.transform.position;if(segmentDeadline==0){segmentDeadline=now+(t.jump?5:Math.Max(6,Math.Abs(t.x-p.x)/4+4));arrived=false;}if(now>segmentDeadline)throw new InvalidOperationException($"Route failed toward ({t.x},{t.y}) actual {p}");if(!arrived){float dx=t.x-p.x;if(Mathf.Abs(dx)<.26f){Keys();arrived=true;settle=now+(Math.Abs(t.y-p.y)>10?2.5:1);}else{Key dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}next=now+.035;return;}if(now<settle){next=now+.05;return;}Check(Mathf.Abs(p.x-t.x)<.85f&&Mathf.Abs(p.y-t.y)<.85f&&h.isGrounded,$"Actual segment landed {p} expected ({t.x},{t.y})");idx++;segmentDeadline=0;arrived=false;if(idx>=route.Length){routing=false;next=now+.25;}else next=now+.08;}
    private static void StartBoard(double now,bool isHorizontal,float end){horizontal=isHorizontal;endpoint=end;boarding=true;boarded=false;arrived=false;waitDeadline=now+24;next=now+.04;}
    private static void BoardStep(double now){if(now>waitDeadline)throw new InvalidOperationException("Timed boarding failed: player="+Player().transform.position+" platform="+mover.CurrentPosition);var pos=mover.CurrentPosition;if(!boarded){float value=horizontal?pos.x:pos.y;if(Mathf.Abs(value-endpoint)>.4f){next=now+.045;return;}boarded=true;arrived=false;}if(!arrived){float dx=pos.x-Player().transform.position.x;if(Mathf.Abs(dx)<.28f){Keys();arrived=true;settle=now+.85;}else Keys(dx>0?Key.D:Key.A,Key.Space);next=now+.035;return;}if(now<settle){next=now+.05;return;}var h=Player();var p=h.transform.position;Check(h.isGrounded&&Mathf.Abs(p.y-mover.CurrentPosition.y-2.24f)<.9f&&Mathf.Abs(p.x-mover.CurrentPosition.x)<2,$"Real jump boards {mover.name} at {p}, mover {mover.CurrentPosition}");boardX=p.x;boardY=p.y;boarding=false;phase++;next=now+.05;}
    private static void StartEdge(float offset){edgeOffset=offset;edgeMoving=true;arrived=false;waitDeadline=EditorApplication.timeSinceStartup+4;next=EditorApplication.timeSinceStartup+.04;}
    private static void EdgeStep(double now){float dx=mover.CurrentPosition.x+edgeOffset-Player().transform.position.x;if(now>waitDeadline)throw new InvalidOperationException("Could not reach platform edge");if(!arrived){if(Mathf.Abs(dx)<.27f){Keys();arrived=true;settle=now+.12;}else Keys(dx>0?Key.D:Key.A);next=now+.035;return;}if(now<settle){next=now+.045;return;}Check(Player().isGrounded,"Player moves toward boarding deck edge safely");edgeMoving=false;phase++;waitDeadline=now+24;next=now+.04;}
    private static void IsolateEnemies(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();private static GameObject Find(string name)=>All<Transform>().FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();private static void Place(float x,float y){var h=Player();h.transform.position=new Vector3(x,y,0);var rb=h.GetComponent<Rigidbody2D>();rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));private static void Advance(double sec){phase++;next=EditorApplication.timeSinceStartup+sec;}private static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);Debug.Log("Bell climb test: "+msg);}
    private static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;routing=false;boarding=false;edgeMoving=false;}
}
#endif


