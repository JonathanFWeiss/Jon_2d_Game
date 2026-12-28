#if UNITY_EDITOR
using System;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

/// <summary>Observe each original input/combat regression independently in
/// disposable save roots. Captures actual rendered meshes and combat state.</summary>
[InitializeOnLoad]
public static class RegionalArmorAnimationQA
{
    const string P="BreakfastWar.RegionalArmorQA.",K="BreakfastWar.QA.SaveRoot";
    static readonly string[] Names={"Shell","Ticker","Sailback"};
    static readonly string[] StartScene={"Castle8","GarrisonFloodedBarracks","YeastRestOven"};
    static readonly string[] Menus={"Tools/Scene Map/Smoke Test Aqueduct Flood and Combat","Tools/Adventure QA/Smoke Test Roofworks Combat and Main Roofs","Tools/Adventure QA/Smoke Test Chimneys Primary"};
    static readonly string[] Result={"AQUEDUCT FLOOD COMBAT SMOKE TEST ","ROOFWORKS COMBAT MAIN ROOFS SMOKE TEST ","CHIMNEYS PRIMARY SMOKE TEST "};
    static readonly string[] Prefix={"Aqueduct QA:","Roofworks QA:","Chimneys QA:"};
    static int observed,lastState;static float phaseStarted;static double ready,deadline;
    static Vector3[] prev;static float firstClapper;
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static int Case=>SessionState.GetInt(P+"Case",0);
    static RegionalArmorAnimationQA(){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Run isolated Shell Ticker Sailback batch")]
    static void Start()=>StartBatch(0);
    [MenuItem("Tools/Enemy Animation/Run isolated Ticker clapper and Sailback retest")]
    static void Retest()=>StartBatch(1);
    [MenuItem("Tools/Enemy Animation/Run isolated Sailback-only retest")]
    static void SailRetest()=>StartBatch(2);
    static void StartBatch(int first)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode");
        Set("Original",SceneManager.GetActiveScene().path);
        string folder="Docs/RegionalArmorMotionQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss");Directory.CreateDirectory(folder);Set("Folder",folder);Set("Batch","");
        StartCase(first);
    }
    static void StartCase(int k)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Cannot start independent case");
        string root=Path.Combine(Path.GetTempPath(),"BreakfastWar-RegionalArmorQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        SessionState.SetInt(P+"Case",k);Set("Root",root);Set("Stage","entry");Set("Combat","");Set("Log","");Set("Visual","");Set("Clapper","");
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/"+StartScene[k]+".unity");EditorApplication.EnterPlaymode();
    }
    static void Log(string msg,string trace,LogType type)
    {
        if(Get("Stage")!="test")return;int k=Case;
        if(msg.StartsWith(Result[k]+"PASSED"))Set("Combat","PASSED");else if(msg.StartsWith(Result[k]+"FAILED"))Set("Combat",msg);
        else if(msg.StartsWith(Prefix[k]))Set("Log",Get("Log")+msg+"\n");
    }
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Save isolation lost");
            if(Get("Stage")=="entry"){observed=0;lastState=-1;prev=null;ready=EditorApplication.timeSinceStartup+1.5;deadline=ready+450;Set("Stage","prepare");}
            int k=Case;if(Get("Stage")=="prepare"&&EditorApplication.timeSinceStartup>=ready){Set("Stage","test");if(!EditorApplication.ExecuteMenuItem(Menus[k]))throw new InvalidOperationException("Original test launch failed");}
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Regional case deadline");if(Get("Stage")!="test")return;
            var shell=k==0?UnityEngine.Object.FindObjectsByType<CastleSluiceShell>().FirstOrDefault(x=>x.name=="West Sluice Shell"):null;
            var ticker=k==1?UnityEngine.Object.FindObjectsByType<GarrisonBelfryTicker>().FirstOrDefault(x=>x.name=="Street Belfry Ticker"):null;
            var sail=k==2?UnityEngine.Object.FindObjectsByType<YeastSailback>().FirstOrDefault(x=>x.name=="Arrival Sailback"):null;
            EnemyBase enemy=shell!=null?shell:(ticker!=null?ticker:(EnemyBase)sail);
            if(enemy==null)return;var skin=enemy.GetComponentInChildren<SpriteSkin>();if(skin==null)return;skin.alwaysUpdate=true;
            if(!skin.HasCurrentDeformedVertices())return;
            int state=shell!=null?(int)shell.Phase:ticker!=null?(int)ticker.Phase:(int)sail.Phase;
            string label=shell!=null?shell.Phase.ToString():ticker!=null?ticker.Phase.ToString():sail.Phase.ToString();
            if(state!=lastState){lastState=state;phaseStarted=Time.time;}
            if(ticker!=null&&state==2)
            {
                var liveClapper=ticker.GetComponentsInChildren<SpriteRenderer>().FirstOrDefault(r=>r.name=="Moving clapper");
                if(liveClapper!=null)
                {
                    Vector2 cord=ticker.LockedOrigin+Vector2.up*.70f-ticker.ClapperPosition;
                    float aim=Mathf.Atan2(cord.y,cord.x)*Mathf.Rad2Deg-90,angle=liveClapper.transform.eulerAngles.z;
                    if(Mathf.Abs(Mathf.DeltaAngle(aim,angle))>2)throw new InvalidOperationException("Clapper cap does not follow its real cord");
                    if(Get("Clapper")==""){firstClapper=angle;Set("Clapper",$"First angle {angle:F2}");}
                    else if(!Get("Clapper").Contains("Changing")&&Mathf.Abs(Mathf.DeltaAngle(firstClapper,angle))>12)
                    {Set("Clapper",Get("Clapper")+$"; Changing angle {angle:F2}");ScreenCapture.CaptureScreenshot(Get("Folder")+"/Ticker-ActualCord.png");}
                }
            }
            if((observed&(1<<state))!=0||Time.time-phaseStarted<(state==2?.075f:.16f)||RoomTransition.IsRoomTransitionInProgress)return;
            if(ticker!=null&&state==2){var clapper=ticker.GetComponentsInChildren<SpriteRenderer>().SingleOrDefault(r=>r.name=="Moving clapper");if(clapper==null||clapper.sprite==null||clapper.sprite.name!="Original bronze alarm clapper"||Vector2.Distance(clapper.transform.position,ticker.ClapperPosition)>.05f)throw new InvalidOperationException("Clapper art must follow the exact real sweep position");}
            var pose=skin.GetDeformedVertexPositionData().ToArray();if(pose.Length<800)throw new InvalidOperationException("Expected original articulated mesh");
            if(prev!=null&&pose.Zip(prev,(a,b)=>(a-b).sqrMagnitude).Max()<.000005f)return;
            observed|=1<<state;prev=pose;Set("Visual",Get("Visual")+$"{label}: {pose.Length} deformed vertices, primary part angle {skin.boneTransforms[1].localEulerAngles.z:F2}\n");
            var see=Camera.main!=null?Camera.main.WorldToViewportPoint(enemy.transform.position):Vector3.zero;
            if(see.x>.015f&&see.x<.985f&&see.y>.015f&&see.y<.985f)ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+Names[k]+"-"+label+".png");
        }
        catch(Exception e){Set("Combat","FAILED: "+e);EditorApplication.ExitPlaymode();}
    }
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")==""||s!=PlayModeStateChange.EnteredEditMode)return;
        int k=Case;string visual=Get("Visual"),combat=Get("Combat");
        bool pass=combat=="PASSED"&&visual.Contains(k==2?"Warning:":"Warn:")&&visual.Contains(k==2?"Dive:":k==0?"Shove:":"Swing:")&&visual.Contains(k==2?"Recovery:":"Recover:")&&(k!=1||Get("Clapper").Contains("Changing"));
        string outcome=Names[k]+(pass?" PASSED":" FAILED or incomplete");string report=Get("Folder")+"/"+Names[k]+"-report.md";
        File.WriteAllText(report,"# "+outcome+"\n\nCombat: "+combat+"\n\n"+visual+"\nClapper flight: "+Get("Clapper")+"\n"+Get("Log"));string combined=Get("Batch")+outcome+"\n";Set("Batch",combined);File.WriteAllText(Get("Folder")+"/batch.md",combined);
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");Set("Stage","");
        if(pass)Debug.Log("REGIONAL ARMOR "+outcome+" "+report);else Debug.LogError("REGIONAL ARMOR "+outcome+" "+report);
        if(k<Names.Length-1&&!string.IsNullOrEmpty(combat))EditorApplication.delayCall+=()=>StartCase(k+1);
        else{string original=Get("Original");EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original);};}
    }
}
#endif
