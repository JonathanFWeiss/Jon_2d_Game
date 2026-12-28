#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CampaignCheckpointAudit
{
    [Serializable] public sealed class Report { public List<Room> rooms=new(); }
    [Serializable] public sealed class Room { public string scene,path; public List<Marker> markers=new(); }
    [Serializable] public sealed class Marker {
        public string id,name,components;public Vector3 anchor,root,triggerCenter,triggerSize;public bool active,trigger,visible,rest,fixedAnchor;public float minimumDistance;
    }
    public static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException(why);}
    public static void Clean(){Require(!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling&&SessionState.GetString("BreakfastWar.QA.SaveRoot","")==""&&SceneManager.sceneCount==1&&!SceneManager.GetActiveScene().isDirty,"Requires clean isolated Edit Mode");}
    public static Checkpoint[] All(Scene s)=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Checkpoint>(true)).ToArray();
    public static Vector3 Anchor(Checkpoint c)=>c.FixedRespawnAnchor!=null?c.FixedRespawnAnchor.position:c.transform.position;
    public static string Id(Checkpoint c)=>GlobalObjectId.GetGlobalObjectIdSlow(c).ToString();
    public static bool Enabled(Checkpoint c)=>c.isActiveAndEnabled&&c.GetComponent<Collider2D>()?.enabled==true;
    public static Marker Inspect(Checkpoint c)
    {
        var t=c.GetComponent<Collider2D>();var box=t as BoxCollider2D;
        var size=box!=null?Vector3.Scale(box.size,c.transform.lossyScale):t!=null?t.bounds.size:Vector3.zero;
        var center=box!=null?c.transform.TransformPoint(box.offset):t!=null?t.bounds.center:c.transform.position;
        return new Marker{id=Id(c),name=c.name,components=string.Join(",",c.GetComponents<Component>().Where(x=>x!=null).Select(x=>x.GetType().Name)),anchor=Anchor(c),root=c.transform.position,triggerCenter=center,triggerSize=size,active=c.isActiveAndEnabled,trigger=t!=null&&t.enabled,visible=c.GetComponent<SpriteRenderer>()?.enabled==true,rest=c.RestoresHealth,fixedAnchor=c.FixedRespawnAnchor!=null,minimumDistance=new SerializedObject(c).FindProperty("minimumSpawnUpdateDistance").floatValue};
    }
    public static string[] ScenePaths()
    {
        var graph=SceneMapDataLoader.Load();Require(graph!=null,"Scene graph missing");var names=graph.GetReachableSceneNames();
        var paths=EditorBuildSettings.scenes.Where(s=>s.enabled).Where(s=>names.Contains(Path.GetFileNameWithoutExtension(s.path))).Select(s=>s.path).ToArray();
        Require(paths.Length==70&&paths.Distinct().Count()==70,"Unexpected reachable room count");return paths;
    }
    [MenuItem("Tools/Room Design/Audit Campaign Save Points")]
    public static void Audit()
    {
        Clean();var prior=SceneManager.GetActiveScene();var report=new Report();
        foreach(var path in ScenePaths())
        {
            var s=prior.path==path?prior:EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try{var r=new Room{scene=s.name,path=path};r.markers.AddRange(All(s).Select(Inspect));report.rooms.Add(r);}
            finally{if(s!=prior)EditorSceneManager.CloseScene(s,true);}
        }
        SceneManager.SetActiveScene(prior);Directory.CreateDirectory("Docs");
        File.WriteAllText("Docs/CampaignCheckpointAudit.json",JsonUtility.ToJson(report,true));
        var active=report.rooms.SelectMany(r=>r.markers).Where(m=>m.active&&m.trigger).ToList();
        Debug.Log("CAMPAIGN CHECKPOINT AUDIT PASSED: "+report.rooms.Count+" rooms, "+active.Count+" active checkpoint triggers ("+active.Count(m=>m.rest)+" REST / "+active.Count(m=>!m.rest)+" RECOVERY, "+active.Count(m=>!m.fixedAnchor)+" variable anchors, "+active.Count(m=>!m.visible)+" hidden).");
    }
}
#endif
