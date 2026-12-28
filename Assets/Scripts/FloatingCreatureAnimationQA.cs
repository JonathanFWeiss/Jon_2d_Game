#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.U2D.Animation;
using UnityEngine.SceneManagement;

/// <summary>Observe the two existing independent live motion/combat scenarios
/// without changing any fixture route, placement, controls, attack or loot.</summary>
[InitializeOnLoad]
public static class FloatingCreatureAnimationQA
{
    const string P="BreakfastWar.FloatingCreatureAnimationQA.",K="BreakfastWar.QA.SaveRoot";
    static double ready,deadline;
    static int observed,lastState;static float phaseStarted;
    static Vector3[] prev;
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static FloatingCreatureAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;Application.logMessageReceived+=Log;}
    [MenuItem("Tools/Enemy Animation/Run isolated Lantern and Warden animation batch")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode.");
        Set("Original",SceneManager.GetActiveScene().path);
        string folder="Docs/FloatingCreatureMotionQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);Set("Folder",folder);Set("Batch","");StartCase("Lantern");
    }
    static void StartCase(string mode)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Cannot start independent regional case");
        string root=Path.Combine(Path.GetTempPath(),"BreakfastWar-FloatingCreatureQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Case",mode);Set("Root",root);Set("Stage","entry");Set("Log","");Set("Combat","");Set("Visual","");
        SessionState.SetString(K,root);
        EditorSceneManager.OpenScene("Assets/Scenes/"+(mode=="Lantern"?"SyrupworksPressureLock":"DropfieldAirmailYards")+".unity");EditorApplication.EnterPlaymode();
    }
    static void Log(string msg,string trace,LogType type)
    {
        if(Get("Stage")!="test")return;
        bool m=Get("Case")=="Lantern";string prefix=m?"COUNTERFLOW RESERVOIR CURRENT COMBAT DRY SMOKE TEST ":"AIRMAIL LOWER GANTRY SMOKE TEST ";
        if(msg.StartsWith(prefix+"PASSED"))Set("Combat","PASSED");
        else if(msg.StartsWith(prefix+"FAILED"))Set("Combat",msg);
        else if(msg.StartsWith(m?"Reservoir QA:":"Airmail QA:"))Set("Log",Get("Log")+msg+"\n");
    }
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Save isolation lost");
            if(Get("Stage")=="entry"){observed=0;lastState=-1;prev=null;ready=EditorApplication.timeSinceStartup+1.5;deadline=ready+390;Set("Stage","prepare");}
            bool m=Get("Case")=="Lantern";
            if(Get("Stage")=="prepare"&&EditorApplication.timeSinceStartup>=ready)
            {
                Set("Stage","test");if(!EditorApplication.ExecuteMenuItem(m?"Tools/Scene Map/Smoke Test Reservoir Current Combat and Dry Route":"Tools/Adventure QA/Smoke Test Airmail Lower and Gantry"))throw new InvalidOperationException("Existing live test failed to launch");
            }
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Floating creature deadline");
            if(Get("Stage")!="test")return;
            EnemyBase creature=m?UnityEngine.Object.FindObjectsByType<SyrupworksSiltLantern>().FirstOrDefault(x=>x.name=="Inlet Silt Lantern"):UnityEngine.Object.FindObjectsByType<DropfieldsRibbonWarden>().FirstOrDefault(x=>x.name=="Arrival mail Warden");
            if(creature==null)return;
            var skin=creature.GetComponentInChildren<SpriteSkin>();if(skin==null)return;skin.alwaysUpdate=true;
            if(!skin.HasCurrentDeformedVertices())return;
            int state=m?(int)((SyrupworksSiltLantern)creature).Phase:(int)((DropfieldsRibbonWarden)creature).Phase;
            var label=m?((SyrupworksSiltLantern)creature).Phase.ToString():((DropfieldsRibbonWarden)creature).Phase.ToString();
            if(state!=lastState){lastState=state;phaseStarted=Time.time;} int flag=1<<state;if((observed&flag)!=0||Time.time-phaseStarted<.18f||RoomTransition.IsRoomTransitionInProgress)return;
            var pose=skin.GetDeformedVertexPositionData().ToArray();
            if(pose.Length<800)throw new InvalidOperationException("Full articulated mesh expected");
            if(prev!=null&&pose.Zip(prev,(a,b)=>(a-b).sqrMagnitude).Max()<.00001f)return;
            observed|=flag;prev=pose;Set("Visual",Get("Visual")+$"{label}: {pose.Length} actual deformed vertices, first articulated part angle {skin.boneTransforms[1].localEulerAngles.z:F2}\n");
            var seen=Camera.main!=null?Camera.main.WorldToViewportPoint(creature.transform.position):Vector3.zero;
            if(seen.x>.01f&&seen.x<.99f&&seen.y>.01f&&seen.y<.99f)ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+Get("Case")+"-"+label+".png");
        }
        catch(Exception e){Set("Combat","FAILED: "+e);EditorApplication.ExitPlaymode();}
    }
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")==""||s!=PlayModeStateChange.EnteredEditMode)return;
        bool m=Get("Case")=="Lantern";string visual=Get("Visual");
        bool pass=Get("Combat")=="PASSED"&&visual.Contains(m?"Glow:":"Warn:")&&visual.Contains(m?"Ripple:":"Swoop:")&&visual.Contains("Recover:");
        var outcome=Get("Case")+(pass?" PASSED":" FAILED or incomplete");
        string report=Get("Folder")+"/"+Get("Case")+"-report.md";
        File.WriteAllText(report,"# "+outcome+"\n\nCombat: "+Get("Combat")+"\n\n"+visual+"\n"+Get("Log"));
        string combined=Get("Batch")+outcome+"\n";Set("Batch",combined);
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");Set("Stage","");
        if(pass)Debug.Log("FLOATING MOTION "+outcome+" "+report);else Debug.LogError("FLOATING MOTION "+outcome+" "+report);
        if(m&&Get("Combat").StartsWith("PASSED"))EditorApplication.delayCall+=()=>StartCase("Warden");
        else
        {
            File.WriteAllText(Get("Folder")+"/batch.md",combined);string original=Get("Original");
            EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original);};
        }
    }
}
#endif

