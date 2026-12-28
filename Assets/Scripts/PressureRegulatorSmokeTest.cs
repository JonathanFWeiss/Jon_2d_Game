#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class PressureRegulatorSmokeTest
{
    private static Keyboard keyboard;
    private static Gamepad gamepad;
    private static InputAction attackAction;
    private static bool actualAttack;
    private static int step, startingHP;
    private static double next, deadline;
    private static bool running;

    [MenuItem("Tools/Scene Map/Smoke Test Pressure Regulator")]
    private static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||
            SceneManager.GetActiveScene().name!="SyrupworksPumpHall"||!Application.CanStreamedLevelBeLoaded("SyrupworksServiceTunnel"))
        {Debug.LogWarning("Open Pump Hall directly in Play Mode with no active slot.");return;}
        running=true;step=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+95;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlayMode;
    }
    private static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Test isolation lost or timed out at step "+step);
            switch(step)
            {
                case 0:
                    keyboard=InputSystem.AddDevice<Keyboard>("PressureRegulatorTest");
                    gamepad=InputSystem.AddDevice<Gamepad>("PressureRegulatorSwordTest");
                    attackAction=InputSystem.actions.FindAction("Attack");
                    actualAttack=false;attackAction.performed+=MarkAttack;
                    PlayerData.TryGrantUniqueInventoryItem(SyrupworksSluiceControl.SluiceItemName);
                    Check(Boss().Stage==PressureRegulator.EncounterStage.Awaiting&&Gates().Length==2&&!Gates().Any(x=>x.activeInHierarchy),"Boss is dormant at safe entrance");
                    var gate=Door("SyrupworksServiceTunnel");
                    gate.ChangeSceneNow();
                    Check(SceneManager.GetActiveScene().name=="SyrupworksPumpHall"&&gate.GetComponent<RoomDoorVisual>().RenderedLocked,"Service Tunnel cannot be entered before boss victory");
                    Place(-74f,2.75f);Advance(.6);break;
                case 1:
                    startingHP=PlayerData.HP;
                    Place(-63.5f,2.75f);Advance(.35);break;
                case 2:
                    if(!Await(PressureRegulator.EncounterStage.Warning))break;
                    Check(Gates().All(x=>x.activeInHierarchy)&&Boss().WarningCenters.Count==1,"Boss closes arena and telegraphs an initial single lane");
                    Boss().TakeDamage(1);Check(Boss().hp==Boss().InitialHealth,"Armored phase rejects damage");
                    Place(-58f,2.75f);Advance(.2);break;
                case 3:
                    if(!Await(PressureRegulator.EncounterStage.Venting))break;
                    Check(PlayerData.HP==startingHP,"Moving out of the marked lane avoids steam");
                    Place(-53.65f,2.75f);Keys(Key.D);Advance(.18);break;
                case 4: Keys();Advance(.12);break;
                case 5:
                    var player=Player();
                    var binding=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
                    var center=(Vector2)typeof(JonCharacterController).GetMethod("GetAttackCenter",binding).Invoke(player,null);
                    var size=(Vector2)typeof(JonCharacterController).GetField("attackBoxSize",binding).GetValue(player);
                    var mask=(LayerMask)typeof(JonCharacterController).GetField("attackLayerMask",binding).GetValue(player);
                    Debug.Log($"Sword diagnostic: player={player.transform.position}, center={center}, size={size}, boss={Boss().transform.position}, bounds={Boss().GetComponent<Collider2D>().bounds}, stage={Boss().Stage}, overlaps={string.Join(",",Physics2D.OverlapBoxAll(center,size,0f,mask).Select(x=>x.name))}");
                    Debug.Log($"Attack action preflight enabled={attackAction.enabled}, phase={attackAction.phase}, active={attackAction.activeControl?.path}, controls={string.Join(",",attackAction.controls.Select(c=>c.path))}");
                    // The editor's menu click can leave its physical mouse attack
                    // binding selected; re-enable the action before virtual input.
                    attackAction.Disable();attackAction.Enable();actualAttack=false;
                    InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();
                    Debug.Log($"Attack action virtual press: west={gamepad.buttonWest.isPressed}, phase={attackAction.phase}, active={attackAction.activeControl?.path}, performed={actualAttack}");
                    Advance(.25);break;
                case 6:
                    InputSystem.QueueStateEvent(gamepad,new GamepadState());InputSystem.Update();Check(actualAttack,"Real controller sword binding performed");Advance(.45);break;
                case 7:
                    Check(Boss().hp<Boss().InitialHealth,"Real sword input damages the exposed regulator");
                    Check(Boss().Stage==PressureRegulator.EncounterStage.Venting,"Sword lands in venting window");
                    Boss().TakeDamage(Boss().InitialHealth/2);
                    Check(Boss().IsEnraged,"Health threshold enters high pressure phase");
                    Place(-61f,2.75f);Advance(.2);break;
                case 8:
                    if(!Await(PressureRegulator.EncounterStage.Warning))break;
                    Check(Boss().WarningCenters.Count==2&&Mathf.Abs(Boss().WarningCenters[0]-Boss().WarningCenters[1])>6,"High-pressure phase telegraphs two separated lanes");
                    Place(Boss().WarningCenters[0],2.75f);startingHP=PlayerData.HP;
                    Debug.Log("Regulator high-pressure warning preview ready.");Advance(.2);break;
                case 9:
                    if(!Await(PressureRegulator.EncounterStage.Steam))break;
                    Advance(.3);break;
                case 10:
                    Check(PlayerData.HP==startingHP-1,"Staying inside active steam deals exactly one damage");
                    Place(-58f,2.75f);Advance(1.15);break;
                case 11:
                    PlayerData.RemoveHP(PlayerData.HP+1);
                    Check(PlayerData.HP==0,"Synthetic fatal hit tests retry reset");
                    Advance(3.8);break;
                case 12:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksPumpHall"&&PlayerData.HP==PlayerData.MaxHP,"Retry beacon restores traveler in Pump Hall");
                    Check(Boss()!=null&&Boss().Stage==PressureRegulator.EncounterStage.Awaiting&&Boss().hp==Boss().InitialHealth&&!Gates().Any(x=>x.activeInHierarchy),"Death resets boss health and reopens both gates");
                    Place(-63.5f,2.75f);Advance(.35);break;
                case 13:
                    if(!Await(PressureRegulator.EncounterStage.Warning))break;
                    Place(-58f,2.75f);Advance(.2);break;
                case 14:
                    if(!Await(PressureRegulator.EncounterStage.Venting))break;
                    Boss().TakeDamage(Boss().hp+1);Advance(.6);break;
                case 15:
                    Check(Boss()==null&&PlayerData.HasInventoryItem(PressureRegulator.OverrideItemName)&&PlayerData.HasCompletedGauntlet(new[]{PressureRegulator.CompletionKey}),"Victory records pump override and completion");
                    Check(!Gates().Any(x=>x.activeInHierarchy)&&!Door("SyrupworksServiceTunnel").GetComponent<RoomDoorVisual>().RenderedLocked,"Victory reopens barriers and onward door");
                    Place(-29.5f,2.75f);Advance(.7);break;
                case 16:
                    Check(PlayerData.HasCollectedCoinPickup("syrupworks-regulator-reward")&&PlayerData.Coins==20,"Victory cache grants 20 coins once");
                    Place(-21.5f,2.75f);Advance(.4);break;
                case 17: Keys(Key.E);Advance(.35);break;
                case 18: Keys();Advance(2.4);break;
                case 19:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksServiceTunnel"&&Mathf.Abs(Player().transform.position.x+79.2f)<2,"Pump override unlocks safe Service Tunnel arrival");
                    // The upgraded peaceful hub places the notice at (-68,10.65).
                    // Start on the existing upper catwalk, then actually jump toward it.
                    Place(-59.3f,8.64f);Advance(.5);break;
                case 20:
                    Check(Player().isGrounded&&Mathf.Abs(Player().transform.position.y-8.64f)<.4f,"Existing upper Service Tunnel gallery is a genuine landing");
                    Keys(Key.A,Key.Space);step=200;next=EditorApplication.timeSinceStartup+.58;break;
                case 200: Keys();step=201;next=EditorApplication.timeSinceStartup+.2;break;
                case 201:
                    Check(StoryJournal.IsRecorded("saint-orras-seal"),"Consignment clue is recorded by actual westward jump from existing gallery: "+Player().transform.position);
                    Place(-83.84f,3f);step=21;next=EditorApplication.timeSinceStartup+.4;break;
                case 21: Keys(Key.E);Advance(.35);break;
                case 22: Keys();Advance(2.4);break;
                case 23:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksPumpHall"&&Boss()==null&&!Gates().Any(x=>x.activeInHierarchy),"Completed boss stays defeated after revisiting");
                    Check(PlayerData.HasCollectedCoinPickup("syrupworks-regulator-reward")&&PlayerData.Coins==20,"Victory cache cannot respawn or duplicate");
                    Place(-83.84f,3f);Advance(.4);break;
                case 24: Keys(Key.E);Advance(.35);break;
                case 25: Keys();Advance(2.4);break;
                case 26:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksPressureLock"&&Mathf.Abs(Player().transform.position.x+25.7f)<2,"Pump Hall returns to correct Pressure Lock entry");
                    Place(-23.2f,20.74f);Advance(.4);break;
                case 27: Keys(Key.E);Advance(.35);break;
                case 28: Keys();Advance(2.4);break;
                case 29:
                    Check(SceneManager.GetActiveScene().name=="SyrupworksPumpHall"&&Boss()==null,"Sluice opens forward route and defeated boss remains absent");
                    Debug.Log("PRESSURE REGULATOR SMOKE TEST PASSED.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("PRESSURE REGULATOR SMOKE TEST FAILED at step "+step+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    private static bool Await(PressureRegulator.EncounterStage stage)
    {if(Boss().Stage==stage)return true;next=EditorApplication.timeSinceStartup+.08;return false;}
    private static PressureRegulator Boss()=>UnityEngine.Object.FindAnyObjectByType<PressureRegulator>();
    private static RoomTransition Door(string destination)=>UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(x=>x.sceneToLoad==destination);
    private static GameObject[] Gates()=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).Where(x=>x.name=="Regulator arena barrier").Select(x=>x.gameObject).ToArray();
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var p=Player();p.transform.position=new Vector3(x,y,0);var b=p.GetComponent<Rigidbody2D>();b.position=p.transform.position;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    private static void Advance(double seconds){step++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool valid,string desc){if(!valid)throw new InvalidOperationException(desc);Debug.Log("Regulator test: "+desc);}
    private static void MarkAttack(InputAction.CallbackContext context){if(context.control.device==gamepad)actualAttack=true;}
    private static void OnPlayMode(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlayMode;if(attackAction!=null)attackAction.performed-=MarkAttack;attackAction=null;if(gamepad!=null&&gamepad.added)InputSystem.RemoveDevice(gamepad);gamepad=null;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);keyboard=null;running=false;}
}
#endif

