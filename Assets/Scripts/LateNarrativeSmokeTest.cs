#if UNITY_EDITOR
using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class LateNarrativeSmokeTest
{
    const string Vestibule="HarvestKitchenVestibule",Personnel="HarvestPersonnelOffice",Gallery="HarvestSortingGallery",Court="ArchiveQuillCourt";
    static string sceneId,trackId;static string[] expected;static int visit,step,lineCount,choice;static bool running;
    static Keyboard kb;static Gamepad pad;static double next,deadline;
    static float npcX,awayX;
    static T[] All<T>()where T:Component=>SceneManager.GetActiveScene().GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
    static PersistentConversation Npc()=>All<PersistentConversation>().Single(n=>(string)typeof(PersistentConversation).GetField("conversationId",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).GetValue(n)==trackId);
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static ConversationTrack Track()=>ConversationCatalog.Get(trackId);
    static Label Line()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<Label>("ConversationLine");
    static Label Footer()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<Label>("ConversationFooter");
    [MenuItem("Tools/Archive/Smoke Test Brindle Seat Choice")]
    static void Seat()=>Begin(Vestibule,"brindle-letter",new[]{"brindle-fourth-place","brindle-letter-home","brindle-post"},0,-67.2f,-78);
    [MenuItem("Tools/Archive/Smoke Test Brindle Truth Choice")]
    static void Truth()=>Begin(Vestibule,"brindle-letter",new[]{"brindle-fourth-place","brindle-letter-home","brindle-post"},1,-67.2f,-78);
    [MenuItem("Tools/Archive/Smoke Test Len Return Visits")]
    static void Len()=>Begin(Personnel,"len-sorting",new[]{"len-personnel","len-paired-articles","len-return-to-sender","len-bell-rescue","len-pulse","len-seven","len-different-question"},-1,-67.5f,-78);
    [MenuItem("Tools/Archive/Smoke Test Quill Third Draft")]
    static void Quill()=>Begin(Court,"quill-correspondence",new[]{"quill-city-of-footnotes","quill-census","quill-errata","quill-seed-ledger"},-1,-67.5f,-78);
    static void Begin(string scene,string track,string[] beats,int select,float pos,float away)
    {
        if(running||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=scene){Debug.LogWarning("Open "+scene+" directly in Play Mode without an active save slot.");return;}
        sceneId=scene;trackId=track;expected=beats;choice=select;npcX=pos;awayX=away;visit=step=lineCount=0;running=true;next=EditorApplication.timeSinceStartup+1.3;deadline=next+160;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static void Tick()
    {
        double now=EditorApplication.timeSinceStartup;if(now<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||now>deadline)throw new InvalidOperationException("Lost isolated dialogue fixture or timed out.");
            switch(step)
            {
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("LateDialogueKeyboard");pad=InputSystem.AddDevice<Gamepad>("LateDialogueController");
                    Check(Track()!=null&&Track().beats.Length==expected.Length,"Runtime track loaded: "+trackId);
                    if(sceneId==Vestibule)PlayerData.TryGrantUniqueInventoryItem(HarvestMachineControl.FreightWatchKey);
                    Place(npcX,2.74f);Advance(.5);break;
                case 1:
                    Check(ConversationProgress.NextAvailable(Track())?.id==expected[visit],"Only expected beat available: "+expected[visit]);
                    Keys(Key.E);Advance(.22);break;
                case 2:
                    Keys();Check(Npc().ActiveBeatId==expected[visit]&&Npc().ActiveLineId!=null&&!string.IsNullOrEmpty(Line()?.text),"Actual interact opens expected beat "+expected[visit]);
                    if(visit==0){Keys(Key.E);step=3;next=now+.22;break;}
                    step=8;next=now+.15;break;
                case 3:
                    Keys();Check(Npc().ActiveLineId=="02","First read line advanced");Place(awayX,2.74f);Advance(.35);break;
                case 4:
                    Check(Npc().ActiveBeatId==null,"Walk away pauses dialogue without consumption");Place(npcX,2.74f);Advance(.35);break;
                case 5:Keys(Key.E);Advance(.22);break;
                case 6:
                    Keys();Check(Npc().ActiveLineId=="02","Actual E resumes exact unread line");step=8;next=now+.15;break;
                case 8:
                    if(Npc().ActiveBeatId==null){step=14;next=now+.08;break;}
                    var beat=Track().beats.Single(b=>b.id==Npc().ActiveBeatId);var line=beat.lines.Single(l=>l.id==Npc().ActiveLineId);
                    Check(Line().text==line.text,"Exact authored line "+beat.id+"/"+line.id);
                    lineCount++;
                    if(line.choices!=null&&line.choices.Length>0)
                    {
                        Check(sceneId==Vestibule&&choice>=0&&Footer().text.Contains("Tab / LB: choose"),"Visible two-option postscript choice");
                        if(choice==1){InputSystem.QueueStateEvent(pad,new GamepadState().WithButton(GamepadButton.LeftShoulder));InputSystem.Update();step=9;next=now+.22;break;}
                        Keys(Key.Tab);step=10;next=now+.22;break;
                    }
                    if(sceneId==Vestibule&&visit==2&&line.requiredFlag!=null)
                        Check(line.requiredFlag==(choice==1?"brindle-letter-truth":"brindle-letter-seat"),"Later reply matches only the chosen postscript");
                    Keys(Key.E);step=12;next=now+.22;break;
                case 9:
                    Check(Npc().ActiveChoiceIndex==1&&Footer().text.Contains("> I’m frightened."),"Actual controller bumper selects alternate response: selected="+Npc().ActiveChoiceIndex+" footer="+Footer().text);
                    InputSystem.QueueStateEvent(pad,new GamepadState());InputSystem.Update();Keys(Key.E);step=12;next=now+.22;break;
                case 10:
                    Keys();Check(Npc().ActiveChoiceIndex==1,"Actual keyboard Tab selects alternate response");step=11;next=now+.22;break;
                case 11:Keys(Key.Tab);step=13;next=now+.22;break;
                case 13:Keys();Check(Npc().ActiveChoiceIndex==0,"Second actual Tab returns to seat choice");step=19;next=now+.18;break;
                case 19:Keys(Key.E);step=12;next=now+.22;break;
                case 12:
                    Keys();
                    if(sceneId==Vestibule&&visit==1&&PlayerData.HasTriggeredDiscoverableVisibility("brindle-letter-truth"))
                        Check(!PlayerData.HasTriggeredDiscoverableVisibility("brindle-letter-seat"),"Truth response excludes Seat");
                    step=8;next=now+.15;break;
                case 14:
                    var completed=Track().beats.Single(b=>b.id==expected[visit]);
                    Check(ConversationProgress.IsComplete(Track(),completed)&&Npc().CompletedThisVisit,"Full beat completes only once: "+completed.id);
                    Keys(Key.E);Advance(.22);break;
                case 15:
                    Keys();Check(Npc().ActiveBeatId==null,"Cannot spam next beat in the same visit");
                    if(sceneId==Vestibule&&visit==1)Check(PlayerData.HasTriggeredDiscoverableVisibility(choice==1?"brindle-letter-truth":"brindle-letter-seat")&&!PlayerData.HasTriggeredDiscoverableVisibility(choice==1?"brindle-letter-seat":"brindle-letter-truth"),"Exactly one postscript persists");
                    if(sceneId==Personnel&&visit==2){Check(PlayerData.HasTriggeredDiscoverableVisibility("len-red-lace"),"Red lace arc completes before rescue");PlayerData.TryGrantUniqueInventoryItem(HarvestMachineControl.LivingBellItem);}
                    if(sceneId==Court&&visit==0){PlayerData.TryGrantUniqueInventoryItem(MarginLensPickup.ItemName);StoryJournal.Record(MarginLensReveal.CensusClue);}
                    if(sceneId==Court&&visit==2)StoryJournal.Record("mill-seed-ledger");
                    if(++visit>=expected.Length)
                    {
                        if(sceneId==Vestibule)Check(PlayerData.HasTriggeredDiscoverableVisibility("brindle-witness"),"Signed witness consequence earned");
                        if(sceneId==Personnel)Check(PlayerData.HasTriggeredDiscoverableVisibility("len-red-lace")&&All<InventoryConditionalObject>().Single().target.activeInHierarchy,"Rescued worker remains visibly present");
                        var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.ApplySaveData(save);
                        Check(Track().beats.All(b=>ConversationProgress.IsComplete(Track(),b)),"All completed beats survive JSON");
                        Debug.Log("LATE NARRATIVE SMOKE TEST PASSED: "+trackId+", choice="+choice+", "+lineCount+" exact presented lines, per-visit gating, pause/resume, persisted choices");Stop();EditorApplication.ExitPlaymode();break;
                    }
                    // Genuine doors have their own route smoke coverage. Explicit isolated
                    // scene reload makes repeated dialogue visits fast and deterministic.
                    SceneManager.LoadScene(sceneId);step=16;next=now+2.4;break;
                case 16:
                    Check(SceneManager.GetActiveScene().name==sceneId&&!Npc().CompletedThisVisit,"Fresh visit retains progress but resets visit lock");
                    Place(npcX,2.74f);step=1;next=now+.4;break;
            }
        }
        catch(Exception ex){Debug.LogError("LATE NARRATIVE SMOKE TEST FAILED "+trackId+" visit "+visit+" step "+step+": "+ex);Stop();EditorApplication.ExitPlaymode();}
    }
    static void Place(float x,float y){var h=Hero();var rb=h.GetComponent<Rigidbody2D>();h.transform.position=new Vector3(x,y,0);rb.position=h.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static void Keys(params Key[] k)=>InputSystem.QueueStateEvent(kb,new KeyboardState(k));
    static void Advance(double s){step++;next=EditorApplication.timeSinceStartup+s;}
    static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log("Late narrative QA: "+message);}
    static void OnPlay(PlayModeStateChange s){if(s==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;}
}
#endif
