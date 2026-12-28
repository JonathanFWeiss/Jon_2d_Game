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
public static class ShouterAnimationQA
{
    const string P="BreakfastWar.ShouterArtQA.",K="BreakfastWar.QA.SaveRoot";
    static IEnumerator<double> run;static double next,deadline;
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static ShouterAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Run isolated Shouter breath and real wind witness")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode.");
        var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-ShouterQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Report","");Set("Folder","Docs/ShouterAnimationQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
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
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Shouter witness deadline");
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
        File.WriteAllText(report,"# Shouter actual breath, wind and recovery\n\n"+Get("Outcome")+"\n\n"+Get("Report"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");
        string prior=Get("Prior");Set("Stage","");
        if(Get("Outcome")=="PASSED")Debug.Log("SHOUTER ANIMATION PASSED "+report);else Debug.LogError("SHOUTER ANIMATION "+Get("Outcome")+" "+report);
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
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeShouter.prefab");
        Check(prefab!=null,"Original Shouter prefab resolves");
        var go=UnityEngine.Object.Instantiate(prefab,new Vector3(-76.5f,4.05f,0),Quaternion.identity);go.SetActive(true);
        var shouter=go.GetComponent<Shouter>();var root=go.GetComponent<SpriteRenderer>();var box=go.GetComponent<BoxCollider2D>();
        var down=Skin(go);var original=box.size;var offset=box.offset;var count=go.GetComponentsInChildren<Collider2D>(true).Length;
        foreach(var w in Until(()=>down!=null&&down.HasCurrentDeformedVertices(),2,"Original breathing art mesh deforms"))yield return w;
        Check(!shouter.VisualShouting&&!shouter.VisualWindActive,"No wind effect during actual idle");
        var initial=down.GetDeformedVertexPositionData().ToArray();Capture("Idle");
        foreach(var w in Until(()=>shouter.VisualBreath>.20f,3,"Original timing reaches visible inhalation"))yield return w;
        var early=down.GetDeformedVertexPositionData().ToArray();
        Check(!shouter.VisualWindActive,"Inhale happens before actual wind");Capture("Inhale-early");
        foreach(var w in Until(()=>shouter.VisualBreath>.63f,1,"Anticipation deepens before actual shout"))yield return w;
        Check(Change(initial,down.GetDeformedVertexPositionData().ToArray())>.00005f&&Change(early,down.GetDeformedVertexPositionData().ToArray())>.00001f,"Articulated chest and sword arm visibly change before force");
        Check(!shouter.VisualShouting&&!shouter.VisualWindActive,"No early wind or force");Capture("Inhale-late");
        float startX=body.position.x;
        foreach(var w in Until(()=>shouter.VisualShouting&&shouter.VisualWindActive,1,"Real original shout begins and wind prefab spawned"))yield return w;
        SpriteSkin raised=null;
        foreach(var w in Until(()=>{raised=go.GetComponentsInChildren<SpriteSkin>(true).FirstOrDefault(s=>s.name=="Articulated shout");if(raised!=null)raised.alwaysUpdate=true;return raised!=null&&raised.GetComponent<SpriteRenderer>().enabled&&raised.HasCurrentDeformedVertices();},.7,"Actual active shout sprite, original Animator, articulated raised pose"))yield return w;
        Check(!root.enabled&&!down.GetComponent<SpriteRenderer>().enabled,"Exactly one original render pose is shown during shout");
        Capture("Yell");
        yield return .15;
        Check(body.position.x>startX+.15f||body.linearVelocity.x>1f,"Original physical shout pushes the actual player away");
        var frames=new HashSet<string>();
        foreach(var w in Until(()=>{
            var fx=go.GetComponentsInChildren<RegionalAttackArt>().FirstOrDefault(a=>a.AttackKind==RegionalAttackArt.Kind.ShoutWind);
            if(fx==null||fx.CurrentSprite==null)return false;
            if(fx.GetComponentsInChildren<Collider2D>().Length!=0||fx.GetComponentsInChildren<Rigidbody2D>().Length!=0)throw new InvalidOperationException("Wind renderer owns physics");
            frames.Add(fx.CurrentSprite.name);return frames.Count>=3;
        },.8,"Three real outward wind frames on actual active shout"))yield return w;
        Capture("ActiveWind");
        Check(box.size==original&&box.offset==offset&&go.GetComponentsInChildren<Collider2D>(true).Length==count,"Original Shouter hitbox unchanged");
        foreach(var w in Until(()=>!shouter.VisualShouting&&!shouter.VisualWindActive,2,"Actual shout ends and original wind is removed"))yield return w;
        yield return .08;
        Check(down.GetComponent<SpriteRenderer>().enabled&&!raised.GetComponent<SpriteRenderer>().enabled,"Art immediately returns to recovering stance");
        Check(go.GetComponentsInChildren<RegionalAttackArt>().Length==0,"Outward wind art removed with original attack.");
        Capture("Recovery");
    }
}
#endif
