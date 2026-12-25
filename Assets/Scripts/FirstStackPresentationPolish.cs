#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Visual correction identified from actual first-boss retry images.
/// Retains both original closing colliders, sprites, positions and activation.</summary>
public static class FirstStackPresentationPolish
{
    [MenuItem("Tools/Adventure QA/Polish First Stack Combat Presentation")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var shader=Shader.Find("BreakfastWar/First Stack Arena Gate");if(shader==null||!shader.isSupported||ShaderUtil.ShaderHasError(shader)){Debug.LogError("Original arena gate shader not available.");return;}
        string prior=SceneManager.GetActiveScene().path;var scene=EditorSceneManager.OpenScene("Assets/Scenes/Castle3.unity",OpenSceneMode.Single);
        string backup=Path.Combine("Backups","FirstStackPresentation-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);File.Copy(scene.path,Path.Combine(backup,"Castle3.unity"),false);
        try
        {
            var arena=All<EnemyGauntletRoom>(scene).Single();var so=new SerializedObject(arena);var doors=so.FindProperty("doors");
            if(doors.arraySize!=2||so.FindProperty("completionLogKey").stringValue!="castle3-first-stack")throw new InvalidOperationException("Unexpected original First Stack gauntlet.");
            for(int i=0;i<doors.arraySize;i++)
            {
                var door=(GameObject)doors.GetArrayElementAtIndex(i).objectReferenceValue;var sr=door.GetComponent<SpriteRenderer>();var collider=door.GetComponent<Collider2D>();
                if(sr==null||sr.sprite==null||collider==null||collider.isTrigger)throw new InvalidOperationException("Expected original solid gate sprite and collider.");
                string phys=EditorJsonUtility.ToJson(collider),trans=EditorJsonUtility.ToJson(door.transform);bool active=door.activeSelf;var sprite=sr.sprite;
                var sb=sprite.bounds;var p=door.transform.TransformPoint(sb.min);var q=door.transform.TransformPoint(sb.max);Vector3 min=Vector3.Min(p,q),max=Vector3.Max(p,q),size=max-min;
                if(size.x<.2f||size.y<1f)throw new InvalidOperationException("Unexpected source gate visual bounds.");
                string path="Assets/Art/SiegeTerrain/FirstStackGate"+(i+1)+".mat";if(AssetDatabase.LoadAssetAtPath<Material>(path)!=null)throw new InvalidOperationException("Gate material already exists.");
                var mat=new Material(shader);mat.SetVector("_GateMin",new Vector4(min.x,min.y,0,0));mat.SetVector("_GateSize",new Vector4(size.x,size.y,0,0));AssetDatabase.CreateAsset(mat,path);
                Undo.RecordObject(sr,"Original readable dark-iron arena gate");sr.sharedMaterial=mat;sr.color=Color.white;PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
                if(phys!=EditorJsonUtility.ToJson(collider)||trans!=EditorJsonUtility.ToJson(door.transform)||active!=door.activeSelf||sr.sprite!=sprite)throw new InvalidOperationException("Original arena door physics or activation changed.");
            }
            var title=All<TextMeshPro>(scene).Single(t=>t.name=="Arena approach sign");var overlap=All<TextMeshPro>(scene).Single(t=>t.name=="First Stack recovery tutorial");
            Undo.RecordObject(title,"Unify original approach and coaching text");Undo.RecordObject(title.transform,"Place integrated sign above beacon");
            title.fontSize=4.5f;title.rectTransform.sizeDelta=new Vector2(12,3.2f);title.transform.position=new Vector3(-58f,6.12f,0);
            title.text="<color=#F3C77A><b>THE FIRST STACK</b></color>\n<size=80%>Defeat the captain to claim Dash.</size>\n<size=72%>Wait for OPEN, then strike.</size>";
            Undo.RecordObject(overlap.gameObject,"Hide redundant overlapping tutorial text");overlap.gameObject.SetActive(false);
            so.FindProperty("bannerDuration").floatValue=2.4f;so.FindProperty("bannerScale").floatValue=.66f;so.ApplyModifiedProperties();PrefabUtility.RecordPrefabInstancePropertyModifications(arena);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Could not save presentation corrections.");AssetDatabase.SaveAssets();
            Debug.Log("FIRST STACK COMBAT PRESENTATION PASSED: original gate colliders, sprites, transforms and activation unchanged; bronze/iron visual, unified hint, shorter 0.66-scale introductory banner. Backup "+backup);
        }
        catch(Exception e){Debug.LogError("FIRST STACK COMBAT PRESENTATION FAILED: "+e+" backup="+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif
