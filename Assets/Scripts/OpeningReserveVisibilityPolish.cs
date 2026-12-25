#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Actual camera review found the high eastern deck outside the
/// confiner's local polygon, despite the global AABB. Move the same cache to
/// the verified Double Jump landing ledge, not a new reward or changed camera.</summary>
public static class OpeningReserveVisibilityPolish
{
    [MenuItem("Tools/Adventure QA/Polish Opening Reserve Lookout Visibility")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        string prior=SceneManager.GetActiveScene().path;var scene=EditorSceneManager.OpenScene("Assets/Scenes/CastleStart.unity",OpenSceneMode.Single);
        string backup=Path.Combine("Backups","OpeningReserveVisibility-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));Directory.CreateDirectory(backup);File.Copy(scene.path,Path.Combine(backup,"CastleStart.unity"),false);
        try
        {
            var reserve=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<CoinPickup>(true)).Single(c=>c.PersistentPickupId=="castlestart-former-dash-cache-01");
            var conf=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<CinemachineConfiner2D>(true)).Single();
            var p=new Vector3(-27.25f,11.7f,0);Physics2D.SyncTransforms();var ground=Physics2D.Raycast(new Vector2(p.x,12.3f),Vector2.down,2,LayerMask.GetMask("Ground"));
            if(reserve.coinValue!=8||Vector2.Distance(reserve.transform.position,new Vector2(65,16.7f))>.05f||ground.collider==null||Mathf.Abs(ground.point.y-11)>.12f||!conf.BoundingShape2D.OverlapPoint(new Vector2(p.x,12.74f)))throw new InvalidOperationException("Expected old reserve and the actual tested visible Double Jump ledge within the local polygon.");
            string data=EditorJsonUtility.ToJson(reserve);Undo.RecordObject(reserve.transform,"Visible original Double Jump mastery reserve");reserve.transform.position=p;PrefabUtility.RecordPrefabInstancePropertyModifications(reserve.transform);
            if(data!=EditorJsonUtility.ToJson(reserve))throw new InvalidOperationException("Original reserve identity/behavior changed.");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Could not save visible original reserve.");
            Debug.Log("OPENING RESERVE LOOKOUT VISIBILITY AUTHORED: original eight-coin cache moved to actual Double Jump landing "+p+"; original camera polygon and ground unchanged. Backup "+backup);
        }
        catch(Exception e){Debug.LogError("OPENING RESERVE LOOKOUT VISIBILITY FAILED: "+e+" backup="+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
}
#endif
