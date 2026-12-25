#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class BestiarySmokeTest
{
    const string Wind="DropfieldWindspan";
    static Keyboard kb;static Gamepad pad;static EnemyBase guard;
    static int step,kills;static bool running;
    static double next,deadline;
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static EnemyBase Find(string name)=>All<EnemyBase>().FirstOrDefault(e=>e.name==name);
    static VisualElement Root()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
    static VisualElement Overlay()=>Root().Q("BestiaryOverlay");
    static string LabelText(string id)=>Root().Q<Label>(id)?.text;
    [MenuItem("Tools/Bestiary/Smoke Test Windspan Bestiary")]
    static void Start()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||SceneManager.GetActiveScene().name!=Wind)
        {Debug.LogWarning("Open Windspan directly in Play Mode with no active slot.");return;}
        running=true;step=0;kills=0;next=EditorApplication.timeSinceStartup+.9;deadline=next+55;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    [MenuItem("Tools/Bestiary/Preview Complete Guide (Isolated)")]
    static void Preview()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||Time.timeScale<=0||running)
        {Debug.LogWarning("Use a direct gameplay scene in Play Mode, with no active save slot.");return;}
        // Editor-only visual fixture. No user slot is active.
        BestiaryProgress.Reset();
        int n=0;
        foreach(var species in BestiaryCatalog.Species)
        {
            BestiaryProgress.Discover(species.Id);
            if(n++%3!=0)BestiaryProgress.RecordLethalHit(species,"Preview");
        }
        var keyboard=InputSystem.AddDevice<Keyboard>("BestiaryVisualFixture");
        foreach(var keys in new[]{new[]{Key.P},Array.Empty<Key>()})
        {InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));InputSystem.Update();}
        InputSystem.RemoveDevice(keyboard);
        EditorApplication.delayCall+=()=>{
            if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot)return;
            var button=Root().Q<Button>("PauseMenuBestiaryButton");
            if(button==null){Debug.LogError("Preview fixture could not open pause.");return;}
            using(var evt=NavigationSubmitEvent.GetPooled()){evt.target=button;button.SendEvent(evt);}
            Debug.Log("BESTIARY VISUAL FIXTURE: complete current catalog; synthetic counts, no real slot.");
        };
    }
    static void Tick()
    {
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Wind||now>deadline)throw new InvalidOperationException("Lost isolated fixture or timed out.");
            switch(step)
            {
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("BestiaryKeyboard");pad=InputSystem.AddDevice<Gamepad>("BestiaryController");
                    BestiaryProgress.Reset();Check(BestiaryProgress.DiscoveredCount==0,"fresh guide has no fictional encounters");
                    Check(All<EnemyBase>().Where(e=>e.name=="Highway flight scout").All(e=>!e.gameObject.activeInHierarchy),"distant flyer remains dormant");
                    Place(-73,4.74f);Advance(.65);break;
                case 1:
                    guard=Find("Windspan approach guard");
                    Check(guard!=null&&guard.gameObject.activeInHierarchy&&BestiaryProgress.IsDiscovered(BestiaryCatalog.WarriorId),"nearby active guard becomes discovered");
                    Check(BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==kills&&!BestiaryProgress.IsDiscovered(BestiaryCatalog.JetpackId),"living guard does not count and dormant flyer remains hidden");
                    Place(guard.transform.position.x-3.55f,4.74f);Keys(Key.D);Advance(.09);break;
                case 2:
                    Keys();var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                    Pad(GamepadButton.West);Advance(.24);break;
                case 3:Pad();Advance(.45);break;
                case 4:
                    kills++;Check((guard==null||guard.hp<=0)&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==kills,"actual sword defeat increments exactly once: "+kills);
                    if(kills==1){SceneManager.LoadScene(Wind);step=5;next=now+2.2;break;}
                    Place(-64,6.74f);Advance(.75);step=6;break;
                case 5:
                    Check(BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==1&&Find("Windspan approach guard")!=null,"actual scene revisit preserves tally and respawns ordinary enemy");
                    Place(-73,4.74f);step=1;next=now+.65;break;
                case 6:
                    var thrower=Find("Windspan west scout");
                    Check(thrower!=null&&BestiaryProgress.IsDiscovered(BestiaryCatalog.ThrowerId)&&BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId)==0,"second species discovered with zero defeated");
                    thrower.TakeDamage(thrower.hp+1); // Direct fixture kill deliberately excluded.
                    Advance(.4);break;
                case 7:
                    Check(BestiaryProgress.Defeated(BestiaryCatalog.ThrowerId)==0,"fixture TakeDamage and despawn do not inflate tally");
                    var data=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));BestiaryProgress.Reset();PlayerData.ApplySaveData(data);
                    Check(BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==2&&BestiaryProgress.IsDiscovered(BestiaryCatalog.ThrowerId)&&!BestiaryProgress.IsDiscovered(BestiaryCatalog.KingId),"JSON round-trip preserves counts and undiscovered boss remains hidden");
                    PlayerData.RestoreFullHP();Keys(Key.P);Advance(.25);break;
                case 8:
                    Check(Time.timeScale==0&&Root().Q<Button>("PauseMenuBestiaryButton")!=null,"pause opens with Bestiary button");
                    Keys();Advance(.1);break;
                case 9:Keys(Key.B);Advance(.35);break;
                case 10:
                    Check(Time.timeScale==0&&Overlay()!=null&&LabelText("BestiarySelectedName")=="Pancake Warrior","keyboard B opens paused guide on discovered species");
                    Check(LabelText("BestiaryDefeatedCount")=="DEFEATED  2"&&!string.IsNullOrEmpty(LabelText("BestiaryLore"))&&Overlay().Q<Image>()?.sprite!=null,"tally, original lore and authored portrait visible");
                    Check(Overlay().Q("bestiarystep-"+BestiaryCatalog.KingId)==null,"undiscovered boss entry not exposed");Keys();Advance(.1);break;
                case 11:Keys(Key.DownArrow);Advance(.25);break;
                case 12:
                    Check(LabelText("BestiarySelectedName")=="Pancake Thrower"&&LabelText("BestiaryDefeatedCount")=="DEFEATED  0","keyboard browse selects separate zero-count species");Keys();Advance(.1);break;
                case 13:Pad(GamepadButton.DpadUp);Advance(.25);break;
                case 14:
                    Check(LabelText("BestiarySelectedName")=="Pancake Warrior"&&Time.timeScale==0,"controller D-pad moves selection without unpausing");Pad();Advance(.1);break;
                case 15:Keys(Key.Escape);Advance(.25);break;
                case 16:
                    Check(Overlay()==null&&Root().Q("PauseMenu")!=null&&Time.timeScale==0,"Escape returns to pause without resuming");Keys();Advance(.1);break;
                case 17:Pad(GamepadButton.North);Advance(.3);break;
                case 18:Check(Overlay()!=null&&Time.timeScale==0,"controller Y opens Bestiary while paused");Pad();Advance(.12);break;
                case 19:Pad(GamepadButton.East);Advance(.3);break;
                case 20:Check(Overlay()==null&&Root().Q("PauseMenu")!=null&&Time.timeScale==0,"controller B returns to pause");Pad();Advance(.12);break;
                case 21:Pad(GamepadButton.Start);Advance(.3);break;
                case 22:
                    Check(Overlay()==null&&Root().Q("PauseMenu")==null&&Time.timeScale>0,"Start resumes normally");
                    Debug.Log("BESTIARY SMOKE TEST PASSED: actual repeated sword defeats, first encounter discovery, fixture exclusion, JSON, portraits, lore, hidden boss, keyboard and controller pause browsing.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("BESTIARY SMOKE TEST FAILED step "+step+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static void Place(float x,float y){var h=Hero();var body=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);body.position=h.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Pad(params GamepadButton[] buttons){var state=new GamepadState();foreach(var b in buttons)state=state.WithButton(b);InputSystem.QueueStateEvent(pad,state);InputSystem.Update();}
    static void Advance(double delay){step++;next=EditorApplication.timeSinceStartup+delay;}
    static void Check(bool ok,string text){if(!ok)throw new InvalidOperationException(text);Debug.Log("Bestiary test: "+text);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;}
}
#endif
