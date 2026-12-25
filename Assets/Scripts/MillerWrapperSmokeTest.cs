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

public static class MillerWrapperSmokeTest
{
    const string Contract="king-contract-signed",Clue="miller-wrapper-packing";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;
    static readonly string[] Expected={"Robin gives her the wrapper. She turns it over without looking at the handwriting.","Two holes, finger apart. Packing house spikes the orders on a fork. I used to sharpen it.","What's in there?","Bricked up. Gran did it herself. Look at that course. Straight as a die.","Took a brick out once. Man on the other side put it back.","Bess wipes the glove with the hem of her apron.","Bring that back when you're done. It's my good hand."};
    static readonly string[] Speakers={"The wrapper","Miller","Robin","Miller","Miller","The glove","Miller"};
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static GameObject MillerObject()=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Single(g=>g.name=="Miller after the First Stack").gameObject;
    static PersistentConversation Miller()=>MillerObject().GetComponent<PersistentConversation>();
    static VisualElement Panel()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("ConversationPanel");
    [MenuItem("Tools/Adventure QA/Smoke Test Miller Wrapper")]
    static void Begin()
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="Castle3"){Debug.LogWarning("Start Castle3 directly with no active slot.");return;}
        run=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+.7;deadline=next+150;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolation or timed out");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("MILLER WRAPPER SMOKE TEST PASSED");}
        catch(Exception e){Debug.LogError("MILLER WRAPPER SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static IEnumerable<double> Trial()
    {
        kb=InputSystem.AddDevice<Keyboard>("Miller wrapper QA keyboard");pad=InputSystem.AddDevice<Gamepad>("Miller wrapper QA controller");yield return 1.2;
        var track=ConversationCatalog.Get("miller-equipment");
        Check(track!=null&&track.beats.Length==2&&track.beats[0].id=="miller-millhand"&&track.beats[0].lines.Length==6&&track.beats[1].id=="miller-wrapper"&&track.beats[1].lines.Length==Expected.Length,"Old six-line equipment beat and exact new wrapper beat retained");
        Check(!MillerObject().activeInHierarchy&&!StoryJournal.IsRecorded(Clue)&&!PlayerData.HasTriggeredDiscoverableVisibility(Contract),"Fresh game has no contract, clue or visible miller");
        // Explicit encounter fixture only; the First Stack itself has separate real sword coverage.
        Place(-40,3);yield return 1.3;var boss=UnityEngine.Object.FindAnyObjectByType<BossBase>();Check(boss!=null,"Actual First Stack begins");boss.TakeDamage(boss.hp+1);yield return 1.2;
        Check(MillerObject().activeInHierarchy,"Victory reveals the real miller");
        Place(-34.3f,2.75f);yield return .7;
        foreach(var w in Press(false))yield return w;
        for(int i=0;i<track.beats[0].lines.Length;i++){Check(Miller().ActiveBeatId=="miller-millhand"&&Miller().ActiveLineId==track.beats[0].lines[i].id,"Original equipment line "+(i+1));foreach(var w in Press(i%2==0))yield return w;}
        Check(ConversationProgress.IsComplete(track,track.beats[0])&&PlayerData.GetInventoryItemCount(MillhandPullSwitch.AbilityItemName)==1&&Miller().CompletedThisVisit,"Ordinary progression still grants exactly one Millhand");
        Check(ConversationProgress.NextAvailable(track)==null,"Without signed contract wrapper beat is not available");
        foreach(var w in Press(false))yield return w;
        Check(Miller().ActiveBeatId==null&&!StoryJournal.IsRecorded(Clue),"No accidental story grant or same-visit replay");
        // Represent the independently verified King contract in an isolated fixture.
        PlayerData.MarkDiscoverableVisibilityTriggered(Contract);yield return .4;
        Check(ConversationProgress.NextAvailable(track)==track.beats[1]&&Panel().Q<Label>("ConversationFooter").text.Contains("continue"),"Explicit signed-contract follow-up is available during same visit");
        // This dialogue fixture isolates unrelated First Stack loot; the separate progression test covers real loot.
        foreach(var pickup in UnityEngine.Object.FindObjectsByType<CoinPickup>(FindObjectsInactive.Include,FindObjectsSortMode.None))pickup.gameObject.SetActive(false);
        foreach(var pickup in UnityEngine.Object.FindObjectsByType<TouchForCoin>(FindObjectsInactive.Include,FindObjectsSortMode.None))pickup.maxTouches=0;
        int hp=PlayerData.HP,coins=PlayerData.Coins;
        foreach(var w in Press(true))yield return w;
        for(int i=0;i<Expected.Length;i++){
            Line(i);Check(!StoryJournal.IsRecorded(Clue),"No early clue at line "+(i+1));
            if(i==0)Check(Panel().Q<Label>("ConversationFooter").text.Contains("show the wrapper"),"Handoff requires explicit wrapper action");
            if(i==3){
                foreach(var w in Walk(-38.1f))yield return w;
                Check(Miller().ActiveBeatId==null&&ConversationProgress.FirstUnread(track,track.beats[1])==i,"Walk away preserves exact unread line (active="+Miller().ActiveBeatId+", unread="+ConversationProgress.FirstUnread(track,track.beats[1])+")");
                foreach(var w in Walk(-34.3f))yield return w;foreach(var w in Press(false))yield return w;Line(i);
            }
            foreach(var w in Press(i%2==1))yield return w;
        }
        Check(StoryJournal.IsRecorded(Clue)&&ConversationProgress.IsComplete(track,track.beats[1])&&PlayerData.GetInventoryItemCount(MillhandPullSwitch.AbilityItemName)==1&&PlayerData.HP==hp&&PlayerData.Coins==coins,"Completion records evidence, does not duplicate glove or alter health/coins");
        foreach(var w in Press(false))yield return w;Check(Miller().ActiveBeatId==null&&ConversationProgress.NextAvailable(track)==null,"Repeated interaction gives no duplicate reward");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
        Check(StoryJournal.IsRecorded(Clue)&&ConversationProgress.IsComplete(track,track.beats[1]),"Clue and both beat completions survive isolated JSON");
        Keys(Key.J);yield return .3;Keys();yield return .25;
        var journal=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<VisualElement>(StoryJournalOverlay.RootName);
        Check(journal!=null&&journal.Q<VisualElement>("clue-"+Clue)!=null,"Actual Field Journal displays the packing-house evidence");
        Keys(Key.J);yield return .3;Keys();yield return .2;
    }
    static void Line(int i)
    {
        var ui=Panel();Check(Miller().ActiveBeatId=="miller-wrapper"&&Miller().ActiveLineId==(i+1).ToString("D2")&&ui!=null&&ui.Q<Label>("ConversationSpeaker").text==Speakers[i]&&ui.Q<Label>("ConversationLine").text==Expected[i],"Exact wrapper line "+(i+1)+" / "+Miller().ActiveLineId);
    }
    static IEnumerable<double> Walk(float x)
    {
        double until=EditorApplication.timeSinceStartup+9;
        while(Mathf.Abs(Hero().transform.position.x-x)>.25f){if(EditorApplication.timeSinceStartup>until)throw new InvalidOperationException("Actual walking timed out to "+x);Keys(Hero().transform.position.x<x?Key.D:Key.A);yield return .035;}
        Keys();yield return .5;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-x)<.8f,"Actual grounded movement reached "+x);
    }
    static void Place(float x,float y){var p=Hero();p.transform.position=new Vector3(x,y,0);var b=p.GetComponent<Rigidbody2D>();b.position=p.transform.position;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerable<double> Press(bool controller)
    {
        if(controller){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));yield return .25;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .22;}
        else{Keys(Key.E);yield return .25;Keys();yield return .22;}
    }
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool v,string msg){if(!v)throw new InvalidOperationException(msg);Debug.Log("Miller wrapper QA: "+msg);}
    static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
