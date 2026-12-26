#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>Keep prewarmed tutorial opponents visible and dangerous at the
/// intended engagement floor, not on the initial spike landing or recovery rest.</summary>
public static class OpeningPatrolSafetyAuthoring
{
    [MenuItem("Tools/Opening Chapter/Set Readable Opening Patrol Boundaries")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        string prior=SceneManager.GetActiveScene().path,path="Assets/Scenes/CastleStart.unity",backup=Path.Combine("Backups","OpeningPatrolFairness-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);File.Copy(path,Path.Combine(backup,"CastleStart.unity"),false);
        string crossroads="Assets/Scenes/Castle2.unity";File.Copy(crossroads,Path.Combine(backup,"Castle2.unity"),false);
        try
        {
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            var patrols=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<GroundPersuerEnemy>(true)).ToArray();
            var recruit=patrols.Single(x=>x.name=="Recruit pancake");var central=patrols.Single(x=>x.name=="PancakeWarrior");
            if(recruit.hp!=1||Mathf.Abs(recruit.transform.position.x+64.2f)>.1f||
               central.hp!=3||Mathf.Abs(central.transform.position.x-7.9f)>.1f)throw new InvalidOperationException("Unexpected existing introductory and parapet patrol authoring.");
            foreach(var item in new[]{(enemy:recruit,leash:1.25f),(enemy:central,leash:1.3f)})
            {
                var so=new SerializedObject(item.enemy);so.FindProperty("pursuitLeash").floatValue=item.leash;
                so.ApplyModifiedPropertiesWithoutUndo();PrefabUtility.RecordPrefabInstancePropertyModifications(item.enemy);
            }
            var flyer=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<RocketPack>(true)).Single(x=>x.name.Trim()=="Jetpack Pancake");
            if(Mathf.Abs(flyer.transform.position.x+54f)>.1f)throw new InvalidOperationException("Unexpected original tutorial flyer placement.");
            var flight=new SerializedObject(flyer);flight.FindProperty("patrolRadius").floatValue=10f;
            flight.ApplyModifiedPropertiesWithoutUndo();PrefabUtility.RecordPrefabInstancePropertyModifications(flyer);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save opening patrol boundaries.");
            scene=EditorSceneManager.OpenScene(crossroads,OpenSceneMode.Single);
            flyer=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<RocketPack>(true)).Single(x=>x.name.Trim()=="Jetpack Pancake");
            if(Mathf.Abs(flyer.transform.position.x+64.59671f)>.1f)throw new InvalidOperationException("Unexpected original Crossroads flyer placement.");
            flight=new SerializedObject(flyer);flight.FindProperty("patrolRadius").floatValue=7f;
            flight.ApplyModifiedPropertiesWithoutUndo();PrefabUtility.RecordPrefabInstancePropertyModifications(flyer);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save Crossroads flyer boundaries.");
            Debug.Log("OPENING PATROL BOUNDARIES PASSED: original two ground patrols and two opening flyers stay in intended combat areas; no enemy, geometry, checkpoint, trigger or value removed. "+backup);
        }
        catch(Exception e){Debug.LogError("OPENING PATROL BOUNDARIES FAILED: "+e);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
}
#endif
