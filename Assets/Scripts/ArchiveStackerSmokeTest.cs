#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Stage=ArchiveStackerBoss.EncounterStage;

// Direct scene fixture: never opens a production save. Only the predecessor's
// Millhand item is granted. Boss strikes, rack pulls, reward and doors use input.
public static class ArchiveStackerSmokeTest
{
    const string Court="ArchiveQuillCourt", Arena="ArchiveSpecialCollections", Annex="ArchiveErasedAnnex", Foot="ArchiveFootnotes";
    static Keyboard kb; static Gamepad pad; static InputAction attack; static bool running, performed, phaseTwo, retry, dodged;
    static int step, beforeHp, oldBossHp, strikes, warnings, lastDirection;
    static double next, deadline;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static ArchiveStackerBoss Boss()=>UnityEngine.Object.FindAnyObjectByType<ArchiveStackerBoss>();
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    static RoomTransition Door(string dst)=>All<RoomTransition>().Single(x=>x.sceneToLoad==dst);
    static MarginLensReveal Reveal()=>All<MarginLensReveal>().Single();
    static GameObject Reward()=>All<MarginLensPickup>().FirstOrDefault()?.gameObject;
    static bool MapHasAnnex()=>WorldRegionCatalog.GetRegionGraph(SceneMapDataLoader.Load(),"Waffle Archive").GetReachableSceneNames().Contains(Annex);
    [MenuItem("Tools/Archive/Smoke Test Stacker Progression")]
    static void Begin()
    {
        if(running||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Court){Debug.LogWarning("Start ArchiveQuillCourt directly in Play Mode without an active save slot.");return;}
        running=true;step=0;strikes=0;phaseTwo=retry=dodged=false;next=EditorApplication.timeSinceStartup+1;deadline=next+220;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Lost isolation or timed out.");
            switch(step)
            {
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("ArchiveTestKeyboard");pad=InputSystem.AddDevice<Gamepad>("ArchiveTestSword");attack=InputSystem.actions.FindAction("Attack");attack.performed+=Sword;attack.Disable();attack.Enable();
                    Check(Door(Arena).RequiredInventoryItem==MillhandPullSwitch.AbilityItemName,"Millhand gate exists before discovery");
                    Check(!MapHasAnnex(),"Regional map conceals Annex despite the later Bindery return before discovery");
                    Door(Arena).ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Court,"Direct locked transition cannot bypass glove");
                    PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);Place(-52.7f,2.74f);Advance(.4);break;
                case 1:Keys(Key.E);Advance(.3);break;
                case 2:Keys();Advance(2.5);break;
                case 3:
                    Check(SceneManager.GetActiveScene().name==Arena&&Hero().transform.position.x<-77&&Boss().Stage==Stage.Awaiting,"Real door, safe encounter arrival");
                    Check(!Reward().activeInHierarchy&&!Reveal().HasLens&&!Reveal().IsRevealed&&Door(Annex).GetComponent<RoomDoorVisual>().RenderedHidden,"Lens reward and annex hidden");
                    Door(Annex).ChangeSceneNow();Check(SceneManager.GetActiveScene().name==Arena,"Hidden seam refuses direct load");
                    Place(-26,2.74f);Advance(.35);break;
                case 4:Keys(Key.E);Advance(.25);break;
                case 5:
                    Keys();Check(!Reveal().IsRevealed&&!StoryJournal.IsRecorded(MarginLensReveal.CensusClue),"Actual E at illegible record cannot reveal it early");
                    Place(-76,2.74f);Advance(.6);break;
                case 6:
                    PlayerData.RestoreFullHP();beforeHp=PlayerData.HP;Place(-55.2f,2.74f);Advance(.12);break;
                case 7:
                    if(!Await(Stage.Warning))break;Check(Boss().Direction==-1&&Boss().arenaGates.All(g=>g.activeInHierarchy),"Locked warning closes arena");
                    Boss().TakeDamage(1);Check(Boss().hp==Boss().InitialHealth,"Armored health rejects damage");
                    Keys(Key.E);Advance(.25);break;
                case 8:
                    Keys();Check(Boss().Stage==Stage.Warning&&Boss().PulledIndex==-1,"Rack cannot pull during warning");Advance(.025);break;
                case 9:
                    if(!Await(Stage.Sweep))break;Advance(.18);break;
                case 10:
                    Check(PlayerData.HP==beforeHp-1,"Real marked sweep deals one heart");Advance(.43);break;
                case 11:
                    Check(PlayerData.HP==beforeHp-1,"One sweep cannot hit twice");
                    if(!Await(Stage.Reload))break;
                    Place(-62,2.74f);Advance(.12);break;
                case 12:Keys(Key.E);Advance(.25);break;
                case 13:Keys();Check(Boss().Stage==Stage.Reload&&Boss().PulledIndex<0,"Rack refuses remote interaction");Place(-55.2f,2.74f);Advance(.2);break;
                case 14:Keys(Key.E);Advance(.25);break;
                case 15:
                    Keys();Check(Boss().Stage==Stage.Exposed&&Boss().PulledIndex==0,"Actual Millhand E pulls the rack and exposes armor");
                    oldBossHp=Boss().hp;Place(-53.1f,2.74f);Keys(Key.D);Advance(.08);break;
                case 16:Keys();PressSword();Advance(.22);break;
                case 17:ReleaseSword();Advance(.48);break;
                case 18:
                    Check(performed&&Boss().hp<oldBossHp,"Actual sword strike damages exposed Stacker");
                    PlayerData.RemoveHP(PlayerData.HP+1);Advance(4.1);break;
                case 19:
                    Check(Boss()!=null&&Boss().Stage==Stage.Awaiting&&Boss().hp==Boss().InitialHealth&&Hero().transform.position.x<-69&&PlayerData.HP==PlayerData.MaxHP,"Death retries at safe rest with full reset");
                    Check(BestiaryProgress.Defeated(BestiaryCatalog.ArchiveStackerId)==0&&!Reveal().HasLens,"Partial fight grants no defeat or lens");
                    retry=true;Place(-52.1f,2.74f);step=20;next=now+.12;break;
                case 20:
                    if(!Await(Stage.Warning))break;
                    beforeHp=PlayerData.HP;warnings=1;lastDirection=Boss().Direction;
                    if(Boss().IsEnraged)phaseTwo=true;
                    // Move to the shielded half of the arena using actual input.
                    Keys(lastDirection<0?Key.D:Key.A);step=21;next=now+.035;break;
                case 21:
                    if((Hero().transform.position.x+50)*lastDirection<-.50f){Keys();Check((Boss().Stage==Stage.Warning||Boss().Stage==Stage.Sweep)&&PlayerData.HP==beforeHp,"Actual directional dodge clears the real locked-side damage boundary without injury");dodged=true;step=22;next=now+.035;break;}
                    if(Boss().Stage!=Stage.Warning)throw new InvalidOperationException("Dodge too late");
                    next=now+.035;break;
                case 22:
                    if(Boss().Stage==Stage.Reload){Check(PlayerData.HP==beforeHp&&warnings==(Boss().IsEnraged?2:1),"Avoided every sweep of cycle, count "+warnings);Place(-55.2f,2.74f);step=23;next=now+.2;break;}
                    if(Boss().Stage==Stage.Warning&&Boss().Direction!=lastDirection){lastDirection=Boss().Direction;warnings++;Keys(lastDirection<0?Key.D:Key.A);step=21;next=now+.035;break;}
                    next=now+.035;break;
                case 23:Keys(Key.E);Advance(.24);break;
                case 24:Keys();Check(Boss().Stage==Stage.Exposed&&Boss().PulledIndex==0,"Actual reload window rack interaction");Place(-53.1f,2.74f);Keys(Key.D);Advance(.08);break;
                case 25:Keys();oldBossHp=Boss().hp;PressSword();Advance(.22);break;
                case 26:ReleaseSword();Advance(.48);break;
                case 27:
                    if(Boss()==null||Boss().Stage==Stage.Defeated){Check(performed&&PlayerData.HasCompletedGauntlet(new[]{ArchiveStackerBoss.CompletionKey}),"Actual lethal sword completes Stacker");strikes++;step=30;next=now+.3;break;}
                    if(Boss().hp<oldBossHp){Check(performed,"Actual sword damage "+Boss().hp);strikes++;}
                    if(Boss().Stage==Stage.Exposed&&Boss().StageRemaining>.8f){step=25;next=now+.08;break;}
                    step=28;next=now+.035;break;
                case 28:
                    if(!Await(Stage.Warning))break;
                    step=20;next=now+.01;break;
                case 30:
                    Check(retry&&dodged&&phaseTwo&&strikes>=10&&BestiaryProgress.Defeated(BestiaryCatalog.ArchiveStackerId)==1,"Full ten-hit victory, both phases, one bestiary defeat");
                    Check(Reward().activeInHierarchy&&!Reveal().HasLens&&!MapHasAnnex(),"Victory enables pickup but does not grant lens or reveal annex");
                    Place(-34,2.74f);Keys(Key.D);Advance(.82);break;
                case 31:
                    Keys();Check(Reveal().HasLens&&!Reveal().IsRevealed&&PlayerData.GetInventoryItemCount(MarginLensPickup.ItemName)==1,"Actual walk into lens earns item once");
                    Place(-26,2.74f);Advance(.3);break;
                case 32:Keys(Key.E);Advance(.28);break;
                case 33:
                    Keys();Check(Reveal().IsRevealed&&StoryJournal.IsRecorded(MarginLensReveal.CensusClue)&&MapHasAnnex()&&!Door(Annex).GetComponent<RoomDoorVisual>().RenderedHidden,"Actual reading exposes census, door and map annex");
                    var saved=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(saved);
                    Check(PlayerData.HasInventoryItem(MarginLensReveal.SeamItem)&&StoryJournal.IsRecorded(MarginLensReveal.CensusClue)&&BestiaryProgress.Defeated(BestiaryCatalog.ArchiveStackerId)==1,"Lens, clue, seam and count survive JSON");
                    Place(-21.5f,2.74f);Advance(.3);break;
                case 34:Keys(Key.E);Advance(.3);break;
                case 35:Keys();Advance(2.5);break;
                case 36:Check(SceneManager.GetActiveScene().name==Annex&&Hero().transform.position.x<-77,"Real unlocked annex travel");Place(-57.5f,2.74f);Advance(.3);break;
                case 37:Keys(Key.E);Advance(.3);break;
                case 38:Keys();Advance(2.5);break;
                case 39:Check(SceneManager.GetActiveScene().name==Foot&&Mathf.Abs(Hero().transform.position.x-26.3f)<2,"Annex shortcuts to lower Footnotes");Place(28.4f,4.74f);Advance(.3);break;
                case 40:Keys(Key.E);Advance(.3);break;
                case 41:Keys();Advance(2.5);break;
                case 42:Check(SceneManager.GetActiveScene().name==Annex&&Mathf.Abs(Hero().transform.position.x+61)<2,"Actual reciprocal lower-shelf return");Place(-83.84f,2.74f);Advance(.3);break;
                case 43:Keys(Key.E);Advance(.3);break;
                case 44:Keys();Advance(2.5);break;
                case 45:
                    Check(SceneManager.GetActiveScene().name==Arena&&Boss()==null&&Reward()==null&&Reveal().IsRevealed&&BestiaryProgress.Defeated(BestiaryCatalog.ArchiveStackerId)==1,"Boss and pickup remain completed upon real return");
                    Debug.Log("ARCHIVE STACKER SMOKE TEST PASSED: glove gate, true sweep/dodge/rack/sword fight, retry, both phases, earned lens and clue, hidden map seam, reciprocal shortcut, JSON and bestiary.");
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception ex){Debug.LogError("ARCHIVE STACKER SMOKE TEST FAILED step "+step+": "+ex+" hero="+(Hero()!=null?Hero().transform.position.ToString():"none")+" boss="+(Boss()!=null?Boss().Stage.ToString():"none"));Stop();EditorApplication.ExitPlaymode();}
    }
    static bool Await(Stage s){if(Boss()!=null&&Boss().Stage==s)return true;next=EditorApplication.timeSinceStartup+.035;return false;}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void PressSword(){performed=false;InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.West));InputSystem.Update();}
    static void ReleaseSword(){InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();}
    static void Sword(InputAction.CallbackContext c){performed=true;}
    static void Keys(params Key[] k)=>InputSystem.QueueStateEvent(kb,new KeyboardState(k));
    static void Advance(double seconds){step++;next=EditorApplication.timeSinceStartup+seconds;}
    static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Archive Stacker QA: "+message);}
    static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(attack!=null)attack.performed-=Sword;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;attack=null;running=false;}
}
#endif
