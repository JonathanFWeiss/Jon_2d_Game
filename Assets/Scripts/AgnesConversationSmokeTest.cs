#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public static class AgnesConversationSmokeTest
{
    private static Keyboard keyboard;
    private static int step,manualReturnStep;
    private static double next,deadline;
    private static bool running,walkSettled;
    private static ConversationTrack near,far;
    private static readonly string[] NameLines={"What do they call you?","In an emergency? Down, usually.","I'm Robin.","Agnes.","Pleased to meet you, Agnes.","Would you do me a very small kindness, Robin?","Certainly.","Go down the other end and say it again, would you? I've got the river in this ear."};
    private static readonly string[] FarLines={"Pleased to meet you, Agnes.","Oh, I like that very much."};
    private static readonly string[] CrossingLines={"Just under the chain, love. Reach that far? Little bit to your left. Your other left.","Oh, you can live here.","How long have you been doing this?","Volunteered for a fortnight, during the flood. We passed the little ones over in baskets. Mrs Teal's youngest came across in a sieve. She's a magistrate now. Still won't go near a colander.","And then?","Oh, by then I'd acquired a tollbooth. You try getting rid of a tollbooth."};
    private static void Exact(PersistentConversation talk,string[] lines,string[] speakers)
    {
        int i=int.Parse(talk.ActiveLineId)-1;Check(Line()==lines[i]&&Panel().Q<Label>("ConversationSpeaker").text==speakers[i],"Exact displayed "+talk.ActiveBeatId+" line "+talk.ActiveLineId);
    }
    [MenuItem("Tools/Scene Map/Smoke Test Agnes Drawbridge")]
    private static void Begin()
    {
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||SceneManager.GetActiveScene().name!="CastleStart")
        {Debug.LogWarning("Open CastleStart directly in Play Mode with no active save slot.");return;}
        running=true;walkSettled=false;step=0;next=EditorApplication.timeSinceStartup+1.1;deadline=next+125;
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
                    near=ConversationCatalog.Get("agnes-near-bank");far=ConversationCatalog.Get("agnes-far-bank");
                    Check(near!=null&&far!=null&&near.beats.Length==2&&far.beats.Length==2,"Four authored scripted interactions loaded");
                    Check(!Draft3StoryRoute.BeatAllowed("agnes-near-bank","agnes-name",_=>false,f=>f==Draft3StoryRoute.RouteFlag||f==Draft3OpeningCinematic.Complete)
                        &&Draft3StoryRoute.BeatAllowed("agnes-near-bank","agnes-name",_=>false,f=>f==Draft3StoryRoute.RouteFlag||f==Draft3OpeningCinematic.Complete||f==Draft3StoryRoute.Contract),"Draft 3 name beat requires signed contract; legacy route remains compatible");
                    keyboard=InputSystem.AddDevice<Keyboard>("AgnesTestKeyboard");
                    Place(-78.35f,2.75f);Advance(.5);break;
                case 1:
                    Check(!Visible(),"Far bank remains silent before her name is known");
                    Place(-80.75f,3.85f);Advance(.6);break;
                case 2:Check(Visible(),"Near-bank prompt visible");Keys(Key.E);Advance(.3);break;
                case 3:
                    Keys();Check(Near().ActiveBeatId=="agnes-spur"&&Line().Contains("Take it off"),"Opening script plays at the near bank");
                    var door=UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("RoomDoorwayPrompt");
                    Check(door==null||door.style.display.value==DisplayStyle.None,"Conversation takes priority over nearby doorway prompt");
                    Debug.Log("Agnes opening preview ready.");Advance(8);break;
                case 4:Keys(Key.E);Advance(.25);break;
                case 5:
                    Keys();if(Near().ActiveBeatId!=null){step=4;next=EditorApplication.timeSinceStartup+.25;break;}
                    Check(ConversationProgress.IsComplete(near,near.beats[0]),"Spur conversation saved");
                    Keys(Key.E);Advance(.3);break;
                case 6:
                    Keys();Check(Near().ActiveBeatId==null&&Near().CompletedThisVisit,"Name held back until a later visit");
                    Place(-76.3f,2.75f);Advance(.6);break;
                case 7:Keys(Key.E);Advance(.3);break;
                case 8:Keys();Advance(2.4);break;
                case 9:
                    Check(SceneManager.GetActiveScene().name=="Castle6","Garrison entrance unaffected");
                    Place(-83.8f,2.75f);manualReturnStep=10;step=100;next=EditorApplication.timeSinceStartup+.5;break;
                case 10:
                    Check(SceneManager.GetActiveScene().name=="CastleStart","First revisit uses normal door travel");
                    Place(-80.75f,3.85f);Advance(.6);break;
                case 11:Keys(Key.E);Advance(.3);break;
                case 12:
                    Keys();Check(Near().ActiveBeatId=="agnes-name"&&Line().Contains("What do they"),"Revisit reveals the name conversation");Advance(1.25);break;
                case 13:
                    Exact(Near(),NameLines,new[]{"Robin","Bridge","Robin","Bridge","Robin","Agnes","Robin","Agnes"});
                    if(Near().ActiveLineId=="01")Check(Near().GetComponent<Draft3AgnesSpurStage>().Pocketed,"Original spur moved into Robin's pocket before advance");
                    Keys(Key.E);Advance(.25);break;
                case 14:
                    Keys();if(Near().ActiveBeatId!=null){step=13;next=EditorApplication.timeSinceStartup+.25;break;}
                    Check(PlayerData.HasTriggeredDiscoverableVisibility("agnes-name-known")&&ConversationProgress.IsComplete(near,near.beats[1]),"Agnes name and hearing request recorded");
                    Keys(Key.D);Advance(.4);break;
                case 15:
                    if(!walkSettled){Keys();walkSettled=true;next=EditorApplication.timeSinceStartup+.45;break;}
                    var hero=UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
                    Debug.Log("Agnes bank crossing: "+hero.transform.position);
                    Check(hero.transform.position.x>-79.45f&&hero.transform.position.x<-77.1f,"Actual movement reaches the far bank");Keys(Key.E);Advance(.3);break;
                case 16:
                    Keys();Check(Far().ActiveBeatId=="agnes-far-hello"&&Near().ActiveBeatId==null&&Line().Contains("Pleased to meet"),"Only the far bank responds to her request");Advance(.25);break;
                case 17:Exact(Far(),FarLines,new[]{"Robin","Agnes"});Keys(Key.E);Advance(.25);break;
                case 18:
                    Keys();if(Far().ActiveBeatId!=null){step=17;next=EditorApplication.timeSinceStartup+.25;break;}
                    Check(PlayerData.HasTriggeredDiscoverableVisibility("agnes-greeted-far-bank")&&ConversationProgress.NextAvailable(far)==null,"Far-bank greeting saved; scratch requires Millhand");
                    PlayerData.TryGrantUniqueInventoryItem("Millhand");Place(-76.3f,2.75f);Advance(.6);break;
                case 19:Keys(Key.E);Advance(.3);break;
                case 20:Keys();Advance(2.4);break;
                case 21:
                    Check(SceneManager.GetActiveScene().name=="Castle6","Second Garrison entry works");
                    Place(-83.8f,2.75f);manualReturnStep=22;step=100;next=EditorApplication.timeSinceStartup+.5;break;
                case 22:
                    Check(SceneManager.GetActiveScene().name=="CastleStart","Second revisit succeeds");
                    Place(-78.35f,2.75f);Advance(.6);break;
                case 23:Keys(Key.E);Advance(.3);break;
                case 24:
                    Keys();Check(Far().ActiveBeatId=="agnes-first-crossing"&&Line()==CrossingLines[0]&&Footer().Contains("Millhand"),"Millhand unlocks the scratch action");Advance(.3);break;
                case 25:Exact(Far(),CrossingLines,new[]{"Agnes","Agnes","Robin","Agnes","Robin","Agnes"});Keys(Key.E);Advance(.25);break;
                case 26:
                    Keys();var response=UnityEngine.Object.FindAnyObjectByType<AgnesBridgeResponse>();
                    Check(response!=null&&response.HasReacted&&response.IsReacting&&PlayerData.HasTriggeredDiscoverableVisibility("agnes-chain-scratched"),"Real interaction triggers Agnes's physical response and durable flag");
                    Check(Line()==CrossingLines[1]&&response.SugarEmitted&&response.VisibleSugarCount>0,"Actual Millhand pull emits visible ancient sugar with immediate exact character response");
                    Place(-80.75f,3.85f);Advance(.5);break;
                case 27:
                    Check(Far().ActiveBeatId==null&&ConversationProgress.FirstUnread(far,far.beats[1])==1,"Leaving preserves the unread reaction");
                    Place(-78.35f,2.75f);Advance(.6);break;
                case 28:Keys(Key.E);Advance(.3);break;
                case 29:Keys();Check(Far().ActiveLineId=="02"&&Line()==CrossingLines[1],"Return resumes the exact unread reaction");Advance(.25);break;
                case 30:Exact(Far(),CrossingLines,new[]{"Agnes","Agnes","Robin","Agnes","Robin","Agnes"});Keys(Key.E);Advance(.25);break;
                case 100:Check(SceneManager.GetActiveScene().name=="Castle6","Door remains in Garrison until manual Interact");Keys(Key.E);step=101;next=EditorApplication.timeSinceStartup+.25;break;
                case 101:Keys();InputSystem.Update();step=manualReturnStep;next=EditorApplication.timeSinceStartup+2.4;break;
                case 31:
                    Keys();if(Far().ActiveBeatId!=null){step=30;next=EditorApplication.timeSinceStartup+.25;break;}
                    Check(ConversationProgress.IsComplete(far,far.beats[1])&&ConversationProgress.NextAvailable(far)==null,"Agnes's background conversation completed without repetition");
                    Debug.Log("AGNES DRAWBRIDGE SMOKE TEST PASSED.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception ex){Debug.LogError("AGNES DRAWBRIDGE SMOKE TEST FAILED at step "+step+": "+ex);Stop();EditorApplication.ExitPlaymode();}
    }
    private static PersistentConversation Near()=>GameObject.Find("Agnes near bank").GetComponent<PersistentConversation>();
    private static PersistentConversation Far()=>GameObject.Find("Agnes far bank").GetComponent<PersistentConversation>();
    private static VisualElement Panel()=>UnityEngine.Object.FindAnyObjectByType<UIDocument>()?.rootVisualElement.Q<VisualElement>("ConversationPanel");
    private static bool Visible()=>Panel()!=null&&Panel().style.display.value==DisplayStyle.Flex;
    private static string Line()=>Panel()?.Q<Label>("ConversationLine")?.text??"";
    private static string Footer()=>Panel()?.Q<Label>("ConversationFooter")?.text??"";
    private static void Place(float x,float y){var p=UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();p.transform.position=new Vector3(x,y,0);var b=p.GetComponent<Rigidbody2D>();b.position=p.transform.position;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
    private static void Advance(double sec){step++;next=EditorApplication.timeSinceStartup+sec;}
    private static void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);Debug.Log("Agnes test: "+message);}
    private static void OnPlayMode(PlayModeStateChange change){if(change==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlayMode;if(keyboard!=null&&keyboard.added)InputSystem.RemoveDevice(keyboard);keyboard=null;running=false;}
}
#endif