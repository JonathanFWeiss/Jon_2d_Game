#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public static class SecondWindSmokeTest
{
    private static Keyboard kb;private static Gamepad pad;private static bool running;private static double next,deadline;private static int step;private static float startY;private static GameObject pickup;
    private const string VictoryFixture="qa-second-wind-victory";
    [MenuItem("Tools/Room Design/Smoke Test Second Wind")]
    private static void Begin(){if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="DropfieldWatchPost"||running){Debug.LogWarning("Start DropfieldWatchPost directly with no active slot.");return;}running=true;step=0;next=EditorApplication.timeSinceStartup+1.5;deadline=next+55;EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    private static void Tick(){double now=EditorApplication.timeSinceStartup;if(now<next)return;try{
        if(PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!="DropfieldWatchPost"||now>deadline)throw new InvalidOperationException("Lost isolated fixture or timed out");
        switch(step){
            case 0:
                kb=InputSystem.AddDevice<Keyboard>("SecondWindKeyboard");pad=InputSystem.AddDevice<Gamepad>("SecondWindGamepad");Check(!Player().HasSecondWind,"Fresh slot has no Second Wind");PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);Player().CanDash=true;Place(-77f,2.74f);Advance(.65);break;
            case 1:Keys(Key.D,Key.Space);Advance(.18);break;
            case 2:Check(!Player().isGrounded,"Actual jump airborne");Keys(Key.D,Key.LeftShift);Advance(.08);break;
            case 3:Check(Player().IsDashing&&!Player().IsSecondWindBurst,"Original horizontal Dash starts without upgrade");Keys(Key.D);Advance(.19);break;
            case 4:Check(!Player().IsDashing&&!Player().isGrounded,"First air Dash has ended in the air");Keys(Key.D,Key.LeftShift);Advance(.08);break;
            case 5:Check(!Player().IsDashing&&!Player().IsSecondWindBurst,"Second press is rejected before unlock");Keys();Advance(1.3);break;
            case 6:
                pickup=new GameObject("Isolated flight harness fixture");pickup.transform.position=new Vector3(-71,2.5f,0);var box=pickup.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(1.2f,2f);var grant=pickup.AddComponent<SecondWindPickup>();var data=new SerializedObject(grant);data.FindProperty("requiredGauntletKey").stringValue=VictoryFixture;data.ApplyModifiedPropertiesWithoutUndo();Place(-73,2.74f);Advance(.4);break;
            case 7:Keys(Key.D);Advance(.4);break;
            case 8:Keys();Check(!Player().HasSecondWind&&pickup!=null,"Harness refuses collection before victory flag");PlayerData.MarkGauntletCompleted(new[]{VictoryFixture});Place(-73,2.74f);Advance(.45);break;
            case 9:Keys(Key.D);Advance(.4);break;
            case 10:
                Keys();Check(Player().HasSecondWind&&PlayerData.GetInventoryItemCount(PlayerData.SecondWindItemName)==1&&pickup==null,"Real harness trigger grants exactly one after victory");Check(!PlayerData.TryGrantUniqueInventoryItem(PlayerData.SecondWindItemName),"Duplicate grant rejected");var save=JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData()));PlayerData.Reset();Check(!Player().HasSecondWind,"Reset removes harness");PlayerData.ApplySaveData(save);Check(Player().HasSecondWind,"Inventory JSON round trip preserves harness");Player().CanDash=true;Place(-77f,2.74f);Advance(.7);break;
            case 11:Check(Player().SecondWindAvailable&&Player().isGrounded,"Landing readies the one extra burst");Keys(Key.D,Key.Space);Advance(.18);break;
            case 12:Keys(Key.D,Key.LeftShift);Advance(.08);break;
            case 13:Check(Player().IsDashing&&!Player().IsSecondWindBurst,"Unlocked player still has original first Dash");Keys(Key.D);Advance(.19);break;
            case 14:Check(!Player().isGrounded&&!Player().IsDashing,"Airborne chain window");startY=Player().transform.position.y;Keys(Key.D,Key.LeftShift);Advance(.09);break;
            case 15:Check(Player().IsSecondWindBurst&&Player().GetComponent<Rigidbody2D>().linearVelocity.y>1f&&!Player().SecondWindAvailable,"Second press starts distinct rising burst and consumes it");Check(Player().transform.position.y>startY+.1f&&UnityEngine.Object.FindAnyObjectByType<SecondWindBurstVisual>()!=null,"Actual vertical movement and original wind-ring visual");Keys(Key.D);Advance(.16);break;
            case 16:Check(!Player().IsDashing&&!Player().isGrounded,"Second Wind ended while airborne");Keys(Key.D,Key.LeftShift);Advance(.08);break;
            case 17:Check(!Player().IsDashing&&!Player().SecondWindAvailable,"Third midair press rejected");Keys();Advance(1.6);break;
            case 18:Check(Player().isGrounded&&Player().SecondWindAvailable,"Normal landing restores the burst");Place(-63f,2.74f);Advance(.5);break;
            case 19:Pad(-1,GamepadButton.South);Advance(.18);break;
            case 20:Pad(-1,GamepadButton.East);Advance(.08);break;
            case 21:Check(Player().IsDashing&&!Player().IsSecondWindBurst,"Controller first Dash works");Pad(-1);Advance(.19);break;
            case 22:Pad(-1,GamepadButton.East);Advance(.09);break;
            case 23:Check(Player().IsSecondWindBurst&&Player().GetComponent<Rigidbody2D>().linearVelocity.x<0&&Player().GetComponent<Rigidbody2D>().linearVelocity.y>1,"Controller second burst allows leftward rising travel");Pad(0);Advance(1.2);break;
            case 24:Check(Player().isGrounded&&Player().SecondWindAvailable,"Controller chain recharges only after grounded");Debug.Log("SECOND WIND SMOKE TEST PASSED: prerequisite, real pickup, unique persistence, unchanged Dash, both inputs, rising burst, one-per-airtime and ground recharge.");Stop();EditorApplication.ExitPlaymode();break;
        }
    }catch(Exception e){Debug.LogError("SECOND WIND SMOKE TEST FAILED step "+step+": "+e);Stop();EditorApplication.ExitPlaymode();}}
    private static JonCharacterController Player()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    private static void Place(float x,float y){var hero=Player();hero.transform.position=new Vector3(x,y,0);var rb=hero.GetComponent<Rigidbody2D>();rb.position=hero.transform.position;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    private static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    private static void Pad(float x,params GamepadButton[] buttons){var state=new GamepadState{leftStick=new Vector2(x,0)};foreach(var b in buttons)state=state.WithButton(b);InputSystem.QueueStateEvent(pad,state);}
    private static void Advance(double seconds){step++;next=EditorApplication.timeSinceStartup+seconds;}
    private static void Check(bool yes,string msg){if(!yes)throw new InvalidOperationException(msg+" position="+Player().transform.position+" velocity="+Player().GetComponent<Rigidbody2D>().linearVelocity);Debug.Log("Second Wind test: "+msg);}
    private static void OnPlay(PlayModeStateChange z){if(z==PlayModeStateChange.ExitingPlayMode)Stop();}
    private static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);if(pad!=null&&pad.added)InputSystem.RemoveDevice(pad);kb=null;pad=null;running=false;}
}
#endif
