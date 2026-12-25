#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

/// <summary>Actual fluid trigger and hidden-wall alpha fade on the scoped
/// original presentation. Controlled starting fixture; no ability grants,
/// enemy changes or real save slots.</summary>
public static class LegacySurfaceSmokeTest
{
    static Keyboard kb;static double next,deadline;static int phase;static bool running,waterCase;
    static SpriteRenderer visual;static Collider2D trigger;static float startX;static string image;
    [MenuItem("Tools/Adventure QA/Smoke Test Legacy Swimming Surface")]
    static void StartWater()=>Start(true);
    [MenuItem("Tools/Adventure QA/Smoke Test First Stack Textured Secret")]
    static void StartSecret()=>Start(false);
    static void Start(bool water)
    {
        string room=water?"Castle2":"Castle3";
        if(running||!EditorApplication.isPlaying||PlayerSaveSystem.HasActiveSlot||SceneManager.GetActiveScene().name!=room||
           string.IsNullOrEmpty(SessionState.GetString("BreakfastWar.QA.SaveRoot",""))){Debug.LogWarning("Use isolated legacy surface case.");return;}
        running=true;waterCase=water;phase=0;next=EditorApplication.timeSinceStartup+1.1;deadline=next+30;
        EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;
    }
    static string Result=>waterCase?"LEGACY SWIMMING SURFACE SMOKE TEST":"FIRST STACK TEXTURED SECRET SMOKE TEST";
    static JonCharacterController Hero()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);Debug.Log(Result+": "+message);}
    static void Keys(params Key[] keys)=>InputSystem.QueueStateEvent(kb,new KeyboardState(keys));
    static void Place(Vector2 pos)
    {
        var hero=Hero();hero.transform.position=pos;var body=hero.GetComponent<Rigidbody2D>();body.position=pos;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
    }
    static void Tick()
    {
        double t=EditorApplication.timeSinceStartup;if(t<next)return;
        try
        {
            if(t>deadline||PlayerSaveSystem.HasActiveSlot)throw new InvalidOperationException("Isolated surface trial timed out.");
            var hero=Hero();
            switch(phase)
            {
                case 0:
                    kb=InputSystem.AddDevice<Keyboard>("Legacy original surface QA");
                    if(waterCase)
                    {
                        var water=GameObject.Find("Swimmable Water").GetComponent<SwimmableWater>();
                        visual=water.GetComponent<SpriteRenderer>();trigger=water.GetComponent<Collider2D>();
                        Check(trigger.isTrigger&&visual.sharedMaterial.shader.name=="BreakfastWar/Legacy Surface Presentation"&&visual.sharedMaterial.GetFloat("_Mode")<.5f,
                            "Original physical swim volume still uses trigger, with the original dark rippled water material.");
                        // Known actual small floor in the Crossroads' west
                        // shallow basin (-63..-61, y=-4); use local fixture
                        // above that floor and let the real trigger activate.
                        Place(new Vector2(-62f,-2.05f));
                    }
                    else
                    {
                        var cover=GameObject.Find("Coverup");visual=cover.GetComponent<SpriteRenderer>();
                        trigger=GameObject.Find("SecretAreaRevealer").GetComponent<Collider2D>();
                        Check(visual.sharedMaterial.shader.name=="BreakfastWar/Legacy Surface Presentation"&&visual.sharedMaterial.GetFloat("_Mode")>.5f&&
                            visual.color.a>.99f&&trigger.enabled&&trigger.isTrigger,"Same opaque original secret wall and its physical reveal trigger, with original slate texture.");
                        RoomTransitionData.SetTarget("Castle3","Castle2toCastle3");
                        RoomSpawnResolver.ResolveLoadedScene(SceneManager.GetActiveScene());Physics2D.SyncTransforms();
                    }
                    phase++;next=t+.8;break;
                case 1:
                    if(waterCase)
                    {
                        Check(hero.isSwimming&&!hero.isDead&&trigger.bounds.Contains(new Vector3(hero.transform.position.x,trigger.bounds.center.y,0)),
                            "Actual swimmer entered the original trigger in the west basin: "+hero.transform.position);
                        startX=hero.transform.position.x;Keys(Key.D);phase++;next=t+.22;
                    }
                    else
                    {
                        Check(hero.isGrounded&&visual.color.a>.99f&&hero.transform.position.x<trigger.bounds.min.x,
                            "Original primary arrival safely stands outside the concealed room.");
                        Keys(Key.D);phase++;next=t+.04;
                    }
                    break;
                case 2:
                    if(waterCase){Keys();phase++;next=t+.3;}
                    else
                    {
                        if(visual.color.a>.95f&&trigger.enabled){next=t+.04;break;}
                        Keys();phase++;next=t+.8;
                    }
                    break;
                case 3:
                    if(waterCase)
                        {
                            Check(!hero.isDead&&hero.transform.position.x>startX+.15f&&hero.isSwimming,"Actual horizontal swimming responds to input while the new material is rendered.");
                            var viewport=Camera.main.WorldToViewportPoint(hero.transform.position);
                            Check(viewport.y>.17f&&viewport.y<.85f&&viewport.x>.12f&&viewport.x<.88f,
                                "Swimmer is framed in the actual camera rather than clipped at the bottom: "+viewport);
                        }
                    else
                        Check(visual.color.a<.005f&&!trigger.enabled&&!hero.isDead,"Actual walk-through trigger fades the SAME textured cover to zero alpha and disables itself.");
                    string folder=Path.GetFullPath(Path.Combine("Docs","LegacySurfaceQA-"+SessionState.GetString("BreakfastWar.QA.RunId",DateTime.Now.ToString("yyyyMMdd-HHmmss"))));
                    Directory.CreateDirectory(folder);image=Path.Combine(folder,waterCase?"CrossroadsSwimming.png":"FirstStackRevealed.png");
                    ScreenCapture.CaptureScreenshot(image);phase++;next=t+.2;break;
                case 4:
                    if(!File.Exists(image)||new FileInfo(image).Length<4096){next=t+.15;break;}
                    Debug.Log(Result+" PASSED: actual "+(waterCase?"swim trigger and horizontal input":"secret entry and cover fade")+"; rendered capture "+image);
                    Stop();EditorApplication.ExitPlaymode();break;
            }
        }
        catch(Exception e){Debug.LogError(Result+" FAILED phase "+phase+": "+e);Stop();EditorApplication.ExitPlaymode();}
    }
    static void OnPlay(PlayModeStateChange state){if(state==PlayModeStateChange.ExitingPlayMode)Stop();}
    static void Stop(){EditorApplication.update-=Tick;EditorApplication.playModeStateChanged-=OnPlay;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;running=false;}
}
#endif
