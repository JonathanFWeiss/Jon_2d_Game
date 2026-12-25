#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Original warning coloration of the old lower damage plane, and
/// a legible, cracked stone surface for the original destructible wall. The
/// wall's actual HP, collision, hit flash and destruction are unchanged.</summary>
public static class LegacyHazardWallArtAuthoring
{
    static readonly string[] Rooms={"CastleStart","Castle2","Castle3","Castle5"};
    [MenuItem("Tools/Adventure QA/Polish Original Lower Hazards and Breakable Wall")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||
            Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var shader=Shader.Find("BreakfastWar/Legacy Surface Presentation");
        var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/SiegeTerrainAtlas.png");
        if(shader==null||!shader.isSupported||ShaderUtil.ShaderHasError(shader)||atlas==null){Debug.LogError("Original cracked stone shader unavailable.");return;}
        string previous=SceneManager.GetActiveScene().path;string backup=Path.Combine("Backups","LegacyHazardWallArt-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);foreach(string n in Rooms)File.Copy("Assets/Scenes/"+n+".unity",Path.Combine(backup,n+".unity"),false);
        try
        {
            foreach(string n in Rooms)
            {
                var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+n+".unity",OpenSceneMode.Single);
                Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Original hazard and fragile wall visual "+n);bool saved=false;
                try
                {
                    var hazard=scene.GetRootGameObjects().Single(r=>r.name=="WaterHazard").GetComponent<WaterHazard>();
                    var sr=hazard.GetComponent<SpriteRenderer>();var col=hazard.GetComponent<Collider2D>();var bounds=sr.bounds;
                    string behavior=EditorJsonUtility.ToJson(hazard),physics=EditorJsonUtility.ToJson(col);
                    var mat=NewMat(n+"LowerHazardVisual",shader);mat.SetFloat("_Mode",0);mat.SetFloat("_TopY",bounds.max.y);mat.SetFloat("_Height",bounds.size.y);
                    mat.SetColor("_Deep",new Color(.14f,.018f,.027f,.95f));mat.SetColor("_Shallow",new Color(.37f,.078f,.045f,.90f));
                    mat.SetColor("_Rim",new Color(.89f,.38f,.15f,.94f));EditorUtility.SetDirty(mat);
                    Undo.RecordObject(sr,"Readable separate hazardous lower liquid");sr.sharedMaterial=mat;sr.color=Color.white;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
                    if(bounds!=sr.bounds||behavior!=EditorJsonUtility.ToJson(hazard)||physics!=EditorJsonUtility.ToJson(col))
                        throw new InvalidOperationException("Original hazard data changed.");
                    if(n=="CastleStart")
                    {
                        var wall=scene.GetRootGameObjects().Single(r=>r.name=="Destructible Wall").GetComponent<DestructibleWall>();
                        var render=wall.GetComponent<SpriteRenderer>();var wc=wall.GetComponent<Collider2D>();
                        if(wall==null||render==null||wc==null||wall.hp!=3||!render.enabled||!wc.enabled)
                            throw new InvalidOperationException("Unexpected original destructible wall.");
                        string wallData=EditorJsonUtility.ToJson(wall),wallCollider=EditorJsonUtility.ToJson(wc);Bounds wb=render.bounds;
                        var stone=NewMat(n+"CrackedWallVisual",shader);stone.SetFloat("_Mode",2);stone.SetFloat("_TopY",wb.max.y);
                        stone.SetFloat("_WallCenterX",wb.center.x);stone.SetTexture("_SurfaceTex",atlas);EditorUtility.SetDirty(stone);
                        Undo.RecordObject(render,"Original visibly cracked slate wall");render.sharedMaterial=stone;render.color=new Color(.94f,.96f,1,1);
                        PrefabUtility.RecordPrefabInstancePropertyModifications(render);
                        if(wb!=render.bounds||wallData!=EditorJsonUtility.ToJson(wall)||wallCollider!=EditorJsonUtility.ToJson(wc))
                            throw new InvalidOperationException("Original destructible wall data changed.");
                    }
                    EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save "+n);
                    saved=true;Undo.CollapseUndoOperations(undo);if(scene.isDirty&&!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot finalize "+n);
                }
                catch{if(!saved)Undo.RevertAllDownToGroup(undo);throw;}
            }
            AssetDatabase.SaveAssets();Debug.Log("LEGACY HAZARD WALL ART PASSED: four original damage-plane renderers and original 3-HP wall; exact physics and behavior retained. Backup "+backup);
        }
        catch(Exception e){Debug.LogError("LEGACY HAZARD WALL ART FAILED: "+e+"; backup "+backup);}
        finally{if(!string.IsNullOrEmpty(previous)&&SceneManager.GetActiveScene().path!=previous&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(previous,OpenSceneMode.Single);}
    }
    static Material NewMat(string name,Shader shader)
    {
        string path="Assets/Art/SiegeTerrain/"+name+".mat";
        if(AssetDatabase.LoadAssetAtPath<Material>(path)!=null)throw new InvalidOperationException("Material already exists: "+path);
        var mat=new Material(shader);AssetDatabase.CreateAsset(mat,path);return mat;
    }
}
#endif
