#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

/// <summary>Separate continuous arena geometry test. A fixture completion key
/// suppresses combat; the independent live flight test verifies the entire boss.</summary>
public static class RoyalDispatchRouteSmokeTest
{
    private const string Royal="DropfieldRoyalDispatch", Landing="DropfieldDispatchLanding";
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static Segment S(float x,float y,bool jump=false)=>new Segment(x,y,jump);
    private static Keyboard kb;private static Segment[] route;private static MovingPlatform2D mover;
    private static bool running,routing,arrived,boarding,boarded,horizontal;
    private static double next,deadline,segmentDeadline,waitDeadline,settle;
    private static int phase,index;private static float endpoint,boardX,boardY;
    [MenuItem("Tools/Room Design/Smoke Test Royal Dispatch Route")]
    private static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Landing||running){Debug.LogWarning("Start Dispatch Landing directly without a live save slot.");return;}
        running=true;phase=0;next=EditorApplication.timeSinceStartup+1.3;deadline=next+190;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick()
    {
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Lost isolation or timed out");
            if(routing){RouteStep(now);return;}if(boarding){BoardStep(now);return;}
            switch(phase)
            {
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("RoyalDispatchRoute");PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);
                    PlayerData.MarkGauntletCompleted(new[]{PancakeKingFlight.CompletionKey});
                    Debug.Log("Royal Dispatch geometry QA: explicit completed-boss fixture; independent full flight fight regression retained.");
                    StartRoute(S(-57.1f,2.74f));break;
                case 1:Keys(Key.E);Advance(.3);break;
                case 2:Keys();Advance(2.4);break;
                case 3:
                    Check(SceneManager.GetActiveScene().name==Royal&&Mathf.Abs(Hero().transform.position.x+79.2f)<2,"Real entrance from Dispatch Landing");
                    StartRoute(S(-75.5f,2.74f),S(-68.5f,2.74f),S(-64.2f,4.74f,true),S(-63.4f,4.74f));break;
                case 4:mover=Find("Royal horizontal cargo deck").GetComponent<MovingPlatform2D>();StartBoard(now,true,-60);break;
                case 5:
                    if(mover.CurrentPosition.x<-50.5f){if(now>waitDeadline)throw new InvalidOperationException("Royal horizontal deck never reached terminal");next=now+.05;break;}
                    Check(Hero().isGrounded&&Hero().transform.position.x>boardX+4&&Mathf.Abs(Hero().transform.position.x-mover.CurrentPosition.x)<2.5f,"Actual passenger motion crosses arena on cargo deck: "+boardX+" -> "+Hero().transform.position.x);
                    StartRoute(S(-46.5f,2.74f),S(-40.5f,2.74f),S(-37.6f,4.74f,true));break;
                case 6:mover=Find("Royal counterweight deck").GetComponent<MovingPlatform2D>();StartBoard(now,false,4.5f);break;
                case 7:
                    if(mover.CurrentPosition.y<9f){if(now>waitDeadline)throw new InvalidOperationException("Royal counterweight deck did not rise");next=now+.05;break;}
                    Check(Hero().isGrounded&&Hero().transform.position.y>boardY+1.6f&&Mathf.Abs(Hero().transform.position.y-mover.CurrentPosition.y-2.24f)<.8f,"Actual passenger motion rises on royal counterweight: "+boardY+" -> "+Hero().transform.position.y);
                    StartRoute(S(-36f,4.74f,true),S(-34.8f,4.74f),S(-31.2f,2.74f),S(-24.5f,2.74f));break;
                case 8:
                    Check(Hero().HasSecondWind,"Complete-boss fixture allows actual route to harness pickup");
                    StartRoute(S(-31.2f,2.74f),S(-36.2f,4.74f,true),S(-37.7f,4.74f),S(-40.8f,2.74f),S(-58.8f,2.74f),S(-63.5f,4.74f,true),S(-65.1f,4.74f),S(-68.8f,2.74f),S(-83.7f,2.74f));break;
                case 9:Keys(Key.E);Advance(.3);break;
                case 10:Keys();Advance(2.4);break;
                case 11:
                    Check(SceneManager.GetActiveScene().name==Landing&&Mathf.Abs(Hero().transform.position.x+60.5f)<2,"Actual return across arena and reciprocal door");
                    Debug.Log("ROYAL DISPATCH ROUTE SMOKE TEST PASSED: continuous room crossing, both real platform rides, physical harness route and return door.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("ROYAL DISPATCH ROUTE SMOKE TEST FAILED phase "+phase+" segment "+index+": "+e+" hero="+(Hero()!=null?Hero().transform.position.ToString():"none"));Stop();EditorApplication.ExitPlaymode();}
    }
    private static void StartRoute(params Segment[] segments){route=segments;index=0;routing=true;arrived=false;segmentDeadline=0;next=EditorApplication.timeSinceStartup+.05;phase++;}
    private static void RouteStep(double now)
    {
        var t=route[index];var h=Hero();var p=h.transform.position;
        if(segmentDeadline==0){segmentDeadline=now+(t.jump?5:Math.Max(6,Math.Abs(t.x-p.x)/4+4));arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException("Could not reach ("+t.x+","+t.y+") from "+p);
        if(!arrived){float dx=t.x-p.x;if(Mathf.Abs(dx)<.26f){Keys();arrived=true;settle=now+(Mathf.Abs(t.y-p.y)>5f?2.0:1.25);}else{Key dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}next=now+.035;return;}
        if(now<settle){next=now+.045;return;}
        Check(Mathf.Abs(p.x-t.x)<.85f&&Mathf.Abs(p.y-t.y)<.85f&&h.isGrounded,"Actual segment landed "+p+" expected ("+t.x+","+t.y+")");
        index++;segmentDeadline=0;arrived=false;if(index>=route.Length){routing=false;next=now+.25;}else next=now+.08;
    }
    private static void StartBoard(double now,bool isHorizontal,float terminal){horizontal=isHorizontal;endpoint=terminal;boarding=true;boarded=false;arrived=false;waitDeadline=now+25;next=now+.04;}
    private static void BoardStep(double now)
    {
        if(now>waitDeadline)throw new InvalidOperationException("Timed boarding failed: player "+Hero().transform.position+" mover "+mover.CurrentPosition);
        var pos=mover.CurrentPosition;
        if(!boarded){float value=horizontal?pos.x:pos.y;if(Mathf.Abs(value-endpoint)>.4f){next=now+.035;return;}boarded=true;arrived=false;}
        if(!arrived){float dx=pos.x-Hero().transform.position.x;if(Mathf.Abs(dx)<.28f){Keys();arrived=true;settle=now+.85;}else Keys(dx>0?Key.D:Key.A,Key.Space);next=now+.035;return;}
        if(now<settle){next=now+.05;return;}
        var h=Hero();var p=h.transform.position;
        Check(h.isGrounded&&Mathf.Abs(p.y-mover.CurrentPosition.y-2.24f)<.9f&&Mathf.Abs(p.x-mover.CurrentPosition.x)<2,"Actual jump boards "+mover.name+" at "+p);
        boardX=p.x;boardY=p.y;boarding=false;phase++;waitDeadline=now+24;next=now+.045;
    }
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string name)=>All<Transform>().FirstOrDefault(t=>t.name==name)?.gameObject;
    private static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Advance(double secs){phase++;next=EditorApplication.timeSinceStartup+secs;}
    private static void Check(bool yes,string message){if(!yes)throw new InvalidOperationException(message);Debug.Log("Royal route test: "+message);}
    private static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;running=false;routing=false;boarding=false;}
}
#endif

