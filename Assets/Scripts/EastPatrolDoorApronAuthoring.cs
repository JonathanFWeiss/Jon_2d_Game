#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
public static class EastPatrolDoorApronAuthoring
{
    [MenuItem("Tools/Opening Chapter/Set Eastern Patrol Doorway Leash")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        string prior=SceneManager.GetActiveScene().path,path="Assets/Scenes/CastleStart.unity",backup=Path.Combine("Backups","EasternDoorApron-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);File.Copy(path,Path.Combine(backup,"CastleStart.unity"),false);
        try
        {
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            var patrol=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<GroundPersuerEnemy>(true)).Single(e=>e.name=="PancakeWarrior (1)");
            var entry=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<RoomEntryPoint>(true)).Single(e=>e.entryId=="Castle2ToCastleStart");
            if(patrol.hp!=3||Mathf.Abs(patrol.transform.position.x-74.6f)>.1f||Mathf.Abs(entry.transform.position.x-80.25f)>.1f)
                throw new InvalidOperationException("Expected newly separated original patrol and arrival.");
            var so=new SerializedObject(patrol);so.FindProperty("pursuitLeash").floatValue=1.6f;so.ApplyModifiedPropertiesWithoutUndo();PrefabUtility.RecordPrefabInstancePropertyModifications(patrol);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save patrol leash");
            Debug.Log("EASTERN DOOR APRON PASSED: same original three-HP warrior may pursue within 1.6 units of its post-arena home; clear doorway arrival apron starts four units beyond its maximum patrol. "+backup);
        }
        catch(Exception e){Debug.LogError("EASTERN DOOR APRON FAILED: "+e);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
}
#endif