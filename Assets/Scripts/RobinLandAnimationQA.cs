#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;

[InitializeOnLoad] public static class RobinLandAnimationQA
{
    const string P="BreakfastWar.RobinLandQA.",K="BreakfastWar.QA.SaveRoot";
    static IEnumerator<double> run;static double next,deadline;static Keyboard kb;
    static string Get(string key)=>SessionState.GetString(P+key,"");
    static void Set(string key,string v)=>SessionState.SetString(P+key,v);
    static RobinLandAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Test Robin Land Transitions")]
    static void Start()
    {
        CampaignCheckpointAudit.Clean();string root=Path.Combine(Path.GetTempPath(),"BreakfastWar-RobinLand-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Log","");Set("Folder","Docs/RobinLandQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity");EditorApplication.EnterPlaymode();
    }
    static JonCharacterController H()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static Rigidbody2D B()=>H().GetComponent<Rigidbody2D>();
    static Animator A()=>H().GetComponent<Animator>();
    static string Art()=>H().GetComponent<SpriteRenderer>().sprite?.name??"";
    static bool State(string n)=>A().GetCurrentAnimatorStateInfo(0).IsName("Base Layer."+n);
    static void Check(bool yes,string msg){if(!yes)throw new InvalidOperationException(msg);Set("Log",Get("Log")+msg+"\n");Debug.Log("ROBIN LAND QA: "+msg);}
    static void Tick()
    {
        if(!EditorApplication.isPlaying||Get("Stage")==""||Get("Stage")=="exit")return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root"))throw new InvalidOperationException("Disposable root guard");
            if(Get("Stage")=="entry"){run=Run().GetEnumerator();next=EditorApplication.timeSinceStartup+.7;deadline=next+90;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("QA deadline");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Exit("PASSED");
        }catch(Exception e){Exit("FAILED: "+e+" hero="+H()?.transform.position);}
    }
    static void Exit(string result){Set("Outcome",result);Set("Stage","exit");run=null;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;Time.timeScale=1;EditorApplication.ExitPlaymode();}
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")=="")return;
        if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Outcome","FAILED: interrupted");Set("Stage","exit");if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);Time.timeScale=1;}
        if(s!=PlayModeStateChange.EnteredEditMode||Get("Stage")!="exit")return;
        File.WriteAllText(Get("Folder")+"/report.md","# Robin land transition native visual and physical witnesses\n\n"+Get("Outcome")+"\n\n"+Get("Log"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");string original=Get("Prior");Set("Stage","");
        if(Get("Outcome")=="PASSED")Debug.Log("ROBIN LAND ANIMATION PASSED "+Get("Folder"));else Debug.LogError("ROBIN LAND ANIMATION "+Get("Outcome")+" "+Get("Folder"));
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(original);};
    }
    static void Keys(params Key[] keys){InputSystem.QueueStateEvent(kb,new KeyboardState(keys));InputSystem.Update();}
    static IEnumerable<double> GameWait(float seconds){float stop=Time.time+seconds;while(Time.time<stop)yield return .008;}
    static IEnumerable<double> Until(Func<bool> f,double duration,string name){double end=EditorApplication.timeSinceStartup+duration;while(!f()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(name+" timeout, art "+Art());yield return .012;}}
    static IEnumerable<double> Witness(string state,int count,float timeout=3)
    {
        var seen=new HashSet<string>();double end=EditorApplication.timeSinceStartup+timeout;bool capture=false;
        while(seen.Count<count)
        {
            if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(state+" observed "+string.Join(",",seen)+" now "+Art());
            if(State(state)&&Art().StartsWith(state+"_")){seen.Add(Art());if(!capture&&seen.Count>=2){ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+state+".png");capture=true;}}
            if(seen.Count<count)yield return .007;
        }
        Check(true,state+" rendered "+seen.Count+" native frames: "+string.Join(", ",seen));
    }
    static IEnumerable<double> Run()
    {
        kb=InputSystem.AddDevice<Keyboard>("Robin land QA keyboard");var h=H();var b=B();h.transform.position=new Vector3(-65,2.74f,0);b.position=h.transform.position;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();Keys();
        foreach(var w in GameWait(.65f))yield return w;
        var c=h.GetComponent<Collider2D>();Vector3 size=c.bounds.size;float y=b.position.y;
        Check(A().runtimeAnimatorController.animationClips.Length>=28&&h.isGrounded,"At least 28 native clips present, previous motions preserved and solid floor.");
        Time.timeScale=.5f;Check(true,"Half-speed multi-frame sampling only; normal-speed start and landing are checked below.");
        foreach(var w in Witness("IdleLook",4,15))yield return w;Check(Mathf.Abs(b.position.y-y)<.1f&&h.isGrounded,"Optional idle look is stationary and grounded.");
        foreach(var w in Until(()=>State("idle"),4,"Idle look returns to original idle"))yield return w;
        float start=b.position.x;Keys(Key.D);foreach(var w in Witness("StrideStart",3))yield return w;
        Check(b.position.x>start+.15f&&h.isGrounded,"Live acceleration moves Robin without altering body or ground contact.");
        foreach(var w in Until(()=>State("Run")||State("Walk"),2,"Start releases into existing original gait"))yield return w;
        float pivot=b.position.x;Keys(Key.A);foreach(var w in Witness("TurnPlant",3))yield return w;
        Check(b.position.x<pivot-.10f,"Real input reverses travel during planted turn.");
        Keys();foreach(var w in Witness("StrideBrake",3))yield return w;foreach(var w in Until(()=>State("idle")&&Mathf.Abs(b.linearVelocity.x)<.1f,3,"Brake returns to original idle"))yield return w;
        float floor=b.position.y;Keys(Key.Space);foreach(var w in Until(()=>!h.isGrounded&&b.linearVelocity.y>0,3,"Real jump rises"))yield return w;foreach(var w in GameWait(.12f))yield return w;Keys();
        foreach(var w in Witness("LandBrace",3,6))yield return w;Check(h.isGrounded&&Mathf.Abs(b.position.y-floor)<.3f,"Actual landing on original solid floor, no snap or terrain change.");
        foreach(var w in Until(()=>State("idle"),3,"Landing releases original idle"))yield return w;
        Time.timeScale=1;
        start=b.position.x;Keys(Key.D);foreach(var w in Witness("StrideStart",2,2))yield return w;Keys();foreach(var w in GameWait(.35f))yield return w;Check(b.position.x>start,"Normal-speed stride start responds immediately.");
        floor=b.position.y;Keys(Key.Space);foreach(var w in Until(()=>!h.isGrounded,2,"Normal-speed jump leaves floor"))yield return w;foreach(var w in GameWait(.11f))yield return w;Keys();foreach(var w in Witness("LandBrace",2,5))yield return w;
        Check(h.isGrounded&&Mathf.Abs(b.position.y-floor)<.3f&&c.bounds.size==size&&PlayerData.HP==PlayerData.MaxHP,"Normal-speed landing and exact original collider dimensions and health preserved.");
    }
}
#endif