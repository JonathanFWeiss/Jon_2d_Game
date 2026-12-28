#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

[InitializeOnLoad]
public static class RegulatorAnimationQA
{
    const string P="BreakfastWar.RegulatorAnimationQA.",K="BreakfastWar.QA.SaveRoot";
    static double ready,deadline;
    static RegulatorAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;Application.logMessageReceived+=Log;}
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    [MenuItem("Tools/Enemy Animation/Run isolated Regulator animation and combat")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode.");
        var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-RegulatorArtQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Log","");Set("Combat","");Set("Report","");Set("Folder","Docs/RegulatorAnimationQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksPumpHall.unity");EditorApplication.EnterPlaymode();
    }
    static void Log(string message,string trace,LogType type)
    {
        if(Get("Stage")!="test")return;
        if(message.StartsWith("PRESSURE REGULATOR SMOKE TEST PASSED"))Set("Combat","PASSED");
        else if(message.StartsWith("PRESSURE REGULATOR SMOKE TEST FAILED"))Set("Combat",message);
        else if(message.StartsWith("Regulator test: "))Set("Log",Get("Log")+message+"\n");
    }
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Save isolation lost");
            if(Get("Stage")=="entry"){ready=EditorApplication.timeSinceStartup+1.5;deadline=ready+120;Set("Stage","prepare");}
            if(Get("Stage")=="prepare"&&EditorApplication.timeSinceStartup>=ready)
            {
                Set("Stage","test");
                if(!EditorApplication.ExecuteMenuItem("Tools/Scene Map/Smoke Test Pressure Regulator"))throw new InvalidOperationException("Original Regulator fixture refused start");
            }
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Regulator witness timeout");
            if(Get("Stage")!="test")return;
            var boss=UnityEngine.Object.FindAnyObjectByType<PressureRegulator>();
            if(boss==null)return;
            var skin=boss.GetComponentInChildren<SpriteSkin>();
            if(skin==null)return;skin.alwaysUpdate=true;if(!skin.HasCurrentDeformedVertices())return;
            var needle=boss.GetComponentsInChildren<SpriteRenderer>().FirstOrDefault(s=>s.name=="Pressure dial needle");
            if(needle==null)throw new InvalidOperationException("Missing mechanical pressure needle");
            string key=(boss.IsEnraged?"High-":"Normal-")+boss.Stage;
            if(Get("Report").Contains(key+":"))return;
            if(boss.Stage!=PressureRegulator.EncounterStage.Awaiting&&boss.VisualStageRemaining<.05f)return;
            var data=skin.GetDeformedVertexPositionData().ToArray();
            if(data.Length<550)throw new InvalidOperationException("Mechanical rig did not retain full vertex mesh");
            var viewport=Camera.main!=null?Camera.main.WorldToViewportPoint(boss.transform.position):Vector3.zero;
            bool visible=viewport.x>=.05f&&viewport.x<=.95f&&viewport.y>=.05f&&viewport.y<=.95f;
            if(!visible&&boss.Stage!=PressureRegulator.EncounterStage.Warning)return;
            Set("Report",Get("Report")+$"{key}: {data.Length} deformed vertices; shoulder {skin.boneTransforms[1].localEulerAngles.z:F2} degrees; needle {needle.transform.localEulerAngles.z:F2} degrees; lane count {boss.WarningCenters.Count}\n");
            if(visible)ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+key+".png");
        }
        catch(Exception e){Set("Combat","FAILED: "+e);EditorApplication.ExitPlaymode();}
    }
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")==""||s!=PlayModeStateChange.EnteredEditMode)return;
        string result=Get("Combat"),visual=Get("Report");
        bool pass=result=="PASSED"&&visual.Contains("Normal-Warning:")&&visual.Contains("Normal-Steam:")&&visual.Contains("Normal-Venting:")&&visual.Contains("High-Warning:")&&visual.Contains("High-Steam:");
        var report=Get("Folder")+"/report.md";
        File.WriteAllText(report,"# Mechanical Regulator phase motion and original boss regression\n\n"+(pass?"PASSED":"FAILED or incomplete witness")+"\n\nCombat: "+result+"\n\n"+visual+"\n"+Get("Log")+"\nExisting original test uses real controller sword and steam contact; synthetic threshold and finishing damage, death/retry are fixture operations, not an all-sword clear.\n");
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");
        string prior=Get("Prior");Set("Stage","");
        if(pass)Debug.Log("REGULATOR ANIMATION PASSED "+report);else Debug.LogError("REGULATOR ANIMATION incomplete "+report);
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior);};
    }
}
#endif


