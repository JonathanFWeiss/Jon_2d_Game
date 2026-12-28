#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

/// <summary>Isolated source-location fixture, not an earned campaign playthrough.
/// Scene loads and initial approaches are fixture setup; rest activation, dialogue
/// and the roof ascent are actual runtime collision/input, enemies remain enabled.</summary>
public static class Draft3PipLocationsSmokeTest
{
    static Keyboard keyboard;
    static Gamepad pad;
    static IEnumerator<double> routine;
    static double next,deadline;
    static bool alternate;
    static string shots;
    static string Result=>alternate?"DRAFT3 PIP LOCATIONS ALTERNATE SMOKE TEST":"DRAFT3 PIP LOCATIONS SMOKE TEST";
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static PersistentConversation Pip()=>GameObject.Find("Pip the archer")?.GetComponent<PersistentConversation>();
    static ConversationTrack Track()=>ConversationCatalog.Get(Draft3PipLocations.Track);
    static ConversationBeat Beat(string id)=>Track().beats.Single(b=>b.id==id);
    static bool Flag(string key)=>PlayerData.HasTriggeredDiscoverableVisibility(key);
    static VisualElement Panel()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("ConversationPanel");
    static void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);Debug.Log(Result+": "+label);}
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));InputSystem.Update();}
    static void Pad(params GamepadButton[] buttons){var s=new GamepadState();foreach(var b in buttons)s=s.WithButton(b);InputSystem.QueueStateEvent(pad,s);InputSystem.Update();}
    static void Place(float x,float y)
    {
        var h=Hero();var b=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);b.position=h.transform.position;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
        Debug.Log(Result+": Isolated initial approach placement "+h.transform.position);
    }
    [MenuItem("Tools/Scene Map/Smoke Test Strict Pip Locations")]
    static void Begin()=>BeginCase(false);
    [MenuItem("Tools/Scene Map/Smoke Test Strict Pip Locations Alternate")]
    static void BeginAlternate()=>BeginCase(true);
    static void BeginCase(bool alt)
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||routine!=null||SceneManager.GetActiveScene().name!="Castle6"){Debug.LogWarning("Open Castle6 in isolated Play Mode without a save.");return;}
        alternate=alt;keyboard=InputSystem.AddDevice<Keyboard>("StrictPipTestKeyboard");pad=InputSystem.AddDevice<Gamepad>("StrictPipTestPad");
        shots=Path.Combine("Docs","StrictPipLocations-"+(alternate?"Alternate-":"Normal-")+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(shots);
        routine=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+180;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Mode;
        Debug.Log(Result+": Separate isolated test, screenshots "+shots);
    }
    static void Mode(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=Mode;routine?.Dispose();routine=null;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);keyboard=null;pad=null;}
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next||routine==null)return;
        try{
            CheckIsolation();
            if(routine.MoveNext())next=EditorApplication.timeSinceStartup+routine.Current;
            else {Debug.Log(Result+" PASSED.");Stop();EditorApplication.ExitPlaymode();}
        }catch(Exception e){Debug.LogError(Result+" FAILED: "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static void CheckIsolation(){if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Isolated test lost save isolation or timed out");}
    static IEnumerable<double> Load(string scene)
    {
        Keys();Pad();SceneManager.LoadScene(scene);
        double end=EditorApplication.timeSinceStartup+15;
        while(SceneManager.GetActiveScene().name!=scene||Hero()==null||!Hero().isGrounded){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Fixture load "+scene);yield return .05;}
        yield return .4;
    }
    static IEnumerable<double> Walk(float x,float y,float tolerance=.95f)
    {
        double end=EditorApplication.timeSinceStartup+9;
        while(Mathf.Abs(Hero().transform.position.x-x)>.35f)
        {if(Hero().isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual walk target "+x+" position "+Hero().transform.position);Keys(Hero().transform.position.x<x?Key.D:Key.A);yield return .025;}
        Keys();yield return .20;
        var p=Hero().transform.position;Check(Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(p.x-x)<tolerance&&Mathf.Abs(p.y-y)<.9f,"Actual grounded approach "+p);
    }
    static IEnumerable<double> PressE(){InputSystem.QueueStateEvent(keyboard,new KeyboardState(Key.E));yield return .30;InputSystem.QueueStateEvent(keyboard,new KeyboardState());yield return .30;}
    static IEnumerable<double> Capture(string name){ScreenCapture.CaptureScreenshot(Path.Combine(shots,name+".png"));yield return .4;}
    static IEnumerable<double> Read(string id)
    {
        var actor=Pip();Check(actor!=null,"Source actor present in actual "+SceneManager.GetActiveScene().name);
        Check(ConversationProgress.NextAvailable(Track())?.id==id,"Exact source beat eligible after real rest and prior scene");
        Check(PersistentConversation.HasVisibleFocus(Hero().transform.position)&&Panel()!=null&&Panel().style.display.value==DisplayStyle.Flex,
            "Actual visible interaction focus, player="+Hero().transform.position+" actor="+actor.transform.position);
        foreach(var w in PressE())yield return w;
        Check(actor.ActiveBeatId==id,"Real E opens this location's source beat "+id);
        var stage=actor.GetComponent<Draft3PipLetterStage>();Check(stage!=null,"Original scenic actor component");
        int spoken=0,initialHP=PlayerData.HP;
        while(actor.ActiveBeatId!=null)
        {
            Check(!Hero().isDead&&PlayerData.HP==initialHP,"Dialogue stays free of live damage");
            string line=actor.ActiveLineId;
            if(id==Draft3PipLocations.Reply&&line=="05"&&!stage.LingerReady)
            {
                Check(Panel()==null||Panel().style.display.value==DisplayStyle.None,"Actual optional line hidden while player control remains");
                if(alternate)
                {
                    foreach(var w in Walk(-75f,2.74f))yield return w;
                    var optional=Beat(id).lines.Single(l=>l.id=="05");
                    Check(actor.ActiveBeatId==null&&ConversationProgress.IsComplete(Track(),Beat(id))&&!ConversationProgress.HasRead(Track(),Beat(id),optional),"Actual walk-away consumes no unspoken linger text");
                    break;
                }
            }
            if(!stage.CanAdvance(id,line)){Keys();yield return .15;continue;}
            var expected=Beat(id).lines.Single(l=>l.id==line);
            var panel=Panel();Check(panel!=null&&panel.style.display.value==DisplayStyle.Flex&&panel.Q<Label>("ConversationSpeaker").text==expected.speaker&&panel.Q<Label>("ConversationLine").text==expected.text,"Exact displayed source "+id+" "+line);
            if(id==Draft3PipLocations.First&&line=="01"){Check(stage.TiedLetter,"Visible actual tied letter");foreach(var w in Capture("01-garrison-letter"))yield return w;}
            if(id==Draft3PipLocations.First&&line=="06"){Check(stage.CardShown,"Pinned brim card");foreach(var w in Capture("02-garrison-card"))yield return w;}
            if(id==Draft3PipLocations.Reply&&line=="01"){foreach(var w in Capture("03-yeast-wrapped-ball"))yield return w;}
            if(id==Draft3PipLocations.Reply&&line=="04"){Check(stage.FlowerFell,"Actual unwound letter and falling flower");foreach(var w in Capture("04-yeast-flower"))yield return w;}
            if(id==Draft3PipLocations.Reply&&line=="05")Check(stage.LingerReady,"Actual three-second linger displayed");
            if(id==Draft3PipLocations.Roof&&line=="01h")Check(alternate,"Hob alternative fixture greeting");
            if(id==Draft3PipLocations.Roof&&line=="01")Check(!alternate,"Normal job-offer greeting");
            if(id==Draft3PipLocations.Roof&&(line=="03"||line=="03h")){Check(stage.PortalShotPlayed,"Actual portal split on gatehouse roof");foreach(var w in Capture("05-roof-portals"))yield return w;}
            if(id==Draft3PipLocations.Roof&&line=="07"){foreach(var w in Capture("06-roof-card"))yield return w;}
            spoken++;
            foreach(var w in PressE())yield return w;
        }
        Check(ConversationProgress.IsComplete(Track(),Beat(id)),"Source beat marked complete at physical location "+id+", displayed lines="+spoken);
    }
    // The authored one-heart courtyard raider actually patrols below the roof.
    // Clear it through ordinary sword input before lingering beneath the ledge.
    static IEnumerable<double> FightRoofGuard()
    {
        int before=BestiaryProgress.Defeated(BestiaryCatalog.WarriorId);double end=EditorApplication.timeSinceStartup+22;
        var foe=UnityEngine.Object.FindObjectsByType<EnemyBase>().FirstOrDefault(e=>e.name=="Courtyard raider");
        while(foe==null&&Hero().transform.position.x< -74.5f&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)
        {
            Keys(Key.D);yield return .025;
            foe=UnityEngine.Object.FindObjectsByType<EnemyBase>().FirstOrDefault(e=>e.name=="Courtyard raider");
        }
        Keys();
        Check(foe!=null&&foe.hp>0,"Actual courtyard guard alive before roof approach");
        while(foe!=null&&foe.hp>0)
        {
            var h=Hero();if(h.isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual roof guard fight failed at "+h.transform.position+" HP="+PlayerData.HP);
            Vector2 d=foe.transform.position-h.transform.position;
            if(!h.isGrounded){Keys();yield return .035;continue;}
            if(Mathf.Abs(d.x)>=1.35f&&Mathf.Abs(d.x)<=3.0f&&Mathf.Abs(d.y)<1.65f)
            {
                Keys(d.x>0?Key.D:Key.A);yield return .025;Keys();yield return .025;
                var attack=InputSystem.actions.FindAction("Attack");attack.Disable();attack.Enable();
                Pad(GamepadButton.West);yield return .18;Pad();yield return .4;continue;
            }
            Keys(Mathf.Abs(d.x)<1.35f?(d.x>0?Key.A:Key.D):(d.x>0?Key.D:Key.A));yield return .035;
        }
        Keys();yield return .35;
        Check(!Hero().isDead&&BestiaryProgress.Defeated(BestiaryCatalog.WarriorId)==before+1,"Actual courtyard raider defeated with real sword input exactly once");
    }
    static IEnumerable<double> RoofAscent()
    {
        // Start on authored western floor and approach via actual single jump.
        for(int attempt=1;attempt<=3;attempt++)
        {
            var h=Hero();
            if(!h.isGrounded||h.isDead)throw new InvalidOperationException("Roof approach not grounded");
            if(h.transform.position.y>4f&&h.transform.position.x>=-74.1f&&h.transform.position.x<=-70.6f)yield break;
            foreach(var w in Walk(-76.3f,2.74f))yield return w;
            // The ledge has a solid western side; take height first, then steer.
            Keys(Key.Space);double riseEnd=EditorApplication.timeSinceStartup+1.1;
            while(Hero().transform.position.y<4.95f&&!Hero().isDead&&EditorApplication.timeSinceStartup<riseEnd)yield return .025;
            Keys(Key.D,Key.Space);double end=EditorApplication.timeSinceStartup+2;
            while(Hero().transform.position.x< -73.1f&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .025;
            Keys();end=EditorApplication.timeSinceStartup+4;
            while(!Hero().isGrounded&&!Hero().isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
            var p=Hero().transform.position;
            if(!Hero().isDead&&Hero().isGrounded&&p.x>=-74.1f&&p.x<=-70.6f&&Mathf.Abs(p.y-4.74f)<.9f){Check(true,"Actual single jump reaches authored gatehouse roof "+p);yield break;}
            Check(!Hero().isDead&&Hero().isGrounded&&Mathf.Abs(p.y-2.74f)<.8f,"Interrupted roof ascent lands on real floor for retry "+p);
        }
        throw new InvalidOperationException("Actual roof ascent never landed on the ledge");
    }
    static IEnumerable<double> Trial()
    {
        Check(!Draft3StoryRoute.Enabled,"Fresh isolated default legacy state");
        PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.RouteFlag);
        PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Contract);
        PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Acre);
        Check(!Flag(Draft3PipLocations.FirstRest)&&!Draft3PipLocations.Eligible(Draft3PipLocations.First,Flag),"Seeded prior story only; no oven rest or letter completion granted");
        foreach(var w in Load("Castle6"))yield return w;
        Check(Pip()!=null&&Mathf.Abs(Pip().transform.position.x+69.3f)<.1f&&GameObject.Find("Garrison rest oven (scenic)")!=null,"Original Pip relocated to first oven; actual scenic oven no extra collision");
        Check(GameObject.Find("Garrison rest oven (scenic)").GetComponent<Collider2D>()==null&&UnityEngine.Object.FindObjectsByType<Checkpoint>().Count(c=>c.RestoresHealth)==1,"One existing rest only, noncolliding oven");
        Place(-77.0f,2.74f);yield return .3;
        foreach(var w in Walk(-71.2f,2.74f))yield return w;
        Check(Flag(Draft3PipLocations.FirstRest),"Real checkpoint overlap records first rest");
        foreach(var w in Read(Draft3PipLocations.First))yield return w;
        foreach(var w in PressE())yield return w;
        Check(Pip().ActiveBeatId==null&&!Flag(Draft3PipLocations.ReplyRest),"No same-room replay or second letter before another rest");
        foreach(var w in Load("YeastRestOven"))yield return w;
        Check(Pip()!=null&&Mathf.Abs(Pip().transform.position.x+68.4f)<.1f&&UnityEngine.Object.FindObjectsByType<Checkpoint>().Count(c=>c.RestoresHealth)==1,"Pip physically present at different existing oven");
        Place(-75.7f,2.74f);yield return .3;
        foreach(var w in Walk(-70.15f,2.74f))yield return w;
        Check(Flag(Draft3PipLocations.ReplyRest),"Real second checkpoint overlap records second rest");
        foreach(var w in Read(Draft3PipLocations.Reply))yield return w;
        foreach(var w in PressE())yield return w;
        Check(Pip().ActiveBeatId==null,"Education cannot start at the second oven");
        if(alternate){PlayerData.MarkDiscoverableVisibilityTriggered("agnes-hob-relief-hired");Debug.Log(Result+": Isolated alternate-only future Hob flag; not genuine source12.");}
        foreach(var w in Load("CastleGarrisonBattlements"))yield return w;
        Check(Pip()!=null&&Mathf.Abs(Pip().transform.position.x+74)<.1f&&Pip().transform.position.y>4&&UnityEngine.Object.FindObjectsByType<EnemyBase>().Length>0,"Actual roof actor loaded, live enemies preserved");
        Check(Hero().isGrounded&&!Hero().isDead,"Actual scene arrival begins safely on western ground");
        foreach(var w in FightRoofGuard())yield return w;
        foreach(var w in Walk(-75.65f,2.74f))yield return w;
        Check(Vector2.Distance(Hero().transform.position,Pip().transform.position)<2.6f&&!Draft3PipLocations.FloorApproach("CastleGarrisonBattlements",Pip().transform.position,Hero().transform.position),"Actual lower-floor proximity remains out of roof focus");
        foreach(var w in PressE())yield return w;
        Check(Pip().ActiveBeatId==null,"Actor cannot be spoken to through the roof from lower floor");
        foreach(var w in RoofAscent())yield return w;
        foreach(var w in Read(Draft3PipLocations.Roof))yield return w;
        Check(ConversationProgress.NextAvailable(Track())==null,"All three source scenes complete without repetition");
        foreach(var w in Load("Castle6"))yield return w;
        Check(Pip()==null||!Pip().gameObject.activeInHierarchy,"Old court does not duplicate completed correspondence");
    }
}
#endif
