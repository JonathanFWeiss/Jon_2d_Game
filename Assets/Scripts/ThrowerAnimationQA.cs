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
using UnityEngine.InputSystem;

[InitializeOnLoad]
public static class ThrowerAnimationQA
{
    const string P="BreakfastWar.ThrowerArtQA.",K="BreakfastWar.QA.SaveRoot";
    static IEnumerator<double> run;static double next,deadline;
    static ThrowerAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=Play;}
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    [MenuItem("Tools/Enemy Animation/Run isolated Thrower actual projectile witness")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")throw new InvalidOperationException("Requires clean isolated Edit Mode.");
        var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-ThrowerArtQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Root",root);Set("Prior",SceneManager.GetActiveScene().path);Set("Stage","entry");Set("Report","");Set("Folder","Docs/ThrowerAnimationQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
        SessionState.SetString(K,root);EditorSceneManager.OpenScene("Assets/Scenes/GarrisonQuietAcre.unity");EditorApplication.EnterPlaymode();
    }
    static void Check(bool condition,string msg){if(!condition)throw new InvalidOperationException(msg);Set("Report",Get("Report")+msg+"\n");}
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Save isolation lost");
            if(Get("Stage")=="entry"){run=Run().GetEnumerator();next=EditorApplication.timeSinceStartup+1.2;deadline=next+45;Set("Stage","run");}
            if(EditorApplication.timeSinceStartup<next)return;
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Thrower witness timeout");
            if(run.MoveNext()){next=EditorApplication.timeSinceStartup+run.Current;return;}
            Exit("PASSED");
        }
        catch(Exception e){Exit("FAILED: "+e);}
    }
    static void Exit(string outcome){Set("Outcome",outcome);Set("Stage","exit");run=null;EditorApplication.ExitPlaymode();}
    static void Play(PlayModeStateChange s)
    {
        if(Get("Stage")=="" )return;
        if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Outcome","FAILED: interrupted");Set("Stage","exit");}
        if(s!=PlayModeStateChange.EnteredEditMode||Get("Stage")!="exit")return;
        var report=Get("Folder")+"/report.md";
        File.WriteAllText(report,"# Thrower original prefab, real windup/launch/reload\n\n"+Get("Outcome")+"\n\n"+Get("Report"));
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");
        string prior=Get("Prior");Set("Stage","");
        if(Get("Outcome")=="PASSED")Debug.Log("THROWER ANIMATION PASSED "+report);else Debug.LogError("THROWER ANIMATION "+Get("Outcome")+" "+report);
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior);};
    }
    static IEnumerable<double> Until(Func<bool> check,double seconds,string label)
    {
        double end=EditorApplication.timeSinceStartup+seconds;
        while(!check()){if(EditorApplication.timeSinceStartup>end)throw new InvalidOperationException(label+" timed out");yield return .015;}
        Check(true,label);
    }
    static void Capture(string label)=>ScreenCapture.CaptureScreenshot(Get("Folder")+"/"+label+".png");
    static SyrupBallProjectile Projectile()=>UnityEngine.Object.FindObjectsByType<SyrupBallProjectile>().FirstOrDefault(p=>p.gameObject.name=="SpikeBall Projectile"&&p.gameObject.activeInHierarchy);
    static IEnumerable<double> Run()
    {
        foreach(var z in UnityEngine.Object.FindObjectsByType<EncounterActivationZone>())z.gameObject.SetActive(false);
        foreach(var e in UnityEngine.Object.FindObjectsByType<EnemyBase>())e.gameObject.SetActive(false);
        var hero=UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();
        var body=hero.GetComponent<Rigidbody2D>();
        hero.transform.position=new Vector3(-71.5f,2.74f,0);body.position=hero.transform.position;body.linearVelocity=Vector2.zero;Physics2D.SyncTransforms();
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        Check(prefab!=null,"Original Thrower prefab resolves");
        var go=UnityEngine.Object.Instantiate(prefab,new Vector3(-65,2.1f,0),Quaternion.identity);go.SetActive(true);
        var enemy=go.GetComponent<Thrower>();var root=go.GetComponent<SpriteRenderer>();var coll=go.GetComponent<Collider2D>();
        yield return .5;
        var ready=go.GetComponentsInChildren<SpriteSkin>(true).FirstOrDefault(s=>s.name=="Articulated throw ready");
        Check(ready!=null&&!root.enabled&&ready.GetComponent<SpriteRenderer>().enabled&&ready.HasCurrentDeformedVertices(),"Actual idle art rig active, original Animator retained");
        var extent=coll.bounds.size;int colliderCount=go.GetComponentsInChildren<Collider2D>(true).Length;
        int hp=PlayerData.HP;var ball=enemy.VisualHeldBallLocal;
        Check(enemy.VisualHeldBallActive&&Projectile()==null,"Held ball present; no premature projectile");
        Capture("Idle");
        foreach(var w in Until(()=>enemy.VisualWindupProgress>.12f,4,"Actual enemy windup begins in range"))yield return w;
        Quaternion near=ready.boneTransforms[1].localRotation,far=ready.boneTransforms[2].localRotation;
        Capture("WindupEarly");
        foreach(var w in Until(()=>enemy.VisualWindupProgress>.63f,1,"Actual held-ball preparation advances"))yield return w;
        Check(Projectile()==null&&enemy.VisualHeldBallActive,"No release animation/projectile before real launch");
        Check(Vector3.Distance(ball,enemy.VisualHeldBallLocal)>.3f,"Existing ball has actually moved");
        Check(Quaternion.Angle(near,ready.boneTransforms[1].localRotation)>2||Quaternion.Angle(far,ready.boneTransforms[2].localRotation)>2,"A real glove bone follows preparation");
        Capture("WindupLate");
        foreach(var w in Until(()=>Projectile()!=null,1,"Actual spawned projectile witness"))yield return w;
        yield return .04;
        var fired=go.GetComponentsInChildren<SpriteSkin>(true).FirstOrDefault(s=>s.name=="Articulated throw release");
        Check(fired!=null&&fired.GetComponent<SpriteRenderer>().enabled&&enemy.VisualReleaseAge<.24f&&!enemy.VisualHeldBallActive,"Release pose follows actual spawn, held visual hidden");
        var shot=Projectile();
        Check(shot!=null&&shot.GetComponent<Collider2D>().enabled&&shot.GetComponent<Rigidbody2D>().linearVelocity.magnitude>15,"Actual launched projectile uses original physical collider and speed");
        var flight=shot.GetComponent<ProjectileFlightArt>();Check(flight!=null&&!flight.Syrup&&flight.Rendered!=null&&flight.Rendered.enabled,"Actual spike projectile uses themed animated flight skin");float spin=flight.VisualAngle;
        Capture("Release");yield return .06;Check(flight!=null&&Mathf.Abs(Mathf.DeltaAngle(spin,flight.VisualAngle))>1||UnityEngine.Object.FindObjectsByType<RegionalAttackArt>().Any(e=>e.AttackKind==RegionalAttackArt.Kind.Spark),"Actual shot tumbles or creates original sparks at contact");
        yield return .42;
        Check(ready.GetComponent<SpriteRenderer>().enabled&&!fired.GetComponent<SpriteRenderer>().enabled,"Release returns to original recovery stance");
        Check(go.GetComponentsInChildren<Collider2D>(true).Length==colliderCount&&(coll.bounds.size-extent).sqrMagnitude<.001f,"Original thrower collision counts and bounds unchanged");
        Check(PlayerData.HP<=hp,"No artificial health recovery during shot");
        Capture("Recovery");
        foreach(var w in Until(()=>enemy.VisualHeldBallActive,4,"Original cooldown readies exactly the held ball"))yield return w;
        Check(ready.GetComponent<SpriteRenderer>().enabled,"Idle stance restored on reload");
        Capture("Reloaded");
    }
}
#endif

