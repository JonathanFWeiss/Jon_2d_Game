#if UNITY_EDITOR
using System;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

/// <summary>Observe the unmodified actual-input First Stack sword-only
/// encounter and Pancake King's actual lamp/second phase/retry/victory.</summary>
[InitializeOnLoad]
public static class CaptainKingAnimationQA
{
    const string P="BreakfastWar.CaptainKingArtQA.",K="BreakfastWar.QA.SaveRoot";
    static double ready,deadline;static int seen,prior;static float phaseStart;
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static bool King=>SessionState.GetBool(P+"King",false);
    static CaptainKingAnimationQA(){EditorApplication.update+=Tick;Application.logMessageReceived+=Log;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Run isolated First Stack and King animation batch")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode");
        Set("Prior",SceneManager.GetActiveScene().path);Set("Folder","Docs/CaptainKingAnimationQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));Set("Batch","");StartCase(false);
    }
    static void StartCase(bool king)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Cannot begin independent case");
        string root=Path.Combine(Path.GetTempPath(),"BreakfastWar-CaptainKingArtQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        SessionState.SetBool(P+"King",king);Set("Root",root);Set("Stage","entry");Set("Combat","");Set("Log","");Set("Visual","");SessionState.SetString(K,root);
        EditorSceneManager.OpenScene("Assets/Scenes/"+(king?"DropfieldRoyalDispatch":"Castle3")+".unity");EditorApplication.EnterPlaymode();
    }
    static void Log(string msg,string trace,LogType t)
    {
        if(Get("Stage")!="test")return;
        string result=King?"PANCAKE KING FLIGHT SMOKE TEST ":"FIRST STACK REAL SWORD WITNESS SMOKE TEST ";
        if(msg.StartsWith(result+"PASSED"))Set("Combat","PASSED");else if(msg.StartsWith(result+"FAILED"))Set("Combat",msg);
        else if(msg.StartsWith(King?"Royal flight test:":"FIRST STACK REAL SWORD WITNESS SMOKE TEST:"))Set("Log",Get("Log")+msg+"\n");
    }
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Save isolation lost");
            if(Get("Stage")=="entry"){seen=0;prior=-1;ready=EditorApplication.timeSinceStartup+1.4;deadline=ready+270;Set("Stage","prepare");}
            if(Get("Stage")=="prepare"&&EditorApplication.timeSinceStartup>=ready){Set("Stage","test");if(!EditorApplication.ExecuteMenuItem(King?"Tools/Room Design/Smoke Test Pancake King Flight":"Tools/Adventure QA/Smoke Test First Stack Real Sword Witness"))throw new InvalidOperationException("Original test launch failed");}
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Encounter deadline");if(Get("Stage")!="test")return;
            if(King)ObserveKing();else ObserveCaptain();
        }
        catch(Exception e){Set("Combat","FAILED: "+e);EditorApplication.ExitPlaymode();}
    }
    static void Record(EnemyBase b,string label,int bit,string detail)
    {
        seen|=1<<bit;Set("Visual",Get("Visual")+label+": "+detail+"\n");
        var see=Camera.main!=null?Camera.main.WorldToViewportPoint(b.transform.position):Vector3.zero;
        if(see.x>.01f&&see.x<.99f&&see.y>.01f&&see.y<.99f&&!RoomTransition.IsRoomTransitionInProgress)ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+(King?"King-":"Captain-")+label+".png");
    }
    static void ObserveCaptain()
    {
        var b=UnityEngine.Object.FindAnyObjectByType<BossBase>();if(b==null)return;var motion=b.GetComponent<FirstStackCaptainMotion>();var rules=b.GetComponent<FirstStackCaptainRules>();if(motion==null||!motion.Active||rules==null)return;
        var skin=b.GetComponentInChildren<SpriteSkin>();if(skin==null)return;skin.alwaysUpdate=true;if(!skin.HasCurrentDeformedVertices())return;
        int phase=Mathf.Clamp(b.CurrentPhaseIndex,0,1);var state=b.CurrentState;float e=b.CurrentStateElapsed;
        int bit=-1;string label="";
        if(state==BossBase.BossBehaviorState.Attack&&e>.20f&&!rules.ContactWindowLive&&motion.VisualClip=="Attack"&&motion.VisualFrame>=1&&motion.VisualFrame<8){bit=phase*4;label="Phase"+phase+"-Windup";}
        else if(state==BossBase.BossBehaviorState.Attack&&rules.ContactWindowLive&&e>rules.VisualSwingWindup+.07f&&motion.VisualFrame>=8){bit=phase*4+1;label="Phase"+phase+"-Swing";}
        else if(state==BossBase.BossBehaviorState.Recovery&&e>.15f&&motion.VisualClip=="Stand"){bit=phase*4+2;label="Phase"+phase+"-Recovery";}
        else if((state==BossBase.BossBehaviorState.GroundCharge||state==BossBase.BossBehaviorState.JumpAttack)&&e>.10f&&motion.VisualClip=="Walk"){bit=phase*4+3;label="Phase"+phase+"-Movement";}
        if(bit<0||(seen&(1<<bit))!=0)return;int length=skin.GetDeformedVertexPositionData().Count();if(length<500)throw new InvalidOperationException("Articulated Captain frame missing");
        Record(b,label,bit,$"actual {state}, contact live={rules.ContactWindowLive}, frame {motion.VisualFrame}, {length} vertices");
    }
    static void ObserveKing()
    {
        var b=UnityEngine.Object.FindAnyObjectByType<PancakeKingFlight>();if(b==null)return;
        var skin=b.GetComponentInChildren<SpriteSkin>();if(skin==null)return;skin.alwaysUpdate=true;if(!skin.HasCurrentDeformedVertices())return;
        int state=(int)b.Stage;if(state!=prior){prior=state;phaseStart=Time.time;}
        if(Time.time-phaseStart<.12f||state<1||state>5)return;
        int bit=state+(b.IsEnraged?6:0);if((seen&(1<<bit))!=0)return;
        int length=skin.GetDeformedVertexPositionData().Count();
        if(length<700)throw new InvalidOperationException("King articulated mesh missing");
        if(b.Stage==PancakeKingFlight.EncounterStage.Exhaust)
        {
            var streaks=UnityEngine.Object.FindObjectsByType<ExhaustStreakMotion>();
            if(streaks.Length==0||streaks.Any(s=>s.GetComponent<SpriteRenderer>().sprite.name!="Original exhaust flame streak"))throw new InvalidOperationException("Live exhaust must show original flame art");
        }
        Record(b,(b.IsEnraged?"High-":"Normal-")+b.Stage,bit,$"{length} deformed vertices, exhaust jet length {skin.boneTransforms[1].localScale.y:F2}");
    }
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")==""||s!=PlayModeStateChange.EnteredEditMode)return;
        string visual=Get("Visual");bool king=King;string label=king?"King":"Captain";
        bool pass=Get("Combat")=="PASSED"&&(king?visual.Contains("Normal-Warning:")&&visual.Contains("Normal-Exhaust:")&&visual.Contains("Normal-Grounded:")&&visual.Contains("High-Exhaust:")&&visual.Contains("High-Grounded:"):visual.Contains("Phase0-Windup:")&&visual.Contains("Phase0-Swing:")&&visual.Contains("Phase0-Recovery:")&&visual.Contains("Phase1-Swing:")&&visual.Contains("Phase1-Recovery:"));
        string outcome=label+(pass?" PASSED":" FAILED or incomplete"),report=Get("Folder")+"/"+label+"-report.md",combat=Get("Combat");
        File.WriteAllText(report,"# "+outcome+"\n\nCombat: "+combat+"\n\n"+visual+"\n"+Get("Log"));string summary=Get("Batch")+outcome+"\n";Set("Batch",summary);File.WriteAllText(Get("Folder")+"/batch.md",summary);
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");Set("Stage","");
        if(pass)Debug.Log("ROYAL ART "+outcome+" "+report);else Debug.LogError("ROYAL ART "+outcome+" "+report);
        if(!king&&!string.IsNullOrEmpty(combat))EditorApplication.delayCall+=()=>StartCase(true);
        else{string original=Get("Prior");EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original);};}
    }
}
#endif
