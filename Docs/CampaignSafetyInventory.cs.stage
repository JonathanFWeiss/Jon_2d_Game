#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Read-only authored hazard/outer containment inventory. Broad edge
/// rays identify candidates; they are not navigation or collision proofs.</summary>
public static class CampaignSafetyInventory
{
    [MenuItem("Tools/Opening Chapter/Audit Campaign Hazards and Boundaries")]
    static void Run()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        string prior=SceneManager.GetActiveScene().path;var graph=SceneMapDataLoader.Load();var names=graph.GetReachableSceneNames();
        var paths=EditorBuildSettings.scenes.Where(x=>x.enabled&&names.Contains(Path.GetFileNameWithoutExtension(x.path))).Select(x=>x.path).ToArray();
        var report=new List<string>{"# Campaign hazards and boundary inventory","","Read-only actual scene inventory. Edge rays sample a band +/- 5 world units from the camera rectangle, using only stationary, enabled, solid Ground-layer geometry. Open rays are candidates, not proof of an accessible escape; interior cover, unreachable roof cavities and irregular confiners need local playtests. Liquid trigger bounds are reported separately; camera colliders are never counted as solid terrain.","","| Scene | WaterHazard | SpikeHazard | BeamHazard | Spikes | Saw | Swim water | Solid edge samples L/R/B/T |","| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |"};
        var details=new List<string>();int hazards=0,swims=0,openScenes=0;
        try
        {
            foreach(string path in paths)
            {
                var s=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);Physics2D.SyncTransforms();
                var water=All<WaterHazard>(s);var spike=All<SpikeHazard>(s).Where(x=>!(x is BeamHazard)).ToArray();var beam=All<BeamHazard>(s);var legacy=All<Spikes>(s);var saw=All<MovingSawBlade>(s);var swim=All<SwimmableWater>(s);
                hazards+=water.Length+spike.Length+beam.Length+legacy.Length+saw.Length;swims+=swim.Length;
                var map=RoomMapAtlas.Get(s.name);string edge="no footprint";
                if(map!=null)
                {
                    var l=Probe(map.cameraMinX,map.cameraMinY,map.cameraMaxY,true);var r=Probe(map.cameraMaxX,map.cameraMinY,map.cameraMaxY,true);
                    var b=Probe(map.cameraMinY,map.cameraMinX,map.cameraMaxX,false);var t=Probe(map.cameraMaxY,map.cameraMinX,map.cameraMaxX,false);
                    edge=$"{l.hit}/{l.total}, {r.hit}/{r.total}, {b.hit}/{b.total}, {t.hit}/{t.total}";
                    if(new[]{l,r,b,t}.Any(x=>x.hit<x.total))openScenes++;
                    details.Add($"- {s.name}: camera rectangle [{map.cameraMinX:F2}, {map.cameraMaxX:F2}] x [{map.cameraMinY:F2}, {map.cameraMaxY:F2}]; longest sampled unsealed spans L/R/B/T: {l.open:F1}/{r.open:F1}/{b.open:F1}/{t.open:F1} units.");
                }
                report.Add($"| {s.name} | {water.Length} | {spike.Length} | {beam.Length} | {legacy.Length} | {saw.Length} | {swim.Length} | {edge} |");
                foreach(var h in water.Cast<Component>().Concat(spike).Concat(beam).Concat(legacy).Concat(saw).Concat(swim))
                {
                    var c=h.GetComponent<Collider2D>();var sr=h.GetComponent<SpriteRenderer>();
                    var so=new SerializedObject(h);var damage=so.FindProperty("damageAmount")??so.FindProperty("contactDamage");var delay=so.FindProperty("teleportDelay");var offset=so.FindProperty("respawnOffset");
                    details.Add($"  - {h.GetType().Name} / {h.name}: {(h.gameObject.activeInHierarchy?"active":"inactive")}, collider {(c==null?"missing":c.bounds.ToString()+" trigger="+c.isTrigger)}, damage={(damage==null?"n/a":damage.intValue.ToString())}, delay={(delay==null?"n/a":delay.floatValue.ToString("F2"))}, offset={(offset==null?"n/a":offset.vector2Value.ToString())}, art={(sr==null?"no root sprite":(sr.sprite!=null?sr.sprite.name:"no sprite")+" / "+(sr.sharedMaterial!=null?sr.sharedMaterial.name:"no material"))}.");
                }
            }
            report.Insert(2,$"Actual {paths.Length} reachable rooms, {hazards} authored hazard components, {swims} swimmable water volumes; {openScenes} rooms have at least one potentially open sampled edge.");
            report.Add("");report.Add("## Physical and visual inventory");report.AddRange(details);
            string file=Path.Combine("Docs","QA-CampaignHazardsBoundaries-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".md");File.WriteAllLines(file,report);
            Debug.Log($"CAMPAIGN SAFETY INVENTORY COMPLETE: {paths.Length} rooms, {hazards} hazards, {swims} swim volumes, {openScenes} edge candidates; {file}");
        }
        catch(Exception e){Debug.LogError("CAMPAIGN SAFETY INVENTORY FAILED: "+e);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static (int hit,int total,float open) Probe(float edge,float start,float end,bool vertical)
    {
        int count=Mathf.Max(1,Mathf.CeilToInt((end-start)/.5f)),hit=0,streak=0,longest=0;float step=(end-start)/count;
        for(int i=0;i<count;i++)
        {
            float p=start+(i+.5f)*step;Vector2 root=vertical?new Vector2(edge-5,p):new Vector2(p,edge-5);
            bool solid=Physics2D.RaycastAll(root,vertical?Vector2.right:Vector2.up,10f,LayerMask.GetMask("Ground")).Any(h=>h.collider!=null&&h.collider.enabled&&!h.collider.isTrigger&&h.collider.gameObject.activeInHierarchy&&(h.collider.attachedRigidbody==null||h.collider.attachedRigidbody.bodyType==RigidbodyType2D.Static)&&h.collider.GetComponentInParent<EnemyBase>()==null&&h.collider.GetComponentInParent<MovingPlatform2D>()==null);
            if(solid){hit++;streak=0;}else{streak++;longest=Mathf.Max(longest,streak);}
        }
        return(hit,count,longest*step);
    }
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif
