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

public static class KitchenNarrativeSmokeTest
{
    const string Vestibule="HarvestKitchenVestibule",Kitchen="HarvestMotherKitchen";
    static Keyboard kb;static Gamepad pad;static IEnumerator<double> test;static double next,deadline;static int lineCount;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static PersistentConversation Npc(string id)=>All<PersistentConversation>().Single(n=>(string)typeof(PersistentConversation).GetField("conversationId",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(n)==id);
    static Label Line()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<Label>("ConversationLine");
    static bool Flag(string id)=>PlayerData.HasTriggeredDiscoverableVisibility(id);
    [MenuItem("Tools/Archive/Smoke Test Kitchen Called")]
    static void Called()=>Begin(false);
    [MenuItem("Tools/Archive/Smoke Test Kitchen Silent")]
    static void Silent()=>Begin(true);
    static void Begin(bool silent)
    {
        if(test!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=Vestibule){Debug.LogWarning("Start Kitchen Vestibule directly in Play Mode with no slot.");return;}
        lineCount=0;test=Run(silent).GetEnumerator();next=EditorApplication.timeSinceStartup+1.2;deadline=next+180;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Lost isolated kitchen test or timed out.");if(test.MoveNext()){next=EditorApplication.timeSinceStartup+test.Current;return;}Debug.Log("KITCHEN NARRATIVE SMOKE TEST PASSED: "+lineCount+" exact displayed lines, cart choice, real reciprocal door, questions threshold, return choice and JSON persistence.");}
        catch(Exception e){Debug.LogError("KITCHEN NARRATIVE SMOKE TEST FAILED: "+e+" hero="+Hero()?.transform.position);}
        Stop();EditorApplication.ExitPlaymode();
    }
    static IEnumerable<double> Run(bool silent)
    {
        kb=InputSystem.AddDevice<Keyboard>("KitchenQaKeyboard");pad=InputSystem.AddDevice<Gamepad>("KitchenQaController");
        Place(-56.7f);yield return .4;Keys(Key.E);yield return .3;Keys();yield return .4;
        Check(SceneManager.GetActiveScene().name==Vestibule&&!PlayerData.HasInventoryItem(KitchenVisitState.PassageItem),"Locked kitchen door refuses actual E");
        Place(-61.7f);yield return .4;Keys(Key.E);yield return .22;Keys();yield return .2;
        Check(Npc("kitchen-cart").ActiveBeatId==null,"No cart conversation before earned Lens");
        PlayerData.TryGrantUniqueInventoryItem(MarginLensPickup.ItemName);yield return .15;
        foreach(double w in Read("kitchen-cart",-61.7f,silent?1:0,silent?5:8,silent))yield return w;
        Check(PlayerData.HasInventoryItem(KitchenVisitState.PassageItem)&&Flag(silent?"kitchen-silent":"kitchen-called")&&!Flag(silent?"kitchen-called":"kitchen-silent"),"Real cart choice grants passage and exactly one arrival flag");
        Place(-56.7f);yield return .4;Keys(Key.E);yield return .3;Keys();yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Kitchen&&Hero().isGrounded&&Mathf.Abs(Hero().transform.position.x+79.2f)<2,"Actual passage reaches safe kitchen");
        Check(!Flag(KitchenVisitState.ReturnFlag)&&All<EnemyBase>().All(e=>!e.gameObject.activeInHierarchy),"No enemy or boss encounter; first visit does not unlock doorjamb");
        Check(ConversationProgress.NextAvailable(ConversationCatalog.Get("kitchen-egg"))==null,"Optional question locked before reunion");
        foreach(double w in Read("mother-kitchen",-73.6f,-1,37,false))yield return w;
        Check(Flag(KitchenVisitState.ReunionFlag)&&!Flag(KitchenVisitState.ReturnFlag),"Reunion complete; return beat not available on same visit");
        var stool=ConversationCatalog.Get("kitchen-stool");Check(ConversationProgress.NextAvailable(stool)==null,"Stool locked before any two questions");
        foreach(double w in Read("kitchen-egg",-77.25f,-1,4,false))yield return w;
        Check(ConversationProgress.NextAvailable(stool)==null,"One question does not unlock stool");
        foreach(double w in Read(silent?"kitchen-rabbit":"kitchen-map",silent?-65.5f:-60.5f,-1,silent?4:4,false))yield return w;
        Check(ConversationProgress.NextAvailable(stool)!=null,"Any two distinct completed questions unlock stool");
        foreach(double w in Read("kitchen-stool",-70.2f,-1,5,false))yield return w;
        Check(Flag("kitchen-window"),"Window memory saved");
        Check(ConversationProgress.NextAvailable(ConversationCatalog.Get("kitchen-tube"))==null,"Tube response unavailable before earned Bell");
        if(!silent){PlayerData.TryGrantUniqueInventoryItem(HarvestMachineControl.LivingBellItem);foreach(double w in Read("kitchen-tube",-54.2f,-1,5,false))yield return w;}
        Place(-83.84f);yield return .4;Keys(Key.E);yield return .3;Keys();yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Vestibule&&Hero().isGrounded,"Actual return door reaches vestibule safely");
        Place(-56.7f);yield return .4;Keys(Key.E);yield return .3;Keys();yield return 2.4;
        Check(SceneManager.GetActiveScene().name==Kitchen&&Flag(KitchenVisitState.ReturnFlag),"Real revisit unlocks doorjamb exchange");
        foreach(double w in Read("kitchen-doorjamb",-81.3f,silent?1:0,3,silent))yield return w;
        Check(Flag(silent?"kitchen-distance":"kitchen-tall")&&!Flag(silent?"kitchen-tall":"kitchen-distance"),"Doorjamb choice exclusive");
        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
        Check(Flag(KitchenVisitState.ReunionFlag)&&Flag("kitchen-window")&&Flag(silent?"kitchen-distance":"kitchen-tall")&&PlayerData.HasInventoryItem(KitchenVisitState.PassageItem),"Kitchen decisions and passage survive JSON roundtrip");
    }
    static IEnumerable<double> Read(string trackId,float x,int choice,int expected,bool withController)
    {
        Place(x);yield return .4;var track=ConversationCatalog.Get(trackId);var beat=ConversationProgress.NextAvailable(track);var npc=Npc(trackId);
        Check(beat!=null,"Expected new beat "+trackId);Keys(Key.E);yield return .22;Keys();yield return .12;
        int count=0;while(npc.ActiveBeatId!=null){var line=beat.lines.Single(l=>l.id==npc.ActiveLineId);Check(Line()?.text==line.text,"Exact displayed line "+trackId+"/"+line.id);count++;lineCount++;
            if(line.choices!=null&&line.choices.Length>0){Check(choice>=0,"Expected explicit choice");if(choice==1){if(withController){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));InputSystem.Update();}else Keys(Key.Tab);yield return .22;Check(npc.ActiveChoiceIndex==1,"Actual alternate choice cycles");InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Keys();yield return .12;}}
            Keys(Key.E);yield return .22;Keys();yield return .15;if(count>beat.lines.Length)throw new InvalidOperationException("Repeated line");}
        Check(count==expected&&ConversationProgress.IsComplete(track,beat),"Full beat complete: "+trackId+" ("+count+" lines)");
    }
    static void Place(float x){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,2.74f,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Kitchen QA: "+message);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;test=null;}
}
#endif
