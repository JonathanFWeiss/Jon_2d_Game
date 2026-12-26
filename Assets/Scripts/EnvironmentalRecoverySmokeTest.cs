#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

/// <summary>Independent isolated real movement/collision tests. Starting local
/// bank is a fixture; all hazard contact, damage and recovery use live physics.</summary>
public static class EnvironmentalRecoverySmokeTest
{
    const string Result="ENVIRONMENTAL RECOVERY SMOKE TEST";
    static Keyboard kb;static bool running;static int phase,attempt,oldHP,count;static double next,deadline,contactDeadline;
    static Vector3 bank;static string scene;
    [MenuItem("Tools/Opening Chapter/Smoke Test Actual Environmental Recovery")]
    static void Begin()
    {
        scene=SceneManager.GetActiveScene().name;
        if(!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||running||string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot",""))||!new[]{"CastleStart","Castle2","Castle3"}.Contains(scene))return;
        running=true;phase=0;attempt=0;next=EditorApplication.timeSinceStartup+1.2;deadline=next+70;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static void Check(bool yes,string text){if(!yes)throw new InvalidOperationException(text);Debug.Log(Result+": "+text);}
    static void Tick()
    {
        var t=EditorApplication.timeSinceStartup;if(t<next)return;
        try
        {
            var h=Hero();if(t>deadline||h==null||PlayerSaveSystem.HasActiveSlot)throw new InvalidOperationException("Isolated witness lost or timed out.");
            switch(phase)
            {
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("Real environmental hazard approach");
                    bank=scene=="CastleStart"?new Vector3(-75.5f,2.74f,0):scene=="Castle2"?new Vector3(-49.1f,10.74f,0):new Vector3(-70.5f,5.74f,0);
                    // Set the fixture only to an existing grounded bank, never into damage.
                    h.transform.position=bank;var rb=h.GetComponent<Rigidbody2D>();rb.position=bank;rb.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
                    phase=1;next=t+1.1;break;
                case 1:
                    Check(h.isGrounded&&!h.isDead&&PlayerData.HP>0,"Actual grounded safe bank at "+h.transform.position+", HP="+PlayerData.HP);
                    if(attempt==0){string folder=Path.Combine("Docs","EnvironmentalRecoveryCaptures");Directory.CreateDirectory(folder);ScreenCapture.CaptureScreenshot(Path.Combine(folder,scene+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".png"));}
                    oldHP=PlayerData.HP;count=h.EnvironmentalRecoveryCount;attempt++;Keys(Key.D);contactDeadline=t+6;phase=2;next=t+.025;break;
                case 2:
                    if(oldHP==1&&PlayerData.HP==0){Keys();phase=4;next=t+.10;break;}
                    if(h.EnvironmentalRecoveryCount>count){Keys();phase=3;next=t+1.2;break;}
                    if(t>contactDeadline||h.isDead||PlayerData.HP<oldHP-1)throw new InvalidOperationException("Real hazard approach failed at "+h.transform.position+" HP="+PlayerData.HP+" recoveries="+h.EnvironmentalRecoveryCount);
                    Keys(Key.D);next=t+.025;break;
                case 3:
                    Check(h.EnvironmentalRecoveryCount==count+1&&PlayerData.HP==oldHP-1&&h.isGrounded&&!h.isDead&&Vector3.Distance(bank,h.transform.position)<5f&&h.transform.position.x<(scene=="CastleStart"?-72.6f:scene=="Castle2"?-48.0f:-68.5f),"Actual contact loses exactly one heart and returns to previous stable bank for 1.2 seconds; at "+h.transform.position+", HP="+PlayerData.HP);
                    if(scene=="CastleStart"&&attempt<3){phase=1;next=t+.1;break;}
                    Debug.Log(Result+" PASSED: "+scene+" live contact, damage and safe recovery.");Stop();EditorApplication.ExitPlaymode();break;
                case 4:
                    Check(scene=="CastleStart"&&attempt==3&&PlayerData.HP==0&&h.isDead&&h.EnvironmentalRecoveryCount==count,"Third actual hazard contact takes final heart and invokes standard death, not survivor teleport.");
                    Debug.Log(Result+" PASSED: three real spike contacts, two distinct safe returns and actual death.");Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception ex){Debug.LogError(Result+" FAILED: "+scene+" phase="+phase+" "+ex);Stop();EditorApplication.ExitPlaymode();}
    }
    static void OnPlay(PlayModeStateChange p){if(p==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;running=false;}
}
#endif
