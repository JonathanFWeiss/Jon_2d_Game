#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class WindspanSmokeTest
{
    private const string Royal="DropfieldRoyalDispatch",Wind="DropfieldWindspan",Castle="Castle2";
    private struct Segment{public float x,y;public bool jump;public Segment(float x,float y,bool jump=false){this.x=x;this.y=y;this.jump=jump;}}
    private static Segment S(float x,float y,bool jump=false)=>new Segment(x,y,jump);
    private static Segment[] route;private static Keyboard kb;private static Gamepad pad;private static EnemyBase guard;
    private static bool running,routing,arrived,receiverOnly,lowerOnly;
    private static double next,deadline,segmentDeadline,settle;private static int phase,index;
    private static PlayerSaveData permitFixture;
    [MenuItem("Tools/Room Design/Smoke Test Windspan")]
    private static void Begin(){Start(Royal,0,false,false);}
    [MenuItem("Tools/Room Design/Smoke Test Windspan Receiver")]
    private static void BeginReceiver(){Start(Wind,40,true,false);}
    [MenuItem("Tools/Room Design/Smoke Test Windspan Lower Return")]
    private static void BeginLower(){Start(Wind,50,false,true);}
    private static void Start(string scene,int start,bool receiver,bool lower){
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=scene||running){Debug.LogWarning("Open "+scene+" directly in Play Mode without a save slot.");return;}
        receiverOnly=receiver;lowerOnly=lower;running=true;phase=start;next=EditorApplication.timeSinceStartup+1.3;deadline=next+330;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick(){
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Lost isolation or timed out");
            if(routing){RouteStep(now);return;}
            switch(phase){
                case 0:
                    Init();Place(-20.3f,2.74f);Advance(.45);break;
                case 1:
                    Check(!Hero().HasSecondWind&&Door(Wind).RequiredInventoryItem==PlayerData.SecondWindItemName&&Door(Wind).GetComponent<RoomDoorVisual>().RenderedLocked,"Royal Dispatch exit locked until harness");
                    Door(Wind).ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Royal,"Direct load also refuses early access");
                    PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName);PlayerData.MarkGauntletCompleted(new[]{PancakeKingFlight.CompletionKey});
                    Keys(Key.E);Advance(.3);break;
                case 2:Keys();Advance(2.4);break;
                case 3:
                    Check(SceneManager.GetActiveScene().name==Wind&&Mathf.Abs(Hero().transform.position.x+79.2f)<2,"Actual gated entry from Royal Dispatch");
                    Check(All<EncounterActivationZone>().Length==9&&!All<EnemyBase>().Any(e=>e.gameObject.activeInHierarchy),"Nine localized encounters dormant on safe arrival");
                    Check(!Receiver().IsLatched&&Shutter().activeInHierarchy&&Door(Castle).GetComponent<RoomDoorVisual>().RenderedLocked,"Physical shutter and shortcut initially locked");
                    Door(Castle).ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Wind,"Shortcut cannot be used before permit");
                    // Remove only Second Wind from this disposable fixture to exercise the no-ability failure.
                    var noBurst=PlayerData.CreateSaveData();noBurst.inventoryItems.RemoveAll(x=>x.itemName==PlayerData.SecondWindItemName);PlayerData.ApplySaveData(noBurst);Hero().CanDash=true;
                    Place(-73,4.74f);Advance(.45);break;
                case 4:
                    guard=Find("Windspan approach guard").GetComponent<EnemyBase>();
                    Check(guard.gameObject.activeInHierarchy&&!Find("Highway flight scout").activeInHierarchy,"Only local approach guard activates");
                    Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);Advance(.09);break;
                case 5:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();Advance(.24);break;
                case 6:
                    InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Advance(.45);break;
                case 7:
                    Check(guard==null||guard.hp<=0,"Actual sword defeats Windspan approach guard");
                    IsolateEnemies();PlayerData.RestoreFullHP();Place(-79.2f,2.74f);Advance(.5);break;
                case 40:
                    Init();PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);Hero().CanDash=true;IsolateEnemies();Place(-79.2f,2.74f);phase=8;next=now+.55;break;
                case 8:
                    Debug.Log("Windspan continuous geometry QA; enemies isolated after actual sword (or focused receiver fixture).");
                    StartRoute(S(-76.4f,2.74f),S(-73.4f,4.74f,true),S(-69.65f,4.74f),S(-65.8f,6.74f,true),S(-61.65f,6.74f),S(-57.8f,8.74f,true),S(-52.15f,8.74f));break;
                case 9:
                    Check(!Hero().HasSecondWind&&Hero().isGrounded&&Shutter().activeInHierarchy,"No unearned Second Wind at launch ledge");
                    Keys(Key.D,Key.Space);Advance(.18);break;
                case 10:Keys(Key.D,Key.LeftShift);Advance(.08);break;
                case 11:
                    Check(Hero().IsDashing&&!Hero().IsSecondWindBurst,"Actual ordinary air Dash works without upgrade");Keys(Key.D);Advance(.19);break;
                case 12:Keys(Key.D,Key.LeftShift);Advance(.09);break;
                case 13:
                    Check(!Hero().IsSecondWindBurst&&!Receiver().IsLatched&&Shutter().activeInHierarchy,"Second press without upgrade cannot activate the receiver");
                    Keys();Advance(1.8);break;
                case 14:
                    Check(Hero().transform.position.x>-51.4f&&Hero().transform.position.x<-40&&PlayerData.HP==PlayerData.MaxHP&&Hero().isGrounded,"Failed attempt lands safely in the catch trench");
                    StartRoute(S(-45,-.26f));break;
                case 15:
                    Check(PlayerData.HasCollectedCoinPickup("windspan-catch-cache"),"Catch trench treasure earned without injury");
                    PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName);
                    StartRoute(S(-49.2f,1.74f,true),S(-53.2f,2.74f,true),S(-68.2f,2.74f),S(-71.1f,4.74f,true),S(-69.65f,4.74f),S(-65.8f,6.74f,true),S(-61.65f,6.74f),S(-57.8f,8.74f,true),S(-52.15f,8.74f));break;
                case 16:
                    Check(Hero().HasSecondWind&&Hero().SecondWindAvailable&&Hero().isGrounded,"Continuous recovery and return to launch recharges Second Wind");Keys(Key.D,Key.Space);Advance(.18);break;
                case 17:Keys(Key.D,Key.LeftShift);Advance(.08);break;
                case 18:
                    Check(Hero().IsDashing&&!Hero().IsSecondWindBurst,"First ordinary Dash preserved after unlock");Keys(Key.D);Advance(.19);break;
                case 19:Keys(Key.D,Key.LeftShift);Advance(.10);break;
                case 20:
                    Check(Hero().IsSecondWindBurst,"Actual second Dash becomes rising Second Wind");
                    Keys(Key.D);Advance(.14);break;
                case 21:
                    Check(Receiver().IsLatched&&!Shutter().activeInHierarchy&&PlayerData.GetInventoryItemCount(WindspanBurstReceiver.LatchItemName)==1,"Real airborne burst passes receiver and releases persistent shutter");
                    StartRoute(S(-41.3f,8.74f));break;
                case 22:
                    if(receiverOnly){Debug.Log("WINDSPAN RECEIVER SMOKE TEST PASSED: ordinary Dash denied, safe catch, continuous recovery, actual rising burst and far landing.");Stop();EditorApplication.ExitPlaymode();break;}
                    StartRoute(S(-36.8f,8.74f),S(-33.4f,10.74f,true),S(-27.75f,10.74f),S(-24.2f,12.74f,true),S(-19.7f,12.74f),S(-16.4f,14.74f,true),S(-11.7f,14.74f),S(-8.5f,16.74f,true),S(-7.0f,16.74f),S(-4.8f,16.74f),S(-1.5f,14.74f,true),S(4.2f,14.74f),S(7.5f,12.74f,true),S(12.2f,12.74f),S(15.7f,14.74f,true),S(21.2f,14.74f),S(24.5f,16.74f,true),S(24.8f,16.74f));break;
                case 23:
                    Check(PlayerData.HasCollectedCoinPickup("windspan-high-cache"),"Upper freight ridge cache earned");
                    Check(!PlayerData.HasInventoryItem(WindspanReturnControl.PermitItemName),"Shortcut still locked until far control");
                    Keys(Key.E);Advance(.3);break;
                case 24:Keys();Advance(.5);break;
                case 25:
                    Check(Find("Windspan return lift control").GetComponent<WindspanReturnControl>().IsAuthorized&&!Door(Castle).GetComponent<RoomDoorVisual>().RenderedLocked,"Actual return-lift interaction opens Castle Crossroads route");
                    StartRoute(S(29,16.74f));break;
                case 26:Keys(Key.E);Advance(.3);break;
                case 27:Keys();Advance(2.4);break;
                case 28:
                    Check(SceneManager.GetActiveScene().name==Castle&&Mathf.Abs(Hero().transform.position.x+73.7f)<2&&Hero().isGrounded,"Shortcut lands on safe original western Crossroads shelf");
                    Check(PlayerData.HasInventoryItem(WindspanReturnControl.PermitItemName),"Permit persists into earlier world");
                    permitFixture=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));
                    var locked=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(permitFixture));locked.inventoryItems.RemoveAll(x=>x.itemName==WindspanReturnControl.PermitItemName);PlayerData.ApplySaveData(locked);
                    Door(Wind).ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Castle,"Original-world shortcut refuses access without permit");
                    PlayerData.ApplySaveData(permitFixture);StartRoute(S(-70.8f,2.74f));break;
                case 29:Keys(Key.E);Advance(.3);break;
                case 30:Keys();Advance(2.4);break;
                case 31:
                    Check(SceneManager.GetActiveScene().name==Wind&&Hero().transform.position.y>16&&Receiver().IsLatched&&!Shutter().activeInHierarchy,"Reciprocal shortcut returns to safe upper Windspan landing; latch remains open");
                    Check(Find("Windspan high cache")==null&&Find("Windspan catch cut cache")==null,"Earned optional rewards stay collected");
                    IsolateEnemies();StartRoute(S(24.4f,16.74f),S(22.8f,4.74f));break;
                case 50:
                    Init();PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName);PlayerData.TryGrantUniqueInventoryItem(WindspanBurstReceiver.LatchItemName);
                    Shutter().SetActive(false);IsolateEnemies();Place(22.8f,4.74f);phase=32;next=now+.65;break;
                case 32:
                    StartRoute(S(20.9f,4.74f),S(19.0f,2.74f),S(7.0f,2.74f),S(4.8f,4.74f,true),S(1.2f,4.74f),S(-3.8f,6.74f,true),S(-6.2f,6.74f));break;
                case 33:
                    Check(PlayerData.HasCollectedCoinPickup("windspan-maintenance-cache"),"Lower maintenance cache earned continuously");
                    StartRoute(S(-9.1f,6.74f),S(-11.6f,2.74f),S(-14.8f,4.74f,true),S(-18.7f,4.74f),S(-22.6f,6.74f,true),S(-26.6f,6.74f),S(-31.4f,4.74f,true),S(-35.1f,4.74f),S(-37.7f,2.74f),S(-42.4f,-.26f),S(-45,-.26f),S(-49.2f,1.74f,true),S(-53.2f,2.74f,true),S(-68.2f,2.74f),S(-71.1f,4.74f,true),S(-74.8f,4.74f),S(-77.3f,2.74f),S(-83.7f,2.74f));break;
                case 34:Keys(Key.E);Advance(.3);break;
                case 35:Keys();Advance(2.4);break;
                case 36:
                    Check(SceneManager.GetActiveScene().name==Royal&&Mathf.Abs(Hero().transform.position.x+23.4f)<2,"Actual lower return to safe Royal Dispatch east landing");
                    Debug.Log(lowerOnly?"WINDSPAN LOWER SMOKE TEST PASSED: continuous lower route and cache.":"WINDSPAN SMOKE TEST PASSED: actual sword, no-upgrade failure and safe recovery, true Second Wind receiver and continuous upper/lower routes, all three caches and two-way Crossroads shortcut.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception e){Debug.LogError("WINDSPAN SMOKE TEST FAILED phase "+phase+" segment "+index+": "+e+" hero="+(Hero()!=null?Hero().transform.position.ToString():"none"));Stop();EditorApplication.ExitPlaymode();}
    }
    private static void Init(){kb=InputSystem.AddDevice<Keyboard>("WindspanMovement");pad=InputSystem.AddDevice<Gamepad>("WindspanCombat");}
    private static void StartRoute(params Segment[] segments){route=segments;index=0;routing=true;arrived=false;segmentDeadline=0;next=EditorApplication.timeSinceStartup+.035;phase++;}
    private static void RouteStep(double now){var t=route[index];var h=Hero();var p=h.transform.position;if(segmentDeadline==0){segmentDeadline=now+(t.jump?5:Math.Max(6,Math.Abs(t.x-p.x)/4+4));arrived=false;}
        if(now>segmentDeadline)throw new InvalidOperationException($"Route failed toward ({t.x},{t.y}) actual {p}");
        if(!arrived){float dx=t.x-p.x;if(Mathf.Abs(dx)<.27f){Keys();arrived=true;settle=now+(Math.Abs(t.y-p.y)>8?2.5:1.2);}else{Key dir=dx>0?Key.D:Key.A;if(t.jump)Keys(dir,Key.Space);else Keys(dir);}next=now+.035;return;}
        if(now<settle){next=now+.05;return;}Check(Mathf.Abs(p.x-t.x)<.88f&&Mathf.Abs(p.y-t.y)<.85f&&h.isGrounded,$"Actual segment landed {p} expected ({t.x},{t.y})");index++;segmentDeadline=0;arrived=false;if(index>=route.Length){routing=false;next=now+.20;}else next=now+.08;}
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string name)=>All<Transform>().FirstOrDefault(x=>x.name==name)?.gameObject;
    private static RoomTransition Door(string target)=>All<RoomTransition>().Single(x=>x.sceneToLoad==target);
    private static WindspanBurstReceiver Receiver()=>UnityEngine.Object.FindAnyObjectByType<WindspanBurstReceiver>();
    private static GameObject Shutter()=>Find("Windspan physical shutter");
    private static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void IsolateEnemies(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    private static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Advance(double sec){phase++;next=EditorApplication.timeSinceStartup+sec;}
    private static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);Debug.Log("Windspan test: "+msg);}
    private static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;routing=false;}
}
#endif

