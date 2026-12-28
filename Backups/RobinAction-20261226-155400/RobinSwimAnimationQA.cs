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

[InitializeOnLoad] public static class RobinSwimAnimationQA
{
    const string P="BreakfastWar.RobinSwimQA.",K="BreakfastWar.QA.SaveRoot";
    static IEnumerator<double> run;static double next,end;static Keyboard kb;
    static string Get(string k)=>SessionState.GetString(P+k,"");static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static RobinSwimAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Test Robin Swim Animations (Isolated Play Mode)")]
    static void Start()
    {
        CampaignCheckpointAudit.Clean();var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-RobinSwim-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Log","");Set("Folder","Docs/RobinSwimQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksCounterflowReservoir.unity");EditorApplication.EnterPlaymode();
    }
    static JonCharacterController H()=>UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
    static void Check(bool ok,string s){if(!ok)throw new InvalidOperationException(s);Set("Log",Get("Log")+s+"\n");Debug.Log("ROBIN SWIM QA: "+s);}
    static void Tick()
    {
        if(!EditorApplication.isPlaying||Get("Stage")==""||Get("Stage")=="exit")return;
        try{if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root"))throw new InvalidOperationException("Disposable root guard");
            if(Get("Stage")=="entry"){run=Run().GetEnumerator();next=EditorApplication.timeSinceStartup+.8;end=next+80;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException("QA deadline");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}Exit("PASSED");}
        catch(Exception e){Exit("FAILED: "+e+" hero="+H()?.transform.position);}
    }
    static void Exit(string o){Set("Outcome",o);Set("Stage","exit");run=null;if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);kb=null;Time.timeScale=1;EditorApplication.ExitPlaymode();}
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")=="")return;
        if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Outcome","FAILED: interrupted");Set("Stage","exit");if(kb!=null&&kb.added)InputSystem.RemoveDevice(kb);Time.timeScale=1;}
        if(s!=PlayModeStateChange.EnteredEditMode||Get("Stage")!="exit")return;
        File.WriteAllText(Get("Folder")+"/report.md","# Robin swimming animation live witness\n\n"+Get("Outcome")+"\n\n"+Get("Log"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");string prior=Get("Prior");Set("Stage","");
        if(Get("Outcome")=="PASSED")Debug.Log("ROBIN SWIM ANIMATIONS PASSED "+Get("Folder"));else Debug.LogError("ROBIN SWIM ANIMATIONS "+Get("Outcome")+" "+Get("Folder"));
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior);};
    }
    static void Keys(params Key[] k){InputSystem.QueueStateEvent(kb,new KeyboardState(k));InputSystem.Update();}
    static void Place(float x,float y){var h=H();h.transform.position=new Vector3(x,y,0);var b=h.GetComponent<Rigidbody2D>();b.position=h.transform.position;b.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();}
    static IEnumerable<double> Until(Func<bool> f,double timeout,string label){double t=EditorApplication.timeSinceStartup+timeout;while(!f()){if(EditorApplication.timeSinceStartup>t)throw new InvalidOperationException(label+" timeout");yield return .025;}}
    static string Art()=>H().GetComponent<SpriteRenderer>().sprite?.name??"";
    static bool State(string name)=>H().GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Base Layer."+name);
    static IEnumerable<double> Witness(string state)
    {
        var anim=H().GetComponent<Animator>();var frames=new HashSet<string>();double timeout=EditorApplication.timeSinceStartup+2;
        while(frames.Count<3)
        {if(EditorApplication.timeSinceStartup>timeout)throw new InvalidOperationException("Did not render three separate "+state+" frames, got "+string.Join(",",frames)+" active="+Art());if(State(state)&&Art().StartsWith(state+"_"))frames.Add(Art());yield return .035;}
        Check(H().isSwimming&&State(state),state+" actual native animator rendered "+frames.Count+" distinct sprites: "+string.Join(", ",frames));
        ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+state+".png");
    }
    static IEnumerable<double> Run()
    {
        kb=InputSystem.AddDevice<Keyboard>("Robin swim QA");
        foreach(var z in UnityEngine.Object.FindObjectsByType<EncounterActivationZone>(FindObjectsInactive.Include,FindObjectsSortMode.None))z.gameObject.SetActive(false);
        foreach(var e in UnityEngine.Object.FindObjectsByType<EnemyBase>(FindObjectsInactive.Include,FindObjectsSortMode.None))e.gameObject.SetActive(false);
        PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName);H().CanDash=true;Place(-79.2f,2.74f);yield return .5;
        var a=H().GetComponent<Animator>();
        Check(a.runtimeAnimatorController.animationClips.Length==17&&!H().isSwimming&&H().isGrounded,"All twelve original and five new native motions loaded; original dry idle.");
        Place(-61.2f,-5.1f);foreach(var w in Until(()=>H().isSwimming,2,"Actual reservoir water collider triggers swimming"))yield return w;
        Keys();foreach(var w in Witness("SwimTread"))yield return w;string frozen=Art();Time.timeScale=0;yield return .45;Check(Art()==frozen,"Paused swimmer animation stays on its frame");Time.timeScale=1;
        Place(-61.2f,-5.2f);Keys(Key.D);foreach(var w in Witness("SwimStroke"))yield return w;Check(Mathf.Sign(H().transform.localScale.x)==1,"Real rightward swimming faces right.");Keys();yield return .25;
        Place(-54.5f,-5.2f);Keys(Key.A);foreach(var w in Witness("SwimStroke"))yield return w;Check(Mathf.Sign(H().transform.localScale.x)==-1,"Real leftward swimming mirrors the sprite.");Keys();yield return .3;
        Place(-61.2f,-5.4f);float y=H().transform.position.y;Keys(Key.W);foreach(var w in Witness("SwimRise"))yield return w;Check(H().transform.position.y>y+.1f,"Real directional ascent raises hero.");Keys();yield return .3;
        Place(-61.2f,-4.2f);y=H().transform.position.y;Keys(Key.S);foreach(var w in Witness("SwimDive"))yield return w;Check(H().transform.position.y<y-.1f,"Real directional descent lowers hero.");Keys();yield return .3;
        Place(-45,-7.2f);yield return .25;Keys(Key.D,Key.LeftShift);foreach(var w in Witness("SwimSprint"))yield return w;Keys();yield return .3;Check(H().isSwimming,"Actual Dash sprint remains inside the physical reservoir.");
        // The actual original bank is outside water. No direct toggles of swim
        // flags or animator state occur in the witness.
        Place(-79.2f,2.74f);Keys();foreach(var w in Until(()=>!H().isSwimming&&H().isGrounded&&State("idle"),3,"Actual dry collider returns to original idle"))yield return w;
        Check(!Art().StartsWith("Swim")&&PlayerData.HP==PlayerData.MaxHP,"Original dry art restored, no health or collision side effect.");
    }
}
#endif