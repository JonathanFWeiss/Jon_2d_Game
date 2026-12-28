#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class PipConversationSmokeTest
{
    private static Keyboard keyboard;
    private static int step,manualReturnStep;
    private static double next,deadline;
    private static bool running;
    private static ConversationTrack track;
    private static bool observedLingerDelay,alternate;
    private static string shots;
    private static readonly System.Collections.Generic.HashSet<string> captured=new();
    private static string Result=>alternate?"PIP ALTERNATE CONVERSATION SMOKE TEST":"PIP CONVERSATION SMOKE TEST";
    private static bool CaptureOnce(string label)
    {
        if(!captured.Add(label))return false;
        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(shots,label+".png"));
        Keys();next=EditorApplication.timeSinceStartup+.35;return true;
    }
    private static Draft3PipLetterStage Stage()=>Pip().GetComponent<Draft3PipLetterStage>();
    private static readonly string[] FirstText={"How many P's in 'appalling'?","Two. Who's appalling?","Fellow opposite. Shot my hat clean off again. I want him to know I did the stitching myself. Is that petty? I've put it twice.","Is he likely to take criticism well?","He's asked for it. Look.","HOW WAS MY AIM?"};
    private static readonly string[] ReplyText={"It's signed Hob. He does the balls too. Oh, look, he's drawn my hat. He's got the little curl right.","Was the ball necessary?","It says he's put something in. Wait. Don't shake it.","A pressed yellow flower falls out.","How many L's in 'delighted'?"};
    private static readonly string[] EducationText={"Hob's coming over. I've offered him a job.","What's the arrangement?","Relief bridge. And there's the other thing.","He holds a hole open at his end and I shoot straight through and it comes out wherever he likes. Well, wherever I like. We take turns.","Anything?","We did a cow. Just the once. She keeps coming back to the fence.","You ever get a letter you were scared to open?","Yours. I walked about with it for a week.","What made you come?","You'd written the important bit on the outside."};
    private static void Exact()
    {
        var pip=Pip();string beat=pip.ActiveBeatId,id=pip.ActiveLineId;
        int i=id=="04b"?-1:int.Parse(id.TrimEnd('h'))-1;
        string expected=beat=="pip-first-letter"?FirstText[i]:beat=="pip-reply"?(i<0?"Oh.":ReplyText[i]):id=="01h"?"You've met our relief bridge, then.":id=="03h"?"Thursdays. And there's the other thing.":EducationText[i];
        string speaker=beat=="pip-first-letter"?(id=="06"?"Card pinned to the hat":id=="02"||id=="04"?"Robin":"Pip"):beat=="pip-reply"?(id=="04"?"Robin notices":id=="02"?"Robin":"Pip"):(id=="02"||id=="05"||id=="08"||id=="10"?"Robin":"Pip");
        Check(Line()==expected&&Panel().Q<Label>("ConversationSpeaker").text==speaker,"Exact displayed "+beat+" "+id);
    }
    private static bool ScenicReady(){var p=Pip();return Stage().CanAdvance(p.ActiveBeatId,p.ActiveLineId);}

    [MenuItem("Tools/Scene Map/Smoke Test Pip Conversations")]
    private static void Begin()=>BeginCase(false);
    [MenuItem("Tools/Scene Map/Smoke Test Pip Alternate Conversations")]
    private static void BeginAlternative()=>BeginCase(true);
    private static void BeginCase(bool useAlternate)
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||SceneManager.GetActiveScene().name!="Castle6")
        {Debug.LogWarning("Open Castle6 directly in Play Mode with no active save slot.");return;}
        alternate=useAlternate;captured.Clear();shots=System.IO.Path.Combine("Docs","PipSourceWitness-"+(alternate?"Alternate-":"Normal-")+DateTime.Now.ToString("yyyyMMdd-HHmmss"));System.IO.Directory.CreateDirectory(shots);Debug.Log("Pip visual witnesses: "+shots);
        running=true;observedLingerDelay=false;step=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+100;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlayMode;
    }
    private static void Tick()
    {
        if(EditorApplication.timeSinceStartup<next)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Test lost isolation or timed out");
            switch(step)
            {
                case 0:
                    track=ConversationCatalog.Get("pip-correspondence");
                    Check(track!=null&&track.beats.Length==3,"Three authored script conversations loaded");
                    keyboard=InputSystem.AddDevice<Keyboard>("PipConversationTestKeyboard");
                    Place(-47f,2.75f);Advance(.7);break;
                case 1:
                    Check(Panel()!=null&&Panel().style.display.value==DisplayStyle.Flex,"Nearby dialogue prompt visible");
                    Keys(Key.E);Advance(.3);break;
                case 2:
                    Keys();
                    Check(Pip().ActiveBeatId=="pip-first-letter"&&Pip().ActiveLineId=="01"&&Line().Contains("appalling"),"E opens first scripted line");
                    Debug.Log("Pip conversation preview ready.");Advance(10);break;
                case 3:Exact();Check(Stage().TiedLetter,"Original letter visibly tied to arrow");if(CaptureOnce("01-letter-tied"))break;Keys(Key.E);Advance(.3);break;
                case 4:
                    Keys();Check(Pip().ActiveLineId=="02"&&ConversationProgress.FirstUnread(track,track.beats[0])==1,"Advance durably records first line");
                    Place(-51f,2.75f);Advance(.5);break;
                case 5:
                    Check(Pip().ActiveBeatId==null&&(Panel()==null||Panel().style.display.value==DisplayStyle.None),"Walk away hides dialogue without consuming next line");
                    Place(-47f,2.75f);Advance(.5);break;
                case 6:Keys(Key.E);Advance(.3);break;
                case 7:
                    Keys();Check(Pip().ActiveLineId=="02"&&Line().Contains("Two."),"Reentering dialogue resumes exact unread line");Advance(.3);break;
                case 8:if(!ScenicReady()){Keys();next=EditorApplication.timeSinceStartup+.2;break;}Exact();if(Pip().ActiveLineId=="06"){Check(Stage().CardShown,"Pinned brim card visible");if(CaptureOnce("02-brim-card"))break;}Keys(Key.E);Advance(.3);break;
                case 9:
                    Keys();
                    if(Pip().ActiveBeatId!=null){step=8;next=EditorApplication.timeSinceStartup+.3;break;}
                    Check(ConversationProgress.IsComplete(track,track.beats[0])&&Pip().CompletedThisVisit,"First full conversation marked complete");
                    PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);Advance(.4);break;
                case 10:Keys(Key.E);Advance(.3);break;
                case 11:
                    Keys();Check(Pip().ActiveBeatId==null&&Pip().CompletedThisVisit,"Second conversation cannot be spammed in the same visit");
                    Place(-83.8f,2.75f);manualReturnStep=12;step=100;next=EditorApplication.timeSinceStartup+.5;break;
                case 12:
                    Check(SceneManager.GetActiveScene().name=="CastleStart","Garrison return still works");
                    Place(-76.3f,2.75f);Advance(.5);break;
                case 13:Keys(Key.E);Advance(.3);break;
                case 14:Keys();Advance(2.4);break;
                case 15:
                    Check(SceneManager.GetActiveScene().name=="Castle6"&&!Pip().CompletedThisVisit&&ConversationProgress.IsComplete(track,track.beats[0]),"Return visit retains completed first conversation");
                    Place(-47f,2.75f);Advance(.5);break;
                case 16:Keys(Key.E);Advance(.3);break;
                case 17:
                    Keys();Check(Pip().ActiveBeatId=="pip-reply"&&Line().Contains("Hob"),"New visit with Dash reveals deeper scripted reply");
                    Debug.Log("Pip second conversation preview ready.");if(CaptureOnce("03-letter-ball"))break;Advance(8);break;
                case 18:
                    if(Pip().ActiveLineId=="05"&&!Stage().LingerReady)
                    {
                        if(!observedLingerDelay){Check(Panel()==null||Panel().style.display.value==DisplayStyle.None,"Optional delighted remark waits without blocking movement");observedLingerDelay=true;}
                        if(alternate){Keys(Key.A);step=28;next=EditorApplication.timeSinceStartup+.85;break;}
                        Keys();next=EditorApplication.timeSinceStartup+.2;break;
                    }
                    if(!ScenicReady()){Keys();next=EditorApplication.timeSinceStartup+.2;break;}
                    Exact();if(Pip().ActiveLineId=="04"){Check(Stage().FlowerFell,"Letter unwinds and original yellow flower falls");if(CaptureOnce("04-falling-flower"))break;}
                    if(Pip().ActiveLineId=="05")Check(observedLingerDelay&&Stage().LingerReady,"Actual three-second linger reveals last remark");
                    Keys(Key.E);Advance(.3);break;
                case 19:
                    Keys();
                    if(Pip().ActiveBeatId!=null){step=18;next=EditorApplication.timeSinceStartup+.3;break;}
                    Check(ConversationProgress.IsComplete(track,track.beats[1])&&ConversationProgress.NextAvailable(track)==null,"Second conversation recorded; third waits for story progression");
                    PlayerData.TryGrantUniqueInventoryItem(TransitSealPickup.ItemName);if(alternate){PlayerData.MarkDiscoverableVisibilityTriggered("agnes-hob-relief-hired");Debug.Log("Isolated alternate-only fixture sets future Hob relief flag; no claim of earned source 12.");}Place(-83.8f,2.75f);manualReturnStep=20;step=100;next=EditorApplication.timeSinceStartup+.5;break;
                case 20:
                    Check(SceneManager.GetActiveScene().name=="CastleStart","Second return still works");
                    Place(-76.3f,2.75f);Advance(.5);break;
                case 21:Keys(Key.E);Advance(.3);break;
                case 22:Keys();Advance(2.4);break;
                case 23:
                    Check(SceneManager.GetActiveScene().name=="Castle6","Third visit loads Garrison");
                    Place(-47f,2.75f);Advance(.5);break;
                case 24:Keys(Key.E);Advance(.3);break;
                case 25:
                    Keys();Check(Pip().ActiveBeatId=="pip-practical-education"&&Line().Contains(alternate?"met our relief bridge":"offered him a job"),"Third visit follows Transit Seal milestone");Advance(.3);break;
                case 26:if(!ScenicReady()){Keys();next=EditorApplication.timeSinceStartup+.2;break;}Exact();if(Pip().ActiveLineId=="03"||Pip().ActiveLineId=="03h"){Check(Stage().PortalShotPlayed,"Scenic arrow passes both portals and visibly splits falling iron ball");if(CaptureOnce("05-portal-split"))break;}if(Pip().ActiveLineId=="07"&&CaptureOnce("06-straightened-card"))break;Keys(Key.E);Advance(.3);break;
                case 28:
                    Keys();var skipped=track.beats[1].lines[5];Check(Pip().ActiveBeatId==null&&ConversationProgress.IsComplete(track,track.beats[1])&&!ConversationProgress.HasRead(track,track.beats[1],skipped)&&PlayerData.HasTriggeredDiscoverableVisibility("pip-reply-linger-skipped"),"Actual walking away skips unspoken linger without falsely marking it read");
                    step=19;next=EditorApplication.timeSinceStartup+.3;break;
                case 100:Check(SceneManager.GetActiveScene().name=="Castle6","Door remains in Garrison until manual Interact");Keys(Key.E);step=101;next=EditorApplication.timeSinceStartup+.25;break;
                case 101:Keys();InputSystem.Update();step=manualReturnStep;next=EditorApplication.timeSinceStartup+2.4;break;
                case 27:
                    Keys();
                    if(Pip().ActiveBeatId!=null){step=26;next=EditorApplication.timeSinceStartup+.3;break;}
                    Check(ConversationProgress.IsComplete(track,track.beats[2])&&ConversationProgress.NextAvailable(track)==null,"All three unique conversations conclude without repetition");
                    Debug.Log(Result+" PASSED.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError(Result+" FAILED at step "+step+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    private static PersistentConversation Pip()=>GameObject.Find("Pip the archer")?.GetComponent<PersistentConversation>();
    private static VisualElement Panel()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("ConversationPanel");
    private static string Line()=>Panel()?.Q<Label>("ConversationLine")?.text??"";
    private static void Place(float x,float y){var p=UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();p.transform.position=new Vector3(x,y,0);var b=p.GetComponent<Rigidbody2D>();b.position=p.transform.position;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    private static void Advance(double sec){step++;next=EditorApplication.timeSinceStartup+sec;}
    private static void Check(bool valid,string description){if(!valid)throw new InvalidOperationException(description);Debug.Log("Pip conversation test: "+description);}
    private static void OnPlayMode(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlayMode;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);keyboard=null;running=false;}
}
#endif
