#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class RoomFootprintSmokeTest
{
    const string Hall="HarvestReceivingHall",Office="HarvestInspectionOffice";
    static Keyboard kb;static Gamepad pad;static bool running;static double next,deadline;static int phase,startCount,observed;
    static RoomMapFootprint shape; static int segment;static bool arrived;static double settle;static readonly float[] targets={-78f,-74.4f,-72.2f,-67.5f,-63.15f,-58.5f};static readonly float[] heights={2.74f,4.74f,4.74f,6.74f,6.74f,8.74f};
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    [MenuItem("Tools/Scene Map/Smoke Test Room Footprint Chart")]
    static void Start()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Hall||running){Debug.LogWarning("Start Receiving Hall directly in Play Mode with no save slot.");return;}
        running=true;phase=0;next=EditorApplication.timeSinceStartup+1.3;deadline=next+90;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try
        {
            if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Isolated test failed or timed out.");
            var doc=UnityEngine.Object.FindAnyObjectByType<UIDocument>();var overlay=doc?.rootVisualElement.Q<VisualElement>("SceneMapOverlay");
            var hero=Hero();
            switch(phase)
            {
                case 0:
                    shape=RoomMapAtlas.Get(Hall);var office=RoomMapAtlas.Get(Office);
                    var reachable=SceneMapDataLoader.Load().GetReachableSceneNames();
                    Check(RoomMapAtlas.Count==reachable.Count&&reachable.All(s=>RoomMapAtlas.Get(s)!=null)&&shape.cells.Count==13&&office.cells.Count==3&&shape.Width>office.Width*2.8f,"Baked every reachable room; actual Hall and extended Office differ in size");
                    var activeRest=All<Checkpoint>().Where(c=>c.isActiveAndEnabled&&c.GetComponent<Collider2D>().enabled).ToArray();
                    var realDoors=All<RoomTransition>().Where(d=>d.isActiveAndEnabled&&!string.IsNullOrWhiteSpace(d.sceneToLoad)).ToArray();
                    var chartRest=shape.landmarks.Where(l=>l.kind=="rest"||l.kind=="recovery").ToArray();
                    var chartDoors=shape.landmarks.Where(l=>l.kind=="door").ToArray();
                    Check(shape.landmarks.Count==3&&shape.ledges.Count==25&&activeRest.Length==1&&activeRest[0].RestoresHealth&&chartRest.Length==1&&chartRest[0].kind=="rest"&&Vector2.Distance(chartRest[0].position,activeRest[0].FixedRespawnAnchor.position)<.01f,"Hall data contains 25 actual ledges and exactly the sole retained rest");
                    Check(realDoors.Length==2&&chartDoors.Length==realDoors.Length&&realDoors.All(d=>chartDoors.Any(m=>Vector2.Distance(m.position,d.transform.position)<.01f)),"Both actual Hall doors are still mapped; retired checkpoints are not");
                    Check(reachable.All(s=>RoomMapAtlas.Get(s).landmarks.Count(l=>l.kind=="rest"||l.kind=="recovery")<=1)&&reachable.Sum(s=>RoomMapAtlas.Get(s).landmarks.Count(l=>l.kind=="rest"||l.kind=="recovery"))==68,"All 70 room charts show no more than one checkpoint; 68 total");
                    foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);
                    foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);
                    foreach(var p in All<TimedStampPress>())p.enabled=false;
                    kb=InputSystem.AddDevice<Keyboard>("FootprintTestKeyboard");pad=InputSystem.AddDevice<Gamepad>("FootprintTestGamepad");
                    RoomMapProgress.Reset();var body=hero.GetComponent<Rigidbody2D>();body.position=new Vector2(-81.2f,2.74f);hero.transform.position=body.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
                    Advance(.75);break;
                case 1:
                    startCount=RoomMapProgress.CountRoom(shape);
                    Check(startCount==1&&RoomMapProgress.IsExplored(Hall,-5,0)&&!RoomMapProgress.IsExplored(Hall,1,1),"Only the actual isolated starting cell is explored");
                    segment=0;arrived=false;Advance(.05);break;
                case 2:
                                        var pos=hero.transform.position;var dx=targets[segment]-pos.x;bool belt=segment==5;
                    if(!arrived){if(Mathf.Abs(dx)<(belt?.48f:.27f)){Keys();arrived=true;settle=now+(belt?.24:1.05);}else if(segment%2==1)Keys(dx>0?Key.D:Key.A,Key.Space);else Keys(dx>0?Key.D:Key.A);next=now+.035;break;}
                    if(now<settle){next=now+.035;break;}
                    if(belt&&!hero.isGrounded&&now<settle+.65&&Mathf.Abs(pos.x-targets[segment])<1.8f&&Mathf.Abs(pos.y-heights[segment])<1.2f){next=now+.02;break;}
                    Check(Mathf.Abs(pos.x-targets[segment])<(belt?1.8f:.95f)&&Mathf.Abs(pos.y-heights[segment])<.9f&&hero.isGrounded,"Actual traversal segment "+segment+" landed "+pos);
                    segment++;arrived=false;if(segment<targets.Length){next=now+.07;break;}
                    Keys();Advance(.6);break;
                case 3:
                    // The player actually walked across the first 20-unit screen chunk.
                    observed=RoomMapProgress.CountRoom(shape);
                    Check(observed>=2&&observed<shape.cells.Count&&RoomMapProgress.IsExplored(Hall,-4,0)&&!RoomMapProgress.IsExplored(Hall,1,1),"Actual keyboard walking and jumping reveals new cells, not the far unvisited summit");
                    Keys(Key.M);Advance(.4);break;
                case 4:
                    Check(overlay?.Q<RoomFootprintView>("room-footprint-"+Hall)!=null&&overlay.Q<RoomFootprintView>("room-footprint-"+Office)!=null&&Time.timeScale==0,"M opens real footprint region; gameplay paused");
                    Keys();Debug.Log("FOOTPRINT REGIONAL PREVIEW READY");Advance(8);break;
                case 5: Keys(Key.I);Advance(.4);break;
                case 6:
                    var view=overlay?.Q<RoomFootprintView>("RoomMapDetailGeometry");
                    var action=(InputAction)typeof(GameMaster).GetField("mapDetailAction",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(UnityEngine.Object.FindAnyObjectByType<GameMaster>());
                    Debug.Log($"Chart diagnostic: I={kb.iKey.isPressed}, binding={string.Join(",",action.controls.Select(c=>c.path))}, enabled={action.enabled}, view={view!=null}, info={overlay?.Q<Label>("MapDetailInfo")?.text}, observed={observed}, actual={RoomMapProgress.CountRoom(shape)}, marks={view?.VisibleLandmarks}, time={Time.timeScale}");
                    Check(view!=null,"I opens local chart"); Check(overlay.Q<Label>("MapDetailInfo").text.Contains(RoomMapProgress.CountRoom(shape)+" / "+shape.cells.Count)&&Time.timeScale==0,"Local chart shows actual explored count while paused"); Check(view.VisibleLandmarks==shape.landmarks.Count(l=>RoomMapProgress.IsExplored(Hall,RoomMapAtlas.CellX(l.position.x),RoomMapAtlas.CellY(l.position.y)))&&view.VisibleLandmarks>0&&view.VisibleLandmarks<shape.landmarks.Count,"Only explored landmarks shown"); observed=RoomMapProgress.CountRoom(shape);
                    Keys();Debug.Log("FOOTPRINT LOCAL CHART PREVIEW READY");Advance(13);break;
                case 7: Pad(true);Advance(.4);break;
                case 8:
                    Check(overlay?.Q<VisualElement>("MapRegionInfo")!=null&&Time.timeScale==0,"R3 returns to region");Pad(false);Advance(.3);break;
                case 9:Pad(true);Advance(.4);break;
                case 10:
                    Check(overlay?.Q<RoomFootprintView>("RoomMapDetailGeometry")!=null&&Time.timeScale==0,"R3 opens local chart");Pad(false);Keys(Key.M);Advance(.4);break;
                case 11:
                    Check(overlay==null&&Time.timeScale>0,"M closes local chart and resumes");Keys();
                    var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));
                    PlayerData.ApplySaveData(save);
                    Check(RoomMapProgress.CountRoom(shape)==observed&&RoomMapProgress.IsExplored(Hall,-5,0)&&!RoomMapProgress.IsExplored(Hall,1,1),"JSON round-trip retains exactly observed cells");
                    save.version=6;PlayerData.ApplySaveData(save);
                    Check(RoomMapProgress.Count==0&&PlayerData.HasVisitedScene(Hall),"Legacy v6 retains room visit but invents no explored cells");
                    Debug.Log("ROOM FOOTPRINT SMOKE TEST PASSED: original geometry, actual walking discovery, local and region keyboard/controller map, precise explored cells and legacy migration.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("ROOM FOOTPRINT SMOKE TEST FAILED phase "+phase+": "+e+" hero="+Hero()?.transform.position);Stop();EditorApplication.ExitPlaymode();}
    }
    static void Advance(double delay){phase++;next=EditorApplication.timeSinceStartup+delay;}
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static void Pad(bool pressed){InputSystem.QueueStateEvent(pad,pressed?new GamepadState().WithButton(GamepadButton.RightStick):new GamepadState());InputSystem.Update();}
    static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);Debug.Log("Room footprint: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;}
}
#endif
