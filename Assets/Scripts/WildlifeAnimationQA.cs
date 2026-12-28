#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

/// <summary>Isolated visual witness: genuine prefab Awake and Rigidbody2D
/// movement on fixture ground. Closeups are rendered by a temporary camera.
/// No real save, authored scene, or combat/patrol data is changed.</summary>
[InitializeOnLoad]
public static class WildlifeAnimationQA
{
    const string P="BreakfastWar.WildlifeQA.",K="BreakfastWar.QA.SaveRoot";
    static IEnumerator<double> steps;
    static double next,deadline;
    static string Get(string k)=>SessionState.GetString(P+k,"");
    static void Set(string k,string v)=>SessionState.SetString(P+k,v);
    static WildlifeAnimationQA(){EditorApplication.update+=Tick;EditorApplication.playModeStateChanged+=OnPlay;}
    [MenuItem("Tools/Enemy Animation/Run isolated wildlife motion witness")]
    static void Start()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty||SessionState.GetString(K,"")!="")
            throw new InvalidOperationException("Use clean Edit Mode, with no other QA running.");
        var root=Path.Combine(Path.GetTempPath(),"BreakfastWar-WildlifeQA-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
        Set("Previous",SceneManager.GetActiveScene().path);Set("Root",root);Set("Report","");Set("Folder","Docs/WildlifeMotionQA-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(Get("Folder"));
        SessionState.SetString(K,root);Set("Stage","enter");EditorSceneManager.OpenScene("Assets/Scenes/GarrisonQuietAcre.unity");EditorApplication.EnterPlaymode();
    }
    [MenuItem("Tools/Enemy Animation/Run Quiet Acre enemy-on regression")]
    static void Combat(){EditorApplication.ExecuteMenuItem("Tools/Adventure QA/Run Isolated Quiet Acre Enemy-On Regression");}
    static void Check(bool pass,string msg){if(!pass)throw new InvalidOperationException(msg);Set("Report",Get("Report")+msg+"\n");}
    static void Tick()
    {
        if(Get("Stage")==""||!EditorApplication.isPlaying||EditorApplication.isCompiling)return;
        try
        {
            if(PlayerSaveSystem.HasActiveSlot||PlayerSaveSystem.SaveDirectoryPath!=Get("Root")||SessionState.GetString(K,"")!=Get("Root"))throw new InvalidOperationException("Save isolation lost");
            if(Get("Stage")=="enter"){steps=Run().GetEnumerator();Set("Stage","run");next=EditorApplication.timeSinceStartup+1.2;deadline=next+75;}
            if(EditorApplication.timeSinceStartup<next)return;
            if(EditorApplication.timeSinceStartup>deadline)throw new InvalidOperationException("Motion witness timed out");
            if(steps.MoveNext()){next=EditorApplication.timeSinceStartup+steps.Current;return;}
            Exit("PASSED");
        }
        catch(Exception e){Exit("FAILED: "+e);}
    }
    static void Exit(string outcome){Set("Outcome",outcome);Set("Stage","exit");steps=null;EditorApplication.ExitPlaymode();}
    static void OnPlay(PlayModeStateChange s)
    {
        if(Get("Stage")=="")return;
        if(s==PlayModeStateChange.ExitingPlayMode&&Get("Stage")!="exit"){Set("Outcome","FAILED: interrupted");Set("Stage","exit");}
        if(s!=PlayModeStateChange.EnteredEditMode||Get("Stage")!="exit")return;
        var report=Get("Folder")+"/report.md";
        File.WriteAllText(report,"# Isolated actual prefab motion witness\n\n"+Get("Outcome")+"\n\n"+Get("Report"));
        if(Get("Outcome")=="PASSED")Debug.Log("WILDLIFE MOTION PASSED "+report);else Debug.LogError("WILDLIFE MOTION "+Get("Outcome")+" "+report);
        if(SessionState.GetString(K,"")==Get("Root"))SessionState.SetString(K,"");
        string previous=Get("Previous");Set("Stage","");
        EditorApplication.delayCall+=()=>{if(!EditorApplication.isPlayingOrWillChangePlaymode&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(previous);};
    }
    static IEnumerable<double> Run()
    {
        // Use actual scenes' prefabs, far from gameplay and inactive hero.
        foreach(var zone in UnityEngine.Object.FindObjectsByType<EncounterActivationZone>())zone.gameObject.SetActive(false);
        var hero=UnityEngine.Object.FindAnyObjectByType<JonCharacterController>();if(hero!=null)hero.gameObject.SetActive(false);
        var floor=new GameObject("QA ground only");floor.layer=LayerMask.NameToLayer("Ground");floor.transform.position=new Vector3(1000,1000,0);
        floor.AddComponent<BoxCollider2D>().size=new Vector2(100,1);
        var cam=new GameObject("QA motion closeup").AddComponent<Camera>();cam.enabled=false;cam.orthographic=true;cam.orthographicSize=2.4f;cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.075f,.09f,.12f);cam.nearClipPlane=.1f;cam.farClipPlane=30;
        var target=new RenderTexture(960,540,24);cam.targetTexture=target;
        foreach(var label in new[]{"Crustback","Crumb Hound"})
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(label=="Crustback"?"Assets/Prefabs/Enemies/Beetle 1.prefab":"Assets/Prefabs/Enemies/Crow.prefab");
            Check(prefab!=null,label+" prefab resolves");
            var go=UnityEngine.Object.Instantiate(prefab,new Vector3(990,1003,0),Quaternion.identity);
            var enemy=go.GetComponent<EnemyBase>();var rb=go.GetComponent<Rigidbody2D>();var coll=go.GetComponent<Collider2D>();
            yield return .6;
            var skin=go.GetComponentInChildren<SpriteSkin>();var rig=go.GetComponentInChildren<WildlifeMotionRig>();var rend=skin!=null?skin.GetComponent<SpriteRenderer>():null;
            Check(rig!=null&&rig.Active&&skin!=null&&rend.enabled,label+" actual rig and renderer active");skin.alwaysUpdate=true;yield return .25;Check(skin.HasCurrentDeformedVertices(),label+" actual CPU deformation available");
            int n=go.GetComponentsInChildren<Collider2D>(true).Length;var ext=coll.bounds.size;int hp=enemy.hp;
            var last=skin.GetDeformedVertexPositionData().ToArray();Check(last.Length>=600,label+" full articulated mesh, "+last.Length+" vertices");var b=skin.boneTransforms[1];Quaternion q=b.localRotation;
            for(int i=0;i<3;i++)
            {
                yield return i==0?.17:i==1?.27:.39;
                var data=skin.GetDeformedVertexPositionData().ToArray();
                Check(data.Length==last.Length&&data.Zip(last,(a,c)=>(a-c).sqrMagnitude).Max()>.0001f,label+" movement pose "+i+" distinct skin geometry");
                Check(Quaternion.Angle(b.localRotation,q)>.3f,label+" movement pose "+i+" distinct leg rotation");
                Check(go.GetComponentsInChildren<Collider2D>(true).Length==n&&(coll.bounds.size-ext).sqrMagnitude<.001f,label+" physical bounds unchanged");
                Capture(cam,target,rend.bounds.center,label.Replace(" ","")+"-"+i);last=data;q=b.localRotation;
            }
            if(hp>1){var original=rend.sharedMaterial;enemy.TakeDamage(1);Check(enemy.hp==hp-1,label+" actual damage removes one HP");Check(rend.sharedMaterial!=original,label+" immediate original hit flash");yield return .3;Check(rend.sharedMaterial==original,label+" material restored");}
            UnityEngine.Object.Destroy(go);yield return .2;
        }
        target.Release();UnityEngine.Object.Destroy(target);UnityEngine.Object.Destroy(cam.gameObject);
    }
    static void Capture(Camera camera,RenderTexture target,Vector3 center,string name)
    {
        camera.transform.position=new Vector3(center.x,center.y,-10);camera.Render();var old=RenderTexture.active;RenderTexture.active=target;
        var png=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);png.ReadPixels(new Rect(0,0,target.width,target.height),0,0);png.Apply();RenderTexture.active=old;
        File.WriteAllBytes(Get("Folder")+"/"+name+".png",png.EncodeToPNG());UnityEngine.Object.Destroy(png);
    }
}
#endif



