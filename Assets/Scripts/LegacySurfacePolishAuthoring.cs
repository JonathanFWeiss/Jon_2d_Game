#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Remove prototype solid mint fluid and black cover presentation
/// while keeping identical renderer bounds, original scripts, fade targets,
/// trigger colliders and damage rules. Only specific legacy scenes.</summary>
public static class LegacySurfacePolishAuthoring
{
    static readonly string[] Rooms={"CastleStart","Castle2","Castle3","Castle5"};
    const string Atlas="Assets/Art/SiegeTerrainAtlas.png";
    [MenuItem("Tools/Adventure QA/Polish Legacy Water and Concealed Stone")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||
           Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var shader=Shader.Find("BreakfastWar/Legacy Surface Presentation");var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(Atlas);
        if(shader==null||!shader.isSupported||ShaderUtil.ShaderHasError(shader)||atlas==null){Debug.LogError("Original fluid/stone presentation shader unavailable.");return;}
        string before=SceneManager.GetActiveScene().path;
        string backup=Path.Combine("Backups","LegacySurfacePolish-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);
        foreach(string n in Rooms)File.Copy("Assets/Scenes/"+n+".unity",Path.Combine(backup,n+".unity"),false);
        int count=0;
        try
        {
            foreach(string n in Rooms)
            {
                var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+n+".unity",OpenSceneMode.Single);
                Undo.IncrementCurrentGroup();int undo=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Visual liquid and secret stone "+n);bool saved=false;
                try
                {
                    var water=scene.GetRootGameObjects().Single(r=>r.name=="Swimmable Water").GetComponent<SwimmableWater>();
                    var renderer=water.GetComponent<SpriteRenderer>();var collider=water.GetComponent<Collider2D>();
                    if(renderer==null||collider==null||renderer.sprite==null||renderer.color.g<.8f||renderer.color.a<.99f||
                       renderer.bounds.size.y<1||renderer.bounds.size.x<10)
                        throw new InvalidOperationException("Unexpected prototype fluid in "+n+"; inspect instead of reskinning.");
                    string physics=EditorJsonUtility.ToJson(collider),originalBehavior=EditorJsonUtility.ToJson(water);
                    Bounds bounds=renderer.bounds;var material=NewMat(n+"WaterVisual",shader);
                    material.SetFloat("_Mode",0);material.SetFloat("_TopY",bounds.max.y);material.SetFloat("_Height",bounds.size.y);
                    Undo.RecordObject(renderer,"Tint original fluid surface only");renderer.sharedMaterial=material;renderer.color=Color.white;
                    PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);EditorUtility.SetDirty(material);
                    if(renderer.bounds!=bounds||EditorJsonUtility.ToJson(collider)!=physics||EditorJsonUtility.ToJson(water)!=originalBehavior)
                        throw new InvalidOperationException("Fluid physics or bounds unexpectedly changed.");
                    count++;
                    if(n=="Castle3")
                    {
                        var cover=scene.GetRootGameObjects().Single(r=>r.name=="Coverup").GetComponent<SpriteRenderer>();
                        var reveal=scene.GetRootGameObjects().Single(r=>r.name=="SecretAreaRevealer").GetComponent<Masker>();
                        var so=new SerializedObject(reveal);var root=so.FindProperty("targetRoot");var sprites=so.FindProperty("spriteRenderers");
                        if(cover==null||reveal==null||root.objectReferenceValue!=cover.transform||sprites.arraySize!=1||
                           sprites.GetArrayElementAtIndex(0).objectReferenceValue!=cover||Mathf.Abs(cover.color.a-1)>.001f||
                           cover.GetComponent<Collider2D>()!=null)
                            throw new InvalidOperationException("Unexpected secret cover target.");
                        string shape=EditorJsonUtility.ToJson(reveal);Bounds cb=cover.bounds;
                        var mask=NewMat(n+"SecretStoneVisual",shader);mask.SetFloat("_Mode",1);mask.SetTexture("_SurfaceTex",atlas);
                        Undo.RecordObject(cover,"Texture same original hidden wall");cover.sharedMaterial=mask;cover.color=new Color(.84f,.88f,.94f,1);
                        EditorUtility.SetDirty(mask);
                        if(cb!=cover.bounds||shape!=EditorJsonUtility.ToJson(reveal))throw new InvalidOperationException("Secret reveal target changed.");
                        count++;
                    }
                    EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save "+n);
                    saved=true;Undo.CollapseUndoOperations(undo);
                    if(scene.isDirty&&!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot finalize "+n);
                    Debug.Log("LEGACY SURFACE ROOM PASSED: "+n+" exact fluid bounds "+bounds+"; collider and behavior unchanged.");
                }
                catch{if(!saved)Undo.RevertAllDownToGroup(undo);throw;}
            }
            AssetDatabase.SaveAssets();Debug.Log("LEGACY SURFACE POLISH PASSED: "+count+" renderers; original physics and secret fade target unchanged. Backup "+backup);
        }
        catch(Exception e){Debug.LogError("LEGACY SURFACE POLISH FAILED: "+e+"; source backup "+backup);}
        finally{if(!string.IsNullOrEmpty(before)&&SceneManager.GetActiveScene().path!=before&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(before,OpenSceneMode.Single);}
    }
    static Material NewMat(string name,Shader shader)
    {
        string path="Assets/Art/SiegeTerrain/"+name+".mat";
        if(AssetDatabase.LoadAssetAtPath<Material>(path)!=null)throw new InvalidOperationException("Unexpected existing material "+path);
        var m=new Material(shader);AssetDatabase.CreateAsset(m,path);return m;
    }
}
#endif
