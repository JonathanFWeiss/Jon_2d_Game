#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class SortingGallerySmokeTest
{
    const string Office="HarvestFreightJunction",Gallery="HarvestSortingGallery",Outlet="HarvestKitchenVestibule",Tunnel="HarvestServiceOutlet";
    struct Segment{public float x,y;public bool jump,belt;public Segment(float x,float y,bool j=false,bool b=false){this.x=x;this.y=y;jump=j;belt=b;}}
    static Segment S(float x,float y,bool j=false,bool b=false)=>new Segment(x,y,j,b);
    static Segment[] route;static Keyboard kb;static Gamepad pad;static EnemyBase guard;
    static int phase,index;static bool running,routing,arrived,lowerOnly;static double next,deadline,segmentDeadline,settle;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static RoomTransition Door(string dest)=>All<RoomTransition>().Single(d=>d.sceneToLoad==dest);
    static HarvestMachineControl Control()=>All<HarvestMachineControl>().Single();
    [MenuItem("Tools/Archive/Smoke Test Sorting Gallery Main")]
    static void StartMain()=>Start(false);
    [MenuItem("Tools/Archive/Smoke Test Living Bell")]
    static void StartLower()=>Start(true);
    static void Start(bool lower)
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=(lower?Gallery:Tunnel)||running){Debug.LogWarning("Start "+(lower?Gallery:Tunnel)+" in direct isolated Play Mode.");return;}
        lowerOnly=lower;phase=lower?50:0;running=true;routing=false;next=EditorApplication.timeSinceStartup+1.3;deadline=next+240;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try{
            if(PlayerSaveSystem.HasActiveSlot||!EditorApplication.isPlaying||now>deadline)throw new InvalidOperationException("Lost isolated fixture or timeout");
            if(routing){RouteStep(now);return;}
            switch(phase)
            {
                case 0:Devices();StartRoute(S(-75,2.74f),S(-64,2.74f),S(-55,2.74f),S(-43.5f,2.74f));break;
                case 1:Keys(Key.E);Advance(.3);break;
                case 2:Keys();Advance(2.5);break;
                case 3:
                    Check(SceneManager.GetActiveScene().name==Office&&Hero().isGrounded,"Actual expanded outlet enters Freight Junction");
                    Check(!Control().CanAuthorize&&!Control().IsAuthorized&&Door(Gallery).GetComponent<RoomDoorVisual>().RenderedLocked,"Fresh register and sorting door locked");Door(Gallery).ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Office,"Locked door refuses forced call");
                    Place(-63.5f,2.74f);Advance(.3);break;
                case 4:Keys(Key.E);Advance(.25);break;
                case 5:Keys();Check(!Control().IsAuthorized,"No ability cannot authorize");PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName);Advance(.25);break;
                case 6:Keys(Key.E);Advance(.25);break;
                case 7:Keys();Check(!Control().IsAuthorized,"Second Wind alone cannot authorize");PlayerData.TryGrantUniqueInventoryItem(MarginLensPickup.ItemName);Advance(.25);break;
                case 8:Keys(Key.E);Advance(.25);break;
                case 9:Keys();Check(!Control().IsAuthorized,"Both abilities without read census cannot authorize");StoryJournal.Record(MarginLensReveal.CensusClue);Advance(.25);break;
                case 10:Keys(Key.E);Advance(.25);break;
                case 11:Keys();Check(Control().IsAuthorized&&StoryJournal.IsRecorded("freight-register-811")&&Door(Gallery).GetComponent<RoomDoorVisual>().RenderedLocked,"Actual E reads lot 811; Brindle still holds the watch key");Place(-71.5f,2.74f);phase=30;next=now+.35;break;
                case 30:Keys(Key.E);Advance(.25);break;
                case 31:
                    Keys();Check(All<PersistentConversation>().Single(x=>x.name=="Captain Brindle").ActiveBeatId=="brindle-thirteen","Actual E opens Thirteen conversation");phase=32;next=now+.2;break;
                case 32:Keys(Key.E);Advance(.22);break;
                case 33:
                    Keys();if(All<PersistentConversation>().Single(x=>x.name=="Captain Brindle").ActiveBeatId!=null){phase=32;next=now+.16;break;}
                    Check(PlayerData.HasInventoryItem(HarvestMachineControl.FreightWatchKey)&&!Door(Gallery).GetComponent<RoomDoorVisual>().RenderedLocked,"Complete actual conversation earns watch and opens gate");phase=11;StartRoute(S(-56.8f,2.74f),S(-48.5f,2.74f));break;
                case 12:Keys(Key.E);Advance(.3);break;
                case 13:Keys();Advance(2.5);break;
                case 14:
                    Check(SceneManager.GetActiveScene().name==Gallery&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x+79.2f)<2,"Real sorting gallery arrival");Check(All<EncounterActivationZone>().Length==11&&Control().presses.Length==3&&Control().belts.Length==2&&Control().presses.All(p=>!p.IsParked)&&Control().belts.All(b=>Mathf.Abs(b.SurfaceSpeed)>2),"Eleven local encounters, live belts and presses");Place(-74,4.74f);Advance(.45);break;
                case 15:
                    guard=All<EnemyBase>().Single(e=>e.name=="Sorting entry patrol");Check(guard.gameObject.activeInHierarchy,"Entrance patrol activates locally");Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);Advance(.09);break;
                case 16:Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();Pad(true);Advance(.24);break;
                case 17:Pad(false);Advance(.45);break;
                case 18:Check(guard==null&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==1,"Actual sword defeats sorting patrol");IsolateGeometry();PlayerData.RestoreFullHP();Place(-79.2f,2.74f);Advance(.5);break;
                case 19:
                    Debug.Log("Sorting gallery geometry only: all enemies and press hazards isolated after real sword combat; conveyor velocities active.");
                    StartRoute(S(-78,2.74f),S(-74.4f,4.74f,true),S(-72.2f,4.74f),S(-67.5f,6.74f,true),S(-63.15f,6.74f),S(-58.5f,8.74f,true,true),S(-44.3f,8.74f,false,true),S(-38,10.74f,true),S(-34.4f,10.74f),S(-28.5f,12.74f,true),S(-25.6f,12.74f),S(-19.5f,14.74f,true),S(-16.8f,14.74f),S(-10.4f,16.74f,true,true),S(4.7f,16.74f,false,true),S(10.5f,18.74f,true),S(13.7f,18.74f),S(19.5f,20.74f,true),S(22.7f,20.74f),S(27.7f,22.74f,true),S(29,22.74f));break;
                case 20:Check(PlayerData.HasCollectedCoinPickup("harvest-sorting-approach-cache")&&!Control().IsAuthorized&&!StoryJournal.IsRecorded("living-bell"),"Main route leads to kitchen without granting optional bell");Keys(Key.E);Advance(.3);break;
                case 21:Keys();Advance(2.5);break;
                case 22:Check(SceneManager.GetActiveScene().name==Outlet&&Hero().isGrounded,"Real upper door into Kitchen Vestibule");StartRoute(S(-60.5f,2.74f),S(-83.5f,2.74f));break;
                case 23:Check(PlayerData.HasCollectedCoinPickup("harvest-vestibule-cache"),"Vestibule reward actually collected");Keys(Key.E);Advance(.3);break;
                case 24:Keys();Advance(2.5);break;
                case 25:
                    Check(SceneManager.GetActiveScene().name==Gallery&&Hero().isGrounded&&Hero().transform.position.y>21,"Reciprocal safe upper landing");Check(PlayerData.HasInventoryItem(HarvestMachineControl.FreightWatchKey)&&StoryJournal.IsRecorded("freight-register-811"),"Lot 811 persists across rooms");
                    Debug.Log("SORTING GALLERY MAIN SMOKE TEST PASSED: genuine dual-ability gate, real combat, continuous upper route and both belts, two rewards, safe reciprocal kitchen door.");Stop();EditorApplication.ExitPlaymode();break;
                case 50:
                    Devices();foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);
                    Check(!Control().IsAuthorized&&!Control().CanAuthorize&&Control().presses.All(p=>!p.IsParked)&&Control().belts.All(b=>!b.IsParked),"Fresh room machinery runs and bell locked");
                    Place(1.5f,30.74f);Advance(.4);break;
                case 51:Keys(Key.E);Advance(.25);break;
                case 52:Keys();Check(!Control().IsAuthorized,"Bell refuses without both items");PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName);Advance(.25);break;
                case 53:Keys(Key.E);Advance(.25);break;
                case 54:Keys();Check(!Control().IsAuthorized,"Second Wind alone cannot pull bell");PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);Advance(.25);break;
                case 55:Keys(Key.E);Advance(.3);break;
                case 56:
                    Keys();Check(Control().IsAuthorized&&Control().presses.All(p=>p.IsParked)&&Control().belts.All(b=>b.SurfaceSpeed==0)&&Control().revealAfterAuthorize.All(o=>o.activeSelf)&&StoryJournal.IsRecorded("living-bell"),"Actual E parks all living-bell machinery and reveals rescue");
                    var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(PlayerData.HasInventoryItem(HarvestMachineControl.LivingBellItem)&&StoryJournal.IsRecorded("living-bell"),"Bell survives JSON");
                    Place(-50,8.74f);PlayerData.RestoreFullHP();Advance(5.5);break;
                case 57:
                    Check(PlayerData.HP==PlayerData.MaxHP&&Mathf.Abs(Hero().transform.position.x+50)<.35f,"Stopped press and belt remain harmless for full cycle");
                    Debug.Log("LIVING BELL SMOKE TEST PASSED: isolated reachable-height fixture, actual locked/unlocked Millhand input, stationary belt, safe press, worker rescue and JSON persistence.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }catch(Exception e){Debug.LogError((lowerOnly?"LIVING BELL SMOKE TEST":"SORTING GALLERY MAIN SMOKE TEST")+" FAILED phase "+phase+" segment "+index+": "+e+" hero="+(Hero()!=null?Hero().transform.position.ToString():"none"));Stop();EditorApplication.ExitPlaymode();}
    }
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("SortingRouteKeyboard");pad=InputSystem.AddDevice<Gamepad>("SortingRouteController");}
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
    static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);Debug.Log("Sorting gallery route: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;routing=false;}
}
#endif


