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

public static class ExportYardSmokeTest
{
    const string High="ExportHighChain",Yard="ExportYard",Court="ArchiveQuillCourt";
    static readonly string[] Endings={"ExportEndingSchool","ExportEndingWatch","ExportEndingGranaries"};
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> run;static double next,deadline;static int selected;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static RoomTransition Door(string name)=>All<RoomTransition>().Single(d=>d.sceneToLoad==name);
    static ExportYardDecision Decision()=>All<ExportYardDecision>().Single();
    static bool Flag(string name)=>PlayerData.HasTriggeredDiscoverableVisibility(name);
    static UIDocument Doc()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>();
    [MenuItem("Tools/Archive/Smoke Test Yard Break Drive")]
    static void Break()=>Begin(0);
    [MenuItem("Tools/Archive/Smoke Test Yard Take Watch")]
    static void Watch()=>Begin(1);
    [MenuItem("Tools/Archive/Smoke Test Yard Open Granaries")]
    static void Granaries()=>Begin(2);
    static void Begin(int ending){if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=High){Debug.LogWarning("Start ExportHighChain directly with no active save slot.");return;}selected=ending;run=Routine(ending).GetEnumerator();next=EditorApplication.timeSinceStartup+1;deadline=next+200;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolated slot or timed out");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("EXPORT YARD SMOKE TEST PASSED ending "+selected);}catch(Exception e){Debug.LogError("EXPORT YARD SMOKE TEST FAILED ending "+selected+": "+e+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static IEnumerable<double> Routine(int ending)
    {
        kb=InputSystem.AddDevice<Keyboard>("YardQaKeyboard");pad=InputSystem.AddDevice<Gamepad>("YardQaController");foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);
        Place(29,32.74f);yield return .5;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==High&&Door(Yard).GetComponent<RoomDoorVisual>().RenderedLocked,"Yard door actually denies E before forty safe");
        foreach(var id in new[]{ExportRescueBank.BankOneItem,ExportRescueBank.BankTwoItem,ExportRescueBank.BankThreeItem})PlayerData.TryGrantUniqueInventoryItem(id);yield return .2;foreach(var w in Press())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Yard&&Hero().isGrounded&&ExportRescueBank.SecuredTotal==40,"Actual earned yard arrival");
        Place(-46.5f,2.74f);yield return .4;foreach(var w in Press())yield return w;Check(ExportYardDecision.CommittedChoice<0&&Decision().PendingChoice<0,"Cannot preview before Mother");
        foreach(var w in Talk("Mother","yard-arrival"))yield return w;Check(ExportYardDecision.YardReady,"Six exact reunion/decision lines authorize inspection");
        Place(-31.5f,2.74f);yield return .35;foreach(var w in Press())yield return w;Check(Decision().PendingChoice<0&&Doc().rootVisualElement.Q<Label>("YardDecisionBody").text.Contains("Visit Quill"),"Third choice locked and gives actionable Quill hint");
        Place(-46.5f,2.74f);yield return .3;foreach(var w in Press())yield return w;Check(Decision().PendingChoice==0&&ExportYardDecision.CommittedChoice<0&&Doc().rootVisualElement.Q<Label>("YardDecisionBody").text.Contains("distant schools"),"Actual first E previews A and does not commit");
        foreach(var w in Walk(-39))yield return w;Check(Decision().PendingChoice<0,"Actual walking away cancels preview");foreach(var w in Press())yield return w;Check(Decision().PendingChoice==1&&ExportYardDecision.CommittedChoice<0&&Doc().rootVisualElement.Q<Label>("YardDecisionBody").text.Contains("Brindle resigns"),"Actual first E previews B and does not commit");
        if(ending==2)
        {
            Place(-73.5f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Court&&Hero().isGrounded,"Actual earned Quill service stair, safe arrival");
            // Earlier three exchanges were independently tested; fixture represents a prior read, not a skip for players.
            foreach(var b in ConversationCatalog.Get("quill-correspondence").beats.Take(3))PlayerData.MarkDiscoverableVisibilityTriggered("conversation:quill-correspondence:"+b.id+":complete");PlayerData.TryGrantUniqueInventoryItem(MarginLensPickup.ItemName);StoryJournal.Record("mill-seed-ledger");yield return .25;
            foreach(var w in Talk("Professor Quill","quill-correspondence"))yield return w;Check(ExportYardDecision.QuillPlanReady,"Actual six seed-ledger lines earn Quill's plan");
            Place(-58.7f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Yard&&Hero().isGrounded,"Actual reciprocal Quill service stair");
            Place(-31.5f,2.74f);yield return .35;foreach(var w in Press())yield return w;Check(Decision().PendingChoice<0&&Doc().rootVisualElement.Q<Label>("YardDecisionBody").text.Contains("Bring the plan"),"Plan alone cannot unlock third choice");
            foreach(var w in Talk("King of Donuts","yard-joint-watch"))yield return w;Check(ExportYardDecision.JointWatch&&Decision().whistleProp.activeSelf,"Actual King conversation earns Joint Watch and reveals whistle");
        }
        float dest=new[]{-46.5f,-39,-31.5f}[ending];if(Decision().PendingChoice!=ending){Place(dest,2.74f);yield return .4;foreach(var w in Press())yield return w;}
        Check(Decision().PendingChoice==ending&&ExportYardDecision.CommittedChoice<0,"Chosen option has preview only");if(ending==2){var action=InputSystem.actions.FindAction("Interact");Debug.Log("Yard controller input controls: "+string.Join(",",action.controls.Select(c=>c.path)));action.Disable();action.Enable();yield return .25;InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.North));yield return .35;Debug.Log("Yard North pressed="+pad.buttonNorth.isPressed+" interact="+action.IsPressed());InputSystem.QueueStateEvent(pad,new GamepadState());yield return .25;}else foreach(var w in Press())yield return w;
        Check(ExportYardDecision.CommittedChoice==ending&&ExportYardDecision.Items.Count(PlayerData.HasInventoryItem)==1&&Flag("yard-decision-committed"),"Second actual input commits exactly one ending");
        Place(new[]{-46.5f,-39,-31.5f}[(ending+1)%3],2.74f);yield return .3;foreach(var w in Press())yield return w;foreach(var w in Press())yield return w;Check(ExportYardDecision.CommittedChoice==ending&&ExportYardDecision.Items.Count(PlayerData.HasInventoryItem)==1,"Cannot change a committed ending");
        Place(-22+8*((ending+1)%3),2.74f);yield return .4;foreach(var w in Press())yield return w;Check(SceneManager.GetActiveScene().name==Yard&&Door(Endings[(ending+1)%3]).GetComponent<RoomDoorVisual>().RenderedLocked,"Actual other outcome doorway remains locked");
        Place(-22+8*ending,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Endings[ending]&&Hero().isGrounded,"Actual selected epilogue doorway and safe arrival");
        if(ending==0)
        {
            foreach(var w in Talk("Mother","yard-break-drive"))yield return w;foreach(var w in Talk("School teacher - slate","ending-school"))yield return w;foreach(var w in Talk("Agnes","ending-agnes"))yield return w;
            for(int i=1;i<=5;i++){foreach(var w in Walk(-46+5.5f*(i-1)))yield return w;Check(Flag("ending-family-"+i),"Actual walking counts family "+i);}
        }
        else if(ending==1)
        {
            foreach(var w in Talk("Mother","yard-watch-order"))yield return w;Place(-60,2.74f);yield return .3;foreach(var w in Press())yield return w;Check(Flag("watch-order-signed"),"Actual input signs the order");foreach(var w in Talk("Young Soldier","ending-roof"))yield return w;
        }
        else
        {
            foreach(var w in Talk("King of Donuts","yard-granary-order"))yield return w;for(int i=0;i<3;i++){foreach(var w in Walk(-60+6*i))yield return w;foreach(var w in Press())yield return w;Check(Flag(i==2?"granary-pumps-held":"granary-pump-"+(i+1)),"Actual E takes pump shift "+(i+1));}foreach(var w in Talk("Professor Quill","ending-quill"))yield return w;
        }
        var finale=All<ExportEndingAction>().Single(a=>a.finale);Check(finale.Ready&&!finale.Done&&!PlayerData.HasInventoryItem(ExportEndingAction.MainStoryComplete),"Outcome actions prepared completion, not already granted");Place(finale.transform.position.x,2.74f);yield return .3;foreach(var w in Press())yield return w;
        Check(finale.Done&&PlayerData.HasInventoryItem(ExportEndingAction.MainStoryComplete)&&Doc().rootVisualElement.Q<VisualElement>("BreakfastWarEndingCard")?.style.display.value==DisplayStyle.Flex,"Actual final action grants completed story and shows ending card");foreach(var w in Press())yield return w;Check(Doc().rootVisualElement.Q<VisualElement>("BreakfastWarEndingCard").style.display.value==DisplayStyle.None,"Ending card closes without erasing progress");
        Place(-83.84f,2.74f);yield return .4;foreach(var w in Press())yield return w;yield return 2.4;Check(SceneManager.GetActiveScene().name==Yard&&Hero().isGrounded&&ExportYardDecision.CommittedChoice==ending,"Actual return to yard keeps ending and exploration open");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(ExportYardDecision.CommittedChoice==ending&&ExportYardDecision.Items.Count(PlayerData.HasInventoryItem)==1&&PlayerData.HasInventoryItem(ExportEndingAction.MainStoryComplete)&&ExportRescueBank.SecuredTotal==40,"Ending, exclusive decision and 40 rescues persist in isolated JSON");
    }
    static IEnumerable<double> Talk(string name,string id)
    {
        var npc=All<PersistentConversation>().Single(n=>n.name==name);var track=ConversationCatalog.Get(id);var beat=ConversationProgress.NextAvailable(track);Check(beat!=null,"Available exact dialogue track "+id);Place(npc.transform.position.x,2.74f);yield return .35;foreach(var w in Press())yield return w;int count=0;
        while(npc.ActiveBeatId!=null){var line=beat.lines.Single(l=>l.id==npc.ActiveLineId);Check(Doc().rootVisualElement.Q<Label>("ConversationLine")?.text==line.text,"Exact presented "+id+" / "+line.id);count++;foreach(var w in Press())yield return w;}
        Check(count==beat.lines.Length&&ConversationProgress.IsComplete(track,beat),"Full actual exchange "+id+" ("+count+" lines)");
    }
    static IEnumerable<double> Walk(float x)
    {
        double end=EditorApplication.timeSinceStartup+12;float y=Hero().transform.position.y;
        while(true)
        {
            while(Mathf.Abs(Hero().transform.position.x-x)>.28f)
            {if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Walk timed out toward "+x+", actual="+Hero().transform.position);Keys(Hero().transform.position.x<x?Key.D:Key.A);InputSystem.Update();yield return .008;}
            Keys();InputSystem.Update();yield return .2;
            var p=Hero().transform.position;
            if(Mathf.Abs(p.x-x)<.8f&&Hero().isGrounded)break;
            Check(Hero().isGrounded&&Mathf.Abs(p.y-y)<.85f&&Mathf.Abs(p.x-x)<2.5f&&EditorApplication.timeSinceStartup<end,"Same original grounded shelf during actual small directional correction toward "+x);
        }
        Check(Mathf.Abs(Hero().transform.position.x-x)<.8f&&Hero().isGrounded,"Actual walking reached "+x);
    }
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .15;}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));private static void Check(bool ok,string text){if(!ok)throw new InvalidOperationException(text);Debug.Log("Yard QA: "+text);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;run=null;}
}
#endif
