#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Convenience menu for the existing audited authoring commands.
/// Runs only in a clean edit-mode scene; each underlying validation reports
/// its actual independent result. Does not touch player saves or build files.</summary>
public static class AdventureMilestoneQa
{
    [MenuItem("Tools/Adventure QA/Refresh and Validate World")]
    static void RefreshWorld()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty)){Debug.LogWarning("Save scene edits first and run in Edit Mode.");return;}
        foreach(string command in new[]{"Tools/Scene Map/Rebuild Castle Scene Map","Tools/Scene Map/Bake Room Geometry Footprints","Tools/Bestiary/Build Portrait Atlas","Tools/Scene Map/Validate Room Links","Tools/Room Design/Audit Reachable Gameplay Rooms"})
            if(!EditorApplication.ExecuteMenuItem(command)){Debug.LogError("Adventure QA could not invoke "+command);return;}
        Debug.Log("ADVENTURE QA COMMANDS FINISHED: inspect the graph, footprint, portrait, link and gameplay-audit results above.");
    }
    [MenuItem("Tools/Adventure QA/Smoke Test World Map")]
    static void Map()=>EditorApplication.ExecuteMenuItem("Tools/Scene Map/Smoke Test World Map");
    [MenuItem("Tools/Adventure QA/Build Windows QA Copy")]
    static void Build()=>EditorApplication.ExecuteMenuItem("Tools/Opening Chapter/Build Windows QA Copy");
}
#endif
