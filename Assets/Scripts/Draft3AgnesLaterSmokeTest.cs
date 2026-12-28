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

/// <summary>Source-specific isolated late story fixture. Boss/reward preconditions
/// are seeded explicitly, actual rest/physical actions and doors are runtime inputs.
/// This is not a genuine earned full campaign, and never touches a personal slot.</summary>
public static class Draft3AgnesLaterSmokeTest
{
    static Keyboard keyboard;
    static IEnumerator<double> routine;
    static double next,deadline;
    static bool aim;
    static string shots;
    static string Result=>aim?"DRAFT3 AGNES LATER AIM SMOKE TEST":"DRAFT3 AGNES LATER SMOKE TEST";
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static Draft3AgnesLaterVisit Stage()=>UnityEngine.Object.FindAnyObjectByType<Draft3AgnesLaterVisit>();
    static bool Flag(string key)=>PlayerData.HasTriggeredDiscoverableVisibility(key);
    static VisualElement Panel()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("ConversationPanel");
    static void Check(bool yes,string label){if(!yes)throw new InvalidOperationException(label);Debug.Log(Result+": "+label);}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    static void Place(float x,float y)
    {var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();Debug.Log(Result+": Isolated scene setup "+h.transform.position);}
    static RoomTransition Door(string name)=>UnityEngine.Object.FindObjectsByType<RoomTransition>().Single(r=>r.name==name);
    static PersistentConversation Actor(string name)=>GameObject.Find(name)?.GetComponent<PersistentConversation>();
    [MenuItem("Tools/Scene Map/Smoke Test Agnes Later Physical Story")]
    static void Begin()=>BeginCase(false);
    [MenuItem("Tools/Scene Map/Smoke Test Agnes Later Aim Story")]
    static void BeginAim()=>BeginCase(true);
    static void BeginCase(bool alt)
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||routine!=null||SceneManager.GetActiveScene().name!="CastleStart"){Debug.LogWarning("Open CastleStart directly in isolated play without an active slot.");return;}
        aim=alt;keyboard=InputSystem.AddDevice<Keyboard>("AgnesLaterSourceFixture");
        shots=Path.Combine("Docs","AgnesLaterWitness-"+(aim?"Aim-":"Normal-")+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(shots);
        routine=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+.55;deadline=next+230;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Mode;
    }
    static void Mode(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=Mode;routine?.Dispose();routine=null;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);keyboard=null;}
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next||routine==null)return;
        try{
            if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Isolation lost or timed out");
            if(routine.MoveNext())next=EditorApplication.timeSinceStartup+routine.Current;
            else{Debug.Log(Result+" PASSED.");Stop();EditorApplication.ExitPlaymode();}
        }catch(Exception ex){Debug.LogError(Result+" FAILED: "+ex);Stop();EditorApplication.ExitPlaymode();}
    }
    static IEnumerable<double> Arrive(string scene)
    {
        double end=EditorApplication.timeSinceStartup+18;
        while(SceneManager.GetActiveScene().name!=scene||Hero()==null||!Hero().isGrounded){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual arrival failed "+scene);yield return .05;}
        yield return .4;
    }
    static IEnumerable<double> FixtureLoad(string scene)
    {Keys();SceneManager.LoadScene(scene);foreach(var w in Arrive(scene))yield return w;}
    static IEnumerable<double> Walk(float x,float y)
    {
        double end=EditorApplication.timeSinceStartup+9;
        while(Mathf.Abs(Hero().transform.position.x-x)>.35f)
        {if(Hero().isDead||EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual walk target "+x+" hero "+Hero().transform.position+" HP "+PlayerData.HP);Keys(Hero().transform.position.x<x?Key.D:Key.A);yield return .035;}
        Keys();yield return .20;var p=Hero().transform.position;Check(Hero().isGrounded&&!Hero().isDead&&Mathf.Abs(p.x-x)<.9f&&Mathf.Abs(p.y-y)<.9f,"Actual safe grounded walk "+p);
    }
    // Original wall is solid; approach the optional high service span from the existing eastern ground.
    static IEnumerable<double> ClimbSpan()
    {
        foreach(var w in Walk(-76.65f,2.74f))yield return w;
        var h=Hero();int hp=PlayerData.HP;
        Keys(Key.Space);double end=EditorApplication.timeSinceStartup+1.1;
        while(h.transform.position.y<4.95f&&!h.isDead&&EditorApplication.timeSinceStartup<end)yield return .025;
        Keys();yield return .08;
        if(h.transform.position.y<6.55f)
        {
            Check(h.CanDoubleJump&&!h.isGrounded,"Ordinary double jump is available for the elevated optional span");
            Keys(Key.Space);end=EditorApplication.timeSinceStartup+1.1;
            while(h.transform.position.y<6.55f&&!h.isDead&&EditorApplication.timeSinceStartup<end)yield return .025;
        }
        Check(h.transform.position.y>=6.45f&&!h.isDead,"Actual jump height clears the lowered span");
        Keys(Key.A,Key.Space);end=EditorApplication.timeSinceStartup+2;
        while(h.transform.position.x>-77.95f&&!h.isDead&&EditorApplication.timeSinceStartup<end)yield return .025;
        Keys();end=EditorApplication.timeSinceStartup+4;
        while(!h.isGrounded&&!h.isDead&&EditorApplication.timeSinceStartup<end)yield return .035;
        var p=h.transform.position;
        Check(h.isGrounded&&!h.isDead&&PlayerData.HP==hp&&Mathf.Abs(p.y-6.24f)<.6f&&p.x>=-80.55f&&p.x<=-77.60f,
            "Actual player jump landed on the physically lowered service span "+p);
    }
    // A narrow optional shelf is not a long corridor: use ordinary short taps and let momentum settle.
    static IEnumerable<double> ApproachHob()
    {
        for(int i=0;i<12;i++)
        {
            var h=Hero();var p=h.transform.position;
            Debug.Log(Result+": Deck approach tap "+i+" "+p+" grounded "+h.isGrounded+" HP "+PlayerData.HP);
            var span=GameObject.Find("Actual lowered service span collision").GetComponent<BoxCollider2D>();var hob=Actor("Hob on relief duty");Check(h.isGrounded&&!h.isDead&&Mathf.Abs(p.y-(span.bounds.max.y+1.74f))<.6f&&p.x>=span.bounds.min.x+.05f&&p.x<=span.bounds.max.x-.05f,"Actual deck approach remains on physical bounds");
            if(hob!=null&&Vector2.Distance(p,hob.transform.position)<=1.85f){Debug.Log(Result+": Actual grounded player in Hob conversation range "+p);yield break;}
            Keys(p.x>-78.95f?Key.A:Key.D);InputSystem.Update();yield return .035;Keys();InputSystem.Update();yield return .20;
        }
        throw new InvalidOperationException("Actual short taps did not reach Hob on service span at "+Hero().transform.position);
    }
    static IEnumerable<double> ApproachCritic()
    {
        for(int i=0;i<14;i++)
        {
            var h=Hero();var p=h.transform.position;var actor=Actor("Agnes crossing critic");
            Check(actor!=null&&h.isGrounded&&!h.isDead&&Mathf.Abs(p.y-2.74f)<.55f&&p.x>=-81.1f&&p.x<=-76.4f,"Actual critic approach stays on original ground "+p);
            if(actor.ActiveBeatId!=null||Vector2.Distance(p,actor.transform.position)<=1.45f)
            {Keys();yield return .12;Debug.Log(Result+": Actual critic in interaction range "+p);yield break;}
            Keys(p.x<actor.transform.position.x?Key.D:Key.A);InputSystem.Update();yield return .035;Keys();InputSystem.Update();yield return .20;
        }
        throw new InvalidOperationException("Actual short steps never reached critic "+Hero().transform.position);
    }
    static IEnumerable<double> PressE(){Keys(Key.E);yield return .30;Keys();yield return .30;}
    static IEnumerable<double> Capture(string name){ScreenCapture.CaptureScreenshot(Path.Combine(shots,name+".png"));yield return .35;}
    static IEnumerable<double> Read(string actorName,string trackId,string beatId,int expectedCount)
    {
        var actor=Actor(actorName);Check(actor!=null,"Actual scene actor "+actorName);
        var track=ConversationCatalog.Get(trackId);var beat=track.beats.Single(b=>b.id==beatId);
        if(actor.ActiveBeatId==null){foreach(var w in PressE())yield return w;}
        Check(actor.ActiveBeatId==beatId,"Actual conversation opened "+beatId);
        int n=0;var stage=actor.GetComponent<Draft3AgnesLaterScenicStage>();
        while(actor.ActiveBeatId!=null)
        {
            string id=actor.ActiveLineId;
            if(stage!=null&&!stage.CanAdvance(beatId,id)){Keys();yield return .15;continue;}
            var line=beat.lines.Single(l=>l.id==id);
            Check(Panel()!=null&&Panel().style.display.value==DisplayStyle.Flex&&Panel().Q<Label>("ConversationSpeaker").text==line.speaker&&Panel().Q<Label>("ConversationLine").text==line.text,"Exact source "+beatId+" "+id);
            if(beatId=="thursday-plans"&&id=="01"){Check(stage.ChalkDrawn,"Actual chalk rectangle drawn");foreach(var w in Capture("01-chalk"))yield return w;}
            if(beatId=="whole-row"&&id=="07"){Check(stage.TicketFolded,"Actual folded ticket placed in hat");foreach(var w in Capture("06-ticket"))yield return w;}
            if(beatId=="relief-bridge"&&id=="02")foreach(var w in Capture("03-hob-tollbooth"))yield return w;
            if(beatId=="lighthouse-review"&&id=="02")foreach(var w in Capture("04-admiral-hat"))yield return w;
            n++;foreach(var w in PressE())yield return w;
        }
        Check(n==expectedCount&&ConversationProgress.IsComplete(track,beat),"Actual beat completed, correct conditional line count "+beatId+" "+n);
    }
    static IEnumerable<double> Trial()
    {
        Check(!Draft3StoryRoute.Enabled&&GameObject.Find("Pip chalks the rectangle")==null&&GameObject.Find("Agnes old service span to Catch Works")==null&&GameObject.Find("Old service span status")==null&&GameObject.Find("Agnes counterweight prompt")==null,"Legacy starts with no late optional actors, signs or shortcut");
        Check(new[]{"Arrival sign","Garrison doorway sign","Jump sign","Combat sign"}.All(name=>GameObject.Find(name)!=null&&GameObject.Find(name).GetComponent<TMPro.TextMeshPro>().enabled),"Original starter hints remain visible in legacy start.");
        PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.RouteFlag);
        PlayerData.MarkDiscoverableVisibilityTriggered(Draft3OpeningCinematic.Complete);
        PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Contract);
        PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Acre);
        PlayerData.MarkDiscoverableVisibilityTriggered("agnes-name-known");
        PlayerData.MarkDiscoverableVisibilityTriggered("agnes-greeted-far-bank");
        PlayerData.MarkDiscoverableVisibilityTriggered("agnes-chain-scratched");
        PlayerData.MarkDiscoverableVisibilityTriggered("conversation:agnes-far-bank:agnes-first-crossing:complete");
        foreach(string item in new[]{PlayerData.WallJumpPickupItemName,PlayerData.DashPickupItemName,PlayerData.DoubleJumpPickupItemName,PlayerData.SecondWindItemName,MarginLensPickup.ItemName,MillhandPullSwitch.AbilityItemName})
            PlayerData.TryGrantUniqueInventoryItem(item);
        Check(!Draft3AgnesLaterVisit.EveningEligible,"Evening unavailable without actual both boss flags even with item fixture");
        PlayerData.MarkGauntletCompleted(new[]{PancakeKingFlight.CompletionKey});
        Check(!Draft3AgnesLaterVisit.EveningEligible,"One branch boss not sufficient");
        PlayerData.MarkGauntletCompleted(new[]{ArchiveStackerBoss.CompletionKey});
        Check(Draft3AgnesLaterVisit.EveningEligible,"Seeded isolated earlier story and two boss completion flags; actual earned campaign not claimed.");
        if(aim)PlayerData.MarkDiscoverableVisibilityTriggered("conversation:pip-correspondence:pip-reply:complete");
        foreach(var w in FixtureLoad("CastleStart"))yield return w;
        Check(new[]{"Arrival sign","Garrison doorway sign","Jump sign","Combat sign"}.All(name=>GameObject.Find(name)!=null&&!GameObject.Find(name).GetComponent<TMPro.TextMeshPro>().enabled),"Obsolete starter hints are visually hidden only for late Agnes visit.");
        Check(Stage()!=null&&!Stage().PhysicalSpanDown&&!Flag(Draft3AgnesLaterVisit.SpanDown)&&!PlayerData.HasInventoryItem(Draft3AgnesLaterVisit.ShortcutPermit),"Raised service span has not granted passage");
        Place(-78.5f,2.74f);yield return .4;
        foreach(var w in Walk(-79.9f,2.74f))yield return w;
        foreach(var w in Read("Pip chalks the rectangle",Draft3AgnesLaterVisit.EveningTrack,"thursday-plans",6))yield return w;
        Check(!Flag(Draft3AgnesLaterVisit.SpanDown),"Conversation alone cannot free Agnes or grant shortcut");
        foreach(var w in PressE())yield return w;
        double end=EditorApplication.timeSinceStartup+8;
        while(!Flag(Draft3AgnesLaterVisit.SpanDown)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual Millhand counterweight did not lower real span.");yield return .05;}
        yield return 1.9;
        var collider=GameObject.Find("Actual lowered service span collision")?.GetComponent<BoxCollider2D>();
        Check(Stage().PhysicalSpanDown&&collider!=null&&collider.enabled&&collider.gameObject.activeInHierarchy&&Mathf.Abs(collider.bounds.max.y-4.5f)<.10f&&PlayerData.HasInventoryItem(Draft3AgnesLaterVisit.ShortcutPermit),
            "Actual physical lowered span collider supports ground and permits exactly one shortcut");
        Check(GameObject.Find("Agnes original bridge sprite")==null&&Actor("Hob on relief duty")!=null,"Agnes departed, actual Hob relief actor present");
        Check(!Flag(Draft3AgnesMoatArrival.Arrived)&&Door("Agnes old service span to Catch Works").RouteLocked,"Empty moat not entered yet; normal diversion gate remains closed");
        foreach(var w in Capture("02-lowered-span"))yield return w;
        // Fixture setup on the original east floor, then actual player-controlled ascent onto the new service span.
        Place(-76.65f,2.74f);yield return .4;
        foreach(var w in ClimbSpan())yield return w;
        Check(Flag(Draft3AgnesMoatArrival.Arrived),"Actual grounded moat-entry collision recorded");
        foreach(var w in PressE())yield return w;
        Check(SceneManager.GetActiveScene().name=="CastleStart"&&!Door("Agnes old service span to Catch Works").IsTransitioning,"Actual early E cannot bypass final district story gate");
        foreach(var w in ApproachHob())yield return w;
        foreach(var w in Read("Hob on relief duty",Draft3AgnesLaterVisit.HobTrack,"relief-bridge",aim?6:4))yield return w;
        Check(Flag(Draft3AgnesLaterVisit.Hired)&&Actor("Agnes returns from the pictures")==null,"Actual relief hiring recorded; Agnes does not return same visit");
        foreach(var w in FixtureLoad("CastleStart"))yield return w;
        Check(GameObject.Find("Agnes original bridge sprite")!=null&&GameObject.Find("Paper admiral hat")!=null&&Stage().PhysicalSpanDown,"Actual later scene visit returns Agnes in hat and retains physical span");
        Place(-79.6f,2.74f);yield return .4;
        foreach(var w in Read("Agnes returns from the pictures",Draft3AgnesLaterVisit.ReturnTrack,"lighthouse-review",4))yield return w;
        Check(Actor("Pip picks up theatre tickets")==null,"Ticket scene waits another visit");
        foreach(var w in FixtureLoad("CastleStart"))yield return w;
        Place(-79.9f,2.74f);yield return .4;
        foreach(var w in Read("Pip picks up theatre tickets",Draft3AgnesLaterVisit.FrontTrack,"whole-row",7))yield return w;
        Check(Flag(Draft3AgnesLaterVisit.FrontDone),"G4 ticket scene persists");
        foreach(var w in FixtureLoad("CastleStart"))yield return w;
        Place(-80.7f,2.74f);yield return .4;foreach(var w in ApproachCritic())yield return w;
        foreach(var w in Read("Agnes crossing critic",Draft3AgnesLaterVisit.CriticTrack,"gazette-letter",1))yield return w;
        foreach(var w in PressE())yield return w;
        Check(Actor("Agnes crossing critic").ActiveBeatId==null,"Second critic remark cannot start on same visit");
        foreach(var w in FixtureLoad("CastleStart"))yield return w;
        Place(-80.7f,2.74f);yield return .4;foreach(var w in ApproachCritic())yield return w;
        foreach(var w in Read("Agnes crossing critic",Draft3AgnesLaterVisit.CriticTrack,"gazette-column",1))yield return w;
        foreach(var w in FixtureLoad("CastleStart"))yield return w;
        Check(GameObject.Find("Pip on the wall for critic exchange")!=null,"Pip actually waiting on wall after both prior crossing remarks");
        Place(-80.7f,2.74f);yield return .4;foreach(var w in ApproachCritic())yield return w;
        foreach(var w in Read("Agnes crossing critic",Draft3AgnesLaterVisit.CriticTrack,"five-stars",4))yield return w;
        foreach(var w in Capture("07-critic-wall"))yield return w;
        // Isolated fixture establishes the existing final-district diversion only after proving the locked branch.
        PlayerData.TryGrantUniqueInventoryItem(ExportRescueBank.DiversionItem);
        Check(!Door("Agnes old service span to Catch Works").RouteLocked,"Existing diversion and earned span together physically open the shortcut");
        Place(-76.65f,2.74f);yield return .4;foreach(var w in ClimbSpan())yield return w; int hp=PlayerData.HP;
        foreach(var w in PressE())yield return w;
        foreach(var w in Arrive("ExportCatchWorks"))yield return w;
        Check(PlayerData.HP==hp&&Mathf.Abs(Hero().transform.position.x+79.15f)<1f,"Actual E travels to safe original final district west arrival");
        foreach(var w in Walk(-80.3f,2.74f))yield return w;
        foreach(var w in PressE())yield return w;
        foreach(var w in Arrive("CastleStart"))yield return w;
        Check(PlayerData.HP==hp&&Mathf.Abs(Hero().transform.position.x+78.35f)<1.1f&&Mathf.Abs(Hero().transform.position.y-6.24f)<.7f&&Stage().PhysicalSpanDown,"Actual reciprocal E returns safely to service span, no extra rest");
        yield return 1.10;foreach(var w in Capture("08-shortcut-return"))yield return w;
    }
}
#endif
