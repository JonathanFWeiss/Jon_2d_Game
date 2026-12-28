#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

[InitializeOnLoad] public static class RegionalRangedQA
{
    const string P="BreakfastWar.RegionalRangedQA.",K="BreakfastWar.QA.SaveRoot";
    static readonly string[] Scenes={"SyrupworksPumpHall","HarvestReceivingHall","SyrupworksPressureLock"};
    static readonly string[] Menus={"Tools/Scene Map/Smoke Test Pressure Regulator","Tools/Room Design/Smoke Test Harvestworks Mechanics","Tools/Scene Map/Smoke Test Reservoir Current Combat and Dry Route"};
    static readonly string[] Results={"PRESSURE REGULATOR SMOKE TEST","HARVESTWORKS MECHANICS SMOKE TEST","COUNTERFLOW RESERVOIR CURRENT COMBAT DRY SMOKE TEST"};
    static readonly RegionalAttackArt.Kind[] Kinds={RegionalAttackArt.Kind.Steam,RegionalAttackArt.Kind.Scanner,RegionalAttackArt.Kind.Ripple};
    static double ready,end,sample;
    static int Index{get=>SessionState.GetInt(P+"Index",0);set=>SessionState.SetInt(P+"Index",value);}
    static string Get(string k)=>SessionState.GetString(P+k,"");static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static RegionalRangedQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;Application.logMessageReceived+=Log;}
    [MenuItem("Tools/Enemy Animation/Run Regional Ranged Effect Combat Batch")]
    static void Start(){StartRange(0,2);}
    [MenuItem("Tools/Enemy Animation/Retry Regional Scanner Only")]
    static void ScannerOnly(){StartRange(1,1);}
    static void StartRange(int first,int last){CampaignCheckpointAudit.Clean();SessionState.SetInt(P+"Last",last);Set("Prior",SceneManager.GetActiveScene().path);Set("Folder","Docs/RegionalRangedQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));Set("Batch","");Index=first;StartCase();}
    static void StartCase()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Clean isolated state required");
        string root=Path.Combine(Path.GetTempPath(),"BreakfastWar-RegionalRanged-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);Set("Root",root);Set("Stage","entry");Set("Result","");Set("Seen","");Set("Visible","");Set("Log","");
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/"+Scenes[Index]+".unity");EditorApplication.EnterPlaymode();
    }
    static void Log(string m,string trace,LogType t){if(Get("Stage")!="test")return;var p=Results[Index];if(m.StartsWith(p+" PASSED"))Set("Result","PASSED");else if(m.StartsWith(p+" FAILED"))Set("Result",m);if(m.Contains(" QA:")||m.StartsWith(p))Set("Log",Get("Log")+m+"\n");}
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root"))throw new InvalidOperationException("Disposable root guard");
            if(Get("Stage")=="entry"){ready=EditorApplication.timeSinceStartup+1.1;end=ready+500;Set("Stage","prepare");}
            if(Get("Stage")=="prepare"&&EditorApplication.timeSinceStartup>=ready){Set("Stage","test");if(!EditorApplication.ExecuteMenuItem(Menus[Index]))throw new InvalidOperationException("Original test did not launch");}
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("Regional test deadline");
            if(Get("Stage")!="test"||EditorApplication.timeSinceStartup<sample)return;sample=EditorApplication.timeSinceStartup+.055;
            foreach(var a in UnityEngine.Object.FindObjectsByType<RegionalAttackArt>(FindObjectsSortMode.None).Where(o=>o.AttackKind==Kinds[Index]))
            {
                if(a.CurrentSprite==null)continue;if(a.GetComponentsInChildren<Collider2D>().Length!=0||a.GetComponentsInChildren<Rigidbody2D>().Length!=0)throw new InvalidOperationException("New effect owns unexpected physics");
                string n=a.CurrentSprite.name+"\n";if(!Get("Seen").Contains(n))Set("Seen",Get("Seen")+n);
                if(Camera.main!=null&&Get("Visible")==""){var v=Camera.main.WorldToViewportPoint(a.transform.position);if(v.x>.06f&&v.x<.94f&&v.y>.06f&&v.y<.94f&&v.z>0){Set("Visible",n);ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+Kinds[Index]+".png");}}
            }
        }catch(Exception e){Set("Result","FAILED: "+e);EditorApplication.ExitPlaymode();}
    }
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")==""||s!=PlayModeStateChange.EnteredEditMode)return;
        int frames=Get("Seen").Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).Length;
        bool pass=Get("Result")=="PASSED"&&frames>=3&&Get("Visible")!="";var outcome=Kinds[Index]+(pass?" PASSED":" FAILED or incomplete");
        string report=Get("Folder")+"/"+Kinds[Index]+"-report.md";File.WriteAllText(report,"# "+outcome+"\nCombat: "+Get("Result")+"\nActual animated frames: "+frames+"\nVisible: "+Get("Visible")+"\n"+Get("Seen")+"\n"+Get("Log"));
        Set("Batch",Get("Batch")+outcome+"\n");File.WriteAllText(Get("Folder")+"/batch.md",Get("Batch"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");var result=Get("Result");Set("Stage","");
        if(pass)Debug.Log("REGIONAL RANGED "+outcome+" "+report);else Debug.LogError("REGIONAL RANGED "+outcome+" "+report);
        if(Index<SessionState.GetInt(P+"Last",2)&&result!=""){Index++;EditorApplication.delayCall+=StartCase;}
        else{string prior=Get("Prior");EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior);};}
    }
}
#endif