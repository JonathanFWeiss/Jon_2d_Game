#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class HarvestRouteSmokeTest
{
    const string Wind="DropfieldWindspan",Hall="HarvestReceivingHall",Office="HarvestInspectionOffice";
    struct Segment{public float x,y;public bool jump,belt;public Segment(float x,float y,bool jump=false,bool belt=false){this.x=x;this.y=y;this.jump=jump;this.belt=belt;}}
    static Segment S(float x,float y,bool jump=false,bool belt=false)=>new Segment(x,y,jump,belt);
    static Segment[] route;static Keyboard kb;static Gamepad pad;static EnemyBase guard;
    static int phase,index;static bool running,routing,arrived,focusedLower;static double next,deadline,segmentDeadline,settle;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static RoomTransition Door(string target)=>All<RoomTransition>().Single(d=>d.sceneToLoad==target);
    [MenuItem("Tools/Room Design/Smoke Test Harvestworks Routes")]
    static void Start()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Wind||running){Debug.LogWarning("Start Windspan directly in Play Mode with no save slot.");return;}
        phase=0;focusedLower=false;running=true;next=EditorApplication.timeSinceStartup+1.2;deadline=next+290;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    [MenuItem("Tools/Room Design/Smoke Test Harvestworks Lower Return")]
    static void StartLower()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Hall||running){Debug.LogWarning("Start Receiving Hall directly in Play Mode with no save slot.");return;}
        phase=40;focusedLower=true;running=true;next=EditorApplication.timeSinceStartup+1.1;deadline=next+170;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        var now=EditorApplication.timeSinceStartup;if(now<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Lost isolated fixture or timed out.");
            if(routing){RouteStep(now);return;}
            switch(phase)
            {
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("HarvestRouteKeyboard");pad=InputSystem.AddDevice<Gamepad>("HarvestRouteController");
                    Place(28.4f,2.74f);Advance(.45);break;
                case 1:
                    Check(Door(Hall).RequiredInventoryItem==WindspanReturnControl.PermitItemName&&Door(Hall).GetComponent<RoomDoorVisual>().RenderedLocked,"Windspan freight entrance requires earned permit");
                    Door(Hall).ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Wind,"Direct early transition refused");
                    PlayerData.TryGrantUniqueInventoryItem(WindspanReturnControl.PermitItemName);Keys(Key.E);Advance(.3);break;
                case 2:Keys();Advance(2.6);break;
                case 3:
                    Check(SceneManager.GetActiveScene().name==Hall&&Mathf.Abs(Hero().transform.position.x+79.2f)<2&&Hero().isGrounded,"Actual gated room entry and safe arrival");
                    Check(All<EncounterActivationZone>().Length==9&&!All<EnemyBase>().Any(e=>e.gameObject.activeInHierarchy),"Nine local placements dormant at arrival");
                    Place(-74,4.74f);Advance(.45);break;
                case 4:
                    guard=All<EnemyBase>().Single(e=>e.name=="Receiving gate patrol");Check(guard.gameObject.activeInHierarchy,"First guard activates locally");
                    Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);Advance(.09);break;
                case 5:Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();Pad(true);Advance(.24);break;
                case 6:Pad(false);Advance(.45);break;
                case 7:
                    Check(guard==null&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==1,"Real sword defeat of local receiving guard");
                    IsolateGeometry();PlayerData.RestoreFullHP();Place(-79.2f,2.74f);Advance(.5);break;
                case 8:
                    Debug.Log("Harvestworks continuous geometry test: enemies and press hazards isolated after real sword separately; both surface conveyors remain active.");
                    StartRoute(S(-78f,2.74f),S(-74.4f,4.74f,true),S(-72.2f,4.74f),S(-67.5f,6.74f,true),S(-63.15f,6.74f),S(-58.5f,8.74f,true,true),S(-43.2f,8.74f,false,true),S(-37.6f,10.74f,true),S(-34.4f,10.74f),S(-29.5f,12.74f,true),S(-24.3f,12.74f),S(-19.8f,14.74f,true,true),S(-8.4f,14.74f,false,true),S(-5.8f,14.74f,false,true),S(-.5f,16.74f,true),S(3.6f,16.74f),S(8.4f,18.74f,true),S(12.6f,18.74f),S(17.4f,20.74f,true),S(21.6f,20.74f),S(26.6f,22.74f,true),S(28.5f,22.74f));break;
                case 9:
                    Check(PlayerData.HasCollectedCoinPickup("harvestworks-sorter-cache"),"Actual upper belt traversal collects permanent sorter cache");
                    Keys(Key.E);Advance(.3);break;
                case 10:Keys();Advance(2.5);break;
                case 11:
                    Check(SceneManager.GetActiveScene().name==Office&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x+79.2f)<2&&!All<EnemyBase>().Any(e=>e.gameObject.activeInHierarchy),"Actual Inspection Office reciprocal refuge has no active combatants");
                    StartRoute(S(-72f,2.74f),S(-65f,2.74f),S(-83.3f,2.74f));break;
                case 12:
                    Check(PlayerData.HasCollectedCoinPickup("harvestworks-inspection-office-cache"),"Actual safe office cache collected");
                    Keys(Key.E);Advance(.3);break;
                case 13:Keys();Advance(2.5);break;
                case 14:
                    Check(SceneManager.GetActiveScene().name==Hall&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-30.5f)<2,"Safe reciprocal return to upper hall");
                    Check(PlayerData.HasCollectedCoinPickup("harvestworks-sorter-cache")&&!All<CoinPickup>().Any(c=>c.name=="Reverse sorter cache"&&c.gameObject.activeInHierarchy),"Upper cache not duplicated on revisit");
                    IsolateGeometry();Place(27.8f,2.74f);Advance(.5);break;
                case 40:
                    kb=InputSystem.AddDevice<Keyboard>("HarvestLowerKeyboard");pad=InputSystem.AddDevice<Gamepad>("HarvestLowerController");
                    PlayerData.TryGrantUniqueInventoryItem(WindspanReturnControl.PermitItemName);IsolateGeometry();Place(27.8f,2.74f);phase=15;next=now+.5;break;
                case 15:
                    StartRoute(S(24f,4.74f,true),S(19.2f,2.74f),S(15.5f,4.74f,true),S(9.5f,2.74f),S(4f,4.74f,true),S(-.9f,2.74f),S(-5.5f,4.74f,true),S(-11.3f,2.74f),S(-16.5f,4.74f,true),S(-20.9f,2.74f),S(-24.5f,4.74f,true),S(-28.3f,2.74f),S(-31.5f,1.74f),S(-35.5f,-.26f),S(-38.2f,1.74f,true),S(-42.5f,2.74f,true),S(-47.1f,4.74f,true),S(-51.6f,2.74f),S(-56.0f,4.74f,true),S(-61.3f,2.74f),S(-70.1f,2.74f),S(-74.4f,4.74f,true),S(-83.3f,2.74f));break;
                case 16:
                    Check(PlayerData.HasCollectedCoinPickup("harvestworks-inspection-shelf")&&PlayerData.HasCollectedCoinPickup("harvestworks-maintenance-cut"),"Actual lower alternate route and both optional caches");
                    var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
                    Check(PlayerData.HasCollectedCoinPickup("harvestworks-inspection-shelf")&&PlayerData.HasCollectedCoinPickup("harvestworks-maintenance-cut")&&PlayerData.HasInventoryItem(WindspanReturnControl.PermitItemName)&&(focusedLower||(PlayerData.HasCollectedCoinPickup("harvestworks-sorter-cache")&&PlayerData.HasCollectedCoinPickup("harvestworks-inspection-office-cache"))),"Tested cache flags and permit persist");
                    Keys(Key.E);Advance(.3);break;
                case 17:Keys();Advance(2.5);break;
                case 18:
                    Check(SceneManager.GetActiveScene().name==Wind&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-27.8f)<2,"Actual reciprocal Windspan return arrives safely below the return lift");
                    Debug.Log(focusedLower?"HARVESTWORKS LOWER SMOKE TEST PASSED: continuous lower route, two actual caches, JSON and Windspan return.":"HARVESTWORKS ROUTE SMOKE TEST PASSED: gate, actual sword, continuous upper and lower routes, real moving belts, four caches, inspection refuge round trip, Windspan reciprocal return and JSON.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("HARVESTWORKS ROUTE SMOKE TEST FAILED phase "+phase+" segment "+index+": "+e+" hero="+(Hero()!=null?Hero().transform.position.ToString():"none"));Stop();EditorApplication.ExitPlaymode();}
    }
    static void StartRoute(params Segment[] path){route=path;index=0;routing=true;arrived=false;segmentDeadline=0;next=EditorApplication.timeSinceStartup+.035;phase++;}
    static void RouteStep(double now)
    {
        var t=route[index];var h=Hero();var p=h.transform.position;
        if(segmentDeadline==0){segmentDeadline=now+Math.Max(7,Math.Abs(t.x-p.x)/3+5);arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException($"Route failed toward ({t.x},{t.y}) actual {p}");
        if(!arrived)
        {
            var dx=t.x-p.x;
            if(Mathf.Abs(dx)<(t.belt?.48f:.27f)){Keys();arrived=true;settle=now+(t.belt?.24:Math.Abs(t.y-p.y)>8?2.5:1.05);}
            else{var dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}
            next=now+.035;return;
        }
        if(now<settle){next=now+.035;return;}
        Check(Mathf.Abs(p.x-t.x)<(t.belt?1.8f:.95f)&&Mathf.Abs(p.y-t.y)<.9f&&h.isGrounded,$"Actual segment landed {p} expected ({t.x},{t.y})"+(t.belt?" on moving belt":""));
        index++;segmentDeadline=0;arrived=false;if(index>=route.Length){routing=false;next=now+.18;}else next=now+(t.belt?.02:.07);
    }
    static void IsolateGeometry(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);foreach(var p in All<TimedStampPress>())p.enabled=false;}
    static void Place(float x,float y){var h=Hero();var body=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);body.position=h.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Pad(bool p){InputSystem.QueueStateEvent(pad,p?new GamepadState().WithButton(GamepadButton.West):new GamepadState());InputSystem.Update();}
    static void Advance(double delay){phase++;next=EditorApplication.timeSinceStartup+delay;}
    static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);Debug.Log("Harvestworks route: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;routing=false;}
}
#endif
