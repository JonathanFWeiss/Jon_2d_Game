#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

/// <summary>Original prefabs under live physics; disposable save root and no authored scene changes.</summary>
[InitializeOnLoad]
public static class WarriorAnimationQA
{
    const string P="BreakfastWar.WarriorArtQA.",K="BreakfastWar.QA.SaveRoot";
    static IEnumerator<double> run;static double next,deadline;
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static WarriorAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Run isolated Warrior original walk witness")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode.");
        var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-WarriorQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Report","");Set("Folder","Docs/WarriorAnimationQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/GarrisonQuietAcre.unity");EditorApplication.EnterPlaymode();
    }
    static void Check(bool val,string label){if(!val)throw new InvalidOperationException(label);Set("Report",Get("Report")+label+"\n");}
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Save isolation lost");
            if(Get("Stage")=="entry"){run=Run().GetEnumerator();next=EditorApplication.timeSinceStartup+1.2;deadline=next+50;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Visual witness deadline");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Exit("PASSED");
        }
        catch(Exception e){Exit("FAILED: "+e);}
    }
    static void Exit(string outcome){Set("Outcome",outcome);Set("Stage","exit");run=null;EditorApplication.ExitPlaymode();}
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")=="")return;
        if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Outcome","FAILED: interrupted");Set("Stage","exit");}
        if(s!=PlayModeStateChange.EnteredEditMode||Get("Stage")!="exit")return;
        var report=Get("Folder")+"/report.md";
        File.WriteAllText(report,"# Warrior real movement with original frames\n\n"+Get("Outcome")+"\n\n"+Get("Report"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");
        string prior=Get("Prior");Set("Stage","");
        if(Get("Outcome")=="PASSED")Debug.Log("WARRIOR ANIMATION PASSED "+report);else Debug.LogError("WARRIOR ANIMATION "+Get("Outcome")+" "+report);
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior);};
    }
    static IEnumerable<double> Until(Func<bool> f,double seconds,string label)
    {
        double end=EditorApplication.timeSinceStartup+seconds;
        while(!f()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timed out");yield return .015;}
        Check(true,label);
    }
    static void Capture(string label)=>ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+label+".png");
    static SpriteSkin Skin(GameObject go)
    {
        var s=go.GetComponentInChildren<SpriteSkin>();if(s!=null)s.alwaysUpdate=true;return s;
    }
    static float Change(Vector3[] a,Vector3[] b)=>a.Zip(b,(x,y)=>(x-y).sqrMagnitude).Max();
    static IEnumerable<double> Run()
    {
        foreach(var z in UnityEngine.Object.FindObjectsByType<EncounterActivationZone>())z.gameObject.SetActive(false);
        foreach(var e in UnityEngine.Object.FindObjectsByType<EnemyBase>())e.gameObject.SetActive(false);
        var hero=UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();var body=hero.GetComponent<Rigidbody2D>();
        hero.transform.position=new Vector3(-71.5f,2.74f,0);body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");Check(prefab!=null,"Original Pancake Warrior prefab resolves");
        var go=UnityEngine.Object.Instantiate(prefab,new Vector3(-78,3.20f,0),Quaternion.identity);go.SetActive(true);
        var w=go.GetComponent<GroundPersuerEnemy>();var anim=go.GetComponent<Animator>();var rb=go.GetComponent<Rigidbody2D>();var sr=go.GetComponent<SpriteRenderer>();
        var b=go.GetComponent<BoxCollider2D>();var size=b.size;var offset=b.offset;int count=go.GetComponentsInChildren<Collider2D>(true).Length;var sk=Skin(go);
        foreach(var t in Until(()=>sk!=null&&sk.HasCurrentDeformedVertices()&&Mathf.Abs(rb.linearVelocity.x)>.8f&&Mathf.Abs(rb.linearVelocity.y)<.12f,2,"Original Warrior pursuit advances and live skin deforms"))yield return t;
        var start=go.transform.position;var frames=new HashSet<Sprite>();var pose=sk.GetDeformedVertexPositionData().ToArray();Capture("Warrior-walk-a");
        for(int i=0;i<7;i++){frames.Add(sr.sprite);yield return .13;}
        Check(Vector3.Distance(start,go.transform.position)>.45f&&frames.Count>=3,"Actual original locomotion shows at least three hand-authored frames");
        Check(!sr.enabled&&sk.HasCurrentDeformedVertices()&&go.GetComponent<WarriorInspectorMotion>().Active,"Original Animator retained, articulated render stays active through frame swaps");
        Check(Change(pose,sk.GetDeformedVertexPositionData().ToArray())>.000001f,"Independent cape or equipment geometry changes between movement poses");Capture("Warrior-walk-b");
        var speed=w.moveSpeed;w.moveSpeed=0; // fixture-only controlled stop
        foreach(var t in Until(()=>Mathf.Abs(rb.linearVelocity.x)<.12f&&anim.speed==0,2,"Actual stationary fixture settles onto planted original frame"))yield return t;
        yield return .18;var planted=sr.sprite;yield return .32;
        Check(sr.sprite==planted&&anim.speed==0&&Mathf.Abs(rb.linearVelocity.x)<.12f,"Stationary enemy no longer walks in place after settling");Capture("Warrior-idle");
        w.moveSpeed=speed;foreach(var t in Until(()=>anim.speed>.2f&&Mathf.Abs(rb.linearVelocity.x)>.4f,2,"Original pace resumes with real movement"))yield return t;
        Check(b.size==size&&b.offset==offset&&go.GetComponentsInChildren<Collider2D>(true).Length==count,"Warrior collision dimensions and count unchanged");
        int oldHP=w.hp;var mat=sk.GetComponent<SpriteRenderer>().sharedMaterial;w.TakeDamage(1);Check(w.hp==oldHP-1&&sk.GetComponent<SpriteRenderer>().sharedMaterial!=mat,"Original damage and immediate hit flash retained");
        yield return .3;Check(sk.GetComponent<SpriteRenderer>().sharedMaterial==mat,"Original hit material restored");
    }
}
#endif
