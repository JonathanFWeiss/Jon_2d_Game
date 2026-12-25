#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class PancakeKingFlightSmokeTest
{
    private const string Royal="DropfieldRoyalDispatch", Landing="DropfieldDispatchLanding";
    private static Keyboard kb;private static Gamepad pad;private static InputAction attack;
    private static bool running, swordPerformed, didPhaseTwo, retryPass;
    private static int step, beforeHP, bossHP, realHits, loopCount;
    private static float warningX;
    private static double next, deadline;
    private static PancakeKingFlight Boss()=>UnityEngine.Object.FindAnyObjectByType<PancakeKingFlight>();
    private static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    private static GameObject Find(string n)=>All<Transform>().FirstOrDefault(t=>t.name==n)?.gameObject;
    private static GameObject[] Gates()=>All<Transform>().Where(t=>t.name=="Royal flight arena barrier").Select(t=>t.gameObject).ToArray();
    private static bool Await(PancakeKingFlight.EncounterStage s){if(Boss()!=null&&Boss().Stage==s)return true;next=EditorApplication.timeSinceStartup+.045;return false;}
    [MenuItem("Tools/Room Design/Smoke Test Pancake King Flight")]
    private static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Royal||running){Debug.LogWarning("Start Royal Dispatch directly in Play Mode with no active slot.");return;}
        running=true;step=0;realHits=0;loopCount=0;didPhaseTwo=retryPass=false;next=EditorApplication.timeSinceStartup+1.4;deadline=next+250;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    private static void Tick()
    {
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Lost isolated fixture or timed out.");
            switch(step)
            {
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("RoyalFlightKeyboard");pad=InputSystem.AddDevice<Gamepad>("RoyalFlightCombat");
                    attack=InputSystem.actions.FindAction("Attack");attack.performed+=Sword;attack.Disable();attack.Enable();
                    Check(Boss().Stage==PancakeKingFlight.EncounterStage.Awaiting&&Gates().Length==2&&!Gates().Any(g=>g.activeInHierarchy),"Dormant boss and open gates at safe arrival");
                    Check(All<MovingPlatform2D>().Count(m=>m.gameObject.activeInHierarchy)==2&&!Find("Second Wind flight harness").activeInHierarchy&&!Hero().HasSecondWind,"Two active cargo decks; reward not available before victory");
                    PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);Hero().CanDash=true;
                    Place(-75.5f,2.74f);Advance(.75);break;
                case 1:
                    beforeHP=PlayerData.HP;Place(-50,2.74f);Advance(.3);break;
                case 2:
                    if(!Await(PancakeKingFlight.EncounterStage.Warning))break;
                    Check(Gates().All(g=>g.activeInHierarchy)&&Boss().WarningCenters.Count==1,"Arena closes, initial warning has one locked lane");
                    Check(Mathf.Abs(Boss().WarningCenters[0]+50)<.5f&&PlayerData.HP==beforeHP,"Initial aim is locked to player and harmless");
                    Boss().TakeDamage(1);Check(Boss().hp==Boss().InitialHealth,"Flight armor rejects damage");Advance(.05);break;
                case 3:
                    if(!Await(PancakeKingFlight.EncounterStage.Exhaust))break;
                    Advance(.25);break;
                case 4:
                    Check(PlayerData.HP==beforeHP-1&&Boss().OverloadedLamp<0,"Staying in a missed-lamp exhaust lane causes one actual hit without overload");
                    Advance(.4);break;
                case 5:
                    Check(PlayerData.HP==beforeHP-1,"Exhaust causes no repeated damage");
                    if(!Await(PancakeKingFlight.EncounterStage.Hover))break;
                    Place(-59,2.74f);Advance(.12);break;
                case 6:
                    if(!Await(PancakeKingFlight.EncounterStage.Warning))break;
                    StartDodge();Advance(.035);break;
                case 7:
                    if(!FinishDodge(now))break;Advance(.05);break;
                case 8:
                    if(!Await(PancakeKingFlight.EncounterStage.Grounded))break;
                    Check(Boss().OverloadedLamp==0&&PlayerData.HP==beforeHP-1,"Actual dodge avoids red-lamp exhaust and grounds boss");
                    bossHP=Boss().hp;Place(Boss().transform.position.x+2.85f,2.74f);Keys(Key.A);Advance(.09);break;
                case 9:Keys();PressSword();Advance(.22);break;
                case 10:ReleaseSword();Advance(.48);break;
                case 11:
                    Check(swordPerformed&&Boss().hp<bossHP,"Actual controller sword damages grounded boss");Check(!Hero().HasSecondWind&& !Find("Second Wind flight harness").activeInHierarchy,"No harness from partial fight");
                    PlayerData.RemoveHP(PlayerData.HP+1);Check(PlayerData.HP==0,"Fatal test hit invokes retry");Advance(4.0);break;
                case 12:
                    Check(SceneManager.GetActiveScene().name==Royal&&PlayerData.HP==PlayerData.MaxHP&&Hero().transform.position.x<-68,"Safe retry recovery at pre-arena beacon");
                    Check(Boss()!=null&&Boss().Stage==PancakeKingFlight.EncounterStage.Awaiting&&Boss().hp==Boss().InitialHealth&&!Gates().Any(g=>g.activeInHierarchy)&&Boss().OverloadedLamp<0,"Retry restores armor, full boss health, lamps and open gates");
                    Check(BestiaryProgress.Defeated(BestiaryCatalog.KingId)==0,"Partial fight and retry do not count victory");retryPass=true;Place(-59,2.74f);step=20;next=now+.15;break;
                // Full victory uses real controller sword strikes, not a synthetic damage grant.
                // Fixture repositioning between independent attack windows isolates boss mechanics.
                case 20:
                    if(!Await(PancakeKingFlight.EncounterStage.Warning))break;
                    beforeHP=PlayerData.HP;StartDodge();if(Boss().IsEnraged){Check(Boss().WarningCenters.Count==2&&Mathf.Abs(Boss().WarningCenters[0]-Boss().WarningCenters[1])>6,"Overdrive has two distinct safe-escape lanes");didPhaseTwo=true;}
                    loopCount++;if(loopCount>12)throw new InvalidOperationException("Too many armor cycles");step=21;next=now+.035;break;
                case 21:
                    if(!FinishDodge(now))break;Advance(.05);break;
                case 22:
                    if(!Await(PancakeKingFlight.EncounterStage.Grounded))break;
                    Check(Boss().OverloadedLamp==0&&PlayerData.HP==beforeHP,"Bait and actual dodge succeed on flight cycle "+loopCount);
                    Place(Boss().transform.position.x+2.85f,2.74f);Keys(Key.A);Advance(.085);break;
                case 23:Keys();bossHP=Boss().hp;PressSword();Advance(.20);break;
                case 24:ReleaseSword();Advance(.48);break;
                case 25:
                    if(Boss()==null)
                    {
                        Check(swordPerformed&&PlayerData.HasCompletedGauntlet(new[]{PancakeKingFlight.CompletionKey}),"Actual final sword strike records genuine victory");
                        realHits++;step=30;next=now+.15;break;
                    }
                    if(Boss().hp<bossHP){realHits++;Check(swordPerformed,"Controller sword performed successfully ("+realHits+")");}
                    if(Boss().Stage==PancakeKingFlight.EncounterStage.Grounded&&Boss().hp<bossHP){step=23;next=now+.1;break;}
                    if(Boss().Stage==PancakeKingFlight.EncounterStage.Grounded){step=23;next=now+.18;break;}
                    if(Boss().Stage==PancakeKingFlight.EncounterStage.Hover){Place(-59,2.74f);step=20;next=now+.08;break;}
                    step=26;next=now+.045;break;
                case 26:
                    if(!Await(PancakeKingFlight.EncounterStage.Hover))break;
                    Place(-59,2.74f);step=20;next=now+.08;break;
                case 30:
                    Check(BestiaryProgress.Defeated(BestiaryCatalog.KingId)==1,"Genuine final sword records exactly one King defeat");Check(didPhaseTwo&&retryPass&&realHits>=12,"All boss health removed with actual controller sword, including both phases");
                    Check(!Gates().Any(g=>g.activeInHierarchy)&&Find("Second Wind flight harness").activeInHierarchy&&!Hero().HasSecondWind,"Victory opens gates and reveals but does not auto-grant harness");
                    Place(-27.6f,2.74f);Advance(.4);break;
                case 31:Keys(Key.D);Advance(.5);break;
                case 32:
                    Keys();Check(Hero().HasSecondWind&&PlayerData.GetInventoryItemCount(PlayerData.SecondWindItemName)==1,"Actual walk into harness grants Second Wind once");
                    Check(!PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName),"Duplicate grant rejected");
                    var saved=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(saved);
                    Check(Hero().HasSecondWind&&PlayerData.HasCompletedGauntlet(new[]{PancakeKingFlight.CompletionKey}),"Completion and item survive JSON save roundtrip");
                    Place(-83.84f,2.74f);Advance(.35);break;
                case 33:Keys(Key.E);Advance(.3);break;
                case 34:Keys();Advance(2.4);break;
                case 35:
                    Check(SceneManager.GetActiveScene().name==Landing&&Mathf.Abs(Hero().transform.position.x+60.5f)<2,"Real door returns to safe Dispatch Landing");
                    Place(-57,2.74f);Advance(.35);break;
                case 36:Keys(Key.E);Advance(.3);break;
                case 37:Keys();Advance(2.4);break;
                case 38:
                    Check(SceneManager.GetActiveScene().name==Royal&&Boss()==null&&!Gates().Any(g=>g.activeInHierarchy),"Complete boss remains absent on reciprocal revisit");
                    Check(Hero().HasSecondWind&&PlayerData.GetInventoryItemCount(PlayerData.SecondWindItemName)==1&&Find("Second Wind flight harness")==null,"Harness does not respawn or duplicate");
                    Check(BestiaryProgress.Defeated(BestiaryCatalog.KingId)==1,"Boss revisit preserves exactly one Bestiary defeat");Debug.Log("PANCAKE KING FLIGHT SMOKE TEST PASSED: safe entry and retry, locked warning, one-hit missed lamp, actual dodge and overload, both phases, full real sword victory, persistent harness and reciprocal doors.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("PANCAKE KING FLIGHT SMOKE TEST FAILED step "+step+": "+e+" position="+(Hero()!=null?Hero().transform.position.ToString():"none")+" bossStage="+(Boss()!=null?Boss().Stage.ToString():"none"));Stop();EditorApplication.ExitPlaymode();}
    }
    private static void StartDodge()
    {
        warningX=Boss().WarningCenters[0];
        Check(Mathf.Abs(warningX+59)<.6f,"Warning targets the powered red lamp");
        Keys(Key.D);
    }
    private static bool FinishDodge(double now)
    {
        if(Hero().transform.position.x<warningX+3.25f)
        {
            if(Boss().Stage!=PancakeKingFlight.EncounterStage.Warning)throw new InvalidOperationException("Dodge failed before exhaust");
            Keys(Key.D);next=now+.035;return false;
        }
        Keys();Check(Boss().Stage==PancakeKingFlight.EncounterStage.Warning&&Mathf.Abs(Boss().WarningCenters[0]-warningX)<.05f,"Actual keyboard dodge leaves the locked lane before impact");return true;
    }
    private static void PressSword(){swordPerformed=false;InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();}
    private static void ReleaseSword(){InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();}
    private static void Sword(InputAction.CallbackContext c){swordPerformed=true;}
    private static void Place(float x,float y){var h=Hero();var body=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);body.position=h.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Advance(double s){step++;next=EditorApplication.timeSinceStartup+s;}
    private static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Royal flight test: "+message);}
    private static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(attack!=null)attack.performed-=Sword;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);attack=null;kb=null;pad=null;running=false;}
}
#endif

