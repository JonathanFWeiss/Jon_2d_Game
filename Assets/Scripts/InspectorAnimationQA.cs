#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

/// <summary>Observe active aperture and real Harvestworks combat test.</summary>
[InitializeOnLoad]
public static class InspectorAnimationQA
{
    const string P="BreakfastWar.InspectorArtQA.",K="BreakfastWar.QA.SaveRoot";
    static double ready,deadline;static int seen,prior;static float phaseStart;static Vector3[] previous;
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static InspectorAnimationQA(){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Run isolated Inspector aperture and combat")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode");
        var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-InspectorArtQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Combat","");Set("Log","");Set("Visual","");Set("Folder","Docs/InspectorAnimationQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));SessionState.SetString(K,root);
        EditorSceneManager.OpenScene("Assets/Scenes/HarvestReceivingHall.unity");EditorApplication.EnterPlaymode();
    }
    static void Log(string msg,string trace,LogType t)
    {
        if(Get("Stage")!="test")return;
        if(msg.StartsWith("HARVESTWORKS MECHANICS SMOKE TEST PASSED"))Set("Combat","PASSED");
        else if(msg.StartsWith("HARVESTWORKS MECHANICS SMOKE TEST FAILED"))Set("Combat",msg);
        else if(msg.StartsWith("Harvest mechanics:"))Set("Log",Get("Log")+msg+"\n");
    }
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Save isolation lost");
            if(Get("Stage")=="entry"){seen=0;prior=-1;previous=null;ready=EditorApplication.timeSinceStartup+1.5;deadline=ready+100;Set("Stage","prepare");}
            if(Get("Stage")=="prepare"&&EditorApplication.timeSinceStartup>=ready){Set("Stage","test");if(!EditorApplication.ExecuteMenuItem("Tools/Room Design/Smoke Test Harvestworks Mechanics"))throw new InvalidOperationException("Original actual combat test failed to launch");}
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Inspector deadline");
            if(Get("Stage")!="test")return;
            var e=UnityEngine.Object.FindObjectsByType<InspectionAutomaton>().FirstOrDefault(x=>x.name=="High inspection automaton");if(e==null)return;
            var skin=e.GetComponentInChildren<SpriteSkin>();if(skin==null)return;skin.alwaysUpdate=true;if(!skin.HasCurrentDeformedVertices())return;
            int state=(int)e.Stage;if(prior!=state){prior=state;phaseStart=Time.time;}
            if((seen&(1<<state))!=0||Time.time-phaseStart<(state==3?.22f:.11f))return;
            var pose=skin.GetDeformedVertexPositionData().ToArray();if(pose.Length<500)throw new InvalidOperationException("Articulated inspector mesh missing");
            if(previous!=null&&previous.Zip(pose,(a,b)=>(a-b).sqrMagnitude).Max()<.000001f)return;
            var plate=e.GetComponentsInChildren<SpriteRenderer>(true).Single(s=>s.name=="Left optical shutter");if(state==3&&plate.enabled)return;if(state==1&&!plate.enabled)return;
            seen|=1<<state;previous=pose;Set("Visual",Get("Visual")+$"{e.Stage}: {pose.Length} real deformed vertices; optical shutter {(plate.enabled?"visible":"open")}\n");
            var see=Camera.main!=null?Camera.main.WorldToViewportPoint(e.transform.position):Vector3.zero;
            if(see.x>.01f&&see.x<.99f&&see.y>.01f&&see.y<.99f)ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+e.Stage+".png");
        }
        catch(Exception ex){Set("Combat","FAILED: "+ex);EditorApplication.ExitPlaymode();}
    }
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")==""||s!=PlayModeStateChange.EnteredEditMode)return;
        var visual=Get("Visual");bool pass=Get("Combat")=="PASSED"&&visual.Contains("Warning:")&&visual.Contains("Pulse:")&&visual.Contains("Exposed:");
        string outcome=pass?"PASSED":"FAILED or incomplete",report=Get("Folder")+"/report.md";
        File.WriteAllText(report,"# Inspector original animation + actual combat "+outcome+"\n\nCombat: "+Get("Combat")+"\n\n"+visual+"\n"+Get("Log"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");string original=Get("Prior");Set("Stage","");
        if(pass)Debug.Log("INSPECTOR ANIMATION PASSED "+report);else Debug.LogError("INSPECTOR ANIMATION "+outcome+" "+report);
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original);};
    }
}
#endif
