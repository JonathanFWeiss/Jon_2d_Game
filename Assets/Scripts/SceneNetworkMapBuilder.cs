#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class SceneNetworkMapBuilder
{
    private const string MenuPath = "Tools/Scene Map/Rebuild Castle Scene Map";
    private const string ResourceAssetPath = "Assets/Resources/SceneNetworkMap.json";

    [MenuItem(MenuPath)]
    public static void RebuildCastleSceneMap()
    {
        Dictionary<string, string> scenePathsByName = BuildScenePathLookup();
        string startSceneName = ResolveStartSceneName(scenePathsByName);

        if (string.IsNullOrWhiteSpace(startSceneName) ||
            !scenePathsByName.ContainsKey(startSceneName))
        {
            Debug.LogError("Scene map could not find Castle1 or CastleStart under Assets/Scenes.");
            return;
        }

        SceneMapGraph graph = BuildGraph(startSceneName, scenePathsByName);
        string json = SceneMapDataLoader.ToJson(graph.StartSceneName, graph.Connections);

        File.WriteAllText(ResourceAssetPath, json + System.Environment.NewLine);
        AssetDatabase.ImportAsset(ResourceAssetPath);
        Debug.Log($"Rebuilt scene map with {graph.Connections.Count} connection(s) starting at {graph.StartSceneName}.");
    }

    [MenuItem("Tools/Scene Map/Validate Room Links")]
    public static void ValidateRoomLinks()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Stop Play Mode before validating room links.");
            return;
        }

        Dictionary<string, string> scenePaths = BuildScenePathLookup();
        string start = ResolveStartSceneName(scenePaths);
        if (string.IsNullOrWhiteSpace(start))
        {
            Debug.LogError("Room validation could not find the enabled castle start scene.");
            return;
        }

        var entriesByScene = new Dictionary<string, HashSet<string>>(System.StringComparer.Ordinal);
        var links = new List<(string From, string To, string EntryId, string Door)>();
        var pending = new Queue<string>();
        pending.Enqueue(start);
        int issues = 0;
        int draftRoutes = 0;
        int healthIdIssues = 0;
        var healthPickupIds = new HashSet<string>(System.StringComparer.Ordinal);

        // Walk only enabled, reachable scenes. Opening and closing is read-only;
        // already-open scenes remain open and no scene or save data is written.
        while (pending.Count > 0)
        {
            string sceneName = pending.Dequeue();
            if (entriesByScene.ContainsKey(sceneName))
                continue;

            var ids = new HashSet<string>(System.StringComparer.Ordinal);
            entriesByScene.Add(sceneName, ids);
            Scene scene = OpenSceneForRead(scenePaths[sceneName], out bool openedByValidator);
            try
            {
                foreach (GameObject root in scene.GetRootGameObjects())
                {
                    foreach (RoomEntryPoint entry in root.GetComponentsInChildren<RoomEntryPoint>(true))
                    {
                        if (entry == null || !entry.isActiveAndEnabled)
                            continue;
                        if (string.IsNullOrWhiteSpace(entry.entryId) || !ids.Add(entry.entryId))
                        {
                            Debug.LogError($"Room '{sceneName}' has a blank or duplicate entry ID '{entry.entryId}' on '{entry.name}'.");
                            issues++;
                        }
                    }

                    // Count inactive chests too; some are reveal or encounter rewards.
                    foreach (MaxHealthPickup health in root.GetComponentsInChildren<MaxHealthPickup>(true))
                    {
                        string pickupId = health.PersistentPickupId;
                        if (string.IsNullOrWhiteSpace(pickupId) || !healthPickupIds.Add(pickupId.Trim()))
                        {
                            Debug.LogError($"Room '{sceneName}' has a blank or duplicate health pickup ID '{pickupId}' on '{health.name}'.");
                            healthIdIssues++;
                        }
                    }

                    foreach (GarrisonSupplyPost merchant in root.GetComponentsInChildren<GarrisonSupplyPost>(true))
                    {
                        string rewardId = merchant.PersistentRewardId;
                        if (string.IsNullOrWhiteSpace(rewardId) || !healthPickupIds.Add(rewardId.Trim()) || merchant.CoinCost <= 0)
                        {
                            Debug.LogError($"Room '{sceneName}' has an invalid or duplicate merchant reward ID '{rewardId}' on '{merchant.name}'.");
                            healthIdIssues++;
                        }
                    }
                    foreach (RoomTransition door in root.GetComponentsInChildren<RoomTransition>(true))
                    {
                        if (door == null || !door.isActiveAndEnabled)
                            continue;
                        if (string.IsNullOrWhiteSpace(door.sceneToLoad))
                        {
                            Debug.LogError($"Room '{sceneName}' has a blank destination on '{door.name}'.");
                            issues++;
                            continue;
                        }

                        string destination = Path.GetFileNameWithoutExtension(door.sceneToLoad.Trim());
                        if (!scenePaths.ContainsKey(destination))
                        {
                            Debug.LogWarning($"Room '{sceneName}' door '{door.name}' targets draft or unavailable scene '{destination}'. The runtime guard will block this door.");
                            draftRoutes++;
                            continue;
                        }

                        links.Add((sceneName, destination, door.targetEntryId, door.name));
                        if (!entriesByScene.ContainsKey(destination))
                            pending.Enqueue(destination);
                    }
                }
            }
            finally
            {
                if (openedByValidator)
                    EditorSceneManager.CloseScene(scene, true);
            }
        }

        foreach (var link in links)
        {
            // A blank target entry is intentionally supported as default spawn.
            if (string.IsNullOrWhiteSpace(link.EntryId))
                continue;
            if (!entriesByScene[link.To].Contains(link.EntryId))
            {
                Debug.LogError($"Room '{link.From}' door '{link.Door}' targets missing entry '{link.EntryId}' in '{link.To}'.");
                issues++;
            }
        }

        string summary = $"Validated {entriesByScene.Count} reachable room(s), {links.Count} enabled link(s), {draftRoutes} unavailable route(s), {issues} entry/destination issue(s).";
        summary += $" Health rewards: {healthPickupIds.Count} unique ID(s), {healthIdIssues} issue(s).";
        if (issues > 0 || healthIdIssues > 0)
            Debug.LogError(summary);
        else
            Debug.Log(summary);
    }

    [MenuItem("Tools/Player Data/Test Permanent Rewards (In Memory)")]
    public static void TestPermanentRewards()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Stop Play Mode before running the permanent rewards self-test.");
            return;
        }

        // Never touch real save slots. Restore any in-memory edit-mode state afterward.
        PlayerSaveData original = PlayerData.CreateSaveData();
        try
        {
            PlayerData.Reset();
            ExpectRewardTest(PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName), "First dash grants ability.");
            ExpectRewardTest(!PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName), "Duplicate dash cannot be granted.");
            ExpectRewardTest(PlayerData.TryGrantUniqueInventoryItem(PlayerData.DoubleJumpPickupItemName), "Double jump is independent.");
            ExpectRewardTest(PlayerData.TryGrantUniqueInventoryItem(PlayerData.WallJumpPickupItemName), "Wall jump is independent.");
            ExpectRewardTest(!PlayerData.TryCollectHealthPickup("", 1, out _), "Blank IDs cannot grant hearts.");
            ExpectRewardTest(PlayerData.TryCollectHealthPickup("test-health-a", 1, out int first) && first == 1, "First pickup adds one heart.");
            ExpectRewardTest(!PlayerData.TryCollectHealthPickup("test-health-a", 1, out _), "Same ID cannot grant twice.");
            ExpectRewardTest(PlayerData.TryCollectHealthPickup("test-health-b", 2, out int second) && second == 2, "Different pickup can add two hearts.");
            ExpectRewardTest(PlayerData.MaxHP == 6, "Total health matches distinct rewards.");

            string json = JsonUtility.ToJson(PlayerData.CreateSaveData());
            PlayerData.Reset();
            ExpectRewardTest(PlayerData.MaxHP == 3 && !PlayerData.HasInventoryItem(PlayerData.DashPickupItemName), "New game clears reward state.");
            PlayerData.ApplySaveData(JsonUtility.FromJson<PlayerSaveData>(json));
            ExpectRewardTest(PlayerData.MaxHP == 6 && PlayerData.HasCollectedHealthPickup("test-health-a"), "JSON round trip retains health reward IDs.");
            ExpectRewardTest(PlayerData.HasInventoryItem(PlayerData.DashPickupItemName), "JSON round trip retains abilities.");
            ExpectRewardTest(!PlayerData.TryCollectHealthPickup("test-health-b", 2, out _), "Reloaded reward cannot regrant.");

            var legacy = new PlayerSaveData { version = 2, hp = 5 };
            legacy.inventoryItems.Add(new PlayerInventorySaveItem { itemName = PlayerData.MaxHealthPickupItemName, count = 2 });
            legacy.inventoryItems.Add(new PlayerInventorySaveItem { itemName = PlayerData.DashPickupItemName, count = 1 });
            PlayerData.ApplySaveData(legacy);
            ExpectRewardTest(PlayerData.MaxHP == 5, "Older saves retain existing maximum health.");
            ExpectRewardTest(!PlayerData.TryGrantUniqueInventoryItem(PlayerData.DashPickupItemName), "Legacy ability stays unique.");
            ExpectRewardTest(PlayerData.TryCollectHealthPickup("castle-start-health-01", 1, out int credited) && credited == 0, "Previously credited heart does not inflate max HP.");
            ExpectRewardTest(PlayerData.TryCollectHealthPickup("test-future-health", 1, out int future) && future == 1, "New-world rewards aren't consumed by old credits.");
            PlayerData.ApplySaveData(JsonUtility.FromJson<PlayerSaveData>(JsonUtility.ToJson(PlayerData.CreateSaveData())));
            ExpectRewardTest(PlayerData.TryCollectHealthPickup("castle-2-health-01", 1, out int creditedAfterReload) && creditedAfterReload == 0, "Remaining legacy credit survives reload.");
            ExpectRewardTest(PlayerData.TryCollectHealthPickup("castle-3-health-01", 1, out int earned) && earned == 1, "Newly earned health is granted after legacy credits.");
            ExpectRewardTest(PlayerData.MaxHP == 7, "Legacy migration and new rewards balance correctly.");

            Debug.Log("Permanent Rewards self-test PASSED: unique abilities, unique health IDs, reset, JSON round-trip, and v2 migration. No save slots were written.");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Permanent Rewards self-test FAILED: {ex}");
        }
        finally
        {
            PlayerData.ApplySaveData(original);
        }
    }

    private static void ExpectRewardTest(bool condition, string message)
    {
        if (!condition)
            throw new System.InvalidOperationException(message);
    }

    private static Dictionary<string, string> BuildScenePathLookup()
    {
        Dictionary<string, string> scenePathsByName = new Dictionary<string, string>(System.StringComparer.Ordinal);
        // The player can only travel to enabled build scenes. Keep draft scenes out of the map.
        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (!buildScene.enabled || string.IsNullOrWhiteSpace(buildScene.path))
                continue;

            string sceneName = Path.GetFileNameWithoutExtension(buildScene.path);
            if (!scenePathsByName.ContainsKey(sceneName))
            {
                scenePathsByName.Add(sceneName, buildScene.path);
            }
        }

        return scenePathsByName;
    }

    private static string ResolveStartSceneName(Dictionary<string, string> scenePathsByName)
    {
        if (scenePathsByName.ContainsKey(SceneMapDataLoader.CastleOneDisplayName))
            return SceneMapDataLoader.CastleOneDisplayName;

        if (scenePathsByName.ContainsKey(SceneMapDataLoader.DefaultStartSceneName))
            return SceneMapDataLoader.DefaultStartSceneName;

        return null;
    }

    private static SceneMapGraph BuildGraph(string startSceneName, Dictionary<string, string> scenePathsByName)
    {
        List<SceneMapConnection> connections = new List<SceneMapConnection>();
        Queue<string> pendingScenes = new Queue<string>();
        HashSet<string> visitedScenes = new HashSet<string>(System.StringComparer.Ordinal);

        pendingScenes.Enqueue(startSceneName);

        while (pendingScenes.Count > 0)
        {
            string currentSceneName = pendingScenes.Dequeue();
            if (!visitedScenes.Add(currentSceneName))
                continue;

            if (!scenePathsByName.TryGetValue(currentSceneName, out string scenePath))
                continue;

            foreach (SceneMapConnection connection in ReadOutgoingScenes(scenePath))
            {
                string nextSceneName = connection.toScene;
                if (!scenePathsByName.ContainsKey(nextSceneName))
                    continue;

                connections.Add(connection);

                if (!visitedScenes.Contains(nextSceneName))
                {
                    pendingScenes.Enqueue(nextSceneName);
                }
            }
        }

        return SceneMapDataLoader.CreateGraph(startSceneName, connections);
    }

    private static IEnumerable<SceneMapConnection> ReadOutgoingScenes(string scenePath)
    {
        Scene scene = OpenSceneForRead(scenePath, out bool openedByBuilder);

        try
        {
            foreach (GameObject rootObject in scene.GetRootGameObjects())
            {
                RoomTransition[] transitions = rootObject.GetComponentsInChildren<RoomTransition>(true);
                foreach (RoomTransition transition in transitions)
                {
                    if (transition != null && transition.isActiveAndEnabled &&
                        !string.IsNullOrWhiteSpace(transition.sceneToLoad))
                    {
                        yield return new SceneMapConnection(scene.name, transition.sceneToLoad.Trim(), transition.RequiredInventoryItem);
                    }
                }
            }
        }
        finally
        {
            if (openedByBuilder)
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }

    private static Scene OpenSceneForRead(string scenePath, out bool openedByBuilder)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene loadedScene = SceneManager.GetSceneAt(i);
            if (loadedScene.path == scenePath)
            {
                openedByBuilder = false;
                return loadedScene;
            }
        }

        openedByBuilder = true;
        return EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
    }
}
#endif
