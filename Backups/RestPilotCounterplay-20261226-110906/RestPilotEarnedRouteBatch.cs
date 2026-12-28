#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
public static class RestPilotEarnedRouteBatch
{
    const string P="BreakfastWar.RestPilotEarnedBatch.", Root="BreakfastWar.QA.SaveRoot", Child="BreakfastWar.EarnedOpeningRouteQA.";
    static readonly string[] Modes={"route","signal-ascent","depot-hoist","railhead","pressure-gallery"};
    static readonly string[] Menus={"Run Isolated Earned Opening Continuation","Run Isolated Earned Signal Ascent","Run Isolated Earned Depot Hoist","Run Isolated Earned North Railhead","Run Isolated Earned Pressure Gallery"};
    static string Get(string k)=>SessionState.GetString(P+k,"");static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static bool Busy=>EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||SessionState.GetString(Root,"")!=""||SessionState.GetString(Child+"Stage","")!="";
    static RestPilotEarnedRouteBatch(){EditorApplication.update+=Tick;}
    [MenuItem("Tools/Room Design/Run Approved Rest Pilot Earned Route Batch")]
    static void Start()
    {
        if(Busy||Get("Stage")!=""||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||EditorSceneManager.playModeStartScene!=null)throw new InvalidOperationException("Start only in clean Edit Mode with no other playtest.");
        string focused="Docs/QA-RestPointPilot-20261226-105754.md";
        if(!File.Exists(focused)||!File.ReadAllLines(focused).Any(l=>l=="PASSED"))throw new InvalidOperationException("Focused pilot must have passed first.");
        Set("Index","0");Set("Results","");Set("Run",DateTime.Now.ToString("yyyyMMdd-HHmmss"));Set("Stage","wait");Set("At",DateTime.UtcNow.AddSeconds(2).Ticks.ToString());
    }
    [MenuItem("Tools/Room Design/Cancel Rest Pilot Earned Route Batch")]
    static void Cancel(){if(Get("Stage")=="")return;Report("CANCELLED by operator; no further routes will start.");}
    static void Report(string finish)
    {
        var path="Docs/QA-RestPilotEarnedBatch-"+Get("Run")+".md";File.WriteAllText(path,"# Five-room REST pilot: enemy-on earned route replays\n\n"+finish+"\n\n"+Get("Results")+"\nExisting genuine isolated earned save copies; all regular gameplay inputs/enemies/hazards enabled. Explicit test result per route; no original save loaded.\n");
        Set("Stage","");Set("Index","");Debug.Log("REST PILOT EARNED BATCH "+finish+" "+path);
    }
    static void Tick()
    {
        string stage=Get("Stage");if(stage==""||EditorApplication.isCompiling||EditorApplication.isUpdating)return;
        try
        {
            int i=int.Parse(Get("Index"));long now=DateTime.UtcNow.Ticks,at=long.Parse(Get("At"));
            if(stage=="run")
            {
                if(Busy){if(now-at>TimeSpan.FromMinutes(7).Ticks)Report("FAILED: child timeout; no further routes will start.");return;}
                var files=Directory.GetFiles("Docs","QA-EarnedOpeningContinuation-*.md").Where(f=>File.GetLastWriteTimeUtc(f).Ticks>=at).OrderByDescending(File.GetLastWriteTimeUtc).ToArray();
                var expected="# Actual earned opening continuation ("+Modes[i]+")";
                var result=files.FirstOrDefault(f=>File.ReadAllLines(f).FirstOrDefault()==expected);
                if(result==null){if(now-at<TimeSpan.FromSeconds(12).Ticks)return;Report("FAILED: no matching child report for "+Modes[i]);return;}
                var lines=File.ReadAllLines(result);string status=lines.Skip(1).FirstOrDefault(l=>!string.IsNullOrWhiteSpace(l))??"MISSING";
                Set("Results",Get("Results")+Modes[i]+": "+status+" ("+Path.GetFileName(result)+")\n");
                Debug.Log("REST PILOT EARNED CASE "+Modes[i]+": "+status);
                if(status.Contains("Unexpected exit")||status.Contains("Unexpected Exit")){Report("STOPPED: editor exited during child; no further routes.");return;}
                i++;Set("Index",i.ToString());Set("At",DateTime.UtcNow.AddSeconds(3).Ticks.ToString());Set("Stage","wait");return;
            }
            if(stage=="wait")
            {
                if(Busy||now<at)return;
                if(i>=Modes.Length){Report(Get("Results").Split('\n').Count(l=>l.Contains(": PASSED ("))==Modes.Length?"PASSED: five routes":"COMPLETE: see explicit failures");return;}
                if(SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||EditorSceneManager.playModeStartScene!=null){Report("STOPPED: editor not in clean Edit Mode");return;}
                Set("At",now.ToString());Set("Stage","run");
                if(!EditorApplication.ExecuteMenuItem("Tools/Adventure QA/"+Menus[i])||SessionState.GetString(Child+"Stage","")==""){Report("FAILED: could not start guarded route "+Modes[i]);return;}
            }
        }
        catch(Exception e){Report("FAILED: "+e.Message);}
    }
}
#endif

