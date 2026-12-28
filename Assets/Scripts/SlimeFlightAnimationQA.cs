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
public static class SlimeFlightAnimationQA
{
    const string P="BreakfastWar.SlimeFlightArtQA.",K="BreakfastWar.QA.SaveRoot";
    static IEnumerator<double> run;static double next,deadline;
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static SlimeFlightAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    [MenuItem("Tools/Enemy Animation/Run isolated slime and jetpack witness")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode.");
        var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-SlimeFlightQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Report","");Set("Folder","Docs/SlimeFlightAnimationQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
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
        File.WriteAllText(report,"# Slime and jetpack original art witnesses\n\n"+Get("Outcome")+"\n\n"+Get("Report"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");
        string prior=Get("Prior");Set("Stage","");
        if(Get("Outcome")=="PASSED")Debug.Log("SLIME FLIGHT ANIMATION PASSED "+report);else Debug.LogError("SLIME FLIGHT ANIMATION "+Get("Outcome")+" "+report);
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
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Syrup Slime.prefab");
        Check(prefab!=null,"Original Syrup Slime prefab resolves");
        var slime=UnityEngine.Object.Instantiate(prefab,new Vector3(-67,2.6f,0),Quaternion.identity);slime.SetActive(true);
        var sk=Skin(slime);var sc=slime.GetComponent<Collider2D>();
        foreach(var w in Until(()=>sk!=null&&sk.HasCurrentDeformedVertices(),2,"Slime actual articulated mesh deforms"))yield return w;
        var geom=sk.GetDeformedVertexPositionData().ToArray();var origin=slime.transform.position;int count=slime.GetComponentsInChildren<Collider2D>(true).Length;
        var circle=(CircleCollider2D)sc;var radius=circle.radius;var offset=circle.offset;Capture("Slime-extended");
        yield return .37;
        Check(Vector3.Distance(origin,slime.transform.position)>.2f,"Original crawler advances under actual surface motion");
        Check(Vector2.Dot(slime.transform.up,Vector2.down)>.9f,"Original upside-down ceiling adhesion remains active");
        Check(Change(geom,sk.GetDeformedVertexPositionData().ToArray())>.00002f,"Actual leading and trailing syrup mesh changes during movement");
        Check(circle.radius==radius&&circle.offset==offset&&slime.GetComponentsInChildren<Collider2D>(true).Length==count,"Slime collider dimensions/count unchanged");
        Capture("Slime-compressed");yield return .08;
        var health=slime.GetComponent<StickyCrawlerEnemy>();int oldHp=health.hp;
        // Fixture damage is a direct ordinary TakeDamage witness, not a sword-only clear.
        var material=sk.GetComponent<SpriteRenderer>().sharedMaterial;health.TakeDamage(1);
        Check(health.hp==oldHp-1&&sk.GetComponent<SpriteRenderer>().sharedMaterial!=material,"Slime original damage and material hit flash preserved");
        yield return .25;Check(sk.GetComponent<SpriteRenderer>().sharedMaterial==material,"Slime hit flash restores original material");
        slime.SetActive(false);UnityEngine.Object.Destroy(slime);
        var rocketPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        Check(rocketPrefab!=null,"Original jetpack prefab resolves");
        var rocket=UnityEngine.Object.Instantiate(rocketPrefab,new Vector3(-76,6.9f,0),Quaternion.identity);rocket.SetActive(true);
        var pilot=rocket.GetComponent<RocketPack>();var jet=Skin(rocket);var rb=rocket.GetComponent<Rigidbody2D>();var coll=rocket.GetComponent<Collider2D>();
        int originalColliderCount=rocket.GetComponentsInChildren<Collider2D>(true).Length;
        foreach(var w in Until(()=>jet!=null&&jet.HasCurrentDeformedVertices(),2,"Jetpack actual articulated exhaust and cape mesh deforms"))yield return w;
        var idle=jet.GetDeformedVertexPositionData().ToArray();Capture("Jetpack-hover");
        Check(!Physics2D.Linecast(rocket.transform.position,hero.transform.position,LayerMask.GetMask("Ground")),"Fixture offers a real unobstructed ground line of sight");
        foreach(var w in Until(()=>pilot.VisualAiming,9,"Original jetpack AI enters real aim"))yield return w;
        yield return .49;
        Check(pilot.VisualAiming&&pilot.VisualAimProgress>.25f,"Awaiting actual charge, aim visibly contracts exhaust");
        var aim=jet.GetDeformedVertexPositionData().ToArray();
        Check(Change(idle,aim)>.00005f,"Visible aim pose differs from hover");Capture("Jetpack-aim");
        foreach(var w in Until(()=>pilot.VisualCharging&&rb.linearVelocity.magnitude>4,4,"Original jetpack enters real accelerating charge"))yield return w;
        Check(jet.boneTransforms[1].localScale.y>1&&Change(aim,jet.GetDeformedVertexPositionData().ToArray())>.00005f,"Actual charging exhaust extends; cape trails");Capture("Jetpack-charge");
        Check(rocket.GetComponentsInChildren<Collider2D>(true).Length==originalColliderCount&&coll.enabled&&rocket.GetComponent<SlimeFlightMotion>().Active,"No jetpack collider added, original remains enabled");
        foreach(var w in Until(()=>!pilot.VisualCharging,10,"Original jetpack charge ends naturally"))yield return w;
        yield return .2;Capture("Jetpack-recover");
        Check(!pilot.VisualCharging&&jet.HasCurrentDeformedVertices(),"Jetpack original recovery keeps animated art");
    }
}
#endif
