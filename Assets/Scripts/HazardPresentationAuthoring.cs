#if UNITY_EDITOR
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Original procedural hazard presentation on the actual existing
/// sprite silhouettes. No collider, trigger, damage, scale or path changes.</summary>
public static class HazardPresentationAuthoring
{
    const string Folder="Assets/Art/HazardTerrain";
    static readonly string[] ExistingLavaNames={"CastleStartLowerHazardVisual","Castle2LowerHazardVisual","Castle3LowerHazardVisual","Castle5LowerHazardVisual","Castle2JunctionLavaVisual"};
    [MenuItem("Tools/Opening Chapter/Author Original Campaign Hazard Art")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        var shader=Shader.Find("BreakfastWar/Legacy Surface Presentation");
        if(shader==null||!shader.isSupported||ShaderUtil.ShaderHasError(shader)){Debug.LogError("Hazard shader failed compilation.");return;}
        string prior=SceneManager.GetActiveScene().path;var names=SceneMapDataLoader.Load().GetReachableSceneNames();
        var paths=EditorBuildSettings.scenes.Where(x=>x.enabled&&names.Contains(Path.GetFileNameWithoutExtension(x.path))).Select(x=>x.path).ToArray();
        string backup=Path.Combine("Backups","OriginalCampaignHazards-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
        foreach(var p in paths)File.Copy(p,Path.Combine(backup,Path.GetFileName(p)),false);
        if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Art","HazardTerrain");
        int total=0,liquids=0,metal=0,beams=0,disabled=0;
        try
        {
            foreach(string path in paths)
            {
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);bool changed=false;
                var hazards=All<WaterHazard>(scene).Cast<Component>().Concat(All<SpikeHazard>(scene)).Concat(All<MovingSawBlade>(scene)).Concat(All<Spikes>(scene)).ToArray();
                foreach(var h in hazards)
                {
                    var sr=h.GetComponent<SpriteRenderer>();if(sr==null||sr.sprite==null)throw new InvalidOperationException(scene.name+" hazard sprite missing: "+h.name);
                    var c=h.GetComponent<Collider2D>();if(c==null)throw new InvalidOperationException(scene.name+" hazard collider missing: "+h.name);
                    string physics=EditorJsonUtility.ToJson(c),behavior=EditorJsonUtility.ToJson(h);var originalBounds=sr.bounds;var sprite=sr.sprite;bool enabled=sr.enabled;var layer=sr.sortingLayerID;var order=sr.sortingOrder;float alpha=sr.color.a;
                    int mode=h is WaterHazard?3:h is BeamHazard?6:h is MovingSawBlade?5:4;
                    Material mat;
                    if(mode==3&&sr.sharedMaterial!=null&&ExistingLavaNames.Contains(sr.sharedMaterial.name))
                    {
                        mat=sr.sharedMaterial;string source=AssetDatabase.GetAssetPath(mat),saved=Path.Combine(backup,Path.GetFileName(source));if(!File.Exists(saved))File.Copy(source,saved,false);
                    }
                    else
                    {
                        var size=sprite.bounds;
                        string key=mode==3?string.Join("/",mode,originalBounds.max.y.ToString("F3",CultureInfo.InvariantCulture),originalBounds.size.y.ToString("F3",CultureInfo.InvariantCulture)):string.Join("/",mode,sprite.name,size.min.y.ToString("F3",CultureInfo.InvariantCulture),size.size.y.ToString("F3",CultureInfo.InvariantCulture),size.extents.x.ToString("F3",CultureInfo.InvariantCulture));
                        string materialPath=Folder+"/Hazard-"+mode+"-"+Hash128.Compute(key).ToString().Substring(0,12)+".mat";
                        mat=AssetDatabase.LoadAssetAtPath<Material>(materialPath);if(mat==null){mat=new Material(shader);AssetDatabase.CreateAsset(mat,materialPath);}
                    }
                    mat.shader=shader;mat.SetFloat("_Mode",mode);mat.SetColor("_Color",Color.white);mat.SetFloat("_TopY",originalBounds.max.y);mat.SetFloat("_Height",Mathf.Max(.1f,originalBounds.size.y));
                    mat.SetFloat("_LocalMinY",sprite.bounds.min.y);mat.SetFloat("_LocalHeight",sprite.bounds.size.y);mat.SetFloat("_LocalHalfWidth",sprite.bounds.extents.x);
                    mat.SetColor("_Deep",new Color(.12f,.015f,.025f,.97f));mat.SetColor("_Shallow",new Color(.96f,.25f,.05f,.97f));mat.SetColor("_Rim",new Color(1f,.83f,.35f,1f));EditorUtility.SetDirty(mat);
                    sr.sharedMaterial=mat;sr.color=new Color(1,1,1,alpha);PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
                    if(physics!=EditorJsonUtility.ToJson(c)||behavior!=EditorJsonUtility.ToJson(h)||originalBounds!=sr.bounds||sr.sprite!=sprite||sr.enabled!=enabled||sr.sortingLayerID!=layer||sr.sortingOrder!=order)throw new InvalidOperationException("Hazard presentation changed physical or visual-envelope invariants: "+scene.name+"/"+h.name);
                    total++;if(mode==3)liquids++;else if(mode==6)beams++;else metal++;if(!enabled||!h.gameObject.activeInHierarchy)disabled++;changed=true;
                }
                if(changed){EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Could not save "+path);}
            }
            AssetDatabase.SaveAssets();Debug.Log($"ORIGINAL CAMPAIGN HAZARD ART PASSED: {total} original sprite silhouettes ({liquids} warning liquids, {metal} metallic spikes and saws, {beams} dash beams; {disabled} intentionally hidden renderer/objects preserved). All original physics, behavior, sprite silhouette, transforms and sorting unchanged. Backup {backup}");
        }
        catch(Exception e){Debug.LogError("ORIGINAL CAMPAIGN HAZARD ART FAILED: "+e+" backup "+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static T[] All<T>(Scene scene)where T:Component=>scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).ToArray();
}
#endif
