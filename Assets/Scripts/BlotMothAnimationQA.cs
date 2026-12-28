#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

/// <summary>Observe the unmodified existing Palimpsest Galleries regression.
/// No enemy/hero placement is added beyond that regression's existing fixture.
/// Samples the actual phase-driven renderer during its locked ink attack.</summary>
[InitializeOnLoad]
public static class BlotMothAnimationQA
{
    const string P="BreakfastWar.MothQA.",K="BreakfastWar.QA.SaveRoot";
    static double deadline,ready;
    static int observed;static float flightFirst;
    static Vector3[] priorPose;
    static string Get(string key)=>SessionState.GetString(P+key,"");
    static void Set(string key,string v)=>SessionState.SetString(P+key,v);
    static BlotMothAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;Application.logMessageReceived+=Log;}
    [MenuItem("Tools/Enemy Animation/Run isolated Blot Moth animation and combat")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode.");
        var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-MothQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Log","");Set("Combat","");Set("Report","");Set("Flight","");Set("Splash","");Set("Folder","Docs/BlotMothAnimationQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/ArchivePalimpsestStacks.unity");EditorApplication.EnterPlaymode();
    }
    static void Log(string message,string stack,LogType type)
    {
        if(Get("Stage")!="test")return;
        if(message.StartsWith("PALIMPSEST GALLERIES SMOKE TEST PASSED"))Set("Combat","PASSED");
        else if(message.StartsWith("PALIMPSEST GALLERIES SMOKE TEST FAILED"))Set("Combat",message);
        else if(message.Contains("Actual lateral movement dodges")||message.Contains("first sword strikes local moth")||message.Contains("second sword defeats local moth")||message.Contains("counts exactly once")||message.Contains("survive JSON"))Set("Log",Get("Log")+message+"\n");
    }
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Save isolation lost");
            if(Get("Stage")=="entry"){observed=0;priorPose=null;ready=EditorApplication.timeSinceStartup+1.5;deadline=ready+390;Set("Stage","prepare");}
            if(Get("Stage")=="prepare"&&EditorApplication.timeSinceStartup>=ready)
            {
                Set("Stage","test");
                if(!EditorApplication.ExecuteMenuItem("Tools/Adventure QA/Smoke Test Palimpsest Galleries"))throw new InvalidOperationException("Existing Galleries fixture refused start");
            }
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Galleries witness timed out");
            if(Get("Stage")!="test")return;
            var moth=UnityEngine.Object.FindObjectsByType<ArchiveBlotMoth>().FirstOrDefault(m=>m.name=="Arrival record moth");
            if(moth==null)return;
            var flight=moth.GetComponentsInChildren<SpriteRenderer>().FirstOrDefault(r=>r.name=="Ink drop flight pose"&&r.enabled);
            if(flight!=null&&moth.Phase==ArchiveBlotMoth.MothPhase.Drop)
            {
                float angle=flight.transform.localEulerAngles.z;
                if(Get("Flight")==""){flightFirst=angle;Set("Flight",$"First angle {angle:F2}");}
                else if(!Get("Flight").Contains("Changing")&&Mathf.Abs(Mathf.DeltaAngle(flightFirst,angle))>2)
                {Set("Flight",Get("Flight")+$"; Changing angle {angle:F2}");ScreenCapture.CaptureScreenshot(Get("Folder")+"/InkFlight.png");}
            }
            var splash=UnityEngine.Object.FindObjectsByType<RegionalAttackArt>().FirstOrDefault(a=>a.AttackKind==RegionalAttackArt.Kind.InkSplash);
            if(splash!=null&&Get("Splash")==""&&splash.CurrentSprite!=null){Set("Splash",splash.CurrentSprite.name);ScreenCapture.CaptureScreenshot(Get("Folder")+"/ActualInkImpact.png");}
            var skin=moth.GetComponentInChildren<SpriteSkin>();
            if(skin==null||!skin.HasCurrentDeformedVertices())return;
            int flag=1<<(int)moth.Phase;
            if((observed&flag)!=0)return;
            var pose=skin.GetDeformedVertexPositionData().ToArray();
            if(pose.Length<700)throw new InvalidOperationException("Expected full moth mesh, got "+pose.Length);
            if(priorPose!=null&&pose.Zip(priorPose,(a,b)=>(a-b).sqrMagnitude).Max()<.00001f)return;
            observed|=flag;priorPose=pose;Set("Report",Get("Report")+$"{moth.Phase}: {pose.Length} deformed vertices; wing {skin.boneTransforms[1].localEulerAngles.z:F2} degrees; locked X {moth.LockedX:F2}\n");
            ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+moth.Phase+".png");
        }
        catch(Exception e){Set("Combat","FAILED: "+e);EditorApplication.ExitPlaymode();}
    }
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")==""||s!=PlayModeStateChange.EnteredEditMode)return;
        string result=Get("Combat"),visual=Get("Report");
        bool pass=result=="PASSED"&&visual.Contains("Hover:")&&visual.Contains("Mark:")&&visual.Contains("Drop:")&&visual.Contains("Recover:")&&Get("Flight").Contains("Changing")&&Get("Splash")!="";
        var report=Get("Folder")+"/report.md";
        File.WriteAllText(report,"# Blot Moth phase motion and existing live Galleries fixture\n\n"+(pass?"PASSED":"FAILED or incomplete")+"\n\nCombat: "+result+"\n\n"+visual+"\nFlight: "+Get("Flight")+"\nImpact: "+Get("Splash")+"\n"+Get("Log"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");
        string prior=Get("Prior");Set("Stage","");
        if(pass)Debug.Log("BLOT MOTH ANIMATION PASSED "+report);else Debug.LogError("BLOT MOTH ANIMATION incomplete "+report);
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior);};
    }
}
#endif

