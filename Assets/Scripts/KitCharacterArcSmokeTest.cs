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

public static class KitCharacterArcSmokeTest
{
    const string Lift="DropfieldLiftWorks",Watch="DropfieldWatchPost",Gallery="HarvestSortingGallery",Vestibule="HarvestKitchenVestibule";
    static Keyboard kb;static IEnumerator<double> run;static double next,deadline;static string test;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static KitCharacterArc Arc()=>All<KitCharacterArc>().Single();
    static VisualElement UI()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>().rootVisualElement;
    static bool Flag(string s)=>PlayerData.HasTriggeredDiscoverableVisibility(s);
    [MenuItem("Tools/Archive/Smoke Test Kit Voluntary Wait")]
    static void Wait()=>Begin(Lift,"VOLUNTARY WAIT",WaitRoute());
    [MenuItem("Tools/Archive/Smoke Test Kit Overheard Correction")]
    static void Correction()=>Begin(Gallery,"OVERHEARD CORRECTION",CorrectionRoute());
    [MenuItem("Tools/Archive/Smoke Test Kit Correction Expiry")]
    static void Expiry()=>Begin(Gallery,"CORRECTION EXPIRY",ExpiryRoute());
    static void Begin(string scene,string label,IEnumerable<double> routine){if(run!=null||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=scene){Debug.LogWarning("Start "+scene+" directly in Play Mode without an active slot.");return;}test=label;run=routine.GetEnumerator();next=EditorApplication.timeSinceStartup+.6;deadline=next+180;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    static void Tick(){if(EditorApplication.timeSinceStartup<next)return;try{if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new Exception("Lost isolated fixture or timed out");if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Debug.Log("KIT ARC "+test+" SMOKE TEST PASSED");}catch(Exception ex){Debug.LogError("KIT ARC "+test+" SMOKE TEST FAILED: "+ex+" hero="+Hero()?.transform.position);}Stop();EditorApplication.ExitPlaymode();}
    static void Devices(){kb=InputSystem.AddDevice<Keyboard>("Kit QA keyboard");}
    static IEnumerable<double> WaitRoute()
    {
        Devices();Isolate();Place(-79.2f,2.74f);yield return .45;foreach(var w in Move(-95.6f,2.74f,false))yield return w;var a=Arc();Check(!a.Ready&&!a.actors.activeInHierarchy,"Kit absent from safe alcove before royal victory");foreach(var w in Press())yield return w;Check(!Flag(KitCharacterArc.RequestedFlag)&&!Flag(KitCharacterArc.WaitedFlag),"Actual interaction cannot grant early wait");
        PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName);yield return .35;Check(a.Ready&&a.actors.activeInHierarchy&&a.dialogue.activeInHierarchy,"Kit appears after earned Second Wind");var npc=a.dialogue.GetComponent<PersistentConversation>();var beat=ConversationCatalog.Get(KitCharacterArc.WaitTrack).beats[0];foreach(var w in Press())yield return w;int count=0;
        foreach(var line in beat.lines){CheckLine(npc,line);count++;if(line.id=="04"){foreach(var w in Move(-88.2f,2.74f,false))yield return w;Check(npc.ActiveBeatId==null&&!a.Requested,"Actual walk away pauses unpaid dialogue");foreach(var w in Move(-95.6f,2.74f,false))yield return w;foreach(var w in Press())yield return w;CheckLine(npc,line);}foreach(var w in Press())yield return w;}
        Check(count==7&&a.Requested&&!a.Waited&&!a.dialogue.activeInHierarchy,"All seven exact lines finish request but cannot grant Waited");foreach(var w in Move(-92.2f,2.74f,false))yield return w;yield return .2;Check(a.StandingOnMark&&a.WaitProgress>0&&a.WaitProgress<.8f&&!a.Waited,"Actual stationary hero on square begins voluntary waiting");foreach(var w in Move(-88.2f,2.74f,false))yield return w;float paused=a.WaitProgress;yield return 4;Check(!a.StandingOnMark&&!a.Waited&&Mathf.Abs(a.WaitProgress-paused)<.02f,"Leaving the square physically pauses the work, even after enough time passes");foreach(var w in Move(-92.2f,2.74f,false))yield return w;yield return 3;Check(a.Waited&&a.WaitProgress>.99f&&Flag(KitCharacterArc.RequestedFlag),"Actual return and patient wait complete the other strap");
        foreach(var w in Move(-83.84f,2.74f,false))yield return w;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Watch&&Hero().isGrounded,"Actual Lift Works return remains safe");Isolate();Place(-57f,2.74f);yield return .35;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Lift&&Hero().isGrounded&&!Arc().Ready&&!Arc().actors.activeInHierarchy,"Actual revisit preserves wait and does not replay Kit dialogue");var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(Flag(KitCharacterArc.WaitedFlag)&&Flag(KitCharacterArc.RequestedFlag),"Requested and Waited persist independently in JSON");
    }
    static IEnumerable<double> CorrectionRoute()
    {
        Devices();Isolate();Place(3.6f,30.74f);yield return .45;foreach(var w in Move(8f,32.74f,true))yield return w;foreach(var w in Move(13.8f,34.74f,true))yield return w;var a=Arc();Check(!a.Ready&&!a.actors.activeInHierarchy,"Above-gallery scene absent before real wait and register");PlayerData.TryGrantUniqueInventoryItem("FreightWatchKey");yield return .35;Check(!a.Ready&&!a.dialogue.activeInHierarchy,"Actual earlier register alone cannot grant correction");PlayerData.MarkDiscoverableVisibilityTriggered(KitCharacterArc.WaitedFlag);yield return .45;Check(a.Ready&&a.actors.activeInHierarchy&&a.dialogue.activeInHierarchy,"Prior tested Waited plus Thirteen enables optional gallery dialogue");var npc=a.dialogue.GetComponent<PersistentConversation>();var beat=ConversationCatalog.Get(KitCharacterArc.CorrectionTrack).beats[0];int count=0;
        foreach(var line in beat.lines){CheckLine(npc,line);count++;if(line.id=="04"){foreach(var w in Move(8f,32.74f,false))yield return w;Check(npc.ActiveBeatId==null&&!a.Ninth,"Actual walk away pauses overheard correction without granting Ninth");foreach(var w in Move(13.8f,34.74f,true))yield return w;yield return .3;CheckLine(npc,line);}foreach(var w in Press())yield return w;}
        Check(count==7&&a.Ninth&&!a.actors.activeInHierarchy,"Seven exact overheard lines grant Ninth; no automatic skip");
        // Prior earned letter-choice history is a separate fixture; its callback is real dialogue.
        Place(29f,22.74f);yield return .45;foreach(var w in Press())yield return w;yield return 2.3;Check(SceneManager.GetActiveScene().name==Vestibule&&Hero().isGrounded,"Actual kitchen vestibule entrance remains safe");Isolate();PlayerData.MarkDiscoverableVisibilityTriggered("conversation:brindle-letter:brindle-fourth-place:complete");PlayerData.MarkDiscoverableVisibilityTriggered("conversation:brindle-letter:brindle-letter-home:complete");PlayerData.MarkDiscoverableVisibilityTriggered("brindle-letter-seat");PlayerData.MarkDiscoverableVisibilityTriggered("brindle-letter-sent");Place(-67.2f,2.74f);yield return .4;foreach(var w in Press())yield return w;var br=All<PersistentConversation>().Single(x=>x.name=="Captain Brindle");var post=ConversationCatalog.Get("brindle-letter").beats.Single(b=>b.id=="brindle-post");bool heard=false;int lines=0;
        while(br.ActiveBeatId!=null&&lines<12){var l=post.lines.Single(x=>x.id==br.ActiveLineId);CheckLine(br,l);if(l.id=="08")heard=true;Check(l.id!="07","Waited suppresses the ordinary refusal line");lines++;foreach(var w in Press())yield return w;}
        Check(heard&&Flag("brindle-witness")&&Flag(KitCharacterArc.NinthFlag),"Actual earned Waited changes Brindle's Post reply and witness flag; Ninth persists");var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);Check(Flag(KitCharacterArc.WaitedFlag)&&Flag(KitCharacterArc.NinthFlag)&&Flag("brindle-witness"),"Actual optional character outcomes survive JSON");
    }
    static IEnumerable<double> ExpiryRoute(){Devices();Isolate();PlayerData.TryGrantUniqueInventoryItem("FreightWatchKey");PlayerData.MarkDiscoverableVisibilityTriggered(KitCharacterArc.WaitedFlag);PlayerData.MarkDiscoverableVisibilityTriggered("kitchen-handle-pulled");Place(14.2f,34.74f);yield return .5;foreach(var w in Press())yield return w;Check(!Arc().Ready&&!Arc().actors.activeInHierarchy&&!Arc().dialogue.activeInHierarchy&&!Flag(KitCharacterArc.NinthFlag),"After real handle commitment the optional correction expires without a story grant");}
    static void CheckLine(PersistentConversation npc,ConversationLine l){Check(npc.ActiveLineId==l.id&&UI().Q<Label>("ConversationSpeaker")?.text==l.speaker&&UI().Q<Label>("ConversationLine")?.text==l.text,"Exact presented "+l.id+" | "+l.speaker+": "+l.text);}
    static IEnumerable<double> Move(float x,float y,bool jump){var start=Hero().transform.position;double end=EditorApplication.timeSinceStartup+12;bool started=false;while(Mathf.Abs(Hero().transform.position.x-x)>.25f||(jump&&!started)){if(EditorApplication.timeSinceStartup>end)throw new Exception("Movement timeout "+x);var dir=Hero().transform.position.x<x?Key.D:Key.A;Keys(jump?new[]{dir,Key.Space}:new[]{dir});started=true;yield return .035;}Keys();yield return Mathf.Abs(start.y-y)>7?2.3:.85;var p=Hero().transform.position;Check(Mathf.Abs(p.x-x)<1&&Mathf.Abs(p.y-y)<.9f&&Hero().isGrounded,"Actual grounded movement "+p);}
    static IEnumerable<double> Press(){Keys(Key.E);yield return .22;Keys();yield return .2;}
    static void Isolate(){foreach(var z in All<EncounterActivationZone>())z.gameObject.SetActive(false);foreach(var e in All<EnemyBase>())e.gameObject.SetActive(false);}
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Check(bool v,string label){if(!v)throw new Exception(label);Debug.Log("Kit arc QA: "+label);}
    static void OnPlay(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;run=null;}
}
#endif
