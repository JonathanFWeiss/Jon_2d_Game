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

public static class KingContractSmokeTest
{
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;
    const string Flag="king-contract-signed",Clue="king-contract-letter";
    static readonly string[] ExpectedText={
        "A charcoal likeness of a human woman. Across the bottom, in eighteen years of different inks, a list of towns. All crossed out except this one.",
        "It’s me. I wrote you. I sent three, actually, so if you’ve got the other two you can stop looking for me.",
        "FOR THE LITTLE ONES. CUT LENGTHWAYS.",
        "That’s her G.",
        "Is it? Oh, thank God. I’ve had four other men come and look at that G.",
        "She starts at the bottom. My teacher sent mine home once with a red circle round it. Came back next morning with a circle round his.",
        "Came tied round a parcel at the East Mill. I asked the miller to hang on to the rest. I said you’d be here Tuesday. Well. A Tuesday.",
        "How do I get there?",
        "Under contract, I hope.",
        "How much?",
        "Three crowns a day. Six if there’s sorcery. Eight if I’m to be made an example of after capture.",
        "How would you collect?",
        "My mother used to do collections for the guild.",
        "Formidable woman?",
        "We got paid.",
        "Philippa, let me see that hand. Other one. The East Mill drives six bread engines along this wall. We lost it this morning. By supper the wall will be lying across the houses in Pear Street.",
        "You want the mill.",
        "I want Mistress Bess and every one of her hands home. Start with Bess. She can get an engine turning with a clothes peg.",
        "I get to speak to her first. Alone.",
        "I know a way! It’s quite safe. Most of it you can do on your bottom.",
        "You’ll stay on this wall, Philippa.",
        "Yes, sire. Which bit?",
        "He signs the contract Robin."
    };
    static readonly string[] ExpectedSpeaker={"The portrait","Pip","Parcel wrapping","Knight","Pip","Knight","Pip","Knight","King of Donuts","King of Donuts","Knight","King of Donuts","Knight","King of Donuts","Knight","King of Donuts","Knight","King of Donuts","Knight","Pip","King of Donuts","Pip","The contract"};
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static PersistentConversation King()=>GameObject.Find("King of Donuts employer")?.GetComponent<PersistentConversation>();
    static VisualElement Panel()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("ConversationPanel");
    [MenuItem("Tools/Adventure QA/Smoke Test Opening Employer")]
    static void Begin()
    {
        if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="Castle6"){Debug.LogWarning("Start Castle6 directly with no active slot.");return;}
        run=Trial().GetEnumerator();next=EditorApplication.timeSinceStartup+.7;deadline=next+145;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolated test or timed out");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("OPENING EMPLOYER SMOKE TEST PASSED");}
        catch(Exception e){Debug.LogError("OPENING EMPLOYER SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static IEnumerable<double> Trial()
    {
        kb=InputSystem.AddDevice<Keyboard>("King contract QA keyboard");pad=InputSystem.AddDevice<Gamepad>("King contract QA gamepad");yield return 1.2;
        var t=ConversationCatalog.Get("king-contract");var employer=t?.beats.SingleOrDefault(b=>b.id=="the-employer");Check(employer!=null&&t.beats[0]==employer&&employer.lines.Length==ExpectedText.Length,"Exact original employer scene loaded first with 20 spoken and three prop/stage lines");var wage=t.beats.SingleOrDefault(b=>b.id=="the-second-wage");Check(wage!=null&&wage.lines.Length==16&&ConversationProgress.NextAvailable(t)==employer,"Independent later second wage is present but unavailable on a fresh save");
        Check(King()!=null&&!PlayerData.HasTriggeredDiscoverableVisibility(Flag)&&!StoryJournal.IsRecorded(Clue),"Fresh Garrison has original employer, no contract or evidence yet");
        int coins=PlayerData.Coins;int hp=PlayerData.HP;
        foreach(var w in Walk(-39.3f))yield return w;
        Check(Panel()!=null&&Panel().style.display.value==DisplayStyle.Flex&&King().ActiveBeatId==null,"Actual walk from arrival reaches employer prompt; no forced conversation");
        foreach(var w in Press(false))yield return w;
        for(int i=0;i<ExpectedText.Length;i++){
            CheckLine(i);Check(!StoryJournal.IsRecorded(Clue)&&!PlayerData.HasTriggeredDiscoverableVisibility(Flag),"No premature contract or journal reward at line "+(i+1));
            if(i==5){
                foreach(var w in Walk(-35.6f))yield return w;
                Check(King().ActiveBeatId==null&&ConversationProgress.FirstUnread(t,employer)==5,"Actual walk-away pauses at exact unread line");
                foreach(var w in Walk(-39.3f))yield return w;foreach(var w in Press(true))yield return w;CheckLine(i);
            }
            if(i==ExpectedText.Length-1)Check(Panel().Q<Label>("ConversationFooter").text.Contains("sign")||Panel().Q<Label>("ConversationFooter").text.Contains("Sign"),"Final contract action explicitly signs");
            foreach(var w in Press(i%3==0))yield return w;
        }
        Check(ConversationProgress.IsComplete(t,employer)&&King().CompletedThisVisit&&PlayerData.HasTriggeredDiscoverableVisibility(Flag)&&StoryJournal.IsRecorded(Clue),"Actual final line signs and records the article of evidence");
        Check(PlayerData.Coins==coins&&PlayerData.HP==hp,"Narrative does not change economy or player health");
        foreach(var w in Press(false))yield return w;
        Check(King().ActiveBeatId==null&&ConversationProgress.NextAvailable(t)==null,"No repeat reward on same visit");
        var json=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(json);
        Check(StoryJournal.IsRecorded(Clue)&&ConversationProgress.IsComplete(t,employer)&&PlayerData.HasTriggeredDiscoverableVisibility(Flag),"Contract and evidence survive isolated JSON roundtrip");
        Keys(Key.J);yield return .25;Keys();yield return .25;
        var journal=UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement.Q<VisualElement>(StoryJournalOverlay.RootName);
        Check(journal!=null&&journal.Q<VisualElement>("clue-"+Clue)!=null,"Actual Field Journal displays the story clue");
        Keys(Key.J);yield return .25;Keys();yield return .25;
        foreach(var w in Walk(-45.5f))yield return w;foreach(var w in Press(false))yield return w;
        var pip=GameObject.Find("Pip the archer").GetComponent<PersistentConversation>();Check(pip.ActiveBeatId=="pip-first-letter","Existing Pip interaction remains independently reachable");
    }
    static void CheckLine(int i)
    {
        var ui=Panel();
        Check(King().ActiveBeatId=="the-employer"&&King().ActiveLineId==(i+1).ToString("D2")&&ui!=null&&ui.Q<Label>("ConversationSpeaker").text==ExpectedSpeaker[i]&&ui.Q<Label>("ConversationLine").text==ExpectedText[i],"Actual exact speaker and line "+(i+1)+" [observed "+King().ActiveLineId+" / "+ui?.Q<Label>("ConversationSpeaker")?.text+"]");
    }
    static IEnumerable<double> Walk(float x)
    {
        double until=EditorApplication.timeSinceStartup+14;
        while(Mathf.Abs(Hero().transform.position.x-x)>.25f){if(EditorApplication.timeSinceStartup>until)throw new InvalidOperationException("Actual walking timed out to "+x);Keys(Hero().transform.position.x<x?Key.D:Key.A);yield return .035;}Keys();yield return .55;Check(Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x-x)<.8f,"Actual grounded movement reached "+x);
    }
    static IEnumerable<double> Press(bool controller)
    {
        if(controller){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));yield return .22;InputSystem.QueueStateEvent(pad,new GamepadState());yield return .20;}
        else{Keys(Key.E);yield return .22;Keys();yield return .20;}
    }
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool v,string msg){if(!v)throw new InvalidOperationException(msg);Debug.Log("Employer QA: "+msg);}
    static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif

