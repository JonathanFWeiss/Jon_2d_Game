#if UNITY_EDITOR
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
public static class ExpandedIntakeSmokeTest
{
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static Segment S(float x,float y,bool jump=false)=>new Segment(x,y,jump);
    private static Keyboard kb;private static Gamepad pad;private static EnemyBase guard;private static MovingPlatform2D ferry;
    private static int phase,idx;private static double next,deadline,segmentDeadline,settle,waitUntil;private static bool running,routing,arrived,swimming,boarding,startedBoard;
    private static Segment[] route;private static Vector2 swimTarget;private static float boardX;
    [MenuItem("Tools/Room Design/Smoke Test Expanded Intake")]
    private static void Begin(){
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="Castle7"||running){Debug.LogWarning("Start Castle7 directly with no active save.");return;}
        running=true;phase=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+180;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick(){
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Test lost isolation or timed out");
            if(routing){RouteStep(now);return;}if(swimming){SwimStep(now);return;}if(boarding){BoardStep(now);return;}
            switch(phase){
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("FilterAnnexTraversal");pad=InputSystem.AddDevice<Gamepad>("FilterAnnexCombat");
                    Check(All<SwimmableWater>().Count(w=>w.gameObject.activeInHierarchy)==2,"Original and second deep water volumes exist");
                    string[] names={"Filter platform guard","Ferry west gunner","Filter basin scout","East gantry thrower","Recovery lane raider","Gantry watch crow"};
                    Check(names.All(n=>Find(n)!=null&&!Find(n).activeInHierarchy),"Six local annex enemies dormant on original arrival");
                    Place(-12.5f,4.74f);Advance(.45);break;
                case 1:
                    guard=Find("Filter platform guard").GetComponent<EnemyBase>();Check(guard.gameObject.activeInHierarchy&&!Find("Gantry watch crow").activeInHierarchy,"Nearby filter guard activates independently");
                    Place(Mathf.Clamp(guard.transform.position.x+2.8f,-13.8f,-9.35f),4.74f);Keys(Key.A);Advance(.08);break;
                case 2:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                    InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.3);break;
                case 3:InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.55);break;
                case 4:
                    Check(guard==null||guard.hp<=0,"Actual sword defeats filter guard");
                    foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);
                    PlayerData.RestoreFullHP();Place(-25.9f,2.74f);Advance(.55);break;
                case 5:
                    Debug.Log("Annex geometry audit from original far bank; enemies isolated.");
                    StartRoute(S(-15.2f,2.74f),S(-12,4.74f,true),S(-9.4f,4.74f),S(-5.7f,6.74f,true),S(-2.6f,6.74f));break;
                case 6:
                    ferry=Find("Filter service ferry").GetComponent<MovingPlatform2D>();waitUntil=now+18;boarding=true;startedBoard=false;arrived=false;next=now+.05;break;
                case 7:
                    Keys(Key.D);Advance(.28);break;
                case 8:Keys();waitUntil=now+9;Advance(.15);break;
                case 9:
                    if(ferry.CurrentPosition.x<10.7f){if(now>waitUntil)throw new InvalidOperationException("Ferry never reached east berth");next=now+.05;break;}
                    Check(Player().isGrounded&&Player().transform.position.x>boardX+5,"Ferry carries grounded player across second pool");
                    StartRoute(S(15.3f,8.74f,true),S(19.1f,8.74f),S(22.8f,10.74f,true),S(25,10.74f));break;
                case 10:
                    Check(PlayerData.HasCollectedCoinPickup("castle7-filter-gantry-cache"),"Optional upper service cache collected");
                    Debug.Log("Filter gantry preview ready.");Advance(6);break;
                case 11:StartRoute(S(28.9f,2.74f),S(13.8f,2.74f));break;
                case 12:Keys(Key.A);Advance(.36);break;
                case 13:
                    Keys();Check(Player().isSwimming,"Walking off far bank enters the second swimming volume");
                    StartSwim(9.5f,-1.85f,now);break;
                case 14:
                    Check(PlayerData.HasCollectedCoinPickup("castle7-filter-sump-cache"),"Actual swimming collects submerged cache");
                    StartSwim(7.7f,1.5f,now);break;
                case 15:StartSwim(.3f,1.5f,now);break;
                case 16:StartSwim(.4f,2.25f,now);break;
                case 17:Keys(Key.A,Key.Space);Advance(.75);break;
                case 18:Keys();Advance(.9);break;
                case 19:
                    Check(!Player().isSwimming&&Player().isGrounded&&Player().transform.position.x<-2.0f,"Normal swim jump reaches west bank after crossing baffle: player="+Player().transform.position+", grounded="+Player().isGrounded+", swimming="+Player().isSwimming);
                                        // The swim jump can legitimately land on the upper boarding ledge: it is a useful alternate exit.
                    if(Player().transform.position.y>5.5f)StartRoute(S(-6.8f,6.74f),S(-10.4f,4.74f,true),S(-13.8f,4.74f),S(-17.6f,2.74f,true),S(-25.9f,2.74f));
                    else StartRoute(S(-8.55f,2.74f),S(-12,4.74f,true),S(-14.0f,4.74f),S(-17.6f,2.74f,true),S(-25.9f,2.74f));break;
                case 20:
                    Check(PlayerData.HP>0&&PlayerData.HasCollectedCoinPickup("castle7-filter-gantry-cache")&&PlayerData.HasCollectedCoinPickup("castle7-filter-sump-cache"),"Upper/lower routes finish with permanent cache flags");
                    SceneManager.LoadScene("Castle7");Advance(1.5);break;
                case 21:
                    Check(Find("Filter gantry cache")==null&&Find("Filter sump cache")==null,"Both earned caches disappear on reload");
                    Debug.Log("EXPANDED INTAKE SMOKE TEST PASSED: original basin retained, six encounters, real sword, actual horizontal ferry ride, upper gantry, submerged baffle and return.");
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception e){Debug.LogError("EXPANDED INTAKE SMOKE TEST FAILED phase "+phase+" segment "+idx+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    private static void StartRoute(params Segment[] segments){route=segments;idx=0;routing=true;arrived=false;segmentDeadline=0;phase++;next=EditorApplication.timeSinceStartup+.05;}
    private static void RouteStep(double now){
        var t=route[idx];var hero=Player();Vector3 p=hero.transform.position;if(segmentDeadline==0){segmentDeadline=now+(t.jump?4.5:Math.Max(5,Math.Abs(t.x-p.x)/4+4));arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException("Land route failed toward ("+t.x+","+t.y+"), actual "+p);
        if(!arrived){float dx=t.x-p.x;if(Mathf.Abs(dx)<.27f){Keys();arrived=true;settle=now+(Math.Abs(t.y-p.y)>6?2:1);}
            else{Key dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}next=now+.035;return;}
        if(now<settle){next=now+.05;return;}
        Check(Mathf.Abs(p.x-t.x)<.8f&&Mathf.Abs(p.y-t.y)<.85f&&hero.isGrounded,"Real movement landed at "+p+" expected ("+t.x+","+t.y+")");
        idx++;segmentDeadline=0;arrived=false;if(idx>=route.Length){routing=false;next=now+.25;}else next=now+.08;
    }
    private static void BoardStep(double now){
        if(now>waitUntil)throw new InvalidOperationException("Timed ferry boarding failed: hero="+Player().transform.position+" ferry="+ferry.CurrentPosition);
        if(!startedBoard){if(ferry.CurrentPosition.x>1.4f){next=now+.05;return;}startedBoard=true;}
        if(!arrived){
            float dx=ferry.CurrentPosition.x-.6f-Player().transform.position.x;
            if(Mathf.Abs(dx)<.3f){Keys();arrived=true;settle=now+.85;}else Keys(dx>0?Key.D:Key.A,Key.Space);
            next=now+.035;return;
        }
        if(now<settle){next=now+.05;return;}
        var hero=Player();var p=hero.transform.position;
        Check(hero.isGrounded&&Mathf.Abs(p.y-ferry.CurrentPosition.y-2.24f)<.8f&&Mathf.Abs(p.x-ferry.CurrentPosition.x)<2.4f,"Actual jump boards horizontal ferry: hero="+p+" ferry="+ferry.CurrentPosition);
        boardX=p.x;boarding=false;phase++;next=now+.05;
    }
    private static void StartSwim(float x,float y,double now){swimTarget=new Vector2(x,y);swimming=true;arrived=false;waitUntil=now+9;phase++;next=now+.05;}
    private static void SwimStep(double now){
        var hero=Player();Vector2 p=hero.transform.position;Vector2 delta=swimTarget-p;
        if(now>waitUntil||!hero.isSwimming)throw new InvalidOperationException("Swim route toward "+swimTarget+" failed at "+p+", in water="+hero.isSwimming);
        if(Mathf.Abs(delta.x)<.35f&&Mathf.Abs(delta.y)<.35f){
            if(!arrived){Keys();arrived=true;settle=now+.2;next=now+.05;return;}
            if(now<settle){next=now+.05;return;}
            Check(Vector2.Distance(p,swimTarget)<.85f,"Actual four-direction swimming reaches "+p+" near "+swimTarget);
            swimming=false;next=now+.1;return;
        }
        arrived=false;var keys=new List<Key>();if(Mathf.Abs(delta.x)>.25f)keys.Add(delta.x>0?Key.D:Key.A);
        if(Mathf.Abs(delta.y)>.25f)keys.Add(delta.y>0?Key.W:Key.S);Keys(keys.ToArray());next=now+.04;
    }
    private static T[] All<T>() where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Advance(double seconds){phase++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Filter annex test: "+message);}
    private static void OnPlay(PlayModeStateChange z){if(z==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;routing=false;swimming=false;boarding=false;running=false;}
}
#endif
