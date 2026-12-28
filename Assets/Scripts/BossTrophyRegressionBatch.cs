#if UNITY_EDITOR
using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

/// <summary>Runs the three existing complete actual-sword arena witnesses
/// independently. A boss must be genuinely defeated and its physical trophy
/// collected before any case can pass; no personal slot is active.</summary>
[InitializeOnLoad] public static class BossTrophyRegressionBatch
{
    const string P="BreakfastWar.BossTrophyBatch.",K="BreakfastWar.QA.SaveRoot";
    static readonly string[] Scenes={"Castle6","SyrupworksCounterflowReservoir","HarvestPersonnelOffice"};
    static readonly string[] Menus={"Tools/Adventure QA/Smoke Test Bell Foundry Combat","Tools/Adventure QA/Smoke Test Decanting Guardian","Tools/Scene Map/Smoke Test Reject Foundry Combat"};
    static readonly string[] Results={"BELL FOUNDRY COMBAT SMOKE TEST ","DECANTING GUARDIAN SMOKE TEST ","REJECT FOUNDRY COMBAT SMOKE TEST "};
    static readonly string[] Labels={"Guard Bell","Decanter Cell","Reclaimer Heart"};
    static double ready,deadline;
    static int Index{get=>SessionState.GetInt(P+"Index",0);set=>SessionState.SetInt(P+"Index",value);}
    static string Get(string k)=>SessionState.GetString(P+k,"");static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static BossTrophyRegressionBatch(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;Application.logMessageReceived+=Log;}
    [MenuItem("Tools/Player Data/Run Actual Boss Trophy Victory Batch")]
    static void Start()=>StartRange(0,2);
    [MenuItem("Tools/Player Data/Retry Guard Bell Victory Only")]
    static void GuardOnly()=>StartRange(0,0);
    static void StartRange(int first,int last)
    {
        CampaignCheckpointAudit.Clean();Set("Prior",SceneManager.GetActiveScene().path);Set("Folder","Docs/BossTrophyVictoryQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));Set("Batch","");Index=first;SessionState.SetInt(P+"Last",last);StartCase();
    }
    static void StartCase()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated state");
        string root=Path.Combine(Path.GetTempPath(),"BreakfastWar-BossTrophyFight-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);Set("Root",root);Set("State","entry");Set("Result","");Set("Log","");Set("Collected","");
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/"+Scenes[Index]+".unity");EditorApplication.EnterPlaymode();
    }
    static void Log(string msg,string trace,LogType t)
    {
        if(Get("State")!="test")return;
        string p=Results[Index];
        if(msg.StartsWith(p+"PASSED"))Set("Result","PASSED");
        else if(msg.StartsWith(p+"FAILED"))Set("Result",msg);
        if(msg.StartsWith("UNIQUE BOSS TROPHY COLLECTED: "+Labels[Index]))Set("Collected",msg);
        if(msg.Contains("boss trophy")||msg.Contains("boss trophy")||msg.Contains("trophy")||msg.Contains("actual sword")||msg.StartsWith("UNIQUE BOSS TROPHY"))Set("Log",Get("Log")+msg+"\n");
    }
    static void Tick()
    {
        if(Get("State")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root"))throw new InvalidOperationException("Disposable save-root guard");
            if(Get("State")=="entry"){ready=EditorApplication.timeSinceStartup+1.2;deadline=ready+500;Set("State","prepare");}
            if(Get("State")=="prepare"&&EditorApplication.timeSinceStartup>=ready){Set("State","test");if(!EditorApplication.ExecuteMenuItem(Menus[Index]))throw new InvalidOperationException("Original boss test launch failed");}
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Boss combat test deadline");
        }
        catch(Exception e){Set("Result","FAILED: "+e);EditorApplication.ExitPlaymode();}
    }
    static void Play(PlayModeStateChange s)
    {
        if(Get("State")==""||s!=PlayModeStateChange.EnteredEditMode)return;
        bool pass=Get("Result")=="PASSED"&&!string.IsNullOrEmpty(Get("Collected"));string outcome=Labels[Index]+(pass?" PASSED":" FAILED or incomplete");
        string result=Get("Result"),report=Get("Folder")+"/"+Index+"-report.md";
        File.WriteAllText(report,"# "+outcome+"\n\nCombat: "+result+"\nCollection: "+Get("Collected")+"\n\n"+Get("Log"));
        Set("Batch",Get("Batch")+outcome+"\n");File.WriteAllText(Get("Folder")+"/batch.md",Get("Batch"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");Set("State","");
        if(pass)Debug.Log("BOSS TROPHY VICTORY "+outcome+" "+report);else Debug.LogError("BOSS TROPHY VICTORY "+outcome+" "+report);
        if(Index<SessionState.GetInt(P+"Last",2)&&!string.IsNullOrEmpty(result)){Index++;EditorApplication.delayCall+=StartCase;}
        else{string prior=Get("Prior");EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior);};}
    }
}
#endif
