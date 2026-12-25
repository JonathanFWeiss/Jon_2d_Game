#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Split the existing five-unit low-ceiling lava crossing into two
/// earned short hops. Preserve both original banks, roof, lava and all tilemaps.</summary>
public static class CrossroadsLavaStepAuthoring
{
    [MenuItem("Tools/Adventure QA/Polish Crossroads Lava Stepping Stone")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/Castle2.unity";string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","CrossroadsLavaStep-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);File.Copy(path,Path.Combine(backup,"Castle2.unity"),false);
        try
        {
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            var hazard=scene.GetRootGameObjects().Single(x=>x.name.Trim()=="LavaHazard").GetComponent<WaterHazard>();var hc=hazard.GetComponent<Collider2D>();
            var cp=All<Checkpoint>(scene).Single(c=>c.name=="Junction shelf beacon");var conf=All<CinemachineConfiner2D>(scene).Single().BoundingShape2D;Physics2D.SyncTransforms();
            var bounds=hc.bounds;if(Vector2.Distance(cp.FixedRespawnAnchor.position,new Vector2(-49.1f,10.74f))>.1f||Mathf.Abs(bounds.size.x-5.472f)>.05f||
               !conf.OverlapPoint(new Vector2(-45.5f,10.74f))||scene.GetRootGameObjects().Any(g=>g.name=="Junction lava stepping stone"))throw new InvalidOperationException("Unexpected legacy hazard/recovery arrangement.");
            var silver=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/SiegeTerrain/SilverTop.asset");var alt=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/SiegeTerrain/SilverTopAlt.asset");
            if(silver==null||alt==null||silver.sprite==null||alt.sprite==null)throw new InvalidOperationException("Expected original slate tiles missing.");
            var stone=new GameObject("Junction lava stepping stone");stone.layer=LayerMask.NameToLayer("Ground");stone.transform.position=new Vector3(-45.5f,8.75f,0);
            var col=stone.AddComponent<BoxCollider2D>();col.size=new Vector2(2f,.5f);col.isTrigger=false;
            for(int i=0;i<2;i++)
            {
                var sprite=new GameObject("Original slate stepping deck "+i);sprite.transform.SetParent(stone.transform,false);sprite.transform.localPosition=new Vector3(i-.5f,0,0);
                var sr=sprite.AddComponent<SpriteRenderer>();sr.sprite=(i==0?silver:alt).sprite;sr.sortingLayerName="Foreground";sr.sortingOrder=1;sprite.transform.localScale=new Vector3(1/sr.sprite.bounds.size.x,.5f/sr.sprite.bounds.size.y,1);
            }
            Physics2D.SyncTransforms();var floor=Physics2D.Raycast(new Vector2(-45.5f,10.74f),Vector2.down,2.2f,LayerMask.GetMask("Ground"));
            if(floor.collider!=col||Mathf.Abs(floor.point.y-9f)>.05f||hc.bounds!=bounds||col.bounds.min.x<=bounds.min.x+.9f||col.bounds.max.x>=bounds.max.x-.9f)throw new InvalidOperationException("New physical stepping stone must preserve two independent lava gaps.");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save junction stepping stone");
            Debug.Log("CROSSROADS LAVA STEPPING STONE AUTHORED: original hazard and roof intact, two independent short jumps separated by actual two-unit slate collision. "+backup);
        }
        catch(Exception e){Debug.LogError("CROSSROADS LAVA STEPPING STONE FAILED: "+e);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif