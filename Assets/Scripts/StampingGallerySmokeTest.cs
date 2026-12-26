#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class StampingGallerySmokeTest
{
    const string Office="HarvestInspectionOffice",Gallery="HarvestStampingGallery",Outlet="HarvestServiceOutlet",Tunnel="SyrupworksServiceTunnel";
    struct Segment{public float x,y;public bool jump,belt;public Segment(float x,float y,bool j=false,bool b=false){this.x=x;this.y=y;jump=j;belt=b;}}
    static Segment S(float x,float y,bool j=false,bool b=false)=>new Segment(x,y,j,b);
    static Segment[] route;static Keyboard kb;static Gamepad pad;static EnemyBase guard;
    static int phase,index;static bool running,routing,arrived,lowerOnly;static double next,deadline,segmentDeadline,settle;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static RoomTransition Door(string dest)=>All<RoomTransition>().Single(d=>d.sceneToLoad==dest);
    static HarvestMachineControl Control()=>All<HarvestMachineControl>().Single();
    [MenuItem("Tools/Room Design/Smoke Test Stamping Gallery and Service Shortcut")]
    static void StartMain()=>Start(false);
    [MenuItem("Tools/Room Design/Smoke Test Stamping Gallery Lower Cargo")]
    static void StartLower()=>Start(true);
    static void Start(bool lower)
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=(lower?Gallery:Office)||running){Debug.LogWarning("Start "+(lower?Gallery:Office)+" in Play Mode directly with no active save slot.");return;}
        lowerOnly=lower;phase=lower?40:0;running=true;routing=false;next=EditorApplication.timeSinceStartup+1.3;deadline=next+300;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        var now=EditorApplication.timeSinceStartup;if(now<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||!EditorApplication.isPlaying||now>deadline)throw new InvalidOperationException("Lost isolated test or timed out.");
            if(routing){RouteStep(now);return;}
            switch(phase)
            {
                case 0:
                    Devices();Place(-63.5f,2.74f);Advance(.6);break;
                case 1:Keys(Key.E);Advance(.3);break;
                case 2:Keys();Advance(2.5);break;
                case 3:
                    Check(SceneManager.GetActiveScene().name==Gallery&&Mathf.Abs(Hero().transform.position.x+79.2f)<2&&Hero().isGrounded,"Actual Inspection Office entrance and safe gallery arrival");
                    Check(All<EncounterActivationZone>().Length==11,"Eleven original local encounters remain");Check(All<EnemyBase>().Where(e=>BestiaryCatalog.Resolve(e)!=null&&EncounterActivationZone.IsWithinCameraLead(Camera.main,e.transform.position)).All(e=>e.gameObject.activeInHierarchy)&&!All<EnemyBase>().Single(e=>e.name=="Return line inspector").gameObject.activeInHierarchy&&PlayerData.HP==3&&!Hero().isDead,"Camera-lead opponents prewarmed, distant inspector dormant and actual arrival healthy");
                    Check(!Control().IsAuthorized&&Control().barrier.activeInHierarchy&&Control().presses.Length==4&&Control().belts.Length==2&&Control().presses.All(p=>!p.IsParked)&&Control().belts.All(b=>Mathf.Abs(b.SurfaceSpeed)>2)&&Door(Outlet).GetComponent<RoomDoorVisual>().RenderedLocked,"Powered machinery and gated service door initially active");
                    Door(Outlet).ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Gallery,"Early service door refused");
                    Place(-74,4.74f);Advance(.45);break;
                case 4:
                    guard=All<EnemyBase>().Single(e=>e.name=="Stamping entry patrol");Check(guard.gameObject.activeInHierarchy,"First gallery guard activates locally");
                    Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);Advance(.09);break;
                case 5:Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();Pad(true);Advance(.24);break;
                case 6:Pad(false);Advance(.45);break;
                case 7:
                    Check(guard==null&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==1,"Actual sword defeat of stamping guard");
                    IsolateGeometry();PlayerData.RestoreFullHP();Place(-79.2f,2.74f);Advance(.5);break;
                case 8:
                    Debug.Log("Stamping Gallery actual continuous switchback: enemies and press hazards isolated for geometry after real combat. Both conveyor velocities stay active.");
                    StartRoute(S(-78,2.74f),S(-74.4f,4.74f,true),S(-72.2f,4.74f),S(-67.5f,6.74f,true),S(-63.15f,6.74f),S(-58.5f,8.74f,true,true),S(-43.2f,8.74f,false,true),
                        S(-37.6f,10.74f,true),S(-34.4f,10.74f),S(-28.3f,12.74f,true),S(-25.4f,12.74f),S(-19.5f,14.74f,true),S(-16.3f,14.74f),S(-10.4f,16.74f,true),S(-7.4f,16.74f),S(-1.5f,18.74f,true),S(2.4f,18.74f),S(7.6f,20.74f,true),S(11.9f,20.74f),S(16.5f,22.74f,true),S(20.3f,22.74f),
                        S(15.6f,22.74f),S(9.9f,24.74f,true),S(4.7f,24.74f),S(2f,26.74f,true),S(-2.3f,26.74f),S(-7.2f,28.74f,true),S(-11.3f,28.74f),S(-16.4f,30.74f,true),S(-20.3f,30.74f),S(-25.4f,32.74f,true),S(-29.3f,32.74f),S(-34.8f,34.74f,true,true),S(-47.5f,34.74f,false,true),S(-52.5f,36.74f,true),S(-57.4f,36.74f),S(-61.2f,38.74f,true),S(-66.3f,38.74f),S(-70.4f,40.74f,true),S(-72.5f,40.74f));break;
                case 9:
                    Check(PlayerData.HasCollectedCoinPickup("harvestworks-stamping-turn-cache")&&PlayerData.HasCollectedCoinPickup("harvestworks-stamping-return-cache"),"Actual switchback and both elevated persistent caches");
                    Check(!Control().IsAuthorized&&Control().barrier.activeInHierarchy,"Master cutoff is not pre-granted");
                    foreach(var p in All<TimedStampPress>())p.enabled=true;Advance(.7);break;
                case 10:Keys(Key.E);Advance(.35);break;
                case 11:
                    Keys();Check(Control().IsAuthorized&&PlayerData.HasInventoryItem(HarvestMachineControl.CutoffItem)&&!Control().barrier.activeSelf&&Control().presses.All(p=>p.enabled&&p.IsParked)&&Control().belts.All(b=>b.IsParked&&b.SurfaceSpeed==0)&&!Door(Outlet).GetComponent<RoomDoorVisual>().RenderedLocked,"Actual cutoff parks four live presses, stops both belts and opens real physical shutter plus door");
                    StartRoute(S(-83.3f,40.74f));break;
                case 12:Keys(Key.E);Advance(.3);break;
                case 13:Keys();Advance(2.5);break;
                case 14:
                    Check(SceneManager.GetActiveScene().name==Outlet&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x+79.2f)<2&&!All<EnemyBase>().Any(x=>x.gameObject.activeInHierarchy),"Actual gated outlet entrance and quiet refuge");
                    Check(!Control().IsAuthorized&&Door(Tunnel).GetComponent<RoomDoorVisual>().RenderedLocked,"Syrupworks return shortcut initially locked");
                    Door(Tunnel).ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Outlet,"Early outlet route refuses travel");
                    StartRoute(S(-75,2.74f),S(-70.5f,2.74f),S(-65.5f,2.74f));break;
                case 15:
                    Check(PlayerData.HasCollectedCoinPickup("harvestworks-outlet-cache"),"Actual outlet refuge cache");Keys(Key.E);Advance(.35);break;
                case 16:Keys();Check(Control().IsAuthorized&&!Door(Tunnel).GetComponent<RoomDoorVisual>().RenderedLocked,"Real outlet winch grants earned service permit");StartRoute(S(-57.6f,2.74f));break;
                case 17:Keys(Key.E);Advance(.3);break;
                case 18:Keys();Advance(2.5);break;
                case 19:
                    Check(SceneManager.GetActiveScene().name==Tunnel&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x+65.8f)<2,"Actual earned Syrupworks shortcut and safe landing");
                    Check(Door(Outlet).RequiredInventoryItem==HarvestMachineControl.ShortcutItem&&!Door(Outlet).GetComponent<RoomDoorVisual>().RenderedLocked,"Reciprocal factory door requires earned permit");StartRoute(S(-69.2f,2.74f));break;
                case 20:Keys(Key.E);Advance(.3);break;
                case 21:Keys();Advance(2.5);break;
                case 22:
                    Check(SceneManager.GetActiveScene().name==Outlet&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x+61)<2&&Control().IsAuthorized,"Actual reciprocal shortcut return and persistent winch");
                    StartRoute(S(-83.3f,2.74f));break;
                case 23:Keys(Key.E);Advance(.3);break;
                case 24:Keys();Advance(2.5);break;
                case 25:
                    Check(SceneManager.GetActiveScene().name==Gallery&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x+81.2f)<2,"Actual reciprocal return to upper cutoff landing");
                    Check(Control().IsAuthorized&&!Control().barrier.activeSelf&&Control().presses.All(p=>p.IsParked)&&Control().belts.All(b=>b.SurfaceSpeed==0),"Revisited scene loads with parked machinery and open shutter");
                    var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
                    Check(PlayerData.HasInventoryItem(HarvestMachineControl.CutoffItem)&&PlayerData.HasInventoryItem(HarvestMachineControl.ShortcutItem)&&PlayerData.HasCollectedCoinPickup("harvestworks-stamping-turn-cache")&&PlayerData.HasCollectedCoinPickup("harvestworks-stamping-return-cache")&&PlayerData.HasCollectedCoinPickup("harvestworks-outlet-cache"),"JSON preserves cutoff, shortcut and all three main-route caches");
                    IsolateGeometry();Place(-49,8.74f);foreach(var p in All<TimedStampPress>())p.enabled=true;PlayerData.RestoreFullHP();Advance(5.6);break;
                case 26:
                    Check(PlayerData.HP==PlayerData.MaxHP&&Mathf.Abs(Hero().transform.position.x+49)<.35f&&Control().presses.All(p=>p.IsParked),"Previously live press lane and conveyor now harmless and stationary for full cycle");
                    Debug.Log("STAMPING GALLERY MAIN SMOKE TEST PASSED: actual combat, full continuous switchback, parked machinery, physical shutter, three caches, reciprocal service shortcut and persistent revisit.");Stop();EditorApplication.ExitPlaymode();break;
                case 40:
                    Devices();IsolateGeometry();Place(-1.5f,4.74f);Advance(.6);break;
                case 41:
                    Check(!PlayerData.HasInventoryItem(MillhandPullSwitch.AbilityItemName),"No early Millhand fixture");Keys(Key.E);Advance(.3);break;
                case 42:
                    Keys();Check(!All<MillhandPullSwitch>().Single().IsPulled&&!All<CoinPickup>().Single(p=>p.name=="Press tooling cargo cache").gameObject.activeSelf,"Cargo stays locked before glove");PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);Advance(.3);break;
                case 43:Keys(Key.E);Advance(.3);break;
                case 44:Keys();Advance(1.9);break;
                case 45:
                    Check(All<MillhandPullSwitch>().Single().MotionComplete&&All<CoinPickup>().Single(p=>p.name=="Press tooling cargo cache").gameObject.activeInHierarchy,"Actual Millhand control lowers physical load and reveals tooling cache");
                    StartRoute(S(.6f,4.74f),S(3.4f,6.74f,true),S(6.2f,6.74f),S(9.5f,8.74f,true),S(11,8.74f),S(8.6f,8.74f),S(5,6.74f,true),S(.6f,4.74f,true));break;
                case 46:
                    Check(PlayerData.HasCollectedCoinPickup("harvestworks-stamping-tool-cache"),"Actual cargo jumps collect permanent tooling reward");
                    StartRoute(S(-9.2f,4.74f),S(-15.4f,6.74f,true),S(-18.5f,6.74f),S(-24.5f,4.74f,true),S(-26.7f,4.74f),S(-28.4f,2.74f),S(-31.5f,1.74f),S(-35.5f,-.26f),S(-38.1f,1.74f,true),S(-43.5f,4.74f,true));break;
                case 47:
                    Check(PlayerData.HasCollectedCoinPickup("harvestworks-stamping-cut-cache"),"Actual service cut cache and safe escape");
                    var lowerSave=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(lowerSave);
                    Check(PlayerData.HasCollectedCoinPickup("harvestworks-stamping-tool-cache")&&PlayerData.HasCollectedCoinPickup("harvestworks-stamping-cut-cache")&&All<MillhandPullSwitch>().Single().IsPulled&&!PlayerData.HasInventoryItem(HarvestMachineControl.CutoffItem),"Optional branch persists without granting main cutoff");
                    Debug.Log("STAMPING GALLERY LOWER SMOKE TEST PASSED: real gated Millhand control, continuous cargo jumps, optional service cut and two rewards.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("STAMPING GALLERY SMOKE TEST FAILED phase "+phase+" segment "+index+": "+e+" hero="+(Hero()!=null?Hero().transform.position.ToString():"none"));Stop();EditorApplication.ExitPlaymode();}
    }
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("StampingRouteKeyboard");pad=InputSystem.AddDevice<Gamepad>("StampingRouteController");}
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
    static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);Debug.Log("Stamping gallery route: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;routing=false;}
}
#endif
