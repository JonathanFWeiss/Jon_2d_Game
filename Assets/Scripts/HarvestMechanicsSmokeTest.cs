#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class HarvestMechanicsSmokeTest
{
    const string Hall="HarvestReceivingHall";
    static Keyboard kb;static Gamepad pad;static InspectionAutomaton inspector;static TimedStampPress press;
    static int phase,hp,beforeEnemyHp;
    static float x;
    static bool running;
    static double next,deadline,beltStart;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    [MenuItem("Tools/Room Design/Smoke Test Harvestworks Mechanics")]
    static void Start()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Hall||running){Debug.LogWarning("Start Receiving Hall directly in Play Mode with no save slot.");return;}
        running=true;phase=0;next=Time.timeAsDouble+1.1;deadline=EditorApplication.timeSinceStartup+100;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        var now=Time.timeAsDouble;if(now<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Hall||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolated fixture or timed out.");
            switch(phase)
            {
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("HarvestMechanicsKeyboard");pad=InputSystem.AddDevice<Gamepad>("HarvestMechanicsController");
                    Check(All<ConveyorBelt>().Length==2&&All<TimedStampPress>().Length==2&&All<EncounterActivationZone>().Length==9,"Two grounded conveyors, two physical press visuals and nine local encounters");
                    inspector=All<InspectionAutomaton>().Single(e=>e.name=="High inspection automaton");
                    foreach(var z in All<EncounterActivationZone>())if(z.name!="High inspection automaton approach")z.gameObject.SetActive(false);
                    foreach(var e in All<EnemyBase>())if(e!=inspector)e.gameObject.SetActive(false);
                    Place(-57,8.74f);Advance(.4);break;
                case 1:
                    Check(Hero().isGrounded,"Feed conveyor has solid collision");x=Hero().GetComponent<Rigidbody2D>().position.x;beltStart=Time.fixedTimeAsDouble;Advance(.65);break;
                case 2:
                    if(Time.fixedTimeAsDouble-beltStart<.64){next=Time.timeAsDouble+.01;break;} float right=Hero().GetComponent<Rigidbody2D>().position.x-x;Check(Hero().isGrounded&&right>1.35f&&right<2.5f,"Actual idle player carried right by grounded belt: "+right);
                    Place(-18,14.74f);Advance(.4);break;
                case 3:Check(Hero().isGrounded,"Reverse conveyor has solid collision");x=Hero().GetComponent<Rigidbody2D>().position.x;beltStart=Time.fixedTimeAsDouble;Advance(.65);break;
                case 4:
                    if(Time.fixedTimeAsDouble-beltStart<.64){next=Time.timeAsDouble+.01;break;} float left=x-Hero().GetComponent<Rigidbody2D>().position.x;Check(Hero().isGrounded&&left>1.2f&&left<2.4f,"Actual idle player carried left by reverse belt: "+left);
                    x=Hero().transform.position.x;Keys(Key.D);Advance(.48);break;
                case 5:
                    Keys();Check(Hero().transform.position.x-x>1.2f,"Actual keyboard walking can overcome reverse movement");Keys(Key.Space);Advance(.18);break;
                case 6:
                    Keys();Check(!Hero().isGrounded&&Mathf.Abs(Hero().GetComponent<Rigidbody2D>().linearVelocity.x)<1f,"Belt stops applying when actual jump takes player airborne");
                    PlayerData.RestoreFullHP();Place(-55,8.74f);press=All<TimedStampPress>().Single(p=>p.name=="Feed stamp press");Advance(1.1);break;
                case 7:
                    if(press.Stage!=TimedStampPress.PressStage.Warning||press.StageRemaining>.25f){next=now+.035;break;}
                    Place(-49.7f,8.74f);hp=PlayerData.HP;Advance(.08);break;
                case 8:
                    Check(press.Stage==TimedStampPress.PressStage.Warning&&PlayerData.HP==hp,"Amber press warning is harmless");Advance(.25);break;
                case 9:
                    Check(press.Stage==TimedStampPress.PressStage.Down&&PlayerData.HP==hp-1,"Actual red downstroke hits once");Advance(.33);break;
                case 10:
                    Check(PlayerData.HP==hp-1,"Same press cycle never repeatedly damages");
                    PlayerData.RestoreFullHP();Place(13.2f,18.74f);Advance(.25);break;
                case 11:
                    Check(inspector.gameObject.activeInHierarchy,"Inspection automaton activates only on local approach");
                    if(inspector.Stage!=InspectionAutomaton.InspectionStage.Warning){next=now+.035;break;}
                    beforeEnemyHp=inspector.hp;inspector.TakeDamage(1);Check(inspector.hp==beforeEnemyHp,"Warning armor rejects damage");Advance(.05);break;
                case 12:
                    if(inspector.Stage!=InspectionAutomaton.InspectionStage.Exposed){next=now+.045;break;}
                    Place(inspector.transform.position.x+3.2f,18.74f);Keys(Key.A);Advance(.09);break;
                case 13:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();Pad(true);Advance(.24);break;
                case 14:Pad(false);Advance(.46);break;
                case 15:
                    Check(inspector!=null&&inspector.hp==beforeEnemyHp-1&&Hero().isGrounded,"Actual sword damages the green open hatch from solid platform");
                    Pad(true);Advance(.24);break;
                case 16:Pad(false);Advance(.46);break;
                case 17:
                    Check(inspector==null&&BestiaryProgress.Defeated(BestiaryCatalog.InspectorId)==1&&BestiaryProgress.IsDiscovered(BestiaryCatalog.InspectorId),"Second real strike defeats inspector, exactly one Bestiary entry");
                    Debug.Log("HARVESTWORKS MECHANICS SMOKE TEST PASSED: idle carry both ways, real against-belt walk and jump, harmless press warning and one real hit, active inspector armor and actual two-hit sword victory.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("HARVESTWORKS MECHANICS SMOKE TEST FAILED phase "+phase+": "+e+" hero="+(Hero()!=null?Hero().transform.position.ToString():"none"));Stop();EditorApplication.ExitPlaymode();}
    }
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Pad(bool pressed){InputSystem.QueueStateEvent(pad,pressed?new GamepadState().WithButton(GamepadButton.West):new GamepadState());InputSystem.Update();}
    static void Advance(double delay){phase++;next=Time.timeAsDouble+delay;}
    static void Check(bool ok,string msg){if(!ok)throw new InvalidOperationException(msg);Debug.Log("Harvest mechanics: "+msg);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;}
}
#endif
