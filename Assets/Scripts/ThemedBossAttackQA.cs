#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEngine.SceneManagement;
using UnityEditor.SceneManagement;

/// <summary>Actual boss launch/phase visual witness plus original complete
/// combat regressions. No boss state or victory is granted by the wrapper.</summary>
[InitializeOnLoad] public static class ThemedBossAttackQA
{
    const string P="BreakfastWar.ThemedBossAttackQA.",K="BreakfastWar.QA.SaveRoot";
    static readonly string[] Scene={"Castle6","SyrupworksCounterflowReservoir","HarvestPersonnelOffice","YeastSporeHollows","ArchiveErasedAnnex","ArchiveQuillCourt"};
    static readonly string[] Menus={"Tools/Adventure QA/Smoke Test Bell Foundry Combat","Tools/Adventure QA/Smoke Test Decanting Guardian","Tools/Scene Map/Smoke Test Reject Foundry Combat","Tools/Scene Map/Smoke Test Starter Vault Combat","Tools/Archive/Smoke Test Bindery Combat","Tools/Archive/Smoke Test Stacker Progression"};
    static readonly string[] Results={"BELL FOUNDRY COMBAT SMOKE TEST","DECANTING GUARDIAN SMOKE TEST","REJECT FOUNDRY COMBAT SMOKE TEST","STARTER VAULT COMBAT SMOKE TEST","SEALED BINDERY COMBAT SMOKE TEST","ARCHIVE STACKER SMOKE TEST"};
    static readonly ThemedBossAttackArt.Kind[] Kinds={ThemedBossAttackArt.Kind.Bell,ThemedBossAttackArt.Kind.SyrupFront,ThemedBossAttackArt.Kind.Counterweight,ThemedBossAttackArt.Kind.CultureWave,ThemedBossAttackArt.Kind.InkRibbon,ThemedBossAttackArt.Kind.Fork};
    static double ready,deadline,sample;
    static int Index{get=>SessionState.GetInt(P+"Index",0);set=>SessionState.SetInt(P+"Index",value);}
    static string Get(string k)=>SessionState.GetString(P+k,"");static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static ThemedBossAttackQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;Application.logMessageReceived+=Log;}
    [MenuItem("Tools/Enemy Animation/Run Themed Boss Attack Visual and Battle Suite")]
    static void Start()=>StartRange(false);
    [MenuItem("Tools/Enemy Animation/Retry Themed Decanter Keeper Redactor Battles")]
    static void RetryThree()=>StartRange(true);
    [MenuItem("Tools/Enemy Animation/Retry Themed Redactor Battle Only")]
    static void RedactorOnly()=>StartRange(true,4);
    static void StartRange(bool retry,int initial=0)
    {
        CampaignCheckpointAudit.Clean();Set("Prior",SceneManager.GetActiveScene().path);Set("Folder","Docs/ThemedBossAttackQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));Set("Batch","");SessionState.SetBool(P+"Retry",retry);Index=initial==4?4:retry?1:0;StartCase();
    }
    static void StartCase()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated state");
        string root=Path.Combine(Path.GetTempPath(),"BreakfastWar-ThemedBossAttack-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Stage","entry");Set("Result","");Set("Seen","");Set("Visible","");Set("Log","");
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/"+Scene[Index]+".unity");EditorApplication.EnterPlaymode();
    }
    static void Log(string msg,string trace,LogType t)
    {
        if(Get("Stage")!="test")return;string p=Results[Index];
        if(msg.StartsWith(p+" PASSED"))Set("Result","PASSED");
        else if(msg.StartsWith(p+" FAILED"))Set("Result",msg);
        if(msg.Contains(" QA:")||msg.StartsWith("UNIQUE BOSS TROPHY")||msg.StartsWith(p))Set("Log",Get("Log")+msg+"\n");
    }
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root"))throw new InvalidOperationException("Disposable save root guard");
            if(Get("Stage")=="entry"){ready=EditorApplication.timeSinceStartup+1.2;deadline=ready+520;Set("Stage","prepare");}
            if(Get("Stage")=="prepare"&&EditorApplication.timeSinceStartup>=ready){Set("Stage","test");if(!EditorApplication.ExecuteMenuItem(Menus[Index]))throw new InvalidOperationException("Original boss test failed to launch");}
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Battle deadline");
            if(Get("Stage")!="test"||EditorApplication.timeSinceStartup<sample)return;sample=EditorApplication.timeSinceStartup+.075;
            var arts=UnityEngine.Object.FindObjectsByType<ThemedBossAttackArt>(FindObjectsSortMode.None).Where(a=>a.AttackKind==Kinds[Index]);
            foreach(var art in arts)
            {
                var sprite=art.RenderedSprite;if(sprite==null)continue;
                if(art.GetComponentsInChildren<Collider2D>().Length!=0||art.GetComponentsInChildren<Rigidbody2D>().Length!=0)throw new InvalidOperationException("Attack decoration unexpectedly has collision");
                string token=sprite.name+"\n";if(!Get("Seen").Contains(token))Set("Seen",Get("Seen")+token);
                var cam=Camera.main;if(cam!=null&&Get("Visible")=="")
                {
                    var b=art.GetComponent<SpriteRenderer>().bounds;
                    var view=cam.WorldToViewportPoint(b.center);
                    if(view.x>.06f&&view.x<.94f&&view.y>.06f&&view.y<.94f&&view.z>0){Set("Visible",sprite.name);ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+Kinds[Index]+".png");}
                }
            }
        }
        catch(Exception e){Set("Result","FAILED: "+e);EditorApplication.ExitPlaymode();}
    }
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")==""||s!=PlayModeStateChange.EnteredEditMode)return;
        int frames=Get("Seen").Split(new[]{'\n'},StringSplitOptions.RemoveEmptyEntries).Length;
        bool pass=Get("Result")=="PASSED"&&frames>=3&&Get("Visible")!="";
        string outcome=Kinds[Index]+(pass?" PASSED":" FAILED or incomplete");
        string report=Get("Folder")+"/"+Kinds[Index]+"-report.md";
        File.WriteAllText(report,"# "+outcome+"\n\nCombat: "+Get("Result")+"\nDistinct animated sprite frames: "+frames+"\nVisible actual attack: "+Get("Visible")+"\n\n"+Get("Seen")+"\n"+Get("Log"));
        Set("Batch",Get("Batch")+outcome+"\n");File.WriteAllText(Get("Folder")+"/batch.md",Get("Batch"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");
        string result=Get("Result");Set("Stage","");
        if(pass)Debug.Log("THEMED BOSS ATTACK "+outcome+" "+report);else Debug.LogError("THEMED BOSS ATTACK "+outcome+" "+report);
        int nextCase=SessionState.GetBool(P+"Retry",false)?(Index==1?3:Index==3?4:Kinds.Length):Index+1;if(nextCase<Kinds.Length&&!string.IsNullOrEmpty(result)){Index=nextCase;EditorApplication.delayCall+=StartCase;}
        else{string original=Get("Prior");EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original);};}
    }
}
#endif