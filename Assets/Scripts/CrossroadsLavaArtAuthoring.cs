#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Pure visual change to the second original legacy damage liquid.
/// Preserve the full actual collision area, damage, visible bounds and hazard placement.</summary>
public static class CrossroadsLavaArtAuthoring
{
    [MenuItem("Tools/Adventure QA/Polish Crossroads Lava Presentation")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/Castle2.unity",matPath="Assets/Art/SiegeTerrain/Castle2JunctionLavaVisual.mat";
        var source=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/SiegeTerrain/Castle2LowerHazardVisual.mat");
        if(source==null||source.shader.name!="BreakfastWar/Legacy Surface Presentation"||!source.shader.isSupported||ShaderUtil.ShaderHasError(source.shader)||AssetDatabase.LoadAssetAtPath<Material>(matPath)!=null){Debug.LogError("Unexpected original lava material setup");return;}
        string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","CrossroadsLavaArt-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);File.Copy(path,Path.Combine(backup,"Castle2.unity"),false);
        try
        {
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            var hazard=scene.GetRootGameObjects().Single(x=>x.name.Trim()=="LavaHazard").GetComponent<WaterHazard>();
            var sr=hazard.GetComponent<SpriteRenderer>();var col=hazard.GetComponent<Collider2D>();Physics2D.SyncTransforms();
            var visualBounds=sr.bounds;var physicalBounds=col.bounds;string behavior=EditorJsonUtility.ToJson(hazard),physics=EditorJsonUtility.ToJson(col);
            if(Vector2.Distance(hazard.transform.position,new Vector2(-45.4406f,7.8444f))>.05f||Mathf.Abs(physicalBounds.size.x-5.471989f)>.15f||Mathf.Abs(physicalBounds.size.y-1.9233241f)>.15f)throw new InvalidOperationException("Unexpected old lava data");
            var mat=new Material(source);mat.name="Castle2JunctionLavaVisual";mat.SetFloat("_TopY",visualBounds.max.y);mat.SetFloat("_Height",visualBounds.size.y);
            mat.SetColor("_Deep",new Color(.20f,.035f,.035f,.98f));mat.SetColor("_Shallow",new Color(.65f,.145f,.045f,.96f));mat.SetColor("_Rim",new Color(1f,.66f,.23f,1f));
            AssetDatabase.CreateAsset(mat,matPath);sr.sharedMaterial=mat;sr.color=Color.white;PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
            if(sr.bounds!=visualBounds||col.bounds!=physicalBounds||behavior!=EditorJsonUtility.ToJson(hazard)||physics!=EditorJsonUtility.ToJson(col))throw new InvalidOperationException("Visual-only hazard changes drifted original physical behavior");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save Castle2");
            AssetDatabase.SaveAssets();Debug.Log("CROSSROADS LAVA PRESENTATION PASSED: original damage liquid kept exact behavior, physical and visual bounds; amber surface and dark organic red body now match original regional art. "+backup);
        }
        catch(Exception e){Debug.LogError("CROSSROADS LAVA PRESENTATION FAILED: "+e);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
}
#endif