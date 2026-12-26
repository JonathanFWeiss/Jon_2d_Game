#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
public static class YeastProofingSmokeTest
{
    private const string Gallery="YeastProofingGalleries",Oven="YeastRestOven";
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static Segment S(float x,float y,bool jump=false)=>new Segment(x,y,jump);
    private static Segment[] route;private static int phase,idx;private static double next,deadline,segmentDeadline,settle,waitDeadline;
    private static bool running,routing,arrived,boarding,boarded,edgeMoving;private static Keyboard kb;private static Gamepad pad;
    private static MovingPlatform2D platform;private static EnemyBase guard;private static float boardY,edgeX;
    [MenuItem("Tools/Scene Map/Smoke Test Yeast Proofing")]
    private static void Begin(){
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="SyrupworksServiceTunnel"||running)
        {Debug.LogWarning("Open SyrupworksServiceTunnel directly in Play Mode without a save slot.");return;}
        running=true;phase=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+280;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick(){
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Test lost isolation or timed out");
            if(routing){RouteStep(now);return;}
            if(boarding){BoardStep(now);return;}
            if(edgeMoving){EdgeStep(now);return;}
            switch(phase){
                case 0:kb=InputSystem.AddDevice<Keyboard>("ProofingTraversal");pad=InputSystem.AddDevice<Gamepad>("ProofingCombat");Place(-56.6f,2.74f);Advance(.45);break;
                case 1:Keys(Key.E);Advance(.3);break;
                case 2:Keys();Advance(2.4);break;
                case 3:
                    Check(SceneManager.GetActiveScene().name==Gallery&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Service tunnel enters new region safely");
                    Check(WorldRegionCatalog.RegionFor(Gallery)=="Yeast Warrens","Region namespace resolves");
                    Check(All<MovingPlatform2D>().Count(p=>p.gameObject.activeInHierarchy)==2,"Two live moving floats");
                    string[] enemies={"Crumb burrower","Low spore drifter","Gallery patrol","Crust crawler","Shelf drifter","Upper gall scout","Lower vent skirmisher"};
                    var opponents=enemies.Select(Find).ToArray();
                    Check(opponents.All(e=>e!=null),"Seven localized enemies remain present");
                    Check(opponents.Where(e=>EncounterActivationZone.IsWithinCameraLead(Camera.main,e.transform.position)).All(e=>e.activeInHierarchy),"Every camera-lead opponent prewarmed before becoming visible");
                    Check(!Find("Upper gall scout").activeInHierarchy&&PlayerData.HP==3&&!Player().isDead,"Distant scout remains dormant and arrival is healthy despite early prewarm");
                    Place(-70f,4.74f);Advance(.45);break;
                case 4:
                    guard=Find("Crumb burrower").GetComponent<EnemyBase>();
                    Check(guard.gameObject.activeInHierarchy&&!Find("Upper gall scout").activeInHierarchy,"Nearby burrower wakes, distant scout stays dormant");
                    Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);Advance(.08);break;
                case 5:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                    InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.3);break;
                case 6:InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.55);break;
                case 7:
                    Check(guard==null||guard.hp<=0,"Actual controller sword defeats burrower");
                    IsolateEnemies();PlayerData.RestoreFullHP();Place(-79.2f,2.74f);Advance(.5);break;
                case 8:
                    Debug.Log("Proofing continuous movement, both timed lift rides and branches; enemy encounters isolated for geometry.");
                    StartRoute(S(-74.2f,2.74f),S(-70.6f,4.74f,true),S(-67.8f,4.74f),S(-64.1f,6.74f,true),S(-59.7f,6.74f));break;
                case 9:platform=Find("Lower fermentation float").GetComponent<MovingPlatform2D>();StartBoard(now);break;
                case 10:StartEdge(-53.8f);break;
                case 11:
                    if(platform.CurrentPosition.y<14.9f){if(now>waitDeadline)throw new InvalidOperationException("Lower float did not rise");next=now+.08;break;}
                    Check(Player().transform.position.y>boardY+6&&Player().isGrounded,"Player actually rides first float up the shaft");StartRoute(S(-50.2f,17.74f,true),S(-46.5f,17.74f),S(-43.2f,17.74f),S(-39.4f,19.74f,true),S(-34.2f,19.74f),S(-30.6f,21.74f,true),S(-31.0f,21.74f));break;
                case 12:
                    StartRoute(S(-34.7f,23.74f,true),S(-37.7f,23.74f),S(-41.4f,25.74f,true),S(-42.5f,25.74f),S(-41.4f,25.74f),S(-37.5f,23.74f,true),S(-34.7f,23.74f),S(-30.7f,21.74f,true),S(-24.5f,21.74f));break;
                case 13:
                    Check(PlayerData.HasCollectedCoinPickup("yeast-proofing-shelf"),"Optional upper shelf reward claimed");
                    platform=Find("Upper fermentation float").GetComponent<MovingPlatform2D>();StartBoard(now);break;
                case 14:StartEdge(-18.7f);break;
                case 15:
                    if(platform.CurrentPosition.y<28.9f){if(now>waitDeadline)throw new InvalidOperationException("Upper float did not rise");next=now+.08;break;}
                    Check(Player().transform.position.y>boardY+6&&Player().isGrounded,"Player actually rides upper float");StartRoute(S(-15.2f,31.74f,true),S(-12.8f,31.74f));break;
                case 16:Debug.Log("Proofing summit preview ready");Advance(8);break;
                case 17:Keys(Key.E);Advance(.3);break;
                case 18:Keys();Advance(2.4);break;
                case 19:
                    Check(SceneManager.GetActiveScene().name==Oven&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Summit door reaches safe Rest Oven");
                    Check(!All<EnemyBase>().Any(e=>e.gameObject.activeInHierarchy),"Rest Oven has no active enemy");
                    StartRoute(S(-61f,2.74f),S(-83.7f,2.74f));break;
                case 20:
                    Check(PlayerData.HasCollectedCoinPickup("yeast-rest-oven-cache"),"Rest Oven cache earned");Keys(Key.E);Advance(.3);break;
                case 21:Keys();Advance(2.4);break;
                case 22:
                    Check(SceneManager.GetActiveScene().name==Gallery&&Player().transform.position.y>30,"Return safely to summit");
                    Check(PlayerData.HasCollectedCoinPickup("yeast-proofing-shelf")&&Find("Old proofing shelf cache")==null,"Upper cache stays claimed on revisit");
                    IsolateEnemies();StartRoute(S(-17.15f,12.74f),S(-15.4f,12.74f),S(-17.8f,12.74f),S(-22.3f,10.74f,true),S(-26.8f,10.74f),S(-30.6f,8.74f,true),S(-34.8f,8.74f),S(-38.6f,6.74f,true),S(-42.8f,6.74f),S(-46.6f,4.74f,true),S(-50.8f,4.74f),S(-54.4f,2.74f,true),S(-66.6f,2.74f),S(-70.8f,4.74f,true),S(-72.8f,4.74f),S(-76.5f,2.74f,true),S(-83.7f,2.74f));break;
                case 23:
                    Check(PlayerData.HasCollectedCoinPickup("yeast-proofing-lower"),"Lower organic terrace reward earned on way back");
                    Keys(Key.E);Advance(.3);break;
                case 24:Keys();Advance(2.4);break;
                case 25:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksServiceTunnel"&&Mathf.Abs(Player().transform.position.x+59.8f)<2,"Actual return to Syrupworks");
                    Debug.Log("YEAST PROOFING SMOKE TEST PASSED: seven enemies, real sword, both live float rides, upper and lower paths, three caches, both region doors.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception ex){Debug.LogError("YEAST PROOFING SMOKE TEST FAILED phase "+phase+" segment "+idx+": "+ex);Stop();EditorApplication.ExitPlaymode();}
    }
    private static void StartRoute(params Segment[] segments){route=segments;idx=0;routing=true;arrived=false;segmentDeadline=0;next=EditorApplication.timeSinceStartup+.05;phase++;}
    private static void RouteStep(double now){
        Segment t=route[idx];var hero=Player();Vector3 p=hero.transform.position;
        if(segmentDeadline==0){segmentDeadline=now+(t.jump?4.5:Math.Max(6,Math.Abs(t.x-p.x)/4+4));arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException("Route failed toward ("+t.x+","+t.y+"), actual "+p);
        if(!arrived){float dx=t.x-p.x;if(Mathf.Abs(dx)<.26f){Keys();arrived=true;settle=now+(Math.Abs(t.y-p.y)>10?2.5:1);}
            else{Key dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}next=now+.035;return;}
        if(now<settle){next=now+.05;return;}
        Check(Mathf.Abs(p.x-t.x)<.8f&&Mathf.Abs(p.y-t.y)<.85f&&hero.isGrounded,"Real input landed at "+p+" expected ("+t.x+","+t.y+")");
        idx++;segmentDeadline=0;arrived=false;if(idx>=route.Length){routing=false;next=now+.3;}else next=now+.08;
    }
    private static void StartBoard(double now){waitDeadline=now+16;boarding=true;boarded=false;arrived=false;next=now+.05;}
    private static void BoardStep(double now){
        if(now>waitDeadline)throw new InvalidOperationException("Timed float boarding failed: hero="+Player().transform.position+" float="+platform.CurrentPosition);
        if(!boarded){float bottom=platform.waypoint1.position.y;if(platform.CurrentPosition.y>bottom+.4f){next=now+.05;return;}boarded=true;arrived=false;}
        if(!arrived){float dx=platform.CurrentPosition.x-Player().transform.position.x;
            if(Mathf.Abs(dx)<.28f){Keys();arrived=true;settle=now+.85;}else Keys(dx>0?Key.D:Key.A,Key.Space);next=now+.035;return;}
        if(now<settle){next=now+.05;return;}
        var hero=Player();Vector3 p=hero.transform.position;
        Check(hero.isGrounded&&Mathf.Abs(p.y-platform.CurrentPosition.y-2.24f)<.9f&&Mathf.Abs(p.x-platform.CurrentPosition.x)<1,"Actual jump boards "+platform.name+" (hero="+p+", float="+platform.CurrentPosition+")");
        boardY=p.y;boarding=false;phase++;next=now+.05;
    }
    private static void StartEdge(float x){edgeX=x;edgeMoving=true;arrived=false;waitDeadline=EditorApplication.timeSinceStartup+3;next=EditorApplication.timeSinceStartup+.05;}
    private static void EdgeStep(double now){float dx=edgeX-Player().transform.position.x;
        if(now>waitDeadline)throw new InvalidOperationException("Could not reach edge of rising float");
        if(!arrived){if(Mathf.Abs(dx)<.25f){Keys();arrived=true;settle=now+.15;}else Keys(dx>0?Key.D:Key.A);next=now+.035;return;}
        if(now<settle){next=now+.05;return;}Check(Player().isGrounded,"Passenger moves across float safely");edgeMoving=false;phase++;waitDeadline=now+8;next=now+.05;
    }
    private static void IsolateEnemies(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    private static T[] All<T>() where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Advance(double seconds){phase++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Proofing test: "+message);}
    private static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;routing=false;boarding=false;edgeMoving=false;running=false;}
}
#endif
