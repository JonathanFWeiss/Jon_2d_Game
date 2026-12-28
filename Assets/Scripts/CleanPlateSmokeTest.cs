#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class CleanPlateSmokeTest
{
    const string Acre="GarrisonQuietAcre",Hub="Castle6",CollectorTrack="quiet-acre-collector",Warrant="JulianGraveWarrant";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static VisualElement Panel()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("ConversationPanel");
    [MenuItem("Tools/Adventure QA/Smoke Test Draft 3 Collector")]
    static void StrictCollector()=>Begin(Acre,"DRAFT 3 COLLECTOR",CollectorStory(true));
    [MenuItem("Tools/Adventure QA/Smoke Test Draft 3 Second Wage")]
    static void StrictKing()=>Begin(Hub,"DRAFT 3 SECOND WAGE",KingStory(true));
    [MenuItem("Tools/Adventure QA/Smoke Test Clean Plate Conversation")]
    static void Collector()=>Begin(Acre,"COLLECTOR",CollectorStory());
    [MenuItem("Tools/Adventure QA/Smoke Test King Second Wage")]
    static void King()=>Begin(Hub,"SECOND WAGE",KingStory());
    static void Begin(string room,string name,IEnumerable<double> routine){if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=room){Debug.LogWarning("Use isolated "+room+" with no active slot");return;}test=name;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.5;deadline=next+200;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timeout");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("CLEAN PLATE "+test+" SMOKE TEST PASSED");}catch(Exception e){Debug.LogError("CLEAN PLATE "+test+" SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("Collector QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Collector QA controller");}
    static IEnumerable<double> CollectorStory(bool strict=false)
    {
        Devices();if(strict){PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.RouteFlag);PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Contract);}var state=All<CleanPlateScene>().Single();yield return .45;
        Check(!state.Eligible&&!state.collectorActor.activeInHierarchy&&!state.cart.activeInHierarchy&&!state.RingExposed,"Fresh first Quiet Acre visit stays unchanged.");
        // Prerequisites already covered by real Pip and Millhand tests.
        PlayerData.MarkDiscoverableVisibilityTriggered(CleanPlateScene.PipComplete);yield return .35;Check(!state.collectorActor.activeInHierarchy,"Pip completion alone does not reveal the later Collector.");
        PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);yield return .35;if(strict){Check(!state.Eligible&&!state.collectorActor.activeInHierarchy,"Draft 3 hides Collector until prior watch completion, even with Millhand.");PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Wrapper);PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Watch);yield return .35;}Check(state.Eligible&&state.collectorActor.activeInHierarchy&&state.cart.activeInHierarchy&&!state.RingExposed,"Actual conditional later visit exposes original Collector and cart, not ring.");
        Place(-79.2f,2.74f);yield return .45;foreach(var w in Walk(-64.7f))yield return w;foreach(var w in Press(false))yield return w;
        var track=ConversationCatalog.Get(CollectorTrack);var beat=track.beats.Single();Check(beat.lines.Length==10&&!StoryJournal.IsRecorded("clean-plate-under-road"),"Seven source spoken lines and three prop/action beats before reward.");
        for(int i=0;i<beat.lines.Length;i++)
        {
            var line=beat.lines[i];Check(state.conversation.ActiveLineId==line.id&&Panel().Q<Label>("ConversationSpeaker").text==line.speaker&&Panel().Q<Label>("ConversationLine").text==line.text&&!StoryJournal.IsRecorded("clean-plate-under-road")&&!state.RingExposed,"Actual exact Collector line "+line.id+" and no premature clue.");
            if(i==3){foreach(var w in Walk(-69.0f))yield return w;Check(state.conversation.ActiveLineId==null,"Actual walk-away pauses the unread line.");foreach(var w in Walk(-64.7f))yield return w;foreach(var w in Press(true))yield return w;Check(state.conversation.ActiveLineId==line.id,"Actual reapproach resumes same exact line.");}
            var scenic=state.collectorActor.GetComponent<Draft3CollectorStaging>();if(scenic!=null){double end=EditorApplication.timeSinceStartup+6;while(!scenic.CanAdvance(beat.id,line.id)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Collector scene wait");yield return .035;}}
            foreach(var w in Press(i%2==0))yield return w;
        }
        Check(ConversationProgress.IsComplete(track,beat)&&StoryJournal.IsRecorded("clean-plate-under-road")&&state.Completed&&!state.collectorActor.activeInHierarchy,"Final conversation completion records source clue and actor departs.");
        yield return .25;float moving=state.LoweringProgress;Check(moving<1&&!state.RingExposed,"Cart must physically lower before exposed ring.");
        InputSystem.QueueStateEvent(kb,new KeyboardState(Key.P));yield return .3;InputSystem.QueueStateEvent(kb,new KeyboardState());yield return .1;float paused=state.LoweringProgress;yield return .65;Check(Time.timeScale==0&&Mathf.Abs(state.LoweringProgress-paused)<.001f,"Actual pause freezes cart animation.");
        InputSystem.QueueStateEvent(kb,new KeyboardState(Key.P));yield return .3;InputSystem.QueueStateEvent(kb,new KeyboardState());yield return .15;
        yield return 2.4;Check(state.RingExposed&&!state.cart.activeInHierarchy,"Cart fully lowers and separate brass ring becomes visible.");if(strict){Check(All<RoomTransition>().Single(d=>d.sceneToLoad=="GarrisonWhiteCartRoad").RouteLocked,"Draft 3 road stays locked until the actual mandatory second wage.");}
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(StoryJournal.IsRecorded("clean-plate-under-road")&&PlayerData.HasTriggeredDiscoverableVisibility(CleanPlateScene.CompleteFlag),"Collector clue/flag survive isolated JSON.");
        SceneManager.LoadScene(Acre);yield return 1.25;state=All<CleanPlateScene>().Single();Check(state.RingExposed&&!state.collectorActor.activeInHierarchy&&!state.cart.activeInHierarchy,"Revisit restores exposed ring without replaying the original cart encounter.");
    }
    static IEnumerable<double> KingStory(bool strict=false)
    {
        Devices();if(strict){PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.RouteFlag);PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Acre);PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Glove);PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Wrapper);PlayerData.TryGrantUniqueInventoryItem(BrindleDropCaptain.DuelItem);PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Yield);PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);}PlayerData.MarkDiscoverableVisibilityTriggered("conversation:king-contract:the-employer:complete");PlayerData.MarkDiscoverableVisibilityTriggered("king-contract-signed");PlayerData.TryGrantUniqueInventoryItem(MillhandPullSwitch.AbilityItemName);yield return .45;
        var king=All<PersistentConversation>().Single(c=>c.name=="King of Donuts employer");var reward=All<KingSecondWageReveal>().Single();int coins=PlayerData.Coins;
        Place(-43.5f,2.74f);yield return .45;foreach(var w in Walk(-39.3f))yield return w;foreach(var w in Press(false))yield return w;
        Check(king.ActiveBeatId==null&&!PlayerData.HasInventoryItem(Warrant)&&!reward.coin.activeInHierarchy,"King's unrelated old contract does not grant second commission without Collector story.");
        PlayerData.MarkDiscoverableVisibilityTriggered(CleanPlateScene.CompleteFlag);yield return .35;if(strict){foreach(var w in Press(true))yield return w;Check(king.ActiveBeatId==null&&!PlayerData.HasInventoryItem(Warrant),"Strict wage refuses even with Collector flag if prior watch is absent.");PlayerData.MarkDiscoverableVisibilityTriggered(Draft3StoryRoute.Watch);yield return .2;}foreach(var w in Press(true))yield return w;
        var track=ConversationCatalog.Get("king-contract");var beat=track.beats.Single(b=>b.id=="the-second-wage");Check(beat.lines.Length==16,"Twelve source spoken lines and four prop/action beats.");
        for(int i=0;i<beat.lines.Length;i++)
        {
            var l=beat.lines[i];Check(king.ActiveBeatId==beat.id&&king.ActiveLineId==l.id&&Panel().Q<Label>("ConversationLine").text==l.text&&Panel().Q<Label>("ConversationSpeaker").text==l.speaker&&!PlayerData.HasInventoryItem(Warrant)&&!StoryJournal.IsRecorded("julian-grave-warrant")&&!reward.coin.activeInHierarchy,"Actual exact second wage line "+l.id+" before acceptance.");
            var wageStage=king.GetComponent<Draft3KingWageStaging>();if(wageStage!=null){double end=EditorApplication.timeSinceStartup+6;while(!wageStage.CanAdvance(beat.id,l.id)){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("King wage scenic wait");yield return .035;}}
            foreach(var w in Press(i%2==0))yield return w;
        }
        Check(ConversationProgress.IsComplete(track,beat)&&PlayerData.HasInventoryItem(Warrant)&&StoryJournal.IsRecorded("julian-grave-warrant"),"Actual acceptance earns unique Julian warrant and clue.");
        if(!PlayerData.HasCollectedCoinPickup(KingSecondWageReveal.PickupId))foreach(var w in Walk(-38.0f))yield return w;
        yield return .35;Check(PlayerData.HasCollectedCoinPickup(KingSecondWageReveal.PickupId)&&PlayerData.Coins==coins+7,"Actual one-time seven-crown payment.");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
        Check(PlayerData.HasInventoryItem(Warrant)&&PlayerData.HasCollectedCoinPickup(KingSecondWageReveal.PickupId)&&PlayerData.Coins==coins+7,"Warrant, coin and evidence survive isolated JSON without duplication.");if(strict)Check(Draft3StoryRoute.Enabled&&PlayerData.HasTriggeredDiscoverableVisibility(Draft3StoryRoute.Wage)&&Draft3StoryRoute.StoryBlock("GarrisonQuietAcre","GarrisonWhiteCartRoad")==""&&Draft3StoryRoute.StoryBlock("Castle3","Castle4")!="","Actual wage and durable warrant clear main story prerequisites, not the separate physical ring permit.");
    }
    static IEnumerable<double> Walk(float target){double end=EditorApplication.timeSinceStartup+12;while(Mathf.Abs(Hero().transform.position.x-target)>.25f){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Actual walk timeout "+target);Keys(Hero().transform.position.x<target?Key.D:Key.A);yield return .035;}Keys();yield return .3;Check(Mathf.Abs(Hero().transform.position.x-target)<1&&Hero().isGrounded,"Actual walk reaches "+target);}
    static IEnumerable<double> Press(bool controller){if(controller){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));yield return .25;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .22;}else{Keys(Key.E);yield return .25;Keys();yield return .22;}}
    static void Place(float x,float y){var h=Hero();var r=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);r.position=h.transform.position;r.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool v,string message){if(!v)throw new InvalidOperationException(message);Debug.Log("Clean Plate QA: "+message);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif



