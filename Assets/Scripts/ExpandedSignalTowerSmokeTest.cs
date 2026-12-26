#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static class ExpandedSignalTowerSmokeTest
{
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static readonly Segment[] Ascent={
        new Segment(-25.7f,2.74f),new Segment(-22.2f,4.74f,true),new Segment(-20.1f,4.74f),
        new Segment(-16.7f,6.74f,true),new Segment(-13.1f,6.74f),new Segment(-9.7f,8.74f,true),
        new Segment(-5.2f,8.74f),new Segment(-2.7f,10.74f,true),new Segment(-2.8f,10.74f),
        new Segment(-6.7f,12.74f,true),new Segment(-8.9f,12.74f),new Segment(-12.3f,14.74f,true),
        new Segment(-15.7f,14.74f),new Segment(-19.2f,16.74f,true),new Segment(-22.8f,16.74f),
        new Segment(-26.3f,18.74f,true),new Segment(-29.8f,18.74f),new Segment(-33.0f,20.74f,true),
        new Segment(-33.3f,20.74f),new Segment(-32.1f,20.74f),new Segment(-29.0f,18.74f,true),
        new Segment(-25.1f,18.74f),new Segment(-21.7f,20.74f,true),new Segment(-19.1f,20.74f),
        new Segment(-15.7f,22.74f,true),new Segment(-12.1f,22.74f),new Segment(-8.7f,24.74f,true),
        new Segment(-5.1f,24.74f),new Segment(-1.7f,26.74f,true),new Segment(2.4f,26.74f)
    };
    private static int step,idx;
    private static double next,deadline,segmentDeadline,settle;
    private static bool running,arrived,routing;
    private static Keyboard keyboard;private static Gamepad pad;private static EnemyBase guard;
    [MenuItem("Tools/Scene Map/Smoke Test Expanded Signal Tower")]
    private static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||SceneManager.GetActiveScene().name!="Castle4")
        {Debug.LogWarning("Open Castle4 directly in Play Mode with no active slot.");return;}
        running=true;step=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+165;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlayMode;
    }
    private static void Tick()
    {
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Test lost isolation or timed out.");
            if(routing){Route(now);return;}
            switch(step)
            {
                case 0:
                    keyboard=InputSystem.AddDevice<Keyboard>("SignalShaftTraversalTest");pad=InputSystem.AddDevice<Gamepad>("SignalShaftCombatTest");
                    Check(Find("Expanded Signal Tower Gameplay")!=null&&All<BeamHazard>().Count(x=>x.gameObject.activeInHierarchy)==2,"Expanded tower preserves original two dash hazards");
                    string[] foes={"Signal stair guard","Rampart thrower","Bell shaft scout","Counterweight sentry","Watchman crow","Bell deck thrower"};
                    Check(foes.All(n=>Find(n)!=null)&&!Find("Bell deck thrower").activeInHierarchy&&PlayerData.HP==PlayerData.MaxHP&&Player().isGrounded,"Six authored enemies present; distant summit dormant and fresh arrival unharmed");
                    Check(All<Tilemap>().Any(t=>t.cellBounds.size.y>=31),"Tall shaft actual terrain exists");
                    PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);
                    Place(-25.1f,2.75f);Advance(.45);break;
                case 1:
                    guard=Find("Signal stair guard").GetComponent<EnemyBase>();
                    Check(guard.gameObject.activeInHierarchy&&!Find("Bell deck thrower").activeInHierarchy,"Local approach activates stair guard but not distant summit enemy");
                    Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);Advance(.08);break;
                case 2:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                    var hero=Player();var binding=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                    var center=(Vector2)typeof(JonCharacterController).GetMethod("GetAttackCenter",binding).Invoke(hero,null);
                    var size=(Vector2)typeof(JonCharacterController).GetField("attackBoxSize",binding).GetValue(hero);
                    var mask=(LayerMask)typeof(JonCharacterController).GetField("attackLayerMask",binding).GetValue(hero);
                    Debug.Log("Signal sword diagnostic: hero="+hero.transform.position+" guard="+guard.transform.position+" overlaps="+string.Join(",",Physics2D.OverlapBoxAll(center,size,0,mask).Select(x=>x.name)));
                    InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.3);break;
                case 3:InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.55);break;
                case 4:
                    Check(guard==null||guard.hp<=0,"Real sword defeats stair guard");
                    foreach(var zone in All<EncounterActivationZone>())zone.gameObject.SetActive(false);
                    foreach(var enemy in All<EnemyBase>())enemy.gameObject.SetActive(false);
                    Place(-28f,2.75f);PlayerData.RestoreFullHP();Advance(.55);break;
                case 5:
                    Debug.Log("Signal shaft continuous normal-jump geometry audit, enemies isolated.");idx=0;routing=true;arrived=false;segmentDeadline=0;Advance(.05);break;
                case 6:
                    Check(Player().transform.position.y>26f&&Player().isGrounded,"Continuous climb reaches summit without unearned movement");
                    Check(PlayerData.HasCollectedCoinPickup("castle4-watchman-cache"),"Optional lookout branch collects unique cache");
                    Debug.Log("Signal Tower summit preview ready.");Advance(10);break;
                case 7:Keys(Key.E);Advance(.3);break;
                case 8:Keys();Advance(2.4);break;
                case 9:
                    Check(SceneManager.GetActiveScene().name=="Castle9"&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Existing summit door reaches Freight Depot safely");
                    Place(-83.84f,2.75f);Advance(.6);break;
                case 10:Keys(Key.E);Advance(.3);break;
                case 11:Keys();Advance(2.4);break;
                case 12:
                    Check(SceneManager.GetActiveScene().name=="Castle4"&&Mathf.Abs(Player().transform.position.x+.35f)<2&&Player().transform.position.y>26f,"Existing return entry arrives safely on summit");
                    Check(PlayerData.HasCollectedCoinPickup("castle4-watchman-cache"),"Optional reward remains collected");
                    Check(PlayerData.HP==PlayerData.MaxHP&&Player().isGrounded&&Find("Bell deck thrower")!=null,"Summit return remained unharmed through the 2.4-second live encounter settling period");
                    // The summit deck now reaches x20 to serve the Ashen Parapets
                    // door; the obsolete fixed-time right walk no longer leaves it.
                    // Use the open throat to its left and the known lower shelf,
                    // then walk off that shelf into the safe east base.
                    segmentDeadline=now+9;Keys(Key.A);Advance(.035);break;
                case 13:
                    var down=Player();var pos=down.transform.position;
                    if(now>segmentDeadline||down.isDead)throw new InvalidOperationException("Actual lower shelf descent timeout at "+pos+" HP="+PlayerData.HP);
                    if(pos.x> -2.72f&&pos.y>25.5f)Keys(Key.A);else if(pos.y>11.5f&&pos.x< -2.95f)Keys(Key.D);else Keys();
                    if(down.isGrounded&&pos.y<11.6f&&pos.y>10.1f&&pos.x> -3.2f&&pos.x<2.3f)
                    {Check(PlayerData.HP>0,"Actual movement reached lower east shelf "+pos);segmentDeadline=now+8;Keys(Key.D);Advance(.035);}
                    else next=now+.035;
                    break;
                case 14:
                    var atBase=Player();var basePos=atBase.transform.position;
                    if(now>segmentDeadline||atBase.isDead)throw new InvalidOperationException("Actual east base descent timeout at "+basePos+" HP="+PlayerData.HP);
                    if(basePos.x<6.25f)Keys(Key.D);else if(basePos.x>6.8f)Keys(Key.A);else Keys();
                    if(basePos.x>5.5f&&basePos.x<7.2f&&basePos.y<3.3f&&atBase.isGrounded&&PlayerData.HP>0)
                    {Keys();Debug.Log("Signal Shaft test: Actual movement descends via lower shelf to safe east base "+basePos);Advance(.35);}
                    else next=now+.035;
                    break;
                case 15:
                    Check(Player().transform.position.x>5.5f&&Player().transform.position.x<7.2f&&Player().transform.position.y<3.3f&&Player().isGrounded&&PlayerData.HP>0,"Actual live descent settles safely at the east base");
                    Debug.Log("EXPANDED SIGNAL TOWER SMOKE TEST PASSED: six encounters, real sword, continuous 24-tile ascent, lookout branch, summit return and descent.");
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception ex){Debug.LogError("EXPANDED SIGNAL TOWER SMOKE TEST FAILED at step "+step+", route index "+idx+": "+ex);Stop();EditorApplication.ExitPlaymode();}
    }
    private static void Route(double now)
    {
        Segment current=Ascent[idx];var hero=Player();Vector3 pos=hero.transform.position;
        if(segmentDeadline==0){segmentDeadline=now+(current.jump?3.8:Math.Max(4,Math.Abs(current.x-pos.x)/4+3));arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException("Route failed toward ("+current.x+","+current.y+"), actual "+pos);
        if(!arrived)
        {
            float dx=current.x-pos.x;
            if(Mathf.Abs(dx)<.28f){Keys();arrived=true;settle=now+.85;}
            else{Key direction=dx>0?Key.D:Key.A;if(current.jump)Keys(direction,Key.Space);else Keys(direction);}
            next=now+.035;return;
        }
        if(now<settle){next=now+.05;return;}
        Check(Mathf.Abs(pos.x-current.x)<.8f&&Mathf.Abs(pos.y-current.y)<.85f&&hero.isGrounded,"Real input landed at "+pos+" expected ("+current.x+","+current.y+")");
        idx++;segmentDeadline=0;arrived=false;
        if(idx>=Ascent.Length){routing=false;next=now+.3;return;}next=now+.08;
    }
    private static T[] All<T>() where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    private static void Advance(double seconds){step++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Signal Shaft test: "+message);}
    private static void OnPlayMode(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlayMode;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);keyboard=null;pad=null;routing=false;running=false;}
}
#endif
