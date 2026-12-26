#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Unify legacy visible doorways with the campaign's existing Interact
/// binding. Back up only affected scenes; do not touch entry IDs or colliders.</summary>
public static class DoorwayControlAuthoring
{
    [MenuItem("Tools/Opening Chapter/Align All Campaign Door Controls")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||
           SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        string prior=SceneManager.GetActiveScene().path;
        var names=SceneMapDataLoader.Load().GetReachableSceneNames();
        var paths=EditorBuildSettings.scenes.Where(s=>s.enabled&&names.Contains(Path.GetFileNameWithoutExtension(s.path))).Select(s=>s.path).ToArray();
        string backup=Path.Combine("Backups","DoorwayControls-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        var changed=new List<string>();int total=0,manual=0;
        try
        {
            // Read-only preflight, including legacy nested instances and secret doors.
            foreach(string path in paths)
            {
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
                foreach(var door in All(scene).Where(d=>names.Contains(d.sceneToLoad)))
                {
                    total++;if(door.RequiresInteraction){manual++;continue;}
                    var renderer=door.GetComponent<SpriteRenderer>();
                    var trigger=door.GetComponent<Collider2D>();
                    if(renderer==null||!renderer.enabled||trigger==null||!trigger.isTrigger)
                    {Debug.Log("DOOR CONTROLS: intentional non-visible passage left automatic: "+scene.name+"/"+door.name+" -> "+door.sceneToLoad);continue;}
                    changed.Add(path);
                    Debug.Log("DOOR CONTROLS: legacy visible door to convert: "+scene.name+"/"+door.name+" -> "+door.sceneToLoad+" entry "+door.targetEntryId);
                }
            }
            if(paths.Length!=70||total!=198||changed.Count==0)throw new InvalidOperationException("Unexpected campaign count; read-only audit "+paths.Length+" rooms "+total+" links "+changed.Count+" candidate doors.");
            Directory.CreateDirectory(backup);
            foreach(string path in changed.Distinct())File.Copy(path,Path.Combine(backup,Path.GetFileName(path)),false);
            int converted=0;
            foreach(string path in changed.Distinct())
            {
                var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
                foreach(var door in All(scene).Where(d=>!d.RequiresInteraction&&names.Contains(d.sceneToLoad)))
                {
                    var renderer=door.GetComponent<SpriteRenderer>();var trigger=door.GetComponent<Collider2D>();
                    if(renderer==null||!renderer.enabled||trigger==null||!trigger.isTrigger)continue;
                    var before=EditorJsonUtility.ToJson(trigger);string entry=door.targetEntryId,dest=door.sceneToLoad,require=door.RequiredInventoryItem;
                    var so=new SerializedObject(door);
                    so.FindProperty("requireInteraction").boolValue=true;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    PrefabUtility.RecordPrefabInstancePropertyModifications(door);
                    if(!door.RequiresInteraction||door.targetEntryId!=entry||door.sceneToLoad!=dest||door.RequiredInventoryItem!=require||EditorJsonUtility.ToJson(trigger)!=before)
                        throw new InvalidOperationException("Unexpected doorway identity or collision change: "+door.name);
                    converted++;
                }
                EditorSceneManager.MarkSceneDirty(scene);
                if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save "+path);
            }
            if(converted!=changed.Count)throw new InvalidOperationException("Saved count differs from audited count.");
            Debug.Log("DOOR CONTROLS AUTHORING PASSED: "+paths.Length+" rooms, "+total+" links, "+manual+" already manual, "+converted+" now converted; "+(total-manual-converted)+" intentional non-visible passages. All original entry IDs and trigger geometry preserved. Backup "+backup);
        }
        catch(Exception ex){Debug.LogError("DOOR CONTROLS AUTHORING FAILED: "+ex+" backup "+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static IEnumerable<RoomTransition> All(Scene scene)=>scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<RoomTransition>(true));
}
#endif