#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class CampaignSafetyGuard
{
    static string[] Paths(){var names=SceneMapDataLoader.Load().GetReachableSceneNames();return EditorBuildSettings.scenes.Where(x=>x.enabled&&names.Contains(Path.GetFileNameWithoutExtension(x.path))).Select(x=>x.path).ToArray();}
    static bool Ready()=>!EditorApplication.isPlayingOrWillChangePlaymode&&!EditorApplication.isCompiling&&SceneManager.sceneCount==1&&!SceneManager.GetActiveScene().isDirty;
    [MenuItem("Tools/Opening Chapter/Polish Outer Boundary Rock Faces")]
    static void Polish()
    {
        if(!Ready())return;string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","OuterRockFaces-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
        var paths=Paths();int count=0;
        try
        {
            foreach(string path in paths)
            {
                File.Copy(path,Path.Combine(backup,Path.GetFileName(path)),false);
                var s=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var e=All<RoomBoundaryEnclosure>(s).Single();
                foreach(var v in new[]{(e.westWall,Vector2.left),(e.eastWall,Vector2.right),(e.ceiling,Vector2.up),(e.floor,Vector2.down)})
                {
                    var c=v.Item1;var dir=v.Item2;var sr=c.GetComponentInChildren<SpriteRenderer>();if(sr==null||sr.gameObject.GetComponent<Collider2D>()!=null)throw new InvalidOperationException("Missing visual-only rock face "+s.name);
                    string physical=EditorJsonUtility.ToJson(c);float pad=14f;var size=c.size+new Vector2(Mathf.Abs(dir.x)*pad,Mathf.Abs(dir.y)*pad);
                    var scale=new Vector3(size.x/sr.sprite.bounds.size.x,size.y/sr.sprite.bounds.size.y,1);sr.transform.localScale=scale;sr.transform.localPosition=(Vector3)(dir*pad*.5f)-Vector3.Scale(sr.sprite.bounds.center,scale);
                    if(physical!=EditorJsonUtility.ToJson(c))throw new InvalidOperationException("Exterior presentation modified collider.");
                }
                EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new IOException("Cannot save "+path);count++;
            }
            Debug.Log("OUTER BOUNDARY ROCK FACE POLISH PASSED: "+count+" rooms; exterior fill only, all inner physical faces unchanged; "+backup);
        }
        catch(Exception ex){Debug.LogError("OUTER BOUNDARY ROCK FACE POLISH FAILED: "+ex+" "+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    [MenuItem("Tools/Opening Chapter/Validate Campaign Boundary and Hazard Safety")]
    static void Menu()=>ValidateSaved();
    public static bool ValidateSaved()
    {
        if(!Ready())return false;string prior=SceneManager.GetActiveScene().path;int rooms=0,edges=0,markers=0,art=0;
        try
        {
            var paths=Paths();int mask=LayerMask.GetMask("Ground");
            foreach(string path in paths)
            {
                var s=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);Physics2D.SyncTransforms();var e=All<RoomBoundaryEnclosure>(s).Single();
                var walls=new[]{e.westWall,e.eastWall,e.floor,e.ceiling};
                if(walls.Any(c=>c==null||!c.enabled||c.isTrigger||c.attachedRigidbody!=null||c.gameObject.layer!=LayerMask.NameToLayer("Ground")))throw new InvalidOperationException(s.name+" lacks a stationary solid Ground-layer outside border.");
                if(!e.westWall.bounds.Intersects(e.floor.bounds)||!e.westWall.bounds.Intersects(e.ceiling.bounds)||!e.eastWall.bounds.Intersects(e.floor.bounds)||!e.eastWall.bounds.Intersects(e.ceiling.bounds)||e.fallGuard==null||!e.fallGuard.isTrigger||e.fallGuard.GetComponent<RoomBoundaryFallGuard>()==null)throw new InvalidOperationException(s.name+" has unjoined outer corners or missing lower recovery.");
                foreach(var c in walls){var sr=c.GetComponentInChildren<SpriteRenderer>();if(sr==null||sr.sharedMaterial==null||sr.sharedMaterial.shader.name!="BreakfastWar/Legacy Surface Presentation"||sr.sharedMaterial.GetFloat("_Mode")!=1||sr.GetComponent<Collider2D>()!=null)throw new InvalidOperationException(s.name+" missing original exterior rock art.");}
                for(int i=0;i<12;i++)
                {
                    float t=(i+.5f)/12f,x=Mathf.Lerp(e.left,e.right,t),y=Mathf.Lerp(e.bottom,e.top,t);
                    foreach(var q in new[]{(p:new Vector2(e.left+.6f,y),dir:Vector2.left,c:e.westWall),(p:new Vector2(e.right-.6f,y),dir:Vector2.right,c:e.eastWall),(p:new Vector2(x,e.bottom+.6f),dir:Vector2.down,c:e.floor),(p:new Vector2(x,e.top-.6f),dir:Vector2.up,c:e.ceiling)})
                    {if(!Physics2D.RaycastAll(q.p,q.dir,1.8f,mask).Any(hit=>hit.collider==q.c))throw new InvalidOperationException(s.name+" outer physical ray missed "+q.c.name+" at sample "+i);edges++;}
                }
                foreach(var p in All<RoomEntryPoint>(s).Select(x=>(Vector2)x.transform.position).Concat(All<Checkpoint>(s).Where(x=>x.FixedRespawnAnchor!=null).Select(x=>(Vector2)x.FixedRespawnAnchor.position)).Concat(All<RoomTransition>(s).Select(x=>(Vector2)x.transform.position)))
                {if(!e.ContainsPlayablePosition(p,1f))throw new InvalidOperationException(s.name+" physical enclosure clips an authored entry, exit or fixed rest: "+p);markers++;}
                foreach(var hazard in All<WaterHazard>(s).Cast<Component>().Concat(All<SpikeHazard>(s)).Concat(All<MovingSawBlade>(s)).Concat(All<Spikes>(s)))
                {
                    var sr=hazard.GetComponent<SpriteRenderer>();int wanted=hazard is WaterHazard?3:hazard is BeamHazard?6:hazard is MovingSawBlade?5:4;
                    if(sr==null||sr.sprite==null||sr.sharedMaterial==null||sr.sharedMaterial.shader.name!="BreakfastWar/Legacy Surface Presentation"||Mathf.Abs(sr.sharedMaterial.GetFloat("_Mode")-wanted)>.01f||ShaderUtil.ShaderHasError(sr.sharedMaterial.shader))throw new InvalidOperationException(s.name+" hazard appearance missing or incorrect: "+hazard.name);art++;
                }
                foreach(var safe in All<SwimmableWater>(s))
                {var sr=safe.GetComponent<SpriteRenderer>();if(sr!=null&&sr.sharedMaterial!=null&&sr.sharedMaterial.shader.name=="BreakfastWar/Legacy Surface Presentation"&&sr.sharedMaterial.GetFloat("_Mode")>2.5f)throw new InvalidOperationException(s.name+" safe swimming water accidentally looks like damaging lava");}
                rooms++;
            }
            Debug.Log($"CAMPAIGN BOUNDARY AND HAZARD GUARD PASSED: {rooms} enclosed rooms, {edges} actual physics edge rays, {markers} protected markers, {art} matching original hazard appearances.");return true;
        }
        catch(Exception ex){Debug.LogError("CAMPAIGN BOUNDARY AND HAZARD GUARD FAILED: "+ex);return false;}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif
