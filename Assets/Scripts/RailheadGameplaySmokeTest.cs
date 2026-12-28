#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Localized combat and isolated full-size terrain traversal with real virtual inputs.
/// Geometry audit explicitly disables enemy encounters after proving one live fight.</summary>
public static class RailheadGameplaySmokeTest
{
    private struct Segment
    {
        public float x,y;public bool jump;
        public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}
    }
    private static readonly Segment[] MainRoute={
        new Segment(-67.6f,2.74f),new Segment(-65f,4.74f,true),new Segment(-42.1f,-1.26f),
        new Segment(-39.1f,.74f,true),new Segment(-38.3f,.74f),new Segment(-34.5f,2.74f,true),
        new Segment(-32.3f,2.74f),new Segment(-28.5f,4.74f,true),new Segment(-23.6f,2.74f),
        new Segment(-20.4f,4.74f,true),new Segment(-19.0f,4.74f),new Segment(-16.0f,6.74f,true),
        new Segment(-14.9f,6.74f),new Segment(-11.4f,7.74f,true),new Segment(-7.5f,6.74f,true),
        new Segment(-5.4f,6.74f),new Segment(7.5f,2.74f)
    };
    private static readonly Segment[] HighRoute={
        new Segment(-64.1f,4.74f),new Segment(-60.4f,6.74f,true),new Segment(-55.1f,6.74f),
        new Segment(-51.7f,6.74f,true),new Segment(-49.1f,6.74f),new Segment(-45.7f,8.74f,true),
        new Segment(-43.1f,8.74f),new Segment(-39.7f,10.74f,true),new Segment(-37.1f,10.74f),
        new Segment(-33.7f,11.74f,true),new Segment(-31.1f,11.74f),new Segment(-27.7f,9.74f,true),
        new Segment(-25.1f,9.74f),new Segment(-21.7f,10.74f,true),new Segment(-19.1f,10.74f),
        new Segment(-15.7f,12.74f,true),new Segment(-13.1f,12.74f),new Segment(-9.7f,14.74f,true),
        new Segment(-7.1f,14.74f),new Segment(-3.7f,16.74f,true),new Segment(-2f,16.74f)
    };
    private static Keyboard keyboard;
    private static Gamepad pad;
    private static int step,idx,hpBeforeReturn;
    private static double next,deadline,segmentDeadline,settle;
    private static bool running,arrived,correcting;
    private static Segment[] route;
    private static EnemyBase watched;
    [MenuItem("Tools/Scene Map/Smoke Test Expanded Railhead")]
    private static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||SceneManager.GetActiveScene().name!="SyrupworksRailhead")
        {Debug.LogWarning("Open expanded SyrupworksRailhead directly in Play Mode with no active slot.");return;}
        running=true;step=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+185;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlayMode;
    }
    private static void Tick()
    {
        double now=EditorApplication.timeSinceStartup;
        if(now<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Test lost isolation or timed out.");
            if(route!=null){TickRoute(now);return;}
            switch(step)
            {
                case 0:
                    keyboard=InputSystem.AddDevice<Keyboard>("RailheadTraversalTest");
                    pad=InputSystem.AddDevice<Gamepad>("RailheadCombatTest");
                    Check(Find("Expanded Railhead Gameplay")!=null,"Expanded room authored");
                    var enemies=All<EnemyBase>();Debug.Log("Railhead enemy audit: "+string.Join(", ",enemies.Select(x=>x.name+"="+x.gameObject.activeInHierarchy)));
                    string[] expected={"Railhead ground patrol","Railhead overhead guard","Trench watch","Upper trench thrower","Gantry sentinel","Bulkhead aerial scout","Freight exit patrol"};
                    Check(expected.All(n=>Find(n)!=null&&!Find(n).activeInHierarchy),"Seven named encounters dormant before approach");
                    Check(All<Tilemap>().Any(t=>t.cellBounds.size.x>=104&&t.cellBounds.size.y>=23),"Full-size tilemap geometry");
                    Place(-46.8f,-1.25f);Advance(.45);break;
                case 1:
                    watched=Find("Trench watch").GetComponent<EnemyBase>();
                    Check(watched.gameObject.activeInHierarchy&&watched.hp==1,"Actual approach activates ground patrol in the maintenance trench");
                    Check(!Find("Gantry sentinel").activeInHierarchy&&!Find("Freight exit patrol").activeInHierarchy,"Distant enemies remain dormant");
                    // Set an isolated melee distance without changing enemy health or damage.
                    Place(watched.transform.position.x-3.65f,-1.26f);Keys(Key.D);Advance(.08);break;
                case 2:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                    var binding=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                    var hero=Player();var center=(Vector2)typeof(JonCharacterController).GetMethod("GetAttackCenter",binding).Invoke(hero,null);
                    var size=(Vector2)typeof(JonCharacterController).GetField("attackBoxSize",binding).GetValue(hero);
                    var mask=(LayerMask)typeof(JonCharacterController).GetField("attackLayerMask",binding).GetValue(hero);
                    Debug.Log("Railhead sword diagnostic: hero="+hero.transform.position+" enemy="+watched.transform.position+" center="+center+" overlaps="+string.Join(",",Physics2D.OverlapBoxAll(center,size,0f,mask).Select(x=>x.name)));
                    InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.3);break;
                case 3:InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.55);break;
                case 4:
                    Check(watched==null||watched.hp<=0,"Real controller sword defeats the trench patrol");
                    Debug.Log("Railhead combat preview ready.");Advance(5);break;
                case 5:
                    // Traverse collision and ability budgets without enemy damage masking geometry issues.
                    foreach(var zone in All<EncounterActivationZone>())zone.gameObject.SetActive(false);
                    foreach(var enemy in All<EnemyBase>())enemy.gameObject.SetActive(false);
                    Place(-79.2f,2.75f);Debug.Log("Starting continuous main route terrain audit with enemies isolated.");Advance(.6);break;
                case 6:StartRoute(MainRoute);Advance(.05);break;
                case 7:
                    Check(Player().transform.position.x>6f&&Player().isGrounded,"Continuous actual-input lower route and mandatory bulkhead reached far bank");
                    Check(All<Checkpoint>().Count(CampaignCheckpointAudit.Enabled)==1&&All<Checkpoint>().Single(CampaignCheckpointAudit.Enabled).name=="Railhead rest beacon"&&!All<Checkpoint>().Any(c=>c.name=="Railhead far rest beacon"&&CampaignCheckpointAudit.Enabled(c)),"Far bank traversed with only the retained entry checkpoint; retired far beacon cannot save or heal");
                    Place(-65f,4.8f);Advance(.6);break;
                case 8:StartRoute(HighRoute);Advance(.05);break;
                case 9:
                    Check(PlayerData.HasCollectedCoinPickup("syrupworks-railhead-high-cache"),"Actual multi-platform high route collects one-time reward");
                    Debug.Log("High gantry preview ready.");Advance(10);break;
                case 10:Place(12.5f,2.75f);Advance(.6);break;
                case 11:Keys(Key.E);Advance(.3);break;
                case 12:Keys();Advance(2.5);break;
                case 13:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksPressureLock","Existing east room link reaches Pressure Lock");
                    Place(-83.84f,2.75f);Advance(.6);break;
                case 14:hpBeforeReturn=PlayerData.HP;Keys(Key.E);Advance(.3);break;
                case 15:Keys();Advance(2.5);break;
                case 16:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksRailhead"&&Mathf.Abs(Player().transform.position.x-7.5f)<1.8f,"East return safely arrives on expanded railhead's far bank");
                    Check(PlayerData.HasCollectedCoinPickup("syrupworks-railhead-high-cache")&&(Find("High gantry cache")==null||!Find("High gantry cache").activeInHierarchy),"High cache stays collected on revisit");
                    var exitPatrol=Find("Freight exit patrol");var exitBody=exitPatrol.GetComponent<Collider2D>();var heroBody=Player().GetComponent<Collider2D>();
                    Check(exitPatrol.activeInHierarchy&&Player().isGrounded&&PlayerData.HP==hpBeforeReturn&&!exitBody.bounds.Intersects(heroBody.bounds),"Nearby prewarmed exit patrol is active but actual return remains grounded and unharmed.");
                    Check(!Find("Railhead ground patrol").activeInHierarchy&&!Find("Trench watch").activeInHierarchy,"Truly distant western encounters remain dormant on far arrival.");
                    Debug.Log("EXPANDED RAILHEAD SMOKE TEST PASSED: isolated real combat, continuous main and high platform routes, reward and return.");
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception ex){Debug.LogError("EXPANDED RAILHEAD SMOKE TEST FAILED at step "+step+", route index "+idx+": "+ex);Stop();EditorApplication.ExitPlaymode();}
    }
    private static void StartRoute(Segment[] segments)
    {
        route=segments;idx=0;arrived=false;correcting=false;segmentDeadline=0;settle=0;
    }
    private static void TickRoute(double now)
    {
        Segment current=route[idx];var hero=Player();Vector3 pos=hero.transform.position;
        if(segmentDeadline==0){segmentDeadline=now+(current.jump?3.5:Math.Max(4,Math.Abs(current.x-pos.x)/4+3));arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException("Route failed toward ("+current.x+","+current.y+"), actual "+pos);
        if(!arrived)
        {
            float dx=current.x-pos.x;
            if(Mathf.Abs(dx)<.28f){Keys();InputSystem.Update();arrived=true;settle=now+.85;}
            else
            {
                Key direction=dx>0?Key.D:Key.A;
                if(current.jump)Keys(direction,Key.Space);else Keys(direction);
            }
            next=now+.035;return;
        }
        if(now<settle){next=now+.025;return;}
        float correction=current.x-pos.x;
        if(correcting||hero.isGrounded&&Mathf.Abs(pos.y-current.y)<.85f&&Mathf.Abs(correction)>=.8f&&Mathf.Abs(correction)<2.5f)
        {
            Check(hero.isGrounded&&Mathf.Abs(pos.y-current.y)<.85f&&Mathf.Abs(correction)<2.5f,"Same actual shelf during directional correction");
            if(Mathf.Abs(correction)<.28f){Keys();InputSystem.Update();correcting=false;settle=now+.18;next=now+.012;return;}
            correcting=true;Keys(correction>0?Key.D:Key.A);InputSystem.Update();next=now+.008;return;
        }
        Check(Mathf.Abs(pos.x-current.x)<.8f&&Mathf.Abs(pos.y-current.y)<.85f&&hero.isGrounded,"Real input landed at "+pos+" expected ("+current.x+","+current.y+")");
        idx++;segmentDeadline=0;arrived=false;correcting=false;
        if(idx>=route.Length){route=null;next=now+.3;return;}
        next=now+.08;
    }
    private static T[] All<T>() where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string name)=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).FirstOrDefault(x=>x.name==name)?.gameObject;
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var body=hero.GetComponent<Rigidbody2D>();body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    private static void Advance(double seconds){step++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Railhead test: "+message);}
    private static void OnPlayMode(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlayMode;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);keyboard=null;pad=null;route=null;running=false;}
}
#endif
