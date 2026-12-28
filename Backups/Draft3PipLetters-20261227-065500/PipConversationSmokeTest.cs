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
    [MenuItem("Tools/Scene Map/Smoke Test Pip Conversations")]
    private static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||SceneManager.GetActiveScene().name!="Castle6")
        {Debug.LogWarning("Open Castle6 directly in Play Mode with no active save slot.");return;}
        running=true;step=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+100;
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
                    Place(-45.5f,2.75f);Advance(.7);break;
                case 1:
                    Check(Panel()!=null&&Panel().style.display.value==DisplayStyle.Flex,"Nearby dialogue prompt visible");
                    Keys(Key.E);Advance(.3);break;
                case 2:
                    Keys();
                    Check(Pip().ActiveBeatId=="pip-first-letter"&&Pip().ActiveLineId=="01"&&Line().Contains("appalling"),"E opens first scripted line");
                    Debug.Log("Pip conversation preview ready.");Advance(10);break;
                case 3:Keys(Key.E);Advance(.3);break;
                case 4:
                    Keys();Check(Pip().ActiveLineId=="02"&&ConversationProgress.FirstUnread(track,track.beats[0])==1,"Advance durably records first line");
                    Place(-51f,2.75f);Advance(.5);break;
                case 5:
                    Check(Pip().ActiveBeatId==null&&(Panel()==null||Panel().style.display.value==DisplayStyle.None),"Walk away hides dialogue without consuming next line");
                    Place(-45.5f,2.75f);Advance(.5);break;
                case 6:Keys(Key.E);Advance(.3);break;
                case 7:
                    Keys();Check(Pip().ActiveLineId=="02"&&Line().Contains("Two."),"Reentering dialogue resumes exact unread line");Advance(.3);break;
                case 8:Keys(Key.E);Advance(.3);break;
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
                    Place(-45.5f,2.75f);Advance(.5);break;
                case 16:Keys(Key.E);Advance(.3);break;
                case 17:
                    Keys();Check(Pip().ActiveBeatId=="pip-reply"&&Line().Contains("Hob"),"New visit with Dash reveals deeper scripted reply");
                    Debug.Log("Pip second conversation preview ready.");Advance(8);break;
                case 18:Keys(Key.E);Advance(.3);break;
                case 19:
                    Keys();
                    if(Pip().ActiveBeatId!=null){step=18;next=EditorApplication.timeSinceStartup+.3;break;}
                    Check(ConversationProgress.IsComplete(track,track.beats[1])&&ConversationProgress.NextAvailable(track)==null,"Second conversation recorded; third waits for story progression");
                    PlayerData.TryGrantUniqueInventoryItem(TransitSealPickup.ItemName);Place(-83.8f,2.75f);manualReturnStep=20;step=100;next=EditorApplication.timeSinceStartup+.5;break;
                case 20:
                    Check(SceneManager.GetActiveScene().name=="CastleStart","Second return still works");
                    Place(-76.3f,2.75f);Advance(.5);break;
                case 21:Keys(Key.E);Advance(.3);break;
                case 22:Keys();Advance(2.4);break;
                case 23:
                    Check(SceneManager.GetActiveScene().name=="Castle6","Third visit loads Garrison");
                    Place(-45.5f,2.75f);Advance(.5);break;
                case 24:Keys(Key.E);Advance(.3);break;
                case 25:
                    Keys();Check(Pip().ActiveBeatId=="pip-practical-education"&&Line().Contains("offered him a job"),"Third visit follows Transit Seal milestone");Advance(.3);break;
                case 26:Keys(Key.E);Advance(.3);break;
                case 100:Check(SceneManager.GetActiveScene().name=="Castle6","Door remains in Garrison until manual Interact");Keys(Key.E);step=101;next=EditorApplication.timeSinceStartup+.25;break;
                case 101:Keys();InputSystem.Update();step=manualReturnStep;next=EditorApplication.timeSinceStartup+2.4;break;
                case 27:
                    Keys();
                    if(Pip().ActiveBeatId!=null){step=26;next=EditorApplication.timeSinceStartup+.3;break;}
                    Check(ConversationProgress.IsComplete(track,track.beats[2])&&ConversationProgress.NextAvailable(track)==null,"All three unique conversations conclude without repetition");
                    Debug.Log("PIP CONVERSATION SMOKE TEST PASSED.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError("PIP CONVERSATION SMOKE TEST FAILED at step "+step+": "+e);Stop();EditorApplication.ExitPlaymode();}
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
