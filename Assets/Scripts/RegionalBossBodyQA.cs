#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;
using UnityEngine.U2D.Animation;

[InitializeOnLoad] public static class RegionalBossBodyQA
{
    const string P="BreakfastWar.RegionalBossBodyQA.",K="BreakfastWar.QA.SaveRoot";
    static readonly string[] Scene={"ArchiveQuillCourt","YeastSporeHollows","HarvestPersonnelOffice","ArchiveErasedAnnex","Castle6","SyrupworksCounterflowReservoir","GarrisonEastMillRoof"};
    static readonly string[] Menus={"Tools/Archive/Smoke Test Stacker Progression","Tools/Scene Map/Smoke Test Starter Vault Combat","Tools/Scene Map/Smoke Test Reject Foundry Combat","Tools/Archive/Smoke Test Bindery Combat","Tools/Adventure QA/Smoke Test Bell Foundry Combat","Tools/Adventure QA/Smoke Test Decanting Guardian","Tools/Adventure QA/Smoke Test East Mill Brindle Duel"};
    static readonly string[] Results={"ARCHIVE STACKER SMOKE TEST","STARTER VAULT COMBAT SMOKE TEST","REJECT FOUNDRY COMBAT SMOKE TEST","SEALED BINDERY COMBAT SMOKE TEST","BELL FOUNDRY COMBAT SMOKE TEST","DECANTING GUARDIAN SMOKE TEST","EAST MILL BRINDLE DUEL SMOKE TEST"};
    static readonly RegionalBossBodyMotion.Kind[] Kinds={RegionalBossBodyMotion.Kind.Stacker,RegionalBossBodyMotion.Kind.Keeper,RegionalBossBodyMotion.Kind.Reclaimer,RegionalBossBodyMotion.Kind.Redactor,RegionalBossBodyMotion.Kind.Bellwright,RegionalBossBodyMotion.Kind.Decanter,RegionalBossBodyMotion.Kind.Brindle};
    static readonly string[][] Required={new[]{"Warning","Sweep","Reload","Exposed"},new[]{"Coil","Spread","Recover"},new[]{"Warning","Falling","BrakeWindow","Exposed"},new[]{"LowWarning","LowSweep","HighWarning","HighSweep","Impressions","Exposed"},new[]{"ArcWarning","ArcSwing","TuneWindow","Exposed"},new[]{"Warning","Sweep","Draining","Exposed"},new[]{"Chalk","Dropping","Exposed","Yielded"}};
    static double ready,deadline,sample;static string lastPhase;static float phaseStart;static Vector3[] prev;
    static int Index{get=>SessionState.GetInt(P+"Index",0);set=>SessionState.SetInt(P+"Index",value);}
    static string Get(string k)=>SessionState.GetString(P+k,"");static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static RegionalBossBodyQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;Application.logMessageReceived+=Log;}
    [MenuItem("Tools/Enemy Animation/Run Stacker Keeper Reclaimer Body Motion Battles")]
    static void Start()=>StartRange(0,2);
    [MenuItem("Tools/Enemy Animation/Retry Stacker Body Motion Only")] static void One()=>StartRange(0,0);
    [MenuItem("Tools/Enemy Animation/Retry Keeper Body Motion Only")] static void Two()=>StartRange(1,1);
    [MenuItem("Tools/Enemy Animation/Retry Reclaimer Body Motion Only")] static void Three()=>StartRange(2,2);
    [MenuItem("Tools/Enemy Animation/Run Redactor Bellwright Decanter Brindle Body Battles")] static void Four()=>StartRange(3,6);
    [MenuItem("Tools/Enemy Animation/Retry Redactor Body Motion Only")] static void R()=>StartRange(3,3);
    [MenuItem("Tools/Enemy Animation/Retry Bellwright Body Motion Only")] static void B()=>StartRange(4,4);
    [MenuItem("Tools/Enemy Animation/Retry Decanter Body Motion Only")] static void D()=>StartRange(5,5);
    [MenuItem("Tools/Enemy Animation/Retry Brindle Body Motion Only")] static void C()=>StartRange(6,6);
    static void StartRange(int first,int last)
    {
        CampaignCheckpointAudit.Clean();Set("Prior",SceneManager.GetActiveScene().path);Set("Folder","Docs/RegionalBossBodyQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));Set("Batch","");SessionState.SetInt(P+"Last",last);Index=first;StartCase();
    }
    static void StartCase()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated state");
        string root=Path.Combine(Path.GetTempPath(),"BreakfastWar-RegionalBossBody-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Stage","entry");Set("Result","");Set("Seen","");Set("Visible","");Set("Log","");Set("Second","");Set("Hidden","");lastPhase="";prev=null;
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/"+Scene[Index]+".unity");EditorApplication.EnterPlaymode();
    }
    static void Log(string msg,string trace,LogType t)
    {
        if(Get("Stage")!="test")return;string p=Results[Index];
        if(msg.StartsWith(p+" PASSED"))Set("Result","PASSED");else if(msg.StartsWith(p+" FAILED"))Set("Result",msg);
        if(msg.Contains(" QA:")||msg.StartsWith("UNIQUE BOSS TROPHY")||msg.StartsWith(p))Set("Log",Get("Log")+msg+"\n");
    }
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root"))throw new InvalidOperationException("Disposable save root guard");
            if(Get("Stage")=="entry"){ready=EditorApplication.timeSinceStartup+1.2;deadline=ready+520;Set("Stage","prepare");lastPhase="";prev=null;}
            if(Get("Stage")=="prepare"&&EditorApplication.timeSinceStartup>=ready){Set("Stage","test");if(!EditorApplication.ExecuteMenuItem(Menus[Index]))throw new InvalidOperationException("Original boss test failed to launch");}
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Battle deadline");
            if(Get("Stage")!="test"||EditorApplication.timeSinceStartup<sample)return;sample=EditorApplication.timeSinceStartup+.03;
            var art=UnityEngine.Object.FindObjectsByType<RegionalBossBodyMotion>().FirstOrDefault(a=>a.BossKind==Kinds[Index]);if(art==null||art.Skin==null)return;if(Index==6&&art.PhaseName=="Locked"){if(!art.Active&&!art.Skin.GetComponent<SpriteRenderer>().enabled&&!art.Skin.transform.parent.GetComponent<SpriteRenderer>().enabled)Set("Hidden","yes");return;}if(!art.Active)return;
            var skin=art.Skin;string current=art.PhaseName;if(art.SecondPhase&&Required[Index].Contains(current))Set("Second","yes");if(Required[Index].All(x=>Get("Seen").Contains(x+":"))&&Get("Visible")!=""){skin.alwaysUpdate=false;return;}skin.alwaysUpdate=true;if(!skin.HasCurrentDeformedVertices())return;
            if(skin.GetComponentsInChildren<Collider2D>().Length!=0||skin.GetComponentsInChildren<Rigidbody2D>().Length!=0)throw new InvalidOperationException("Render rig unexpectedly has physics");
            string phase=art.PhaseName;if(phase!=lastPhase){lastPhase=phase;phaseStart=Time.time;}
            if(art.SecondPhase&&Required[Index].Contains(phase))Set("Second","yes");
            if(!Required[Index].Contains(phase)||Get("Seen").Contains(phase+":")||Time.time-phaseStart<.10f)return;
            var pose=skin.GetDeformedVertexPositionData().ToArray();
            if(pose.Length<900)throw new InvalidOperationException("Original artwork is not articulated");
            float change=prev==null?1:prev.Zip(pose,(a,b)=>(a-b).sqrMagnitude).Max();if(change<.000001f)return;
            Set("Seen",Get("Seen")+$"{phase}: {pose.Length} live deformed vertices; changed by {change:F6}\n");prev=pose;
            var cam=Camera.main;if(cam==null||Get("Visible")!="")return;var v=cam.WorldToViewportPoint(skin.GetComponent<SpriteRenderer>().bounds.center);if(v.x>.04f&&v.x<.96f&&v.y>.04f&&v.y<.96f&&v.z>0){Set("Visible",Get("Visible")+phase+"\n");ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+Kinds[Index]+"-"+phase+".png");}
        }
        catch(Exception e){Set("Result","FAILED: "+e);EditorApplication.ExitPlaymode();}
    }
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")==""||s!=PlayModeStateChange.EnteredEditMode)return;
        string seen=Get("Seen");bool pass=Get("Result")=="PASSED"&&Required[Index].All(x=>seen.Contains(x+":"))&&Get("Visible")!=""&&Get("Second")=="yes"&&(Index!=6||Get("Hidden")=="yes");
        string outcome=Kinds[Index]+(pass?" PASSED":" FAILED or incomplete");string report=Get("Folder")+"/"+Kinds[Index]+"-report.md";
        File.WriteAllText(report,"# "+outcome+"\n\nCombat: "+Get("Result")+"\nSecond phase witnessed: "+Get("Second")+"\nBrindle hidden locked launch: "+Get("Hidden")+"\nVisible phases: "+Get("Visible")+"\n"+seen+"\n"+Get("Log"));
        Set("Batch",Get("Batch")+outcome+"\n");File.WriteAllText(Get("Folder")+"/batch.md",Get("Batch"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");string result=Get("Result");Set("Stage","");
        if(pass)Debug.Log("REGIONAL BOSS BODY "+outcome+" "+report);else Debug.LogError("REGIONAL BOSS BODY "+outcome+" "+report);
        if(Index<SessionState.GetInt(P+"Last",2)&&!string.IsNullOrEmpty(result)){Index++;EditorApplication.delayCall+=StartCase;}
        else{string original=Get("Prior");EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original);};}
    }
}
#endif
