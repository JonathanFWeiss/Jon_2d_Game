#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering.Universal;

public static partial class CastleOpeningAuthoring
{
    private const string RootName = "Opening Chapter - Arrival";

    [MenuItem("Tools/Opening Chapter/Author Castle Approach")]
    private static void AuthorCastleApproach()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || scene.name != "CastleStart")
        {
            Debug.LogWarning("Open CastleStart in Edit Mode before authoring the arrival.");
            return;
        }

        GameObject[] roots = scene.GetRootGameObjects();
        if (roots.Any(root => root.name == RootName))
        {
            Debug.LogWarning("Castle approach already exists. No changes made.");
            return;
        }

        GameObject jetpack = roots.SingleOrDefault(root => root.name.Trim() == "Jetpack Pancake");
        GameObject warriorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        GameObject coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");

        if (jetpack == null || warriorPrefab == null || coinPrefab == null || font == null ||
            outline == null || warriorPrefab.GetComponent<EnemyBase>() == null ||
            coinPrefab.GetComponent<CoinPickup>() == null)
        {
            Debug.LogError("Opening chapter assets could not be resolved; no changes made.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author castle arrival");
        GameObject root = NewObject(RootName, null, Vector3.zero);

        // The opening corridor is wide, flat terrain before the existing first spike.
        CreateLabel(root.transform, "Arrival sign", new Vector3(-76.5f, 7.2f, 0),
            "<color=#F3C77A><b>THE OUTER APPROACH</b></color>\n<size=80%>Find Pip in the Donut Garrison.\nMove: A / D or left stick</size>", font, outline, 5.5f, 9f);
        CreateLabel(root.transform, "Jump sign", new Vector3(-73.8f, 3.7f, 0),
            "Jump: SPACE / south button", font, outline, 4.5f, 6f);
        CreateLabel(root.transform, "Combat sign", new Vector3(-67.5f, 5.5f, 0),
            "Attack: left click / west button", font, outline, 4.5f, 7f);

        int coinIndex = 0;
        foreach (float x in new[] { -79f, -77f, -75f })
        {
            GameObject coin = InstantiatePrefab(coinPrefab, root.transform, new Vector3(x, 2f, 0));
            coin.name = "Arrival coin";
            coin.GetComponent<CoinPickup>().pickupDelay = 0f;
            PrefabUtility.RecordPrefabInstancePropertyModifications(coin.GetComponent<CoinPickup>());
            AssignArrivalCoinId(coin.GetComponent<CoinPickup>(), ++coinIndex);
        }

        // First combat: one simple ground foe beyond the spike, not a charging aerial foe.
        GameObject warrior = InstantiatePrefab(warriorPrefab, root.transform, new Vector3(-66.5f, 3f, 0));
        warrior.name = "Recruit pancake";
        EnemyBase stats = warrior.GetComponent<EnemyBase>();
        stats.hp = 1;
        stats.moveSpeed = 1.5f;
        stats.coinDropCount = 1;
        PrefabUtility.RecordPrefabInstancePropertyModifications(stats);
        SetDormant(warrior);
        CreateZone(root.transform, "Recruit encounter", new Vector3(-64.5f, 6f, 0),
            new Vector2(13f, 14f), warrior);

        // Keep the original aerial opponent, but move it into the later approach.
        Undo.RecordObject(jetpack.transform, "Relocate aerial encounter");
        jetpack.transform.position = new Vector3(-54f, 12f, 0);
        PrefabUtility.RecordPrefabInstancePropertyModifications(jetpack.transform);
        SetDormant(jetpack);
        CreateZone(root.transform, "Aerial encounter", new Vector3(-47f, 12f, 0),
            new Vector2(26f, 28f), jetpack);

        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(undoGroup);
        Selection.activeGameObject = root;
        Debug.Log("Castle arrival authored: three guide coins, movement/jump/combat signs, ground recruit and delayed aerial encounter. Review and save CastleStart.");
    }

    [MenuItem("Tools/Opening Chapter/Author Donut Garrison")]
    private static void AuthorDonutGarrison()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "Castle6")
        {
            if (Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
            {
                Debug.LogWarning("Save open scene changes before authoring the garrison.");
                return;
            }
            scene = EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity", OpenSceneMode.Single);
        }
        const string hubName = "Donut Garrison - Safe Haven";
        GameObject[] roots = scene.GetRootGameObjects();
        if (roots.Any(go => go.name == hubName))
        {
            Debug.LogWarning("Donut garrison already exists. No changes made.");
            return;
        }

        Tilemap ground = roots.SingleOrDefault(go => go.name == "Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D cameraBounds = roots.SingleOrDefault(go => go.name == "CameraBounds")?.GetComponent<PolygonCollider2D>();
        GameObject checkpointPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        Material lit = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab")
            ?.GetComponentInChildren<SpriteRenderer>()?.sharedMaterial;

        const string spritePath = "Assets/Art/QuartermasterDonut.png";
        TextureImporter importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
        Sprite mural = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FranzettaDonuts.png");
        TileBase floor = ground != null ? ground.GetTile(new Vector3Int(-64, 0, 0)) : null;
        TileBase wall = ground != null ? ground.GetTile(new Vector3Int(-87, 3, 0)) : null;
        TileBase roof = ground != null ? ground.GetTile(new Vector3Int(-86, 6, 0)) : null;
        if (ground == null || cameraBounds == null || checkpointPrefab == null ||
            font == null || outline == null || lit == null || importer == null || mural == null ||
            floor == null || wall == null || roof == null)
        {
            Debug.LogError("Garrison assets or terrain samples missing; no scene changes made.");
            return;
        }

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 42;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        Sprite quartermaster = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        if (quartermaster == null)
        {
            Debug.LogError("Quartermaster sprite did not import; no scene changes made.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author Donut garrison");
        GameObject hub = NewObject(hubName, null, Vector3.zero);

        // Preserve the existing cavern and portal, close the accidental floor gap, and
        // make the room an enclosed and recognizably safe location.
        Undo.RegisterCompleteObjectUndo(ground, "Finish garrison terrain");
        foreach (int x in new[] {-63, -62})
            ground.SetTile(new Vector3Int(x, 0, 0), floor);
        for (int y = 1; y <= 12; y++)
        {
            if (!ground.HasTile(new Vector3Int(-87, y, 0)))
                ground.SetTile(new Vector3Int(-87, y, 0), wall);
            if (!ground.HasTile(new Vector3Int(-17, y, 0)))
                ground.SetTile(new Vector3Int(-17, y, 0), wall);
        }
        for (int x = -86; x < -17; x++)
        {
            Vector3Int cell = new Vector3Int(x, 12, 0);
            if (!ground.HasTile(cell))
                ground.SetTile(cell, roof);
        }
        // The template water surface isn't used in a safe enclosed garrison.
        GameObject water = roots.SingleOrDefault(go => go.name == "Swimmable Water");
        if (water != null)
        {
            Undo.RecordObject(water, "Disable unused template water");
            water.SetActive(false);
            PrefabUtility.RecordPrefabInstancePropertyModifications(water);
        }
        GameObject failSafe = roots.SingleOrDefault(go => go.name == "WaterHazard");
        SpriteRenderer failSafeRenderer = failSafe != null ? failSafe.GetComponent<SpriteRenderer>() : null;
        if (failSafeRenderer != null)
        {
            Undo.RecordObject(failSafeRenderer, "Hide fail-safe hazard surface");
            failSafeRenderer.enabled = false;
            PrefabUtility.RecordPrefabInstancePropertyModifications(failSafeRenderer);
        }
        ground.RefreshAllTiles();
        EditorUtility.SetDirty(ground);

        Undo.RecordObject(cameraBounds, "Fit camera to garrison");
        cameraBounds.pathCount = 1;
        cameraBounds.SetPath(0, new[]
        {
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-87, -3, 0)),
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-16, -3, 0)),
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-16, 13, 0)),
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-87, 13, 0))
        });

        CreateLabel(hub.transform, "Garrison welcome", new Vector3(-76.5f, 7.5f, 0),
            "<color=#F3C77A><b>DONUT GARRISON</b></color>\n<size=80%>Pip and the King are east.</size>",
            font, outline, 5.5f, 11f);
        CreateLabel(hub.transform, "Return route", new Vector3(-81.5f, 4.6f, 0),
            "← Outer approach", font, outline, 4f, 5.5f);

        GameObject checkpoint = InstantiatePrefab(checkpointPrefab, hub.transform, new Vector3(-73f, 2.35f, 0));
        checkpoint.name = "Garrison rest station";
        Checkpoint rest = checkpoint.GetComponent<Checkpoint>();
        SerializedObject restSettings = new SerializedObject(rest);
        restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue = 0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue = true;
        restSettings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(rest);
        CreateLabel(hub.transform, "Rest station sign", new Vector3(-73f, 5.5f, 0),
            "<color=#D4E7DE>Rest and recover</color>\n<size=80%>Checkpoint and full health</size>", font, outline, 4.5f, 8f);

        GameObject npc = NewObject("Quartermaster Glaze", hub.transform, new Vector3(-56f, 2.4f, 0));
        SpriteRenderer npcRenderer = Undo.AddComponent<SpriteRenderer>(npc);
        npcRenderer.sprite = quartermaster;
        npcRenderer.sharedMaterial = lit;
        npcRenderer.sortingLayerName = "Ground Structure";
        npcRenderer.sortingOrder = 2;
        CreateLabel(hub.transform, "Quartermaster name", new Vector3(-56f, 4.25f, 0),
            "<color=#F3C77A>QUARTERMASTER GLAZE</color>", font, outline, 4.2f, 9f);
        GameObject dialogue = CreateLabel(hub.transform, "Quartermaster dialogue", new Vector3(-56f, 7.1f, 0),
            "<color=#F3C77A>“Mercenary. You're safe here.”</color>\n<size=85%>The Pancakes hold the old keep.\nIf anyone knows about your missing human,\nit may be their captain.</size>",
            font, outline, 4.5f, 12f);
        dialogue.GetComponent<TextMeshPro>().rectTransform.sizeDelta = new Vector2(12, 4);
        dialogue.SetActive(false);
        NearbyDialogue nearby = Undo.AddComponent<NearbyDialogue>(npc);
        SerializedObject dialogueSettings = new SerializedObject(nearby);
        dialogueSettings.FindProperty("messageObject").objectReferenceValue = dialogue;
        dialogueSettings.FindProperty("activationRadius").floatValue = 6.5f;
        dialogueSettings.ApplyModifiedProperties();

        GameObject muralObject = NewObject("War mural", hub.transform, new Vector3(-50.5f, 5.65f, 0));
        SpriteRenderer muralRenderer = Undo.AddComponent<SpriteRenderer>(muralObject);
        muralRenderer.sprite = mural;
        muralRenderer.sharedMaterial = lit;
        muralRenderer.sortingLayerName = "Background";
        muralRenderer.sortingOrder = 20;
        muralObject.transform.localScale = Vector3.one * 0.43f;
        muralRenderer.color = new Color(.68f,.62f,.57f,1);
        CreateLabel(hub.transform, "Mural caption", new Vector3(-50.5f, 3f, 0),
            "<color=#F3C77A>THE LONG WAR</color>\n<size=80%>No one here remembers how it began.</size>",
            font, outline, 3.1f, 10f);

        CreateLabel(hub.transform, "Garrison end", new Vector3(-22.5f, 5.8f, 0),
            "<color=#D4E7DE>SUPPLY POST</color>\n<size=80%>Return to the approach to continue east.</size>",
            font, outline, 4.2f, 10f);
        CreateWarmLight(hub.transform, new Vector3(-73f, 4.5f, 0), "Rest station lantern");
        CreateWarmLight(hub.transform, new Vector3(-56f, 4.5f, 0), "Quartermaster lantern");
        CreateWarmLight(hub.transform, new Vector3(-50.5f, 5f, 0), "War mural lantern");

        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(undoGroup);
        Selection.activeGameObject = hub;
        Debug.Log("Donut garrison authored: enclosed safe terrain, checkpoint/rest, original NPC conversation, mural, warm lighting, and return route. Review and save Castle6.");
    }

    private static void CreateWarmLight(Transform parent, Vector3 position, string name)
    {
        GameObject go = NewObject(name, parent, position);
        Light2D light = Undo.AddComponent<Light2D>(go);
        light.lightType = Light2D.LightType.Point;
        light.color = new Color(1f, 0.79f, 0.48f);
        light.intensity = 0.85f;
        light.pointLightInnerRadius = 1.5f;
        light.pointLightOuterRadius = 9f;
        SerializedObject lightSettings = new SerializedObject(light);
        SerializedProperty layers = lightSettings.FindProperty("m_ApplyToSortingLayers");
        string[] layerNames = { "Background", "Ground Structure", "Hero", "NPCs", "Foreground" };
        layers.arraySize = layerNames.Length;
        for (int i = 0; i < layerNames.Length; i++)
            layers.GetArrayElementAtIndex(i).intValue = SortingLayer.NameToID(layerNames[i]);
        lightSettings.ApplyModifiedProperties();
    }
    [MenuItem("Tools/Opening Chapter/Connect Early Garrison Doorway")]
    private static void ConnectGarrisonDoorway()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "CastleStart")
        {
            if (Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
            {
                Debug.LogWarning("Save open scene changes before connecting the garrison.");
                return;
            }
            scene = EditorSceneManager.OpenScene("Assets/Scenes/CastleStart.unity", OpenSceneMode.Single);
        }

        GameObject[] roots = scene.GetRootGameObjects();
        GameObject arrival = roots.SingleOrDefault(go => go.name == RootName);
        if (arrival == null || arrival.transform.Find("Garrison doorway sign") != null)
        {
            Debug.LogWarning("Author the castle approach first, or the garrison doorway is already connected.");
            return;
        }

        RoomTransition portal = roots.SelectMany(go => go.GetComponentsInChildren<RoomTransition>(true))
            .SingleOrDefault(link => link.sceneToLoad == "Castle6");
        RoomEntryPoint entry = roots.SelectMany(go => go.GetComponentsInChildren<RoomEntryPoint>(true))
            .SingleOrDefault(point => point.entryId == "Castle6toCastleStart");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if (portal == null || entry == null || font == null || outline == null)
        {
            Debug.LogError("Garrison portal, return entry or font could not be resolved. No changes made.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Connect early garrison doorway");
        // Put the optional hub on the main ground-level corridor, before the first spike.
        // This no longer demands a movement ability just to access the safe haven.
        Undo.RecordObject(portal.transform, "Relocate garrison portal");
        portal.transform.position = new Vector3(-76.3f, 3.2f, 0);
        portal.transform.localScale = new Vector3(3.4f, 3.4f, 1);
        PrefabUtility.RecordPrefabInstancePropertyModifications(portal.transform);
        SerializedObject portalSettings = new SerializedObject(portal);
        portalSettings.FindProperty("requireInteraction").boolValue = true;
        portalSettings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(portal);

        // Enter beside the portal, not inside its trigger, when coming back.
        Undo.RecordObject(entry.transform, "Move garrison return point");
        entry.transform.position = new Vector3(-78.7f, 2.8f, 0);

        GameObject doorwaySign = CreateLabel(arrival.transform, "Garrison doorway sign",
            new Vector3(-76.3f, 5.2f, 0),
            "<color=#F3C77A>GARRISON</color>  <size=80%>E / north button</size>",
            font, outline, 4.3f, 6.5f);
        Transform jumpSign = arrival.transform.Find("Jump sign");
        if (jumpSign != null)
        {
            Undo.RecordObject(jumpSign, "Space the jump hint from the doorway");
            jumpSign.position = new Vector3(-72.2f, 3.9f, 0);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(undoGroup);
        Selection.activeGameObject = doorwaySign;
        Debug.Log("Early garrison door connected. The same room IDs are preserved; interact to enter and explore normally to pass by.");
    }
    [MenuItem("Tools/Opening Chapter/Make Arrival Coins One-Time")]
    private static void AssignArrivalCoinIds()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "CastleStart")
        {
            if (Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
            {
                Debug.LogWarning("Save open scenes first.");
                return;
            }
            scene = EditorSceneManager.OpenScene("Assets/Scenes/CastleStart.unity", OpenSceneMode.Single);
        }
        GameObject arrival = scene.GetRootGameObjects().SingleOrDefault(go => go.name == RootName);
        CoinPickup[] coins = arrival != null
            ? arrival.GetComponentsInChildren<CoinPickup>(true).OrderBy(coin => coin.transform.position.x).ToArray()
            : new CoinPickup[0];
        if (coins.Length != 3)
        {
            Debug.LogError("Expected exactly three arrival coins; no changes made.");
            return;
        }
        for (int i = 0; i < coins.Length; i++)
            AssignArrivalCoinId(coins[i], i + 1);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Arrival coins now have stable one-time reward IDs.");
    }

    private static void AssignArrivalCoinId(CoinPickup coin, int index)
    {
        SerializedObject serialized = new SerializedObject(coin);
        serialized.FindProperty("persistentPickupId").stringValue = $"castle-arrival-coin-{index:00}";
        serialized.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(coin);
    }

    [MenuItem("Tools/Opening Chapter/Configure First Stack Progression")]
    private static void ConfigureFirstStackProgression()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "Castle3")
        {
            if (Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
            {
                Debug.LogWarning("Save open scenes first.");
                return;
            }
            scene = EditorSceneManager.OpenScene("Assets/Scenes/Castle3.unity", OpenSceneMode.Single);
        }

        GameObject[] roots = scene.GetRootGameObjects();
        if (roots.Any(go => go.name == "First Stack - Progression"))
        {
            Debug.LogWarning("First Stack progression already configured.");
            return;
        }
        EnemyGauntletRoom bossArena = roots.SelectMany(go => go.GetComponentsInChildren<EnemyGauntletRoom>(true))
            .SingleOrDefault();
        DashPickup dashPickup = roots.SelectMany(go => go.GetComponentsInChildren<DashPickup>(true))
            .SingleOrDefault();
        RoomTransition nextRoute = roots.SelectMany(go => go.GetComponentsInChildren<RoomTransition>(true))
            .SingleOrDefault(link => link.sceneToLoad == "Castle4");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if (bossArena == null || dashPickup == null || nextRoute == null || font == null || outline == null)
        {
            Debug.LogError("First Stack arena, dash chest or next route missing; no changes made.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Configure First Stack progression");
        GameObject root = NewObject("First Stack - Progression", null, Vector3.zero);
        Undo.RecordObject(dashPickup.transform, "Move dash chest after the boss");
        dashPickup.transform.position = new Vector3(-27.8f, 1.93f, 0);
        PrefabUtility.RecordPrefabInstancePropertyModifications(dashPickup.transform);
        SetDormant(dashPickup.gameObject);

        SerializedObject arena = new SerializedObject(bossArena);
        arena.FindProperty("completionLogKey").stringValue = "castle3-first-stack";
        SerializedProperty rewards = arena.FindProperty("completionRewardObjects");
        rewards.arraySize = 1;
        rewards.GetArrayElementAtIndex(0).objectReferenceValue = dashPickup.gameObject;
        arena.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(bossArena);

        // Return routes stay unrestricted. The next route waits for the movement reward.
        SerializedObject route = new SerializedObject(nextRoute);
        route.FindProperty("requiredInventoryItem").stringValue = PlayerData.DashPickupItemName;
        route.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(nextRoute);
        CreateLabel(root.transform, "Arena approach sign", new Vector3(-58f, 5.8f, 0),
            "<color=#F3C77A><b>THE FIRST STACK</b></color>\n<size=80%>Defeat the captain to claim Dash.</size>",
            font, outline, 5.2f, 10f);
        CreateLabel(root.transform, "Dash reward sign", new Vector3(-27.8f, 4.4f, 0),
            "<color=#F3C77A>DASH</color>\n<size=80%>Claim your reward after victory.</size>", font, outline, 4.8f, 9f);
        CreateLabel(root.transform, "Signal tower route sign", new Vector3(-20.5f, 3.8f, 0),
            "<size=80%>Signal tower • Dash required</size>", font, outline, 4.3f, 7f);

        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(undoGroup);
        Selection.activeGameObject = root;
        Debug.Log("First Stack progression configured: Dash chest is revealed on victory, old completion keys remain supported, and the onward route requires Dash.");
    }

    [MenuItem("Tools/Opening Chapter/Author Signal Tower")]
    private static void AuthorSignalTower()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "Castle4")
        {
            if (Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
            {
                Debug.LogWarning("Save open scenes first.");
                return;
            }
            scene = EditorSceneManager.OpenScene("Assets/Scenes/Castle4.unity", OpenSceneMode.Single);
        }

        GameObject[] roots = scene.GetRootGameObjects();
        const string towerName = "Signal Tower - Dash Trial";
        if (roots.Any(go => go.name == towerName))
        {
            Debug.LogWarning("Signal tower already authored.");
            return;
        }
        Tilemap ground = roots.SingleOrDefault(go => go.name == "Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D cameraBounds = roots.SingleOrDefault(go => go.name == "CameraBounds")?.GetComponent<PolygonCollider2D>();
        GameObject beamPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Hazards/Beam.prefab");
        GameObject checkpointPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        TileBase floor = ground != null ? ground.GetTile(new Vector3Int(-64, 0, 0)) : null;
        TileBase wall = ground != null ? ground.GetTile(new Vector3Int(-87, 3, 0)) : null;
        TileBase roof = ground != null ? ground.GetTile(new Vector3Int(-86, 6, 0)) : null;
        if (ground == null || cameraBounds == null || beamPrefab == null || checkpointPrefab == null ||
            coinPrefab == null || font == null || outline == null || floor == null || wall == null || roof == null)
        {
            Debug.LogError("Signal Tower assets or terrain samples missing; no scene changes made.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author Signal Tower");
        GameObject root = NewObject(towerName, null, Vector3.zero);

        Undo.RegisterCompleteObjectUndo(ground, "Finish signal tower terrain");
        foreach (int x in new[] {-63, -62})
            ground.SetTile(new Vector3Int(x, 0, 0), floor);
        for (int y = 1; y <= 12; y++)
        {
            Vector3Int left = new Vector3Int(-87, y, 0);
            Vector3Int right = new Vector3Int(-17, y, 0);
            if (!ground.HasTile(left)) ground.SetTile(left, wall);
            if (!ground.HasTile(right)) ground.SetTile(right, wall);
        }
        for (int x = -86; x < -17; x++)
        {
            Vector3Int cell = new Vector3Int(x, 12, 0);
            if (!ground.HasTile(cell)) ground.SetTile(cell, roof);
        }
        // Raised second crossing: two one-unit steps up and down, both reachable with a base jump.
        for (int x = -55; x <= -44; x++)
            ground.SetTile(new Vector3Int(x, 1, 0), floor);
        for (int x = -54; x <= -45; x++)
            ground.SetTile(new Vector3Int(x, 2, 0), floor);
        ground.RefreshAllTiles();
        EditorUtility.SetDirty(ground);

        Undo.RecordObject(cameraBounds, "Fit camera to tower");
        cameraBounds.pathCount = 1;
        cameraBounds.SetPath(0, new[]
        {
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-87, -3, 0)),
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-16, -3, 0)),
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-16, 13, 0)),
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-87, 13, 0))
        });
        GameObject water = roots.SingleOrDefault(go => go.name == "Swimmable Water");
        if (water != null) SetDormant(water);

        CreateLabel(root.transform, "Signal tower welcome", new Vector3(-76.5f, 7.5f, 0),
            "<color=#F3C77A><b>SIGNAL TOWER</b></color>\n<size=80%>Master the Dash beyond the captain's keep.</size>",
            font, outline, 5.4f, 12f);
        GameObject checkpoint = InstantiatePrefab(checkpointPrefab, root.transform, new Vector3(-74f, 2.35f, 0));
        checkpoint.name = "Tower recovery checkpoint";
        Checkpoint rest = checkpoint.GetComponent<Checkpoint>();
        SerializedObject restSettings = new SerializedObject(rest);
        restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue = 0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue = true;
        restSettings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(rest);
        CreateLabel(root.transform, "Tower rest sign", new Vector3(-74f, 5.35f, 0),
            "Recover before the trial.", font, outline, 4.4f, 8f);

        // Reuse the game's existing BeamHazard: collision is ignored only while actually dashing.
        GameObject first = InstantiatePrefab(beamPrefab, root.transform, new Vector3(-66.5f, 6.5f, 0));
        first.name = "Dash curtain - ground";
        first.transform.localScale = new Vector3(0.24f, 11f, 1f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(first.transform);
        CreateLabel(root.transform, "Ground dash hint", new Vector3(-69.7f, 5.4f, 0),
            "<color=#F3C77A>DASH</color>\n<size=80%>SHIFT / east button\nDash through the red curtain.</size>", font, outline, 4.6f, 8f);

        GameObject raised = InstantiatePrefab(beamPrefab, root.transform, new Vector3(-49.5f, 7.5f, 0));
        raised.name = "Dash curtain - raised";
        raised.transform.localScale = new Vector3(0.24f, 9f, 1f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(raised.transform);
        CreateLabel(root.transform, "Raised dash hint", new Vector3(-53.6f, 7.5f, 0),
            "<size=85%>Climb the steps.\nLand, then dash again.</size>", font, outline, 4.6f, 9f);

        GameObject cache = InstantiatePrefab(coinPrefab, root.transform, new Vector3(-28f, 2.15f, 0));
        cache.name = "Signal Tower dispatch cache";
        cache.transform.localScale = Vector3.one * 0.85f;
        PrefabUtility.RecordPrefabInstancePropertyModifications(cache.transform);
        CoinPickup coin = cache.GetComponent<CoinPickup>();
        coin.coinValue = 10;
        coin.pickupDelay = 0;
        SerializedObject coinSettings = new SerializedObject(coin);
        coinSettings.FindProperty("persistentPickupId").stringValue = "castle4-signal-cache-01";
        coinSettings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(coin);

        CreateLabel(root.transform, "Intercepted dispatch", new Vector3(-28f, 6.6f, 0),
            "<color=#F3C77A><b>INTERCEPTED DISPATCH</b></color>\n<size=80%>Collect the fallen before sunrise.\nKeep the wagons sealed. No questions.</size>",
            font, outline, 4.8f, 12f);
        CreateLabel(root.transform, "Lookout return hint", new Vector3(-28f, 3.9f, 0),
            "Take the cache. Return to the keep.", font, outline, 4.1f, 11f);
        CreateWarmLight(root.transform, new Vector3(-74, 4.4f, 0), "Tower rest lantern");
        CreateWarmLight(root.transform, new Vector3(-28, 5.4f, 0), "Dispatch cache lantern");

        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(undoGroup);
        Selection.activeGameObject = root;
        Debug.Log("Signal Tower authored: two dash curtains, a raised traversal, recovery checkpoint, one-time ten-coin cache, and a story clue.");
    }
    [MenuItem("Tools/Opening Chapter/Author Syrupworks Intake")]
    private static void AuthorSyrupworksIntake()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "Castle7")
        {
            if (Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
            {
                Debug.LogWarning("Save open scenes first.");
                return;
            }
            scene = EditorSceneManager.OpenScene("Assets/Scenes/Castle7.unity", OpenSceneMode.Single);
        }

        GameObject[] roots = scene.GetRootGameObjects();
        const string intakeName = "Syrupworks Intake";
        if (roots.Any(go => go.name == intakeName))
        {
            Debug.LogWarning("Syrupworks Intake already authored.");
            return;
        }

        Tilemap ground = roots.SingleOrDefault(go => go.name == "Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D cameraBounds = roots.SingleOrDefault(go => go.name == "CameraBounds")?.GetComponent<PolygonCollider2D>();
        GameObject water = roots.SingleOrDefault(go => go.name == "Swimmable Water");
        GameObject checkpointPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        GameObject warriorPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        TileBase floor = ground != null ? ground.GetTile(new Vector3Int(-64, 0, 0)) : null;
        TileBase wall = ground != null ? ground.GetTile(new Vector3Int(-87, 3, 0)) : null;
        TileBase roof = ground != null ? ground.GetTile(new Vector3Int(-86, 6, 0)) : null;
        if (ground == null || cameraBounds == null || water == null || checkpointPrefab == null ||
            coinPrefab == null || warriorPrefab == null || font == null || outline == null ||
            floor == null || wall == null || roof == null)
        {
            Debug.LogError("Syrupworks assets or terrain samples missing; no changes made.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int undoGroup = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author Syrupworks Intake");
        GameObject root = NewObject(intakeName, null, Vector3.zero);

        // Excavate a bounded five-unit-deep syrup basin between two dry banks.
        Undo.RegisterCompleteObjectUndo(ground, "Syrup basin terrain");
        for (int x = -62; x <= -46; x++)
        {
            for (int y = -4; y <= 0; y++)
                ground.SetTile(new Vector3Int(x, y, 0), null);
            ground.SetTile(new Vector3Int(x, -5, 0), floor);
        }
        for (int y = -5; y <= 0; y++)
        {
            ground.SetTile(new Vector3Int(-63, y, 0), wall);
            ground.SetTile(new Vector3Int(-45, y, 0), wall);
        }
        for (int y = 1; y <= 12; y++)
        {
            Vector3Int left = new Vector3Int(-87, y, 0);
            Vector3Int right = new Vector3Int(-17, y, 0);
            if (!ground.HasTile(left)) ground.SetTile(left, wall);
            if (!ground.HasTile(right)) ground.SetTile(right, wall);
        }
        for (int x = -86; x < -17; x++)
        {
            Vector3Int cell = new Vector3Int(x, 12, 0);
            if (!ground.HasTile(cell)) ground.SetTile(cell, roof);
        }
        ground.RefreshAllTiles();
        EditorUtility.SetDirty(ground);

        Undo.RecordObject(water.transform, "Resize water into syrup basin");
        water.transform.position = new Vector3(-53.5f, -2f, 0);
        water.transform.localScale = new Vector3(17f, 6f, 1f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(water.transform);
        SpriteRenderer waterRenderer = water.GetComponent<SpriteRenderer>();
        BoxCollider2D waterCollider = water.GetComponent<BoxCollider2D>();
        Undo.RecordObject(waterRenderer, "Tint the swimmable syrup");
        waterRenderer.color = new Color(0.76f, 0.37f, 0.08f, 0.84f);
        PrefabUtility.RecordPrefabInstancePropertyModifications(waterRenderer);
        Undo.RecordObject(waterCollider, "Align syrup trigger to the pool");
        waterCollider.offset = Vector2.zero;
        waterCollider.size = Vector2.one;
        PrefabUtility.RecordPrefabInstancePropertyModifications(waterCollider);
        EnableDeepSwimming(water.GetComponent<SwimmableWater>());

        Undo.RecordObject(cameraBounds, "Fit camera to intake");
        cameraBounds.pathCount = 1;
        cameraBounds.SetPath(0, new[]
        {
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-87, -6, 0)),
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-16, -6, 0)),
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-16, 13, 0)),
            (Vector2)cameraBounds.transform.InverseTransformPoint(new Vector3(-87, 13, 0))
        });

        CreateLabel(root.transform, "Intake arrival", new Vector3(-76.5f, 7.5f, 0),
            "<color=#F3C77A><b>SYRUPWORKS INTAKE</b></color>\n<size=80%>An old processing station beneath the keep.</size>",
            font, outline, 5.3f, 12f);
        GameObject checkpoint = InstantiatePrefab(checkpointPrefab, root.transform, new Vector3(-75f, 2.35f, 0));
        checkpoint.name = "Intake checkpoint";
        Checkpoint rest = checkpoint.GetComponent<Checkpoint>();
        SerializedObject restSettings = new SerializedObject(rest);
        restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue = 0;
        restSettings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(rest);
        CreateLabel(root.transform, "Pool hint", new Vector3(-65f, 5.2f, 0),
            "<color=#F3C77A>THE SYRUP BASIN</color>\n<size=80%>Swim with WASD / left stick.\nJump at the surface to climb out.</size>",
            font, outline, 4.5f, 11f);

        GameObject hiddenCache = InstantiatePrefab(coinPrefab, root.transform, new Vector3(-54f, -2.9f, 0));
        hiddenCache.name = "Sunken intake cache";
        CoinPickup coin = hiddenCache.GetComponent<CoinPickup>();
        coin.coinValue = 8;
        coin.pickupDelay = 0;
        SerializedObject coinSettings = new SerializedObject(coin);
        coinSettings.FindProperty("persistentPickupId").stringValue = "castle7-intake-cache-01";
        coinSettings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(coin);

        GameObject guard = InstantiatePrefab(warriorPrefab, root.transform, new Vector3(-36f, 3f, 0));
        guard.name = "Syrupworks patrol";
        SetDormant(guard);
        CreateZone(root.transform, "Intake patrol encounter", new Vector3(-33f, 6f, 0),
            new Vector2(22f, 12f), guard);
        CreateLabel(root.transform, "Intake warning", new Vector3(-41f, 6f, 0),
            "<color=#F3C77A>PROCESSING LINE</color>\n<size=80%>Pancake patrol ahead.</size>", font, outline, 4.8f, 9f);

        CreateLabel(root.transform, "Intake ledger", new Vector3(-26f, 6.7f, 0),
            "<color=#F3C77A>SHIFT LEDGER</color>\n<size=80%>Both armies reported another harvest.\nThe freight line must never stop.</size>",
            font, outline, 4.8f, 12f);
        CreateLabel(root.transform, "Intake freight closure", new Vector3(-26f, 3.9f, 0),
            "Freight lift sealed. Return through the intake.", font, outline, 4f, 11f);
        CreateWarmLight(root.transform, new Vector3(-75f, 4.5f, 0), "Intake checkpoint lamp");
        CreateWarmLight(root.transform, new Vector3(-54f, 0.5f, 0), "Syrup basin lantern");
        CreateWarmLight(root.transform, new Vector3(-27f, 5.5f, 0), "Ledger lamp");

        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(undoGroup);
        Selection.activeGameObject = root;
        Debug.Log("Syrupworks Intake authored: bounded swimmable syrup, sunken one-time cache, delayed patrol, checkpoint, and story ledger. Review and save before connecting.");
    }

    [MenuItem("Tools/Opening Chapter/Connect Syrupworks Intake")]
    private static void ConnectSyrupworksIntake()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
        {
            Debug.LogWarning("Save open scenes in Edit Mode before connecting Syrupworks.");
            return;
        }
        const string intakePath = "Assets/Scenes/Castle7.unity";
        Scene intake = SceneManager.GetActiveScene();
        if (intake.name != "Castle7")
            intake = EditorSceneManager.OpenScene(intakePath, OpenSceneMode.Single);
        if (!intake.GetRootGameObjects().Any(go => go.name == "Syrupworks Intake"))
        {
            Debug.LogError("Author and save the intake first.");
            return;
        }

        Scene junction = EditorSceneManager.OpenScene("Assets/Scenes/Castle2.unity", OpenSceneMode.Single);
        GameObject[] roots = junction.GetRootGameObjects();
        RoomTransition forward = roots.SelectMany(go => go.GetComponentsInChildren<RoomTransition>(true))
            .SingleOrDefault(link => link.sceneToLoad == "Castle7");
        RoomEntryPoint existingEntry = roots.SelectMany(go => go.GetComponentsInChildren<RoomEntryPoint>(true))
            .SingleOrDefault(entry => entry.entryId == "Castle7toCastle2");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if (forward == null || font == null || outline == null)
        {
            Debug.LogError("Existing Castle7 portal or sign assets missing.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Connect Syrupworks Intake");
        if (existingEntry == null)
        {
            GameObject entryObject = NewObject("RoomEntry Syrupworks", null, new Vector3(-59.5f, 22.4f, 0));
            RoomEntryPoint entry = Undo.AddComponent<RoomEntryPoint>(entryObject);
            entry.entryId = "Castle7toCastle2";
        }
        SerializedObject gate = new SerializedObject(forward);
        gate.FindProperty("requireInteraction").boolValue = true;
        gate.FindProperty("requiredInventoryItem").stringValue = PlayerData.DashPickupItemName;
        gate.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(forward);
        if (!roots.Any(go => go.name == "Syrupworks entrance sign"))
            CreateLabel(null, "Syrupworks entrance sign", new Vector3(-59.5f, 28.4f, 0),
                "<color=#F3C77A>SYRUPWORKS</color>\n<size=80%>Dash required • E / north button</size>",
                font, outline, 4.4f, 10f);

        EditorSceneManager.MarkSceneDirty(junction);
        Undo.CollapseUndoOperations(group);
        if (!EditorSceneManager.SaveScene(junction))
        {
            Debug.LogError("Could not save the junction; Castle7 was left out of the build.");
            return;
        }

        // Activate only this authored room; unfinished Castle8 remains intentionally excluded.
        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        int index = System.Array.FindIndex(scenes, entry => entry.path == intakePath);
        if (index < 0)
            EditorBuildSettings.scenes = scenes.Concat(new[] { new EditorBuildSettingsScene(intakePath, true) }).ToArray();
        else if (!scenes[index].enabled)
        {
            scenes[index].enabled = true;
            EditorBuildSettings.scenes = scenes;
        }
        SceneNetworkMapBuilder.RebuildCastleSceneMap();
        SceneNetworkMapBuilder.ValidateRoomLinks();
        Debug.Log("Syrupworks connected through the existing Castle2 route, now gated by Dash with a safe return entry. Castle7 enabled in the build.");
    }
    [MenuItem("Tools/Opening Chapter/Enable Intake Diving")]
    private static void EnableIntakeDiving()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || scene.name != "Castle7")
        {
            Debug.LogWarning("Open Castle7 in Edit Mode to enable intake diving.");
            return;
        }
        SwimmableWater water = scene.GetRootGameObjects()
            .SelectMany(go => go.GetComponentsInChildren<SwimmableWater>(true)).SingleOrDefault();
        if (water == null)
        {
            Debug.LogError("Syrup basin is missing.");
            return;
        }
        EnableDeepSwimming(water);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Four-direction swimming enabled for the deep syrup basin only.");
    }

    private static void EnableDeepSwimming(SwimmableWater water)
    {
        SerializedObject settings = new SerializedObject(water);
        settings.FindProperty("allowVerticalMovement").boolValue = true;
        settings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(water);
    }

    [MenuItem("Tools/Opening Chapter/Author Sky Archive")]
    private static void AuthorSkyArchive()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
        {
            Debug.LogWarning("Save open scenes in Edit Mode.");
            return;
        }
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "Castle8")
            scene = EditorSceneManager.OpenScene("Assets/Scenes/Castle8.unity", OpenSceneMode.Single);
        GameObject[] roots = scene.GetRootGameObjects();
        if (roots.Any(go => go.name == "Sky Archive"))
        {
            Debug.LogWarning("Sky Archive already authored.");
            return;
        }
        Tilemap ground = roots.SingleOrDefault(go => go.name == "Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds = roots.SingleOrDefault(go => go.name == "CameraBounds")?.GetComponent<PolygonCollider2D>();
        GameObject portalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject restPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject chestPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/TreasureChest.prefab");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        TileBase floor = ground != null ? ground.GetTile(new Vector3Int(-64, 0, 0)) : null;
        TileBase wall = ground != null ? ground.GetTile(new Vector3Int(-83, 3, 0)) : null;
        if (ground == null || bounds == null || portalPrefab == null || restPrefab == null ||
            chestPrefab == null || font == null || outline == null || floor == null || wall == null)
        {
            Debug.LogError("Archive assets or terrain samples missing; no changes made.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author Sky Archive");
        GameObject root = NewObject("Sky Archive", null, Vector3.zero);
        Undo.RegisterCompleteObjectUndo(ground, "Finish archive terrain");
        for (int x = -87; x <= -54; x++)
        {
            if (!ground.HasTile(new Vector3Int(x, 0, 0)))
                ground.SetTile(new Vector3Int(x, 0, 0), floor);
            ground.SetTile(new Vector3Int(x, 12, 0), floor);
        }
        for (int y = 1; y <= 12; y++)
        {
            ground.SetTile(new Vector3Int(-87, y, 0), wall);
            ground.SetTile(new Vector3Int(-54, y, 0), wall);
        }
        ground.RefreshAllTiles();
        EditorUtility.SetDirty(ground);
        ClearArchiveEntranceTiles(ground);
        Undo.RecordObject(bounds, "Fit archive camera");
        bounds.pathCount = 1;
        bounds.SetPath(0, new[]
        {
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87, -3, 0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-53, -3, 0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-53, 13, 0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87, 13, 0))
        });
        foreach (GameObject template in roots.Where(go => go.name == "Swimmable Water" ||
            go.name == "SpikeTile" || go.name == "Revolving Platform"))
            SetDormant(template);

        RoomEntryPoint entry = Undo.AddComponent<RoomEntryPoint>(
            NewObject("RoomEntry Castle5", root.transform, new Vector3(-79.2f, 2.8f, 0)));
        entry.entryId = "Castle5toCastle8";
        GameObject portal = InstantiatePrefab(portalPrefab, root.transform, new Vector3(-83.84f, 3.55f, 0));
        portal.name = "Return to the jellyworks";
        portal.transform.localScale = new Vector3(5.19f, 5.5f, 1);
        RoomTransition returnRoute = portal.GetComponent<RoomTransition>();
        returnRoute.sceneToLoad = "Castle5";
        returnRoute.targetEntryId = "Castle8toCastle5";
        PrefabUtility.RecordPrefabInstancePropertyModifications(portal.transform);
        PrefabUtility.RecordPrefabInstancePropertyModifications(returnRoute);

        CreateLabel(root.transform, "Archive arrival", new Vector3(-76.5f, 7.5f, 0),
            "<color=#F3C77A><b>SKY ARCHIVE</b></color>\n<size=80%>Above the jellyworks, a forgotten supply office.</size>",
            font, outline, 5.2f, 12f);
        GameObject checkpoint = InstantiatePrefab(restPrefab, root.transform, new Vector3(-74f, 2.35f, 0));
        checkpoint.name = "Archive recovery checkpoint";
        Checkpoint rest = checkpoint.GetComponent<Checkpoint>();
        SerializedObject restSettings = new SerializedObject(rest);
        restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue = 0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue = true;
        restSettings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(rest);

        // Customize only this new instance, never the base treasure chest asset.
        GameObject chest = InstantiatePrefab(chestPrefab, root.transform, new Vector3(-61f, 1.93f, 0));
        PrefabUtility.UnpackPrefabInstance(chest, PrefabUnpackMode.OutermostRoot, InteractionMode.UserAction);
        chest.name = "Archive heart reward";
        DashPickup original = chest.GetComponent<DashPickup>();
        if (original != null) Undo.DestroyObjectImmediate(original);
        MaxHealthPickup heart = Undo.AddComponent<MaxHealthPickup>(chest);
        SerializedObject heartSettings = new SerializedObject(heart);
        heartSettings.FindProperty("persistentPickupId").stringValue = "castle8-sky-archive-heart-01";
        heartSettings.ApplyModifiedProperties();

        CreateLabel(root.transform, "Archive reward sign", new Vector3(-61f, 4.5f, 0),
            "<color=#F3C77A>EXPLORER'S REWARD</color>\n<size=80%>A permanent heart for reaching the archive.</size>",
            font, outline, 4.8f, 11f);
        CreateLabel(root.transform, "Archive shipment note", new Vector3(-61f, 7.2f, 0),
            "<color=#D4E7DE>OUTBOUND FREIGHT DOCKET</color>\n<size=80%>Contents: battlefield recovery.\nDestination: transit station.</size>",
            font, outline, 4.3f, 12f);
        CreateWarmLight(root.transform, new Vector3(-74f, 4.5f, 0), "Archive rest lantern");
        CreateWarmLight(root.transform, new Vector3(-61f, 4.5f, 0), "Archive reward lantern");

        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(group);
        Selection.activeGameObject = root;
        Debug.Log("Sky Archive authored: new persistent heart, safe reward chamber, freight docket, and return portal. Save before connecting.");
    }

    [MenuItem("Tools/Opening Chapter/Connect Sky Archive")]
    private static void ConnectSkyArchive()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
        {
            Debug.LogWarning("Save open scenes first.");
            return;
        }
        const string archivePath = "Assets/Scenes/Castle8.unity";
        Scene archive = SceneManager.GetActiveScene();
        if (archive.name != "Castle8")
            archive = EditorSceneManager.OpenScene(archivePath, OpenSceneMode.Single);
        if (!archive.GetRootGameObjects().Any(go => go.name == "Sky Archive"))
        {
            Debug.LogError("Author and save Sky Archive first.");
            return;
        }
        Scene shaft = EditorSceneManager.OpenScene("Assets/Scenes/Castle5.unity", OpenSceneMode.Single);
        GameObject[] roots = shaft.GetRootGameObjects();
        RoomTransition forward = roots.SelectMany(go => go.GetComponentsInChildren<RoomTransition>(true))
            .SingleOrDefault(link => link.sceneToLoad == "Castle8");
        RoomEntryPoint back = roots.SelectMany(go => go.GetComponentsInChildren<RoomEntryPoint>(true))
            .SingleOrDefault(entry => entry.entryId == "Castle8toCastle5");
        GameObject restPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if (forward == null || restPrefab == null || font == null || outline == null)
        {
            Debug.LogError("Pogo shaft portal or authoring assets missing.");
            return;
        }
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Connect Sky Archive");
        GameObject routeRoot = roots.SingleOrDefault(go => go.name == "Jellyworks - Archive Route");
        if (routeRoot == null)
            routeRoot = NewObject("Jellyworks - Archive Route", null, Vector3.zero);
        if (back == null)
        {
            RoomEntryPoint point = Undo.AddComponent<RoomEntryPoint>(
                NewObject("RoomEntry Sky Archive", routeRoot.transform, new Vector3(-30f, 54f, 0)));
            point.entryId = "Castle8toCastle5";
        }
        Undo.RecordObject(forward, "Link Sky Archive entrance");
        forward.targetEntryId = "Castle5toCastle8";
        SerializedObject route = new SerializedObject(forward);
        route.FindProperty("requireInteraction").boolValue = true;
        route.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(forward);
        if (routeRoot.transform.Find("Jellyworks control sign") == null)
            CreateLabel(routeRoot.transform, "Jellyworks control sign", new Vector3(-74f, 6.8f, 0),
                "<color=#F3C77A><b>JELLYWORKS</b></color>\n<size=80%>Jump, then hold down and attack to bounce.\nQ or S + click / Enter; stick down + west button.</size>",
                font, outline, 5.2f, 12f);
        if (routeRoot.transform.Find("Sky Archive entrance sign") == null)
            CreateLabel(routeRoot.transform, "Sky Archive entrance sign", new Vector3(-30.5f, 55.5f, 0),
                "<color=#F3C77A>SKY ARCHIVE</color>\n<size=80%>E / north button</size>", font, outline, 4.4f, 8f);
        if (routeRoot.transform.Find("Jellyworks summit checkpoint") == null)
        {
            GameObject checkpoint = InstantiatePrefab(restPrefab, routeRoot.transform, new Vector3(-30.5f, 53.25f, 0));
            checkpoint.name = "Jellyworks summit checkpoint";
            checkpoint.transform.localScale *= 0.6f;
            PrefabUtility.RecordPrefabInstancePropertyModifications(checkpoint.transform);
            SerializedObject restSettings = new SerializedObject(checkpoint.GetComponent<Checkpoint>());
            restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue = 0;
            restSettings.ApplyModifiedProperties();
            PrefabUtility.RecordPrefabInstancePropertyModifications(checkpoint.GetComponent<Checkpoint>());
        }
        EditorSceneManager.MarkSceneDirty(shaft);
        Undo.CollapseUndoOperations(group);
        if (!EditorSceneManager.SaveScene(shaft))
        {
            Debug.LogError("Could not save shaft connection; Castle8 left out of the build.");
            return;
        }

        EditorBuildSettingsScene[] scenes = EditorBuildSettings.scenes;
        int index = System.Array.FindIndex(scenes, item => item.path == archivePath);
        if (index < 0)
            EditorBuildSettings.scenes = scenes.Concat(new[] { new EditorBuildSettingsScene(archivePath, true) }).ToArray();
        else if (!scenes[index].enabled)
        {
            scenes[index].enabled = true;
            EditorBuildSettings.scenes = scenes;
        }
        SceneNetworkMapBuilder.RebuildCastleSceneMap();
        SceneNetworkMapBuilder.ValidateRoomLinks();
        Debug.Log("Sky Archive connected: eighth room enabled with pogo mastery payoff and a return route.");
    }
    [MenuItem("Tools/Opening Chapter/Clear Archive Doorway")]
    private static void ClearArchiveDoorway()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || scene.name != "Castle8")
            return;
        Tilemap ground = scene.GetRootGameObjects().SingleOrDefault(go => go.name == "Ground")
            ?.GetComponentInChildren<Tilemap>();
        if (ground == null)
        {
            Debug.LogError("Archive ground tilemap missing.");
            return;
        }
        Undo.RegisterCompleteObjectUndo(ground, "Clear template doorway obstruction");
        ClearArchiveEntranceTiles(ground);
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Archive doorway is clear of the old template wall.");
    }

    private static void ClearArchiveEntranceTiles(Tilemap ground)
    {
        for (int x = -84; x <= -81; x++)
            for (int y = 1; y <= 8; y++)
                ground.SetTile(new Vector3Int(x, y, 0), null);
        ground.RefreshAllTiles();
        EditorUtility.SetDirty(ground);
    }
    [MenuItem("Tools/Opening Chapter/Consolidate Dash Rewards")]
    private static void ConsolidateDashRewards()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
        {
            Debug.LogWarning("Save open scenes first.");
            return;
        }
        // Only the First Stack should grant Dash. Preserve existing secret chest art
        // and locations, but turn the old demo ability duplicates into currency caches.
        string[] rooms = { "CastleStart", "Castle2", "Castle5" };
        foreach (string room in rooms)
        {
            Scene scene = EditorSceneManager.OpenScene($"Assets/Scenes/{room}.unity", OpenSceneMode.Single);
            GameObject[] roots = scene.GetRootGameObjects();
            DashPickup[] oldRewards = roots.SelectMany(go => go.GetComponentsInChildren<DashPickup>(true))
                .OrderBy(pickup => pickup.transform.position.x).ToArray();

            int expected = room == "Castle5" ? 2 : 1;
            if (oldRewards.Length != expected && oldRewards.Length != 0)
            {
                Debug.LogError($"Unexpected number of demo Dash chests in {room}: {oldRewards.Length}; no changes to this scene.");
                return;
            }
            for (int i = 0; i < oldRewards.Length; i++)
            {
                GameObject chest = oldRewards[i].gameObject;
                string originalName = chest.name;
                Undo.DestroyObjectImmediate(oldRewards[i]);
                if (chest.GetComponent<DashPickup>() != null)
                {
                    Debug.LogError("Could not remove the demo Dash component.");
                    return;
                }
                CoinPickup reward = Undo.AddComponent<CoinPickup>(chest);
                reward.coinValue = room == "Castle5" && i == 1 ? 3 : 8;
                reward.pickupDelay = 0;
                reward.playerLayer = LayerMask.GetMask("Player");
                SerializedObject serialized = new SerializedObject(reward);
                serialized.FindProperty("persistentPickupId").stringValue =
                    $"{room.ToLowerInvariant()}-former-dash-cache-{i + 1:00}";
                serialized.ApplyModifiedProperties();
                Debug.Log($"{room}: {originalName} now grants {reward.coinValue} one-time coins instead of Dash.");
            }

            if (room == "Castle2")
            {
                RoomTransition jellyworks = roots.SelectMany(go => go.GetComponentsInChildren<RoomTransition>(true))
                    .SingleOrDefault(link => link.sceneToLoad == "Castle5");
                if (jellyworks == null)
                {
                    Debug.LogError("Jellyworks forward route not found.");
                    return;
                }
                SerializedObject gate = new SerializedObject(jellyworks);
                gate.FindProperty("requiredInventoryItem").stringValue = PlayerData.DashPickupItemName;
                gate.ApplyModifiedProperties();
                PrefabUtility.RecordPrefabInstancePropertyModifications(jellyworks);
                if (!roots.Any(go => go.name == "Jellyworks entrance sign"))
                {
                    TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(
                        "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
                    Material outline = AssetDatabase.LoadAssetAtPath<Material>(
                        "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
                    if (font != null && outline != null)
                        CreateLabel(null, "Jellyworks entrance sign",
                            jellyworks.transform.position + new Vector3(0, 3.2f, 0),
                            "<color=#F3C77A>JELLYWORKS</color>\n<size=80%>Dash required</size>",
                            font, outline, 4.5f, 8f);
                }
            }

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
            {
                Debug.LogError($"Unable to save {room}.");
                return;
            }
        }
        Debug.Log("Demo Dash rewards consolidated. The First Stack is the only new Dash source; Jellyworks entry requires the earned Dash.");
    }
    [MenuItem("Tools/Opening Chapter/Update Jellyworks Controls")]
    private static void UpdateJellyworksControls()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (EditorApplication.isPlayingOrWillChangePlaymode || scene.name != "Castle5")
            return;
        TextMeshPro sign = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<TextMeshPro>(true))
            .SingleOrDefault(label => label.gameObject.name == "Jellyworks control sign");
        if (sign == null)
        {
            Debug.LogError("Jellyworks tutorial sign missing.");
            return;
        }
        Undo.RecordObject(sign, "Update pogo tutorial controls");
        sign.text = "<color=#F3C77A><b>JELLYWORKS</b></color>\n<size=80%>Jump, then hold down and attack to bounce.\nQ or S + click / Enter; stick down + west button.</size>";
        EditorSceneManager.MarkSceneDirty(scene);
    }

    [MenuItem("Tools/Opening Chapter/Author Freight Depot")]
    private static void AuthorFreightDepot()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty))
        {
            Debug.LogWarning("Save open scenes in Edit Mode before authoring.");
            return;
        }
        const string depotPath = "Assets/Scenes/Castle9.unity";
        const string artworkPath = "Assets/Art/FreightControlWinch.png";
        var importer = AssetImporter.GetAtPath(artworkPath) as TextureImporter;
        if (importer == null)
        {
            Debug.LogError("Freight artwork not imported yet.");
            return;
        }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 32;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(artworkPath);
        GameObject portalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject restPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject guardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if (sprite == null || portalPrefab == null || restPrefab == null || guardPrefab == null || font == null || outline == null)
        {
            Debug.LogError("Freight assets missing; no scene created.");
            return;
        }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(depotPath) == null)
        {
            // Copy the completed scene as a base, with a new GUID; the original
            // archive and its assets stay untouched.
            if (!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity", depotPath))
            {
                Debug.LogError("Could not create a separate freight scene.");
                return;
            }
        }
        Scene scene = EditorSceneManager.OpenScene(depotPath, OpenSceneMode.Single);
        GameObject[] roots = scene.GetRootGameObjects();
        if (roots.Any(go => go.name == "Freight Depot"))
        {
            Debug.LogWarning("Freight Depot already authored.");
            return;
        }
        GameObject copiedArchive = roots.SingleOrDefault(go => go.name == "Sky Archive");
        Tilemap ground = roots.SingleOrDefault(go => go.name == "Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds = roots.SingleOrDefault(go => go.name == "CameraBounds")?.GetComponent<PolygonCollider2D>();
        TileBase floor = ground != null ? ground.GetTile(new Vector3Int(-64, 0, 0)) : null;
        TileBase wall = ground != null ? ground.GetTile(new Vector3Int(-87, 3, 0)) : null;
        if (copiedArchive == null || ground == null || bounds == null || floor == null || wall == null)
        {
            Debug.LogError("Expected archive base or terrain sample missing.");
            return;
        }
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author Freight Depot");
        // This is the NEW Castle9 copy only. Remove the archive-specific
        // reward/signals there, not in Castle8.
        Undo.DestroyObjectImmediate(copiedArchive);
        GameObject root = NewObject("Freight Depot", null, Vector3.zero);
        Undo.RegisterCompleteObjectUndo(ground, "Build freight depot terrain");
        ground.ClearAllTiles();
        for (int x = -87; x <= -30; x++)
        {
            ground.SetTile(new Vector3Int(x, 0, 0), floor);
            ground.SetTile(new Vector3Int(x, 12, 0), floor);
        }
        for (int y = 1; y <= 12; y++)
        {
            ground.SetTile(new Vector3Int(-87, y, 0), wall);
            ground.SetTile(new Vector3Int(-30, y, 0), wall);
        }
        for (int x = -67; x <= -59; x++) ground.SetTile(new Vector3Int(x, 1, 0), floor);
        for (int x = -66; x <= -61; x++) ground.SetTile(new Vector3Int(x, 2, 0), floor);
        ground.RefreshAllTiles();
        EditorUtility.SetDirty(ground);
        Undo.RecordObject(bounds, "Fit depot camera");
        bounds.pathCount = 1;
        bounds.SetPath(0, new[]
        {
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87, -3, 0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-29, -3, 0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-29, 13, 0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87, 13, 0))
        });
        AddFreightDoor(root.transform, portalPrefab, new Vector3(-83.84f, 3.55f, 0),
            new Vector3(-79.2f, 2.8f, 0), "Castle4", "Castle9toCastle4", "Castle4toCastle9", false);
        AddFreightDoor(root.transform, portalPrefab, new Vector3(-34.5f, 3.55f, 0),
            new Vector3(-39.2f, 2.8f, 0), "Castle7", "Castle9toCastle7", "Castle7toCastle9", true);

        GameObject checkpoint = InstantiatePrefab(restPrefab, root.transform, new Vector3(-74f, 2.35f, 0));
        checkpoint.name = "Depot recovery checkpoint";
        var restSettings = new SerializedObject(checkpoint.GetComponent<Checkpoint>());
        restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue = 0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue = true;
        restSettings.ApplyModifiedProperties();
        GameObject guard = InstantiatePrefab(guardPrefab, root.transform, new Vector3(-54f, 3f, 0));
        guard.name = "Freight security patrol";
        SetDormant(guard);
        CreateZone(root.transform, "Freight patrol encounter", new Vector3(-54f, 6f, 0), new Vector2(18f, 12f), guard);
        CreateLabel(root.transform, "Depot arrival", new Vector3(-75.5f, 7.5f, 0),
            "<color=#F3C77A><b>FREIGHT DEPOT</b></color>\n<size=80%>The dispatch leads here. Find the lift controls.</size>", font, outline, 5.1f, 13f);
        CreateLabel(root.transform, "Loading bay", new Vector3(-59f, 8.2f, 0),
            "<color=#E5CD90>LOADING BAY</color>\n<size=80%>Security patrol. Restricted cargo.</size>", font, outline, 4.6f, 12f);

        GameObject terminal = NewObject("Freight control terminal", root.transform, new Vector3(-43.5f, 3.3f, 0));
        SpriteRenderer renderer = Undo.AddComponent<SpriteRenderer>(terminal);
        renderer.sprite = sprite;
        renderer.sortingLayerName = "Ground Structure";
        renderer.sortingOrder = 1;
        BoxCollider2D trigger = Undo.AddComponent<BoxCollider2D>(terminal);
        trigger.isTrigger = true;
        trigger.size = new Vector2(6f, 5f);
        FreightPermitTerminal control = Undo.AddComponent<FreightPermitTerminal>(terminal);
        TextMeshPro status = CreateLabel(root.transform, "Lift control instructions", new Vector3(-43.5f, 7.6f, 0),
            "<color=#F3C77A><b>FREIGHT CONTROL</b></color>\n<size=80%>E / north button: authorize return lift.</size>", font, outline, 4.4f, 12f).GetComponent<TextMeshPro>();
        var controlSettings = new SerializedObject(control);
        controlSettings.FindProperty("statusLabel").objectReferenceValue = status;
        controlSettings.ApplyModifiedProperties();
        CreateLabel(root.transform, "Cargo manifest", new Vector3(-48f, 10f, 0),
            "<color=#D4E7DE>MANIFEST: OUTBOUND</color>\n<size=80%>Both armies' recovered cargo. Destination withheld.</size>", font, outline, 4.3f, 13f);
        CreateWarmLight(root.transform, new Vector3(-74f, 4.5f, 0), "Depot rest lantern");
        CreateWarmLight(root.transform, new Vector3(-43.5f, 5.5f, 0), "Freight control lantern");
        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(group);
        Selection.activeGameObject = root;
        if (!EditorSceneManager.SaveScene(scene))
            Debug.LogError("Freight Depot authored but not saved.");
        else
            Debug.Log("Freight Depot saved. Connect both ends before enabling in the build.");
    }

    private static void AddFreightDoor(Transform parent, GameObject portalPrefab, Vector3 portalPosition, Vector3 entryPosition,
        string destinationScene, string targetEntry, string localEntry, bool requiresPermit)
    {
        RoomEntryPoint point = Undo.AddComponent<RoomEntryPoint>(NewObject("Return entry " + destinationScene, parent, entryPosition));
        point.entryId = localEntry;
        GameObject portal = InstantiatePrefab(portalPrefab, parent, portalPosition);
        portal.name = "Freight route to " + destinationScene;
        portal.transform.localScale = new Vector3(5.19f, 5.5f, 1);
        RoomTransition link = portal.GetComponent<RoomTransition>();
        link.sceneToLoad = destinationScene;
        link.targetEntryId = targetEntry;
        SerializedObject settings = new SerializedObject(link);
        settings.FindProperty("requireInteraction").boolValue = true;
        settings.FindProperty("requiredInventoryItem").stringValue = requiresPermit ? FreightPermitTerminal.PermitItemName : string.Empty;
        settings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(portal.transform);
        PrefabUtility.RecordPrefabInstancePropertyModifications(link);
    }

    [MenuItem("Tools/Opening Chapter/Connect Freight Depot")]
    private static void ConnectFreightDepot()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty)) return;
        const string depotPath = "Assets/Scenes/Castle9.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(depotPath) == null) return;
        Scene depot = EditorSceneManager.OpenScene(depotPath, OpenSceneMode.Single);
        if (!depot.GetRootGameObjects().Any(go => go.name == "Freight Depot")) return;
        GameObject portalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        if (portalPrefab == null) return;

        foreach (string source in new[] { "Castle4", "Castle7" })
        {
            Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/" + source + ".unity", OpenSceneMode.Single);
            GameObject[] roots = scene.GetRootGameObjects();
            if (roots.Any(go => go.name == "Freight Loop Doorway")) continue;
            bool intake = source == "Castle7";
            TextMeshPro sign = roots.SelectMany(go => go.GetComponentsInChildren<TextMeshPro>(true))
                .SingleOrDefault(label => label.gameObject.name == (intake ? "Intake freight closure" : "Lookout return hint"));
            if (sign == null)
            {
                Debug.LogError("Expected freight route sign missing in " + source);
                return;
            }
            GameObject root = NewObject("Freight Loop Doorway", null, Vector3.zero);
            AddFreightDoor(root.transform, portalPrefab, new Vector3(-21.5f, 3.55f, 0),
                new Vector3(-25.9f, 2.8f, 0), "Castle9", source + "toCastle9", "Castle9to" + source, intake);
            Undo.RecordObject(sign, "Update freight route hint");
            sign.text = intake ? "Freight lift needs authorization from the depot." : "Freight depot ahead. E / north at the doorway.";
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) return;
        }
        if (!EditorBuildSettings.scenes.Any(s => s.path == depotPath))
            EditorBuildSettings.scenes = EditorBuildSettings.scenes.Concat(new[] { new EditorBuildSettingsScene(depotPath, true) }).ToArray();
        Debug.Log("Freight Depot connected to Signal Tower and Syrupworks. Rebuild and validate the map; save the project.");
    }


    [MenuItem("Tools/Opening Chapter/Repair Freight Depot Collision")]
    private static void RepairFreightDepotCollision()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty)) return;
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Castle9.unity", OpenSceneMode.Single);
        GameObject groundRoot = scene.GetRootGameObjects().SingleOrDefault(go => go.name == "Ground");
        TilemapCollider2D tileCollider = groundRoot != null ? groundRoot.GetComponentInChildren<TilemapCollider2D>() : null;
        CompositeCollider2D composite = groundRoot != null ? groundRoot.GetComponentInChildren<CompositeCollider2D>() : null;
        Tilemap tilemap = groundRoot != null ? groundRoot.GetComponentInChildren<Tilemap>() : null;
        if (tileCollider == null || composite == null || tilemap == null)
        {
            Debug.LogError("Expected freight terrain collision components missing.");
            return;
        }
        FreightPermitTerminal terminal = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<FreightPermitTerminal>(true)).SingleOrDefault();
        if (terminal != null)
        {
            SpriteRenderer propRenderer = terminal.GetComponent<SpriteRenderer>();
            if (propRenderer != null)
            {
                Undo.RecordObject(propRenderer, "Place freight control behind the hero");
                propRenderer.sortingLayerName = "Ground Structure";
                propRenderer.sortingOrder = 1;
                EditorUtility.SetDirty(propRenderer);
            }
        }
        Undo.RegisterCompleteObjectUndo(new UnityEngine.Object[] { tilemap, tileCollider, composite }, "Refresh freight ground collision");
        tilemap.RefreshAllTiles();
        tileCollider.ProcessTilemapChanges();
        // Updating the tilemap immediately after copying can leave the old
        // scene's baked composite paths serialized. Rebuild explicitly.
        tileCollider.enabled = false;
        tileCollider.enabled = true;
        tileCollider.ProcessTilemapChanges();
        composite.GenerateGeometry();
        Physics2D.SyncTransforms();
        EditorUtility.SetDirty(tileCollider);
        EditorUtility.SetDirty(composite);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"Freight collision refreshed. Composite bounds {composite.bounds}, paths {composite.pathCount}.");
    }

    [MenuItem("Tools/Opening Chapter/Wire Field Journal Clues")]
    private static void WireFieldJournalClues()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty)) return;
        var clues = new[]
        {
            (room: "Castle6", objectName: "Quartermaster Glaze", id: "glaze-briefing", radius: 6.5f),
            (room: "Castle4", objectName: "Intercepted dispatch", id: "tower-dispatch", radius: 6.5f),
            (room: "Castle7", objectName: "Intake ledger", id: "intake-ledger", radius: 6.5f),
            (room: "Castle8", objectName: "Archive shipment note", id: "archive-docket", radius: 6.5f),
            (room: "Castle9", objectName: "Freight control terminal", id: "depot-manifest", radius: 4.5f)
        };
        int configured = 0;
        foreach (var clue in clues)
        {
            Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/" + clue.room + ".unity", OpenSceneMode.Single);
            Transform target = scene.GetRootGameObjects()
                .SelectMany(go => go.GetComponentsInChildren<Transform>(true))
                .SingleOrDefault(t => t.name == clue.objectName);
            if (target == null)
            {
                Debug.LogError("Missing journal clue object " + clue.objectName + " in " + clue.room);
                return;
            }
            StoryClue component = target.GetComponent<StoryClue>();
            if (component == null) component = Undo.AddComponent<StoryClue>(target.gameObject);
            SerializedObject settings = new SerializedObject(component);
            settings.FindProperty("clueId").stringValue = clue.id;
            settings.FindProperty("discoveryRadius").floatValue = clue.radius;
            settings.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) return;
            configured++;
        }
        Debug.Log("Field journal configured with " + configured + " story clues.");
    }


    [MenuItem("Tools/Opening Chapter/Author Cargo Lift")]
    private static void AuthorCargoLift()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty)) return;
        const string path = "Assets/Scenes/Castle10.unity";
        GameObject portalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject restPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coinPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if (portalPrefab == null || restPrefab == null || coinPrefab == null || font == null || outline == null) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null && !AssetDatabase.CopyAsset("Assets/Scenes/Castle9.unity", path))
            return;
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        GameObject[] roots = scene.GetRootGameObjects();
        if (roots.Any(go => go.name == "Cargo Lift")) return;
        GameObject source = roots.SingleOrDefault(go => go.name == "Freight Depot");
        Tilemap ground = roots.SingleOrDefault(go => go.name == "Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds = roots.SingleOrDefault(go => go.name == "CameraBounds")?.GetComponent<PolygonCollider2D>();
        TileBase floor = ground != null ? ground.GetTile(new Vector3Int(-64, 0, 0)) : null;
        TileBase wall = ground != null ? ground.GetTile(new Vector3Int(-87, 3, 0)) : null;
        Sprite platformSprite = (floor as Tile)?.sprite;
        TilemapCollider2D tileCollider = ground != null ? ground.GetComponent<TilemapCollider2D>() : null;
        CompositeCollider2D composite = ground != null ? ground.GetComponent<CompositeCollider2D>() : null;
        if (source == null || ground == null || bounds == null || floor == null || wall == null || platformSprite == null || tileCollider == null || composite == null)
        {
            Debug.LogError("Cargo Lift base scene or terrain assets incomplete.");
            return;
        }

        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author Cargo Lift");
        Undo.DestroyObjectImmediate(source); // Only within the new Castle10 copy.
        GameObject root = NewObject("Cargo Lift", null, Vector3.zero);
        Undo.RegisterCompleteObjectUndo(new UnityEngine.Object[] { ground, tileCollider, composite }, "Rebuild vertical lift terrain");
        ground.ClearAllTiles();
        for (int x = -87; x <= -53; x++)
        {
            ground.SetTile(new Vector3Int(x, 0, 0), floor);
            ground.SetTile(new Vector3Int(x, 24, 0), floor);
        }
        for (int y = 1; y <= 24; y++)
        {
            ground.SetTile(new Vector3Int(-87, y, 0), wall);
            ground.SetTile(new Vector3Int(-53, y, 0), wall);
        }
        // Clear shaft through the middle. Upper landing is reachable from the carriage.
        for (int x = -86; x <= -76; x++) ground.SetTile(new Vector3Int(x, 8, 0), floor);
        for (int x = -65; x <= -54; x++) ground.SetTile(new Vector3Int(x, 16, 0), floor);
        ground.RefreshAllTiles();
        tileCollider.ProcessTilemapChanges();
        tileCollider.enabled = false;
        tileCollider.enabled = true;
        tileCollider.ProcessTilemapChanges();
        composite.GenerateGeometry();
        Physics2D.SyncTransforms();
        EditorUtility.SetDirty(ground);
        EditorUtility.SetDirty(tileCollider);
        EditorUtility.SetDirty(composite);
        Undo.RecordObject(bounds, "Fit cargo lift shaft camera");
        bounds.pathCount = 1;
        bounds.SetPath(0, new[]
        {
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-3,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-52,-3,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-52,25,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,25,0))
        });
        AddFreightDoor(root.transform, portalPrefab, new Vector3(-83.84f, 3.55f, 0),
            new Vector3(-79.2f, 2.8f, 0), "Castle9", "Castle10toCastle9", "Castle9toCastle10", false);

        CreateLabel(root.transform, "Cargo lift entry", new Vector3(-76.5f, 6.1f, 0),
            "<color=#F3C77A><b>CARGO LIFT</b></color>\n<size=80%>Ride the moving platform to the upper station.</size>", font, outline, 4.9f, 13f);
        CreateLabel(root.transform, "Lift boarding hint", new Vector3(-70f, 4.9f, 0),
            "Wait for the carriage, then jump aboard.", font, outline, 3.7f, 9f);
        GameObject carriage = NewObject("Freight lift carriage", root.transform, new Vector3(-70, 1.6f, 0));
        carriage.layer = ground.gameObject.layer;
        SpriteRenderer renderer = Undo.AddComponent<SpriteRenderer>(carriage);
        renderer.sprite = platformSprite;
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(5f, 1f);
        renderer.sortingLayerName = "Ground Structure";
        renderer.sortingOrder = 1;
        BoxCollider2D collider = Undo.AddComponent<BoxCollider2D>(carriage);
        collider.size = new Vector2(5f, 1f);
        Rigidbody2D body = Undo.AddComponent<Rigidbody2D>(carriage);
        body.bodyType = RigidbodyType2D.Kinematic;
        MovingPlatform2D moving = Undo.AddComponent<MovingPlatform2D>(carriage);
        moving.speed = 3f;
        moving.snapToFirstWaypointOnStart = true;
        moving.waypoint1 = NewObject("Carriage bottom", root.transform, new Vector3(-70,1.6f,0)).transform;
        moving.waypoint2 = NewObject("Carriage top", root.transform, new Vector3(-70,16.5f,0)).transform;

        GameObject rest = InstantiatePrefab(restPrefab, root.transform, new Vector3(-61.8f,18.35f,0));
        rest.name = "Upper station recovery checkpoint";
        var restSettings = new SerializedObject(rest.GetComponent<Checkpoint>());
        restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue = 0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue = true;
        restSettings.ApplyModifiedProperties();
        GameObject cache = InstantiatePrefab(coinPrefab, root.transform, new Vector3(-57.5f,18.15f,0));
        cache.name = "Upper station pay chest";
        CoinPickup coins = cache.GetComponent<CoinPickup>();
        coins.coinValue = 15;
        coins.pickupDelay = 0;
        var coinSettings = new SerializedObject(coins);
        coinSettings.FindProperty("persistentPickupId").stringValue = "castle10-lift-cache-01";
        coinSettings.ApplyModifiedProperties();
        CreateLabel(root.transform, "Transit station staging", new Vector3(-60.5f,22.1f,0),
            "<color=#F3C77A><b>UPPER TRANSIT STATION</b></color>\n<size=80%>The cargo travels beyond the castle.\nThe passenger gate remains sealed.</size>", font, outline, 4.5f, 11f);
        CreateLabel(root.transform, "Lift exit hint", new Vector3(-61f,20.2f,0),
            "Rest, take the pay cache, and return by lift.", font, outline, 3.8f, 11f);
        CreateWarmLight(root.transform, new Vector3(-76,4.5f,0), "Lower lift lantern");
        CreateWarmLight(root.transform, new Vector3(-69,12f,0), "Shaft lantern");
        CreateWarmLight(root.transform, new Vector3(-61,20f,0), "Upper station lantern");
        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(group);
        if (EditorSceneManager.SaveScene(scene))
            Debug.Log($"Cargo Lift saved with moving carriage and upper station. Collision bounds {composite.bounds}.");
    }

    [MenuItem("Tools/Opening Chapter/Connect Cargo Lift")]
    private static void ConnectCargoLift()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty)) return;
        const string path = "Assets/Scenes/Castle10.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) return;
        Scene lift = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        if (!lift.GetRootGameObjects().Any(go => go.name == "Cargo Lift")) return;
        Scene depot = EditorSceneManager.OpenScene("Assets/Scenes/Castle9.unity", OpenSceneMode.Single);
        GameObject[] roots = depot.GetRootGameObjects();
        if (roots.Any(go => go.name == "Cargo Lift Doorway")) return;
        GameObject portalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        if (portalPrefab == null) return;
        GameObject root = NewObject("Cargo Lift Doorway", null, Vector3.zero);
        AddFreightDoor(root.transform, portalPrefab, new Vector3(-63f,5.6f,0),
            new Vector3(-68.8f,2.8f,0), "Castle10", "Castle9toCastle10", "Castle10toCastle9", true);
        TextMeshPro sign = roots.SelectMany(go => go.GetComponentsInChildren<TextMeshPro>(true))
            .SingleOrDefault(label => label.gameObject.name == "Loading bay");
        if (sign != null)
        {
            Undo.RecordObject(sign,"Mark cargo lift route");
            sign.text = "<color=#F3C77A>UPPER CARGO LIFT</color>\n<size=80%>Authorize the controls before boarding.</size>";
        }
        EditorSceneManager.MarkSceneDirty(depot);
        if (!EditorSceneManager.SaveScene(depot)) return;
        if (!EditorBuildSettings.scenes.Any(s => s.path == path))
            EditorBuildSettings.scenes = EditorBuildSettings.scenes.Concat(new[] {new EditorBuildSettingsScene(path,true)}).ToArray();
        Debug.Log("Cargo Lift connected beyond the permit gate. Rebuild map and save project.");
    }


    [MenuItem("Tools/Opening Chapter/Polish Cargo Lift Visuals")]
    private static void PolishCargoLiftVisuals()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty)) return;
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Castle10.unity", OpenSceneMode.Single);
        GameObject[] roots = scene.GetRootGameObjects();
        GameObject background = roots.SingleOrDefault(go => go.name == "CaveBackground");
        GameObject root = roots.SingleOrDefault(go => go.name == "Cargo Lift");
        Tilemap ground = roots.SingleOrDefault(go => go.name == "Ground")?.GetComponentInChildren<Tilemap>();
        Sprite railSprite = ground != null ? (ground.GetTile(new Vector3Int(-87, 3, 0)) as Tile)?.sprite : null;
        if (background == null || root == null || railSprite == null) return;
        Undo.RecordObject(background.transform, "Align cave art to tall shaft");
        Vector3 pos = background.transform.position;
        pos.y = 10.5f;
        background.transform.position = pos;
        PrefabUtility.RecordPrefabInstancePropertyModifications(background.transform);
        if (root.transform.Find("Lift guide rails") == null)
        {
            GameObject rails = NewObject("Lift guide rails",root.transform,Vector3.zero);
            foreach (float x in new[] {-72.35f, -67.65f})
            {
                GameObject rail = NewObject("Iron guide rail",rails.transform,new Vector3(x,9.1f,0));
                SpriteRenderer renderer = Undo.AddComponent<SpriteRenderer>(rail);
                renderer.sprite = railSprite;
                renderer.drawMode = SpriteDrawMode.Tiled;
                renderer.size = new Vector2(.38f,16f);
                renderer.color = new Color(.63f,.49f,.31f,.82f);
                renderer.sortingLayerName = "Ground Structure";
                renderer.sortingOrder = -2;
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("Cargo Lift visual polish saved: vertically aligned background and lift guide rails.");
    }


    [MenuItem("Tools/Opening Chapter/Author Transit Customs")]
    private static void AuthorTransitCustoms()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty)) return;
        const string path = "Assets/Scenes/Castle11.unity";
        GameObject portalPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject restPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject chestPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/TreasureChest.prefab");
        GameObject warrior = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        GameObject thrower = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        GameObject shouter = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeShouter.prefab");
        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline = AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if (portalPrefab == null || restPrefab == null || chestPrefab == null || warrior == null || thrower == null || shouter == null || font == null || outline == null)
        { Debug.LogError("Missing customs assets."); return; }
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null && !AssetDatabase.CopyAsset("Assets/Scenes/Castle9.unity", path)) return;
        Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        GameObject[] roots = scene.GetRootGameObjects();
        if (roots.Any(go => go.name == "Transit Customs")) return;
        GameObject source = roots.SingleOrDefault(go => go.name == "Freight Depot");
        Tilemap ground = roots.SingleOrDefault(go => go.name == "Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D cameraBounds = roots.SingleOrDefault(go => go.name == "CameraBounds")?.GetComponent<PolygonCollider2D>();
        TileBase floor = ground != null ? ground.GetTile(new Vector3Int(-64,0,0)) : null;
        TileBase wall = ground != null ? ground.GetTile(new Vector3Int(-87,3,0)) : null;
        Sprite wallSprite = (wall as Tile)?.sprite;
        if (source == null || ground == null || cameraBounds == null || floor == null || wall == null || wallSprite == null)
        { Debug.LogError("Missing customs copy or terrain samples."); return; }
        Undo.IncrementCurrentGroup();
        int group = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author Transit Customs");
        // Remove only the copied, obsolete scene setups from new Castle11.
        Undo.DestroyObjectImmediate(source);
        GameObject copiedLiftDoor = roots.SingleOrDefault(go => go != null && go.name == "Cargo Lift Doorway");
        if (copiedLiftDoor != null) Undo.DestroyObjectImmediate(copiedLiftDoor);
        GameObject root = NewObject("Transit Customs",null,Vector3.zero);
        RebuildFlatChapterTerrain(ground,cameraBounds,floor,wall,-17);
        AddFreightDoor(root.transform,portalPrefab,new Vector3(-83.84f,3.55f,0),
            new Vector3(-79.2f,2.8f,0),"Castle10","Castle11toCastle10","Castle10toCastle11",false);
        AddFreightDoor(root.transform,portalPrefab,new Vector3(-21.5f,3.55f,0),
            new Vector3(-25.9f,2.8f,0),"Castle12","Castle11toCastle12","Castle12toCastle11",false);
        RoomTransition neutralRoute = root.GetComponentsInChildren<RoomTransition>().Single(link => link.sceneToLoad == "Castle12");
        var exitSettings = new SerializedObject(neutralRoute);
        exitSettings.FindProperty("requiredInventoryItem").stringValue = TransitSealPickup.ItemName;
        exitSettings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(neutralRoute);

        CreateLabel(root.transform,"Customs arrival",new Vector3(-75.5f,7.5f,0),
            "<color=#F3C77A><b>TRANSIT CUSTOMS</b></color>\n<size=80%>The inspection guard has sealed the passenger route.</size>",font,outline,4.9f,13);
        GameObject rest = InstantiatePrefab(restPrefab,root.transform,new Vector3(-74,2.35f,0));
        rest.name = "Customs recovery checkpoint";
        var restSettings = new SerializedObject(rest.GetComponent<Checkpoint>());
        restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue = 0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue = true;
        restSettings.ApplyModifiedProperties();

        GameObject leftDoor = CreateCustomsArenaDoor(root.transform,wallSprite,ground.gameObject.layer,-68.2f);
        GameObject rightDoor = CreateCustomsArenaDoor(root.transform,wallSprite,ground.gameObject.layer,-35.8f);
        GameObject arena = NewObject("Customs inspection gauntlet",root.transform,new Vector3(-52,6.8f,0));
        BoxCollider2D area = Undo.AddComponent<BoxCollider2D>(arena);
        area.isTrigger = true;
        area.size = new Vector2(29f,9.5f);
        EnemyGauntletRoom trial = Undo.AddComponent<EnemyGauntletRoom>(arena);
        Transform spawnLeft = NewObject("Customs spawn left",root.transform,new Vector3(-60,3.2f,0)).transform;
        Transform spawnRight = NewObject("Customs spawn right",root.transform,new Vector3(-43,3.2f,0)).transform;

        GameObject reward = InstantiatePrefab(chestPrefab,root.transform,new Vector3(-30,1.93f,0));
        PrefabUtility.UnpackPrefabInstance(reward,PrefabUnpackMode.OutermostRoot,InteractionMode.UserAction);
        reward.name = "Transit seal chest";
        DashPickup original = reward.GetComponent<DashPickup>();
        if (original != null) Undo.DestroyObjectImmediate(original);
        Undo.AddComponent<TransitSealPickup>(reward);
        SetDormant(reward);
        var config = new SerializedObject(trial);
        var doors = config.FindProperty("doors");
        doors.arraySize = 2;
        doors.GetArrayElementAtIndex(0).objectReferenceValue = leftDoor;
        doors.GetArrayElementAtIndex(1).objectReferenceValue = rightDoor;
        var points = config.FindProperty("spawnPoints");
        points.arraySize = 2;
        points.GetArrayElementAtIndex(0).objectReferenceValue = spawnLeft;
        points.GetArrayElementAtIndex(1).objectReferenceValue = spawnRight;
        var waves = config.FindProperty("waves");
        waves.arraySize = 2;
        var first = waves.GetArrayElementAtIndex(0).FindPropertyRelative("enemies");
        first.arraySize = 1;
        SetCustomsSpawn(first.GetArrayElementAtIndex(0),warrior,spawnRight);
        var second = waves.GetArrayElementAtIndex(1).FindPropertyRelative("enemies");
        second.arraySize = 2;
        SetCustomsSpawn(second.GetArrayElementAtIndex(0),thrower,spawnLeft);
        SetCustomsSpawn(second.GetArrayElementAtIndex(1),shouter,spawnRight);
        config.FindProperty("completionLogKey").stringValue = "castle11-transit-customs";
        config.FindProperty("bannerText").stringValue = "CUSTOMS INSPECTION";
        var prizes = config.FindProperty("completionRewardObjects");
        prizes.arraySize = 1;
        prizes.GetArrayElementAtIndex(0).objectReferenceValue = reward;
        config.ApplyModifiedProperties();

        CreateLabel(root.transform,"Customs combat warning",new Vector3(-52,9.6f,0),
            "<color=#E8C87B>INSPECTION FLOOR</color>\n<size=80%>Defeat the two patrol waves to earn a transit seal.</size>",font,outline,4.8f,17);
        GameObject warrant = CreateLabel(root.transform,"Customs inspection warrant",new Vector3(-29,7.5f,0),
            "<color=#D4E7DE>SEALED INSPECTION WARRANT</color>\n<size=80%>One human passenger. Keep identity confidential.</size>",font,outline,4.4f,12);
        SetClue(warrant,"customs-warrant",6.5f);
        CreateLabel(root.transform,"Customs seal hint",new Vector3(-30,4.6f,0),
            "Collect the transit seal to reach the neutral station.",font,outline,4.1f,12);
        CreateWarmLight(root.transform,new Vector3(-74,4.5f,0),"Customs rest lantern");
        CreateWarmLight(root.transform,new Vector3(-52,8f,0),"Inspection floor lamp");
        CreateWarmLight(root.transform,new Vector3(-29,5f,0),"Warrant lantern");
        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(group);
        if (EditorSceneManager.SaveScene(scene)) Debug.Log("Transit Customs saved: two patrol waves and permanent seal.");
    }

    private static GameObject CreateCustomsArenaDoor(Transform parent, Sprite sprite, int layer, float x)
    {
        GameObject door = NewObject("Customs inspection barrier",parent,new Vector3(x,6.5f,0));
        door.layer = layer;
        SpriteRenderer renderer = Undo.AddComponent<SpriteRenderer>(door);
        renderer.sprite = sprite;
        renderer.drawMode = SpriteDrawMode.Tiled;
        renderer.size = new Vector2(1,11);
        renderer.sortingLayerName = "Ground Structure";
        renderer.color = new Color(.8f,.62f,.38f,1);
        BoxCollider2D collider = Undo.AddComponent<BoxCollider2D>(door);
        collider.size = new Vector2(1,11);
        SetDormant(door);
        return door;
    }
    private static void SetCustomsSpawn(SerializedProperty spawn,GameObject prefab,Transform point)
    {
        spawn.FindPropertyRelative("enemyPrefab").objectReferenceValue = prefab;
        spawn.FindPropertyRelative("spawnPoint").objectReferenceValue = point;
        spawn.FindPropertyRelative("count").intValue = 1;
    }
    private static void SetClue(GameObject target,string id,float radius)
    {
        StoryClue clue = target.GetComponent<StoryClue>();
        if (clue == null) clue = Undo.AddComponent<StoryClue>(target);
        var settings = new SerializedObject(clue);
        settings.FindProperty("clueId").stringValue = id;
        settings.FindProperty("discoveryRadius").floatValue = radius;
        settings.ApplyModifiedProperties();
    }
    private static void RebuildFlatChapterTerrain(Tilemap ground,PolygonCollider2D bounds,TileBase floor,TileBase wall,int right)
    {
        TilemapCollider2D collider = ground.GetComponent<TilemapCollider2D>();
        CompositeCollider2D composite = ground.GetComponent<CompositeCollider2D>();
        Undo.RegisterCompleteObjectUndo(new UnityEngine.Object[]{ground,collider,composite},"Rebuild chapter room collision");
        ground.ClearAllTiles();
        for (int x = -87; x <= right; x++)
        {
            ground.SetTile(new Vector3Int(x,0,0),floor);
            ground.SetTile(new Vector3Int(x,12,0),floor);
        }
        for (int y = 1; y <= 12; y++)
        {
            ground.SetTile(new Vector3Int(-87,y,0),wall);
            ground.SetTile(new Vector3Int(right,y,0),wall);
        }
        ground.RefreshAllTiles();
        collider.ProcessTilemapChanges();
        collider.enabled = false; collider.enabled = true;
        collider.ProcessTilemapChanges();
        composite.GenerateGeometry();
        Physics2D.SyncTransforms();
        EditorUtility.SetDirty(ground); EditorUtility.SetDirty(collider); EditorUtility.SetDirty(composite);
        Undo.RecordObject(bounds,"Fit chamber camera");
        bounds.pathCount = 1;
        bounds.SetPath(0,new[]{
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-3,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(right+1,-3,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(right+1,13,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,13,0))});
    }

    [MenuItem("Tools/Opening Chapter/Author Neutral Station")]
    private static void AuthorNeutralStation()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty)) return;
        const string path = "Assets/Scenes/Castle12.unity";
        var importer = AssetImporter.GetAtPath("Assets/Art/CourierMarn.png") as TextureImporter;
        if (importer == null) { Debug.LogError("Courier sprite missing."); return; }
        importer.textureType=TextureImporterType.Sprite;
        importer.spriteImportMode=SpriteImportMode.Single;
        importer.spritePixelsPerUnit=48;
        importer.filterMode=FilterMode.Point;
        importer.mipmapEnabled=false;
        importer.alphaIsTransparency=true;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        Sprite courier=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/CourierMarn.png");
        GameObject portalPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject restPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(courier==null||portalPrefab==null||restPrefab==null||font==null||outline==null) return;
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path)) return;
        Scene scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        GameObject[] roots=scene.GetRootGameObjects();
        if(roots.Any(go=>go.name=="Neutral Station")) return;
        GameObject source=roots.SingleOrDefault(go=>go.name=="Sky Archive");
        Tilemap ground=roots.SingleOrDefault(go=>go.name=="Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds=roots.SingleOrDefault(go=>go.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        TileBase floor=ground!=null?ground.GetTile(new Vector3Int(-64,0,0)):null;
        TileBase wall=ground!=null?ground.GetTile(new Vector3Int(-87,3,0)):null;
        if(source==null||ground==null||bounds==null||floor==null||wall==null) return;
        Undo.IncrementCurrentGroup(); int group=Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author Neutral Station");
        Undo.DestroyObjectImmediate(source);
        GameObject root=NewObject("Neutral Station",null,Vector3.zero);
        RebuildFlatChapterTerrain(ground,bounds,floor,wall,-54);
        AddFreightDoor(root.transform,portalPrefab,new Vector3(-83.84f,3.55f,0),
            new Vector3(-79.2f,2.8f,0),"Castle11","Castle12toCastle11","Castle11toCastle12",false);
        GameObject rest=InstantiatePrefab(restPrefab,root.transform,new Vector3(-73f,2.35f,0));
        rest.name="Neutral station checkpoint";
        var restSettings=new SerializedObject(rest.GetComponent<Checkpoint>());
        restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue=true;
        restSettings.ApplyModifiedProperties();
        CreateLabel(root.transform,"Neutral station welcome",new Vector3(-76.5f,7.5f,0),
            "<color=#F3C77A><b>NEUTRAL TRANSIT STATION</b></color>\n<size=80%>No army's banner flies here. Rest and find the courier.</size>",font,outline,4.9f,13);
        GameObject npc=NewObject("Courier Marn",root.transform,new Vector3(-63,2.35f,0));
        SpriteRenderer renderer=Undo.AddComponent<SpriteRenderer>(npc);
        renderer.sprite=courier;
        renderer.sortingLayerName="Ground Structure"; renderer.sortingOrder=1;
        CreateLabel(root.transform,"Courier name",new Vector3(-63,4.45f,0),
            "<color=#F3C77A>COURIER MARN</color>",font,outline,4.3f,9);
        GameObject dialogue=CreateLabel(root.transform,"Courier dialogue",new Vector3(-63,7.65f,0),
            "<color=#F3C77A>I saw a human woman on the northbound freight.</color>\n<size=85%>She was alive. They sent her beyond the castle.\nYou must follow the rails.</size>",font,outline,4.5f,13);
        dialogue.GetComponent<TextMeshPro>().rectTransform.sizeDelta=new Vector2(13,4);
        dialogue.SetActive(false);
        NearbyDialogue nearby=Undo.AddComponent<NearbyDialogue>(npc);
        var settings=new SerializedObject(nearby);
        settings.FindProperty("messageObject").objectReferenceValue=dialogue;
        settings.FindProperty("activationRadius").floatValue=6.5f;
        settings.ApplyModifiedProperties();
        SetClue(npc,"marn-account",5.5f);
        CreateLabel(root.transform,"Northbound rail gate",new Vector3(-57.5f,3.8f,0),
            "<color=#C2D7D0>CHAPTER ONE COMPLETE</color>\n<size=80%>The northbound passage awaits.</size>",font,outline,3.8f,7.5f);
        CreateWarmLight(root.transform,new Vector3(-73,4.5f,0),"Station rest lantern");
        CreateWarmLight(root.transform,new Vector3(-63,4.5f,0),"Courier lantern");
        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene)) Debug.Log("Neutral Station saved: safe hub, courier, narrative payoff.");
    }

    [MenuItem("Tools/Opening Chapter/Connect Transit Finale")]
    private static void ConnectTransitFinale()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||
            Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty)) return;
        const string customsPath="Assets/Scenes/Castle11.unity", neutralPath="Assets/Scenes/Castle12.unity";
        foreach(string path in new[]{customsPath,neutralPath})
        {
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null)return;
            Scene candidate=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            if(!candidate.GetRootGameObjects().Any(go=>go.name==(path==customsPath?"Transit Customs":"Neutral Station")))return;
        }
        Scene lift=EditorSceneManager.OpenScene("Assets/Scenes/Castle10.unity",OpenSceneMode.Single);
        GameObject[] roots=lift.GetRootGameObjects();
        if(!roots.Any(go=>go.name=="Transit Customs Doorway"))
        {
            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
            if(prefab==null)return;
            GameObject root=NewObject("Transit Customs Doorway",null,Vector3.zero);
            AddFreightDoor(root.transform,prefab,new Vector3(-55.7f,19.55f,0),
               new Vector3(-60.2f,18.8f,0),"Castle11","Castle10toCastle11","Castle11toCastle10",false);
            TextMeshPro station=roots.SelectMany(go=>go.GetComponentsInChildren<TextMeshPro>(true))
                .SingleOrDefault(label=>label.gameObject.name=="Transit station staging");
            if(station!=null)
            {
                Undo.RecordObject(station,"Open the transit customs route");
                station.text="<color=#F3C77A><b>UPPER TRANSIT STATION</b></color>\n<size=80%>The cargo travels beyond the castle.\nCustoms checkpoint ahead.</size>";
            }
            TextMeshPro hint=roots.SelectMany(go=>go.GetComponentsInChildren<TextMeshPro>(true))
                .SingleOrDefault(label=>label.gameObject.name=="Lift exit hint");
            if(hint!=null)
            {
                Undo.RecordObject(hint,"Update upper station objective");
                hint.text="Rest, collect the cache, then enter customs.";
            }
            EditorSceneManager.MarkSceneDirty(lift);
            if(!EditorSceneManager.SaveScene(lift))return;
        }
        foreach(string path in new[]{customsPath,neutralPath})
            if(!EditorBuildSettings.scenes.Any(s=>s.path==path))
                EditorBuildSettings.scenes=EditorBuildSettings.scenes.Concat(new[]{new EditorBuildSettingsScene(path,true)}).ToArray();
        Debug.Log("Transit Finale connected: Cargo Lift, Customs and Neutral Station. Save project and rebuild map.");
    }

    [MenuItem("Tools/Opening Chapter/Author Garrison Supply Post")]
    private static void AuthorGarrisonSupplyPost()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty)) return;
        Scene scene = EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity", OpenSceneMode.Single);
        GameObject hub = scene.GetRootGameObjects().SingleOrDefault(go => go.name=="Donut Garrison - Safe Haven");
        if(hub==null || hub.GetComponentInChildren<GarrisonSupplyPost>(true)!=null) return;
        TextMeshPro label=hub.GetComponentsInChildren<TextMeshPro>(true).SingleOrDefault(x=>x.gameObject.name=="Garrison end");
        SpriteRenderer chest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/TreasureChest.prefab")?.GetComponent<SpriteRenderer>();
        Sprite heart=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Brackeys/2D Mega Pack/Items & Icons/Pixel Art/Heart.png");
        if(label==null||chest==null||chest.sprite==null||heart==null) {Debug.LogError("Supply post prerequisites missing.");return;}
        Undo.IncrementCurrentGroup(); int group=Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author Garrison Supply Post");
        GameObject post=NewObject("Garrison supply post",hub.transform,new Vector3(-25f,2f,0));
        GameObject crate=NewObject("Equipment supply chest (display only)",post.transform,new Vector3(-25f,1.85f,0));
        SpriteRenderer chestRender=Undo.AddComponent<SpriteRenderer>(crate);
        chestRender.sprite=chest.sprite; chestRender.sharedMaterial=chest.sharedMaterial;
        chestRender.sortingLayerName="Ground Structure"; chestRender.sortingOrder=2;
        crate.transform.localScale=Vector3.one*(1.7f/chest.sprite.bounds.size.y);
        GameObject stock=NewObject("Permanent heart stock indicator",post.transform,new Vector3(-25f,3.1f,0));
        SpriteRenderer stockRenderer=Undo.AddComponent<SpriteRenderer>(stock);
        stockRenderer.sprite=heart; stockRenderer.sortingLayerName="Ground Structure"; stockRenderer.sortingOrder=3;
        stock.transform.localScale=Vector3.one*(.85f/heart.bounds.size.y);
        Undo.RecordObject(label,"Update supply sign");
        Undo.RecordObject(label.rectTransform,"Move supply sign");
        label.transform.position=new Vector3(-26f,5.45f,0);
        label.rectTransform.sizeDelta=new Vector2(12f,3.6f);
        label.fontSize=4.1f;
        label.text="<color=#F3C77A><b>SUPPLY POST</b></color>\n<size=84%>Reinforced harness: +1 permanent heart</size>\n<size=76%>25 coins | E / north button to purchase</size>";
        GarrisonSupplyPost merchant=Undo.AddComponent<GarrisonSupplyPost>(post);
        var settings=new SerializedObject(merchant);
        settings.FindProperty("statusLabel").objectReferenceValue=label;
        settings.FindProperty("stockDisplay").objectReferenceValue=stockRenderer;
        settings.ApplyModifiedProperties();
        var glaze=hub.GetComponentsInChildren<SpriteRenderer>(true).SingleOrDefault(x=>x.gameObject.name=="Quartermaster Glaze");
        if(glaze!=null)
        {
            Undo.RecordObject(glaze,"Keep player visible near quartermaster");
            glaze.sortingLayerName="Ground Structure"; glaze.sortingOrder=1;
        }
        CreateWarmLight(post.transform,new Vector3(-25f,4.3f,0),"Supply station lantern");
        EditorSceneManager.MarkSceneDirty(scene);
        Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("Garrison supply post saved: unique reinforced harness, 25 coins.");
    }
    [MenuItem("Tools/Opening Chapter/Author Syrupworks Railhead")]
    private static void AuthorSyrupworksRailhead() => AuthorSyrupworksRegionRoom(false);

    [MenuItem("Tools/Opening Chapter/Author Syrupworks Pressure Lock")]
    private static void AuthorSyrupworksPressureLock() => AuthorSyrupworksRegionRoom(true);

    private static void AuthorSyrupworksRegionRoom(bool pressure)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        string sceneName=pressure?"SyrupworksPressureLock":"SyrupworksRailhead";
        string roomName=pressure?"Syrupworks - Pressure Lock":"Syrupworks - North Railhead";
        string path="Assets/Scenes/"+sceneName+".unity";
        Sprite backdrop=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SyrupworksBackdrop.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject checkpoint=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coinPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        GameObject thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        Sprite controlSprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(backdrop==null||portal==null||checkpoint==null||coinPrefab==null||warrior==null||thrower==null||
            controlSprite==null||font==null||outline==null){Debug.LogError("Syrupworks room assets missing.");return;}
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle12.unity",path))return;
        Scene scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        GameObject[] roots=scene.GetRootGameObjects();
        if(roots.Any(x=>x.name==roomName))return;
        GameObject oldHub=roots.SingleOrDefault(x=>x.name=="Neutral Station");
        GameObject oldBackdrop=roots.SingleOrDefault(x=>x.name=="CaveBackground");
        GameObject water=roots.SingleOrDefault(x=>x.name=="Swimmable Water");
        Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        TileBase floor=ground!=null?ground.GetTile(new Vector3Int(-64,0,0)):null;
        TileBase wall=ground!=null?ground.GetTile(new Vector3Int(-87,3,0)):null;
        Sprite floorSprite=ground!=null?ground.GetSprite(new Vector3Int(-64,0,0)):null;
        if(oldHub==null||oldBackdrop==null||ground==null||bounds==null||floor==null||wall==null||floorSprite==null||
            (pressure && (water==null||water.GetComponent<SwimmableWater>()==null))){Debug.LogError("Syrupworks template prerequisites missing.");return;}
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Author "+roomName);
        Undo.DestroyObjectImmediate(oldHub); SetDormant(oldBackdrop);
        GameObject root=NewObject(roomName,null,Vector3.zero);
        int right=pressure?-17:-40;
        RebuildFlatChapterTerrain(ground,bounds,floor,wall,right);
        GameObject art=NewObject("Original Syrupworks panorama",root.transform,new Vector3((-87+right)*.5f,pressure?3.5f:5f,0));
        SpriteRenderer artRenderer=Undo.AddComponent<SpriteRenderer>(art);
        artRenderer.sprite=backdrop;artRenderer.sortingLayerName="Background";artRenderer.sortingOrder=-20; artRenderer.color=new Color(.83f,.88f,.85f);
        float width=pressure?77f:57f;
        art.transform.localScale=Vector3.one*(width/backdrop.bounds.size.x);
        GameObject rest=InstantiatePrefab(checkpoint,root.transform,new Vector3(-74f,2.35f,0));
        rest.name=pressure?"Pressure lock rest beacon":"Railhead rest beacon";
        SerializedObject restSettings=new SerializedObject(rest.GetComponent<Checkpoint>());
        restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue=true;
        restSettings.ApplyModifiedProperties();
        CreateWarmLight(root.transform,new Vector3(-75f,4.5f,0),"Arrival beacon lamp");
        if(!pressure)
        {
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),
                "Castle12","SyrupworksRailheadtoCastle12","Castle12toSyrupworksRailhead",false);
            AddFreightDoor(root.transform,portal,new Vector3(-44.5f,3.55f,0),new Vector3(-49f,2.8f,0),
                "SyrupworksPressureLock","SyrupworksRailheadtoSyrupworksPressureLock","SyrupworksPressureLocktoSyrupworksRailhead",false);
            for(int x=-66;x<=-64;x++)ground.SetTile(new Vector3Int(x,2,0),floor);
            for(int x=-61;x<=-55;x++)ground.SetTile(new Vector3Int(x,4,0),floor);
            RefreshSyrupCollision(ground);
            CreateLabel(root.transform,"Railhead arrival",new Vector3(-76.5f,7.15f,0),
                "<color=#F3C77A><b>SYRUPWORKS</b></color>\n<size=80%>North Railhead — follow the freight.</size>",font,outline,5.1f,13);
            GameObject clue=CreateLabel(root.transform,"Northbound transfer log",new Vector3(-70f,5.6f,0),
                "<color=#F3C77A>NORTHBOUND TRANSFER LOG</color>\n<size=78%>Human passenger transferred to the pump district.</size>",font,outline,4.1f,12f);
            SetClue(clue,"railhead-log",5.5f);
            GameObject guard=InstantiatePrefab(thrower,root.transform,new Vector3(-57.5f,6.3f,0));
            guard.name="Railhead overhead guard";SetDormant(guard);
            CreateZone(root.transform,"Overhead guard approach",new Vector3(-61.5f,6f,0),new Vector2(16f,10f),guard);
            GameObject patrol=InstantiatePrefab(warrior,root.transform,new Vector3(-53.5f,3f,0));
            patrol.name="Railhead ground patrol";SetDormant(patrol);
            CreateZone(root.transform,"Railhead patrol approach",new Vector3(-56f,5.5f,0),new Vector2(8f,10f),patrol);
            GameObject loot=InstantiatePrefab(coinPrefab,root.transform,new Vector3(-59f,6f,0));
            ConfigureRegionCoin(loot,"syrupworks-railhead-cache",12);
            CreateWarmLight(root.transform,new Vector3(-58f,7.6f,0),"Freight catwalk lamp");
            CreateLabel(root.transform,"Pressure lock route sign",new Vector3(-45.5f,7.1f,0),
                "<color=#D4E7DE>PRESSURE LOCK</color>\n<size=80%>Route to the old pump district.</size>",font,outline,4.0f,10);
        }
        else
        {
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),
                "SyrupworksRailhead","SyrupworksPressureLocktoSyrupworksRailhead","SyrupworksRailheadtoSyrupworksPressureLock",false);
            AddFreightDoor(root.transform,portal,new Vector3(-21.5f,3.55f,0),new Vector3(-25.9f,2.8f,0),
                "Castle7","SyrupworksPressureLocktoCastle7","Castle7toSyrupworksPressureLock",false);
            SetRegionDoorRequirement(root,"Castle7",SyrupworksSluiceControl.SluiceItemName);
            // A deep swim chamber with two dry banks and persistent raised stepping decks.
            for(int x=-64;x<=-46;x++)
            {
                ground.SetTile(new Vector3Int(x,0,0),null);
                ground.SetTile(new Vector3Int(x,-5,0),floor);
            }
            for(int y=-5;y<=0;y++)
            {
                ground.SetTile(new Vector3Int(-65,y,0),wall);
                ground.SetTile(new Vector3Int(-45,y,0),wall);
            }
            RefreshSyrupCollision(ground);
            Undo.RecordObject(bounds,"Deep pressure chamber camera");
            bounds.SetPath(0,new[]{
                (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-6,0)),
                (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-16,-6,0)),
                (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-16,13,0)),
                (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,13,0))});
            Undo.RecordObject(water,"Activate pressure basin");water.SetActive(true);
            PrefabUtility.RecordPrefabInstancePropertyModifications(water);
            Undo.RecordObject(water.transform,"Fit pressure basin");
            water.transform.position=new Vector3(-54.5f,-2f,0);water.transform.localScale=new Vector3(19f,6f,1);
            PrefabUtility.RecordPrefabInstancePropertyModifications(water.transform);
            SpriteRenderer waterRender=water.GetComponent<SpriteRenderer>();
            Undo.RecordObject(waterRender,"Amber syrup");waterRender.color=new Color(.76f,.37f,.08f,.84f);
            PrefabUtility.RecordPrefabInstancePropertyModifications(waterRender);
            var waterCollider=water.GetComponent<BoxCollider2D>();
            Undo.RecordObject(waterCollider,"Fit pressure water trigger");waterCollider.offset=Vector2.zero;waterCollider.size=Vector2.one;
            PrefabUtility.RecordPrefabInstancePropertyModifications(waterCollider);EnableDeepSwimming(water.GetComponent<SwimmableWater>());
            GameObject cache=InstantiatePrefab(coinPrefab,root.transform,new Vector3(-54f,-2.9f,0));
            ConfigureRegionCoin(cache,"syrupworks-pressure-cache",10);
            CreateLabel(root.transform,"Pressure arrival",new Vector3(-76.5f,7.15f,0),
                "<color=#F3C77A><b>PRESSURE LOCK</b></color>\n<size=80%>Reach the control valve beyond the basin.</size>",font,outline,5.1f,13);
            CreateLabel(root.transform,"Basin crossing",new Vector3(-66f,5.6f,0),
                "<color=#F3C77A>FLOODED CROSSING</color>\n<size=80%>Swim across. Jump from the surface to climb out.</size>",font,outline,4.1f,12);
            GameObject control=NewObject("Pressure control valve",root.transform,new Vector3(-33f,2.35f,0));
            var prop=Undo.AddComponent<SpriteRenderer>(control);prop.sprite=controlSprite;
            prop.sortingLayerName="Ground Structure";prop.sortingOrder=1;
            control.transform.localScale=Vector3.one*(2.7f/controlSprite.bounds.size.y);
            GameObject decks=NewObject("Raised pressure decks",root.transform,Vector3.zero);
            CreatePressureDeck(decks.transform,floorSprite,-60.5f,7);
            CreatePressureDeck(decks.transform,floorSprite,-50.5f,7);
            decks.SetActive(false);
            GameObject status=CreateLabel(root.transform,"Pressure control sign",new Vector3(-33f,6.9f,0),
                "<color=#F3C77A><b>PRESSURE CONTROL</b></color>\n<size=80%>E / north button: raise decks and release bypass.</size>",font,outline,4.4f,13);
            var lockControl=Undo.AddComponent<SyrupworksSluiceControl>(control);
            var settings=new SerializedObject(lockControl);
            settings.FindProperty("statusLabel").objectReferenceValue=status.GetComponent<TextMeshPro>();
            settings.FindProperty("raisedDecks").objectReferenceValue=decks;
            settings.ApplyModifiedProperties();
            GameObject clue=CreateLabel(root.transform,"Altered sluice record",new Vector3(-40.5f,4.25f,0),
                "<color=#F3C77A>ALTERED SLUICE RECORD</color>\n<size=75%>Syrup diverted to classified freight.</size>",font,outline,3.8f,11);
            SetClue(clue,"sluice-record",5.5f);
            CreateLabel(root.transform,"Bypass door sign",new Vector3(-22f,7.1f,0),
                "<color=#D4E7DE>OLD INTAKE BYPASS</color>\n<size=80%>Return to the castle circuit.</size>",font,outline,4.0f,10);
            CreateWarmLight(root.transform,new Vector3(-53.5f,0,0),"Basin lamp");
            CreateWarmLight(root.transform,new Vector3(-33f,4.4f,0),"Valve lamp");
        }
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log(roomName+" saved.");
    }

    private static void ConfigureRegionCoin(GameObject loot,string id,int amount)
    {
        CoinPickup coin=loot.GetComponent<CoinPickup>();coin.coinValue=amount;coin.pickupDelay=0;
        var settings=new SerializedObject(coin);settings.FindProperty("persistentPickupId").stringValue=id;settings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(coin);
    }

    private static void RefreshSyrupCollision(Tilemap ground)
    {
        var collider=ground.GetComponent<TilemapCollider2D>();var composite=ground.GetComponent<CompositeCollider2D>();
        ground.RefreshAllTiles();collider.ProcessTilemapChanges();collider.enabled=false;collider.enabled=true;
        collider.ProcessTilemapChanges();composite.GenerateGeometry();Physics2D.SyncTransforms();
        EditorUtility.SetDirty(ground);EditorUtility.SetDirty(collider);EditorUtility.SetDirty(composite);
    }

    private static void CreatePressureDeck(Transform parent,Sprite tile,float x,int length)
    {
        GameObject deck=NewObject("Pressure deck",parent,new Vector3(x,1.4f,0));
        deck.layer=LayerMask.NameToLayer("Ground");
        BoxCollider2D collider=Undo.AddComponent<BoxCollider2D>(deck);collider.size=new Vector2(length,.55f);
        for(int i=0;i<length;i++)
        {
            GameObject visual=NewObject("Deck beam",deck.transform,new Vector3(x-length*.5f+i+.5f,1.4f,0));
            SpriteRenderer renderer=Undo.AddComponent<SpriteRenderer>(visual);renderer.sprite=tile;
            renderer.sortingLayerName="Ground Structure";renderer.sortingOrder=1;
            visual.transform.localScale=new Vector3(1f/tile.bounds.size.x,.55f/tile.bounds.size.y,1);
        }
    }

    private static void SetRegionDoorRequirement(GameObject root,string target,string required)
    {
        var route=root.GetComponentsInChildren<RoomTransition>(true).Single(x=>x.sceneToLoad==target);
        var settings=new SerializedObject(route);settings.FindProperty("requiredInventoryItem").stringValue=required;
        settings.ApplyModifiedProperties();PrefabUtility.RecordPrefabInstancePropertyModifications(route);
    }

    [MenuItem("Tools/Opening Chapter/Connect Syrupworks Region")]
    private static void ConnectSyrupworksRegion()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||
            Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        string[] paths={"Assets/Scenes/SyrupworksRailhead.unity","Assets/Scenes/SyrupworksPressureLock.unity"};
        string[] expected={"Syrupworks - North Railhead","Syrupworks - Pressure Lock"};
        for(int i=0;i<paths.Length;i++)
        {
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(paths[i])==null)return;
            Scene draft=EditorSceneManager.OpenScene(paths[i],OpenSceneMode.Single);
            if(!draft.GetRootGameObjects().Any(x=>x.name==expected[i]))return;
        }
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(portal==null||font==null||outline==null)return;
        Scene neutral=EditorSceneManager.OpenScene("Assets/Scenes/Castle12.unity",OpenSceneMode.Single);
        if(!neutral.GetRootGameObjects().Any(x=>x.name=="Northbound region doorway"))
        {
            GameObject root=NewObject("Northbound region doorway",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-57.2f,3.55f,0),new Vector3(-60.7f,2.8f,0),
                "SyrupworksRailhead","Castle12toSyrupworksRailhead","SyrupworksRailheadtoCastle12",false);
            var sign=neutral.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<TextMeshPro>(true)).Single(x=>x.name=="Northbound rail gate");
            Undo.RecordObject(sign,"Update northbound route");Undo.RecordObject(sign.transform,"Raise gate sign");
            sign.transform.position=new Vector3(-57.7f,6.3f,0);sign.fontSize=3.1f;
            sign.text="<color=#D4E7DE>CHAPTER ONE COMPLETE</color>\n<size=82%>Northbound freight</size>";
            EditorSceneManager.MarkSceneDirty(neutral);if(!EditorSceneManager.SaveScene(neutral))return;
        }
        Scene intake=EditorSceneManager.OpenScene("Assets/Scenes/Castle7.unity",OpenSceneMode.Single);
        if(!intake.GetRootGameObjects().Any(x=>x.name=="Pressure bypass doorway"))
        {
            GameObject root=NewObject("Pressure bypass doorway",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-69.6f,3.55f,0),new Vector3(-67f,2.8f,0),
                "SyrupworksPressureLock","Castle7toSyrupworksPressureLock","SyrupworksPressureLocktoCastle7",false);
            SetRegionDoorRequirement(root,"SyrupworksPressureLock",SyrupworksSluiceControl.SluiceItemName);
            CreateLabel(root.transform,"Pressure bypass sign",new Vector3(-69.6f,8.3f,0),
                "<color=#D4E7DE>PRESSURE BYPASS</color>\n<size=75%>Open from the pump district.</size>",font,outline,3.7f,10);
            EditorSceneManager.MarkSceneDirty(intake);if(!EditorSceneManager.SaveScene(intake))return;
        }
        var build=EditorBuildSettings.scenes.ToList();
        foreach(string path in paths)
        {
            int index=build.FindIndex(x=>x.path==path);
            if(index<0)build.Add(new EditorBuildSettingsScene(path,true));else build[index].enabled=true;
        }
        EditorBuildSettings.scenes=build.ToArray();
        EditorSceneManager.OpenScene("Assets/Scenes/Castle12.unity",OpenSceneMode.Single);
        Debug.Log("Syrupworks region connected to the Neutral Station and a locked return bypass to the intake. Save Project, rebuild map, validate.");
    }
    [MenuItem("Tools/Opening Chapter/Polish Syrupworks Region")]
    private static void PolishSyrupworksRegion()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        foreach(string name in new[]{"SyrupworksRailhead","SyrupworksPressureLock"})
        {
            Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/"+name+".unity",OpenSceneMode.Single);
            var transforms=scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).ToArray();
            Transform art=transforms.SingleOrDefault(x=>x.name=="Original Syrupworks panorama");
            bool rail=name=="SyrupworksRailhead";
            Transform arrival=transforms.SingleOrDefault(x=>x.name==(rail?"Railhead arrival":"Pressure arrival"));
            if(art==null||arrival==null)return;
            SpriteRenderer renderer=art.GetComponent<SpriteRenderer>();Undo.RecordObject(renderer,"Mute distant backdrop");renderer.color=new Color(.83f,.88f,.85f);
            Undo.RecordObject(arrival,"Lower arrival title below HUD");arrival.position=new Vector3(-76.5f,7.15f,0);
            if(rail)
            {
                Transform patrol=transforms.Single(x=>x.name=="Railhead ground patrol");
                Undo.RecordObject(patrol,"Keep far entry safe from patrol");patrol.position=new Vector3(-53.5f,3f,0);
                PrefabUtility.RecordPrefabInstancePropertyModifications(patrol);
                Transform zone=transforms.Single(x=>x.name=="Railhead patrol approach");
                Undo.RecordObject(zone,"Move activation away from entry");zone.position=new Vector3(-56f,5.5f,0);
                BoxCollider2D collider=zone.GetComponent<BoxCollider2D>();Undo.RecordObject(collider,"Narrow approach");collider.size=new Vector2(8f,10f);
            }
            else
            {
                Transform valve=transforms.Single(x=>x.name=="Pressure control valve");
                Undo.RecordObject(valve,"Ground valve art");valve.position=new Vector3(-33f,2.35f,0);
                foreach(Transform deck in transforms.Where(x=>x.name=="Pressure deck"))
                {
                    Undo.RecordObject(deck,"Lift bridge above syrup surface");deck.position=new Vector3(deck.position.x,1.4f,0);
                }
            }
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))return;
        }
        EditorSceneManager.OpenScene("Assets/Scenes/Castle12.unity",OpenSceneMode.Single);
        Debug.Log("Syrupworks polish saved: safe return spawn, dry raised decks, readable title and backdrop.");
    }
    [MenuItem("Tools/Opening Chapter/Author Syrupworks Pump Hall")]
    private static void AuthorSyrupworksPumpHall() => AuthorPumpDistrictRoom(false);
    [MenuItem("Tools/Opening Chapter/Author Syrupworks Service Tunnel")]
    private static void AuthorSyrupworksServiceTunnel() => AuthorPumpDistrictRoom(true);

    private static void AuthorPumpDistrictRoom(bool serviceTunnel)
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        string sceneName=serviceTunnel?"SyrupworksServiceTunnel":"SyrupworksPumpHall";
        string roomName=serviceTunnel?"Syrupworks - Service Tunnel":"Syrupworks - Pump Hall";
        string path="Assets/Scenes/"+sceneName+".unity";
        Sprite backdrop=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SyrupworksBackdrop.png");
        Sprite bossSprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PressureRegulator.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject restPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coinPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(backdrop==null||bossSprite==null||portal==null||restPrefab==null||coinPrefab==null||font==null||outline==null){Debug.LogError("Pump district assets missing.");return;}
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/SyrupworksRailhead.unity",path))return;
        Scene scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        GameObject[] roots=scene.GetRootGameObjects();
        if(roots.Any(x=>x.name==roomName))return;
        GameObject old=roots.SingleOrDefault(x=>x.name=="Syrupworks - North Railhead");
        Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        TileBase floor=ground!=null?ground.GetTile(new Vector3Int(-64,0,0)):null;
        TileBase wall=ground!=null?ground.GetTile(new Vector3Int(-87,3,0)):null;
        Sprite floorSprite=ground!=null?ground.GetSprite(new Vector3Int(-64,0,0)):null;
        if(old==null||ground==null||bounds==null||floor==null||wall==null||floorSprite==null)return;
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author "+roomName);
        Undo.DestroyObjectImmediate(old);
        GameObject root=NewObject(roomName,null,Vector3.zero);
        int right=serviceTunnel?-54:-17;
        RebuildFlatChapterTerrain(ground,bounds,floor,wall,right);
        GameObject art=NewObject("Original Syrupworks panorama",root.transform,new Vector3((-87+right)*.5f,4.5f,0));
        var panorama=Undo.AddComponent<SpriteRenderer>(art);
        panorama.sprite=backdrop;panorama.sortingLayerName="Background";panorama.sortingOrder=-20;panorama.color=new Color(.77f,.83f,.81f);
        art.transform.localScale=Vector3.one*((serviceTunnel?54f:77f)/backdrop.bounds.size.x);
        GameObject rest=InstantiatePrefab(restPrefab,root.transform,new Vector3(-74f,2.35f,0));
        rest.name=serviceTunnel?"Service tunnel rest beacon":"Pump hall retry beacon";
        var restSettings=new SerializedObject(rest.GetComponent<Checkpoint>());
        restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue=true;
        restSettings.ApplyModifiedProperties();
        CreateWarmLight(root.transform,new Vector3(-74f,4.3f,0),"Recovery lamp");
        if(serviceTunnel)
        {
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),
                "SyrupworksPumpHall","SyrupworksServiceTunneltoSyrupworksPumpHall","SyrupworksPumpHalltoSyrupworksServiceTunnel",false);
            CreateLabel(root.transform,"Service tunnel title",new Vector3(-76.5f,7.3f,0),
                "<color=#F3C77A><b>SERVICE TUNNEL</b></color>\n<size=80%>A quiet passage behind the machines.</size>",font,outline,4.8f,12);
            GameObject clue=CreateLabel(root.transform,"Emergency consignment notice",new Vector3(-63f,5.2f,0),
                "<color=#F3C77A>EMERGENCY CONSIGNMENT</color>\n<size=80%>Destination: Saint Orra's. The seal is a school bell.</size>",font,outline,4.3f,12);
            SetClue(clue,"saint-orras-seal",5.5f);
            CreateLabel(root.transform,"Northern service passage",new Vector3(-57.5f,3.8f,0),
                "<color=#D4E7DE>THE PUMP WORKS ARE QUIET</color>\n<size=78%>The service road continues beyond the district.</size>",font,outline,3.7f,8);
            CreateWarmLight(root.transform,new Vector3(-63f,4.5f,0),"Consignment notice lamp");
        }
        else
        {
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),
                "SyrupworksPressureLock","SyrupworksPumpHalltoSyrupworksPressureLock","SyrupworksPressureLocktoSyrupworksPumpHall",false);
            AddFreightDoor(root.transform,portal,new Vector3(-21.5f,3.55f,0),new Vector3(-25.9f,2.8f,0),
                "SyrupworksServiceTunnel","SyrupworksPumpHalltoSyrupworksServiceTunnel","SyrupworksServiceTunneltoSyrupworksPumpHall",false);
            SetRegionDoorRequirement(root,"SyrupworksServiceTunnel",PressureRegulator.OverrideItemName);
            CreateLabel(root.transform,"Pump hall title",new Vector3(-76.5f,7.3f,0),
                "<color=#F3C77A><b>PUMP HALL</b></color>\n<size=80%>Rest before the regulator chamber.</size>",font,outline,4.9f,12);
            CreateLabel(root.transform,"Regulator warning",new Vector3(-65.5f,7.1f,0),
                "<color=#F3C77A>STEAM PRESSURE</color>\n<size=80%>Move off marked lanes. Strike while the regulator vents.</size>",font,outline,4.0f,12);
            GameObject left=CreateRegulatorBarrier(root.transform,floorSprite,-66.5f);
            GameObject rightGate=CreateRegulatorBarrier(root.transform,floorSprite,-34.5f);
            GameObject reward=InstantiatePrefab(coinPrefab,root.transform,new Vector3(-29.5f,2.8f,0));
            ConfigureRegionCoin(reward,"syrupworks-regulator-reward",20);reward.name="Regulator victory cache";reward.SetActive(false);
            GameObject boss=NewObject("Pressure Regulator",root.transform,new Vector3(-50f,3.4f,0));boss.layer=LayerMask.NameToLayer("NPCs");
            var body=Undo.AddComponent<Rigidbody2D>(boss);body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;
            var collider=Undo.AddComponent<BoxCollider2D>(boss);collider.size=new Vector2(5.7f,4.4f);
            GameObject bossArt=NewObject("Pressure Regulator art",boss.transform,boss.transform.position);
            var render=Undo.AddComponent<SpriteRenderer>(bossArt);render.sprite=bossSprite;render.sortingLayerName="NPCs";render.sortingOrder=1;
            bossArt.transform.localScale=Vector3.one*(4.8f/bossSprite.bounds.size.y);
            PressureRegulator regulator=Undo.AddComponent<PressureRegulator>(boss);
            Undo.RecordObject(regulator,"Configure regulator health");regulator.hp=14;regulator.contactDamage=1;regulator.contactDamageCooldown=1f;
            var settings=new SerializedObject(regulator);
            SerializedProperty gates=settings.FindProperty("arenaGates");gates.arraySize=2;gates.GetArrayElementAtIndex(0).objectReferenceValue=left;gates.GetArrayElementAtIndex(1).objectReferenceValue=rightGate;
            settings.FindProperty("completionReward").objectReferenceValue=reward;
            settings.FindProperty("leftLimit").floatValue=-66.5f;settings.FindProperty("rightLimit").floatValue=-34.5f;
            settings.ApplyModifiedProperties();
            CreateWarmLight(root.transform,new Vector3(-50f,5.5f,0),"Regulator amber furnace");
            CreateLabel(root.transform,"Pump override passage",new Vector3(-22f,7.0f,0),
                "<color=#D4E7DE>SERVICE TUNNEL</color>\n<size=80%>The pressure regulator controls the door.</size>",font,outline,4.0f,10);
        }
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log(roomName+" saved.");
    }

    private static GameObject CreateRegulatorBarrier(Transform parent,Sprite tile,float x)
    {
        GameObject gate=NewObject("Regulator arena barrier",parent,new Vector3(x,6.5f,0));
        gate.layer=LayerMask.NameToLayer("Ground");BoxCollider2D box=Undo.AddComponent<BoxCollider2D>(gate);box.size=new Vector2(1,11);
        for(int dy=0;dy<11;dy++)
        {
            GameObject beam=NewObject("Barrier beam",gate.transform,new Vector3(x,1.5f+dy,0));
            SpriteRenderer sprite=Undo.AddComponent<SpriteRenderer>(beam);sprite.sprite=tile;sprite.sortingLayerName="Ground Structure";
            sprite.color=new Color(.78f,.61f,.39f);
            beam.transform.localScale=new Vector3(1f/tile.bounds.size.x,1f/tile.bounds.size.y,1);
        }
        gate.SetActive(false);return gate;
    }

    [MenuItem("Tools/Opening Chapter/Connect Pump District")]
    private static void ConnectPumpDistrict()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        string[] paths={"Assets/Scenes/SyrupworksPumpHall.unity","Assets/Scenes/SyrupworksServiceTunnel.unity"};
        string[] expected={"Syrupworks - Pump Hall","Syrupworks - Service Tunnel"};
        for(int i=0;i<paths.Length;i++)
        {
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(paths[i])==null)return;
            Scene draft=EditorSceneManager.OpenScene(paths[i],OpenSceneMode.Single);
            if(!draft.GetRootGameObjects().Any(x=>x.name==expected[i]))return;
        }
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        if(portal==null)return;
        Scene pressure=EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksPressureLock.unity",OpenSceneMode.Single);
        if(!pressure.GetRootGameObjects().Any(x=>x.name=="Pump district doorway"))
        {
            GameObject root=NewObject("Pump district doorway",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-40.5f,3.55f,0),new Vector3(-37f,2.8f,0),
                "SyrupworksPumpHall","SyrupworksPressureLocktoSyrupworksPumpHall","SyrupworksPumpHalltoSyrupworksPressureLock",false);
            SetRegionDoorRequirement(root,"SyrupworksPumpHall",SyrupworksSluiceControl.SluiceItemName);
            var clue=pressure.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<TextMeshPro>(true)).SingleOrDefault(x=>x.name=="Altered sluice record");
            if(clue!=null){Undo.RecordObject(clue.transform,"Raise sluice record above doorway");clue.transform.position=new Vector3(-40.5f,7.2f,0);}
            EditorSceneManager.MarkSceneDirty(pressure);if(!EditorSceneManager.SaveScene(pressure))return;
        }
        var build=EditorBuildSettings.scenes.ToList();
        foreach(string path in paths)
        {
            int index=build.FindIndex(x=>x.path==path);
            if(index<0)build.Add(new EditorBuildSettingsScene(path,true));else build[index].enabled=true;
        }
        EditorBuildSettings.scenes=build.ToArray();
        EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksPumpHall.unity",OpenSceneMode.Single);
        Debug.Log("Pump district connected: Pressure Lock, Pump Hall, Service Tunnel. Save Project, rebuild and validate world map.");
    }
    [MenuItem("Tools/Opening Chapter/Author Pip Dialogue")]
    private static void AuthorPipDialogue()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Sprite sprite=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PipArcher.png");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(sprite==null||font==null||outline==null||ConversationCatalog.Get("pip-correspondence")==null)
        {Debug.LogError("Pip dialogue or artwork missing.");return;}
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity",OpenSceneMode.Single);
        GameObject hub=scene.GetRootGameObjects().SingleOrDefault(x=>x.name=="Donut Garrison - Safe Haven");
        if(hub==null||hub.GetComponentInChildren<PersistentConversation>(true)!=null)return;
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author Pip Dialogue");
        GameObject pip=NewObject("Pip the archer",hub.transform,new Vector3(-45.5f,2.2f,0));
        GameObject art=NewObject("Pip original sprite",pip.transform,pip.transform.position);
        var renderer=Undo.AddComponent<SpriteRenderer>(art);renderer.sprite=sprite;
        renderer.sortingLayerName="Ground Structure";renderer.sortingOrder=3;
        art.transform.localScale=Vector3.one*(2.4f/sprite.bounds.size.y);
        var conversation=Undo.AddComponent<PersistentConversation>(pip);
        var settings=new SerializedObject(conversation);
        settings.FindProperty("conversationId").stringValue="pip-correspondence";
        settings.FindProperty("interactionRadius").floatValue=3.8f;
        settings.ApplyModifiedProperties();
        CreateLabel(hub.transform,"Pip name",new Vector3(-45.5f,4.35f,0),"<color=#F3C77A>PIP</color>",font,outline,4.1f,8);
        CreateWarmLight(hub.transform,new Vector3(-45.5f,4.5f,0),"Pip lantern");
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("Pip saved in Garrison: scripted, persistent, visit-gated conversations.");
    }
    [MenuItem("Tools/Opening Chapter/Author Millhand Miller")]
    private static void AuthorMillhandMiller()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Sprite art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/MillerMillhand.png");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(art==null||font==null||outline==null||ConversationCatalog.Get("miller-equipment")==null)return;
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/Castle3.unity",OpenSceneMode.Single);
        GameObject[] roots=scene.GetRootGameObjects();
        if(roots.SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).Any(x=>x.name=="Miller after the First Stack"))return;
        GameObject progression=roots.SingleOrDefault(x=>x.name=="First Stack - Progression");
        EnemyGauntletRoom arena=roots.SelectMany(x=>x.GetComponentsInChildren<EnemyGauntletRoom>(true)).SingleOrDefault();
        if(progression==null||arena==null)return;
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author the miller");
        GameObject miller=NewObject("Miller after the First Stack",progression.transform,new Vector3(-32.5f,2.35f,0));
        GameObject body=NewObject("Miller original artwork",miller.transform,miller.transform.position);
        SpriteRenderer render=Undo.AddComponent<SpriteRenderer>(body);render.sprite=art;render.sortingLayerName="Ground Structure";render.sortingOrder=2;
        body.transform.localScale=Vector3.one*(2.7f/art.bounds.size.y);
        CreateLabel(miller.transform,"Miller name",new Vector3(-32.5f,4.6f,0),"<color=#F3C77A>MILLER</color>",font,outline,4.0f,7f);
        var dialogue=Undo.AddComponent<PersistentConversation>(miller);
        var dialogueSettings=new SerializedObject(dialogue);dialogueSettings.FindProperty("conversationId").stringValue="miller-equipment";dialogueSettings.FindProperty("interactionRadius").floatValue=3.8f;dialogueSettings.ApplyModifiedProperties();
        Undo.RecordObject(arena,"Add post-boss miller reward");
        var arenaSettings=new SerializedObject(arena);var rewards=arenaSettings.FindProperty("completionRewardObjects");
        int count=rewards.arraySize;rewards.arraySize=count+1;rewards.GetArrayElementAtIndex(count).objectReferenceValue=miller;arenaSettings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(arena);
        SetDormant(miller);
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("Miller saved as post-First-Stack dialogue; finishing the exchange grants Millhand.");
    }

    [MenuItem("Tools/Opening Chapter/Author Mill Annex")]
    private static void AuthorMillAnnex()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/CastleMillAnnex.unity";
        Sprite winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject coinPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(winch==null||portal==null||coinPrefab==null||font==null||outline==null)return;
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        Scene scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        GameObject[] roots=scene.GetRootGameObjects();
        if(roots.Any(x=>x.name=="Mill Annex"))return;
        GameObject old=roots.SingleOrDefault(x=>x.name=="Sky Archive");
        Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        TileBase floor=ground!=null?ground.GetTile(new Vector3Int(-64,0,0)):null;
        TileBase wall=ground!=null?ground.GetTile(new Vector3Int(-87,3,0)):null;
        Sprite floorSprite=ground!=null?ground.GetSprite(new Vector3Int(-64,0,0)):null;
        if(old==null||ground==null||bounds==null||floor==null||wall==null||floorSprite==null)return;
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author Mill Annex");
        Undo.DestroyObjectImmediate(old);GameObject root=NewObject("Mill Annex",null,Vector3.zero);
        RebuildFlatChapterTerrain(ground,bounds,floor,wall,-49);
        for(int x=-62;x<=-53;x++)ground.SetTile(new Vector3Int(x,4,0),floor);
        RefreshSyrupCollision(ground);
        AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),
            "Castle6","CastleMillAnnextoCastle6","Castle6toCastleMillAnnex",false);
        CreateLabel(root.transform,"Mill annex title",new Vector3(-76.5f,7.3f,0),"<color=#F3C77A><b>MILL ANNEX</b></color>\n<size=80%>An old loft for spare parts and seed records.</size>",font,outline,4.8f,12);
        GameObject load=NewObject("Hanging mill platform",root.transform,new Vector3(-65.5f,8.5f,0));load.layer=LayerMask.NameToLayer("Ground");
        var box=Undo.AddComponent<BoxCollider2D>(load);box.size=new Vector2(5f,.7f);
        for(int i=0;i<5;i++)
        {
            GameObject visual=NewObject("Mill platform beam",load.transform,new Vector3(-67.5f+i,8.5f,0));
            SpriteRenderer sprite=Undo.AddComponent<SpriteRenderer>(visual);sprite.sprite=floorSprite;sprite.sortingLayerName="Ground Structure";sprite.color=new Color(.84f,.68f,.48f);
            visual.transform.localScale=new Vector3(1f/floorSprite.bounds.size.x,.7f/floorSprite.bounds.size.y,1);
        }
        GameObject coin=InstantiatePrefab(coinPrefab,root.transform,new Vector3(-58.3f,6.25f,0));ConfigureRegionCoin(coin,"castle-mill-annex-cache",15);coin.name="Mill annex loft cache";
        GameObject ledger=CreateLabel(root.transform,"Seed ledger",new Vector3(-58.3f,8.4f,0),
            "<color=#F3C77A>SEED LEDGER</color>\n<size=80%>The mill's actual harvest figures remain intact.</size>",font,outline,4.0f,11);
        SetClue(ledger,"mill-seed-ledger",4f);
        coin.SetActive(false);ledger.SetActive(false);
        GameObject chain=CreateMillhandControl(root.transform,winch,font,outline,"Mill annex platform chain","mill-annex-platform","CARGO PLATFORM CHAIN",new Vector3(-73f,2.35f,0));
        var settings=new SerializedObject(chain.GetComponent<MillhandPullSwitch>());
        settings.FindProperty("movingLoad").objectReferenceValue=load.transform;
        settings.FindProperty("pulledLocalPosition").vector3Value=new Vector3(-65.5f,3f,0);
        var reveals=settings.FindProperty("revealAfterPull");reveals.arraySize=2;reveals.GetArrayElementAtIndex(0).objectReferenceValue=coin;reveals.GetArrayElementAtIndex(1).objectReferenceValue=ledger;
        settings.ApplyModifiedProperties();
        CreateWarmLight(root.transform,new Vector3(-73f,4.3f,0),"Mill chain lamp");
        CreateWarmLight(root.transform,new Vector3(-58.3f,8.2f,0),"Loft lamp");
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("Mill Annex saved: persistent lowered platform and optional seed ledger.");
    }

    private static GameObject CreateMillhandControl(Transform parent,Sprite winch,TMP_FontAsset font,Material outline,
        string name,string id,string title,Vector3 position)
    {
        GameObject control=NewObject(name,parent,position);
        SpriteRenderer sprite=Undo.AddComponent<SpriteRenderer>(control);sprite.sprite=winch;sprite.sortingLayerName="Ground Structure";sprite.sortingOrder=1;
        control.transform.localScale=Vector3.one*(2.65f/winch.bounds.size.y);
        GameObject sign=CreateLabel(parent,name+" sign",position+new Vector3(0,3.15f,0),"<color=#F3C77A><b>"+title+"</b></color>\n<size=80%>Millhand glove required.</size>",font,outline,3.8f,10);
        MillhandPullSwitch pull=Undo.AddComponent<MillhandPullSwitch>(control);
        var settings=new SerializedObject(pull);settings.FindProperty("persistentId").stringValue=id;settings.FindProperty("controlName").stringValue=title;
        settings.FindProperty("statusLabel").objectReferenceValue=sign.GetComponent<TextMeshPro>();settings.ApplyModifiedProperties();
        return control;
    }

    [MenuItem("Tools/Opening Chapter/Connect Mill Annex")]
    private static void ConnectMillAnnex()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/CastleMillAnnex.unity";
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null)return;
        Scene annex=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        if(!annex.GetRootGameObjects().Any(x=>x.name=="Mill Annex"))return;
        Sprite winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(winch==null||portal==null||font==null||outline==null)return;
        Scene garrison=EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity",OpenSceneMode.Single);
        if(!garrison.GetRootGameObjects().Any(x=>x.name=="Mill Annex entrance"))
        {
            GameObject root=NewObject("Mill Annex entrance",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-62f,3.55f,0),new Vector3(-58.6f,2.8f,0),
                "CastleMillAnnex","Castle6toCastleMillAnnex","CastleMillAnnextoCastle6",false);
            SetRegionDoorRequirement(root,"CastleMillAnnex",MillhandPullSwitch.AnnexLatchItemName);
            GameObject chain=CreateMillhandControl(root.transform,winch,font,outline,"Garrison annex latch","garrison-mill-annex-latch","MILL ANNEX LATCH",new Vector3(-67f,2.35f,0));
            var settings=new SerializedObject(chain.GetComponent<MillhandPullSwitch>());settings.FindProperty("grantedRouteItem").stringValue=MillhandPullSwitch.AnnexLatchItemName;settings.ApplyModifiedProperties();
            CreateLabel(root.transform,"Mill annex door sign",new Vector3(-62f,7.2f,0),"<color=#D4E7DE>OLD MILL ANNEX</color>\n<size=78%>Pull the marked chain to release the latch.</size>",font,outline,3.6f,9);
            EditorSceneManager.MarkSceneDirty(garrison);if(!EditorSceneManager.SaveScene(garrison))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int index=build.FindIndex(x=>x.path==path);
        if(index<0)build.Add(new EditorBuildSettingsScene(path,true));else build[index].enabled=true;
        EditorBuildSettings.scenes=build.ToArray();
        Debug.Log("Mill Annex connected to the Garrison through a Millhand-operated latch. Save Project, rebuild map, validate.");
    }
    [MenuItem("Tools/Opening Chapter/Polish Mill Annex")]
    private static void PolishMillAnnex()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/CastleMillAnnex.unity",OpenSceneMode.Single);
        GameObject[] roots=scene.GetRootGameObjects();
        Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        Transform[] transforms=roots.SelectMany(x=>x.GetComponentsInChildren<Transform>(true)).ToArray();
        if(ground==null)return;
        TileBase tile=ground.GetTile(new Vector3Int(-61,5,0))??ground.GetTile(new Vector3Int(-62,4,0));
        var coin=transforms.SingleOrDefault(x=>x.name=="Mill annex loft cache");
        var sign=transforms.SingleOrDefault(x=>x.name=="Seed ledger");
        if(tile==null||coin==null||sign==null)return;
        Undo.RegisterCompleteObjectUndo(ground,"Make loft jump accessible");
        for(int x=-62;x<=-53;x++)
        {
            ground.SetTile(new Vector3Int(x,5,0),null);
            ground.SetTile(new Vector3Int(x,4,0),tile);
        }
        RefreshSyrupCollision(ground);
        Undo.RecordObject(coin,"Lower loft reward");coin.position=new Vector3(-58.3f,6.25f,0);PrefabUtility.RecordPrefabInstancePropertyModifications(coin);
        Undo.RecordObject(sign,"Lower ledger sign");sign.position=new Vector3(-58.3f,8.4f,0);
        EditorSceneManager.MarkSceneDirty(scene);
        if(!EditorSceneManager.SaveScene(scene))return;
        EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity",OpenSceneMode.Single);
        Debug.Log("Mill Annex loft lowered by one tile and widened for fair normal jumps.");
    }
    [MenuItem("Tools/Scene Map/Author Agnes Drawbridge")]
    private static void AuthorAgnesDrawbridge()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Sprite art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/AgnesBridge.png");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(art==null||font==null||outline==null||ConversationCatalog.Get("agnes-near-bank")==null||ConversationCatalog.Get("agnes-far-bank")==null){Debug.LogError("Agnes art or conversation is unavailable.");return;}
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/CastleStart.unity",OpenSceneMode.Single);
        GameObject existing=scene.GetRootGameObjects().SingleOrDefault(x=>x.name=="Agnes the living drawbridge");
        if(existing!=null)
        {
            Transform b=existing.transform.Find("Agnes original bridge sprite"), n=existing.transform.Find("Drawbridge name"), l=existing.transform.Find("Agnes near bank"), r=existing.transform.Find("Agnes far bank");
            if(b==null||n==null||l==null||r==null)return;
            Undo.RecordObjects(new UnityEngine.Object[]{b,n,l,r},"Fit Agnes in playable entry corridor");
            b.position=new Vector3(-79.6f,2.65f,0);b.localScale=Vector3.one*(3.3f/art.bounds.size.y);
            n.position=new Vector3(-80.2f,5.8f,0);l.position=new Vector3(-80.75f,3.65f,0);r.position=new Vector3(-78.35f,2.65f,0);
            var label=n.GetComponent<TextMeshPro>();Undo.RecordObject(label,"Fit bridge label");label.fontSize=3.5f;
            var lp=new SerializedObject(l.GetComponent<PersistentConversation>());lp.FindProperty("interactionRadius").floatValue=1.5f;lp.ApplyModifiedProperties();
            var rp=new SerializedObject(r.GetComponent<PersistentConversation>());rp.FindProperty("interactionRadius").floatValue=1.35f;rp.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("Agnes fit to the playable corridor, preserving the original wall and secret room.");return;
        }
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author Agnes drawbridge");
        GameObject root=NewObject("Agnes the living drawbridge",null,Vector3.zero);
        GameObject body=NewObject("Agnes original bridge sprite",root.transform,new Vector3(-79.6f,2.65f,0));
        SpriteRenderer render=Undo.AddComponent<SpriteRenderer>(body);render.sprite=art;render.sortingLayerName="Ground Structure";render.sortingOrder=-1;
        body.transform.localScale=Vector3.one*(3.3f/art.bounds.size.y);
        var sign=CreateLabel(root.transform,"Drawbridge name",new Vector3(-80.2f,5.8f,0),"<color=#F3C77A>THE DRAWBRIDGE</color>",font,outline,3.5f,8f).GetComponent<TextMeshPro>();
        var motion=Undo.AddComponent<AgnesBridgeResponse>(root);var motionSettings=new SerializedObject(motion);
        motionSettings.FindProperty("body").objectReferenceValue=body.transform;motionSettings.FindProperty("nameLabel").objectReferenceValue=sign;motionSettings.ApplyModifiedProperties();
        CreateAgnesTalkAnchor(root.transform,"Agnes near bank","agnes-near-bank",new Vector3(-80.75f,3.65f,0),1.5f,"");
        CreateAgnesTalkAnchor(root.transform,"Agnes far bank","agnes-far-bank",new Vector3(-78.35f,2.65f,0),1.35f,"agnes-name-known");
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("Agnes saved at the Outer Approach: two banks, four scripted dialogues, Millhand scratch reaction.");
    }

    private static void CreateAgnesTalkAnchor(Transform parent,string name,string id,Vector3 position,float radius,string requiredFlag)
    {
        GameObject anchor=NewObject(name,parent,position);
        var dialogue=Undo.AddComponent<PersistentConversation>(anchor);var settings=new SerializedObject(dialogue);
        settings.FindProperty("conversationId").stringValue=id;settings.FindProperty("interactionRadius").floatValue=radius;
        settings.FindProperty("requiredVisibilityFlag").stringValue=requiredFlag;settings.ApplyModifiedProperties();
    }


    [MenuItem("Tools/Scene Map/Expand North Railhead Gameplay")]
    private static void ExpandNorthRailheadGameplay()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/SyrupworksRailhead.unity";
        Sprite backdrop=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SyrupworksBackdrop.png");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        GameObject thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        GameObject flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        GameObject checkpoint=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(backdrop==null||warrior==null||thrower==null||flyer==null||checkpoint==null||coin==null||font==null||outline==null){Debug.LogError("Railhead expansion assets missing.");return;}
        Scene scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        GameObject[] roots=scene.GetRootGameObjects();
        GameObject root=roots.SingleOrDefault(x=>x.name=="Syrupworks - North Railhead");
        Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        if(root==null||ground==null||bounds==null)return;
        if(root.transform.Find("Expanded Railhead Gameplay")!=null){Debug.Log("North Railhead expansion already authored.");return;}
        TileBase floor=ground.GetTile(new Vector3Int(-64,0,0)),wall=ground.GetTile(new Vector3Int(-87,3,0));
        var exit=root.GetComponentsInChildren<RoomTransition>(true).SingleOrDefault(t=>t.sceneToLoad=="SyrupworksPressureLock");
        var arrival=root.GetComponentsInChildren<RoomEntryPoint>(true).SingleOrDefault(t=>t.entryId=="SyrupworksPressureLocktoSyrupworksRailhead");
        Transform panorama=root.transform.Find("Original Syrupworks panorama"), exitSign=root.transform.Find("Pressure lock route sign");
        if(floor==null||wall==null||exit==null||arrival==null||panorama==null||exitSign==null)return;
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Expand North Railhead gameplay");
        GameObject expansion=NewObject("Expanded Railhead Gameplay",root.transform,Vector3.zero);
        const int right=16, roof=18;
        RebuildFlatChapterTerrain(ground,bounds,floor,wall,right);
        // Five camera widths, with enough vertical space for three independent routes.
        for(int x=-87;x<=right;x++)
        {
            ground.SetTile(new Vector3Int(x,12,0),null);
            ground.SetTile(new Vector3Int(x,roof,0),floor);
        }
        for(int y=1;y<=roof;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(right,y,0),wall);}
        // Existing catwalk geometry is retained. The upper route continues over the maintenance trench.
        RailLedge(ground,floor,-66,-64,2);RailLedge(ground,floor,-61,-55,4);
        RailLedge(ground,floor,-52,-49,4);RailLedge(ground,floor,-46,-43,6);
        RailLedge(ground,floor,-40,-37,8);RailLedge(ground,floor,-34,-31,9);RailLedge(ground,floor,-28,-25,7);
        // Dry lower service route: dropping is safe, climbing out is required.
        for(int x=-48;x<=-27;x++){ground.SetTile(new Vector3Int(x,0,0),null);ground.SetTile(new Vector3Int(x,-4,0),floor);}
        for(int y=-4;y<=0;y++){ground.SetTile(new Vector3Int(-49,y,0),wall);ground.SetTile(new Vector3Int(-26,y,0),wall);}
        RailLedge(ground,floor,-40,-38,-2);RailLedge(ground,floor,-35,-32,0);RailLedge(ground,floor,-29,-27,2);
        // A mandatory freestanding freight bulkhead and climb on either side.
        RailLedge(ground,floor,-22,-19,2);RailLedge(ground,floor,-17,-15,4);
        for(int x=-12;x<=-11;x++)for(int y=1;y<=5;y++)ground.SetTile(new Vector3Int(x,y,0),wall);
        RailLedge(ground,floor,-8,-5,4);RailLedge(ground,floor,-2,1,2);
        // High optional gantry, accessed by a series of normal jumps from the upper route.
        RailLedge(ground,floor,-22,-19,8);RailLedge(ground,floor,-16,-13,10);
        RailLedge(ground,floor,-10,-7,12);RailLedge(ground,floor,-4,0,14);
        RefreshSyrupCollision(ground);
        Undo.RecordObject(bounds,"Fit expanded railhead camera");
        bounds.pathCount=1;bounds.SetPath(0,new[]{
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(right+1,-5,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(right+1,roof+1,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,roof+1,0))});
        // Preserve both stable return IDs and the original western positions.
        Undo.RecordObjects(new UnityEngine.Object[]{exit.transform,arrival.transform,exitSign},"Relocate existing eastern route safely");
        exit.transform.position=new Vector3(12.5f,3.55f,0);PrefabUtility.RecordPrefabInstancePropertyModifications(exit.transform);
        arrival.transform.position=new Vector3(7.5f,2.8f,0);exitSign.position=new Vector3(12f,7.1f,0);
        Undo.RecordObject(panorama,"Fit first industrial vista");
        panorama.position=new Vector3(-65f,6.7f,0);panorama.localScale=Vector3.one*(60f/backdrop.bounds.size.x);
        CreateRailheadBackdrop(expansion.transform,backdrop,"Maintenance trench vista",new Vector3(-27f,6.7f,0),60f,true,new Color(.73f,.83f,.83f));
        CreateRailheadBackdrop(expansion.transform,backdrop,"Freight gantry vista",new Vector3(6f,6.7f,0),60f,false,new Color(.77f,.82f,.78f));
        CreateLabel(expansion.transform,"Trench sign",new Vector3(-45f,4.7f,0),"<color=#F3C77A>MAINTENANCE TRENCH</color>\n<size=78%>Lower service path / overhead gantries</size>",font,outline,3.8f,13f);
        CreateLabel(expansion.transform,"Bulkhead sign",new Vector3(-18f,6.7f,0),"<color=#F3C77A>FREIGHT BULKHEAD</color>",font,outline,3.9f,10f);
        CreateLabel(expansion.transform,"High gantry cache sign",new Vector3(-2f,17f,0),"<color=#D4E7DE>INSPECTOR'S GANTRY</color>",font,outline,3.6f,9f);
        CreateLabel(expansion.transform,"Far railhead beacon sign",new Vector3(7.5f,5.65f,0),"Rest and recover",font,outline,3.9f,8f);
        CreateWarmLight(expansion.transform,new Vector3(-43f,-.1f,0),"Trench lamp");
        CreateWarmLight(expansion.transform,new Vector3(-18f,7.2f,0),"Bulkhead lamp");
        CreateWarmLight(expansion.transform,new Vector3(-2f,15.8f,0),"High gantry lamp");
        CreateWarmLight(expansion.transform,new Vector3(7.5f,4.3f,0),"Far beacon lamp");
        GameObject rest=InstantiatePrefab(checkpoint,expansion.transform,new Vector3(7.5f,2.35f,0));rest.name="Railhead far rest beacon";
        var restSettings=new SerializedObject(rest.GetComponent<Checkpoint>());restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue=true;restSettings.ApplyModifiedProperties();
        GameObject reward=InstantiatePrefab(coin,expansion.transform,new Vector3(-2f,16.25f,0));reward.name="High gantry cache";
        ConfigureRegionCoin(reward,"syrupworks-railhead-high-cache",20);
        // Five new enemies join the two existing encounters. Each is localized to its own elevation.
        CreateRailEncounter(expansion.transform,warrior,"Trench watch",new Vector3(-43f,-1.9f,0),new Vector3(-43f,-1.9f,0),new Vector2(9f,5f),1,1.6f);
        CreateRailEncounter(expansion.transform,thrower,"Upper trench thrower",new Vector3(-38.5f,10.3f,0),new Vector3(-41f,8.6f,0),new Vector2(11f,6f),2,1f);
        CreateRailEncounter(expansion.transform,warrior,"Gantry sentinel",new Vector3(-14.5f,12.25f,0),new Vector3(-17f,11.7f,0),new Vector2(10f,5f),2,1.6f);
        CreateRailEncounter(expansion.transform,flyer,"Bulkhead aerial scout",new Vector3(-11f,8.3f,0),new Vector3(-13.5f,5.8f,0),new Vector2(15f,10f),2,2f);
        CreateRailEncounter(expansion.transform,warrior,"Freight exit patrol",new Vector3(-4.5f,2.8f,0),new Vector3(-5f,2.5f,0),new Vector2(9f,5f),1,1.7f);
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("NORTH RAILHEAD EXPANDED: 104x24 units, two trench routes, mandatory bulkhead, high gantry, seven localized enemies, two caches and preserved links.");
    }
    private static void RailLedge(Tilemap ground,TileBase floor,int start,int end,int y)
    {for(int x=start;x<=end;x++)ground.SetTile(new Vector3Int(x,y,0),floor);}
    private static void CreateRailheadBackdrop(Transform parent,Sprite art,string name,Vector3 position,float width,bool flip,Color color)
    {
        GameObject obj=NewObject(name,parent,position);var render=Undo.AddComponent<SpriteRenderer>(obj);
        render.sprite=art;render.sortingLayerName="Background";render.sortingOrder=-21;render.flipX=flip;render.color=color;
        obj.transform.localScale=Vector3.one*(width/art.bounds.size.x);
    }
    private static void CreateRailEncounter(Transform parent,GameObject prefab,string name,Vector3 spawn,Vector3 zone,Vector2 size,int hp,float speed)
    {
        GameObject enemy=InstantiatePrefab(prefab,parent,spawn);enemy.name=name;
        var stats=enemy.GetComponent<EnemyBase>();if(stats!=null)
        {
            stats.hp=hp;stats.moveSpeed=speed;stats.coinDropCount=1;
            PrefabUtility.RecordPrefabInstancePropertyModifications(stats);
        }
        SetDormant(enemy);CreateZone(parent,name+" approach",zone,size,enemy);
    }


    [MenuItem("Tools/Scene Map/Polish Expanded North Railhead")]
    private static void PolishExpandedNorthRailhead()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksRailhead.unity",OpenSceneMode.Single);
        GameObject[] roots=scene.GetRootGameObjects();
        GameObject root=roots.SingleOrDefault(x=>x.name=="Syrupworks - North Railhead");
        Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        if(root==null||ground==null)return;
        Transform expansion=root.transform.Find("Expanded Railhead Gameplay");
        Transform left=root.transform.Find("Original Syrupworks panorama");
        Transform right=expansion?.Find("Maintenance trench vista");
        Transform spare=expansion?.Find("Freight gantry vista");
        if(expansion==null||left==null||right==null)return;
        var A=left.GetComponent<SpriteRenderer>();var B=right.GetComponent<SpriteRenderer>();
        if(A==null||B==null||A.sprite==null||B.sprite==null)return;
        Undo.RecordObjects(new UnityEngine.Object[]{left,right,A,B},"Align mirrored industrial backdrops seamlessly");
        left.position=new Vector3(-60f,6.8f,0);right.position=new Vector3(-6f,6.8f,0);
        left.localScale=new Vector3(54f/A.sprite.bounds.size.x,26.5f/A.sprite.bounds.size.y,1);
        right.localScale=new Vector3(54f/B.sprite.bounds.size.x,26.5f/B.sprite.bounds.size.y,1);
        A.color=B.color=new Color(.77f,.85f,.82f);A.sortingOrder=B.sortingOrder=-20;A.flipX=false;B.flipX=true;
        if(spare!=null)SetDormant(spare.gameObject);
        // Decorative foundation under solid floors only. No added collision or fake footholds.
        if(expansion.Find("Railhead foundation dress") == null)
        {
            Sprite tile=ground.GetSprite(new Vector3Int(-64,0,0));
            if(tile!=null)
            {
                GameObject trim=NewObject("Railhead foundation dress",expansion,Vector3.zero);
                for(int x=-86;x<=15;x++)
                {
                    float floorY=x>=-48&&x<=-27?-4f:0f;
                    GameObject shadow=NewObject("Foundation shadow",trim.transform,new Vector3(x+.5f,floorY-.6f,0));
                    var sr=Undo.AddComponent<SpriteRenderer>(shadow);sr.sprite=tile;
                    sr.sortingLayerName="Ground Structure";sr.sortingOrder=-4;sr.color=new Color(.34f,.37f,.40f);
                    shadow.transform.localScale=new Vector3(1f/tile.bounds.size.x,1.45f/tile.bounds.size.y,1);
                }
            }
        }
        EditorSceneManager.MarkSceneDirty(scene);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("Expanded Railhead polish: mirrored full-height backdrop, darker non-colliding structural foundation.");
    }


    [MenuItem("Tools/Scene Map/Expand Signal Tower Gameplay")]
    private static void ExpandSignalTowerGameplay()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Sprite backdrop=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SignalTowerBackdrop.png");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        GameObject thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        GameObject flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        GameObject crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");
        GameObject checkpoint=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(backdrop==null||warrior==null||thrower==null||flyer==null||crow==null||checkpoint==null||coin==null||font==null||outline==null)
        {Debug.LogError("Signal Tower expansion assets absent.");return;}
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/Castle4.unity",OpenSceneMode.Single);
        GameObject[] roots=scene.GetRootGameObjects();
        GameObject root=roots.SingleOrDefault(x=>x.name=="Signal Tower - Dash Trial");
        Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        if(root==null||ground==null||bounds==null)return;
        if(root.transform.Find("Expanded Signal Tower Gameplay")!=null){Debug.Log("Expanded Signal Tower already authored.");return;}
        var exit=roots.SelectMany(x=>x.GetComponentsInChildren<RoomTransition>(true)).SingleOrDefault(x=>x.sceneToLoad=="Castle9");
        var arrival=roots.SelectMany(x=>x.GetComponentsInChildren<RoomEntryPoint>(true)).SingleOrDefault(x=>x.entryId=="Castle9toCastle4");
        Transform hint=root.transform.Find("Lookout return hint");
        TileBase floor=ground.GetTile(new Vector3Int(-64,0,0)),wall=ground.GetTile(new Vector3Int(-87,3,0));
        if(exit==null||arrival==null||hint==null||floor==null||wall==null)return;
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Expand Signal Tower gameplay");
        GameObject expansion=NewObject("Expanded Signal Tower Gameplay",root.transform,Vector3.zero);
        Undo.RegisterCompleteObjectUndo(ground,"Replace sparse lookout with vertical signal shaft");
        // West half (both tested dash curtains, raised crossing, original dispatch and entry) is left untouched.
        BoundsInt old=ground.cellBounds;
        for(int x=-36;x<=Mathf.Max(8,old.xMax);x++)for(int y=old.yMin;y<=Mathf.Max(30,old.yMax);y++)ground.SetTile(new Vector3Int(x,y,0),null);
        RailLedge(ground,floor,-36,8,0);RailLedge(ground,floor,-36,8,30);
        for(int y=1;y<=30;y++)ground.SetTile(new Vector3Int(8,y,0),wall);
        for(int y=13;y<=30;y++)ground.SetTile(new Vector3Int(-36,y,0),wall);
        // Snake-shaped ascent with a mid-height change of direction, not a copy of the Railhead catwalk.
        RailLedge(ground,floor,-24,-20,2);RailLedge(ground,floor,-17,-13,4);
        RailLedge(ground,floor,-10,-6,6);RailLedge(ground,floor,-3,1,8);
        RailLedge(ground,floor,-9,-7,10);RailLedge(ground,floor,-16,-12,12);
        RailLedge(ground,floor,-23,-19,14);RailLedge(ground,floor,-30,-25,16);
        // A west lookout spur branches from the climb and rejoins at the same lower ledge.
        RailLedge(ground,floor,-35,-32,18);
        RailLedge(ground,floor,-22,-18,18);RailLedge(ground,floor,-16,-12,20);
        RailLedge(ground,floor,-9,-5,22);RailLedge(ground,floor,-2,4,24);
        RefreshSyrupCollision(ground);
        Undo.RecordObject(bounds,"Fit L-shaped signal tower confiner");
        bounds.pathCount=1;bounds.SetPath(0,new[]{
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-3,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(9,-3,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(9,31,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-36,31,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-36,13,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,13,0))});
        // Keep the existing bidirectional portal and return ID, but make it a summit payoff.
        Undo.RecordObjects(new UnityEngine.Object[]{exit.transform,arrival.transform},"Move existing freight door to bell deck");
        exit.transform.position=new Vector3(2.4f,27.55f,0);PrefabUtility.RecordPrefabInstancePropertyModifications(exit.transform);
        arrival.transform.position=new Vector3(-.35f,26.8f,0);
        TextMeshPro hintText=hint.GetComponent<TextMeshPro>();Undo.RecordObject(hintText,"Guide player to the new tower climb");
        hintText.text="<color=#D4E7DE>Freight depot above</color>\n<size=80%>Climb the signal shaft.</size>";
        // Original tall tower artwork behind actual collision geometry; mirrored seam keeps both panels continuous.
        CreateTowerBackdrop(expansion.transform,backdrop,"West signal tower vista",new Vector3(-23f,14f,0),false);
        CreateTowerBackdrop(expansion.transform,backdrop,"East signal tower vista",new Vector3(3f,14f,0),true);
        CreateLabel(expansion.transform,"Tower lower shaft sign",new Vector3(-18f,5.3f,0),"<color=#F3C77A>THE SIGNAL SHAFT</color>",font,outline,4.0f,10);
        CreateLabel(expansion.transform,"Bell mechanism sign",new Vector3(-8f,16.9f,0),"<color=#F3C77A>COUNTERWEIGHT GALLERIES</color>",font,outline,3.8f,13);
        CreateLabel(expansion.transform,"Lookout spur label",new Vector3(-33.5f,21.5f,0),"<color=#D4E7DE>WATCHMAN'S LEDGE</color>",font,outline,3.5f,8);
        CreateLabel(expansion.transform,"Bell deck exit sign",new Vector3(1f,30f,0),"<color=#F3C77A>BELL DECK</color>\n<size=78%>Freight depot beyond</size>",font,outline,3.6f,9);
        CreateWarmLight(expansion.transform,new Vector3(-22f,5.7f,0),"Lower tower lamp");
        CreateWarmLight(expansion.transform,new Vector3(-21.2f,18f,0),"Middle tower lamp");
        CreateWarmLight(expansion.transform,new Vector3(-33.5f,20.8f,0),"Watchman's lamp");
        CreateWarmLight(expansion.transform,new Vector3(1f,28.1f,0),"Bell deck lamp");
        GameObject rest=InstantiatePrefab(checkpoint,expansion.transform,new Vector3(-21.3f,16.35f,0));rest.name="Signal shaft recovery checkpoint";
        var restSettings=new SerializedObject(rest.GetComponent<Checkpoint>());restSettings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;
        restSettings.FindProperty("restoreHealthOnActivate").boolValue=true;restSettings.ApplyModifiedProperties();
        GameObject reward=InstantiatePrefab(coin,expansion.transform,new Vector3(-33.3f,20.25f,0));reward.name="Watchman ledge cache";
        ConfigureRegionCoin(reward,"castle4-watchman-cache",15);
        CreateRailEncounter(expansion.transform,warrior,"Signal stair guard",new Vector3(-21.5f,4.25f,0),new Vector3(-22f,4.5f,0),new Vector2(7f,5f),1,1.5f);
        CreateRailEncounter(expansion.transform,thrower,"Rampart thrower",new Vector3(-14.5f,6.25f,0),new Vector3(-16f,6.1f,0),new Vector2(8f,5f),2,1f);
        CreateRailEncounter(expansion.transform,flyer,"Bell shaft scout",new Vector3(-3f,10.5f,0),new Vector3(-6f,8.7f,0),new Vector2(10f,7f),2,2f);
        CreateRailEncounter(expansion.transform,warrior,"Counterweight sentry",new Vector3(-13.5f,14.25f,0),new Vector3(-14f,13.2f,0),new Vector2(8f,5f),1,1.7f);
        CreateRailEncounter(expansion.transform,crow,"Watchman crow",new Vector3(-33f,22.3f,0),new Vector3(-33f,20.8f,0),new Vector2(7f,5f),2,2f);
        CreateRailEncounter(expansion.transform,thrower,"Bell deck thrower",new Vector3(-6f,24.25f,0),new Vector3(-8.5f,24f,0),new Vector2(8f,5f),2,1f);
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("SIGNAL TOWER EXPANDED: original dash trial retained, 96-wide L-shaped tower; 24-tile ascent, six local encounters, lookout cache and summit exit.");
    }
    private static void CreateTowerBackdrop(Transform parent,Sprite art,string name,Vector3 position,bool flip)
    {
        GameObject obj=NewObject(name,parent,position);var render=Undo.AddComponent<SpriteRenderer>(obj);
        render.sprite=art;render.sortingLayerName="Background";render.sortingOrder=5;render.flipX=flip;render.color=new Color(.85f,.89f,.92f);
        obj.transform.localScale=new Vector3(26f/art.bounds.size.x,35f/art.bounds.size.y,1);
    }


    [MenuItem("Tools/Scene Map/Polish Signal Tower Jump Clearances")]
    private static void PolishSignalTowerJumpClearances()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/Castle4.unity",OpenSceneMode.Single);
        Tilemap ground=scene.GetRootGameObjects().SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        if(ground==null||!scene.GetRootGameObjects().Any(x=>x.transform.Find("Expanded Signal Tower Gameplay")!=null))return;
        TileBase floor=ground.GetTile(new Vector3Int(-64,0,0));if(floor==null)return;
        Undo.RegisterCompleteObjectUndo(ground,"Provide launch space at tower switchbacks");
        ground.SetTile(new Vector3Int(-6,10,0),null);ground.SetTile(new Vector3Int(-5,10,0),null);
        ground.SetTile(new Vector3Int(-23,18,0),null);ground.SetTile(new Vector3Int(-18,18,0),floor);
        ground.SetTile(new Vector3Int(-25,16,0),floor);
        RefreshSyrupCollision(ground);EditorSceneManager.MarkSceneDirty(scene);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("Signal Tower switchbacks polished: launch clearance at both turns and widened landing.");
    }


    [MenuItem("Tools/Scene Map/Author Garrison Battlements")]
    private static void AuthorGarrisonBattlements()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/CastleGarrisonBattlements.unity";
        Sprite background=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/GarrisonBattlementsBackdrop.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        GameObject thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        GameObject flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        GameObject crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");
        GameObject restPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coinPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(background==null||portal==null||warrior==null||thrower==null||flyer==null||crow==null||restPrefab==null||coinPrefab==null||font==null||outline==null)
        {Debug.LogError("Battlements authoring assets not ready.");return;}
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        Scene scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        var roots=scene.GetRootGameObjects();
        GameObject existing=roots.SingleOrDefault(x=>x.name=="Garrison Battlements");
        if(existing==null)
        {
            GameObject source=roots.SingleOrDefault(x=>x.name=="Sky Archive");
            Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
            PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-87,3,0));
            if(source==null||ground==null||bounds==null||floor==null||wall==null)return;
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author ruined garrison battlements");
            Undo.DestroyObjectImmediate(source);
            GameObject root=NewObject("Garrison Battlements",null,Vector3.zero);
            RebuildFlatChapterTerrain(ground,bounds,floor,wall,8);
            // A long ruined rampart above a lower service path; both remain playable before Dash.
            for(int x=-87;x<=8;x++)ground.SetTile(new Vector3Int(x,12,0),null);
            for(int x=-56;x<=-44;x++)ground.SetTile(new Vector3Int(x,0,0),null);
            RailLedge(ground,floor,-56,-44,-3);
            for(int y=-3;y<=0;y++){ground.SetTile(new Vector3Int(-57,y,0),wall);ground.SetTile(new Vector3Int(-43,y,0),wall);}
            RailLedge(ground,floor,-55,-53,-1);RailLedge(ground,floor,-48,-44,-1);
            for(int y=13;y<=22;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(8,y,0),wall);}
            RailLedge(ground,floor,-87,8,22);
            // Long platforms are breathing room, not a tight sequence of equally sized steps.
            RailLedge(ground,floor,-75,-70,2);RailLedge(ground,floor,-67,-61,4);
            RailLedge(ground,floor,-58,-53,6);RailLedge(ground,floor,-50,-45,8);
            RailLedge(ground,floor,-42,-37,10);RailLedge(ground,floor,-34,-28,12);
            RailLedge(ground,floor,-25,-19,10);RailLedge(ground,floor,-16,-11,8);
            RailLedge(ground,floor,-8,-3,10);RailLedge(ground,floor,0,5,12);
            // Low cover and patrol ground gives the return a different rhythm.
            RailLedge(ground,floor,-37,-31,2);RailLedge(ground,floor,-24,-19,2);
            RailLedge(ground,floor,-11,-7,2);RailLedge(ground,floor,-4,0,4);
            RefreshSyrupCollision(ground);
            Undo.RecordObject(bounds,"Fit patrol-yard camera");
            bounds.pathCount=1;bounds.SetPath(0,new[]{
                (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),
                (Vector2)bounds.transform.InverseTransformPoint(new Vector3(9,-5,0)),
                (Vector2)bounds.transform.InverseTransformPoint(new Vector3(9,23,0)),
                (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,23,0))});
            // Cover the original cavern art with distinct, low-contrast exterior scenery.
            for(int i=0;i<2;i++){
                GameObject vista=NewObject("Garrison wall panorama "+i,root.transform,new Vector3(-63+48*i,9,0));
                var sr=Undo.AddComponent<SpriteRenderer>(vista);sr.sprite=background;sr.sortingLayerName="Background";sr.sortingOrder=10;
                sr.flipX=i==1;sr.color=new Color(.77f,.80f,.84f);
                vista.transform.localScale=new Vector3(48f/background.bounds.size.x,29f/background.bounds.size.y,1);
            }
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),
                "Castle6","CastleGarrisonBattlementstoCastle6","Castle6toCastleGarrisonBattlements",false);
            CreateLabel(root.transform,"Battlement welcome",new Vector3(-77.5f,7.2f,0),"<color=#F3C77A><b>RUINED BATTLEMENTS</b></color>\n<size=80%>The old outer wall is no longer safe.</size>",font,outline,4.5f,14);
            CreateLabel(root.transform,"Rampart route",new Vector3(-69.5f,6.8f,0),"<color=#F3C77A>UPPER RAMPART</color>",font,outline,3.6f,9);
            CreateLabel(root.transform,"Trench route",new Vector3(-50f,1.0f,0),"<color=#D4E7DE>Collapsed service trench</color>",font,outline,3.2f,12);
            CreateLabel(root.transform,"Watch deck",new Vector3(-31.2f,16.9f,0),"<color=#F3C77A>OLD WATCH DECK</color>",font,outline,3.8f,12);
            CreateLabel(root.transform,"Far tower",new Vector3(2.5f,17.5f,0),"<color=#F3C77A>ABANDONED PAY CHEST</color>\n<size=78%>Drop east to the lower return path.</size>",font,outline,3.5f,12);
            foreach(var p in new[]{new Vector3(-79,4.5f,0),new Vector3(-51,1,0),new Vector3(-31,15.5f,0),new Vector3(2,15.5f,0)})
                CreateWarmLight(root.transform,p,"Battlement lantern");
            foreach(var point in new[]{new Vector3(-78f,2.35f,0),new Vector3(-31f,14.35f,0)})
            {
                GameObject rest=InstantiatePrefab(restPrefab,root.transform,point);rest.name="Battlement rest beacon";
                var r=new SerializedObject(rest.GetComponent<Checkpoint>());r.FindProperty("minimumSpawnUpdateDistance").floatValue=0;
                r.FindProperty("restoreHealthOnActivate").boolValue=true;r.ApplyModifiedProperties();
            }
            GameObject cache=InstantiatePrefab(coinPrefab,root.transform,new Vector3(2.3f,14.25f,0));cache.name="Abandoned payroll";
            ConfigureRegionCoin(cache,"garrison-battlement-payroll",25);
            GameObject trench=InstantiatePrefab(coinPrefab,root.transform,new Vector3(-50.5f,-.4f,0));trench.name="Trench supply cache";
            ConfigureRegionCoin(trench,"garrison-battlement-trench",8);
            CreateRailEncounter(root.transform,warrior,"Courtyard raider",new Vector3(-69.5f,2.25f,0),new Vector3(-70f,2.8f,0),new Vector2(8f,5f),1,1.5f);
            CreateRailEncounter(root.transform,thrower,"Broken rampart skirmisher",new Vector3(-63f,6.25f,0),new Vector3(-64f,6.3f,0),new Vector2(8,5),2,1f);
            CreateRailEncounter(root.transform,warrior,"Trench raider",new Vector3(-50.5f,-.75f,0),new Vector3(-50.5f,-.3f,0),new Vector2(8,4),1,1.5f);
            CreateRailEncounter(root.transform,crow,"Wall rook",new Vector3(-47f,12f,0),new Vector3(-48f,10.6f,0),new Vector2(9,6),2,2f);
            CreateRailEncounter(root.transform,thrower,"Watch deck skirmisher",new Vector3(-39f,12.25f,0),new Vector3(-40f,12.6f,0),new Vector2(8,5),2,1f);
            CreateRailEncounter(root.transform,warrior,"Far wall sentry",new Vector3(-21f,12.25f,0),new Vector3(-22f,12.4f,0),new Vector2(8,5),1,1.7f);
            CreateRailEncounter(root.transform,flyer,"Far battlement scout",new Vector3(-5f,14.7f,0),new Vector3(-6f,12.8f,0),new Vector2(9,6),2,2f);
            CreateRailEncounter(root.transform,warrior,"Lower wall raider",new Vector3(-19f,2.25f,0),new Vector3(-20f,2.5f,0),new Vector2(9,5),1,1.7f);
            EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
            if(!EditorSceneManager.SaveScene(scene))return;
        }
        // Add a small safe extension beyond the supply post, away from NPC interaction radii.
        Scene hub=EditorSceneManager.OpenScene("Assets/Scenes/Castle6.unity",OpenSceneMode.Single);
        var hubRoots=hub.GetRootGameObjects();
        if(!hubRoots.Any(x=>x.name=="Battlements entrance"))
        {
            Tilemap ground=hubRoots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
            PolygonCollider2D camera=hubRoots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-17,3,0));
            if(ground==null||camera==null||floor==null||wall==null)return;
            Undo.RegisterCompleteObjectUndo(ground,"Extend safe garrison east");
            for(int y=1;y<12;y++)ground.SetTile(new Vector3Int(-17,y,0),null);
            RailLedge(ground,floor,-17,-6,0);RailLedge(ground,floor,-17,-6,12);
            for(int y=1;y<=12;y++)ground.SetTile(new Vector3Int(-6,y,0),wall);
            RefreshSyrupCollision(ground);Undo.RecordObject(camera,"Extend garrison confiner");
            camera.pathCount=1;camera.SetPath(0,new[]{(Vector2)camera.transform.InverseTransformPoint(new Vector3(-87,-3,0)),
                (Vector2)camera.transform.InverseTransformPoint(new Vector3(-5,-3,0)),(Vector2)camera.transform.InverseTransformPoint(new Vector3(-5,13,0)),
                (Vector2)camera.transform.InverseTransformPoint(new Vector3(-87,13,0))});
            GameObject bridge=NewObject("Battlements entrance",null,Vector3.zero);
            AddFreightDoor(bridge.transform,portal,new Vector3(-10.5f,3.55f,0),new Vector3(-14.7f,2.8f,0),
                "CastleGarrisonBattlements","Castle6toCastleGarrisonBattlements","CastleGarrisonBattlementstoCastle6",false);
            CreateLabel(bridge.transform,"Battlements doorway sign",new Vector3(-10.5f,7.5f,0),"<color=#F3C77A>RUINED BATTLEMENTS</color>\n<size=78%>Optional combat and treasure.</size>",font,outline,3.7f,10);
            CreateWarmLight(bridge.transform,new Vector3(-10.5f,4.5f,0),"Battlements entry lantern");
            EditorSceneManager.MarkSceneDirty(hub);if(!EditorSceneManager.SaveScene(hub))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int index=build.FindIndex(x=>x.path==path);
        if(index<0)build.Add(new EditorBuildSettingsScene(path,true));else build[index].enabled=true;
        EditorBuildSettings.scenes=build.ToArray();
        EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Debug.Log("GARRISON BATTLEMENTS AUTHORED: original large exterior with upper ramparts, service trench, eight local encounters, two one-time caches and safe hub connection.");
    }

    [MenuItem("Tools/Scene Map/Author Archive Index Vault")]
    private static void AuthorArchiveIndexVault()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string room="ArchiveIndexVault",foot="ArchiveFootnotes",office="HarvestInspectionOffice",vistaPath="Assets/Art/ArchiveIndexVaultBackdrop.png",mothPath="Assets/Art/ArchiveBlotMoth.png";string P(string n)=>"Assets/Scenes/"+n+".unity";
        var vi=AssetImporter.GetAtPath(vistaPath) as TextureImporter;var mi=AssetImporter.GetAtPath(mothPath) as TextureImporter;if(vi==null||mi==null){Debug.LogError("Original archive index art missing.");return;}
        vi.textureType=TextureImporterType.Sprite;vi.spriteImportMode=SpriteImportMode.Single;vi.spritePixelsPerUnit=100;vi.filterMode=FilterMode.Point;vi.textureCompression=TextureImporterCompression.Uncompressed;vi.mipmapEnabled=false;vi.SaveAndReimport();
        mi.textureType=TextureImporterType.Sprite;mi.spriteImportMode=SpriteImportMode.Multiple;mi.spritePixelsPerUnit=100;mi.filterMode=FilterMode.Point;mi.textureCompression=TextureImporterCompression.Uncompressed;mi.mipmapEnabled=false;mi.alphaIsTransparency=true;mi.SaveAndReimport();mi=AssetImporter.GetAtPath(mothPath) as TextureImporter;
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(mi);provider.InitSpriteEditorDataProvider();var oldRect=provider.GetSpriteRects().FirstOrDefault(x=>x.name=="BlotMoth");var slice=new SpriteRect{name="BlotMoth",rect=new Rect(58,124,1116,995),alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=oldRect!=null?oldRect.spriteID:GUID.Generate()};provider.SetSpriteRects(new[]{slice});provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(new[]{new SpriteNameFileIdPair(slice.name,slice.spriteID)});provider.Apply();mi.SaveAndReimport();
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>(vistaPath);var moth=AssetDatabase.LoadAllAssetsAtPath(mothPath).OfType<Sprite>().SingleOrDefault(s=>s.name=="BlotMoth");var inspectionVista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png");var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");var warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");var crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");var flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");if(vista==null||moth==null||inspectionVista==null||winch==null||beacon==null||portal==null||rest==null||coin==null||warrior==null||crow==null||thrower==null||flyer==null||font==null||outline==null){Debug.LogError("Index Vault assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(foot),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Waffle Archive - City of Footnotes");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(15.0f,28.55f,0),new Vector3(11.7f,27.8f,0),room,foot+"to"+room,room+"to"+foot,false);SetRegionDoorRequirement(root,room,MarginLensPickup.ItemName);
            CreateLabel(root.transform,"Index Vault branch sign",new Vector3(14.9f,32.5f,0),"<color=#DCCEFF>INDEX VAULT</color>\n<size=76%>A Lens-read branch off the high shelves.</size>",font,outline,2.9f,10);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene(P(office),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(g=>g.name=="Harvestworks - Inspection Office");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            var gt=scene.GetRootGameObjects().Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var cb=scene.GetRootGameObjects().Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=gt.GetTile(new Vector3Int(-64,0,0));var wall=gt.GetTile(new Vector3Int(-61,3,0));if(floor==null||wall==null){Debug.LogError("Office wall sample unavailable.");return;}
            for(int y=1;y<=12;y++)gt.SetTile(new Vector3Int(-61,y,0),null);RailLedge(gt,floor,-61,-50,0);RailLedge(gt,floor,-61,-50,12);for(int y=1;y<=12;y++)gt.SetTile(new Vector3Int(-50,y,0),wall);
            RefreshSyrupCollision(gt);cb.pathCount=1;cb.SetPath(0,new[]{(Vector2)cb.transform.InverseTransformPoint(new Vector3(-87,-3,0)),(Vector2)cb.transform.InverseTransformPoint(new Vector3(-49,-3,0)),(Vector2)cb.transform.InverseTransformPoint(new Vector3(-49,13,0)),(Vector2)cb.transform.InverseTransformPoint(new Vector3(-87,13,0))});
            CreateHarvestBackdrop(root.transform,inspectionVista,new Vector3(-55.25f,6,0),12.5f,18,true);
            AddFreightDoor(root.transform,portal,new Vector3(-53.5f,3.55f,0),new Vector3(-56.5f,2.8f,0),room,office+"to"+room,room+"to"+office,false);SetRegionDoorRequirement(root,room,ArchiveIndexMarker.PassageItem);
            CreateLabel(root.transform,"Index document corridor",new Vector3(-53.5f,7.4f,0),"<color=#DCCEFF>INDEX DOCUMENT CORRIDOR</color>\n<size=76%>Open from the archive.</size>",font,outline,2.7f,9);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        string path=P(room);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        if(!roots.Any(g=>g.name=="Waffle Archive - Index Vault"))
        {
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));var tile=ground.GetSprite(new Vector3Int(-64,0,0));Undo.DestroyObjectImmediate(old);RebuildFlatChapterTerrain(ground,bounds,floor,wall,32);root=NewObject("Waffle Archive - Index Vault",null,Vector3.zero);
            for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,32,41);for(int y=13;y<=41;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
            // Upper route has conspicuous actual gaps. The six folded shelves are not tiles: their separate colliders are disabled until their index is read.
            RailLedge(ground,floor,-77,-71,2);RailLedge(ground,floor,-69,-63,4);RailLedge(ground,floor,-61,-55,6);RailLedge(ground,floor,-31,-24,12);RailLedge(ground,floor,-1,5,18);RailLedge(ground,floor,27,31,24);
            for(int x=-53;x<=-28;x++)ground.SetTile(new Vector3Int(x,0,0),null);RailLedge(ground,floor,-53,-28,-4);for(int y=-4;y<=0;y++){ground.SetTile(new Vector3Int(-54,y,0),wall);ground.SetTile(new Vector3Int(-27,y,0),wall);}RailLedge(ground,floor,-53,-50,-2);RailLedge(ground,floor,-31,-28,-2);
            RailLedge(ground,floor,-44,-38,-1);RailLedge(ground,floor,-36,-33,0);
            RailLedge(ground,floor,-26,-20,2);RailLedge(ground,floor,-18,-12,4);RailLedge(ground,floor,-10,-4,6);RailLedge(ground,floor,-2,4,8);RailLedge(ground,floor,7,13,10);RailLedge(ground,floor,16,22,12);RailLedge(ground,floor,25,31,14);
            // Optional roller and a high, returning cartographer's shelf trail.
            RailLedge(ground,floor,-43,-38,26);RailLedge(ground,floor,-51,-45,28);RailLedge(ground,floor,-59,-53,24);RailLedge(ground,floor,-67,-61,20);RailLedge(ground,floor,-75,-69,16);
            RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit Index Vault camera");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,42,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,42,0))});
            CreateArchiveVista(root.transform,vista,new Vector3(-57,18.5f,0),60,47,false);CreateArchiveVista(root.transform,vista,new Vector3(3,18.5f,0),60,47,true);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),foot,room+"to"+foot,foot+"to"+room,false);
            AddFreightDoor(root.transform,portal,new Vector3(29.7f,27.55f,0),new Vector3(28.0f,26.8f,0),office,room+"to"+office,office+"to"+room,false);SetRegionDoorRequirement(root,office,ArchiveIndexMarker.PassageItem);
            CreateIndexMarker(root.transform,tile,font,outline,"WEST INDEX",ArchiveIndexMarker.FirstItem,"",new Vector3(-58.7f,8.35f,0),new[]{new Vector3(-48.5f,8.5f,7),new Vector3(-37.5f,10.5f,7)});
            CreateIndexMarker(root.transform,tile,font,outline,"MIDDLE INDEX",ArchiveIndexMarker.SecondItem,ArchiveIndexMarker.FirstItem,new Vector3(-27.4f,14.35f,0),new[]{new Vector3(-17.5f,14.5f,7),new Vector3(-7.5f,16.5f,7)});
            CreateIndexMarker(root.transform,tile,font,outline,"EAST INDEX",ArchiveIndexMarker.ThirdItem,ArchiveIndexMarker.SecondItem,new Vector3(2.6f,20.35f,0),new[]{new Vector3(12.5f,20.5f,7),new Vector3(22.5f,22.5f,7)});
            var control=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(27.4f,26.35f,0),"Index document corridor control","INSPECTION OFFICE PASSAGE",ArchiveIndexMarker.PassageItem,ArchiveIndexMarker.ThirdItem);control.secondaryRequiredItem=WindspanReturnControl.PermitItemName;control.lockedText="Correct all three indexes and authorize Windspan's return.";control.readyText="E / north: open the records corridor.";control.doneText="Records passage open both ways.";control.interactionRadius=2.6f;
            NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Index roller",new Vector2(-34.0f,12.5f),new Vector2(-34.0f,26.5f),2.2f);
            AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Index entrance rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-56.3f,8.35f,0),"West index rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-29.7f,14.35f,0),"Middle index rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(.1f,20.35f,0),"East index rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-46.1f,30.35f,0),"Index high shelf rest",true,beacon,font,outline);
            CreateLabel(root.transform,"Index arrival",new Vector3(-77.7f,7.8f,0),"<color=#E7CA89><b>INDEX VAULT</b></color>\n<size=76%>Read the three erased indexes to unfold the actual shelves.</size>",font,outline,4.1f,15);
            CreateLabel(root.transform,"Old lower stacks sign",new Vector3(-42,-.2f,0),"<color=#DCCEFF>LOWER STACKS - RECOVERABLE</color>",font,outline,3.0f,12);
            CreateLabel(root.transform,"High index roller sign",new Vector3(-31,19.5f,0),"<color=#DCCEFF>INDEX ROLLER</color>\n<size=76%>Ride to the old cartographer's stacks.</size>",font,outline,3.0f,10);
            CreateLabel(root.transform,"High cartographer's cache sign",new Vector3(-48,35,0),"<color=#DCCEFF>CARTOGRAPHER'S RESERVE</color>",font,outline,3.1f,10);
            CreateArchiveBlotMoth(root.transform,moth,coin,"Entry Blot Moth",new Vector3(-74,4.75f,0),new Vector3(-74,4.8f,0),new Vector2(7,5));
            CreateRailEncounter(root.transform,thrower,"West indexing lookout",new Vector3(-66,6.25f,0),new Vector3(-66,6.4f,0),new Vector2(7,5),2,1);CreateRailEncounter(root.transform,warrior,"First shelf raider",new Vector3(-58,8.25f,0),new Vector3(-58,8.4f,0),new Vector2(7,5),1,1.4f);CreateRailEncounter(root.transform,crow,"Lower stacks book-eater",new Vector3(-47,-1.75f,0),new Vector3(-47,-1.25f,0),new Vector2(8,6),1,1.6f);
            CreateArchiveBlotMoth(root.transform,moth,coin,"Middle Blot Moth",new Vector3(-28,14.75f,0),new Vector3(-28,14.8f,0),new Vector2(8,6));
            CreateRailEncounter(root.transform,flyer,"Folded stack air scout",new Vector3(-10,20.9f,0),new Vector3(-10,18.5f,0),new Vector2(9,7),2,1.9f);CreateRailEncounter(root.transform,thrower,"Lower records sentry",new Vector3(2,10.25f,0),new Vector3(2,10.4f,0),new Vector2(7,5),2,1);CreateRailEncounter(root.transform,warrior,"East index raider",new Vector3(2.6f,20.25f,0),new Vector3(2.6f,20.4f,0),new Vector2(7,5),1,1.4f);
            CreateArchiveBlotMoth(root.transform,moth,coin,"Cartographer Blot Moth",new Vector3(-48,30.7f,0),new Vector3(-48,30.5f,0),new Vector2(8,6));CreateArchiveBlotMoth(root.transform,moth,coin,"Exit Blot Moth",new Vector3(24,25.1f,0),new Vector3(24,24.9f,0),new Vector2(8,7));
            ArchiveCache(root.transform,coin,"Lower index cache","archive-index-lower-cache",new Vector3(-41.5f,1.74f,0),18);ArchiveCache(root.transform,coin,"Cartographer reserve","archive-index-high-cache",new Vector3(-48.5f,30.74f,0),30);ArchiveCache(root.transform,coin,"Inspection corridor cache","archive-index-exit-cache",new Vector3(28.5f,26.74f,0),25);
            foreach(var pos in new[]{new Vector3(-78,4.3f,0),new Vector3(-58.7f,10.3f,0),new Vector3(-27.4f,16.3f,0),new Vector3(2.6f,22.3f,0),new Vector3(-48,32.5f,0),new Vector3(28,28.3f,0)})CreateWarmLight(root.transform,pos,"Archive index lamp");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();Debug.Log("INDEX VAULT AUTHORED: three ordered Lens inscriptions physically unfold six shelves, ten local encounters, high return loop, inspection corridor after Windspan.");
    }
    private static void CreateIndexMarker(Transform parent,Sprite tile,TMP_FontAsset font,Material outline,string title,string item,string previous,Vector3 pos,Vector3[] spans)
    {
        var obj=NewObject(title,parent,pos);var indicator=Undo.AddComponent<SpriteRenderer>(obj);indicator.sprite=tile;indicator.sortingLayerName="Ground Structure";indicator.sortingOrder=2;obj.transform.localScale=new Vector3(1.35f/tile.bounds.size.x,1.7f/tile.bounds.size.y,1);
        var marker=Undo.AddComponent<ArchiveIndexMarker>(obj);marker.item=item;marker.previousItem=previous;marker.indexName=title;marker.indicator=indicator;
        marker.inscription=CreateLabel(parent,title+" inscription",pos+Vector3.up*4.8f,"<color=#DCCEFF>"+title+"</color>",font,outline,3.0f,11).GetComponent<TextMeshPro>();
        var shelves=new List<GameObject>();var ghosts=new List<SpriteRenderer>();
        for(int i=0;i<spans.Length;i++)
        {
            var s=spans[i];var p=new Vector3(s.x,s.y,0);var shelf=NewObject(title+" solid shelf "+(i+1),parent,p);shelf.layer=LayerMask.NameToLayer("Ground");var box=Undo.AddComponent<BoxCollider2D>(shelf);box.size=new Vector2(s.z,1);
            var sr=Undo.AddComponent<SpriteRenderer>(shelf);sr.sprite=tile;sr.drawMode=SpriteDrawMode.Tiled;sr.size=new Vector2(s.z,1);sr.sortingLayerName="Ground Structure";sr.sortingOrder=1;sr.color=new Color(.82f,.72f,.94f);shelf.SetActive(false);shelves.Add(shelf);
            var ghost=NewObject(title+" ghost shelf "+(i+1),parent,p);var gr=Undo.AddComponent<SpriteRenderer>(ghost);gr.sprite=tile;gr.drawMode=SpriteDrawMode.Tiled;gr.size=new Vector2(s.z,1);gr.sortingLayerName="Foreground";gr.sortingOrder=1;gr.color=new Color(.56f,.62f,.90f,.32f);ghosts.Add(gr);
        }
        marker.revealedShelves=shelves.ToArray();marker.ghostOutlines=ghosts.ToArray();
    }
    private static void CreateArchiveBlotMoth(Transform parent,Sprite sprite,GameObject coin,string name,Vector3 spawn,Vector3 zone,Vector2 size)
    {
        var o=NewObject(name,parent,spawn);o.layer=LayerMask.NameToLayer("NPCs");var rb=Undo.AddComponent<Rigidbody2D>(o);rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0;var hit=Undo.AddComponent<BoxCollider2D>(o);hit.isTrigger=true;hit.size=new Vector2(1.9f,1.5f);
        var art=NewObject("Original archive Blot Moth art",o.transform,spawn);var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=sprite;sr.sortingLayerName="NPCs";sr.sortingOrder=1;art.transform.localScale=Vector3.one*(2.1f/sprite.bounds.size.y);
        var enemy=Undo.AddComponent<ArchiveBlotMoth>(o);enemy.hp=2;enemy.coinPrefab=coin;enemy.coinDropCount=2;SetDormant(o);CreateZone(parent,name+" approach",zone,size,o);
    }
    [MenuItem("Tools/Scene Map/Author Garrison Flooded Barracks")]
    private static void AuthorGarrisonFloodedBarracks()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string room="GarrisonFloodedBarracks",annex="CastleMillAnnex",battlements="CastleGarrisonBattlements",vistaPath="Assets/Art/GarrisonFloodedBarracksBackdrop.png",skaterPath="Assets/Art/GarrisonCisternSkater.png";string P(string n)=>"Assets/Scenes/"+n+".unity";
        var vi=AssetImporter.GetAtPath(vistaPath) as TextureImporter;var si=AssetImporter.GetAtPath(skaterPath) as TextureImporter;if(vi==null||si==null){Debug.LogError("Original barracks art missing.");return;}
        vi.textureType=TextureImporterType.Sprite;vi.spriteImportMode=SpriteImportMode.Single;vi.spritePixelsPerUnit=100;vi.filterMode=FilterMode.Point;vi.textureCompression=TextureImporterCompression.Uncompressed;vi.mipmapEnabled=false;vi.SaveAndReimport();
        si.textureType=TextureImporterType.Sprite;si.spriteImportMode=SpriteImportMode.Multiple;si.spritePixelsPerUnit=100;si.filterMode=FilterMode.Point;si.textureCompression=TextureImporterCompression.Uncompressed;si.mipmapEnabled=false;si.alphaIsTransparency=true;si.SaveAndReimport();si=AssetImporter.GetAtPath(skaterPath) as TextureImporter;
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(si);provider.InitSpriteEditorDataProvider();var oldRect=provider.GetSpriteRects().FirstOrDefault(x=>x.name=="CisternSkater");var slice=new SpriteRect{name="CisternSkater",rect=new Rect(64,309,1120,480),alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=oldRect!=null?oldRect.spriteID:GUID.Generate()};provider.SetSpriteRects(new[]{slice});provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(new[]{new SpriteNameFileIdPair(slice.name,slice.spriteID)});provider.Apply();si.SaveAndReimport();
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>(vistaPath);var skater=AssetDatabase.LoadAllAssetsAtPath(skaterPath).OfType<Sprite>().SingleOrDefault(s=>s.name=="CisternSkater");var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");var waterPrefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Swimmable Water.prefab");var beetle=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Beetle 1.prefab");var crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");var flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");var warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");if(vista==null||skater==null||winch==null||beacon==null||portal==null||rest==null||coin==null||waterPrefab==null||beetle==null||crow==null||thrower==null||flyer==null||warrior==null||font==null||outline==null){Debug.LogError("Flooded Barracks assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(annex),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Mill Annex");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            // A small safe extension keeps the new passage clear of the existing loft and ledger.
            var gt=scene.GetRootGameObjects().Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var cb=scene.GetRootGameObjects().Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var f=gt.GetTile(new Vector3Int(-64,0,0));var w=gt.GetTile(new Vector3Int(-49,3,0));if(f==null||w==null){Debug.LogError("Annex east wall sample unavailable.");return;}
            for(int y=1;y<=12;y++)gt.SetTile(new Vector3Int(-49,y,0),null);RailLedge(gt,f,-49,-40,0);RailLedge(gt,f,-49,-40,12);for(int y=1;y<=12;y++)gt.SetTile(new Vector3Int(-40,y,0),w);
            RefreshSyrupCollision(gt);cb.pathCount=1;cb.SetPath(0,new[]{(Vector2)cb.transform.InverseTransformPoint(new Vector3(-87,-3,0)),(Vector2)cb.transform.InverseTransformPoint(new Vector3(-39,-3,0)),(Vector2)cb.transform.InverseTransformPoint(new Vector3(-39,13,0)),(Vector2)cb.transform.InverseTransformPoint(new Vector3(-87,13,0))});
            AddFreightDoor(root.transform,portal,new Vector3(-43.2f,3.55f,0),new Vector3(-46.0f,2.8f,0),room,annex+"to"+room,room+"to"+annex,false);CreateLabel(root.transform,"Flooded barracks entrance sign",new Vector3(-43.9f,7.5f,0),"<color=#D4E7DE>FLOODED BARRACKS</color>\n<size=76%>The old cistern is no longer safe.</size>",font,outline,2.8f,9);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene(P(battlements),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(g=>g.name=="Garrison Battlements");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(5.3f,3.55f,0),new Vector3(2.1f,2.8f,0),room,battlements+"to"+room,room+"to"+battlements,false);SetRegionDoorRequirement(root,room,GarrisonCisternProgress.SluicePassage);CreateLabel(root.transform,"Cistern sluice shortcut",new Vector3(4.5f,7.7f,0),"<color=#D4E7DE>CISTERN SLUICE</color>\n<size=76%>Open from the barracks.</size>",font,outline,2.8f,8);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        string path=P(room);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        if(!roots.Any(g=>g.name=="Garrison - Flooded Barracks"))
        {
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));var tile=ground.GetSprite(new Vector3Int(-64,0,0));Undo.DestroyObjectImmediate(old);RebuildFlatChapterTerrain(ground,bounds,floor,wall,32);root=NewObject("Garrison - Flooded Barracks",null,Vector3.zero);
            foreach(var o in roots.Where(g=>g!=null&&(g.name=="WaterHazard"||g.name=="Swimmable Water")))o.SetActive(false);
            for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);
            // Distinct stepped roof and dipped cistern, rather than another rectangular chamber.
            RailLedge(ground,floor,-87,-45,22);RailLedge(ground,floor,-44,32,34);
            for(int y=13;y<=22;y++)ground.SetTile(new Vector3Int(-87,y,0),wall);for(int y=13;y<=34;y++)ground.SetTile(new Vector3Int(32,y,0),wall);for(int y=22;y<=34;y++)ground.SetTile(new Vector3Int(-45,y,0),wall);
            for(int x=-57;x<=-20;x++)ground.SetTile(new Vector3Int(x,0,0),null);RailLedge(ground,floor,-57,-20,-7);for(int y=-7;y<=0;y++){ground.SetTile(new Vector3Int(-58,y,0),wall);ground.SetTile(new Vector3Int(-19,y,0),wall);}
            // A bottom baffle and a suspended grate require visibly different swim depths.
            for(int x=-42;x<=-41;x++)for(int y=-6;y<=-4;y++)ground.SetTile(new Vector3Int(x,y,0),wall);for(int x=-32;x<=-31;x++)for(int y=-1;y<=0;y++)ground.SetTile(new Vector3Int(x,y,0),wall);
            RailLedge(ground,floor,-77,-71,2);RailLedge(ground,floor,-69,-63,4);RailLedge(ground,floor,-61,-55,6);RailLedge(ground,floor,-52,-46,8);RailLedge(ground,floor,-22,-16,10);RailLedge(ground,floor,-12,-6,12);RailLedge(ground,floor,-2,4,14);RailLedge(ground,floor,7,13,16);RailLedge(ground,floor,16,20,18);RailLedge(ground,floor,24,31,20);
            // East side has a second, lower approach from the swimming basin.
            RailLedge(ground,floor,-17,-11,2);RailLedge(ground,floor,-9,-3,4);RailLedge(ground,floor,0,6,6);RailLedge(ground,floor,9,15,8);RailLedge(ground,floor,18,24,10);RailLedge(ground,floor,25,31,12);RailLedge(ground,floor,22,23,15);
            // A short upper lookout doubles back over the final gantry, with its own cache.
            RailLedge(ground,floor,17,22,23);RailLedge(ground,floor,9,15,25);RailLedge(ground,floor,1,7,27);RailLedge(ground,floor,-7,-1,25);RailLedge(ground,floor,-15,-9,23);RailLedge(ground,floor,-23,-17,20);
            RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit actual stepped cistern camera confiner");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-59,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-59,-8,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-18,-8,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-18,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,35,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-44,35,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-44,23,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,23,0))});
            CreateYeastVista(root.transform,vista,new Vector3(-57,13.5f,0),60,43,false);CreateYeastVista(root.transform,vista,new Vector3(3,13.5f,0),60,43,true);
            var water=NewObject("Deep barracks cistern",root.transform,new Vector3(-38,-2.3f,0));water.transform.localScale=new Vector3(38,7.4f,1);
            var src=waterPrefab.GetComponent<SpriteRenderer>();var wr=Undo.AddComponent<SpriteRenderer>(water);wr.sprite=src.sprite;wr.sharedMaterial=src.sharedMaterial;wr.color=new Color(.12f,.46f,.55f,.26f);wr.sortingLayerName=src.sortingLayerName;wr.sortingOrder=src.sortingOrder;StyleBarracksWaterSurface(root.transform,wr);
            var trigger=Undo.AddComponent<BoxCollider2D>(water);trigger.size=Vector2.one;trigger.offset=Vector2.zero;trigger.isTrigger=true;EnableDeepSwimming(Undo.AddComponent<SwimmableWater>(water));
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),annex,room+"to"+annex,annex+"to"+room,false);
            AddFreightDoor(root.transform,portal,new Vector3(29,23.55f,0),new Vector3(27.5f,22.8f,0),battlements,room+"to"+battlements,battlements+"to"+room,false);SetRegionDoorRequirement(root,battlements,GarrisonCisternProgress.SluicePassage);
            NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Barracks ferry",new Vector2(-41.5f,8.5f),new Vector2(-25.0f,8.5f),2.5f);
            AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Barracks arrival rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-47,10.35f,0),"Ferry west rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-17,12.35f,0),"Ferry east rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-15.5f,2.35f,0),"Cistern east bank rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(19,20.35f,0),"Sluice gantry rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(5.3f,29.35f,0),"Lookout loft rest",true,beacon,font,outline);
            var control=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(24.5f,22.35f,0),"Barracks sluice chain","RUINED BATTLEMENTS SLUICE",GarrisonCisternProgress.SluicePassage,MillhandPullSwitch.AbilityItemName);control.lockedText="Millhand required at the old chain.";control.readyText="E / north: release the sluice passage.";control.doneText="Shortcut open both ways.";
            CreateLabel(root.transform,"Barracks arrival sign",new Vector3(-77.6f,7.8f,0),"<color=#F6D68E><b>FLOODED BARRACKS</b></color>\n<size=76%>Take the dry gantry or dive beneath the ferry.</size>",font,outline,4.1f,15);
            CreateLabel(root.transform,"Cistern dive hint",new Vector3(-58.5f,4.3f,0),"<color=#B8F3E9>CISTERN</color>\n<size=76%>Swim down for the old payroll. Rise over the first baffle, dive beneath the grate.</size>",font,outline,3.15f,10);
            CreateLabel(root.transform,"Ferry sign",new Vector3(-47.5f,15.3f,0),"<color=#D4E7DE>BARRACKS FERRY</color>\n<size=76%>Wait for the deck.</size>",font,outline,3.1f,10);
            CreateLabel(root.transform,"East bank sign",new Vector3(-16,7.4f,0),"<color=#D4E7DE>LOWER CLIMB</color>\n<size=76%>The sluice is at the upper east ridge.</size>",font,outline,3.1f,10);
            CreateLabel(root.transform,"Lookout cache sign",new Vector3(4,33.1f,0),"<color=#D4E7DE>ABANDONED LOOKOUT</color>\n<size=76%>The old watchman's reserve.</size>",font,outline,3.1f,10);
            CreateRailEncounter(root.transform,beetle,"Barracks rubble beetle",new Vector3(-74,4.25f,0),new Vector3(-74,4.4f,0),new Vector2(7,5),1,1.4f);CreateRailEncounter(root.transform,warrior,"West barracks raider",new Vector3(-66,6.25f,0),new Vector3(-66,6.4f,0),new Vector2(7,5),1,1.3f);CreateRailEncounter(root.transform,thrower,"Cistern gantry lookout",new Vector3(-58,8.25f,0),new Vector3(-58,8.4f,0),new Vector2(7,5),2,1.0f);
            CreateCisternSkater(root.transform,skater,coin,"West Cistern Skater",new Vector3(-50,1.9f,0),new Vector3(-50,1.0f,0),new Vector2(12,9),4.8f);CreateCisternSkater(root.transform,skater,coin,"East Cistern Skater",new Vector3(-25.8f,1.9f,0),new Vector3(-25.8f,1.0f,0),new Vector2(11,9),4.6f);
            CreateRailEncounter(root.transform,flyer,"Ferry flight scout",new Vector3(-35,14.1f,0),new Vector3(-35,10.7f,0),new Vector2(15,9),2,2.0f);CreateRailEncounter(root.transform,crow,"Lower storehouse crow",new Vector3(-14,4.25f,0),new Vector3(-14,4.3f,0),new Vector2(7,5),1,1.3f);CreateRailEncounter(root.transform,thrower,"East stair lookout",new Vector3(1,8.25f,0),new Vector3(1,8.4f,0),new Vector2(7,5),2,1.0f);CreateRailEncounter(root.transform,warrior,"Upper walkway raider",new Vector3(10,18.25f,0),new Vector3(10,18.4f,0),new Vector2(7,5),1,1.4f);CreateRailEncounter(root.transform,flyer,"Loft scout",new Vector3(13,30,0),new Vector3(13,27.7f,0),new Vector2(9,7),2,1.9f);
            ArchiveCache(root.transform,coin,"Submerged payroll cache","garrison-cistern-payroll",new Vector3(-48.5f,-3.7f,0),26);ArchiveCache(root.transform,coin,"Watchman's reserve","garrison-cistern-loft-cache",new Vector3(4,29.74f,0),28);ArchiveCache(root.transform,coin,"Sluice passage cache","garrison-cistern-exit-cache",new Vector3(27.6f,22.74f,0),22);
            foreach(var pos in new[]{new Vector3(-78,4.3f,0),new Vector3(-47,12.3f,0),new Vector3(-17,14.3f,0),new Vector3(-15.5f,4.3f,0),new Vector3(24,24.3f,0),new Vector3(5,31,0)})CreateWarmLight(root.transform,pos,"Barracks lantern");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();Debug.Log("FLOODED BARRACKS AUTHORED: irregular cistern, deep swimming, ten local encounters, real ferry, lower ascent and earned sluice shortcut.");
    }
    [MenuItem("Tools/Scene Map/Polish Flooded Barracks Clearances")]
    private static void PolishFloodedBarracksClearances()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/GarrisonFloodedBarracks.unity",OpenSceneMode.Single);
        var roots=scene.GetRootGameObjects();var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var root=roots.Single(g=>g.name=="Garrison - Flooded Barracks");
        // A full body-width of head clearance on either side of this 3-unit jump.
        Undo.RegisterCompleteObjectUndo(ground,"Open lower ascent jump clearance");ground.SetTile(new Vector3Int(21,18,0),null);ground.SetTile(new Vector3Int(24,15,0),null);RefreshSyrupCollision(ground);
        var water=root.transform.Find("Deep barracks cistern").GetComponent<SpriteRenderer>();Undo.RecordObject(water,"Subtle cistern water tint");water.color=new Color(.12f,.46f,.55f,.26f);StyleBarracksWaterSurface(root.transform,water);
        EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("FLOODED BARRACKS POLISHED: fair ascent head clearance and subtle readable water rim.");
    }
    private static void StyleBarracksWaterSurface(Transform root,SpriteRenderer source)
    {
        if(root.Find("Cistern water surface rim")!=null)return;
        var line=NewObject("Cistern water surface rim",root,new Vector3(-38,1.4f,0));var sr=Undo.AddComponent<SpriteRenderer>(line);sr.sprite=source.sprite;sr.sharedMaterial=source.sharedMaterial;sr.sortingLayerName=source.sortingLayerName;sr.sortingOrder=source.sortingOrder+1;sr.color=new Color(.52f,.86f,.91f,.72f);line.transform.localScale=new Vector3(38/source.sprite.bounds.size.x,.09f/source.sprite.bounds.size.y,1);
    }
    private static void CreateCisternSkater(Transform parent,Sprite sprite,GameObject coin,string name,Vector3 spawn,Vector3 zone,Vector2 size,float range)
    {
        var o=NewObject(name,parent,spawn);o.layer=LayerMask.NameToLayer("NPCs");var rb=Undo.AddComponent<Rigidbody2D>(o);rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0;var hit=Undo.AddComponent<BoxCollider2D>(o);hit.isTrigger=true;hit.size=new Vector2(2.2f,1.25f);
        var art=NewObject("Original Cistern Skater art",o.transform,spawn);var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=sprite;sr.sortingLayerName="NPCs";sr.sortingOrder=1;art.transform.localScale=Vector3.one*(1.3f/sprite.bounds.size.y);
        var enemy=Undo.AddComponent<GarrisonCisternSkater>(o);enemy.hp=2;enemy.patrolHalfWidth=range;enemy.coinPrefab=coin;enemy.coinDropCount=1;SetDormant(o);CreateZone(parent,name+" approach",zone,size,o);
    }
    [MenuItem("Tools/Scene Map/Author Yeast Starter Vault")]
    private static void AuthorYeastStarterVault()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string room="YeastStarterVault",hollows="YeastSporeHollows",garrison="CastleGarrisonBattlements",vistaPath="Assets/Art/YeastStarterVaultBackdrop.png",keeperPath="Assets/Art/SourdoughKeeper.png";string P(string n)=>"Assets/Scenes/"+n+".unity";
        foreach(string artPath in new[]{vistaPath,keeperPath})
        {
            var ti=AssetImporter.GetAtPath(artPath) as TextureImporter;if(ti==null){Debug.LogError("Missing original Starter Vault art "+artPath);return;}
            ti.textureType=TextureImporterType.Sprite;ti.spriteImportMode=SpriteImportMode.Single;ti.spritePixelsPerUnit=100;ti.filterMode=FilterMode.Point;ti.textureCompression=TextureImporterCompression.Uncompressed;ti.mipmapEnabled=false;ti.alphaIsTransparency=artPath==keeperPath;ti.SaveAndReimport();
        }
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>(vistaPath);var keeperArt=AssetDatabase.LoadAssetAtPath<Sprite>(keeperPath);var mite=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/YeastBellowsMite.png").OfType<Sprite>().FirstOrDefault();var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");var beetle=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Beetle 1.prefab");var crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");var flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||keeperArt==null||mite==null||beacon==null||portal==null||rest==null||coin==null||beetle==null||crow==null||thrower==null||flyer==null||font==null||outline==null){Debug.LogError("Starter Vault assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(hollows),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Yeast - Spore Hollows");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(-15.7f,26.55f,0),new Vector3(-13.65f,25.8f,0),room,hollows+"to"+room,room+"to"+hollows,false);
            CreateLabel(root.transform,"Starter Vault sign",new Vector3(-15.7f,30.4f,0),"<color=#D4E7DE>STARTER VAULT</color>\n<size=76%>The source of the old culture.</size>",font,outline,3.1f,10);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene(P(garrison),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(g=>g.name=="Garrison Battlements");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(4.4f,15.55f,0),new Vector3(1.2f,14.8f,0),room,garrison+"to"+room,room+"to"+garrison,false);SetRegionDoorRequirement(root,room,SourdoughKeeper.PassageItem);
            CreateLabel(root.transform,"Ancient cellar passage",new Vector3(4.1f,19.2f,0),"<color=#D4E7DE>OLD CELLAR</color>\n<size=75%>Open from the Starter Vault.</size>",font,outline,2.7f,8);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        string path=P(room);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        if(!roots.Any(g=>g.name=="Yeast - Starter Vault"))
        {
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));var tile=ground.GetSprite(new Vector3Int(-64,0,0));Undo.DestroyObjectImmediate(old);RebuildFlatChapterTerrain(ground,bounds,floor,wall,32);root=NewObject("Yeast - Starter Vault",null,Vector3.zero);
            for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,32,39);for(int y=13;y<=39;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
            // The warm cellar's approach rises across broken starter crocks; the lower path is also playable.
            RailLedge(ground,floor,-77,-71,2);RailLedge(ground,floor,-69,-63,4);RailLedge(ground,floor,-61,-55,6);RailLedge(ground,floor,-53,-47,8);
            RailLedge(ground,floor,-67,-63,1);RailLedge(ground,floor,-58,-53,2);
            // The broad central floor is the keeper's pulse arena. No ledges inside the danger zone.
            RailLedge(ground,floor,-5,1,2);RailLedge(ground,floor,3,9,4);RailLedge(ground,floor,11,17,6);RailLedge(ground,floor,20,25,8);RailLedge(ground,floor,27,31,10);
            // Optional return climb through quiet high crocks, with the old cellar gate at the far end.
            RailLedge(ground,floor,11,16,24);RailLedge(ground,floor,3,9,26);RailLedge(ground,floor,-5,1,28);RailLedge(ground,floor,-13,-7,30);RailLedge(ground,floor,-21,-15,28);RailLedge(ground,floor,-29,-23,26);RailLedge(ground,floor,-37,-31,24);RailLedge(ground,floor,-45,-39,22);RailLedge(ground,floor,-53,-47,20);RailLedge(ground,floor,-61,-55,18);RailLedge(ground,floor,-69,-63,14);RailLedge(ground,floor,-77,-71,10);
            RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Starter Vault camera confiner");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,40,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,40,0))});
            CreateYeastVista(root.transform,vista,new Vector3(-57,18.5f,0),60,43,false);CreateYeastVista(root.transform,vista,new Vector3(3,18.5f,0),60,43,true);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),hollows,room+"to"+hollows,hollows+"to"+room,false);
            AddFreightDoor(root.transform,portal,new Vector3(29.5f,13.55f,0),new Vector3(28.1f,12.8f,0),garrison,room+"to"+garrison,garrison+"to"+room,false);SetRegionDoorRequirement(root,garrison,SourdoughKeeper.PassageItem);
            NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Ancient crock hoist",new Vector2(18.65f,10.5f),new Vector2(18.65f,24.5f),2.2f);
            AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Vault entry rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-46.1f,2.35f,0),"Keeper approach rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-5.8f,2.35f,0),"Cellar exit rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(24.4f,10.35f,0),"Hoist landing rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-18,30.35f,0),"Culture high shelf rest",true,beacon,font,outline);
            CreateLabel(root.transform,"Vault arrival",new Vector3(-77.7f,7.8f,0),"<color=#F6D68E><b>STARTER VAULT</b></color>\n<size=76%>The oldest culture still breathes.</size>",font,outline,4.2f,15);
            CreateLabel(root.transform,"Keeper warning",new Vector3(-46.0f,7.5f,0),"<color=#F6C07B>THE KEEPER</color>\n<size=76%>Jump over each rolling pulse. Strike its resting core.</size>",font,outline,3.2f,12);
            CreateLabel(root.transform,"Crock hoist sign",new Vector3(22,15.6f,0),"<color=#D4E7DE>CROCK HOIST</color>\n<size=76%>The high shelf circles to the entrance.</size>",font,outline,3.1f,11);
            CreateLabel(root.transform,"Garrison cellar sign",new Vector3(29.2f,18.6f,0),"<color=#D4E7DE>OLD GARRISON CELLAR</color>\n<size=76%>The Keeper guards this passage.</size>",font,outline,2.9f,9);
            var left=CreateArchiveGate(root.transform,tile,-44);left.name="Keeper west shutter";var right=CreateArchiveGate(root.transform,tile,-8);right.name="Keeper east shutter";
            var boss=NewObject("Sourdough Keeper",root.transform,new Vector3(-26,3.55f,0));boss.layer=LayerMask.NameToLayer("NPCs");var rb=Undo.AddComponent<Rigidbody2D>(boss);rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0;var body=Undo.AddComponent<BoxCollider2D>(boss);body.isTrigger=true;body.size=new Vector2(6.2f,4.8f);
            var art=NewObject("Original Sourdough Keeper art",boss.transform,boss.transform.position);var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=keeperArt;sr.sortingLayerName="NPCs";sr.sortingOrder=1;art.transform.localScale=Vector3.one*(5.1f/keeperArt.bounds.size.y);
            var fight=Undo.AddComponent<SourdoughKeeper>(boss);fight.hp=8;fight.contactDamage=0;fight.arenaGates=new[]{left,right};fight.coinPrefab=coin;fight.coinDropCount=10;
            CreateBellowsMite(root.transform,mite,coin,"Vault entry mite",new Vector3(-74,3.85f,0),new Vector3(-74,4.7f,0),new Vector2(7,6),2.0f);
            CreateRailEncounter(root.transform,beetle,"Broken crock beetle",new Vector3(-66,6.25f,0),new Vector3(-66,6.4f,0),new Vector2(7,5),1,1.4f);CreateRailEncounter(root.transform,thrower,"Upper crock lookout",new Vector3(-58,8.25f,0),new Vector3(-58,8.4f,0),new Vector2(7,5),2,1.0f);
            CreateRailEncounter(root.transform,crow,"Lower cellar prowler",new Vector3(-60,1.25f,0),new Vector3(-60,2.15f,0),new Vector2(8,4),1,1.5f);CreateBellowsMite(root.transform,mite,coin,"Upper crock mite",new Vector3(-49,9.85f,0),new Vector3(-49,10.7f,0),new Vector2(7,5),2.0f);
            CreateBellowsMite(root.transform,mite,coin,"East shelf mite",new Vector3(-2,3.85f,0),new Vector3(-2,4.7f,0),new Vector2(7,5),2.0f);CreateRailEncounter(root.transform,thrower,"Crock hoist lookout",new Vector3(7,6.25f,0),new Vector3(7,6.4f,0),new Vector2(7,5),2,1.0f);CreateRailEncounter(root.transform,flyer,"Upper hoist scout",new Vector3(15,11.3f,0),new Vector3(15,8.7f,0),new Vector2(8,7),2,1.9f);
            CreateBellowsMite(root.transform,mite,coin,"Ancient high mite",new Vector3(-10,31.85f,0),new Vector3(-10,32.7f,0),new Vector2(7,5),2.2f);
            ArchiveCache(root.transform,coin,"Upper crock cache","yeast-vault-crock-cache",new Vector3(-51,10.74f,0),18);ArchiveCache(root.transform,coin,"Cellar passage cache","yeast-vault-passage-cache",new Vector3(28.5f,12.74f,0),30);ArchiveCache(root.transform,coin,"Ancient culture shelf cache","yeast-vault-high-cache",new Vector3(-17,30.74f,0),28);
            foreach(var pos in new[]{new Vector3(-78,4.3f,0),new Vector3(-46,4.3f,0),new Vector3(-26,7,0),new Vector3(-6,4.3f,0),new Vector3(24,12.3f,0),new Vector3(-18,32,0)})CreateWarmLight(root.transform,pos,"Vault cellar lamp");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();Debug.Log("STARTER VAULT AUTHORED: 120x43, original Sourdough Keeper, nine approach and return encounters, high hoist loop and earned Garrison passage.");
    }
    [MenuItem("Tools/Scene Map/Author Yeast Spore Hollows")]
    private static void AuthorYeastSporeHollows()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string room="YeastSporeHollows",proof="YeastProofingGalleries",oven="YeastRestOven",artPath="Assets/Art/YeastSporeHollowsBackdrop.png",mitePath="Assets/Art/YeastBellowsMite.png";string P(string n)=>"Assets/Scenes/"+n+".unity";
        var vi=AssetImporter.GetAtPath(artPath) as TextureImporter;var mi=AssetImporter.GetAtPath(mitePath) as TextureImporter;if(vi==null||mi==null){Debug.LogError("Original hollows art missing.");return;}
        vi.textureType=TextureImporterType.Sprite;vi.spriteImportMode=SpriteImportMode.Single;vi.spritePixelsPerUnit=100;vi.filterMode=FilterMode.Point;vi.textureCompression=TextureImporterCompression.Uncompressed;vi.mipmapEnabled=false;vi.SaveAndReimport();
        mi.textureType=TextureImporterType.Sprite;mi.spriteImportMode=SpriteImportMode.Multiple;mi.spritePixelsPerUnit=100;mi.filterMode=FilterMode.Point;mi.textureCompression=TextureImporterCompression.Uncompressed;mi.mipmapEnabled=false;mi.alphaIsTransparency=true;mi.SaveAndReimport();mi=AssetImporter.GetAtPath(mitePath) as TextureImporter;
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(mi);provider.InitSpriteEditorDataProvider();var oldRect=provider.GetSpriteRects().FirstOrDefault(x=>x.name=="BellowsMite");var slice=new SpriteRect{name="BellowsMite",rect=new Rect(120,274,1027,648),alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=oldRect!=null?oldRect.spriteID:GUID.Generate()};provider.SetSpriteRects(new[]{slice});provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(new[]{new SpriteNameFileIdPair(slice.name,slice.spriteID)});provider.Apply();mi.SaveAndReimport();
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>(artPath);var mite=AssetDatabase.LoadAllAssetsAtPath(mitePath).OfType<Sprite>().SingleOrDefault(s=>s.name=="BellowsMite");var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");var chest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/TreasureChest.prefab");var beetle=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Beetle 1.prefab");var crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");var flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");var slime=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Syrup Slime.prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");if(vista==null||mite==null||winch==null||beacon==null||portal==null||rest==null||coin==null||chest==null||beetle==null||crow==null||thrower==null||flyer==null||slime==null||font==null||outline==null){Debug.LogError("Spore Hollows assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(proof),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Yeast - Proofing Galleries");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(-24.5f,11.55f,0),new Vector3(-26.0f,10.8f,0),room,proof+"to"+room,room+"to"+proof,false);CreateLabel(root.transform,"Spore Hollows branch sign",new Vector3(-24.5f,15.25f,0),"<color=#D4E7DE>SPORE HOLLOWS</color>\n<size=76%>Explore the lower ventilation branch.</size>",font,outline,3.1f,10);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene(P(oven),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(g=>g.name=="Yeast - Rest Oven");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(-65.8f,3.55f,0),new Vector3(-63.7f,2.8f,0),room,oven+"to"+room,room+"to"+oven,false);SetRegionDoorRequirement(root,room,YeastSporeHollowsProgress.VentPermit);CreateLabel(root.transform,"Spore ventilation shortcut sign",new Vector3(-65.8f,7.4f,0),"<color=#D4E7DE>VENTILATION SHORTCUT</color>\n<size=76%>Open it from Spore Hollows.</size>",font,outline,2.9f,9);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        string path=P(room);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();if(!roots.Any(g=>g.name=="Yeast - Spore Hollows"))
        {
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));var tile=ground.GetSprite(new Vector3Int(-64,0,0));Undo.DestroyObjectImmediate(old);RebuildFlatChapterTerrain(ground,bounds,floor,wall,32);root=NewObject("Yeast - Spore Hollows",null,Vector3.zero);
            for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,32,41);for(int y=13;y<=41;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
            // Main route crosses the deep basin on a moving fermentation raft, then rises toward the vent.
            RailLedge(ground,floor,-77,-71,2);RailLedge(ground,floor,-69,-63,4);RailLedge(ground,floor,-61,-55,6);RailLedge(ground,floor,-52,-42,8);RailLedge(ground,floor,-19,-12,10);RailLedge(ground,floor,-6,2,12);RailLedge(ground,floor,5,11,14);RailLedge(ground,floor,14,20,16);RailLedge(ground,floor,24,31,18);
            // Lower cavern is genuinely recoverable, not a kill pit. Deliberate floor depression and alternate ascent from either side.
            for(int x=-40;x<=-20;x++)ground.SetTile(new Vector3Int(x,0,0),null);RailLedge(ground,floor,-40,-20,-3);for(int y=-3;y<=0;y++){ground.SetTile(new Vector3Int(-41,y,0),wall);ground.SetTile(new Vector3Int(-19,y,0),wall);}RailLedge(ground,floor,-40,-37,-1);RailLedge(ground,floor,-23,-20,-1);
            RailLedge(ground,floor,-57,-50,2);RailLedge(ground,floor,-48,-42,4);RailLedge(ground,floor,-18,-12,2);RailLedge(ground,floor,-10,-5,4);RailLedge(ground,floor,-2,4,6);RailLedge(ground,floor,7,13,8);RailLedge(ground,floor,16,22,10);RailLedge(ground,floor,25,31,12);RailLedge(ground,floor,21,23,15);
            // Vertical side lift and westward high shelves reward exploration with a permanent heart, then descend toward arrival.
            RailLedge(ground,floor,-17,-11,23);RailLedge(ground,floor,-25,-19,25);RailLedge(ground,floor,-33,-27,27);RailLedge(ground,floor,-41,-35,29);RailLedge(ground,floor,-49,-43,27);RailLedge(ground,floor,-60,-54,21);RailLedge(ground,floor,-68,-62,17);RailLedge(ground,floor,-76,-70,13);
            RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Spore Hollows camera confiner");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,42,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,42,0))});
            CreateYeastVista(root.transform,vista,new Vector3(-57,18.5f,0),60,47,false);CreateYeastVista(root.transform,vista,new Vector3(3,18.5f,0),60,47,true);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),proof,room+"to"+proof,proof+"to"+room,false);AddFreightDoor(root.transform,portal,new Vector3(29,21.55f,0),new Vector3(26.9f,20.8f,0),oven,room+"to"+oven,oven+"to"+room,false);SetRegionDoorRequirement(root,oven,YeastSporeHollowsProgress.VentPermit);
            NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Fermentation raft",new Vector2(-38.5f,8.5f),new Vector2(-22.5f,8.5f),2.4f);NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"High spore float",new Vector2(-8.5f,10.5f),new Vector2(-8.5f,23.5f),2.2f);
            AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Hollows entrance rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-44,10.35f,0),"Raft approach rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-15.5f,12.35f,0),"Float junction rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-31,29.35f,0),"High spore shelf rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(18.2f,18.35f,0),"Vent ridge rest",true,beacon,font,outline);
            var vent=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(24,20.35f,0),"Old ventilation wheel","REST OVEN VENT",YeastSporeHollowsProgress.VentPermit,MillhandPullSwitch.AbilityItemName);vent.lockedText="Millhand required to turn the stiff wheel.";vent.readyText="E / north: open the old return vent.";vent.doneText="Shortcut open both ways.";
            CreateLabel(root.transform,"Hollows arrival sign",new Vector3(-77.7f,7.8f,0),"<color=#F6D68E><b>SPORE HOLLOWS</b></color>\n<size=76%>Listen for the mites' breath. Take the raft or the deep basin.</size>",font,outline,4.2f,15);CreateLabel(root.transform,"Raft hint",new Vector3(-45,15.3f,0),"<color=#D4E7DE>FERMENTATION RAFT</color>\n<size=76%>Jump aboard when it reaches this bank.</size>",font,outline,3.3f,11);CreateLabel(root.transform,"High float hint",new Vector3(-15.5f,17.0f,0),"<color=#D4E7DE>HIGH SPORE FLOAT</color>\n<size=76%>Old caches lie on the western shelf.</size>",font,outline,3.3f,11);CreateLabel(root.transform,"Basin hint",new Vector3(-29,-.1f,0),"<color=#D4E7DE>DEEP BASIN — RECOVERABLE</color>",font,outline,3.1f,11);
            CreateBellowsMite(root.transform,mite,coin,"Entry Bellows Mite",new Vector3(-74,3.85f,0),new Vector3(-74,4.7f,0),new Vector2(7,6),2.0f);CreateRailEncounter(root.transform,beetle,"Crumbled shelf beetle",new Vector3(-66,6.25f,0),new Vector3(-66,6.4f,0),new Vector2(7,5),1,1.4f);CreateRailEncounter(root.transform,thrower,"Abandoned rack lookout",new Vector3(-58,8.25f,0),new Vector3(-58,8.4f,0),new Vector2(7,5),2,1.0f);CreateBellowsMite(root.transform,mite,coin,"Raft bank Bellows Mite",new Vector3(-48,9.85f,0),new Vector3(-48,10.7f,0),new Vector2(10,6),3.0f);
            CreateRailEncounter(root.transform,crow,"Basin drifting crawler",new Vector3(-29,-.75f,0),new Vector3(-29,-.25f,0),new Vector2(9,6),2,1.6f);CreateBellowsMite(root.transform,mite,coin,"Lower Bellows Mite",new Vector3(-8,5.85f,0),new Vector3(-8,6.7f,0),new Vector2(8,5),1.8f);CreateBellowsMite(root.transform,mite,coin,"High Bellows Mite",new Vector3(-30,28.85f,0),new Vector3(-30,29.7f,0),new Vector2(8,5),2.0f);CreateRailEncounter(root.transform,flyer,"Spore ridge scout",new Vector3(8,19.5f,0),new Vector3(8,16.5f,0),new Vector2(8,7),2,1.9f);CreateRailEncounter(root.transform,slime,"Vent ridge crawler",new Vector3(17,18.25f,0),new Vector3(17,18.4f,0),new Vector2(7,5),1,1.4f);
            ArchiveCache(root.transform,coin,"Deep basin cache","yeast-hollows-basin-cache",new Vector3(-30,-.26f,0),18);ArchiveCache(root.transform,coin,"High west shelf cache","yeast-hollows-west-cache",new Vector3(-45,29.74f,0),25);ArchiveCache(root.transform,coin,"Vent ridge cache","yeast-hollows-vent-cache",new Vector3(27.5f,20.74f,0),20);
            var heart=InstantiatePrefab(chest,root.transform,new Vector3(-38.2f,30.93f,0));PrefabUtility.UnpackPrefabInstance(heart,PrefabUnpackMode.OutermostRoot,InteractionMode.UserAction);heart.name="High spore permanent heart";var dash=heart.GetComponent<DashPickup>();if(dash!=null)Undo.DestroyObjectImmediate(dash);var pickup=Undo.AddComponent<MaxHealthPickup>(heart);var hs=new SerializedObject(pickup);hs.FindProperty("persistentPickupId").stringValue="yeast-hollows-heart-01";hs.ApplyModifiedProperties();CreateLabel(root.transform,"High heart sign",new Vector3(-38.2f,35.0f,0),"<color=#A7FAE3>HIDDEN PROOFING REWARD</color>\n<size=76%>A permanent heart.</size>",font,outline,3.1f,10);
            foreach(var pos in new[]{new Vector3(-78,4.3f,0),new Vector3(-44,12.3f,0),new Vector3(-15.5f,14.3f,0),new Vector3(-38,33,0),new Vector3(24,23,0)})CreateWarmLight(root.transform,pos,"Hollows spore lamp");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();Debug.Log("SPORE HOLLOWS AUTHORED: 120x47 basin, raft, high float, heart shelf and nine encounter zones including four Bellows Mites, earned oven shortcut.");
    }
    private static void CreateBellowsMite(Transform parent,Sprite sprite,GameObject coin,string name,Vector3 spawn,Vector3 zone,Vector2 size,float range)
    {
        var o=NewObject(name,parent,spawn);o.layer=LayerMask.NameToLayer("NPCs");var rb=Undo.AddComponent<Rigidbody2D>(o);rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0;var hit=Undo.AddComponent<BoxCollider2D>(o);hit.isTrigger=true;hit.size=new Vector2(2.1f,1.55f);
        var art=NewObject("Original Bellows Mite body",o.transform,spawn);var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=sprite;sr.sortingLayerName="NPCs";sr.sortingOrder=1;art.transform.localScale=Vector3.one*(1.7f/sprite.bounds.size.y);
        var enemy=Undo.AddComponent<YeastBellowsMite>(o);enemy.hp=2;enemy.patrolHalfWidth=range;enemy.coinPrefab=coin;enemy.coinDropCount=1;SetDormant(o);CreateZone(parent,name+" approach",zone,size,o);
    }
    [MenuItem("Tools/Scene Map/Author Yeast Proofing Galleries")]
    private static void AuthorYeastProofingGalleries()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/YeastProofingGalleries.unity", restPath="Assets/Scenes/YeastRestOven.unity";
        Sprite art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/YeastProofingBackdrop.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject beetle=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Beetle 1.prefab");
        GameObject crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");
        GameObject thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        GameObject flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        GameObject rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coins=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(art==null||portal==null||beetle==null||crow==null||thrower==null||flyer==null||rest==null||coins==null||font==null||outline==null)
        {Debug.LogError("Proofing gallery assets missing.");return;}
        foreach(string target in new[]{path,restPath})
        {
            bool safe=target==restPath;string roomName=safe?"Yeast - Rest Oven":"Yeast - Proofing Galleries";
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(target)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",target))return;
            Scene scene=EditorSceneManager.OpenScene(target,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
            if(roots.Any(x=>x.name==roomName))continue;
            GameObject source=roots.SingleOrDefault(x=>x.name=="Sky Archive");
            Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
            PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-87,3,0));
            Sprite tile=ground?.GetSprite(new Vector3Int(-64,0,0));
            if(source==null||ground==null||bounds==null||floor==null||wall==null||tile==null)return;
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author "+roomName);
            Undo.DestroyObjectImmediate(source);GameObject root=NewObject(roomName,null,Vector3.zero);
            int right=safe?-55:-8;
            RebuildFlatChapterTerrain(ground,bounds,floor,wall,right);
            if(safe)
            {
                CreateYeastVista(root.transform,art,new Vector3(-71,5,0),34,23,false);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),
                    "YeastProofingGalleries","YeastRestOventoYeastProofingGalleries","YeastProofingGalleriestoYeastRestOven",false);
                AddProofingBeacon(root.transform,rest,new Vector3(-70,2.35f,0),"Rest oven beacon");
                CreateLabel(root.transform,"Rest Oven title",new Vector3(-74.5f,7.2f,0),"<color=#F3C77A><b>REST OVEN</b></color>\n<size=80%>The vent is warm; no enemies wait here.</size>",font,outline,4.5f,14);
                CreateWarmLight(root.transform,new Vector3(-70,4.5f,0),"Oven lamp");
                GameObject cache=InstantiatePrefab(coins,root.transform,new Vector3(-61,2.25f,0));ConfigureRegionCoin(cache,"yeast-rest-oven-cache",12);cache.name="Rest oven cache";
            }
            else
            {
                for(int x=-63;x<=right;x++)ground.SetTile(new Vector3Int(x,12,0),null);
                for(int y=13;y<=36;y++){ground.SetTile(new Vector3Int(-63,y,0),wall);ground.SetTile(new Vector3Int(right,y,0),wall);}
                RailLedge(ground,floor,-63,right,36);
                // Horizontal arrival, tall breathing chamber, two rising floats and branching mid-level terraces.
                RailLedge(ground,floor,-73,-68,2);RailLedge(ground,floor,-65,-60,4);
                RailLedge(ground,floor,-51,-43,15);RailLedge(ground,floor,-40,-34,17);
                RailLedge(ground,floor,-31,-25,19);RailLedge(ground,floor,-16,-9,29);
                // Lower exploratory loop and recovery ledges under the second float.
                RailLedge(ground,floor,-51,-46,2);RailLedge(ground,floor,-43,-38,4);
                RailLedge(ground,floor,-35,-30,6);RailLedge(ground,floor,-27,-22,8);
                RailLedge(ground,floor,-18,-13,10);RailLedge(ground,floor,-13,-9,12);
                // An optional branch to the west from the middle gallery, away from moving lifts.
                RailLedge(ground,floor,-38,-35,21);RailLedge(ground,floor,-44,-41,23);
                RefreshSyrupCollision(ground);
                Undo.RecordObject(bounds,"Fit L-shaped proofing confiner");
                bounds.pathCount=1;bounds.SetPath(0,new[]{
                    (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-3,0)),
                    (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-7,-3,0)),
                    (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-7,37,0)),
                    (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-63,37,0)),
                    (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-63,13,0)),
                    (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,13,0))});
                CreateYeastVista(root.transform,art,new Vector3(-74,7,0),26,26,false);
                CreateYeastVista(root.transform,art,new Vector3(-49,17,0),28,42,true);
                CreateYeastVista(root.transform,art,new Vector3(-21,17,0),28,42,false);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),
                    "SyrupworksServiceTunnel","YeastProofingGalleriestoSyrupworksServiceTunnel","SyrupworksServiceTunneltoYeastProofingGalleries",false);
                AddFreightDoor(root.transform,portal,new Vector3(-12.8f,32.55f,0),new Vector3(-14.7f,31.8f,0),
                    "YeastRestOven","YeastProofingGalleriestoYeastRestOven","YeastRestOventoYeastProofingGalleries",false);
                CreateProofingFloat(root.transform,tile,ground.gameObject.layer,"Lower fermentation float",-55.5f,5.5f,15.5f);
                CreateProofingFloat(root.transform,tile,ground.gameObject.layer,"Upper fermentation float",-20.4f,19.5f,29.5f);
                AddProofingBeacon(root.transform,rest,new Vector3(-77,2.35f,0),"Proofing entrance beacon");
                AddProofingBeacon(root.transform,rest,new Vector3(-46.5f,17.35f,0),"Middle gallery beacon");
                CreateLabel(root.transform,"Yeast title",new Vector3(-76.5f,7.5f,0),"<color=#F3C77A><b>YEAST WARRENS</b></color>\n<size=80%>The proofing galleries rise through living dough.</size>",font,outline,4.5f,15);
                CreateLabel(root.transform,"Float one hint",new Vector3(-61.3f,8.6f,0),"<color=#D4E7DE>FERMENTATION FLOAT</color>\n<size=78%>Wait for it to descend, then jump aboard.</size>",font,outline,3.7f,11);
                CreateLabel(root.transform,"Middle Gallery",new Vector3(-46.5f,21,0),"<color=#F3C77A>MIDDLE GALLERY</color>",font,outline,3.8f,12);
                CreateLabel(root.transform,"Optional shelf",new Vector3(-42.5f,28.2f,0),"<color=#D4E7DE>OLD PROOFING SHELF</color>",font,outline,3.4f,10);
                CreateLabel(root.transform,"Second float hint",new Vector3(-29.3f,23.7f,0),"<color=#D4E7DE>UPPER FLOAT</color>",font,outline,3.7f,9);
                CreateLabel(root.transform,"Rest Oven door",new Vector3(-12.8f,35.5f,0),"<color=#F3C77A>REST OVEN</color>",font,outline,3.6f,9);
                foreach(var p in new[]{new Vector3(-77,4.4f,0),new Vector3(-46.5f,19.3f,0),new Vector3(-42.5f,26.2f,0),new Vector3(-13,33.2f,0)})
                    CreateWarmLight(root.transform,p,"Gallery lantern");
                GameObject high=InstantiatePrefab(coins,root.transform,new Vector3(-42.5f,25.25f,0));high.name="Old proofing shelf cache";ConfigureRegionCoin(high,"yeast-proofing-shelf",18);
                GameObject low=InstantiatePrefab(coins,root.transform,new Vector3(-15.4f,12.25f,0));low.name="Lower branch cache";ConfigureRegionCoin(low,"yeast-proofing-lower",10);
                CreateRailEncounter(root.transform,beetle,"Crumb burrower",new Vector3(-68.5f,4.25f,0),new Vector3(-70,3.8f,0),new Vector2(8,5),1,1.5f);
                CreateRailEncounter(root.transform,crow,"Low spore drifter",new Vector3(-54,6,0),new Vector3(-53,3.3f,0),new Vector2(8,6),2,1.8f);
                CreateRailEncounter(root.transform,thrower,"Gallery patrol",new Vector3(-38,19.25f,0),new Vector3(-39,19,0),new Vector2(8,5),2,1f);
                CreateRailEncounter(root.transform,beetle,"Crust crawler",new Vector3(-31,8.25f,0),new Vector3(-32.5f,7.8f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,crow,"Shelf drifter",new Vector3(-42.5f,27.5f,0),new Vector3(-42.5f,25.5f,0),new Vector2(7,5),2,1.7f);
                CreateRailEncounter(root.transform,flyer,"Upper gall scout",new Vector3(-28,23.5f,0),new Vector3(-29,21.5f,0),new Vector2(9,6),2,2f);
                CreateRailEncounter(root.transform,thrower,"Lower vent skirmisher",new Vector3(-16,12.25f,0),new Vector3(-16.5f,12,0),new Vector2(8,5),2,1f);
            }
            Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        Scene tunnel=EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksServiceTunnel.unity",OpenSceneMode.Single);
        if(!tunnel.GetRootGameObjects().Any(x=>x.name=="Yeast Warrens passage"))
        {
            GameObject root=NewObject("Yeast Warrens passage",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-56.6f,3.55f,0),new Vector3(-59.8f,2.8f,0),
                "YeastProofingGalleries","SyrupworksServiceTunneltoYeastProofingGalleries","YeastProofingGalleriestoSyrupworksServiceTunnel",false);
            var sign=tunnel.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<TextMeshPro>(true)).SingleOrDefault(x=>x.name=="Northern service passage");
            if(sign!=null){Undo.RecordObjects(new UnityEngine.Object[]{sign,sign.transform},"Mark new service road");sign.text="<color=#D4E7DE>YEAST WARRENS</color>\n<size=78%>Continue through the northern service passage.</size>";sign.transform.position=new Vector3(-56.8f,7.3f,0);}
            EditorSceneManager.MarkSceneDirty(tunnel);if(!EditorSceneManager.SaveScene(tunnel))return;
        }
        var build=EditorBuildSettings.scenes.ToList();
        foreach(string target in new[]{path,restPath}){int index=build.FindIndex(x=>x.path==target);if(index<0)build.Add(new EditorBuildSettingsScene(target,true));else build[index].enabled=true;}
        EditorBuildSettings.scenes=build.ToArray();EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Debug.Log("YEAST WARRENS AUTHORED: new organic region, two physical fermentation floats, 14 terrain ledges, seven encounters, two optional caches and Rest Oven.");
    }
    private static void CreateYeastVista(Transform parent,Sprite art,Vector3 pos,float width,float height,bool flip)
    {
        GameObject obj=NewObject("Original proofing chamber vista",parent,pos);var sr=Undo.AddComponent<SpriteRenderer>(obj);sr.sprite=art;
        sr.sortingLayerName="Background";sr.sortingOrder=8;sr.flipX=flip;sr.color=new Color(.69f,.74f,.72f);
        obj.transform.localScale=new Vector3(width/art.bounds.size.x,height/art.bounds.size.y,1);
    }
    private static void CreateProofingFloat(Transform parent,Sprite sprite,int layer,string name,float x,float bottom,float top)
    {
        GameObject obj=NewObject(name,parent,new Vector3(x,bottom,0));obj.layer=layer;
        var sr=Undo.AddComponent<SpriteRenderer>(obj);sr.sprite=sprite;sr.drawMode=SpriteDrawMode.Tiled;sr.size=new Vector2(5,1);
        sr.sortingLayerName="Ground Structure";sr.sortingOrder=1;sr.color=new Color(.95f,.77f,.42f);
        var box=Undo.AddComponent<BoxCollider2D>(obj);box.size=new Vector2(5,1);
        var body=Undo.AddComponent<Rigidbody2D>(obj);body.bodyType=RigidbodyType2D.Kinematic;
        var platform=Undo.AddComponent<MovingPlatform2D>(obj);platform.speed=2f;platform.snapToFirstWaypointOnStart=true;
        platform.waypoint1=NewObject(name+" bottom",parent,new Vector3(x,bottom,0)).transform;
        platform.waypoint2=NewObject(name+" top",parent,new Vector3(x,top,0)).transform;
    }
    private static void AddProofingBeacon(Transform parent,GameObject rest,Vector3 pos,string name)
    {
        GameObject beacon=InstantiatePrefab(rest,parent,pos);beacon.name=name;var settings=new SerializedObject(beacon.GetComponent<Checkpoint>());
        settings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;settings.FindProperty("restoreHealthOnActivate").boolValue=true;settings.ApplyModifiedProperties();
    }

    [MenuItem("Tools/Room Design/Expand Syrupworks Intake")]
    private static void ExpandSyrupworksIntake()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Sprite art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SyrupworksBackdrop.png");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        GameObject thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        GameObject flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        GameObject crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");
        GameObject checkpoint=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(art==null||warrior==null||thrower==null||flyer==null||crow==null||checkpoint==null||coin==null||font==null||outline==null)return;
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/Castle7.unity",OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        GameObject root=roots.SingleOrDefault(x=>x.name=="Syrupworks Intake");
        Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        GameObject originalWater=roots.SingleOrDefault(x=>x.name=="Swimmable Water");
        var waterSprite=originalWater?.GetComponent<SpriteRenderer>();
        TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-17,3,0));
        Sprite tile=ground?.GetSprite(new Vector3Int(-64,0,0));
        if(root==null||ground==null||bounds==null||waterSprite==null||floor==null||wall==null||tile==null)return;
        if(root.transform.Find("Expanded Intake Filter Annex")!=null){Debug.Log("Intake already expanded.");return;}
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Expand intake filter annex");
        GameObject annex=NewObject("Expanded Intake Filter Annex",root.transform,Vector3.zero);
        // Preserve all original swim-lesson terrain, entry and both shortcut doors.
        Undo.RegisterCompleteObjectUndo(ground,"Extend the intake east");
        BoundsInt old=ground.cellBounds;
        for(int x=-17;x<=Mathf.Max(30,old.xMax);x++)for(int y=old.yMin;y<=Mathf.Max(22,old.yMax);y++)ground.SetTile(new Vector3Int(x,y,0),null);
        RailLedge(ground,floor,-17,-2,0);RailLedge(ground,floor,13,30,0);
        RailLedge(ground,floor,-1,12,-5);RailLedge(ground,floor,-17,30,22);
        for(int y=-5;y<=0;y++){ground.SetTile(new Vector3Int(-2,y,0),wall);ground.SetTile(new Vector3Int(13,y,0),wall);}
        for(int y=1;y<=22;y++)ground.SetTile(new Vector3Int(30,y,0),wall);
        for(int y=13;y<=22;y++)ground.SetTile(new Vector3Int(-17,y,0),wall);
        // Filter baffle below the ferry. A swimmer can duck around its top, not through stone.
        for(int x=5;x<=6;x++)for(int y=-4;y<=-3;y++)ground.SetTile(new Vector3Int(x,y,0),wall);
        RailLedge(ground,floor,-14,-10,2);RailLedge(ground,floor,-7,-3,4);
        RailLedge(ground,floor,14,19,6);RailLedge(ground,floor,22,27,8);
        RefreshSyrupCollision(ground);
        Undo.RecordObject(bounds,"Fit L-shaped intake with second basin");
        bounds.pathCount=1;bounds.SetPath(0,new[]{
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-6,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(31,-6,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(31,23,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-17,23,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-17,13,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,13,0))});
        GameObject vista=NewObject("Filter machinery panorama",annex.transform,new Vector3(7,8.5f,0));
        var sr=Undo.AddComponent<SpriteRenderer>(vista);sr.sprite=art;sr.sortingLayerName="Background";sr.sortingOrder=8;sr.color=new Color(.78f,.85f,.81f);
        vista.transform.localScale=new Vector3(48f/art.bounds.size.x,30f/art.bounds.size.y,1);
        GameObject water=NewObject("Second swimmable filter basin",annex.transform,new Vector3(6,-2,0));water.layer=originalWater.layer;
        water.transform.localScale=new Vector3(14,6,1);
        var wr=Undo.AddComponent<SpriteRenderer>(water);wr.sprite=waterSprite.sprite;wr.color=waterSprite.color;wr.sortingLayerName=waterSprite.sortingLayerName;
        wr.sortingOrder=waterSprite.sortingOrder;wr.sharedMaterial=waterSprite.sharedMaterial;
        var trigger=Undo.AddComponent<BoxCollider2D>(water);trigger.size=Vector2.one;trigger.isTrigger=true;
        EnableDeepSwimming(Undo.AddComponent<SwimmableWater>(water));
        GameObject ferry=NewObject("Filter service ferry",annex.transform,new Vector3(1,6.5f,0));ferry.layer=ground.gameObject.layer;
        var ferrySprite=Undo.AddComponent<SpriteRenderer>(ferry);ferrySprite.sprite=tile;ferrySprite.drawMode=SpriteDrawMode.Tiled;
        ferrySprite.size=new Vector2(5,1);ferrySprite.sortingLayerName="Ground Structure";ferrySprite.sortingOrder=1;ferrySprite.color=new Color(.80f,.72f,.48f);
        var box=Undo.AddComponent<BoxCollider2D>(ferry);box.size=new Vector2(5,1);
        var body=Undo.AddComponent<Rigidbody2D>(ferry);body.bodyType=RigidbodyType2D.Kinematic;
        var platform=Undo.AddComponent<MovingPlatform2D>(ferry);platform.speed=2;platform.snapToFirstWaypointOnStart=true;
        platform.waypoint1=NewObject("Ferry west",annex.transform,new Vector3(1,6.5f,0)).transform;
        platform.waypoint2=NewObject("Ferry east",annex.transform,new Vector3(11.5f,6.5f,0)).transform;
        CreateLabel(annex.transform,"Intake annex title",new Vector3(-13.5f,9.2f,0),"<color=#F3C77A><b>FILTER ANNEX</b></color>\n<size=78%>The upper servicing gantry spans a second basin.</size>",font,outline,4.3f,15);
        CreateLabel(annex.transform,"Ferry hint",new Vector3(-2.8f,9.7f,0),"<color=#D4E7DE>WAIT FOR THE FERRY</color>",font,outline,3.5f,11);
        CreateLabel(annex.transform,"Basin warning",new Vector3(6,2.75f,0),"<color=#D4E7DE>SUBMERGED FILTER</color>\n<size=78%>Swim above the baffle.</size>",font,outline,3.3f,12);
        CreateLabel(annex.transform,"Gantry reward sign",new Vector3(24.5f,14.1f,0),"<color=#F3C77A>UPPER SERVICE CACHE</color>\n<size=80%>Drop east to the recovery station.</size>",font,outline,3.7f,12);
        foreach(var p in new[]{new Vector3(-12,5.5f,0),new Vector3(6,2.0f,0),new Vector3(25,11.2f,0),new Vector3(25,4.4f,0)})CreateWarmLight(annex.transform,p,"Filter annex lamp");
        AddProofingBeacon(annex.transform,checkpoint,new Vector3(25.2f,2.35f,0),"Filter annex recovery checkpoint");
        GameObject high=InstantiatePrefab(coin,annex.transform,new Vector3(25,10.25f,0));high.name="Filter gantry cache";ConfigureRegionCoin(high,"castle7-filter-gantry-cache",20);
        GameObject low=InstantiatePrefab(coin,annex.transform,new Vector3(9.5f,-2.9f,0));low.name="Filter sump cache";ConfigureRegionCoin(low,"castle7-filter-sump-cache",12);
        CreateRailEncounter(annex.transform,warrior,"Filter platform guard",new Vector3(-11.5f,4.25f,0),new Vector3(-12,4.4f,0),new Vector2(7,5),1,1.5f);
        CreateRailEncounter(annex.transform,thrower,"Ferry west gunner",new Vector3(-4.5f,6.25f,0),new Vector3(-5.5f,6.3f,0),new Vector2(7,5),2,1);
        CreateRailEncounter(annex.transform,flyer,"Filter basin scout",new Vector3(6.5f,10.2f,0),new Vector3(6.5f,7.8f,0),new Vector2(10,8),2,2);
        CreateRailEncounter(annex.transform,thrower,"East gantry thrower",new Vector3(17,8.25f,0),new Vector3(17,8,0),new Vector2(9,6),2,1);
        CreateRailEncounter(annex.transform,warrior,"Recovery lane raider",new Vector3(20,2.25f,0),new Vector3(20,2.6f,0),new Vector2(8,5),1,1.7f);
        CreateRailEncounter(annex.transform,crow,"Gantry watch crow",new Vector3(25,12.2f,0),new Vector3(24.5f,10.8f,0),new Vector2(9,6),2,2);
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("SYRUPWORKS INTAKE EXPANDED: original training basin and doors retained; second deep basin with baffle, moving ferry, six local encounters, two caches, recovery checkpoint.");
    }

    [MenuItem("Tools/Room Design/Expand Freight Depot")]
    private static void ExpandFreightDepot()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Sprite art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        GameObject thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        GameObject flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        GameObject crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");
        GameObject rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(art==null||warrior==null||thrower==null||flyer==null||crow==null||rest==null||coin==null||font==null||outline==null)return;
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/Castle9.unity",OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        GameObject root=roots.SingleOrDefault(x=>x.name=="Freight Depot");Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        var lift=roots.SelectMany(x=>x.GetComponentsInChildren<RoomTransition>(true)).SingleOrDefault(x=>x.sceneToLoad=="Castle10");
        var arrival=roots.SelectMany(x=>x.GetComponentsInChildren<RoomEntryPoint>(true)).SingleOrDefault(x=>x.entryId=="Castle10toCastle9");
        var hint=roots.SelectMany(x=>x.GetComponentsInChildren<TextMeshPro>(true)).SingleOrDefault(x=>x.name=="Loading bay");
        TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-30,3,0));
        Sprite tile=ground?.GetSprite(new Vector3Int(-64,0,0));
        if(root==null||ground==null||bounds==null||lift==null||arrival==null||hint==null||floor==null||wall==null||tile==null)return;
        if(root.transform.Find("Expanded Cargo Hoist Hall")!=null){Debug.Log("Depot already expanded.");return;}
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Expand Freight Depot cargo hoist");
        GameObject hall=NewObject("Expanded Cargo Hoist Hall",root.transform,Vector3.zero);
        Undo.RegisterCompleteObjectUndo(ground,"Expand eastern warehouse geometry");
        BoundsInt old=ground.cellBounds;
        for(int x=-30;x<=Mathf.Max(20,old.xMax);x++)for(int y=old.yMin;y<=Mathf.Max(27,old.yMax);y++)ground.SetTile(new Vector3Int(x,y,0),null);
        RailLedge(ground,floor,-30,20,0);RailLedge(ground,floor,-30,20,27);
        for(int y=1;y<=27;y++)ground.SetTile(new Vector3Int(20,y,0),wall);
        for(int y=13;y<=27;y++)ground.SetTile(new Vector3Int(-30,y,0),wall);
        // Staggered cargo stacks approach the moving rectangular crane route.
        RailLedge(ground,floor,-26,-21,2);RailLedge(ground,floor,-18,-13,4);
        RailLedge(ground,floor,-10,-6,6);
        RailLedge(ground,floor,13,19,16);
        // Optional west shelf takes deliberate disembarking and a return to the lower deck.
        RailLedge(ground,floor,-9,-6,16);RailLedge(ground,floor,-15,-12,18);
        // Lower maintenance corridor, accessible on return from above.
        RailLedge(ground,floor,-5,-1,2);RailLedge(ground,floor,7,11,2);RailLedge(ground,floor,13,16,4);
        RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit large cargo hall confiner");
        bounds.pathCount=1;bounds.SetPath(0,new[]{
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-3,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(21,-3,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(21,28,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-30,28,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-30,13,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,13,0))});
        for(int i=0;i<2;i++){
            GameObject vista=NewObject("Original freight warehouse panorama "+i,hall.transform,new Vector3(-60+54*i,11,0));
            var render=Undo.AddComponent<SpriteRenderer>(vista);render.sprite=art;render.sortingLayerName="Background";render.sortingOrder=8;
            render.flipX=i==1;render.color=new Color(.73f,.80f,.81f);vista.transform.localScale=new Vector3(54f/art.bounds.size.x,35f/art.bounds.size.y,1);
        }
        GameObject hoist=NewObject("Cargo sorting hoist",hall.transform,new Vector3(-2.5f,7.5f,0));hoist.layer=ground.gameObject.layer;
        var sprite=Undo.AddComponent<SpriteRenderer>(hoist);sprite.sprite=tile;sprite.drawMode=SpriteDrawMode.Tiled;sprite.size=new Vector2(5,1);
        sprite.sortingLayerName="Ground Structure";sprite.sortingOrder=1;sprite.color=new Color(.88f,.68f,.43f);
        var box=Undo.AddComponent<BoxCollider2D>(hoist);box.size=new Vector2(5,1);
        var body=Undo.AddComponent<Rigidbody2D>(hoist);body.bodyType=RigidbodyType2D.Kinematic;
        var mover=Undo.AddComponent<MovingPlatform2D>(hoist);mover.speed=2.8f;mover.snapToFirstWaypointOnStart=true;
        mover.waypoint1=NewObject("Hoist loading position",hall.transform,new Vector3(-2.5f,7.5f,0)).transform;
        mover.waypoint2=NewObject("Hoist upper west",hall.transform,new Vector3(-2.5f,16.5f,0)).transform;
        mover.waypoint3=NewObject("Hoist upper east",hall.transform,new Vector3(9.5f,16.5f,0)).transform;
        mover.waypoint4=NewObject("Hoist lower east",hall.transform,new Vector3(9.5f,7.5f,0)).transform;
        // Keep the exact original permit requirement and destination/entry IDs; move only geometry and return position.
        Undo.RecordObjects(new UnityEngine.Object[]{lift.transform,arrival.transform,hint},"Move authorized cargo lift to upper sorting deck");
        lift.transform.position=new Vector3(16.6f,19.55f,0);PrefabUtility.RecordPrefabInstancePropertyModifications(lift.transform);
        arrival.transform.position=new Vector3(18.8f,18.8f,0);
        hint.text="<color=#F3C77A>LOADING BAY</color>\n<size=80%>Authorize the controls; the cargo lift is east, above the sorting hall.</size>";
        CreateLabel(hall.transform,"Sorting hall title",new Vector3(-25.5f,8.9f,0),"<color=#F3C77A><b>CARGO SORTING HALL</b></color>\n<size=80%>Climb the loading stacks to the hoist.</size>",font,outline,4.6f,14);
        CreateLabel(hall.transform,"Hoist loading instruction",new Vector3(-7.5f,11.2f,0),"<color=#D4E7DE>WAIT FOR THE HOIST</color>\n<size=80%>Board low; ride upward and across.</size>",font,outline,3.7f,12);
        CreateLabel(hall.transform,"Upper service shelf",new Vector3(-13.7f,23.7f,0),"<color=#F3C77A>ABANDONED INVENTORY</color>\n<size=78%>Optional west shelf</size>",font,outline,3.6f,11);
        CreateLabel(hall.transform,"Cargo Lift summit door",new Vector3(16.6f,23.8f,0),"<color=#F3C77A>UPPER CARGO LIFT</color>\n<size=78%>Freight permit required.</size>",font,outline,3.6f,11);
        CreateLabel(hall.transform,"Maintenance floor sign",new Vector3(9.5f,6.6f,0),"<color=#D4E7DE>LOWER SERVICE FLOOR</color>",font,outline,3.5f,12);
        foreach(var p in new[]{new Vector3(-24,5.7f,0),new Vector3(-8,10,0),new Vector3(-13.5f,21.7f,0),new Vector3(18,21f,0),new Vector3(17.8f,4.5f,0)})
            CreateWarmLight(hall.transform,p,"Sorting hall lamp");
        AddProofingBeacon(hall.transform,rest,new Vector3(18.6f,18.35f,0),"Upper sorting rest beacon");
        GameObject top=InstantiatePrefab(coin,hall.transform,new Vector3(-13.5f,20.25f,0));top.name="Abandoned inventory cache";ConfigureRegionCoin(top,"castle9-inventory-shelf",20);
        GameObject low=InstantiatePrefab(coin,hall.transform,new Vector3(17.8f,2.25f,0));low.name="Service floor cache";ConfigureRegionCoin(low,"castle9-service-floor",10);
        CreateRailEncounter(hall.transform,warrior,"Loading stack guard",new Vector3(-23.4f,4.25f,0),new Vector3(-24,4.4f,0),new Vector2(8,5),1,1.5f);
        CreateRailEncounter(hall.transform,thrower,"Sorting stack thrower",new Vector3(-15,6.25f,0),new Vector3(-15.5f,6.4f,0),new Vector2(8,5),2,1);
        CreateRailEncounter(hall.transform,crow,"Hoist lookout crow",new Vector3(-7.5f,11,0),new Vector3(-7.5f,8.5f,0),new Vector2(8,6),2,2);
        CreateRailEncounter(hall.transform,warrior,"Inventory shelf guard",new Vector3(-13.2f,20.25f,0),new Vector3(-13.5f,20.5f,0),new Vector2(7,5),1,1.6f);
        CreateRailEncounter(hall.transform,flyer,"Overhead crane scout",new Vector3(5,21,0),new Vector3(5,18,0),new Vector2(8,7),2,2);
        CreateRailEncounter(hall.transform,thrower,"Cargo east lookout",new Vector3(14.2f,18.25f,0),new Vector3(12.7f,18.3f,0),new Vector2(5,4),2,1);
        CreateRailEncounter(hall.transform,warrior,"Maintenance floor raider",new Vector3(9,4.25f,0),new Vector3(9,4.0f,0),new Vector2(8,5),1,1.6f);
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("FREIGHT DEPOT EXPANDED: larger sorting hall, seven localized encounters, upper and lower branches, rectangular cargo hoist and existing permit-gated summit exit.");
    }

    [MenuItem("Tools/Room Design/Expand Pressure Lock")]
    private static void ExpandPressureLock()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Sprite art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SyrupworksBackdrop.png");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        GameObject thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        GameObject flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        GameObject crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");
        GameObject rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(art==null||warrior==null||thrower==null||flyer==null||crow==null||rest==null||coin==null||font==null||outline==null)return;
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/SyrupworksPressureLock.unity",OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        GameObject root=roots.SingleOrDefault(x=>x.name=="Syrupworks - Pressure Lock");
        Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
        Transform decks=root?.transform.Find("Raised pressure decks");
        Transform backdrop=root?.transform.Find("Original Syrupworks panorama");
        var exit=roots.SelectMany(x=>x.GetComponentsInChildren<RoomTransition>(true)).SingleOrDefault(x=>x.sceneToLoad=="SyrupworksPumpHall");
        var arrival=roots.SelectMany(x=>x.GetComponentsInChildren<RoomEntryPoint>(true)).SingleOrDefault(x=>x.entryId=="SyrupworksPumpHalltoSyrupworksPressureLock");
        TileBase floor=ground?.GetTile(new Vector3Int(-87,0,0)),wall=ground?.GetTile(new Vector3Int(-17,3,0));
        Sprite tile=ground?.GetSprite(new Vector3Int(-87,0,0));
        if(root==null||ground==null||bounds==null||decks==null||backdrop==null||exit==null||arrival==null||floor==null||wall==null||tile==null)return;
        if(root.transform.Find("Expanded Upper Pressure Galleries")!=null){Debug.Log("Pressure lock already expanded.");return;}
        Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Expand pressure gallery progression");
        GameObject gallery=NewObject("Expanded Upper Pressure Galleries",root.transform,Vector3.zero);
        // Preserve both original banks, flooded crossing, clue, valve, and shortcut.
        Undo.RegisterCompleteObjectUndo(ground,"Extend upper pressure chamber");
        for(int x=-71;x<=-17;x++)ground.SetTile(new Vector3Int(x,12,0),null);
        for(int y=13;y<=28;y++){ground.SetTile(new Vector3Int(-71,y,0),wall);ground.SetTile(new Vector3Int(-17,y,0),wall);}
        RailLedge(ground,floor,-71,-17,28);
        RailLedge(ground,floor,-61,-58,12);RailLedge(ground,floor,-68,-64,14);
        RailLedge(ground,floor,-51,-45,12);RailLedge(ground,floor,-42,-37,14);
        RailLedge(ground,floor,-34,-29,16);RailLedge(ground,floor,-26,-21,18);
        // A descending side ledge creates a recovery route if the pressure lift is missed.
        RailLedge(ground,floor,-44,-40,9);RailLedge(ground,floor,-35,-31,7);
        RailLedge(ground,floor,-25,-21,5);
        RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit tall pressure lock confiner");
        bounds.pathCount=1;bounds.SetPath(0,new[]{
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-6,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-16,-6,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-16,29,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-71,29,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-71,13,0)),
            (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,13,0))});
        var sr=backdrop.GetComponent<SpriteRenderer>();Undo.RecordObjects(new UnityEngine.Object[]{backdrop,sr},"Extend original pressure machinery panorama");
        backdrop.position=new Vector3(-52f,11.5f,0);backdrop.localScale=new Vector3(75f/sr.sprite.bounds.size.x,37f/sr.sprite.bounds.size.y,1);
        sr.color=new Color(.74f,.83f,.79f);
        // The activation is the same permanent valve state: when the original two decks rise, so does the gallery lift.
        GameObject piston=NewObject("Sluice-powered pressure lift",decks,new Vector3(-55.5f,2f,0));piston.layer=ground.gameObject.layer;
        var ps=Undo.AddComponent<SpriteRenderer>(piston);ps.sprite=tile;ps.drawMode=SpriteDrawMode.Tiled;ps.size=new Vector2(2.6f,.75f);
        ps.sortingLayerName="Ground Structure";ps.sortingOrder=1;ps.color=new Color(.70f,.92f,.75f);
        var collider=Undo.AddComponent<BoxCollider2D>(piston);collider.size=new Vector2(2.6f,.75f);
        var body=Undo.AddComponent<Rigidbody2D>(piston);body.bodyType=RigidbodyType2D.Kinematic;
        var mover=Undo.AddComponent<MovingPlatform2D>(piston);mover.speed=2.2f;mover.snapToFirstWaypointOnStart=true;
        mover.waypoint1=NewObject("Pressure lift lower",decks,new Vector3(-55.5f,2,0)).transform;
        mover.waypoint2=NewObject("Pressure lift upper",decks,new Vector3(-55.5f,12.5f,0)).transform;
        // Retain the Pump Hall gate and IDs; put the actual gate above the new pressure route.
        Undo.RecordObjects(new UnityEngine.Object[]{exit.transform,arrival.transform},"Move pump hall door to high gallery");
        exit.transform.position=new Vector3(-23.2f,21.55f,0);PrefabUtility.RecordPrefabInstancePropertyModifications(exit.transform);
        arrival.transform.position=new Vector3(-25.7f,20.8f,0);
        CreateLabel(gallery.transform,"Pressure gallery approach",new Vector3(-42f,10.5f,0),"<color=#D4E7DE>THE PRESSURE GALLERIES ABOVE</color>\n<size=78%>Open the sluice, then ride the lift between the raised decks.</size>",font,outline,3.8f,14);
        CreateLabel(gallery.transform,"Pressure lift instruction",new Vector3(-55.5f,6.6f,0),"<color=#D4E7DE>SLUICE-POWERED LIFT</color>",font,outline,3.7f,11);
        CreateLabel(gallery.transform,"West overflow ledge",new Vector3(-66,20,0),"<color=#F3C77A>OVERFLOW LEDGE</color>\n<size=78%>Drop left to the old arrival after claiming the cache.</size>",font,outline,3.6f,13);
        CreateLabel(gallery.transform,"Pressure warning hint",new Vector3(-48,19.8f,0),"<color=#F3C77A>STEAM VENTS</color>\n<size=78%>Amber warns. Wait for the green floor mark.</size>",font,outline,3.7f,12);
        CreateLabel(gallery.transform,"Second pressure hint",new Vector3(-31.5f,22.7f,0),"<color=#D4E7DE>UPPER PRESSURE LINE</color>",font,outline,3.5f,11);
        CreateLabel(gallery.transform,"Pump hall upper route",new Vector3(-23.2f,25.5f,0),"<color=#F3C77A>PUMP HALL</color>\n<size=78%>Sluice permission required.</size>",font,outline,3.6f,9);
        GameObject firstVent=NewObject("Lower pressure vent",gallery.transform,new Vector3(-47.4f,13,0));
        var vent=Undo.AddComponent<TimedSteamVent>(firstVent);vent.initialDelay=.8f;
        GameObject secondVent=NewObject("Upper pressure vent",gallery.transform,new Vector3(-31.5f,17,0));
        var vent2=Undo.AddComponent<TimedSteamVent>(secondVent);vent2.initialDelay=2.0f;
        foreach(var p in new[]{new Vector3(-66,18.1f,0),new Vector3(-51,16f,0),new Vector3(-38,18.4f,0),new Vector3(-24,23f,0)})CreateWarmLight(gallery.transform,p,"Pressure gallery lamp");
        AddProofingBeacon(gallery.transform,rest,new Vector3(-25.5f,20.35f,0),"High pressure recovery beacon");
        GameObject prize=InstantiatePrefab(coin,gallery.transform,new Vector3(-66,16.25f,0));prize.name="Overflow ledger cache";ConfigureRegionCoin(prize,"pressure-overflow-cache",18);
        CreateRailEncounter(gallery.transform,warrior,"Overflow ledge guard",new Vector3(-65.5f,16.25f,0),new Vector3(-66,16.4f,0),new Vector2(8,5),1,1.5f);
        CreateRailEncounter(gallery.transform,crow,"West riser crow",new Vector3(-59.8f,16.4f,0),new Vector3(-59.5f,14.5f,0),new Vector2(7,5),2,1.8f);
        CreateRailEncounter(gallery.transform,thrower,"Steam gallery skirmisher",new Vector3(-39.5f,16.25f,0),new Vector3(-40f,16.5f,0),new Vector2(8,5),2,1f);
        CreateRailEncounter(gallery.transform,warrior,"Upper pressure guard",new Vector3(-32.5f,18.25f,0),new Vector3(-33,18.2f,0),new Vector2(8,5),1,1.6f);
        CreateRailEncounter(gallery.transform,flyer,"Far pressure scout",new Vector3(-22.5f,24f,0),new Vector3(-22f,21.5f,0),new Vector2(5,5),2,1.8f);
        EditorSceneManager.MarkSceneDirty(scene);Undo.CollapseUndoOperations(group);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("PRESSURE LOCK EXPANDED: same permanent valve raises narrow lift, upper galleries and two telegraphed vents, five localized encounters, optional overflow ledge, relocated existing Pump Hall gate.");
    }

    [MenuItem("Tools/Room Design/Author Pancake Dropfields")]
    private static void AuthorPancakeDropfields()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/DropfieldCrosswind.unity",postPath="Assets/Scenes/DropfieldWatchPost.unity";
        Sprite art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PancakeDropfieldsBackdrop.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");
        GameObject thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");
        GameObject flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        GameObject rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        GameObject coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(art==null||portal==null||warrior==null||thrower==null||flyer==null||rest==null||coin==null||font==null||outline==null)return;
        foreach(string target in new[]{path,postPath})
        {
            bool safe=target==postPath;string roomName=safe?"Dropfields - Watch Post":"Dropfields - Crosswind Trenches";
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(target)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",target))return;
            Scene scene=EditorSceneManager.OpenScene(target,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
            if(roots.Any(x=>x.name==roomName))continue;
            GameObject old=roots.SingleOrDefault(x=>x.name=="Sky Archive");
            Tilemap ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
            PolygonCollider2D bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-87,3,0));
            if(old==null||ground==null||bounds==null||floor==null||wall==null)return;
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author "+roomName);
            Undo.DestroyObjectImmediate(old);GameObject root=NewObject(roomName,null,Vector3.zero);
            RebuildFlatChapterTerrain(ground,bounds,floor,wall,safe?-54:32);
            if(safe){
                CreateDropfieldVista(root.transform,art,new Vector3(-70.5f,5,0),34,18,false);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),
                    "DropfieldCrosswind","DropfieldWatchPosttoDropfieldCrosswind","DropfieldCrosswindtoDropfieldWatchPost",false);
                AddProofingBeacon(root.transform,rest,new Vector3(-70,2.35f,0),"Watch post recovery beacon");
                CreateLabel(root.transform,"Watch post title",new Vector3(-74.5f,7.3f,0),"<color=#F3C77A><b>WATCH POST</b></color>\n<size=80%>A brief shelter above the exposed front.</size>",font,outline,4.8f,12);
                CreateWarmLight(root.transform,new Vector3(-70,4.5f,0),"Watch post lamp");
                GameObject cache=InstantiatePrefab(coin,root.transform,new Vector3(-59,2.25f,0));cache.name="Watch post cache";ConfigureRegionCoin(cache,"dropfields-watch-post-cache",12);
            }else{
                for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);
                RailLedge(ground,floor,-87,32,29);
                for(int y=13;y<=29;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
                // Two broad cuts through the battlefield. Both have a lower recovery path.
                for(int x=-51;x<=-35;x++)ground.SetTile(new Vector3Int(x,0,0),null);
                RailLedge(ground,floor,-51,-35,-4);for(int y=-4;y<=0;y++){ground.SetTile(new Vector3Int(-52,y,0),wall);ground.SetTile(new Vector3Int(-34,y,0),wall);}
                RailLedge(ground,floor,-50,-47,-2);RailLedge(ground,floor,-40,-35,-2);
                for(int x=-5;x<=5;x++)ground.SetTile(new Vector3Int(x,0,0),null);
                RailLedge(ground,floor,-5,5,-3);for(int y=-3;y<=0;y++){ground.SetTile(new Vector3Int(-6,y,0),wall);ground.SetTile(new Vector3Int(6,y,0),wall);}
                RailLedge(ground,floor,-4,-2,-1);RailLedge(ground,floor,2,5,-1);
                // The high route offers two long air-Dash shortcuts, with exposed alternate ground routes beneath.
                RailLedge(ground,floor,-75,-70,2);RailLedge(ground,floor,-67,-62,4);RailLedge(ground,floor,-59,-54,6);
                RailLedge(ground,floor,-47,-40,6);RailLedge(ground,floor,-37,-32,8);RailLedge(ground,floor,-29,-24,10);
                RailLedge(ground,floor,-20,-15,8);RailLedge(ground,floor,-12,-8,6);RailLedge(ground,floor,-1,5,6);
                RailLedge(ground,floor,8,13,8);RailLedge(ground,floor,16,20,8);RailLedge(ground,floor,24,31,8);
                // Reach the upper track without a long Dash via ground-side recovery ramps.
                RailLedge(ground,floor,-33,-29,2);RailLedge(ground,floor,-26,-23,4);RailLedge(ground,floor,-22,-21,6);
                RailLedge(ground,floor,8,12,2);RailLedge(ground,floor,15,21,4);RailLedge(ground,floor,22,23,6);
                RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit exposed dropfields confiner");
                bounds.pathCount=1;bounds.SetPath(0,new[]{
                    (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-6,0)),
                    (Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-6,0)),
                    (Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,30,0)),
                    (Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,30,0))});
                CreateDropfieldVista(root.transform,art,new Vector3(-57,11,0),60,37,false);
                CreateDropfieldVista(root.transform,art,new Vector3(3,11,0),60,37,true);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),
                    "YeastRestOven","DropfieldCrosswindtoYeastRestOven","YeastRestOventoDropfieldCrosswind",false);
                AddFreightDoor(root.transform,portal,new Vector3(29,11.55f,0),new Vector3(30.5f,10.8f,0),
                    "DropfieldWatchPost","DropfieldCrosswindtoDropfieldWatchPost","DropfieldWatchPosttoDropfieldCrosswind",false);
                AddProofingBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Crosswind entry beacon");
                AddProofingBeacon(root.transform,rest,new Vector3(-24.3f,12.35f,0),"Ridge recovery beacon");
                CreateLabel(root.transform,"Dropfield arrival",new Vector3(-76.7f,7.6f,0),"<color=#F3C77A><b>PANCAKE DROPFIELDS</b></color>\n<size=80%>Keep moving. Watch the warning marks.</size>",font,outline,5,14);
                CreateLabel(root.transform,"First air-dash sign",new Vector3(-56,10.9f,0),"<color=#D4E7DE>AIR DASH ACROSS THE CUT</color>\n<size=78%>Or take the lower trench.</size>",font,outline,3.7f,12);
                CreateLabel(root.transform,"First trench marker",new Vector3(-43.5f,1.0f,0),"<color=#D4E7DE>ABANDONED TRENCH</color>",font,outline,3.6f,12);
                CreateLabel(root.transform,"Ridge warning",new Vector3(-27,16.0f,0),"<color=#F3C77A>PORTAL DROPS</color>\n<size=78%>Blue portal, amber mark: move clear before the fall.</size>",font,outline,3.7f,12);
                CreateLabel(root.transform,"Second air-dash sign",new Vector3(-10,11.6f,0),"<color=#D4E7DE>CROSSWIND GAP</color>\n<size=78%>Jump and air Dash, or climb from below.</size>",font,outline,3.6f,12);
                CreateLabel(root.transform,"Watch Post entry",new Vector3(28.8f,15f,0),"<color=#F3C77A>WATCH POST</color>",font,outline,4f,10);
                foreach(var p in new[]{new Vector3(-78,4,0),new Vector3(-24.1f,14,0),new Vector3(29,13,0)})CreateWarmLight(root.transform,p,"Dropfield shelter lamp");
                GameObject upper=InstantiatePrefab(coin,root.transform,new Vector3(-24.8f,12.25f,0));upper.name="Exposed ridge cache";ConfigureRegionCoin(upper,"dropfield-ridge-cache",20);
                GameObject lower=InstantiatePrefab(coin,root.transform,new Vector3(-43.5f,-1.9f,0));lower.name="Abandoned trench cache";ConfigureRegionCoin(lower,"dropfield-trench-cache",15);
                GameObject v=NewObject("Trench portal drop",root.transform,new Vector3(-48.5f,-1,0));var v1=Undo.AddComponent<TimedPortalDrop>(v);v1.initialDelay=1f;v1.dropHeight=6.5f;v1.quietSeconds=3.4f;
                v=NewObject("Ridge portal drop",root.transform,new Vector3(-27,11,0));var v2=Undo.AddComponent<TimedPortalDrop>(v);v2.initialDelay=2.2f;v2.dropHeight=7f;
                v=NewObject("Crosswind low portal drop",root.transform,new Vector3(.1f,-2,0));var v3=Undo.AddComponent<TimedPortalDrop>(v);v3.initialDelay=3.1f;v3.dropHeight=5.7f;v3.quietSeconds=4.6f;
                CreateRailEncounter(root.transform,warrior,"Outpost raider",new Vector3(-72.5f,4.25f,0),new Vector3(-73,4.4f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,thrower,"Mesa skirmisher",new Vector3(-64,6.25f,0),new Vector3(-64.5f,6.3f,0),new Vector2(8,5),2,1);
                CreateRailEncounter(root.transform,flyer,"First gap air patrol",new Vector3(-49,11.5f,0),new Vector3(-50,8.6f,0),new Vector2(10,6),2,2);
                CreateRailEncounter(root.transform,warrior,"Trench raider",new Vector3(-43.5f,-1.75f,0),new Vector3(-43.5f,-1.2f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,thrower,"Ridge skirmisher",new Vector3(-34.5f,10.25f,0),new Vector3(-35,10.3f,0),new Vector2(8,5),2,1);
                CreateRailEncounter(root.transform,flyer,"Crosswind air scout",new Vector3(-17,13.5f,0),new Vector3(-18,10.4f,0),new Vector2(9,7),2,2);
                CreateRailEncounter(root.transform,warrior,"Lower plateau guard",new Vector3(-25,6.25f,0),new Vector3(-25,6.3f,0),new Vector2(7,5),1,1.5f);
                CreateRailEncounter(root.transform,thrower,"Watchline thrower",new Vector3(12,10.25f,0),new Vector3(11.5f,10.5f,0),new Vector2(8,5),2,1);
                CreateRailEncounter(root.transform,flyer,"Far watch area scout",new Vector3(24,13.5f,0),new Vector3(24.1f,10.4f,0),new Vector2(6,6),2,2);
            }
            Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        Scene oven=EditorSceneManager.OpenScene("Assets/Scenes/YeastRestOven.unity",OpenSceneMode.Single);
        if(!oven.GetRootGameObjects().Any(x=>x.name=="Dropfields passage"))
        {
            GameObject root=NewObject("Dropfields passage",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-58.1f,3.55f,0),new Vector3(-62.1f,2.8f,0),
                "DropfieldCrosswind","YeastRestOventoDropfieldCrosswind","DropfieldCrosswindtoYeastRestOven",false);
            CreateLabel(root.transform,"Dropfields passage sign",new Vector3(-58.1f,7.4f,0),"<color=#D4E7DE>PANCAKE DROPFIELDS</color>\n<size=78%>Beyond the shelter lies the exposed front.</size>",font,outline,3.5f,11);
            CreateWarmLight(root.transform,new Vector3(-58.1f,4.5f,0),"Dropfields passage lamp");
            EditorSceneManager.MarkSceneDirty(oven);if(!EditorSceneManager.SaveScene(oven))return;
        }
        var build=EditorBuildSettings.scenes.ToList();
        foreach(string target in new[]{path,postPath}){int index=build.FindIndex(x=>x.path==target);if(index<0)build.Add(new EditorBuildSettingsScene(target,true));else build[index].enabled=true;}
        EditorBuildSettings.scenes=build.ToArray();EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Debug.Log("PANCAKE DROPFIELDS AUTHORED: 120-unit open crosswind battlefield, two high Dash crossings and low recovery routes, nine local enemies, three actual telegraphed portal drops, two caches and a safe Watch Post.");
    }
    [MenuItem("Tools/Room Design/Author Dropfields Lift Works")]
    private static void AuthorDropfieldsLiftWorks(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/DropfieldLiftWorks.unity",landingPath="Assets/Scenes/DropfieldDispatchLanding.unity";
        // Use the existing original freight-workplace panorama while the new region's dressing is finalized.
        Sprite art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png"),winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab"),rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab"),coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab"),thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab"),flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(art==null||winch==null||portal==null||rest==null||coin==null||warrior==null||thrower==null||flyer==null||font==null||outline==null)return;
        foreach(string target in new[]{path,landingPath}){
            bool safe=target==landingPath;string name=safe?"Dropfields - Dispatch Landing":"Dropfields - Lift Works";
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(target)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",target))return;
            Scene scene=EditorSceneManager.OpenScene(target,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();if(roots.Any(x=>x.name==name))continue;
            var old=roots.SingleOrDefault(x=>x.name=="Sky Archive");var ground=roots.SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();var bounds=roots.SingleOrDefault(x=>x.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-87,3,0));Sprite tile=ground?.GetSprite(new Vector3Int(-64,0,0));
            if(old==null||ground==null||bounds==null||floor==null||wall==null||tile==null)return;
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author "+name);Undo.DestroyObjectImmediate(old);GameObject root=NewObject(name,null,Vector3.zero);RebuildFlatChapterTerrain(ground,bounds,floor,wall,safe?-54:32);
            if(safe){
                LiftWorksVista(root.transform,art,new Vector3(-70.5f,5,0),34,18,false);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),"DropfieldLiftWorks","DropfieldDispatchLandingtoDropfieldLiftWorks","DropfieldLiftWorkstoDropfieldDispatchLanding",false);
                AddProofingBeacon(root.transform,rest,new Vector3(-70,2.35f,0),"Dispatch landing refuge beacon");CreateWarmLight(root.transform,new Vector3(-70,4.4f,0),"Dispatch shelter lamp");
                CreateLabel(root.transform,"Dispatch landing title",new Vector3(-74.5f,7.4f,0),"<color=#F3C77A><b>DISPATCH LANDING</b></color>\n<size=80%>The freight lifts meet here.</size>",font,outline,4.8f,12);
                var reward=InstantiatePrefab(coin,root.transform,new Vector3(-59,2.25f,0));reward.name="Dispatch landing cache";ConfigureRegionCoin(reward,"dropfields-dispatch-landing-cache",12);
            }else{
                for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,32,31);
                for(int y=13;y<=31;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
                // Loading approach, suspended trolley crossing and a lower recovery cut.
                for(int x=-51;x<=-34;x++)ground.SetTile(new Vector3Int(x,0,0),null);RailLedge(ground,floor,-51,-34,-3);for(int y=-3;y<=0;y++){ground.SetTile(new Vector3Int(-52,y,0),wall);ground.SetTile(new Vector3Int(-33,y,0),wall);}
                RailLedge(ground,floor,-51,-48,-1);RailLedge(ground,floor,-39,-34,-1);
                RailLedge(ground,floor,-75,-70,2);RailLedge(ground,floor,-67,-62,4);RailLedge(ground,floor,-59,-54,6);
                RailLedge(ground,floor,-31,-25,6);RailLedge(ground,floor,-22,-17,8);
                RailLedge(ground,floor,-32,-29,2);RailLedge(ground,floor,-26,-23,4);RailLedge(ground,floor,-20,-16,4);
                // The second lift travels vertically from lower deck to overhead dispatch cranes.
                RailLedge(ground,floor,-22,-18,19);RailLedge(ground,floor,-8,-1,19);RailLedge(ground,floor,2,7,21);RailLedge(ground,floor,10,15,19);RailLedge(ground,floor,18,24,17);RailLedge(ground,floor,27,31,19);
                // Lower maintenance return and winch-operated optional load shelf.
                RailLedge(ground,floor,-16,-12,2);RailLedge(ground,floor,-3,2,2);RailLedge(ground,floor,8,12,2);RailLedge(ground,floor,20,25,6);RailLedge(ground,floor,27,31,2);
                RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit lift works confiner");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,32,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,32,0))});
                LiftWorksVista(root.transform,art,new Vector3(-57,12,0),60,38,false);LiftWorksVista(root.transform,art,new Vector3(3,12,0),60,38,true);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),"DropfieldWatchPost","DropfieldLiftWorkstoDropfieldWatchPost","DropfieldWatchPosttoDropfieldLiftWorks",false);
                AddFreightDoor(root.transform,portal,new Vector3(29,22.55f,0),new Vector3(30.5f,21.8f,0),"DropfieldDispatchLanding","DropfieldLiftWorkstoDropfieldDispatchLanding","DropfieldDispatchLandingtoDropfieldLiftWorks",false);
                NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Suspended loading trolley",new Vector2(-51.5f,7.5f),new Vector2(-35.5f,7.5f),2.5f);
                NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Dispatch counterweight lift",new Vector2(-13.5f,9.5f),new Vector2(-13.5f,19.5f),2f);
                AddProofingBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Lift works entry beacon");AddProofingBeacon(root.transform,rest,new Vector3(-28.5f,8.35f,0),"Loading deck beacon");AddProofingBeacon(root.transform,rest,new Vector3(30.2f,21.35f,0),"Dispatch upper landing beacon");
                CreateLabel(root.transform,"Lift works title",new Vector3(-76.5f,7.6f,0),"<color=#F3C77A><b>LIFT WORKS</b></color>\n<size=80%>Cross the suspended freight yard.</size>",font,outline,4.8f,14);
                CreateLabel(root.transform,"Trolley hint",new Vector3(-56.5f,11.1f,0),"<color=#D4E7DE>LOADING TROLLEY</color>\n<size=78%>Board when it reaches the deck.</size>",font,outline,3.6f,12);
                CreateLabel(root.transform,"Upper lift hint",new Vector3(-20,13.2f,0),"<color=#D4E7DE>COUNTERWEIGHT LIFT</color>\n<size=78%>Ride to the dispatch cranes.</size>",font,outline,3.6f,13);
                CreateLabel(root.transform,"West shelf sign",new Vector3(-20,24.5f,0),"<color=#F3C77A>CRANE SERVICE SHELF</color>",font,outline,3.5f,10);
                CreateLabel(root.transform,"Lower passage sign",new Vector3(-44,2.4f,0),"<color=#D4E7DE>LOWER LOADING CUT</color>",font,outline,3.4f,12);
                CreateLabel(root.transform,"Dispatch door sign",new Vector3(29,26,0),"<color=#F3C77A>DISPATCH LANDING</color>",font,outline,3.8f,10);
                foreach(var p in new[]{new Vector3(-78,4.4f,0),new Vector3(-28.5f,10.4f,0),new Vector3(-20,23,0),new Vector3(30,23.4f,0)})CreateWarmLight(root.transform,p,"Lift works lamp");
                var high=InstantiatePrefab(coin,root.transform,new Vector3(-20,21.25f,0));high.name="Crane service cache";ConfigureRegionCoin(high,"dropfields-crane-shelf-cache",20);
                var low=InstantiatePrefab(coin,root.transform,new Vector3(-44,-.75f,0));low.name="Loading cut cache";ConfigureRegionCoin(low,"dropfields-loading-cut-cache",12);
                var chainCache=InstantiatePrefab(coin,root.transform,new Vector3(22.5f,8.25f,0));chainCache.name="Winch cargo cache";ConfigureRegionCoin(chainCache,"dropfields-winch-cargo-cache",18);chainCache.SetActive(false);
                GameObject load=NewObject("Hanging service cargo",root.transform,new Vector3(16.5f,11.5f,0));load.layer=ground.gameObject.layer;var loadBox=Undo.AddComponent<BoxCollider2D>(load);loadBox.size=new Vector2(5,1);var loadSprite=Undo.AddComponent<SpriteRenderer>(load);loadSprite.sprite=tile;loadSprite.drawMode=SpriteDrawMode.Tiled;loadSprite.size=new Vector2(5,1);loadSprite.sortingLayerName="Ground Structure";loadSprite.color=new Color(.88f,.61f,.39f);
                GameObject chain=CreateMillhandControl(root.transform,winch,font,outline,"Lift works service chain","dropfield-service-load","SERVICE CARGO CHAIN",new Vector3(13,2.35f,0));var settings=new SerializedObject(chain.GetComponent<MillhandPullSwitch>());settings.FindProperty("movingLoad").objectReferenceValue=load.transform;settings.FindProperty("pulledLocalPosition").vector3Value=new Vector3(16.5f,4.5f,0);var reveals=settings.FindProperty("revealAfterPull");reveals.arraySize=1;reveals.GetArrayElementAtIndex(0).objectReferenceValue=chainCache;settings.ApplyModifiedProperties();
                CreateRailEncounter(root.transform,warrior,"Loading gang guard",new Vector3(-72.5f,4.25f,0),new Vector3(-73,4.4f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,thrower,"Trolley deck skirmisher",new Vector3(-64,6.25f,0),new Vector3(-64,6.4f,0),new Vector2(8,5),2,1f);
                CreateRailEncounter(root.transform,flyer,"Hanging crane scout",new Vector3(-43,12,0),new Vector3(-43,9.4f,0),new Vector2(10,6),2,2f);
                CreateRailEncounter(root.transform,warrior,"Cut service guard",new Vector3(-44,-.75f,0),new Vector3(-44,0,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,thrower,"Counterweight deck watch",new Vector3(-19,10.25f,0),new Vector3(-19,10.4f,0),new Vector2(8,5),2,1f);
                CreateRailEncounter(root.transform,flyer,"High lift patrol",new Vector3(-8,24,0),new Vector3(-8,21.8f,0),new Vector2(9,6),2,2f);
                CreateRailEncounter(root.transform,warrior,"Dispatch crane guard",new Vector3(5,23.25f,0),new Vector3(5,23.4f,0),new Vector2(8,5),1,1.7f);
                CreateRailEncounter(root.transform,thrower,"Maintenance floor guard",new Vector3(-1,4.25f,0),new Vector3(-1,4.4f,0),new Vector2(8,5),2,1f);
                CreateRailEncounter(root.transform,warrior,"Winch cargo guard",new Vector3(23,8.25f,0),new Vector3(23,8.4f,0),new Vector2(8,5),1,1.7f);
            }
            Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        Scene post=EditorSceneManager.OpenScene("Assets/Scenes/DropfieldWatchPost.unity",OpenSceneMode.Single);
        if(!post.GetRootGameObjects().Any(x=>x.name=="Lift Works passage")){
            GameObject root=NewObject("Lift Works passage",null,Vector3.zero);AddFreightDoor(root.transform,portal,new Vector3(-57,3.55f,0),new Vector3(-60.5f,2.8f,0),"DropfieldLiftWorks","DropfieldWatchPosttoDropfieldLiftWorks","DropfieldLiftWorkstoDropfieldWatchPost",false);
            CreateLabel(root.transform,"Lift works passage sign",new Vector3(-57,7.4f,0),"<color=#D4E7DE>LIFT WORKS</color>",font,outline,3.8f,10);EditorSceneManager.MarkSceneDirty(post);if(!EditorSceneManager.SaveScene(post))return;
        }
        var build=EditorBuildSettings.scenes.ToList();foreach(string target in new[]{path,landingPath}){int i=build.FindIndex(x=>x.path==target);if(i<0)build.Add(new EditorBuildSettingsScene(target,true));else build[i].enabled=true;}EditorBuildSettings.scenes=build.ToArray();EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Debug.Log("LIFT WORKS AUTHORED: broad industrial chamber, nine localized foes, horizontal trolley, counterweight lift, optional Millhand load and lower cut, Dispatch Landing refuge.");
    }
    private static void LiftWorksVista(Transform parent,Sprite art,Vector3 pos,float width,float height,bool flip){GameObject go=NewObject("Lift works freight panorama",parent,pos);var r=Undo.AddComponent<SpriteRenderer>(go);r.sprite=art;r.sortingLayerName="Background";r.sortingOrder=8;r.flipX=flip;r.color=new Color(.79f,.67f,.61f);go.transform.localScale=new Vector3(width/art.bounds.size.x,height/art.bounds.size.y,1);}
    private static void NewLiftWorksMover(Transform parent,Sprite tile,int layer,string name,Vector2 start,Vector2 end,float speed){
        var go=NewObject(name,parent,start);go.layer=layer;var sr=Undo.AddComponent<SpriteRenderer>(go);sr.sprite=tile;sr.drawMode=SpriteDrawMode.Tiled;sr.size=new Vector2(5,1);sr.sortingLayerName="Ground Structure";sr.sortingOrder=1;sr.color=new Color(.93f,.66f,.40f);var box=Undo.AddComponent<BoxCollider2D>(go);box.size=new Vector2(5,1);var body=Undo.AddComponent<Rigidbody2D>(go);body.bodyType=RigidbodyType2D.Kinematic;var move=Undo.AddComponent<MovingPlatform2D>(go);move.speed=speed;move.snapToFirstWaypointOnStart=true;move.waypoint1=NewObject(name+" start",parent,start).transform;move.waypoint2=NewObject(name+" end",parent,end).transform;
    }
    private static void CreateDropfieldVista(Transform parent,Sprite art,Vector3 pos,float width,float height,bool flip)
    {
        GameObject obj=NewObject("Original dropfield vista",parent,pos);var sr=Undo.AddComponent<SpriteRenderer>(obj);sr.sprite=art;
        sr.sortingLayerName="Background";sr.sortingOrder=8;sr.flipX=flip;sr.color=new Color(.80f,.83f,.86f);
        obj.transform.localScale=new Vector3(width/art.bounds.size.x,height/art.bounds.size.y,1);
    }

    [MenuItem("Tools/Room Design/Polish Dropfields Return Clearance")]
    private static void PolishDropfieldsReturnClearance()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Scene scene=EditorSceneManager.OpenScene("Assets/Scenes/DropfieldCrosswind.unity",OpenSceneMode.Single);
        Tilemap ground=scene.GetRootGameObjects().SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>();
        if(ground==null||!scene.GetRootGameObjects().Any(x=>x.name=="Dropfields - Crosswind Trenches"))return;
        Undo.RegisterCompleteObjectUndo(ground,"Open lower return between staggered terraces");
        ground.SetTile(new Vector3Int(21,8,0),null);ground.SetTile(new Vector3Int(21,6,0),null);
        TileBase support=ground.GetTile(new Vector3Int(19,4,0));if(support!=null){ground.SetTile(new Vector3Int(20,4,0),support);ground.SetTile(new Vector3Int(21,4,0),support);}
        RefreshSyrupCollision(ground);EditorSceneManager.MarkSceneDirty(scene);
        if(EditorSceneManager.SaveScene(scene))Debug.Log("Dropfields return clearance polished: staggered upper lip and lower descent remove a physical trap.");
    }


    [MenuItem("Tools/Room Design/Author Pancake King Arena")]
    private static void AuthorPancakeKingArena()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/DropfieldRoyalDispatch.unity", landingPath="Assets/Scenes/DropfieldDispatchLanding.unity";
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(landingPath)==null)return;
        Sprite vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png");
        Sprite king=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Enemies/RocketPack/Pancake Jetpack.png").OfType<Sprite>().FirstOrDefault();
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab"),rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||king==null||portal==null||rest==null||font==null||outline==null){Debug.LogError("Royal Dispatch assets missing.");return;}
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        Scene room=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=room.GetRootGameObjects();
        if(!roots.Any(r=>r.name=="Dropfields - Royal Dispatch"))
        {
            var old=roots.SingleOrDefault(r=>r.name=="Sky Archive");var ground=roots.SingleOrDefault(r=>r.name=="Ground")?.GetComponentInChildren<Tilemap>();
            var bounds=roots.SingleOrDefault(r=>r.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-87,3,0));
            Sprite tile=ground?.GetSprite(new Vector3Int(-64,0,0));
            if(old==null||ground==null||bounds==null||floor==null||wall==null||tile==null){Debug.LogError("Royal Dispatch template missing.");return;}
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author Royal Dispatch Arena");
            Undo.DestroyObjectImmediate(old);var root=NewObject("Dropfields - Royal Dispatch",null,Vector3.zero);
            RebuildFlatChapterTerrain(ground,bounds,floor,wall,-17);
            for(int x=-87;x<=-17;x++)ground.SetTile(new Vector3Int(x,12,0),null);
            RailLedge(ground,floor,-87,-17,16);
            for(int y=13;y<=16;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(-17,y,0),wall);}
            RailLedge(ground,floor,-65,-62,2);RailLedge(ground,floor,-38,-35,2);
            RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit royal dispatch arena");
            bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-16,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-16,17,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,17,0))});
            LiftWorksVista(root.transform,vista,new Vector3(-52,7,0),71,23,false);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),"DropfieldDispatchLanding","DropfieldRoyalDispatchtoDropfieldDispatchLanding","DropfieldDispatchLandingtoDropfieldRoyalDispatch",false);
            AddProofingBeacon(root.transform,rest,new Vector3(-75.5f,2.35f,0),"Royal dispatch retry beacon");
            CreateWarmLight(root.transform,new Vector3(-75.5f,4.4f,0),"Retry shelter lamp");
            CreateLabel(root.transform,"Royal Dispatch title",new Vector3(-77,7.8f,0),"<color=#F3C77A><b>ROYAL DISPATCH</b></color>\n<size=80%>Rest before entering the flight deck.</size>",font,outline,4.8f,13);
            CreateLabel(root.transform,"Flight deck instruction",new Vector3(-69,6.8f,0),"<color=#F3C77A>RED SIGNAL LAMPS</color>\n<size=76%>Bait the exhaust, dodge, then strike.</size>",font,outline,3.5f,12);
            GameObject left=CreateFlightBarrier(root.transform,tile,-67),right=CreateFlightBarrier(root.transform,tile,-33);
            NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Royal horizontal cargo deck",new Vector2(-60,4.5f),new Vector2(-50,4.5f),2.4f);
            NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Royal counterweight deck",new Vector2(-42,4.5f),new Vector2(-42,9.5f),1.8f);
            SpriteRenderer lamp0=CreateFlightLamp(root.transform,tile,font,outline,-59),lamp1=CreateFlightLamp(root.transform,tile,font,outline,-41);
            GameObject reward=NewObject("Second Wind flight harness",root.transform,new Vector3(-24.5f,2.4f,0));
            var trigger=Undo.AddComponent<BoxCollider2D>(reward);trigger.isTrigger=true;trigger.size=new Vector2(1.6f,2.5f);
            var rewardArt=NewObject("Flight harness token",reward.transform,reward.transform.position);
            var rr=Undo.AddComponent<SpriteRenderer>(rewardArt);rr.sprite=king;rr.sortingLayerName="NPCs";rr.sortingOrder=4;rr.color=new Color(.65f,1f,.92f);
            rewardArt.transform.localScale=Vector3.one*(1.7f/king.bounds.size.y);
            var item=Undo.AddComponent<SecondWindPickup>(reward);var itemData=new SerializedObject(item);itemData.FindProperty("requiredGauntletKey").stringValue=PancakeKingFlight.CompletionKey;itemData.ApplyModifiedProperties();
            CreateLabel(reward.transform,"Flight harness reward label",new Vector3(-24.5f,5.1f,0),"<color=#A7FAE3>FLIGHT HARNESS</color>\n<size=75%>Second Wind</size>",font,outline,3.7f,9);
            reward.SetActive(false);
            GameObject boss=NewObject("Pancake King",root.transform,new Vector3(-50,7.2f,0));
            boss.layer=LayerMask.NameToLayer("NPCs");var body=Undo.AddComponent<Rigidbody2D>(boss);body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;
            var box=Undo.AddComponent<BoxCollider2D>(boss);box.size=new Vector2(4.4f,3.7f);box.isTrigger=true;
            GameObject art=NewObject("Gilded flight harness prototype",boss.transform,boss.transform.position);
            var render=Undo.AddComponent<SpriteRenderer>(art);render.sprite=king;render.sortingLayerName="NPCs";render.sortingOrder=2;art.transform.localScale=Vector3.one*(3.9f/king.bounds.size.y);
            var fight=Undo.AddComponent<PancakeKingFlight>(boss);Undo.RecordObject(fight,"Configure royal flight");
            fight.hp=12;fight.contactDamage=0;
            var setting=new SerializedObject(fight);
            var gates=setting.FindProperty("arenaGates");gates.arraySize=2;gates.GetArrayElementAtIndex(0).objectReferenceValue=left;gates.GetArrayElementAtIndex(1).objectReferenceValue=right;
            var lamps=setting.FindProperty("lampIndicators");lamps.arraySize=2;lamps.GetArrayElementAtIndex(0).objectReferenceValue=lamp0;lamps.GetArrayElementAtIndex(1).objectReferenceValue=lamp1;
            setting.FindProperty("completionReward").objectReferenceValue=reward;setting.FindProperty("hoverY").floatValue=7.2f;setting.ApplyModifiedProperties();
            Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(room);if(!EditorSceneManager.SaveScene(room))return;
        }
        Scene landing=EditorSceneManager.OpenScene(landingPath,OpenSceneMode.Single);
        if(!landing.GetRootGameObjects().Any(r=>r.name=="Royal dispatch passage"))
        {
            var root=NewObject("Royal dispatch passage",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-57,3.55f,0),new Vector3(-60.5f,2.8f,0),"DropfieldRoyalDispatch","DropfieldDispatchLandingtoDropfieldRoyalDispatch","DropfieldRoyalDispatchtoDropfieldDispatchLanding",false);
            CreateLabel(root.transform,"Royal Dispatch sign",new Vector3(-57,7.4f,0),"<color=#F3C77A>ROYAL DISPATCH</color>",font,outline,3.8f,10);
            EditorSceneManager.MarkSceneDirty(landing);if(!EditorSceneManager.SaveScene(landing))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(x=>x.path==path);
        if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;
        EditorBuildSettings.scenes=build.ToArray();EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Debug.Log("ROYAL DISPATCH AUTHORED: two cargo decks, red signal lamp exhaust mechanic, retry beacon and victory-only flight harness.");
    }
    [MenuItem("Tools/Room Design/Polish Royal Dispatch Presentation")]
    private static void PolishRoyalDispatchPresentation()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/DropfieldRoyalDispatch.unity",OpenSceneMode.Single);
        var king=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<PancakeKingFlight>(true)).SingleOrDefault();
        if(king==null)return;
        Undo.RecordObject(king.transform,"Lower flight deck hover into view");
        king.transform.position=new Vector3(king.transform.position.x,7.2f,0);
        var data=new SerializedObject(king);data.FindProperty("hoverY").floatValue=7.2f;data.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("Royal Dispatch presentation polished: lower hover, readable red lenses, hero rendered in front and separated boss HUD.");
    }

    [MenuItem("Tools/Room Design/Polish Royal Dispatch Boarding")]
    private static void PolishRoyalDispatchBoarding()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/DropfieldRoyalDispatch.unity",OpenSceneMode.Single);
        var movers=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<MovingPlatform2D>(true)).Where(x=>x.name=="Royal horizontal cargo deck"||x.name=="Royal counterweight deck").ToArray();
        if(movers.Length!=2)return;
        foreach(var mover in movers)
        {
            Undo.RecordObject(mover.transform,"Adjust boarding clearance");
            Undo.RecordObject(mover.waypoint1,"Adjust boarding terminal");
            var start=mover.waypoint1.position;start.y=4.5f;mover.waypoint1.position=start;mover.transform.position=start;
            if(mover.name=="Royal horizontal cargo deck"){Undo.RecordObject(mover.waypoint2,"Adjust horizontal deck height");var end=mover.waypoint2.position;end.y=4.5f;mover.waypoint2.position=end;}
        }
        EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("Royal Dispatch boarding polished: both lower terminals reachable from existing two-unit steps; floor remains traversable.");
    }
    private static GameObject CreateFlightBarrier(Transform parent,Sprite tile,float x)
    {
        GameObject gate=NewObject("Royal flight arena barrier",parent,new Vector3(x,8.5f,0));
        gate.layer=LayerMask.NameToLayer("Ground");var box=Undo.AddComponent<BoxCollider2D>(gate);box.size=new Vector2(1,15);
        for(int y=1;y<16;y++)
        {
            var beam=NewObject("Royal barrier beam",gate.transform,new Vector3(x,y+.5f,0));
            var sr=Undo.AddComponent<SpriteRenderer>(beam);sr.sprite=tile;sr.sortingLayerName="Ground Structure";sr.color=new Color(.86f,.56f,.27f);beam.transform.localScale=new Vector3(1/tile.bounds.size.x,1/tile.bounds.size.y,1);
        }
        gate.SetActive(false);return gate;
    }
    private static SpriteRenderer CreateFlightLamp(Transform parent,Sprite tile,TMP_FontAsset font,Material outline,float x)
    {
        var stand=NewObject("Red flight signal lamp",parent,new Vector3(x,3.0f,0));
        var baseArt=Undo.AddComponent<SpriteRenderer>(stand);baseArt.sprite=tile;baseArt.color=new Color(.68f,.47f,.24f);baseArt.sortingLayerName="Background";baseArt.sortingOrder=10;
        stand.transform.localScale=new Vector3(.75f/tile.bounds.size.x,3.25f/tile.bounds.size.y,1);
        var glowing=NewObject("Powered red signal",parent,new Vector3(x,4.6f,0));var sr=Undo.AddComponent<SpriteRenderer>(glowing);
        sr.sprite=tile;sr.color=new Color(1f,.13f,.09f);sr.sortingLayerName="Foreground";sr.sortingOrder=2;
        glowing.transform.localScale=new Vector3(1.6f/tile.bounds.size.x,1.05f/tile.bounds.size.y,1);
        CreateLabel(parent,"Signal lamp marker",new Vector3(x,6.2f,0),"<color=#FF9570>RED LAMP</color>",font,outline,3.3f,4.5f);
        return sr;
    }



    [MenuItem("Tools/Room Design/Author Windspan and Return Shortcut")]
    private static void AuthorWindspan()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/DropfieldWindspan.unity",royalPath="Assets/Scenes/DropfieldRoyalDispatch.unity";
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(royalPath)==null)return;
        Sprite vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PancakeDropfieldsBackdrop.png"),winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab"),rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab"),coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab"),thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab"),flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||winch==null||portal==null||rest==null||coin==null||warrior==null||thrower==null||flyer==null||font==null||outline==null){Debug.LogError("Missing Windspan assets");return;}
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        Scene room=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=room.GetRootGameObjects();
        if(!roots.Any(r=>r.name=="Dropfields - Windspan"))
        {
            var old=roots.SingleOrDefault(r=>r.name=="Sky Archive");var ground=roots.SingleOrDefault(r=>r.name=="Ground")?.GetComponentInChildren<Tilemap>();
            var bounds=roots.SingleOrDefault(r=>r.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-87,3,0));Sprite tile=ground?.GetSprite(new Vector3Int(-64,0,0));
            if(old==null||ground==null||bounds==null||floor==null||wall==null||tile==null){Debug.LogError("Missing Windspan template");return;}
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author original Windspan causeway");Undo.DestroyObjectImmediate(old);
            GameObject root=NewObject("Dropfields - Windspan",null,Vector3.zero);RebuildFlatChapterTerrain(ground,bounds,floor,wall,32);
            for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,32,31);
            for(int y=13;y<=31;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
            // The first crossing has a survivable catch trench and a staircase back to the launch ledge.
            for(int x=-51;x<=-41;x++)ground.SetTile(new Vector3Int(x,0,0),null);
            RailLedge(ground,floor,-51,-41,-3);for(int y=-3;y<=0;y++){ground.SetTile(new Vector3Int(-52,y,0),wall);ground.SetTile(new Vector3Int(-40,y,0),wall);}
            RailLedge(ground,floor,-51,-48,-1);
            RailLedge(ground,floor,-75,-70,2);RailLedge(ground,floor,-67,-62,4);RailLedge(ground,floor,-59,-52,6);RailLedge(ground,floor,-43,-37,6);
            // Far upper route twists around a high optional reward before reaching the return lift.
            RailLedge(ground,floor,-34,-28,8);RailLedge(ground,floor,-25,-20,10);RailLedge(ground,floor,-17,-12,12);RailLedge(ground,floor,-9,-5,14);
            RailLedge(ground,floor,-2,4,12);RailLedge(ground,floor,7,12,10);RailLedge(ground,floor,15,21,12);RailLedge(ground,floor,24,31,14);
            // Lower service return. The main shutter stays released, so the taught burst is not repeatedly required.
            RailLedge(ground,floor,-35,-30,2);RailLedge(ground,floor,-27,-22,4);RailLedge(ground,floor,-19,-14,2);RailLedge(ground,floor,-9,-4,4);
            RailLedge(ground,floor,1,6,2);RailLedge(ground,floor,11,16,4);RailLedge(ground,floor,21,26,2);
            RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit Windspan confiner");
            bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,32,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,32,0))});
            CreateDropfieldVista(root.transform,vista,new Vector3(-57,13,0),60,38,false);CreateDropfieldVista(root.transform,vista,new Vector3(3,13,0),60,38,true);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),"DropfieldRoyalDispatch","DropfieldWindspantoDropfieldRoyalDispatch","DropfieldRoyalDispatchtoDropfieldWindspan",false);
            AddFreightDoor(root.transform,portal,new Vector3(29,17.55f,0),new Vector3(30.5f,16.8f,0),"Castle2","DropfieldWindspantoCastle2","Castle2toDropfieldWindspan",false);
            SetRegionDoorRequirement(root,"Castle2",WindspanReturnControl.PermitItemName);
            AddProofingBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Windspan arrival beacon");
            AddProofingBeacon(root.transform,rest,new Vector3(-55,8.35f,0),"Windspan launch recovery beacon");
            AddProofingBeacon(root.transform,rest,new Vector3(-29.5f,10.35f,0),"Windspan ridge beacon");
            AddProofingBeacon(root.transform,rest,new Vector3(27.1f,16.35f,0),"Windspan return landing beacon");
            GameObject shutter=CreateWindspanShutter(root.transform,tile,-39);
            Vector3 receiverPos=new Vector3(-46.5f,10.8f,0);var receiver=NewObject("Windspan burst receiver",root.transform,receiverPos);
            var trigger=Undo.AddComponent<BoxCollider2D>(receiver);trigger.isTrigger=true;trigger.size=new Vector2(4.7f,4.6f);
            var frame=new[]{CreateWindspanFrame(receiver.transform,tile,new Vector3(-2.35f,0),new Vector2(.25f,4.6f)),CreateWindspanFrame(receiver.transform,tile,new Vector3(2.35f,0),new Vector2(.25f,4.6f)),CreateWindspanFrame(receiver.transform,tile,new Vector3(0,2.3f),new Vector2(4.7f,.25f)),CreateWindspanFrame(receiver.transform,tile,new Vector3(0,-2.3f),new Vector2(4.7f,.25f))};
            var indicator=CreateLabel(receiver.transform,"Windspan receiver instruction",new Vector3(-46.5f,14.1f,0),"<color=#A7FAE3>BURST RECEIVER</color>",font,outline,3.7f,11).GetComponent<TextMeshPro>();
            var latch=Undo.AddComponent<WindspanBurstReceiver>(receiver);var receiverSettings=new SerializedObject(latch);receiverSettings.FindProperty("shutter").objectReferenceValue=shutter;receiverSettings.FindProperty("statusLabel").objectReferenceValue=indicator;
            var lights=receiverSettings.FindProperty("indicators");lights.arraySize=frame.Length;for(int i=0;i<frame.Length;i++)lights.GetArrayElementAtIndex(i).objectReferenceValue=frame[i];receiverSettings.ApplyModifiedProperties();
            CreateLabel(root.transform,"Windspan title",new Vector3(-76.5f,7.7f,0),"<color=#F3C77A><b>WINDSPAN</b></color>\n<size=80%>Cross the exposed freight causeway.</size>",font,outline,4.8f,13);
            CreateLabel(root.transform,"Launch instruction",new Vector3(-55.5f,12.8f,0),"<color=#A7FAE3>SECOND WIND</color>\n<size=76%>Jump. Air Dash. Dash again.</size>",font,outline,3.9f,11);
            CreateLabel(root.transform,"Catch trench instruction",new Vector3(-47.2f,3.0f,0),"<color=#D4E7DE>RECOVERY CUT</color>\n<size=75%>Climb west and try again.</size>",font,outline,3.3f,9);
            CreateLabel(root.transform,"Ridge marker",new Vector3(-29.5f,15.5f,0),"<color=#F3C77A>FREIGHT RIDGE</color>",font,outline,3.7f,10);
            CreateLabel(root.transform,"Upper archive marker",new Vector3(-7.5f,20,0),"<color=#F3C77A>HIGHWAY WATCH SHELF</color>",font,outline,3.7f,11);
            CreateLabel(root.transform,"Lower service marker",new Vector3(-6.2f,9.0f,0),"<color=#D4E7DE>MAINTENANCE RETURN</color>",font,outline,3.4f,11);
            var high=InstantiatePrefab(coin,root.transform,new Vector3(-7,16.25f,0));high.name="Windspan high cache";ConfigureWindspanCache(high,"windspan-high-cache",20);
            var low=InstantiatePrefab(coin,root.transform,new Vector3(-6.2f,6.25f,0));low.name="Windspan maintenance cache";ConfigureWindspanCache(low,"windspan-maintenance-cache",14);
            var catchReward=InstantiatePrefab(coin,root.transform,new Vector3(-45,-.75f,0));catchReward.name="Windspan catch cut cache";ConfigureWindspanCache(catchReward,"windspan-catch-cache",8);
            GameObject terminal=NewObject("Windspan return lift control",root.transform,new Vector3(24.8f,16.35f,0));
            var terminalArt=NewObject("Return lift winch",terminal.transform,new Vector3(24.8f,16.4f,0));var sr=Undo.AddComponent<SpriteRenderer>(terminalArt);sr.sprite=winch;sr.sortingLayerName="Foreground";sr.sortingOrder=0;terminalArt.transform.localScale=Vector3.one*(1.8f/winch.bounds.size.y);
            var terminalLabel=CreateLabel(terminal.transform,"Return lift control instruction",new Vector3(24.6f,20f,0),"<color=#F3C77A>RETURN LIFT</color>",font,outline,3.7f,10).GetComponent<TextMeshPro>();
            var control=Undo.AddComponent<WindspanReturnControl>(terminal);var controlSettings=new SerializedObject(control);controlSettings.FindProperty("statusLabel").objectReferenceValue=terminalLabel;controlSettings.ApplyModifiedProperties();
            CreateRailEncounter(root.transform,warrior,"Windspan approach guard",new Vector3(-73,4.25f,0),new Vector3(-73,4.4f,0),new Vector2(8,5),1,1.6f);
            CreateRailEncounter(root.transform,thrower,"Windspan west scout",new Vector3(-64,6.25f,0),new Vector3(-64,6.4f,0),new Vector2(7,4.5f),2,1f);
            CreateRailEncounter(root.transform,warrior,"Windspan ridge sentry",new Vector3(-31.5f,10.25f,0),new Vector3(-31.5f,10.4f,0),new Vector2(7,5),1,1.6f);
            CreateRailEncounter(root.transform,thrower,"Highway crossfire",new Vector3(-22,12.25f,0),new Vector3(-22,12.4f,0),new Vector2(8,5),2,1f);
            CreateRailEncounter(root.transform,flyer,"Highway flight scout",new Vector3(-9,20.5f,0),new Vector3(-9,17.3f,0),new Vector2(10,7),2,2f);
            CreateRailEncounter(root.transform,warrior,"Windspan east ledge guard",new Vector3(10,12.25f,0),new Vector3(10,12.4f,0),new Vector2(8,5),1,1.7f);
            CreateRailEncounter(root.transform,thrower,"Windspan maintenance gunner",new Vector3(-8,6.25f,0),new Vector3(-8,6.4f,0),new Vector2(8,5),2,1f);
            CreateRailEncounter(root.transform,warrior,"Windspan lower patrol",new Vector3(13,6.25f,0),new Vector3(13,6.4f,0),new Vector2(8,5),1,1.6f);
            CreateRailEncounter(root.transform,flyer,"Freight lift air watch",new Vector3(20,17f,0),new Vector3(19,15,0),new Vector2(8,7),2,2f);
            foreach(var p in new[]{new Vector3(-78,4.4f,0),new Vector3(-55,10.4f,0),new Vector3(-29.5f,12.4f,0),new Vector3(27.1f,18.4f,0)})CreateWarmLight(root.transform,p,"Windspan signal lamp");
            Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(room);if(!EditorSceneManager.SaveScene(room))return;
        }
        Scene royal=EditorSceneManager.OpenScene(royalPath,OpenSceneMode.Single);
        if(!royal.GetRootGameObjects().Any(r=>r.name=="Windspan passage"))
        {
            GameObject root=NewObject("Windspan passage",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-20.3f,3.55f,0),new Vector3(-23.4f,2.8f,0),"DropfieldWindspan","DropfieldRoyalDispatchtoDropfieldWindspan","DropfieldWindspantoDropfieldRoyalDispatch",false);
            SetRegionDoorRequirement(root,"DropfieldWindspan",PlayerData.SecondWindItemName);
            CreateLabel(root.transform,"Windspan sign",new Vector3(-20.8f,7.4f,0),"<color=#A7FAE3>WINDSPAN</color>",font,outline,3.8f,9);
            EditorSceneManager.MarkSceneDirty(royal);if(!EditorSceneManager.SaveScene(royal))return;
        }
        Scene castle=EditorSceneManager.OpenScene("Assets/Scenes/Castle2.unity",OpenSceneMode.Single);
        if(!castle.GetRootGameObjects().Any(r=>r.name=="Windspan return lift"))
        {
            // Western standing shelf: between existing beacon and aerial zone; no changes to legacy terrain or links.
            var legacyGround=castle.GetRootGameObjects().SingleOrDefault(r=>r.name=="Ground")?.GetComponentInChildren<Tilemap>();
            if(legacyGround==null||!legacyGround.HasTile(new Vector3Int(-71,0,0))||!legacyGround.HasTile(new Vector3Int(-74,0,0))){Debug.LogError("Crossroads return shelf no longer matches the inspected geometry.");return;}
            var root=NewObject("Windspan return lift",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-70.8f,3.55f,0),new Vector3(-73.7f,2.8f,0),"DropfieldWindspan","Castle2toDropfieldWindspan","DropfieldWindspantoCastle2",false);
            SetRegionDoorRequirement(root,"DropfieldWindspan",WindspanReturnControl.PermitItemName);
            CreateLabel(root.transform,"Windspan return lift sign",new Vector3(-70.8f,7.4f,0),"<color=#A7FAE3>WINDS PAN FREIGHT LIFT</color>".Replace("WINDS PAN","WINDSPAN"),font,outline,3.6f,9);
            EditorSceneManager.MarkSceneDirty(castle);if(!EditorSceneManager.SaveScene(castle))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(x=>x.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;
        EditorBuildSettings.scenes=build.ToArray();EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
        Debug.Log("WINDSPAN AUTHORED: recoverable burst receiver crossing, shutter, nine local foes, high and lower routes, three caches, and two-way Crossroads freight shortcut.");
    }
    [MenuItem("Tools/Room Design/Polish Windspan Fixed Caches")]
    private static void PolishWindspanFixedCaches()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/DropfieldWindspan.unity",OpenSceneMode.Single);
        var caches=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<CoinPickup>(true)).Where(c=>c.gameObject.name=="Windspan high cache"||c.gameObject.name=="Windspan maintenance cache"||c.gameObject.name=="Windspan catch cut cache").ToArray();
        if(caches.Length!=3)return;
        foreach(var cache in caches)SetFixedWindspanCache(cache.gameObject);
        EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("Windspan fixed caches now use stable, nonblocking trigger collection; original dropped coins unchanged.");
    }
    private static void ConfigureWindspanCache(GameObject coin,string id,int value)
    {
        ConfigureRegionCoin(coin,id,value);SetFixedWindspanCache(coin);
    }
    private static void SetFixedWindspanCache(GameObject coin)
    {
        var body=coin.GetComponent<Rigidbody2D>();var collider=coin.GetComponent<Collider2D>();
        Undo.RecordObject(body,"Keep authored Windspan cache fixed");body.bodyType=RigidbodyType2D.Kinematic;body.gravityScale=0;body.constraints=RigidbodyConstraints2D.FreezeAll;
        Undo.RecordObject(collider,"Make fixed cache nonblocking");collider.isTrigger=true;
        PrefabUtility.RecordPrefabInstancePropertyModifications(body);PrefabUtility.RecordPrefabInstancePropertyModifications(collider);
    }
    private static GameObject CreateWindspanShutter(Transform parent,Sprite tile,float x)
    {
        var gate=NewObject("Windspan physical shutter",parent,new Vector3(x,13.5f,0));gate.layer=LayerMask.NameToLayer("Ground");
        var box=Undo.AddComponent<BoxCollider2D>(gate);box.size=new Vector2(.9f,35);
        for(int y=-4;y<31;y++){var segment=NewObject("Windspan shutter panel",gate.transform,new Vector3(x,y+.5f,0));var sr=Undo.AddComponent<SpriteRenderer>(segment);sr.sprite=tile;sr.sortingLayerName="Ground Structure";sr.color=new Color(.30f,.66f,.70f);segment.transform.localScale=new Vector3(.9f/tile.bounds.size.x,1f/tile.bounds.size.y,1);}
        return gate;
    }
    private static SpriteRenderer CreateWindspanFrame(Transform parent,Sprite tile,Vector3 offset,Vector2 size)
    {
        var obj=NewObject("Burst receiver frame",parent,parent.position+offset);
        var sr=Undo.AddComponent<SpriteRenderer>(obj);sr.sprite=tile;sr.sortingLayerName="Foreground";sr.sortingOrder=3;sr.color=new Color(.23f,.86f,.94f);
        obj.transform.localScale=new Vector3(size.x/tile.bounds.size.x,size.y/tile.bounds.size.y,1);return sr;
    }


    [MenuItem("Tools/Room Design/Author Harvestworks Receiving Hall")]
    private static void AuthorHarvestworksReceiving()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string hall="HarvestReceivingHall",office="HarvestInspectionOffice",wind="DropfieldWindspan";
        const string hallPath="Assets/Scenes/HarvestReceivingHall.unity",officePath="Assets/Scenes/HarvestInspectionOffice.unity",windPath="Assets/Scenes/DropfieldWindspan.unity";
        Sprite vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png"),inspectorArt=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PressureRegulator.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab"),rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab"),coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab"),thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab"),flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab"),slime=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Syrup Slime.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        Sprite beaconArt=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        if(vista==null||inspectorArt==null||portal==null||rest==null||coin==null||warrior==null||thrower==null||flyer==null||slime==null||font==null||outline==null||beaconArt==null){Debug.LogError("Harvestworks assets are missing.");return;}
        foreach(string path in new[]{hallPath,officePath})
        {
            bool safe=path==officePath;string rootName=safe?"Harvestworks - Inspection Office":"Harvestworks - Receiving Hall";
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
            if(roots.Any(r=>r.name==rootName))continue;
            var old=roots.SingleOrDefault(r=>r.name=="Sky Archive");
            var ground=roots.SingleOrDefault(r=>r.name=="Ground")?.GetComponentInChildren<Tilemap>();
            var bounds=roots.SingleOrDefault(r=>r.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-87,3,0));
            Sprite tile=ground?.GetSprite(new Vector3Int(-64,0,0));
            if(old==null||ground==null||bounds==null||floor==null||wall==null||tile==null){Debug.LogError("Harvestworks scene template invalid.");return;}
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author original Harvestworks room");
            Undo.DestroyObjectImmediate(old);var root=NewObject(rootName,null,Vector3.zero);
            RebuildFlatChapterTerrain(ground,bounds,floor,wall,safe?-61:32);
            if(safe)
            {
                CreateHarvestBackdrop(root.transform,vista,new Vector3(-74,6.0f,0),28,18,false);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),hall,"HarvestInspectionOfficetoHarvestReceivingHall","HarvestReceivingHalltoHarvestInspectionOffice",false);
                AddHarvestBeacon(root.transform,rest,new Vector3(-70,2.35f,0),"Inspection refuge rest",true,beaconArt,font,outline);
                CreateWarmLight(root.transform,new Vector3(-70,4.4f,0),"Inspection shelter lamp");
                CreateLabel(root.transform,"Inspection title",new Vector3(-73,7.2f,0),"<color=#E8D99E><b>INSPECTION OFFICE</b></color>\n<size=76%>Rest beyond the sorting line.</size>",font,outline,4.4f,12);
                var cache=InstantiatePrefab(coin,root.transform,new Vector3(-65,2.74f,0));cache.name="Inspection office cache";ConfigureWindspanCache(cache,"harvestworks-inspection-office-cache",12);
            }
            else
            {
                for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);
                RailLedge(ground,floor,-87,32,33);for(int y=13;y<=33;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
                // Deliberate main upper route: two belt decks, three clear alternating ascents.
                RailLedge(ground,floor,-77,-72,2);RailLedge(ground,floor,-69,-63,4);RailLedge(ground,floor,-60,-42,6);
                RailLedge(ground,floor,-39,-34,8);RailLedge(ground,floor,-31,-24,10);RailLedge(ground,floor,-21,-5,12);
                RailLedge(ground,floor,-2,4,14);RailLedge(ground,floor,7,13,16);RailLedge(ground,floor,16,22,18);RailLedge(ground,floor,25,31,20);
                // Lower route, maintenance cut, local cover and optional side shelf.
                for(int x=-40;x<=-30;x++)ground.SetTile(new Vector3Int(x,0,0),null);
                RailLedge(ground,floor,-40,-30,-3);for(int y=-3;y<=0;y++){ground.SetTile(new Vector3Int(-41,y,0),wall);ground.SetTile(new Vector3Int(-29,y,0),wall);}
                RailLedge(ground,floor,-40,-37,-1);RailLedge(ground,floor,-33,-30,-1);
                RailLedge(ground,floor,-59,-53,2);RailLedge(ground,floor,-50,-44,2);RailLedge(ground,floor,-27,-22,2);
                RailLedge(ground,floor,-19,-14,2);RailLedge(ground,floor,-9,-3,2);RailLedge(ground,floor,1,6,2);
                RailLedge(ground,floor,11,17,2);RailLedge(ground,floor,21,26,2);
                RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit Harvestworks confiner");
                bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,34,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,34,0))});
                CreateHarvestBackdrop(root.transform,vista,new Vector3(-57,14,0),60,39,false);CreateHarvestBackdrop(root.transform,vista,new Vector3(3,14,0),60,39,true);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),wind,"HarvestReceivingHalltoDropfieldWindspan","DropfieldWindspantoHarvestReceivingHall",false);
                SetRegionDoorRequirement(root,wind,WindspanReturnControl.PermitItemName);
                AddFreightDoor(root.transform,portal,new Vector3(29,23.55f,0),new Vector3(30.5f,22.8f,0),office,"HarvestReceivingHalltoHarvestInspectionOffice","HarvestInspectionOfficetoHarvestReceivingHall",false);
                AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Receiving hall rest",true,beaconArt,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(-36.5f,10.35f,0),"First sorter recovery",false,beaconArt,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(28.7f,22.35f,0),"Inspection landing rest",true,beaconArt,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(-24.5f,4.35f,0),"Service trench recovery",false,beaconArt,font,outline);
                CreateHarvestBelt(root.transform,tile,-59.6f,-41.4f,7f,3.0f,"Feed conveyor");
                CreateHarvestBelt(root.transform,tile,-20.6f,-4.4f,13f,-2.8f,"Reverse sorter conveyor");
                CreateHarvestPress(root.transform,tile,-48.5f,7f,"Feed stamp press",.4f);
                CreateHarvestPress(root.transform,tile,-11.5f,13f,"Reverse stamp press",1.65f);
                CreateLabel(root.transform,"Receiving hall title",new Vector3(-79,7.2f,0),"<color=#E8D99E><b>HARVESTWORKS</b></color>\n<size=76%>Receiving Hall - reach the inspection office.</size>",font,outline,4.6f,11);
                CreateLabel(root.transform,"Feed conveyor title",new Vector3(-55.5f,11f,0),"<color=#B2F2D8><b>FEED CONVEYOR - EAST</b></color>\n<size=76%>Move with the belt; jump clear of presses.</size>",font,outline,3.9f,10);
                CreateLabel(root.transform,"Reverse conveyor title",new Vector3(-17,17f,0),"<color=#B2F2D8><b>REVERSE SORTER - WEST</b></color>\n<size=76%>Walk against the belt or use your momentum.</size>",font,outline,3.9f,10);
                CreateLabel(root.transform,"Press safety sign",new Vector3(-48.5f,13.1f,0),"<color=#F5C078>AMBER: WARNING   RED: PRESS DOWN</color>",font,outline,3.2f,13);
                CreateLabel(root.transform,"Inspector hint",new Vector3(10,21.5f,0),"<color=#F5C078>INSPECTOR</color>\n<size=76%>Wait for the green hatch.</size>",font,outline,3.5f,8);
                CreateRailEncounter(root.transform,warrior,"Receiving gate patrol",new Vector3(-74,4.25f,0),new Vector3(-74,4.4f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,thrower,"Feed deck lookout",new Vector3(-65,6.25f,0),new Vector3(-65,6.4f,0),new Vector2(7,5),2,1f);
                CreateRailEncounter(root.transform,flyer,"Receiving hall flight scout",new Vector3(-34,16,0),new Vector3(-34,11,0),new Vector2(9,7),2,2f);
                CreateRailEncounter(root.transform,warrior,"Sorter approach guard",new Vector3(-27,12.25f,0),new Vector3(-27,12.4f,0),new Vector2(7,5),1,1.6f);
                CreateHarvestInspector(root.transform,inspectorArt,"High inspection automaton",new Vector3(10,18.3f,0),new Vector3(10,18.4f,0),new Vector2(8,6));
                CreateRailEncounter(root.transform,thrower,"Upper office lookout",new Vector3(19,20.25f,0),new Vector3(19,20.4f,0),new Vector2(8,5),2,1f);
                CreateRailEncounter(root.transform,slime,"Service channel crawler",new Vector3(-46,4.25f,0),new Vector3(-46,3.4f,0),new Vector2(8,5),1,1.3f);
                CreateHarvestInspector(root.transform,inspectorArt,"Lower inspection automaton",new Vector3(4,4.3f,0),new Vector3(4,4.4f,0),new Vector2(8,6));
                CreateRailEncounter(root.transform,warrior,"Maintenance patrol",new Vector3(14,4.25f,0),new Vector3(14,4.4f,0),new Vector2(8,5),1,1.6f);
                var low=InstantiatePrefab(coin,root.transform,new Vector3(-35.5f,-.26f,0));low.name="Maintenance cut cache";ConfigureWindspanCache(low,"harvestworks-maintenance-cut",10);
                var high=InstantiatePrefab(coin,root.transform,new Vector3(-8.5f,14.74f,0));high.name="Reverse sorter cache";ConfigureWindspanCache(high,"harvestworks-sorter-cache",22);
                var east=InstantiatePrefab(coin,root.transform,new Vector3(15.5f,4.74f,0));east.name="Inspection shelf cache";ConfigureWindspanCache(east,"harvestworks-inspection-shelf",14);
                foreach(var point in new[]{new Vector3(-78,4.5f,0),new Vector3(-36.5f,12.5f,0),new Vector3(-24.5f,6.5f,0),new Vector3(28.7f,24.5f,0)})CreateWarmLight(root.transform,point,"Harvestworks signal lamp");
            }
            Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var from=EditorSceneManager.OpenScene(windPath,OpenSceneMode.Single);
        if(!from.GetRootGameObjects().Any(g=>g.name=="Harvestworks entry passage"))
        {
            var root=NewObject("Harvestworks entry passage",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(29,3.55f,0),new Vector3(27.8f,2.8f,0),hall,"DropfieldWindspantoHarvestReceivingHall","HarvestReceivingHalltoDropfieldWindspan",false);
            SetRegionDoorRequirement(root,hall,WindspanReturnControl.PermitItemName);
            CreateLabel(root.transform,"Harvestworks lift sign",new Vector3(28.6f,7.4f,0),"<color=#E8D99E>HARVESTWORKS FREIGHT</color>",font,outline,3.5f,8);
            EditorSceneManager.MarkSceneDirty(from);if(!EditorSceneManager.SaveScene(from))return;
        }
        var build=EditorBuildSettings.scenes.ToList();foreach(string path in new[]{hallPath,officePath}){int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;}
        EditorBuildSettings.scenes=build.ToArray();EditorSceneManager.OpenScene(hallPath,OpenSceneMode.Single);
        Debug.Log("HARVESTWORKS AUTHORED: receiving hall and safe inspection office; two grounded conveyors, two timed presses, nine local enemies, new inspector species, four caches and reciprocal Windspan link.");
    }
    [MenuItem("Tools/Room Design/Polish Harvestworks Preview")]
    private static void PolishHarvestworksPreview()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        Sprite art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Material material=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        int count=0;
        foreach(string path in new[]{"Assets/Scenes/HarvestReceivingHall.unity","Assets/Scenes/HarvestInspectionOffice.unity"})
        {
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);Physics2D.SyncTransforms();
            foreach(var cp in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Checkpoint>(true)))
            {
                if(!CheckpointBeaconVisual.ConfigureEditorPreview(cp,art,font,material))continue;
                foreach(string child in new[]{CheckpointBeaconVisual.BeaconChildName,CheckpointBeaconVisual.LabelChildName})
                {
                    var t=cp.transform.Find(child);if(t==null)continue;
                    foreach(var c in t.GetComponents<Component>())if(c!=null&&PrefabUtility.IsPartOfPrefabInstance(c))PrefabUtility.RecordPrefabInstancePropertyModifications(c);
                }
                count++;
            }
            foreach(var label in scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<TextMeshPro>(true)))
            {
                if(label.name=="Feed conveyor title"){label.text=label.text.Replace("FEED CONVEYOR &gt;","FEED CONVEYOR - EAST");EditorUtility.SetDirty(label);}
                if(label.name=="Reverse conveyor title"){label.text=label.text.Replace("&lt; REVERSE SORTER","REVERSE SORTER - WEST");EditorUtility.SetDirty(label);}
            }
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        EditorSceneManager.OpenScene("Assets/Scenes/HarvestReceivingHall.unity",OpenSceneMode.Single);
        Debug.Log("HARVESTWORKS PREVIEW POLISHED: "+count+" correctly aligned authored beacons and direction signs.");
    }
    [MenuItem("Tools/Room Design/Author Harvestworks Stamping Gallery")]
    private static void AuthorHarvestStampingGallery()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string gallery="HarvestStampingGallery",outlet="HarvestServiceOutlet",office="HarvestInspectionOffice",tunnel="SyrupworksServiceTunnel";
        string PathFor(string name)=>"Assets/Scenes/"+name+".unity";
        Sprite vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png"),inspectorArt=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PressureRegulator.png"),winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab"),rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab"),coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab"),thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab"),flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab"),slime=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Syrup Slime.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        Sprite beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        if(vista==null||inspectorArt==null||winch==null||portal==null||rest==null||coin==null||warrior==null||thrower==null||flyer==null||slime==null||font==null||outline==null||beacon==null){Debug.LogError("Stamping Gallery assets missing.");return;}
        foreach(string n in new[]{gallery,outlet})
        {
            string path=PathFor(n);bool safe=n==outlet;string name=safe?"Harvestworks - Service Outlet":"Harvestworks - Stamping Gallery";
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();if(roots.Any(g=>g.name==name))continue;
            var old=roots.SingleOrDefault(g=>g.name=="Sky Archive");var ground=roots.SingleOrDefault(g=>g.name=="Ground")?.GetComponentInChildren<Tilemap>();var bounds=roots.SingleOrDefault(g=>g.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-87,3,0));Sprite tile=ground?.GetSprite(new Vector3Int(-64,0,0));
            if(old==null||ground==null||bounds==null||floor==null||wall==null||tile==null){Debug.LogError("Stamping Gallery room template invalid.");return;}
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author "+name);Undo.DestroyObjectImmediate(old);var root=NewObject(name,null,Vector3.zero);
            RebuildFlatChapterTerrain(ground,bounds,floor,wall,safe?-54:24);
            if(safe)
            {
                CreateHarvestBackdrop(root.transform,vista,new Vector3(-70,5,0),35,18,false);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),gallery,outlet+"to"+gallery,gallery+"to"+outlet,false);
                AddFreightDoor(root.transform,portal,new Vector3(-57.4f,3.55f,0),new Vector3(-61,2.8f,0),tunnel,outlet+"to"+tunnel,tunnel+"to"+outlet,false);
                SetRegionDoorRequirement(root,tunnel,HarvestMachineControl.ShortcutItem);
                AddHarvestBeacon(root.transform,rest,new Vector3(-75,2.35f,0),"Service refuge rest",true,beacon,font,outline);
                CreateLabel(root.transform,"Service outlet title",new Vector3(-76,7.9f,0),"<color=#E8D99E><b>SERVICE OUTLET</b></color>\n<size=76%>A quiet return passage to the Syrupworks.</size>",font,outline,4.5f,13);
                var control=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(-65.5f,2.35f,0),"Service outlet switch","SERVICE OUTLET WINCH",HarvestMachineControl.ShortcutItem,HarvestMachineControl.CutoffItem);
                control.readyText="E / north: authorize Syrupworks return.";control.doneText="Syrupworks shortcut open.";
                var cache=InstantiatePrefab(coin,root.transform,new Vector3(-70.5f,2.74f,0));cache.name="Service outlet cache";ConfigureWindspanCache(cache,"harvestworks-outlet-cache",12);
                foreach(var p in new[]{new Vector3(-75,4.5f,0),new Vector3(-65.5f,4.6f,0)})CreateWarmLight(root.transform,p,"Service outlet lamp");
            }
            else
            {
                // A full switchback: the lower east-bound feed line reverses around
                // the east gallery and climbs the high west-bound control decks.
                for(int x=-87;x<=24;x++)ground.SetTile(new Vector3Int(x,12,0),null);
                RailLedge(ground,floor,-87,24,49);for(int y=13;y<=49;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(24,y,0),wall);}
                RailLedge(ground,floor,-77,-71,2);RailLedge(ground,floor,-69,-62,4);RailLedge(ground,floor,-60,-42,6);
                RailLedge(ground,floor,-39,-33,8);RailLedge(ground,floor,-30,-24,10);RailLedge(ground,floor,-21,-15,12);
                RailLedge(ground,floor,-12,-6,14);RailLedge(ground,floor,-3,3,16);RailLedge(ground,floor,6,12,18);RailLedge(ground,floor,15,22,20);
                RailLedge(ground,floor,4,10,22);RailLedge(ground,floor,-3,3,24);RailLedge(ground,floor,-12,-6,26);RailLedge(ground,floor,-21,-15,28);
                RailLedge(ground,floor,-30,-24,30);RailLedge(ground,floor,-49,-33,32);RailLedge(ground,floor,-58,-51,34);RailLedge(ground,floor,-67,-60,36);
                RailLedge(ground,floor,-86,-69,38);
                // A recoverable lower passage and optional grounded cargo branch.
                for(int x=-40;x<=-30;x++)ground.SetTile(new Vector3Int(x,0,0),null);
                RailLedge(ground,floor,-40,-30,-3);for(int y=-3;y<=0;y++){ground.SetTile(new Vector3Int(-41,y,0),wall);ground.SetTile(new Vector3Int(-29,y,0),wall);}
                RailLedge(ground,floor,-40,-37,-1);RailLedge(ground,floor,-33,-30,-1);
                RailLedge(ground,floor,-58,-52,2);RailLedge(ground,floor,-49,-43,2);RailLedge(ground,floor,-27,-22,2);RailLedge(ground,floor,-19,-14,4);
                RailLedge(ground,floor,-10,1,2);RailLedge(ground,floor,8,14,6);RailLedge(ground,floor,17,22,2);
                RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit Stamping Gallery confiner");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(25,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(25,50,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,50,0))});
                CreateHarvestBackdrop(root.transform,vista,new Vector3(-58.5f,22.5f,0),57,55,false);CreateHarvestBackdrop(root.transform,vista,new Vector3(-2.5f,22.5f,0),57,55,true);
                foreach(var sr in root.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.name=="Harvestworks industrial panorama prototype"))sr.color=new Color(.79f,.67f,.54f);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),office,gallery+"to"+office,office+"to"+gallery,false);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,41.55f,0),new Vector3(-81.2f,40.8f,0),outlet,gallery+"to"+outlet,outlet+"to"+gallery,false);
                SetRegionDoorRequirement(root,outlet,HarvestMachineControl.CutoffItem);
                AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Stamping entry rest",true,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(-36.5f,10.35f,0),"Feed line recovery",false,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(19f,22.35f,0),"East turn rest",true,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(-27f,32.35f,0),"Return line recovery",false,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(-76.1f,40.35f,0),"Cutoff landing rest",true,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(-24.5f,4.35f,0),"Lower service recovery",false,beacon,font,outline);
                CreateHarvestBelt(root.transform,tile,-59.6f,-41.4f,7,3.0f,"Gallery east feed belt");
                CreateHarvestBelt(root.transform,tile,-48.6f,-32.4f,33,-2.8f,"Gallery west return belt");
                CreateHarvestPress(root.transform,tile,-49,7,"Feed stamping head",.35f);
                CreateHarvestPress(root.transform,tile,-36,9,"Feed crossing head",1.55f);
                CreateHarvestPress(root.transform,tile,-18,29,"Upper crossing head",.95f);
                CreateHarvestPress(root.transform,tile,-40,33,"Return stamping head",2.0f);
                CreateLabel(root.transform,"Gallery title",new Vector3(-79,7.65f,0),"<color=#E8D99E><b>STAMPING GALLERY</b></color>\n<size=76%>Climb the feed line; shut down the upper controls.</size>",font,outline,4.4f,15);
                CreateLabel(root.transform,"East turn sign",new Vector3(17.5f,26.4f,0),"<color=#B2F2D8><b>RETURN LINE - WEST</b></color>\n<size=76%>Follow the high catwalk back to the master cutoff.</size>",font,outline,3.9f,13);
                CreateLabel(root.transform,"Lower branching sign",new Vector3(-34,2.4f,0),"<color=#D4E7DE>MAINTENANCE CUT</color>",font,outline,3.5f,10);
                CreateLabel(root.transform,"Upper line sign",new Vector3(-41,37.8f,0),"<color=#F3C77A>MASTER CUTOFF AHEAD</color>",font,outline,3.7f,16);
                var gate=NewObject("Stamping service physical shutter",root.transform,new Vector3(-79,44.5f,0));gate.layer=ground.gameObject.layer;
                var box=Undo.AddComponent<BoxCollider2D>(gate);box.size=new Vector2(.95f,11f);
                for(int y=39;y<50;y++){var beam=NewObject("Amber interlock shutter panel",gate.transform,new Vector3(-79,y+.5f,0));var sr=Undo.AddComponent<SpriteRenderer>(beam);sr.sprite=tile;sr.sortingLayerName="Ground Structure";sr.color=new Color(.9f,.56f,.24f);beam.transform.localScale=new Vector3(.95f/tile.bounds.size.x,1/tile.bounds.size.y,1);}
                var cutoff=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(-72.5f,40.35f,0),"Stamping master cutoff","MASTER CUTOFF",HarvestMachineControl.CutoffItem,null);
                cutoff.presses=root.GetComponentsInChildren<TimedStampPress>(true);cutoff.belts=root.GetComponentsInChildren<ConveyorBelt>(true);cutoff.barrier=gate;
                CreateRailEncounter(root.transform,warrior,"Stamping entry patrol",new Vector3(-74,4.25f,0),new Vector3(-74,4.4f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,thrower,"Feed platform lookout",new Vector3(-65,6.25f,0),new Vector3(-65,6.4f,0),new Vector2(7,5),2,1f);
                CreateHarvestInspector(root.transform,inspectorArt,"First stamping inspector",new Vector3(-35.5f,10.3f,0),new Vector3(-35.5f,10.4f,0),new Vector2(8,6));
                CreateRailEncounter(root.transform,warrior,"Lower climbing guard",new Vector3(-18,14.25f,0),new Vector3(-18,14.4f,0),new Vector2(8,5),1,1.7f);
                CreateRailEncounter(root.transform,flyer,"East tower flight scout",new Vector3(9,22.5f,0),new Vector3(9,18.4f,0),new Vector2(9,7),2,2f);
                CreateRailEncounter(root.transform,thrower,"Upper return lookout",new Vector3(0,26.25f,0),new Vector3(0,26.4f,0),new Vector2(8,5),2,1f);
                CreateHarvestInspector(root.transform,inspectorArt,"Return line inspector",new Vector3(-27,32.3f,0),new Vector3(-27,32.4f,0),new Vector2(8,6));
                CreateRailEncounter(root.transform,flyer,"Master cutoff flight scout",new Vector3(-54,40.5f,0),new Vector3(-54,36.4f,0),new Vector2(9,7),2,2f);
                CreateRailEncounter(root.transform,warrior,"High cutoff patrol",new Vector3(-63,38.25f,0),new Vector3(-63,38.4f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,slime,"Maintenance trench crawler",new Vector3(-46,4.25f,0),new Vector3(-46,3.4f,0),new Vector2(8,5),1,1.3f);
                CreateHarvestInspector(root.transform,inspectorArt,"Lower cargo inspector",new Vector3(-16,6.3f,0),new Vector3(-16,6.4f,0),new Vector2(8,6));
                var low=InstantiatePrefab(coin,root.transform,new Vector3(-35.5f,-.26f,0));low.name="Stamping maintenance cache";ConfigureWindspanCache(low,"harvestworks-stamping-cut-cache",12);
                var high=InstantiatePrefab(coin,root.transform,new Vector3(-39.5f,34.74f,0));high.name="High return belt cache";ConfigureWindspanCache(high,"harvestworks-stamping-return-cache",24);
                var turn=InstantiatePrefab(coin,root.transform,new Vector3(20.3f,22.74f,0));turn.name="East turn cache";ConfigureWindspanCache(turn,"harvestworks-stamping-turn-cache",18);
                var chainCache=InstantiatePrefab(coin,root.transform,new Vector3(11,8.74f,0));chainCache.name="Press tooling cargo cache";ConfigureWindspanCache(chainCache,"harvestworks-stamping-tool-cache",20);chainCache.SetActive(false);
                var load=NewObject("Suspended tooling cargo",root.transform,new Vector3(4.5f,10.5f,0));load.layer=ground.gameObject.layer;var loadBox=Undo.AddComponent<BoxCollider2D>(load);loadBox.size=new Vector2(5,1);var ls=Undo.AddComponent<SpriteRenderer>(load);ls.sprite=tile;ls.drawMode=SpriteDrawMode.Tiled;ls.size=new Vector2(5,1);ls.sortingLayerName="Ground Structure";ls.color=new Color(.88f,.61f,.39f);
                var chain=CreateMillhandControl(root.transform,winch,font,outline,"Tooling cargo chain","harvest-stamping-tooling","TOOLING CARGO CHAIN",new Vector3(-1.5f,4.35f,0));var settings=new SerializedObject(chain.GetComponent<MillhandPullSwitch>());settings.FindProperty("movingLoad").objectReferenceValue=load.transform;settings.FindProperty("pulledLocalPosition").vector3Value=new Vector3(4.5f,4.5f,0);var reveals=settings.FindProperty("revealAfterPull");reveals.arraySize=1;reveals.GetArrayElementAtIndex(0).objectReferenceValue=chainCache;settings.ApplyModifiedProperties();
                foreach(var pos in new[]{new Vector3(-78,4.3f,0),new Vector3(-36.5f,12.3f,0),new Vector3(19,24.3f,0),new Vector3(-27,34.3f,0),new Vector3(-73,42.3f,0),new Vector3(-24.5f,6.3f,0)})CreateWarmLight(root.transform,pos,"Stamping gallery lamp");
            }
            Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        // Reciprocal exits in two already authored rooms; no existing terrain or
        // established route is removed.
        var refuge=EditorSceneManager.OpenScene(PathFor(office),OpenSceneMode.Single);
        if(!refuge.GetRootGameObjects().Any(r=>r.name=="Stamping Gallery passage"))
        {
            var root=NewObject("Stamping Gallery passage",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-63.6f,3.55f,0),new Vector3(-67.5f,2.8f,0),gallery,office+"to"+gallery,gallery+"to"+office,false);
            CreateLabel(root.transform,"Stamping passage sign",new Vector3(-64.5f,7.3f,0),"<color=#E8D99E>STAMPING GALLERY</color>",font,outline,3.3f,10);
            EditorSceneManager.MarkSceneDirty(refuge);if(!EditorSceneManager.SaveScene(refuge))return;
        }
        var service=EditorSceneManager.OpenScene(PathFor(tunnel),OpenSceneMode.Single);
        if(!service.GetRootGameObjects().Any(r=>r.name=="Factory service shortcut"))
        {
            var root=NewObject("Factory service shortcut",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-69.2f,3.55f,0),new Vector3(-65.8f,2.8f,0),outlet,tunnel+"to"+outlet,outlet+"to"+tunnel,false);
            SetRegionDoorRequirement(root,outlet,HarvestMachineControl.ShortcutItem);
            CreateLabel(root.transform,"Factory service sign",new Vector3(-69.2f,8.6f,0),"<color=#E8D99E>FACTORY SERVICE</color>",font,outline,3.2f,9);
            EditorSceneManager.MarkSceneDirty(service);if(!EditorSceneManager.SaveScene(service))return;
        }
        var build=EditorBuildSettings.scenes.ToList();foreach(string n in new[]{gallery,outlet}){string path=PathFor(n);int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;}
        EditorBuildSettings.scenes=build.ToArray();EditorSceneManager.OpenScene(PathFor(gallery),OpenSceneMode.Single);
        Debug.Log("STAMPING GALLERY AUTHORED: 112 x 55 switchback, eleven local enemies, two belts, four presses, six beacons, optional Millhand cargo, master cutoff and earned Syrupworks shortcut; two new rooms.");
    }
    [MenuItem("Tools/Room Design/Polish Stamping Gallery Cutoff Landmark")]
    private static void PolishStampingGalleryCutoff()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/HarvestStampingGallery.unity",OpenSceneMode.Single);
        var cp=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Checkpoint>(true)).SingleOrDefault(c=>c.name=="Cutoff landing rest");
        if(cp==null||cp.FixedRespawnAnchor==null){Debug.LogError("Cutoff rest landmark missing.");return;}
        Undo.RecordObject(cp.transform,"Separate rest landmark from master cutoff");
        var pos=cp.transform.position;pos.x=-76.1f;cp.transform.position=pos;PrefabUtility.RecordPrefabInstancePropertyModifications(cp.transform);Physics2D.SyncTransforms();
        var art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var mat=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(CheckpointBeaconVisual.ConfigureEditorPreview(cp,art,font,mat))foreach(var child in new[]{CheckpointBeaconVisual.BeaconChildName,CheckpointBeaconVisual.LabelChildName})
        {
            var t=cp.transform.Find(child);if(t==null)continue;foreach(var component in t.GetComponents<Component>())if(component!=null&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
        EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("STAMPING CUTOFF LANDMARK POLISHED: beacon and master control visually separated, grounded anchor preserved.");
    }

    private static HarvestMachineControl CreateHarvestControl(Transform parent,Sprite winch,TMP_FontAsset font,Material outline,Vector3 pos,string name,string heading,string item,string requirement)
    {
        var obj=NewObject(name,parent,pos);var art=NewObject("Factory control winch",obj.transform,pos);var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=winch;sr.sortingLayerName="Ground Structure";sr.sortingOrder=1;art.transform.localScale=Vector3.one*(1.9f/winch.bounds.size.y);
        var control=Undo.AddComponent<HarvestMachineControl>(obj);control.grantedItem=item;control.requiredItem=requirement;control.controlName=heading;control.indicator=sr;
        control.statusLabel=CreateLabel(parent,name+" sign",pos+Vector3.up*3.4f,"<color=#F3C77A><b>"+heading+"</b></color>",font,outline,3.8f,12).GetComponent<TextMeshPro>();
        return control;
    }

    private static void CreateHarvestBackdrop(Transform parent,Sprite sprite,Vector3 pos,float width,float height,bool flip)
    {
        var obj=NewObject("Harvestworks industrial panorama prototype",parent,pos);var sr=Undo.AddComponent<SpriteRenderer>(obj);
        sr.sprite=sprite;sr.sortingLayerName="Background";sr.sortingOrder=8;sr.flipX=flip;sr.color=new Color(.64f,.82f,.76f);
        obj.transform.localScale=new Vector3(width/sprite.bounds.size.x,height/sprite.bounds.size.y,1);
    }
    private static void AddHarvestBeacon(Transform parent,GameObject rest,Vector3 pos,string name,bool healing,Sprite art,TMP_FontAsset font,Material outline)
    {
        var beacon=InstantiatePrefab(rest,parent,pos);beacon.name=name;var cp=beacon.GetComponent<Checkpoint>();
        var settings=new SerializedObject(cp);settings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;settings.FindProperty("restoreHealthOnActivate").boolValue=healing;
        var anchor=NewObject("Safe standing anchor",beacon.transform,pos+Vector3.up*.39f);
        settings.FindProperty("fixedRespawnAnchor").objectReferenceValue=anchor.transform;settings.ApplyModifiedProperties();PrefabUtility.RecordPrefabInstancePropertyModifications(cp);
        if(!CheckpointBeaconVisual.ConfigureEditorPreview(cp,art,font,outline))throw new System.InvalidOperationException("Harvestworks checkpoint art preview missing.");
        foreach(string child in new[]{CheckpointBeaconVisual.BeaconChildName,CheckpointBeaconVisual.LabelChildName})
        {
            var t=beacon.transform.Find(child);if(t==null)continue;
            foreach(var component in t.GetComponents<Component>())if(component!=null&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }
    }
    private static void CreateHarvestBelt(Transform parent,Sprite tile,float left,float right,float y,float speed,string name)
    {
        var obj=NewObject(name,parent,new Vector3((left+right)*.5f,y,0));var belt=Undo.AddComponent<ConveyorBelt>(obj);
        belt.length=right-left;belt.surfaceY=y;belt.speed=speed;
        var art=NewObject("Conveyor deck edge",obj.transform,new Vector3((left+right)*.5f,y-.25f,0));
        var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=tile;sr.sortingLayerName="Ground Structure";sr.sortingOrder=2;sr.color=new Color(.50f,.82f,.72f);
        art.transform.localScale=new Vector3((right-left)/tile.bounds.size.x,.32f/tile.bounds.size.y,1);
    }
    private static void CreateHarvestPress(Transform parent,Sprite tile,float x,float y,string name,float delay)
    {
        var obj=NewObject(name,parent,new Vector3(x,y,0));
        var press=Undo.AddComponent<TimedStampPress>(obj);press.initialDelay=delay;press.width=3.3f;press.travel=4.2f;
        var track=NewObject("Press guide column",obj.transform,new Vector3(x,y+3.25f,0));var tr=Undo.AddComponent<SpriteRenderer>(track);tr.sprite=tile;tr.color=new Color(.42f,.55f,.54f);tr.sortingLayerName="Background";tr.sortingOrder=10;track.transform.localScale=new Vector3(.65f/tile.bounds.size.x,6.3f/tile.bounds.size.y,1);
        var head=NewObject("Press descending head",obj.transform,new Vector3(x,y+5.55f,0));var hr=Undo.AddComponent<SpriteRenderer>(head);hr.sprite=tile;hr.color=new Color(.91f,.73f,.43f);hr.sortingLayerName="Foreground";hr.sortingOrder=2;head.transform.localScale=new Vector3(3.3f/tile.bounds.size.x,1.1f/tile.bounds.size.y,1);
        var marker=NewObject("Press warning lane",obj.transform,new Vector3(x,y+.10f,0));var mr=Undo.AddComponent<SpriteRenderer>(marker);mr.sprite=tile;mr.color=new Color(.45f,.75f,.66f);mr.sortingLayerName="Foreground";mr.sortingOrder=4;marker.transform.localScale=new Vector3(3.3f/tile.bounds.size.x,.16f/tile.bounds.size.y,1);
        press.head=head.transform;press.laneMarker=mr;
    }
    private static void CreateHarvestInspector(Transform parent,Sprite sprite,string name,Vector3 spawn,Vector3 zone,Vector2 size)
    {
        var obj=NewObject(name,parent,spawn);obj.layer=LayerMask.NameToLayer("NPCs");
        var rb=Undo.AddComponent<Rigidbody2D>(obj);rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0;
        var collider=Undo.AddComponent<BoxCollider2D>(obj);collider.isTrigger=true;collider.size=new Vector2(2.8f,2.35f);
        var art=NewObject("Blue inspection housing prototype",obj.transform,spawn);
        var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=sprite;sr.sortingLayerName="NPCs";sr.sortingOrder=1;sr.color=new Color(.58f,.82f,.89f);
        art.transform.localScale=Vector3.one*(2.55f/sprite.bounds.size.y);
        var enemy=Undo.AddComponent<InspectionAutomaton>(obj);enemy.hp=2;enemy.contactDamage=0;enemy.moveSpeed=0;
        SetDormant(obj);CreateZone(parent,name+" approach",zone,size,obj);
    }


    [MenuItem("Tools/Room Design/Author Waffle Archive Region")]
    private static void AuthorWaffleArchive()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string foot="ArchiveFootnotes",court="ArchiveQuillCourt",stack="ArchiveSpecialCollections",annex="ArchiveErasedAnnex",neutral="Castle12";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        foreach(string path in new[]{"Assets/Art/WaffleArchiveBackdrop.png","Assets/Art/ProfessorQuill.png","Assets/Art/ArchiveStacker.png"})
        {
            var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(importer==null){Debug.LogError("Missing archive art: "+path);return;}
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.alphaIsTransparency=path!="Assets/Art/WaffleArchiveBackdrop.png";importer.maxTextureSize=2048;importer.SaveAndReimport();
        }
        Sprite vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/WaffleArchiveBackdrop.png"),quill=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/ProfessorQuill.png"),stacker=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/ArchiveStacker.png"),beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab"),rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab"),coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab"),thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab"),flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab"),crow=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Crow.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||quill==null||stacker==null||beacon==null||portal==null||rest==null||coin==null||warrior==null||thrower==null||flyer==null||crow==null||font==null||outline==null){Debug.LogError("Waffle Archive asset missing.");return;}
        foreach(string n in new[]{foot,court,stack,annex})
        {
            string path=P(n);string name=n==foot?"Waffle Archive - City of Footnotes":n==court?"Waffle Archive - Reading Court":n==stack?"Waffle Archive - Special Collections":"Waffle Archive - Erased Annex";bool big=n==foot,arena=n==stack;
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();if(roots.Any(g=>g.name==name))continue;
            var old=roots.SingleOrDefault(g=>g.name=="Sky Archive");var ground=roots.SingleOrDefault(g=>g.name=="Ground")?.GetComponentInChildren<Tilemap>();var bounds=roots.SingleOrDefault(g=>g.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-87,3,0));Sprite tile=ground?.GetSprite(new Vector3Int(-64,0,0));
            if(old==null||ground==null||bounds==null||floor==null||wall==null||tile==null){Debug.LogError("Archive scene template invalid.");return;}
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author "+name);Undo.DestroyObjectImmediate(old);var root=NewObject(name,null,Vector3.zero);
            RebuildFlatChapterTerrain(ground,bounds,floor,wall,big?32:arena?-17:n==court?-49:-54);
            if(big)
            {
                for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,32,39);
                for(int y=13;y<=39;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
                // Lower library moat and branching recovery steps.
                for(int x=-54;x<=-34;x++)ground.SetTile(new Vector3Int(x,0,0),null);RailLedge(ground,floor,-54,-34,-3);
                for(int y=-3;y<=0;y++){ground.SetTile(new Vector3Int(-55,y,0),wall);ground.SetTile(new Vector3Int(-33,y,0),wall);}
                RailLedge(ground,floor,-54,-50,-1);RailLedge(ground,floor,-38,-34,-1);
                // Book ferry and map-roller elevator are real moving surfaces, not scenery.
                RailLedge(ground,floor,-77,-71,2);RailLedge(ground,floor,-69,-63,4);RailLedge(ground,floor,-61,-56,6);
                RailLedge(ground,floor,-33,-26,6);RailLedge(ground,floor,-23,-17,8);
                RailLedge(ground,floor,-9,-2,21);RailLedge(ground,floor,1,7,23);RailLedge(ground,floor,10,16,25);RailLedge(ground,floor,19,25,23);RailLedge(ground,floor,27,31,25);
                RailLedge(ground,floor,-32,-29,2);RailLedge(ground,floor,-26,-23,4);RailLedge(ground,floor,-20,-16,4);
                RailLedge(ground,floor,-9,-4,2);RailLedge(ground,floor,0,5,4);RailLedge(ground,floor,8,13,2);RailLedge(ground,floor,16,21,4);RailLedge(ground,floor,24,29,2);
                RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Fit Footnotes camera bounds");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,40,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,40,0))});
                CreateArchiveVista(root.transform,vista,new Vector3(-57,17.5f,0),60,45,false);CreateArchiveVista(root.transform,vista,new Vector3(3,17.5f,0),60,45,true);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),neutral,foot+"to"+neutral,neutral+"to"+foot,false);
                AddFreightDoor(root.transform,portal,new Vector3(29,28.55f,0),new Vector3(30.4f,27.8f,0),court,foot+"to"+court,court+"to"+foot,false);
                AddFreightDoor(root.transform,portal,new Vector3(28.4f,5.55f,0),new Vector3(26.3f,4.8f,0),annex,foot+"to"+annex,annex+"to"+foot,false);SetRegionDoorRequirement(root,annex,MarginLensReveal.SeamItem);
                NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Suspended folio ferry",new Vector2(-52.5f,7.5f),new Vector2(-36,7.5f),2.5f);
                NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Map roller lift",new Vector2(-13.5f,9.5f),new Vector2(-13.5f,21.5f),2.2f);
                AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Footnotes station rest",true,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(-28.5f,8.35f,0),"Folio landing recovery",false,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(30.2f,27.35f,0),"Reading court landing rest",true,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(18.2f,6.35f,0),"Lower stacks recovery",false,beacon,font,outline);
                CreateLabel(root.transform,"Footnotes arrival",new Vector3(-79,7.65f,0),"<color=#DCCEFF><b>CITY OF FOOTNOTES</b></color>\n<size=76%>Ride the folio ferry and map roller to the reading court.</size>",font,outline,4.4f,15);
                CreateLabel(root.transform,"Folio ferry sign",new Vector3(-58,11.5f,0),"<color=#E7CA89>FOLIO FERRY</color>\n<size=76%>Board as the carriage reaches the platform.</size>",font,outline,3.6f,11);
                CreateLabel(root.transform,"Map roller sign",new Vector3(-19.5f,14.3f,0),"<color=#E7CA89>MAP ROLLER LIFT</color>\n<size=76%>Ride to the reading galleries.</size>",font,outline,3.6f,11);
                CreateLabel(root.transform,"Moat hint",new Vector3(-44,1.9f,0),"<color=#C5C7F4>OLD MOAT - LOWER ROUTE</color>",font,outline,3.1f,15);
                CreateRailEncounter(root.transform,warrior,"Archive entrance guard",new Vector3(-74,4.25f,0),new Vector3(-74,4.4f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,thrower,"Folio balcony lookout",new Vector3(-66,6.25f,0),new Vector3(-66,6.4f,0),new Vector2(7,5),2,1f);
                CreateRailEncounter(root.transform,flyer,"Moat air watch",new Vector3(-44,12,0),new Vector3(-44,9.4f,0),new Vector2(10,6),2,2f);
                CreateRailEncounter(root.transform,crow,"Moat scavenger",new Vector3(-44,-.75f,0),new Vector3(-44,0,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,warrior,"Map lift lower guard",new Vector3(-19.5f,10.25f,0),new Vector3(-19.5f,10.4f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,flyer,"Reading balcony scout",new Vector3(-4,26,0),new Vector3(-4,23.4f,0),new Vector2(10,8),2,2f);
                CreateRailEncounter(root.transform,thrower,"High shelves lookout",new Vector3(4,25.25f,0),new Vector3(4,25.4f,0),new Vector2(7,5),2,1f);
                CreateRailEncounter(root.transform,warrior,"Reading court sentry",new Vector3(20.5f,25.25f,0),new Vector3(20.5f,25.4f,0),new Vector2(7,5),1,1.6f);
                CreateRailEncounter(root.transform,thrower,"Lower stacks guard",new Vector3(3,6.25f,0),new Vector3(3,6.4f,0),new Vector2(7,5),2,1f);
                CreateRailEncounter(root.transform,crow,"Lower archive crawler",new Vector3(19,6.25f,0),new Vector3(19,6.4f,0),new Vector2(7,5),1,1.6f);
                ArchiveCache(root.transform,coin,"Moat cache","archive-moat-cache",new Vector3(-44,-.26f,0),12);ArchiveCache(root.transform,coin,"High reading shelf cache","archive-high-shelf-cache",new Vector3(13,27.74f,0),22);ArchiveCache(root.transform,coin,"Lower stacks cache","archive-lower-stacks-cache",new Vector3(18.3f,6.74f,0),14);
                foreach(var pos in new[]{new Vector3(-78,4.3f,0),new Vector3(-28.5f,10.3f,0),new Vector3(30.2f,29.3f,0),new Vector3(18.2f,8.3f,0)})CreateWarmLight(root.transform,pos,"Archive reading lamp");
            }
            else if(n==court)
            {
                CreateArchiveVista(root.transform,vista,new Vector3(-68,5,0),39,18,false);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),foot,court+"to"+foot,foot+"to"+court,false);
                AddFreightDoor(root.transform,portal,new Vector3(-52.7f,3.55f,0),new Vector3(-56.2f,2.8f,0),stack,court+"to"+stack,stack+"to"+court,false);SetRegionDoorRequirement(root,stack,MillhandPullSwitch.AbilityItemName);
                AddHarvestBeacon(root.transform,rest,new Vector3(-75.5f,2.35f,0),"Reading court rest",true,beacon,font,outline);
                var npc=NewObject("Professor Quill",root.transform,new Vector3(-67.5f,2.95f,0));var sr=Undo.AddComponent<SpriteRenderer>(npc);sr.sprite=quill;sr.sortingLayerName="Ground Structure";sr.sortingOrder=2;npc.transform.localScale=Vector3.one*(3.9f/quill.bounds.size.y);
                var talk=Undo.AddComponent<PersistentConversation>(npc);var settings=new SerializedObject(talk);settings.FindProperty("conversationId").stringValue="quill-correspondence";settings.FindProperty("interactionRadius").floatValue=3.5f;settings.ApplyModifiedProperties();
                CreateLabel(root.transform,"Quill name",new Vector3(-67.5f,6.3f,0),"<color=#DCCEFF>PROFESSOR QUILL</color>",font,outline,3.8f,13);
                CreateLabel(root.transform,"Reading court title",new Vector3(-76,7.9f,0),"<color=#E7CA89><b>READING COURT</b></color>\n<size=76%>Rest beneath the atlas windows.</size>",font,outline,4.4f,11);
                CreateLabel(root.transform,"Collections sign",new Vector3(-53.5f,7.3f,0),"<color=#E7CA89>SPECIAL COLLECTIONS</color>\n<size=76%>Millhand glove required.</size>",font,outline,3.4f,11);
                ArchiveCache(root.transform,coin,"Reading court cache","archive-court-cache",new Vector3(-60,2.74f,0),12);
                foreach(var pos in new[]{new Vector3(-75.5f,4.3f,0),new Vector3(-67.5f,4.3f,0)})CreateWarmLight(root.transform,pos,"Reading court lamp");
            }
            else if(arena)
            {
                for(int x=-87;x<=-17;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,-17,17);for(int y=13;y<=17;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(-17,y,0),wall);}
                RailLedge(ground,floor,-63,-57,5);RailLedge(ground,floor,-43,-37,5);RefreshSyrupCollision(ground);
                Undo.RecordObject(bounds,"Collections tall arena bounds");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-16,-3,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-16,18,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,18,0))});
                CreateArchiveVista(root.transform,vista,new Vector3(-51.5f,7.5f,0),72,24,false);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),court,stack+"to"+court,court+"to"+stack,false);
                AddFreightDoor(root.transform,portal,new Vector3(-21.5f,3.55f,0),new Vector3(-24.9f,2.8f,0),annex,stack+"to"+annex,annex+"to"+stack,false);SetRegionDoorRequirement(root,annex,MarginLensReveal.SeamItem);
                AddHarvestBeacon(root.transform,rest,new Vector3(-76,2.35f,0),"Collections retry rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-32,2.35f,0),"Census cage rest",true,beacon,font,outline);
                CreateLabel(root.transform,"Collections entrance title",new Vector3(-76,7.9f,0),"<color=#DCCEFF><b>SPECIAL COLLECTIONS</b></color>\n<size=76%>The index is guarded by the old bread engine.</size>",font,outline,4.5f,13);
                CreateLabel(root.transform,"Stacker encounter hint",new Vector3(-69,5.7f,0),"<color=#E7CA89>WATCH THE FORK</color>\n<size=76%>Jump over the sweep. Pull a rack while it reloads.</size>",font,outline,3.4f,12);
                var left=CreateArchiveGate(root.transform,tile,-66.5f);var right=CreateArchiveGate(root.transform,tile,-34.5f);
                var boss=NewObject("The Stacker",root.transform,new Vector3(-50,3.55f,0));boss.layer=LayerMask.NameToLayer("NPCs");var rb=Undo.AddComponent<Rigidbody2D>(boss);rb.bodyType=RigidbodyType2D.Kinematic;rb.gravityScale=0;var box=Undo.AddComponent<BoxCollider2D>(boss);box.isTrigger=true;box.size=new Vector2(6,4.4f);
                var art=NewObject("Original Stacker bread engine",boss.transform,boss.transform.position);var sr=Undo.AddComponent<SpriteRenderer>(art);sr.sprite=stacker;sr.sortingLayerName="NPCs";sr.sortingOrder=1;art.transform.localScale=Vector3.one*(5.15f/stacker.bounds.size.y);
                var fight=Undo.AddComponent<ArchiveStackerBoss>(boss);fight.hp=10;fight.contactDamage=0;fight.arenaGates=new[]{left,right};
                var a=CreateArchiveRack(boss.transform,tile,new Vector3(-55.2f,2.6f,0));var b=CreateArchiveRack(boss.transform,tile,new Vector3(-44.8f,2.6f,0));fight.racks=new[]{a.transform,b.transform};fight.rackIndicators=new[]{a.GetComponent<SpriteRenderer>(),b.GetComponent<SpriteRenderer>()};
                var reward=NewObject("Margin Lens reward",root.transform,new Vector3(-30,2.74f,0));var trigger=Undo.AddComponent<BoxCollider2D>(reward);trigger.isTrigger=true;trigger.size=new Vector2(1.7f,2.3f);Undo.AddComponent<MarginLensPickup>(reward);
                CreateArchiveLensProp(reward.transform,tile,reward.transform.position);CreateLabel(reward.transform,"Margin Lens reward label",new Vector3(-30,5.15f,0),"<color=#C3DFFF>MARGIN LENS</color>\n<size=76%>Reveal erased ink and hidden seams.</size>",font,outline,3.6f,9);
                reward.SetActive(false);fight.completionReward=reward;
                var mark=NewObject("Erased census record",root.transform,new Vector3(-26,2.35f,0));var marker=Undo.AddComponent<SpriteRenderer>(mark);marker.sprite=tile;marker.color=new Color(.35f,.30f,.50f);marker.sortingLayerName="Ground Structure";marker.sortingOrder=2;mark.transform.localScale=new Vector3(1.5f/tile.bounds.size.x,2.0f/tile.bounds.size.y,1);
                var reveal=Undo.AddComponent<MarginLensReveal>(mark);reveal.marker=marker;reveal.markLabel=CreateLabel(root.transform,"Erased record inscription",new Vector3(-26,7.2f,0),"<color=#8F8AA9>ERASED CENSUS</color>\n<size=76%>The writing is illegible.</size>",font,outline,3.4f,10).GetComponent<TextMeshPro>();
                foreach(var pos in new[]{new Vector3(-76,4.3f,0),new Vector3(-50,6.5f,0),new Vector3(-32,4.3f,0)})CreateWarmLight(root.transform,pos,"Special collections lamp");
            }
            else
            {
                CreateArchiveVista(root.transform,vista,new Vector3(-70,5,0),35,18,true);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),stack,annex+"to"+stack,stack+"to"+annex,false);
                AddFreightDoor(root.transform,portal,new Vector3(-57.5f,3.55f,0),new Vector3(-61,2.8f,0),foot,annex+"to"+foot,foot+"to"+annex,false);
                SetRegionDoorRequirement(root,stack,MarginLensReveal.SeamItem);SetRegionDoorRequirement(root,foot,MarginLensReveal.SeamItem);
                AddHarvestBeacon(root.transform,rest,new Vector3(-72,2.35f,0),"Erased annex rest",true,beacon,font,outline);
                CreateLabel(root.transform,"Erased annex title",new Vector3(-74,7.8f,0),"<color=#DCCEFF><b>ERASED ANNEX</b></color>\n<size=76%>A forgotten passage back to the lower shelves.</size>",font,outline,4.6f,13);
                ArchiveCache(root.transform,coin,"Erased annex cache","archive-erased-annex-cache",new Vector3(-63.5f,2.74f,0),26);CreateWarmLight(root.transform,new Vector3(-72,4.3f,0),"Hidden annex lamp");
            }
            Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var station=EditorSceneManager.OpenScene(P(neutral),OpenSceneMode.Single);
        if(!station.GetRootGameObjects().Any(g=>g.name=="Waffle Archive passage"))
        {
            var root=NewObject("Waffle Archive passage",null,Vector3.zero);
            AddFreightDoor(root.transform,portal,new Vector3(-69.2f,3.55f,0),new Vector3(-71.7f,2.8f,0),foot,neutral+"to"+foot,foot+"to"+neutral,false);
            CreateLabel(root.transform,"Waffle Archive sign",new Vector3(-69.2f,9.7f,0),"<color=#DCCEFF>WAFFLE ARCHIVE</color>",font,outline,3.2f,10);
            EditorSceneManager.MarkSceneDirty(station);if(!EditorSceneManager.SaveScene(station))return;
        }
        var build=EditorBuildSettings.scenes.ToList();foreach(string n in new[]{foot,court,stack,annex}){string path=P(n);int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;}
        EditorBuildSettings.scenes=build.ToArray();AssetDatabase.SaveAssets();EditorSceneManager.OpenScene(P(foot),OpenSceneMode.Single);
        Debug.Log("WAFFLE ARCHIVE AUTHORED: four original rooms, 120 x 45 Footnotes with two moving decks and ten enemies, Quill dialogue, Stacker fork/rack encounter, Margin Lens and hidden return annex.");
    }
    [MenuItem("Tools/Archive/Author Sorting Gallery Region")]
    private static void AuthorSortingGalleryRegion()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string junction="HarvestFreightJunction",gallery="HarvestSortingGallery",vestibule="HarvestKitchenVestibule",outlet="HarvestServiceOutlet";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        Sprite vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png"),inspector=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PressureRegulator.png"),winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png"),beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab"),rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab"),coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        GameObject warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab"),thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab"),flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab"),slime=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Syrup Slime.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||inspector==null||winch==null||beacon==null||portal==null||rest==null||coin==null||warrior==null||thrower==null||flyer==null||slime==null||font==null||outline==null){Debug.LogError("Sorting Gallery missing authoring assets.");return;}
        foreach(string n in new[]{junction,gallery,vestibule})
        {
            string path=P(n),name=n==junction?"Harvestworks - Freight Junction":n==gallery?"Harvestworks - Sorting Gallery":"Harvestworks - Kitchen Vestibule";
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();if(roots.Any(g=>g.name==name))continue;
            var old=roots.SingleOrDefault(g=>g.name=="Sky Archive");var ground=roots.SingleOrDefault(g=>g.name=="Ground")?.GetComponentInChildren<Tilemap>();var bounds=roots.SingleOrDefault(g=>g.name=="CameraBounds")?.GetComponent<PolygonCollider2D>();
            TileBase floor=ground?.GetTile(new Vector3Int(-64,0,0)),wall=ground?.GetTile(new Vector3Int(-87,3,0));Sprite tile=ground?.GetSprite(new Vector3Int(-64,0,0));
            if(old==null||ground==null||bounds==null||floor==null||wall==null||tile==null){Debug.LogError("Sorting template invalid.");return;}
            Undo.IncrementCurrentGroup();int group=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Author "+name);Undo.DestroyObjectImmediate(old);var root=NewObject(name,null,Vector3.zero);
            RebuildFlatChapterTerrain(ground,bounds,floor,wall,n==gallery?32:n==junction?-45:-54);
            if(n==junction)
            {
                CreateHarvestBackdrop(root.transform,vista,new Vector3(-66,5,0),44,18,false);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),outlet,junction+"to"+outlet,outlet+"to"+junction,false);
                AddFreightDoor(root.transform,portal,new Vector3(-48.5f,3.55f,0),new Vector3(-51.9f,2.8f,0),gallery,junction+"to"+gallery,gallery+"to"+junction,false);SetRegionDoorRequirement(root,gallery,HarvestMachineControl.FreightWatchKey);
                AddHarvestBeacon(root.transform,rest,new Vector3(-76,2.35f,0),"Freight junction rest",true,beacon,font,outline);
                CreateLabel(root.transform,"Freight junction title",new Vector3(-76,7.9f,0),"<color=#E8D99E><b>FREIGHT JUNCTION</b></color>\n<size=76%>The two errands converge here.</size>",font,outline,4.5f,12);
                var register=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(-63.5f,2.35f,0),"Scratched freight register","LOT 811 - FREIGHT WATCH",HarvestMachineControl.FreightWatchKey,MarginLensPickup.ItemName);
                register.secondaryRequiredItem=PlayerData.SecondWindItemName;register.requiredJournalClue=MarginLensReveal.CensusClue;register.grantedJournalClue="freight-register-811";
                register.lockedText="Second Wind and the erased census required.";register.readyText="E / north: read the register with the Lens.";register.doneText="Lot 811: thirteen carts. One part to Saint Orra's. Three to the far ports.";
                CreateLabel(root.transform,"Packing floor gate hint",new Vector3(-49,7.9f,0),"<color=#E8D99E>SORTING GALLERY</color>",font,outline,3.3f,9);
                ArchiveCache(root.transform,coin,"Freight junction cache","harvest-freight-junction-cache",new Vector3(-56.8f,2.74f,0),12);
                foreach(var pos in new[]{new Vector3(-76,4.3f,0),new Vector3(-63.5f,4.3f,0),new Vector3(-49,4.3f,0)})CreateWarmLight(root.transform,pos,"Freight junction lamp");
            }
            else if(n==vestibule)
            {
                CreateHarvestBackdrop(root.transform,vista,new Vector3(-70,5,0),35,18,true);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),gallery,vestibule+"to"+gallery,gallery+"to"+vestibule,false);
                AddHarvestBeacon(root.transform,rest,new Vector3(-75,2.35f,0),"Kitchen vestibule rest",true,beacon,font,outline);
                CreateLabel(root.transform,"Vestibule title",new Vector3(-75,7.9f,0),"<color=#E8D99E><b>KITCHEN VESTIBULE</b></color>\n<size=76%>The closed domestic wing lies beyond the sorting floor.</size>",font,outline,4.5f,13);
                ArchiveCache(root.transform,coin,"Vestibule cache","harvest-vestibule-cache",new Vector3(-60.5f,2.74f,0),18);
                CreateWarmLight(root.transform,new Vector3(-75,4.3f,0),"Vestibule lamp");
            }
            else
            {
                for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,32,39);
                for(int y=13;y<=39;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
                // Lower feed, wide sorting decks, and a high optional rescue ring.
                RailLedge(ground,floor,-77,-71,2);RailLedge(ground,floor,-69,-63,4);RailLedge(ground,floor,-61,-43,6);
                RailLedge(ground,floor,-40,-34,8);RailLedge(ground,floor,-31,-25,10);RailLedge(ground,floor,-22,-16,12);
                RailLedge(ground,floor,-13,5,14);RailLedge(ground,floor,8,14,16);RailLedge(ground,floor,17,23,18);RailLedge(ground,floor,26,31,20);
                // A real vertical lift near the feed line leads to an independent high work ledge.
                RailLedge(ground,floor,-35,-28,21);RailLedge(ground,floor,-25,-19,23);RailLedge(ground,floor,-16,-10,25);RailLedge(ground,floor,-2,5,28);
                // Recoverable low service cut, no death pits in ordinary platforming.
                for(int x=-55;x<=-43;x++)ground.SetTile(new Vector3Int(x,0,0),null);RailLedge(ground,floor,-55,-43,-3);
                for(int y=-3;y<=0;y++){ground.SetTile(new Vector3Int(-56,y,0),wall);ground.SetTile(new Vector3Int(-42,y,0),wall);}
                RailLedge(ground,floor,-55,-52,-1);RailLedge(ground,floor,-47,-43,-1);
                RailLedge(ground,floor,-59,-57,2);RailLedge(ground,floor,-42,-36,2);RailLedge(ground,floor,-32,-26,4);
                RailLedge(ground,floor,-22,-16,2);RailLedge(ground,floor,-12,-6,4);RailLedge(ground,floor,0,6,2);RailLedge(ground,floor,10,16,4);RailLedge(ground,floor,20,27,2);
                RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Sorting gallery camera bounds");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,40,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,40,0))});
                CreateHarvestBackdrop(root.transform,vista,new Vector3(-57,17.5f,0),60,45,true);CreateHarvestBackdrop(root.transform,vista,new Vector3(3,17.5f,0),60,45,false);
                foreach(var sr in root.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.name=="Harvestworks industrial panorama prototype"))sr.color=new Color(.48f,.66f,.65f);
                AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),junction,gallery+"to"+junction,junction+"to"+gallery,false);
                AddFreightDoor(root.transform,portal,new Vector3(29,23.55f,0),new Vector3(30.4f,22.8f,0),vestibule,gallery+"to"+vestibule,vestibule+"to"+gallery,false);
                AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Sorting entry rest",true,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(-37,10.35f,0),"Main sorter recovery",false,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(10.5f,18.35f,0),"Final sort recovery",false,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(-31.5f,23.35f,0),"Upper maintenance rest",true,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(26.8f,22.35f,0),"Kitchen approach rest",true,beacon,font,outline);
                AddHarvestBeacon(root.transform,rest,new Vector3(-29.5f,6.35f,0),"Lower sorter recovery",false,beacon,font,outline);
                CreateHarvestBelt(root.transform,tile,-60.6f,-42.4f,7,3.2f,"Incoming sorter belt");
                CreateHarvestBelt(root.transform,tile,-12.6f,5.6f,15,-2.7f,"Outgoing sorter belt");
                CreateHarvestPress(root.transform,tile,-50,7,"Incoming sorting head",.65f);
                CreateHarvestPress(root.transform,tile,-28,11,"Packing head",1.5f);
                CreateHarvestPress(root.transform,tile,-3.5f,15,"Outgoing sorting head",2.4f);
                NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"Bell service lift",new Vector2(-42,8.5f),new Vector2(-42,21.5f),2.2f);
                CreateLabel(root.transform,"Sorting arrival",new Vector3(-79,7.65f,0),"<color=#E8D99E><b>SORTING GALLERY</b></color>\n<size=76%>Reach the kitchen approach. Watch the machinery.</size>",font,outline,4.4f,15);
                CreateLabel(root.transform,"Bell service sign",new Vector3(-39,15.5f,0),"<color=#C3DFFF>BELL FOR THE LIVING</color>\n<size=76%>Take the service lift to the high cord.</size>",font,outline,3.7f,12);
                CreateLabel(root.transform,"Bell gap hint",new Vector3(-13,30.5f,0),"<color=#C3DFFF>SECOND WIND</color>\n<size=76%>Rise across the gap, then pull the cord.</size>",font,outline,3.5f,11);
                var bell=CreateHarvestControl(root.transform,winch,font,outline,new Vector3(1.5f,30.35f,0),"Emergency bell cord","BELL FOR THE LIVING",HarvestMachineControl.LivingBellItem,MillhandPullSwitch.AbilityItemName);
                bell.secondaryRequiredItem=PlayerData.SecondWindItemName;bell.grantedJournalClue="living-bell";bell.lockedText="Millhand and Second Wind required.";bell.readyText="E / north: pull the emergency bell.";bell.doneText="Belts stopped. Open the incoming hamper.";
                bell.presses=root.GetComponentsInChildren<TimedStampPress>(true);bell.belts=root.GetComponentsInChildren<ConveyorBelt>(true);
                var hamper=NewObject("Rescued worker marker",root.transform,new Vector3(21.5f,20.5f,0));CreateLabel(hamper.transform,"Worker rescue acknowledgment",new Vector3(21.5f,24.3f,0),"<color=#A7FAE3>MILLER'S APPRENTICE</color>\n<size=76%>I distinctly said I was having a lie down.</size>",font,outline,3.4f,11);hamper.SetActive(false);
                bell.revealAfterAuthorize=new[]{hamper};
                CreateRailEncounter(root.transform,warrior,"Sorting entry patrol",new Vector3(-74,4.25f,0),new Vector3(-74,4.4f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,thrower,"Feed lookout",new Vector3(-66,6.25f,0),new Vector3(-66,6.4f,0),new Vector2(7,5),2,1f);
                CreateHarvestInspector(root.transform,inspector,"Incoming inspection automaton",new Vector3(-37,10.3f,0),new Vector3(-37,10.4f,0),new Vector2(8,6));
                CreateRailEncounter(root.transform,warrior,"Packing deck patrol",new Vector3(-19.5f,14.25f,0),new Vector3(-19.5f,14.4f,0),new Vector2(8,5),1,1.6f);
                CreateRailEncounter(root.transform,flyer,"Outbound sorting scout",new Vector3(1,20.5f,0),new Vector3(1,16.4f,0),new Vector2(9,7),2,2f);
                CreateHarvestInspector(root.transform,inspector,"Outgoing inspection automaton",new Vector3(12,18.3f,0),new Vector3(12,18.4f,0),new Vector2(8,6));
                CreateRailEncounter(root.transform,thrower,"Kitchen approach sentry",new Vector3(21,20.25f,0),new Vector3(21,20.4f,0),new Vector2(7,5),2,1f);
                CreateRailEncounter(root.transform,warrior,"Bell service guard",new Vector3(-22,25.25f,0),new Vector3(-22,25.4f,0),new Vector2(7,5),1,1.6f);
                CreateRailEncounter(root.transform,flyer,"Upper condenser scout",new Vector3(-12,31,0),new Vector3(-12,27.4f,0),new Vector2(9,7),2,2f);
                CreateRailEncounter(root.transform,slime,"Lower sorting crawler",new Vector3(-39,4.25f,0),new Vector3(-39,3.4f,0),new Vector2(8,5),1,1.3f);
                CreateHarvestInspector(root.transform,inspector,"Lower service automaton",new Vector3(13,6.3f,0),new Vector3(13,6.4f,0),new Vector2(8,6));
                ArchiveCache(root.transform,coin,"Sorting cut cache","harvest-sorting-cut-cache",new Vector3(-49,-.26f,0),14);
                ArchiveCache(root.transform,coin,"Sorting upper cache","harvest-sorting-upper-cache",new Vector3(-10,27.74f,0),22);
                ArchiveCache(root.transform,coin,"Sorting approach cache","harvest-sorting-approach-cache",new Vector3(27.7f,22.74f,0),18);
                foreach(var p in new[]{new Vector3(-78,4.3f,0),new Vector3(-37,12.3f,0),new Vector3(-31.5f,25.3f,0),new Vector3(1.5f,32.3f,0),new Vector3(26.8f,24.3f,0)})CreateWarmLight(root.transform,p,"Sorting gallery lamp");
            }
            Undo.CollapseUndoOperations(group);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var origin=EditorSceneManager.OpenScene(P(outlet),OpenSceneMode.Single);
        if(!origin.GetRootGameObjects().Any(g=>g.name=="Freight Junction passage"))
        {
            var roots=origin.GetRootGameObjects();var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();
            RebuildFlatChapterTerrain(ground,bounds,ground.GetTile(new Vector3Int(-64,0,0)),ground.GetTile(new Vector3Int(-87,3,0)),-40);
            var root=NewObject("Freight Junction passage",null,Vector3.zero);
            CreateHarvestBackdrop(root.transform,vista,new Vector3(-48,5,0),18,18,true);
            AddFreightDoor(root.transform,portal,new Vector3(-43.5f,3.55f,0),new Vector3(-46.9f,2.8f,0),junction,outlet+"to"+junction,junction+"to"+outlet,false);
            CreateLabel(root.transform,"Freight junction passage sign",new Vector3(-44,7.7f,0),"<color=#E8D99E>FREIGHT JUNCTION</color>",font,outline,3.5f,9);
            EditorSceneManager.MarkSceneDirty(origin);if(!EditorSceneManager.SaveScene(origin))return;
        }
        var build=EditorBuildSettings.scenes.ToList();foreach(string n in new[]{junction,gallery,vestibule}){string path=P(n);int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;}
        EditorBuildSettings.scenes=build.ToArray();EditorSceneManager.OpenScene(P(gallery),OpenSceneMode.Single);
        Debug.Log("SORTING GALLERY AUTHORED: three rooms, both-branch freight register, 120 x 45 gallery, eleven enemies, living bell, optional high route and safe kitchen vestibule.");
    }
    [MenuItem("Tools/Archive/Author Late Narrative Characters")]
    private static void AuthorLateNarrativeCharacters()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string artPath="Assets/Art/LateStoryCharacters.png",junction="HarvestFreightJunction",gallery="HarvestSortingGallery",vestibule="HarvestKitchenVestibule",office="HarvestPersonnelOffice";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        var importer=AssetImporter.GetAtPath(artPath) as TextureImporter;if(importer==null){Debug.LogError("Late narrative art missing.");return;}
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;
        // Explicit rects from the three isolated alpha bounds. Import only; original PNG remains unchanged.
        importer.SaveAndReimport();importer=AssetImporter.GetAtPath(artPath) as TextureImporter;
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();
        var oldRects=provider.GetSpriteRects();
        SpriteRect Slice(string n,Rect bounds){var old=oldRects.FirstOrDefault(r=>r.name==n);return new SpriteRect{name=n,rect=bounds,alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=old!=null?old.spriteID:GUID.Generate()};}
        var rects=new[]{Slice("CaptainBrindle",new Rect(36,94,476,730)),Slice("CollectorLen",new Rect(602,96,342,696)),Slice("MillApprentice",new Rect(1076,94,390,700))};
        provider.SetSpriteRects(rects);var names=provider.GetDataProvider<ISpriteNameFileIdDataProvider>();names.SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));
        provider.Apply();importer.SaveAndReimport();var sprites=AssetDatabase.LoadAllAssetsAtPath(artPath).OfType<Sprite>().ToDictionary(s=>s.name);
        if(!sprites.ContainsKey("CaptainBrindle")||!sprites.ContainsKey("CollectorLen")||!sprites.ContainsKey("MillApprentice")){Debug.LogError("Late character sprite slicing failed.");return;}
        var brindle=sprites["CaptainBrindle"];var len=sprites["CollectorLen"];var apprentice=sprites["MillApprentice"];
        Sprite vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png"),beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        GameObject portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab"),rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab"),coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        TMP_FontAsset font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");Material outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||beacon==null||portal==null||rest==null||coin==null||font==null||outline==null){Debug.LogError("Late narrative scene assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(junction),OpenSceneMode.Single);var original=scene.GetRootGameObjects().Single(g=>g.name=="Harvestworks - Freight Junction");
        if(!original.transform.Find("Captain Brindle"))
        {
            var register=original.GetComponentInChildren<HarvestMachineControl>(true);register.grantedItem=HarvestMachineControl.FreightRegisterReadItem;register.doneText="Lot 811 read. Speak with Captain Brindle.";EditorUtility.SetDirty(register);
            NewStoryCharacter(original.transform,brindle,"Captain Brindle","brindle-freight",new Vector3(-71.5f,3.1f,0),4.2f,font,outline);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene(P(vestibule),OpenSceneMode.Single);original=scene.GetRootGameObjects().Single(g=>g.name=="Harvestworks - Kitchen Vestibule");
        if(!original.transform.Find("Captain Brindle"))
        {
            NewStoryCharacter(original.transform,brindle,"Captain Brindle","brindle-letter",new Vector3(-67.2f,3.1f,0),4.2f,font,outline);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        scene=EditorSceneManager.OpenScene(P(gallery),OpenSceneMode.Single);original=scene.GetRootGameObjects().Single(g=>g.name=="Harvestworks - Sorting Gallery");
        if(!original.transform.Find("Personnel office passage"))
        {
            var route=NewObject("Personnel office passage",original.transform,Vector3.zero);
            AddFreightDoor(route.transform,portal,new Vector3(19.4f,21.55f,0),new Vector3(17.8f,20.8f,0),office,gallery+"to"+office,office+"to"+gallery,false);
            CreateLabel(route.transform,"Personnel office sign",new Vector3(19.4f,25.25f,0),"<color=#E8D99E>PERSONNEL OFFICE</color>",font,outline,3.2f,9);
            var marker=original.transform.Find("Rescued worker marker");if(marker!=null)
            {
                // Separate actual rescued character sprite; retain the existing conditional marker.
                var visual=NewObject("Rescued apprentice art",marker,new Vector3(22.8f,20.7f,0));var sr=Undo.AddComponent<SpriteRenderer>(visual);sr.sprite=apprentice;sr.sortingLayerName="Ground Structure";sr.sortingOrder=2;visual.transform.localScale=Vector3.one*(3.35f/apprentice.bounds.size.y);
            }
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        string path=P(office);
        if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        if(!roots.Any(g=>g.name=="Harvestworks - Personnel Office"))
        {
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();
            var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));Undo.DestroyObjectImmediate(old);
            original=NewObject("Harvestworks - Personnel Office",null,Vector3.zero);RebuildFlatChapterTerrain(ground,bounds,floor,wall,-49);
            CreateHarvestBackdrop(original.transform,vista,new Vector3(-68,5,0),39,18,true);
            AddFreightDoor(original.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),gallery,office+"to"+gallery,gallery+"to"+office,false);
            AddHarvestBeacon(original.transform,rest,new Vector3(-76,2.35f,0),"Personnel rest",true,beacon,font,outline);
            CreateLabel(original.transform,"Personnel office title",new Vector3(-76,7.9f,0),"<color=#E8D99E><b>PERSONNEL OFFICE</b></color>\n<size=76%>Boots and addresses.</size>",font,outline,4.3f,11);
            NewStoryCharacter(original.transform,len,"Len","len-sorting",new Vector3(-67.5f,2.9f,0),3.8f,font,outline);
            var conditional=NewObject("Rescued worker state",original.transform,Vector3.zero);var show=Undo.AddComponent<InventoryConditionalObject>(conditional);
            var worker=NewObject("Rescued apprentice",conditional.transform,new Vector3(-57f,2.75f,0));var sr=Undo.AddComponent<SpriteRenderer>(worker);sr.sprite=apprentice;sr.sortingLayerName="Ground Structure";sr.sortingOrder=2;worker.transform.localScale=Vector3.one*(3.5f/apprentice.bounds.size.y);
            show.item=HarvestMachineControl.LivingBellItem;show.target=worker;worker.SetActive(false);
            ArchiveCache(original.transform,coin,"Personnel office cache","harvest-personnel-cache",new Vector3(-52.4f,2.74f,0),10);
            foreach(var pos in new[]{new Vector3(-76,4.3f,0),new Vector3(-67.5f,4.3f,0),new Vector3(-57f,4.3f,0)})CreateWarmLight(original.transform,pos,"Personnel lamp");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();
        Debug.Log("LATE NARRATIVE CHARACTERS AUTHORED: original Brindle, Len and rescued apprentice atlas, persistent watch-gate conversation, letter choices, Personnel Office and rescue state.");
    }
    [MenuItem("Tools/Archive/Author Mother's Kitchen")]
    private static void AuthorMotherKitchen()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string vestibule="HarvestKitchenVestibule",kitchen="HarvestMotherKitchen";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        foreach(string art in new[]{"Assets/Art/MotherKitchenCharacter.png","Assets/Art/MotherKitchenInterior.png"})
        {
            var im=AssetImporter.GetAtPath(art) as TextureImporter;
            if(im==null){Debug.LogError("Kitchen art not imported: "+art);return;}
            im.textureType=TextureImporterType.Sprite;im.spriteImportMode=SpriteImportMode.Single;im.spritePixelsPerUnit=100;im.filterMode=FilterMode.Point;im.textureCompression=TextureImporterCompression.Uncompressed;im.mipmapEnabled=false;im.alphaIsTransparency=art.Contains("Character");im.SaveAndReimport();
        }
        var mother=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/MotherKitchenCharacter.png");var interior=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/MotherKitchenInterior.png");
        var brindle=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/LateStoryCharacters.png").OfType<Sprite>().FirstOrDefault(s=>s.name=="CaptainBrindle");
        var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(mother==null||interior==null||brindle==null||winch==null||beacon==null||portal==null||rest==null||font==null||outline==null){Debug.LogError("Kitchen authoring assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(vestibule),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Harvestworks - Kitchen Vestibule");
        if(!root.transform.Find("Domestic cart passage"))
        {
            var passage=NewObject("Domestic cart passage",root.transform,Vector3.zero);
            var mechanism=NewObject("Little cart and speaking tube",passage.transform,new Vector3(-61.7f,2.35f,0));var sr=Undo.AddComponent<SpriteRenderer>(mechanism);sr.sprite=winch;sr.sortingLayerName="Ground Structure";sr.sortingOrder=2;mechanism.transform.localScale=Vector3.one*(2.8f/winch.bounds.size.y);
            KitchenPrompt(passage.transform,"Cart & speaking tube","kitchen-cart",-61.7f,1.65f,font,outline,null);
            AddFreightDoor(passage.transform,portal,new Vector3(-56.7f,3.55f,0),new Vector3(-59.1f,2.8f,0),kitchen,vestibule+"to"+kitchen,kitchen+"to"+vestibule,false);SetRegionDoorRequirement(root,kitchen,KitchenVisitState.PassageItem);
            CreateLabel(passage.transform,"Kitchen passage sign",new Vector3(-56.7f,7.8f,0),"<color=#E8D99E>THE KITCHEN</color>",font,outline,3.3f,8);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        string path=P(kitchen);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        if(!roots.Any(g=>g.name=="Harvestworks - Mother's Kitchen"))
        {
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();
            var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));Undo.DestroyObjectImmediate(old);RebuildFlatChapterTerrain(ground,bounds,floor,wall,-49);
            root=NewObject("Harvestworks - Mother's Kitchen",null,Vector3.zero);Undo.AddComponent<KitchenVisitState>(root);
            var backdrop=NewObject("Original domestic kitchen panorama",root.transform,new Vector3(-68,9.2f,0));var b=Undo.AddComponent<SpriteRenderer>(backdrop);b.sprite=interior;b.sortingLayerName="Background";b.sortingOrder=20;backdrop.transform.localScale=new Vector3(38/interior.bounds.size.x,25.33f/interior.bounds.size.y,1);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),vestibule,kitchen+"to"+vestibule,vestibule+"to"+kitchen,false);
            // The main encounter does not use the EnemyBase or boss health machinery.
            NewStoryCharacter(root.transform,mother,"Mother","mother-kitchen",new Vector3(-73.6f,3.38f,0),4.8f,font,outline);
            var actor=root.transform.Find("Mother").GetComponent<PersistentConversation>();var serialized=new SerializedObject(actor);serialized.FindProperty("interactionRadius").floatValue=2.0f;serialized.ApplyModifiedProperties();
            var officer=NewObject("Brindle at kitchen",root.transform,new Vector3(-68.7f,3.1f,0));var sr=Undo.AddComponent<SpriteRenderer>(officer);sr.sprite=brindle;sr.sortingLayerName="Ground Structure";sr.sortingOrder=2;officer.transform.localScale=Vector3.one*(4.2f/brindle.bounds.size.y);
            CreateLabel(root.transform,"Kitchen title",new Vector3(-79,8.8f,0),"<color=#FFE0A8><b>THE KITCHEN</b></color>\n<size=76%>A room from another life.</size>",font,outline,4.3f,10);
            KitchenPrompt(root.transform,"Doorjamb","kitchen-doorjamb",-81.3f,1.25f,font,outline,KitchenVisitState.ReturnFlag);
            KitchenPrompt(root.transform,"Egg","kitchen-egg",-77.25f,1.35f,font,outline,KitchenVisitState.ReunionFlag);
            KitchenPrompt(root.transform,"Split-cane stool","kitchen-stool",-70.2f,1.25f,font,outline,KitchenVisitState.ReunionFlag);
            KitchenPrompt(root.transform,"Rabbit stamp","kitchen-rabbit",-65.5f,1.5f,font,outline,KitchenVisitState.ReunionFlag);
            KitchenPrompt(root.transform,"Map","kitchen-map",-60.5f,1.6f,font,outline,KitchenVisitState.ReunionFlag);
            KitchenPrompt(root.transform,"Speaking tube","kitchen-tube",-54.2f,1.6f,font,outline,KitchenVisitState.ReunionFlag);
            // Arrival recovery is provided in the vestibule so the domestic floor remains uncluttered.
            foreach(var pos in new[]{new Vector3(-78,5.8f,0),new Vector3(-66,5.8f,0),new Vector3(-53,5.8f,0)})CreateWarmLight(root.transform,pos,"Warm domestic lamp");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();
        Debug.Log("MOTHER'S KITCHEN AUTHORED: original art, cart choice gate, reunion, independent questions and return dialogue; Export Gate and red handle are future work.");
    }
    [MenuItem("Tools/Archive/Polish Mother's Kitchen Presentation")]
    private static void PolishMotherKitchenPresentation()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/HarvestMotherKitchen.unity",OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Harvestworks - Mother's Kitchen");
        var art=root.transform.Find("Original domestic kitchen panorama");var sprite=art.GetComponent<SpriteRenderer>().sprite;Undo.RecordObject(art,"Domestic background scale");art.position=new Vector3(-68,5.33f,0);art.localScale=new Vector3(38/sprite.bounds.size.x,13.6f/sprite.bounds.size.y,1);
        var title=root.transform.Find("Kitchen title");Undo.RecordObject(title,"Readable title position");title.position=new Vector3(-75.8f,8f,0);var headline=title.GetComponent<TextMeshPro>();Undo.RecordObject(headline,"Readable kitchen heading");headline.text="<color=#452F22><b>THE KITCHEN</b></color>\n<size=76%><color=#452F22>A room from another life.</color></size>";headline.fontSize=3.8f;
        var mother=root.transform.Find("Mother");var name=root.transform.Find("Mother name");var motherSprite=mother.GetComponent<SpriteRenderer>().sprite;Undo.RecordObject(mother,"Mother human scale");mother.position=new Vector3(-73.6f,2.9f,0);mother.localScale=Vector3.one*(3.9f/motherSprite.bounds.size.y);Undo.RecordObject(name,"Mother label position");name.position=new Vector3(-73.6f,5.55f,0);var nameText=name.GetComponent<TextMeshPro>();Undo.RecordObject(nameText,"Mother readable title");nameText.text="<color=#432B1D><b>MOTHER</b></color>";
        foreach(var entry in new[]{("Doorjamb","kitchen-doorjamb"),("Egg","kitchen-egg"),("Split-cane stool","kitchen-stool"),("Rabbit stamp","kitchen-rabbit"),("Map","kitchen-map"),("Speaking tube","kitchen-tube")})
        {
            var obj=root.transform.Find(entry.Item1);var sign=root.transform.Find(entry.Item1+" inspect sign");if(obj==null||sign==null)continue;
            Undo.RecordObject(sign,"Readable inspect marker");sign.position=new Vector3(sign.position.x,4.8f,0);var txt=sign.GetComponent<TextMeshPro>();Undo.RecordObject(txt,"Readable domestic labels");txt.text="<color=#392719><b>"+entry.Item1.ToUpperInvariant()+"</b></color>";txt.fontSize=2.55f;
            var marker=obj.GetComponent<KitchenQuestionLandmark>()??Undo.AddComponent<KitchenQuestionLandmark>(obj.gameObject);Undo.RecordObject(marker,"Conditional question label");marker.trackId=entry.Item2;marker.marker=sign.gameObject;EditorUtility.SetDirty(marker);
        }
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("KITCHEN PRESENTATION POLISHED: correctly scaled domestic furnishings, human silhouette and conditional high-contrast question markers.");
    }
    [MenuItem("Tools/Archive/Author Export Catch Works")]
    private static void AuthorExportCatchWorks()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string kitchen="HarvestMotherKitchen",bank="ExportCatchWorks",atlas="Assets/Art/RescueBankAtlas.png";
        string P(string n)=>"Assets/Scenes/"+n+".unity";
        var importer=AssetImporter.GetAtPath(atlas) as TextureImporter;if(importer==null){Debug.LogError("Rescue atlas missing.");return;}
        importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.SaveAndReimport();
        importer=AssetImporter.GetAtPath(atlas) as TextureImporter;var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();var oldRects=provider.GetSpriteRects();
        SpriteRect Slice(string n,Rect r){var old=oldRects.FirstOrDefault(x=>x.name==n);return new SpriteRect{name=n,rect=r,alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=old!=null?old.spriteID:GUID.Generate()};}
        var rects=new[]{Slice("FlourSling",new Rect(105,545,545,460)),Slice("FallingPancake",new Rect(900,570,510,410)),Slice("FallingDonut",new Rect(100,35,530,420)),Slice("FallingCruller",new Rect(900,20,510,460))};provider.SetSpriteRects(rects);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();importer.SaveAndReimport();
        var art=AssetDatabase.LoadAllAssetsAtPath(atlas).OfType<Sprite>().ToDictionary(s=>s.name);if(rects.Any(r=>!art.ContainsKey(r.name))){Debug.LogError("Rescue sprite slicing failed.");return;}
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png");var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");var portalArt=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/CastleDoorway.png");var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
        var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        var warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");var flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");var slime=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Syrup Slime.prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||winch==null||portalArt==null||beacon==null||portal==null||rest==null||coin==null||warrior==null||thrower==null||flyer==null||slime==null||font==null||outline==null){Debug.LogError("Export room authoring assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(kitchen),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Harvestworks - Mother's Kitchen");
        if(!root.transform.Find("Yard diversion passage"))
        {
            var passage=NewObject("Yard diversion passage",root.transform,Vector3.zero);var lever=NewObject("Actual red handle landmark",passage.transform,new Vector3(-57,2.3f,0));var r=Undo.AddComponent<SpriteRenderer>(lever);r.sprite=winch;r.sortingLayerName="Ground Structure";r.sortingOrder=2;r.color=new Color(1,.48f,.4f);lever.transform.localScale=Vector3.one*(2.5f/winch.bounds.size.y);
            KitchenPrompt(passage.transform,"Red handle","kitchen-red-handle",-57,1.5f,font,outline,KitchenVisitState.ReunionFlag);
            var prompt=passage.transform.Find("Red handle");var marker=Undo.AddComponent<KitchenQuestionLandmark>(prompt.gameObject);marker.trackId="kitchen-red-handle";marker.marker=passage.transform.Find("Red handle inspect sign").gameObject;
            AddFreightDoor(passage.transform,portal,new Vector3(-51.8f,3.55f,0),new Vector3(-53.9f,2.8f,0),bank,kitchen+"to"+bank,bank+"to"+kitchen,false);SetRegionDoorRequirement(root,bank,ExportRescueBank.DiversionItem);
            CreateLabel(passage.transform,"Yard door sign",new Vector3(-51.8f,7.4f,0),"<color=#432B1D><b>THE YARD</b></color>",font,outline,3.3f,8);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        string path=P(bank);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();
        if(!roots.Any(g=>g.name=="Export Gate - Catch Works"))
        {
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));Undo.DestroyObjectImmediate(old);RebuildFlatChapterTerrain(ground,bounds,floor,wall,32);
            root=NewObject("Export Gate - Catch Works",null,Vector3.zero);
            for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,32,33);for(int y=13;y<=33;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
            // Continuous ascent, a wide three-station catcher deck, high exit shelves and recoverable lower route.
            RailLedge(ground,floor,-77,-71,2);RailLedge(ground,floor,-69,-63,4);RailLedge(ground,floor,-61,-53,6);RailLedge(ground,floor,-50,-44,8);RailLedge(ground,floor,-41,-34,10);RailLedge(ground,floor,-32,-12,10);
            RailLedge(ground,floor,-10,-4,12);RailLedge(ground,floor,-1,5,14);RailLedge(ground,floor,8,14,16);RailLedge(ground,floor,17,23,18);RailLedge(ground,floor,26,31,20);
            RailLedge(ground,floor,-57,-50,2);RailLedge(ground,floor,-46,-39,4);RailLedge(ground,floor,-35,-29,6);RailLedge(ground,floor,-13,-7,3);RailLedge(ground,floor,0,6,4);RailLedge(ground,floor,11,17,6);RailLedge(ground,floor,21,27,8);RailLedge(ground,floor,26,31,12);RailLedge(ground,floor,26,31,16);
            RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Catch works camera bounds");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,34,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,34,0))});
            CreateHarvestBackdrop(root.transform,vista,new Vector3(-57,14.5f,0),60,39,false);CreateHarvestBackdrop(root.transform,vista,new Vector3(3,14.5f,0),60,39,true);foreach(var sr in root.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.name=="Harvestworks industrial panorama prototype"))sr.color=new Color(.53f,.60f,.78f);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),kitchen,bank+"to"+kitchen,kitchen+"to"+bank,false);
            AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Export entry recovery",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-35.2f,12.35f,0),"Catcher approach checkpoint",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(18.2f,20.35f,0),"Bank exit recovery",true,beacon,font,outline);
            CreateLabel(root.transform,"Arrival objective",new Vector3(-77.5f,7.7f,0),"<color=#F8D993><b>EXPORT GATE — CATCH WORKS</b></color>\n<size=76%>Climb to Bank I. Catch the falling soldiers.</size>",font,outline,4.3f,15);
            var equipment=NewObject("Three-lane rescue bank",root.transform,Vector3.zero);var rescue=Undo.AddComponent<ExportRescueBank>(equipment);rescue.stations=new Transform[3];rescue.dropOrigins=new Transform[3];rescue.laneLights=new SpriteRenderer[3];rescue.stationLights=new SpriteRenderer[3];rescue.laneLabels=new TextMeshPro[3];
            for(int i=0;i<3;i++)
            {
                float x=-28+i*6;var station=NewObject("Millhand station "+(i+1),equipment.transform,new Vector3(x,12.74f,0));rescue.stations[i]=station.transform;
                var winchObj=NewObject("Station chain machinery",equipment.transform,new Vector3(x,12.35f,0));var wr=Undo.AddComponent<SpriteRenderer>(winchObj);wr.sprite=winch;wr.sortingLayerName="Ground Structure";wr.sortingOrder=1;winchObj.transform.localScale=Vector3.one*(2.4f/winch.bounds.size.y);rescue.stationLights[i]=wr;
                var origin=NewObject("Falling lane "+(i+1),equipment.transform,new Vector3(x,18.7f,0));rescue.dropOrigins[i]=origin.transform;
                var arch=NewObject("Drop portal "+(i+1),equipment.transform,new Vector3(x,19.0f,0));var ar=Undo.AddComponent<SpriteRenderer>(arch);ar.sprite=portalArt;ar.sortingLayerName="Ground Structure";ar.sortingOrder=1;arch.transform.localScale=Vector3.one*(2.3f/portalArt.bounds.size.y);rescue.laneLights[i]=ar;
                rescue.laneLabels[i]=CreateLabel(equipment.transform,"Station lane sign "+i,new Vector3(x,17.25f,0),"<color=#D7E5F5><b>"+(i==0?"LEFT":i==1?"CENTRE":"RIGHT")+"</b></color>",font,outline,3.0f,5).GetComponent<TextMeshPro>();
            }
            var net=NewObject("Safe recycling net",equipment.transform,new Vector3(-22,11.25f,0));var nr=Undo.AddComponent<SpriteRenderer>(net);nr.sprite=art["FlourSling"];nr.color=new Color(.58f,.75f,.80f,.8f);nr.sortingLayerName="Ground Structure";nr.sortingOrder=0;net.transform.localScale=new Vector3(17.8f/nr.sprite.bounds.size.x,1.2f/nr.sprite.bounds.size.y,1);
            var sling=NewObject("Swinging flour sack",equipment.transform,new Vector3(-22,14.9f,0));rescue.sack=Undo.AddComponent<SpriteRenderer>(sling);rescue.sack.sprite=art["FlourSling"];rescue.sack.sortingLayerName="Ground Structure";rescue.sack.sortingOrder=3;sling.transform.localScale=Vector3.one*(4.4f/rescue.sack.sprite.bounds.size.x);
            var falling=NewObject("Falling rescued soldier",equipment.transform,new Vector3(-22,20,0));rescue.falling=Undo.AddComponent<SpriteRenderer>(falling);rescue.soldierSprites=new[]{art["FallingPancake"],art["FallingDonut"],art["FallingCruller"]};rescue.falling.sprite=rescue.soldierSprites[0];rescue.falling.sortingLayerName="Ground Structure";rescue.falling.sortingOrder=4;falling.transform.localScale=Vector3.one*(1.8f/rescue.falling.sprite.bounds.size.y);rescue.falling.enabled=false;
            rescue.completionAnchor=NewObject("Secured bank recovery anchor",equipment.transform,new Vector3(-22,12.74f,0)).transform;rescue.worldStatus=CreateLabel(equipment.transform,"Bank I instructions",new Vector3(-22,23.6f,0),"BANK I — CATCH WORKS",font,outline,4.0f,18).GetComponent<TextMeshPro>();
            CreateLabel(equipment.transform,"Brindle and Hob",new Vector3(-22,7.7f,0),"<color=#E8D99E>BRINDLE: Left roll on landing. Pass it back.</color>\n<size=76%>HOB: Whose left?   •   BRINDLE: Yours, Hob. It’s always yours.</size>",font,outline,3.35f,20);
            CreateRailEncounter(root.transform,warrior,"Export entry patrol",new Vector3(-74,4.25f,0),new Vector3(-74,4.4f,0),new Vector2(8,5),1,1.5f);
            CreateRailEncounter(root.transform,thrower,"Lower gantry lookout",new Vector3(-66,6.25f,0),new Vector3(-66,6.4f,0),new Vector2(7,5),2,1f);
            CreateRailEncounter(root.transform,flyer,"Approach scout",new Vector3(-48,15.5f,0),new Vector3(-48,10.5f,0),new Vector2(8,7),2,2f);
            CreateRailEncounter(root.transform,slime,"Lower approach crawler",new Vector3(-45,6.25f,0),new Vector3(-45,6.4f,0),new Vector2(8,5),1,1.3f);
            CreateRailEncounter(root.transform,warrior,"Upper exit patrol",new Vector3(-6.5f,14.25f,0),new Vector3(-6.5f,14.4f,0),new Vector2(7,5),1,1.5f);
            CreateRailEncounter(root.transform,thrower,"Loading balcony guard",new Vector3(11,18.25f,0),new Vector3(11,18.4f,0),new Vector2(7,5),2,1f);
            CreateRailEncounter(root.transform,slime,"Lower return crawler",new Vector3(4,6.25f,0),new Vector3(4,6.4f,0),new Vector2(8,5),1,1.3f);
            ArchiveCache(root.transform,coin,"Export lower cache","export-catch-lower-cache",new Vector3(15,8.74f,0),15);ArchiveCache(root.transform,coin,"Loading balcony cache","export-catch-balcony-cache",new Vector3(21.4f,20.74f,0),20);
            foreach(var p in new[]{new Vector3(-78,4.3f,0),new Vector3(-35.2f,14.3f,0),new Vector3(-22,18f,0),new Vector3(28.6f,24.3f,0)})CreateWarmLight(root.transform,p,"Export portal light");
            CreateLabel(root.transform,"Further banks development stop",new Vector3(29,26.4f,0),"<color=#A7FAE3>BANK I RECOVERY</color>\n<size=76%>The remaining banks lie beyond.</size>",font,outline,3.3f,11);
            EditorUtility.SetDirty(rescue);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();
        Debug.Log("EXPORT CATCH WORKS AUTHORED: red handle, first 14 rescue targets, three actual pull stations, physical sack motion, seven approach/exit encounters and a safe lower route.");
    }
    [MenuItem("Tools/Archive/Polish Export Bank Telegraphs")]
    private static void PolishExportBankTelegraphs()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/ExportCatchWorks.unity",OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Export Gate - Catch Works");var bank=root.GetComponentInChildren<ExportRescueBank>(true);Undo.RecordObject(bank,"Visible bank warning equipment");
        bank.stationLights=bank.GetComponentsInChildren<SpriteRenderer>(true).Where(r=>r.name=="Station chain machinery").OrderBy(r=>r.transform.position.x).ToArray();bank.laneLabels=bank.GetComponentsInChildren<TextMeshPro>(true).Where(l=>l.name.StartsWith("Station lane sign ")).OrderBy(l=>l.transform.position.x).ToArray();
        for(int i=0;i<3;i++)
        {
            var arch=bank.laneLights[i].transform;Undo.RecordObject(arch,"Bring portal into the playable camera");arch.position=new Vector3(arch.position.x,19.0f,0);arch.localScale=Vector3.one*(2.3f/bank.laneLights[i].sprite.bounds.size.y);
            var drop=bank.dropOrigins[i];Undo.RecordObject(drop,"Visible falling origin");drop.position=new Vector3(drop.position.x,18.7f,0);
            var label=bank.laneLabels[i].transform;Undo.RecordObject(label,"Lane readout visible below portal");label.position=new Vector3(label.position.x,17.25f,0);
        }
        var cache=root.transform.Find("Loading balcony cache");if(cache!=null){Undo.RecordObject(cache,"Land the exit cache on a real shelf");cache.position=new Vector3(21.4f,20.74f,0);}
        EditorUtility.SetDirty(bank);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("EXPORT BANK TELEGRAPHS POLISHED: visible portals, station glows, named warning and readable lane markers.");
    }
    [MenuItem("Tools/Archive/Author Export Reflection Gallery")]
    private static void AuthorExportReflectionGallery()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string first="ExportCatchWorks",second="ExportReflectionGallery",artPath="Assets/Art/ExportMirrorBackdrop.png";string P(string n)=>"Assets/Scenes/"+n+".unity";
        var im=AssetImporter.GetAtPath(artPath) as TextureImporter;if(im==null){Debug.LogError("Original mirror panorama missing.");return;}im.textureType=TextureImporterType.Sprite;im.spriteImportMode=SpriteImportMode.Single;im.spritePixelsPerUnit=100;im.filterMode=FilterMode.Point;im.textureCompression=TextureImporterCompression.Uncompressed;im.mipmapEnabled=false;im.SaveAndReimport();
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>(artPath);var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");var portalArt=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/CastleDoorway.png");var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");var atlas=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/RescueBankAtlas.png").OfType<Sprite>().ToDictionary(s=>s.name);
        var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        var warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");var flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");var slime=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Syrup Slime.prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||winch==null||portalArt==null||beacon==null||portal==null||rest==null||coin==null||warrior==null||thrower==null||flyer==null||slime==null||font==null||outline==null||atlas.Count<4){Debug.LogError("Reflection gallery assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(first),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Export Gate - Catch Works");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==second))
        {
            AddFreightDoor(root.transform,portal,new Vector3(29,23.55f,0),new Vector3(27.15f,22.8f,0),second,first+"to"+second,second+"to"+first,false);SetRegionDoorRequirement(root,second,ExportRescueBank.BankOneItem);
            var sign=root.transform.Find("Further banks development stop")?.GetComponent<TextMeshPro>();if(sign!=null){Undo.RecordObject(sign,"Bank II route sign");sign.text="<color=#C3DFFF>BANK II — REFLECTION GALLERY</color>\n<size=76%>Secure the first bank before continuing.</size>";}
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        string path=P(second);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();if(!roots.Any(g=>g.name=="Export Gate - Reflection Gallery"))
        {
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));var tile=ground.GetSprite(new Vector3Int(-64,0,0));Undo.DestroyObjectImmediate(old);RebuildFlatChapterTerrain(ground,bounds,floor,wall,32);
            root=NewObject("Export Gate - Reflection Gallery",null,Vector3.zero);
            for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,32,37);for(int y=13;y<=37;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
            // Six staggered optical stations, upper optional observatory shelves, elevated centre catcher and lower recovery route.
            RailLedge(ground,floor,-77,-71,2);RailLedge(ground,floor,-69,-63,4);RailLedge(ground,floor,-61,-55,6);RailLedge(ground,floor,-52,-46,8);RailLedge(ground,floor,-43,-37,10);RailLedge(ground,floor,-34,-28,12);RailLedge(ground,floor,-25,-19,14);
            RailLedge(ground,floor,-16,-9,12);RailLedge(ground,floor,-8,-3,14);RailLedge(ground,floor,-2,5,12);RailLedge(ground,floor,8,14,14);RailLedge(ground,floor,17,23,16);RailLedge(ground,floor,26,31,18);
            RailLedge(ground,floor,-64,-58,10);RailLedge(ground,floor,-56,-50,13);RailLedge(ground,floor,-48,-42,16);RailLedge(ground,floor,-40,-34,18);RailLedge(ground,floor,-32,-26,20);
            RailLedge(ground,floor,-57,-50,2);RailLedge(ground,floor,-46,-39,4);RailLedge(ground,floor,-35,-29,6);RailLedge(ground,floor,-24,-19,8);RailLedge(ground,floor,-14,-8,4);RailLedge(ground,floor,1,8,4);RailLedge(ground,floor,12,18,6);RailLedge(ground,floor,22,29,8);RailLedge(ground,floor,26,31,12);RailLedge(ground,floor,26,31,15);
            RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"Reflection gallery camera bounds");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,38,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,38,0))});
            CreateArchiveVista(root.transform,vista,new Vector3(-57,16.5f,0),60,43,false);CreateArchiveVista(root.transform,vista,new Vector3(3,16.5f,0),60,43,true);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),first,second+"to"+first,first+"to"+second,false);
            AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Reflection entry rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-38.5f,12.35f,0),"Optical approach rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-15.2f,14.35f,0),"Second bank approach rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(18.2f,18.35f,0),"Second bank exit recovery",true,beacon,font,outline);
            CreateLabel(root.transform,"Gallery arrival",new Vector3(-77.5f,7.8f,0),"<color=#C3DFFF><b>REFLECTION GALLERY</b></color>\n<size=76%>Only one of six images leads to the real exit.</size>",font,outline,4.4f,15);
            var gate=NewObject("Real-exit optical barrier",root.transform,new Vector3(-17.5f,19,0));gate.layer=ground.gameObject.layer;var box=Undo.AddComponent<BoxCollider2D>(gate);box.size=new Vector2(.9f,38f);
            for(int y=0;y<=37;y++){var bar=NewObject("Optical shutter segment",gate.transform,new Vector3(-17.5f,y+.5f,0));var sr=Undo.AddComponent<SpriteRenderer>(bar);sr.sprite=tile;sr.color=new Color(.42f,.66f,1f,.92f);sr.sortingLayerName="Ground Structure";sr.sortingOrder=3;bar.transform.localScale=new Vector3(.9f/tile.bounds.size.x,1/tile.bounds.size.y,1);}
            float[] xs={-74,-66,-58,-40,-30.5f,-22};float[] ys={4.74f,6.74f,8.74f,12.74f,14.74f,16.74f};
            for(int i=0;i<6;i++)
            {
                var obj=NewObject("Reflection panel "+(i+1),root.transform,new Vector3(xs[i],ys[i],0));var panel=Undo.AddComponent<ExportReflectionPanel>(obj);panel.panelId=(i+1).ToString();panel.isRealExit=i==4;panel.realGate=i==4?gate:null;
                var arch=NewObject("Optical image "+(i+1),obj.transform,new Vector3(xs[i],ys[i]+.4f,0));var sr=Undo.AddComponent<SpriteRenderer>(arch);sr.sprite=portalArt;sr.sortingLayerName="Ground Structure";sr.sortingOrder=1;arch.transform.localScale=Vector3.one*(3.6f/portalArt.bounds.size.y);panel.reflection=sr;
                panel.readout=CreateLabel(obj.transform,"Reflection readout",new Vector3(xs[i],ys[i]+4,0),"REFLECTION "+(i+1),font,outline,3.2f,11).GetComponent<TextMeshPro>();
            }
            var equipment=NewObject("Second three-lane rescue bank",root.transform,Vector3.zero);var rescue=Undo.AddComponent<ExportRescueBank>(equipment);rescue.bankItem=ExportRescueBank.BankTwoItem;rescue.prerequisiteItem=ExportReflectionPanel.RealExitItem;rescue.extraRequiredItem=ExportRescueBank.BankOneItem;rescue.abilityItem=MarginLensPickup.ItemName;rescue.lockedInstruction="Align the real reflection with the Lens.";rescue.bankName="BANK II — REFLECTIONS";rescue.laneSequence=new[]{1,0,1,2,1,0,1,2,1,0,1,2,1};rescue.warningSeconds=3.0f;rescue.fallSeconds=1.9f;rescue.sackY=18.9f;rescue.catchY=19.6f;rescue.netY=13.4f;
            var sx=new[]{-11.5f,-5.5f,.5f};var sy=new[]{14.74f,16.74f,14.74f};AuthorExportRescueEquipment(rescue,equipment.transform,sx,sy,22.7f,atlas,winch,portalArt,font,outline);
            CreateLabel(equipment.transform,"Brindle warning",new Vector3(-5.5f,9.5f,0),"<color=#E8D99E>BRINDLE: The gun’s on a swivel. Get behind it!</color>",font,outline,3.5f,18);
            // Same warning/downstroke training language, a temporary visual prototype for the swivel mechanism.
            CreateHarvestPress(root.transform,tile,-43.5f,11,"Optical swivel warning lane",.8f);
            CreateRailEncounter(root.transform,warrior,"Mirror entry patrol",new Vector3(-74,4.25f,0),new Vector3(-74,4.4f,0),new Vector2(8,5),1,1.5f);CreateRailEncounter(root.transform,thrower,"Glass gallery lookout",new Vector3(-66,6.25f,0),new Vector3(-66,6.4f,0),new Vector2(7,5),2,1f);CreateRailEncounter(root.transform,flyer,"High prism scout",new Vector3(-48,15.8f,0),new Vector3(-48,10.5f,0),new Vector2(8,7),2,2f);CreateRailEncounter(root.transform,slime,"Lower optical crawler",new Vector3(-42,6.25f,0),new Vector3(-42,6.4f,0),new Vector2(8,5),1,1.3f);CreateRailEncounter(root.transform,warrior,"Real exit patrol",new Vector3(-30.5f,14.25f,0),new Vector3(-30.5f,14.4f,0),new Vector2(7,5),1,1.4f);CreateRailEncounter(root.transform,thrower,"Second bank exit sentry",new Vector3(12,16.25f,0),new Vector3(12,16.4f,0),new Vector2(7,5),2,1f);CreateRailEncounter(root.transform,slime,"Reflector return crawler",new Vector3(22,10.25f,0),new Vector3(22,10.4f,0),new Vector2(8,5),1,1.3f);
            ArchiveCache(root.transform,coin,"Observatory shelf cache","export-reflection-upper-cache",new Vector3(-29,22.74f,0),22);ArchiveCache(root.transform,coin,"Reflection lower cache","export-reflection-lower-cache",new Vector3(15,8.74f,0),15);ArchiveCache(root.transform,coin,"Reflection balcony cache","export-reflection-balcony-cache",new Vector3(21.4f,18.74f,0),20);
            CreateLabel(root.transform,"Bank III future sign",new Vector3(29,24.5f,0),"<color=#A7FAE3>BANK II RECOVERY</color>\n<size=76%>One final bank lies beyond.</size>",font,outline,3.2f,11);foreach(var p in new[]{new Vector3(-78,4.3f,0),new Vector3(-30.5f,16.2f,0),new Vector3(-5.5f,20f,0),new Vector3(28.6f,22.3f,0)})CreateWarmLight(root.transform,p,"Optical gallery lamp");
            EditorUtility.SetDirty(rescue);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();Debug.Log("REFLECTION GALLERY AUTHORED: six actual Lens inspections, physical barrier, raised centre rescue station, thirteen additional soldiers, seven enemy encounters and 3 caches.");
    }
    [MenuItem("Tools/Archive/Author Export High Chain")]
    private static void AuthorExportHighChain()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string previous="ExportReflectionGallery",room="ExportHighChain";string P(string n)=>"Assets/Scenes/"+n+".unity";
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png");var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");var portalArt=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/CastleDoorway.png");var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");var atlas=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/RescueBankAtlas.png").OfType<Sprite>().ToDictionary(s=>s.name);
        var len=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/LateStoryCharacters.png").OfType<Sprite>().SingleOrDefault(s=>s.name=="CollectorLen");
        var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");var warrior=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/PancakeWarrior.prefab");var thrower=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Pancake Thrower.prefab");var flyer=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/Jetpack Pancake .prefab");var slime=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Syrup Slime.prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||winch==null||portalArt==null||beacon==null||len==null||portal==null||rest==null||coin==null||warrior==null||thrower==null||flyer==null||slime==null||font==null||outline==null||atlas.Count<4){Debug.LogError("High chain assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(previous),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Export Gate - Reflection Gallery");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(29,21.55f,0),new Vector3(27.15f,20.8f,0),room,previous+"to"+room,room+"to"+previous,false);SetRegionDoorRequirement(root,room,ExportRescueBank.BankTwoItem);
            var sign=root.transform.Find("Bank III future sign")?.GetComponent<TextMeshPro>();if(sign!=null){Undo.RecordObject(sign,"Bank III route sign");sign.text="<color=#C3DFFF>BANK III - HIGH CHAIN</color>\n<size=76%>Secure the second bank before continuing.</size>";}
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        string path=P(room);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();if(!roots.Any(g=>g.name=="Export Gate - High Chain"))
        {
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));var tile=ground.GetSprite(new Vector3Int(-64,0,0));Undo.DestroyObjectImmediate(old);RebuildFlatChapterTerrain(ground,bounds,floor,wall,32);
            root=NewObject("Export Gate - High Chain",null,Vector3.zero);
            for(int x=-87;x<=32;x++)ground.SetTile(new Vector3Int(x,12,0),null);RailLedge(ground,floor,-87,32,44);for(int y=13;y<=44;y++){ground.SetTile(new Vector3Int(-87,y,0),wall);ground.SetTile(new Vector3Int(32,y,0),wall);}
            // Deep low service route, staggered approach, independent lift and a genuine Second Wind receiver gap.
            RailLedge(ground,floor,-77,-71,2);RailLedge(ground,floor,-69,-63,4);RailLedge(ground,floor,-61,-55,6);RailLedge(ground,floor,-52,-46,8);RailLedge(ground,floor,-40,-34,8);
            RailLedge(ground,floor,-35,-28,21);RailLedge(ground,floor,-25,-19,23);RailLedge(ground,floor,-16,-10,25);RailLedge(ground,floor,-2,5,28);RailLedge(ground,floor,8,24,28);RailLedge(ground,floor,27,31,30);
            RailLedge(ground,floor,-64,-58,10);RailLedge(ground,floor,-56,-50,13);RailLedge(ground,floor,-48,-44,16);RailLedge(ground,floor,-57,-50,2);RailLedge(ground,floor,-46,-39,4);RailLedge(ground,floor,-32,-26,4);RailLedge(ground,floor,-22,-16,2);RailLedge(ground,floor,-12,-6,4);RailLedge(ground,floor,0,6,2);RailLedge(ground,floor,10,16,4);RailLedge(ground,floor,20,27,2);RailLedge(ground,floor,22,29,8);RailLedge(ground,floor,17,23,11);RailLedge(ground,floor,9,15,13);RailLedge(ground,floor,-1,5,11);RailLedge(ground,floor,-10,-4,9);RailLedge(ground,floor,-19,-13,11);RailLedge(ground,floor,-28,-22,9);
            RefreshSyrupCollision(ground);Undo.RecordObject(bounds,"High chain camera bounds");bounds.pathCount=1;bounds.SetPath(0,new[]{(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,-5,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(33,45,0)),(Vector2)bounds.transform.InverseTransformPoint(new Vector3(-87,45,0))});
            CreateArchiveVista(root.transform,vista,new Vector3(-57,20,0),60,50,false);CreateArchiveVista(root.transform,vista,new Vector3(3,20,0),60,50,true);foreach(var sr in root.GetComponentsInChildren<SpriteRenderer>(true))sr.color=new Color(.72f,.53f,.48f);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),previous,room+"to"+previous,previous+"to"+room,false);
            AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"High chain entry rest",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-36.5f,10.35f,0),"Lift approach recovery",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(-31.5f,23.35f,0),"High ledge recovery",true,beacon,font,outline);AddHarvestBeacon(root.transform,rest,new Vector3(23,30.35f,0),"Final bank exit rest",true,beacon,font,outline);
            NewLiftWorksMover(root.transform,tile,ground.gameObject.layer,"High chain service lift",new Vector2(-42,8.5f),new Vector2(-42,21.5f),2.2f);
            CreateHarvestBelt(root.transform,tile,8.2f,24.8f,29,-2.5f,"High chain receiver belt");
            CreateLabel(root.transform,"High chain arrival",new Vector3(-77.5f,7.8f,0),"<color=#F6D68E><b>HIGH CHAIN</b></color>\n<size=76%>Ride the service lift, then reach the elevated receiver.</size>",font,outline,4.4f,15);CreateLabel(root.transform,"High chain lift hint",new Vector3(-39,15.5f,0),"<color=#F6D68E>SERVICE LIFT</color>\n<size=76%>Jump to the moving deck at its lowest point.</size>",font,outline,3.4f,12);CreateLabel(root.transform,"High chain rising gap hint",new Vector3(-13,30.5f,0),"<color=#C3DFFF>SECOND WIND</color>\n<size=76%>Rise across the gap to the chain.</size>",font,outline,3.3f,11);
            var controlObj=NewObject("High chain control",root.transform,new Vector3(1.5f,30.74f,0));var control=Undo.AddComponent<ExportHighChainControl>(controlObj);control.belts=root.GetComponentsInChildren<ConveyorBelt>(true);
            var chain=NewObject("High chain winch",controlObj.transform,new Vector3(1.5f,30.4f,0));control.indicator=Undo.AddComponent<SpriteRenderer>(chain);control.indicator.sprite=winch;control.indicator.sortingLayerName="Ground Structure";control.indicator.sortingOrder=2;chain.transform.localScale=Vector3.one*(2.4f/winch.bounds.size.y);control.status=CreateLabel(controlObj.transform,"High chain instructions",new Vector3(1.5f,35.1f,0),"HIGH CHAIN",font,outline,3.4f,13).GetComponent<TextMeshPro>();
            var lenObj=NewObject("Len holding belt",controlObj.transform,new Vector3(-.8f,30.7f,0));var lr=Undo.AddComponent<SpriteRenderer>(lenObj);lr.sprite=len;lr.sortingLayerName="Ground Structure";lr.sortingOrder=2;lenObj.transform.localScale=Vector3.one*(3.7f/len.bounds.size.y);control.lenActor=lenObj;lenObj.SetActive(false);
            var brakeObj=NewObject("Physical receiver brake",root.transform,new Vector3(4.65f,30.65f,0));brakeObj.layer=LayerMask.NameToLayer("NPCs");var rb=Undo.AddComponent<Rigidbody2D>(brakeObj);rb.bodyType=RigidbodyType2D.Kinematic;var hit=Undo.AddComponent<BoxCollider2D>(brakeObj);hit.isTrigger=true;hit.size=new Vector2(1.2f,1.9f);var brake=Undo.AddComponent<ExportBrakeTarget>(brakeObj);brake.strikeCollider=hit;brake.control=control;control.brake=brake;
            var brakeArt=NewObject("Brake handle art",brakeObj.transform,brakeObj.transform.position);brake.indicator=Undo.AddComponent<SpriteRenderer>(brakeArt);brake.indicator.sprite=winch;brake.indicator.sortingLayerName="Ground Structure";brake.indicator.sortingOrder=3;brakeArt.transform.localScale=Vector3.one*(1.6f/winch.bounds.size.y);brake.label=CreateLabel(brakeObj.transform,"Brake warning",new Vector3(4.65f,33,0),"STRIKE BRAKE",font,outline,2.4f,5).GetComponent<TextMeshPro>();
            var equipment=NewObject("Third three-lane rescue bank",root.transform,Vector3.zero);var rescue=Undo.AddComponent<ExportRescueBank>(equipment);rescue.bankItem=ExportRescueBank.BankThreeItem;rescue.prerequisiteItem=ExportHighChainControl.ChainItem;rescue.extraRequiredItem=ExportRescueBank.BankTwoItem;rescue.abilityItem=PlayerData.SecondWindItemName;rescue.lockedInstruction="Secure the high chain and stop the belt first.";rescue.bankName="BANK III - HIGH CHAIN";rescue.laneSequence=new[]{1,2,0,1,2,1,0,2,1,0,1,2,1};rescue.warningSeconds=3;rescue.fallSeconds=1.8f;rescue.sackY=32.9f;rescue.catchY=33.6f;rescue.netY=26.8f;
            AuthorExportRescueEquipment(rescue,equipment.transform,new[]{10f,16f,22f},new[]{30.74f,30.74f,30.74f},36.7f,atlas,winch,portalArt,font,outline);
            CreateRailEncounter(root.transform,warrior,"High chain entry patrol",new Vector3(-74,4.25f,0),new Vector3(-74,4.4f,0),new Vector2(8,5),1,1.5f);CreateRailEncounter(root.transform,thrower,"High chain approach lookout",new Vector3(-66,6.25f,0),new Vector3(-66,6.4f,0),new Vector2(7,5),2,1f);CreateRailEncounter(root.transform,flyer,"Condenser scout",new Vector3(-47,15.8f,0),new Vector3(-47,13.5f,0),new Vector2(8,7),2,2f);CreateRailEncounter(root.transform,slime,"Lift approach crawler",new Vector3(-43,6.25f,0),new Vector3(-43,6.4f,0),new Vector2(8,5),1,1.3f);CreateRailEncounter(root.transform,warrior,"Upper chain patrol",new Vector3(-22,25.25f,0),new Vector3(-22,25.4f,0),new Vector2(7,5),1,1.5f);CreateRailEncounter(root.transform,thrower,"Return gantry sentry",new Vector3(20,13.25f,0),new Vector3(20,13.4f,0),new Vector2(7,5),2,1f);CreateRailEncounter(root.transform,slime,"Lower service crawler",new Vector3(13,6.25f,0),new Vector3(13,6.4f,0),new Vector2(8,5),1,1.3f);
            ArchiveCache(root.transform,coin,"High shelf cache","export-chain-upper-cache",new Vector3(-23,25.74f,0),25);ArchiveCache(root.transform,coin,"High chain lower cache","export-chain-lower-cache",new Vector3(14,15.74f,0),15);ArchiveCache(root.transform,coin,"Final bank balcony cache","export-chain-balcony-cache",new Vector3(28.7f,32.74f,0),25);
            CreateLabel(root.transform,"Final bank future sign",new Vector3(29,37,0),"<color=#A7FAE3>YARD APPROACH</color>\n<size=76%>Secure the last bank.</size>",font,outline,3.1f,11);foreach(var p in new[]{new Vector3(-78,4.3f,0),new Vector3(-31.5f,25f,0),new Vector3(1.5f,33f,0),new Vector3(28.5f,35f,0)})CreateWarmLight(root.transform,p,"High chain lamp");
            EditorUtility.SetDirty(control);EditorUtility.SetDirty(brake);EditorUtility.SetDirty(rescue);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();Debug.Log("HIGH CHAIN AUTHORED: 50-unit room, actual lift, Second Wind gap, Bell or physical sword brake, high rescue bank and 13 final soldiers.");
    }
    [MenuItem("Tools/Archive/Author Export Yard Decision")]
    private static void AuthorExportYardDecision()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string previous="ExportHighChain",room="ExportYard",court="ArchiveQuillCourt",vistaPath="Assets/Art/ExportYardBackdrop.png",actorPath="Assets/Art/ExportYardActors.png";string P(string n)=>"Assets/Scenes/"+n+".unity";
        var vi=AssetImporter.GetAtPath(vistaPath) as TextureImporter;var ai=AssetImporter.GetAtPath(actorPath) as TextureImporter;if(vi==null||ai==null){Debug.LogError("Original yard art missing or not imported.");return;}
        vi.textureType=TextureImporterType.Sprite;vi.spriteImportMode=SpriteImportMode.Single;vi.spritePixelsPerUnit=100;vi.filterMode=FilterMode.Point;vi.textureCompression=TextureImporterCompression.Uncompressed;vi.mipmapEnabled=false;vi.SaveAndReimport();
        ai.textureType=TextureImporterType.Sprite;ai.spriteImportMode=SpriteImportMode.Multiple;ai.spritePixelsPerUnit=100;ai.filterMode=FilterMode.Point;ai.textureCompression=TextureImporterCompression.Uncompressed;ai.mipmapEnabled=false;ai.alphaIsTransparency=true;ai.SaveAndReimport();ai=AssetImporter.GetAtPath(actorPath) as TextureImporter;
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(ai);provider.InitSpriteEditorDataProvider();var oldRects=provider.GetSpriteRects();SpriteRect Slice(string n,Rect r){var old=oldRects.FirstOrDefault(x=>x.name==n);return new SpriteRect{name=n,rect=r,alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=old!=null?old.spriteID:GUID.Generate()};}
        var rects=new[]{Slice("DonutKing",new Rect(56,14,742,987)),Slice("KitSoldier",new Rect(926,12,484,655))};provider.SetSpriteRects(rects);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();ai.SaveAndReimport();var actors=AssetDatabase.LoadAllAssetsAtPath(actorPath).OfType<Sprite>().ToDictionary(x=>x.name);
        var vista=AssetDatabase.LoadAssetAtPath<Sprite>(vistaPath);var mother=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/MotherKitchenCharacter.png");var captain=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/LateStoryCharacters.png").OfType<Sprite>().SingleOrDefault(s=>s.name=="CaptainBrindle");var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");var coin=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Coin-Floating.prefab");
        var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vista==null||mother==null||captain==null||winch==null||beacon==null||portal==null||rest==null||coin==null||font==null||outline==null||actors.Count!=2){Debug.LogError("Yard assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(previous),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Export Gate - High Chain");var bank=root.GetComponentInChildren<ExportRescueBank>(true);Undo.RecordObject(bank,"Original Kit rescue sprite");bank.finalKitSprite=actors["KitSoldier"];
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(29,33.55f,0),new Vector3(27.7f,32.8f,0),room,previous+"to"+room,room+"to"+previous,false);SetRegionDoorRequirement(root,room,ExportRescueBank.BankThreeItem);
            var sign=root.transform.Find("Final bank future sign")?.GetComponent<TextMeshPro>();if(sign!=null){Undo.RecordObject(sign,"Yard decision sign");sign.text="<color=#A7FAE3>THE YARD</color>\n<size=76%>Forty safe. Enter when ready.</size>";}
        }
        EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        scene=EditorSceneManager.OpenScene(P(court),OpenSceneMode.Single);root=scene.GetRootGameObjects().Single(g=>g.name=="Waffle Archive - Reading Court");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==room))
        {
            AddFreightDoor(root.transform,portal,new Vector3(-58.7f,3.55f,0),new Vector3(-61.2f,2.8f,0),room,court+"to"+room,room+"to"+court,false);SetRegionDoorRequirement(root,room,ExportRescueBank.BankThreeItem);CreateLabel(root.transform,"Yard service stair",new Vector3(-58.7f,7.4f,0),"<color=#C3DFFF>YARD SERVICE STAIR</color>\n<size=76%>All forty must be safe.</size>",font,outline,2.8f,9);
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        string path=P(room);if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
        scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();if(!roots.Any(g=>g.name=="Export Gate - Yard Decision"))
        {
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));Undo.DestroyObjectImmediate(old);RebuildFlatChapterTerrain(ground,bounds,floor,wall,-25);
            root=NewObject("Export Gate - Yard Decision",null,Vector3.zero);CreateArchiveVista(root.transform,vista,new Vector3(-55.5f,5.25f,0),63,21,false);var back=root.GetComponentInChildren<SpriteRenderer>();if(back!=null)back.color=new Color(.86f,.85f,.89f);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),previous,room+"to"+previous,previous+"to"+room,false);
            AddFreightDoor(root.transform,portal,new Vector3(-73.5f,3.55f,0),new Vector3(-71f,2.8f,0),court,room+"to"+court,court+"to"+room,false);SetRegionDoorRequirement(root,court,ExportRescueBank.BankThreeItem);CreateLabel(root.transform,"Quill service stair sign",new Vector3(-73.5f,7.9f,0),"<color=#C3DFFF>QUILL - SERVICE STAIR</color>",font,outline,3.1f,11);
            AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Yard rest",true,beacon,font,outline);CreateLabel(root.transform,"Yard arrival",new Vector3(-76,7.15f,0),"<color=#F6D68E><b>THE YARD</b></color>\n<size=76%>Forty safe. The next order is not yet signed.</size>",font,outline,3.9f,11);
            NewStoryCharacter(root.transform,mother,"Mother","yard-arrival",new Vector3(-67.5f,2.775f,0),3.9f,font,outline);NewStoryCharacter(root.transform,actors["DonutKing"],"King of Donuts","yard-joint-watch",new Vector3(-54,3.1f,0),4.3f,font,outline);
            var kit=NewObject("Kit - rescued soldier",root.transform,new Vector3(-63.5f,2.65f,0));var kr=Undo.AddComponent<SpriteRenderer>(kit);kr.sprite=actors["KitSoldier"];kr.sortingLayerName="Ground Structure";kr.sortingOrder=2;kit.transform.localScale=Vector3.one*(3.1f/kr.sprite.bounds.size.y);CreateLabel(root.transform,"Kit name",new Vector3(-63.5f,5.4f,0),"<color=#E8D99E>KIT</color>",font,outline,2.7f,6);
            var br=NewObject("Captain Brindle",root.transform,new Vector3(-59.5f,3.1f,0));var bs=Undo.AddComponent<SpriteRenderer>(br);bs.sprite=captain;bs.sortingLayerName="Ground Structure";bs.sortingOrder=2;br.transform.localScale=Vector3.one*(4.2f/captain.bounds.size.y);CreateLabel(root.transform,"Brindle name",new Vector3(-59.5f,6.6f,0),"<color=#E8D99E>BRINDLE</color>",font,outline,2.8f,8);
            var table=NewObject("Decision objects",root.transform,Vector3.zero);var decision=Undo.AddComponent<ExportYardDecision>(table);decision.stations=new Transform[3];decision.signs=new TextMeshPro[3];decision.indicators=new SpriteRenderer[3];var xs=new[]{-46.5f,-39f,-31.5f};var names=new[]{"Red handle","Watch","Whistle hook"};
            for(int i=0;i<3;i++)
            {
                var o=NewObject(names[i],table.transform,new Vector3(xs[i],2.74f,0));decision.stations[i]=o.transform;decision.signs[i]=CreateLabel(o.transform,names[i]+" sign",new Vector3(xs[i],6.15f,0),names[i],font,outline,3.0f,8).GetComponent<TextMeshPro>();
                var visual=NewObject(names[i]+" prop prototype",o.transform,new Vector3(xs[i],2.8f,0));var sr=Undo.AddComponent<SpriteRenderer>(visual);sr.sprite=i==0?winch:coin.GetComponentInChildren<SpriteRenderer>(true).sprite;sr.sortingLayerName="Ground Structure";sr.sortingOrder=2;visual.transform.localScale=Vector3.one*(2.3f/sr.sprite.bounds.size.y);decision.indicators[i]=sr;if(i==2){decision.whistleProp=visual;visual.SetActive(false);}
            }
            foreach(var pos in new[]{new Vector3(-78,4.3f,0),new Vector3(-67.5f,4.3f,0),new Vector3(-54,4.3f,0),new Vector3(-39,4.3f,0)})CreateWarmLight(root.transform,pos,"Yard lamp");
            EditorUtility.SetDirty(decision);EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;EditorBuildSettings.scenes=build.ToArray();Debug.Log("YARD DECISION AUTHORED: safe final refuge, original King and Kit, actual reciprocal earned Quill service stair, three explicit choice objects.");
    }
    [MenuItem("Tools/Archive/Author Export Endings")]
    private static void AuthorExportEndings()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string yard="ExportYard";string P(string n)=>"Assets/Scenes/"+n+".unity";
        var endings=new[]{"ExportEndingSchool","ExportEndingWatch","ExportEndingGranaries"};var items=ExportYardDecision.Items;
        var vistaA=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/WaffleArchiveBackdrop.png");var vistaB=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/PancakeDropfieldsBackdrop.png");var vistaC=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/SyrupworksBackdrop.png");var yardVista=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightDepotBackdrop.png");
        var mother=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/MotherKitchenCharacter.png");var agnes=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/AgnesBridge.png");var quill=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/ProfessorQuill.png");var winch=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/FreightControlWinch.png");var beacon=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");var actors=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/ExportYardActors.png").OfType<Sprite>().ToDictionary(x=>x.name);var rescue=AssetDatabase.LoadAllAssetsAtPath("Assets/Art/RescueBankAtlas.png").OfType<Sprite>().ToDictionary(x=>x.name);
        var portal=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RoomTransition.prefab");var rest=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
        if(vistaA==null||vistaB==null||vistaC==null||yardVista==null||mother==null||agnes==null||quill==null||winch==null||beacon==null||portal==null||rest==null||font==null||outline==null||!actors.ContainsKey("DonutKing")||rescue.Count<4){Debug.LogError("Ending assets missing.");return;}
        var scene=EditorSceneManager.OpenScene(P(yard),OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Export Gate - Yard Decision");
        if(!root.GetComponentsInChildren<RoomTransition>(true).Any(d=>d.sceneToLoad==endings[0]))
        {
            var ground=scene.GetRootGameObjects().Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=scene.GetRootGameObjects().Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));RebuildFlatChapterTerrain(ground,bounds,floor,wall,-3);
            CreateArchiveVista(root.transform,yardVista,new Vector3(-13.5f,5.25f,0),22,21,false);for(int i=0;i<3;i++){float x=-22+8*i;AddFreightDoor(root.transform,portal,new Vector3(x,3.55f,0),new Vector3(x-2.2f,2.8f,0),endings[i],yard+"to"+endings[i],endings[i]+"to"+yard,false);SetRegionDoorRequirement(root,endings[i],items[i]);CreateLabel(root.transform,"Outcome passage "+i,new Vector3(x,7.1f,0),new[]{"THE SCHOOL","THE NEXT WATCH","THE RIVER PUMPS"}[i],font,outline,2.9f,7);}
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        for(int i=0;i<endings.Length;i++)
        {
            string n=endings[i],path=P(n),rootName="Export Gate - "+new[]{"School and Gate","Next Watch","River Pumps"}[i];if(AssetDatabase.LoadAssetAtPath<SceneAsset>(path)==null&&!AssetDatabase.CopyAsset("Assets/Scenes/Castle8.unity",path))return;
            scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var roots=scene.GetRootGameObjects();if(roots.Any(g=>g.name==rootName))continue;
            var old=roots.Single(g=>g.name=="Sky Archive");var ground=roots.Single(g=>g.name=="Ground").GetComponentInChildren<Tilemap>();var bounds=roots.Single(g=>g.name=="CameraBounds").GetComponent<PolygonCollider2D>();var floor=ground.GetTile(new Vector3Int(-64,0,0));var wall=ground.GetTile(new Vector3Int(-87,3,0));Undo.DestroyObjectImmediate(old);RebuildFlatChapterTerrain(ground,bounds,floor,wall,i==0?-14:i==1?-38:-23);root=NewObject(rootName,null,Vector3.zero);
            float width=i==0?74:i==1?50:65;CreateArchiveVista(root.transform,i==0?vistaA:i==1?vistaB:vistaC,new Vector3(-87+width*.5f,5.1f,0),width,20,false);
            AddFreightDoor(root.transform,portal,new Vector3(-83.84f,3.55f,0),new Vector3(-79.2f,2.8f,0),yard,n+"to"+yard,yard+"to"+n,false);AddHarvestBeacon(root.transform,rest,new Vector3(-78,2.35f,0),"Epilogue rest",true,beacon,font,outline);
            CreateLabel(root.transform,"Epilogue arrival",new Vector3(-79,8.2f,0),"<color=#F6D68E><b>"+new[]{"BREAK THE DRIVE","GIVE ME THE WATCH","OPEN THE GRANARIES"}[i]+"</b></color>",font,outline,3.9f,14);
            if(i==0)
            {
                NewStoryCharacter(root.transform,mother,"Mother","yard-break-drive",new Vector3(-69,2.775f,0),3.9f,font,outline);KitchenPrompt(root.transform,"School teacher - slate","ending-school",-61,3.2f,font,outline,"yard-break-dialogue");NewStoryCharacter(root.transform,agnes,"Agnes","ending-agnes",new Vector3(-53,3f,0),3.8f,font,outline);
                string[] sprites={"FallingDonut","FallingPancake","FallingCruller","FallingDonut","FallingPancake"};for(int f=0;f<5;f++){float x=-46+5.5f*f;string flag="ending-family-"+(f+1);AuthorEndingAction(root.transform,items[i],flag,new[]{f==0?"ending-family-count-ready":"ending-family-"+f},"FAMILY "+(f+1),"Walk to count.","Counted.",x,rescue[sprites[f]],font,outline,true,false);}
                AuthorEndingAction(root.transform,items[i],"ending-school-complete",new[]{"ending-family-5"},"A PLACE IN THE QUEUE","E / north: finish the count.","Count complete.",-17,winch,font,outline,false,true);
            }
            else if(i==1)
            {
                NewStoryCharacter(root.transform,mother,"Mother","yard-watch-order",new Vector3(-69,2.775f,0),3.9f,font,outline);AuthorEndingAction(root.transform,items[i],"watch-order-signed",new[]{"yard-watch-dialogue"},"EXPECTED LOSSES","E / north: sign the next order.","Order signed. The drive begins again.",-60,winch,font,outline,false,false);
                NewStoryCharacter(root.transform,rescue["FallingPancake"],"Young Soldier","ending-roof",new Vector3(-51.5f,2.8f,0),3.1f,font,outline);AuthorEndingAction(root.transform,items[i],"ending-watch-complete",new[]{"ending-watch-roof"},"THE WATCH KEEPS TICKING","E / north: carry the watch.","The order is yours.",-41.5f,winch,font,outline,false,true);
            }
            else
            {
                NewStoryCharacter(root.transform,actors["DonutKing"],"King of Donuts","yard-granary-order",new Vector3(-69,3.05f,0),4.3f,font,outline);
                for(int f=0;f<3;f++){float x=-60+6*f;string flag=f==2?"granary-pumps-held":"granary-pump-"+(f+1);AuthorEndingAction(root.transform,items[i],flag,new[]{f==0?"yard-granary-dialogue":"granary-pump-"+f},"PUMP "+(f+1),"E / north: take the shift.","Shift covered.",x,winch,font,outline,false,false);}
                NewStoryCharacter(root.transform,quill,"Professor Quill","ending-quill",new Vector3(-38,2.95f,0),3.9f,font,outline);AuthorEndingAction(root.transform,items[i],"ending-granaries-complete",new[]{"ending-granary-quill"},"THREE DAYS AND A REMAINDER","E / north: keep the seed.","A remainder to plant.",-27,winch,font,outline,false,true);
            }
            foreach(var pos in new[]{new Vector3(-78,4.3f,0),new Vector3(-69,4.3f,0),new Vector3(-53,4.3f,0)})CreateWarmLight(root.transform,pos,"Epilogue lamp");EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))return;
        }
        var build=EditorBuildSettings.scenes.ToList();foreach(string n in endings){string path=P(n);int idx=build.FindIndex(s=>s.path==path);if(idx<0)build.Add(new EditorBuildSettingsScene(path,true));else build[idx].enabled=true;}EditorBuildSettings.scenes=build.ToArray();Debug.Log("EXPORT ENDINGS AUTHORED: distinct school count, watch order and granary shifts; actual exclusive doors and completion card.");
    }
    private static void AuthorEndingAction(Transform parent,string item,string flag,string[] prerequisites,string title,string ready,string done,float x,Sprite sprite,TMP_FontAsset font,Material outline,bool count,bool finale)
    {
        var o=NewObject(title,parent,new Vector3(x,2.74f,0));var a=Undo.AddComponent<ExportEndingAction>(o);a.requiredItem=item;a.recordFlag=flag;a.prerequisiteFlags=prerequisites;a.actionTitle=title;a.readyText=ready;a.doneText=done;a.countOnTouch=count;a.finale=finale;a.radius=count?1.3f:1.65f;
        var art=NewObject("Epilogue landmark",o.transform,new Vector3(x,2.75f,0));a.indicator=Undo.AddComponent<SpriteRenderer>(art);a.indicator.sprite=sprite;a.indicator.sortingLayerName="Ground Structure";a.indicator.sortingOrder=2;art.transform.localScale=Vector3.one*((count?2.8f:2.3f)/sprite.bounds.size.y);a.sign=CreateLabel(o.transform,"Epilogue action label",new Vector3(x,6.4f,0),title,font,outline,2.8f,count?5:9).GetComponent<TextMeshPro>();EditorUtility.SetDirty(a);
    }
    [MenuItem("Tools/Archive/Polish Export Yard Props")]
    private static void PolishExportYardProps()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string atlas="Assets/Art/ExportYardProps.png";var importer=AssetImporter.GetAtPath(atlas) as TextureImporter;if(importer==null){Debug.LogError("Original decision props missing.");return;}importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Multiple;importer.spritePixelsPerUnit=100;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.SaveAndReimport();importer=AssetImporter.GetAtPath(atlas) as TextureImporter;
        var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();var old=provider.GetSpriteRects();SpriteRect S(string n,Rect r){var previous=old.FirstOrDefault(x=>x.name==n);return new SpriteRect{name=n,rect=r,alignment=SpriteAlignment.Center,pivot=new Vector2(.5f,.5f),spriteID=previous!=null?previous.spriteID:GUID.Generate()};}
        var rects=new[]{S("RedHandle",new Rect(20,58,522,892)),S("PocketWatch",new Rect(640,72,400,730)),S("WhistlePost",new Rect(1220,72,275,896)),S("EmptyHookPost",new Rect(1313,72,182,896))};provider.SetSpriteRects(rects);provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)));provider.Apply();importer.SaveAndReimport();var props=AssetDatabase.LoadAllAssetsAtPath(atlas).OfType<Sprite>().ToDictionary(x=>x.name);if(rects.Any(r=>!props.ContainsKey(r.name))){Debug.LogError("Yard props not sliced.");return;}
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/ExportYard.unity",OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Export Gate - Yard Decision");var decision=root.GetComponentInChildren<ExportYardDecision>(true);string[] names={"RedHandle","PocketWatch","WhistlePost"};float[] heights={3.15f,2.80f,3.45f};
        for(int i=0;i<3;i++){var sr=decision.indicators[i];Undo.RecordObject(sr,"Original decision prop");Undo.RecordObject(sr.transform,"Fit floor mounted prop");sr.sprite=props[names[i]];sr.color=Color.white;sr.transform.localScale=Vector3.one*(heights[i]/sr.sprite.bounds.size.y);sr.transform.position=new Vector3(decision.stations[i].position.x,1f+heights[i]*.5f,0);Undo.RecordObject(decision.signs[i].transform,"Clear decision label");decision.signs[i].transform.position=new Vector3(decision.stations[i].position.x,6.7f,0);}
        if(decision.emptyHook==null){var hook=NewObject("Empty hook before Joint Watch",decision.stations[2],new Vector3(decision.stations[2].position.x,1f+heights[2]*.5f,0));var sr=Undo.AddComponent<SpriteRenderer>(hook);sr.sprite=props["EmptyHookPost"];sr.sortingLayerName="Ground Structure";sr.sortingOrder=2;hook.transform.localScale=Vector3.one*(heights[2]/sr.sprite.bounds.size.y);decision.emptyHook=hook;}
        decision.whistleProp.SetActive(false);decision.emptyHook.SetActive(true);EditorUtility.SetDirty(decision);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("YARD PROPS POLISHED: original red handle, pocket watch, actual empty hook and conditional whistle.");
    }
    [MenuItem("Tools/Archive/Polish Export High Chain Presentation")]
    private static void PolishExportHighChain()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/ExportHighChain.unity",OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name=="Export Gate - High Chain");var bank=root.GetComponentInChildren<ExportRescueBank>(true);
        foreach(var t in bank.dropOrigins){Undo.RecordObject(t,"Lower visible drop origin");t.position=new Vector3(t.position.x,35.65f,0);}
        foreach(var sr in bank.laneLights){Undo.RecordObject(sr.transform,"Lower visible portals");sr.transform.position=new Vector3(sr.transform.position.x,35.95f,0);}
        foreach(var label in bank.laneLabels){Undo.RecordObject(label.transform,"Separate warning label");label.transform.position=new Vector3(label.transform.position.x,34.65f,0);}
        var rest=root.transform.Find("Final bank exit rest");Undo.RecordObject(rest,"Separate recovery beacon from chain");rest.position=new Vector3(24.1f,30.35f,0);PrefabUtility.RecordPrefabInstancePropertyModifications(rest);
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Debug.Log("HIGH CHAIN PRESENTATION POLISHED: drop portals below camera edge, separate recovery beacon and no-timer final Kit catch.");
    }
    [MenuItem("Tools/Archive/Polish Export Exit Checkpoints")]
    private static void PolishExportExitCheckpoints()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        foreach(var spec in new[]{("ExportCatchWorks","Export Gate - Catch Works","Bank exit recovery",20.35f,"Further banks development stop"),("ExportReflectionGallery","Export Gate - Reflection Gallery","Second bank exit recovery",18.35f,"Bank III future sign")})
        {
            var scene=EditorSceneManager.OpenScene("Assets/Scenes/"+spec.Item1+".unity",OpenSceneMode.Single);var root=scene.GetRootGameObjects().Single(g=>g.name==spec.Item2);var b=root.transform.Find(spec.Item3);Undo.RecordObject(b,"Separate checkpoint from portal");b.position=new Vector3(18.2f,spec.Item4,0);PrefabUtility.RecordPrefabInstancePropertyModifications(b);
            var s=root.transform.Find(spec.Item5);if(s!=null){Undo.RecordObject(s,"Visible exit sign");s.position=new Vector3(24.8f,s.position.y,0);}
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
        }
        Debug.Log("EXPORT EXIT CHECKPOINTS POLISHED: beacons and their fixed anchors separated from actual doors on preceding shelves.");
    }
    private static void AuthorExportRescueEquipment(ExportRescueBank rescue,Transform equipment,float[] xs,float[] ys,float dropY,System.Collections.Generic.Dictionary<string,Sprite> art,Sprite winch,Sprite portalArt,TMP_FontAsset font,Material outline)
    {
        rescue.stations=new Transform[3];rescue.dropOrigins=new Transform[3];rescue.laneLights=new SpriteRenderer[3];rescue.stationLights=new SpriteRenderer[3];rescue.laneLabels=new TextMeshPro[3];
        for(int i=0;i<3;i++)
        {
            float x=xs[i],y=ys[i];rescue.stations[i]=NewObject("Millhand station "+(i+1),equipment,new Vector3(x,y,0)).transform;
            var obj=NewObject("Station chain machinery",equipment,new Vector3(x,y-.39f,0));var sr=Undo.AddComponent<SpriteRenderer>(obj);sr.sprite=winch;sr.sortingLayerName="Ground Structure";sr.sortingOrder=1;obj.transform.localScale=Vector3.one*(2.4f/winch.bounds.size.y);rescue.stationLights[i]=sr;
            rescue.dropOrigins[i]=NewObject("Falling lane "+(i+1),equipment,new Vector3(x,dropY,0)).transform;var arch=NewObject("Drop portal "+(i+1),equipment,new Vector3(x,dropY+.3f,0));var ar=Undo.AddComponent<SpriteRenderer>(arch);ar.sprite=portalArt;ar.sortingLayerName="Ground Structure";ar.sortingOrder=1;arch.transform.localScale=Vector3.one*(2.3f/portalArt.bounds.size.y);rescue.laneLights[i]=ar;
            rescue.laneLabels[i]=CreateLabel(equipment,"Station lane sign "+i,new Vector3(x,dropY-1.45f,0),"<color=#D7E5F5><b>"+(i==0?"LEFT":i==1?"CENTRE":"RIGHT")+"</b></color>",font,outline,3.0f,5).GetComponent<TextMeshPro>();
        }
        var net=NewObject("Safe recycling net",equipment,new Vector3(xs[1],rescue.netY-.25f,0));var nr=Undo.AddComponent<SpriteRenderer>(net);nr.sprite=art["FlourSling"];nr.color=new Color(.58f,.75f,.80f,.8f);nr.sortingLayerName="Ground Structure";nr.sortingOrder=0;net.transform.localScale=new Vector3((xs[2]-xs[0]+5.8f)/nr.sprite.bounds.size.x,1.2f/nr.sprite.bounds.size.y,1);
        var sling=NewObject("Swinging flour sack",equipment,new Vector3(xs[1],rescue.sackY,0));rescue.sack=Undo.AddComponent<SpriteRenderer>(sling);rescue.sack.sprite=art["FlourSling"];rescue.sack.sortingLayerName="Ground Structure";rescue.sack.sortingOrder=3;sling.transform.localScale=Vector3.one*(4.4f/rescue.sack.sprite.bounds.size.x);
        var falling=NewObject("Falling rescued soldier",equipment,new Vector3(xs[1],dropY,0));rescue.falling=Undo.AddComponent<SpriteRenderer>(falling);rescue.soldierSprites=new[]{art["FallingPancake"],art["FallingDonut"],art["FallingCruller"]};rescue.falling.sprite=rescue.soldierSprites[0];rescue.falling.sortingLayerName="Ground Structure";rescue.falling.sortingOrder=4;falling.transform.localScale=Vector3.one*(1.8f/rescue.falling.sprite.bounds.size.y);rescue.falling.enabled=false;
        rescue.completionAnchor=NewObject("Secured bank recovery anchor",equipment,new Vector3(xs[1],ys[1],0)).transform;rescue.worldStatus=CreateLabel(equipment,"Bank instructions",new Vector3(xs[1],dropY+3.2f,0),rescue.bankName,font,outline,4,18).GetComponent<TextMeshPro>();
    }
    private static void KitchenPrompt(Transform parent,string name,string track,float x,float radius,TMP_FontAsset font,Material outline,string visibleFlag)
    {
        var obj=NewObject(name,parent,new Vector3(x,2.8f,0));var conversation=Undo.AddComponent<PersistentConversation>(obj);var s=new SerializedObject(conversation);s.FindProperty("conversationId").stringValue=track;s.FindProperty("interactionRadius").floatValue=radius;s.FindProperty("requiredVisibilityFlag").stringValue=visibleFlag??string.Empty;s.ApplyModifiedProperties();
        CreateLabel(parent,name+" inspect sign",new Vector3(x,5.7f,0),"<color=#E8D99E>"+name.ToUpperInvariant()+"</color>",font,outline,2.4f,8);
    }
    private static void NewStoryCharacter(Transform parent,Sprite sprite,string name,string track,Vector3 pos,float height,TMP_FontAsset font,Material outline)
    {
        var npc=NewObject(name,parent,pos);var sr=Undo.AddComponent<SpriteRenderer>(npc);sr.sprite=sprite;sr.sortingLayerName="Ground Structure";sr.sortingOrder=2;npc.transform.localScale=Vector3.one*(height/sprite.bounds.size.y);
        var talk=Undo.AddComponent<PersistentConversation>(npc);var settings=new SerializedObject(talk);settings.FindProperty("conversationId").stringValue=track;settings.FindProperty("interactionRadius").floatValue=3.4f;settings.ApplyModifiedProperties();
        CreateLabel(parent,name+" name",pos+Vector3.up*(height*.5f+1.0f),"<color=#E8D99E>"+name.ToUpperInvariant()+"</color>",font,outline,3.6f,12);
    }
    private static void CreateArchiveVista(Transform parent,Sprite sprite,Vector3 position,float width,float height,bool flip)
    {
        var obj=NewObject("Original Waffle Archive panorama",parent,position);var sr=Undo.AddComponent<SpriteRenderer>(obj);sr.sprite=sprite;sr.color=new Color(.78f,.77f,.85f);sr.sortingLayerName="Background";sr.sortingOrder=8;sr.flipX=flip;obj.transform.localScale=new Vector3(width/sprite.bounds.size.x,height/sprite.bounds.size.y,1);
    }
    private static void ArchiveCache(Transform parent,GameObject prefab,string name,string id,Vector3 pos,int value)
    {var cache=InstantiatePrefab(prefab,parent,pos);cache.name=name;ConfigureWindspanCache(cache,id,value);}
    private static GameObject CreateArchiveGate(Transform parent,Sprite tile,float x)
    {
        var gate=NewObject("Stacker arena interlock",parent,new Vector3(x,9.1f,0));gate.layer=LayerMask.NameToLayer("Ground");var box=Undo.AddComponent<BoxCollider2D>(gate);box.size=new Vector2(.95f,16.2f);
        for(int y=1;y<=16;y++){var beam=NewObject("Archive brass shutter panel",gate.transform,new Vector3(x,y+.5f,0));var r=Undo.AddComponent<SpriteRenderer>(beam);r.sprite=tile;r.color=new Color(.72f,.53f,.35f);r.sortingLayerName="Ground Structure";beam.transform.localScale=new Vector3(.95f/tile.bounds.size.x,1/tile.bounds.size.y,1);}
        gate.SetActive(false);return gate;
    }
    private static GameObject CreateArchiveRack(Transform parent,Sprite tile,Vector3 pos)
    {
        var g=NewObject("Pullable toast rack",parent,pos);var sr=Undo.AddComponent<SpriteRenderer>(g);sr.sprite=tile;sr.sortingLayerName="Foreground";sr.sortingOrder=4;g.transform.localScale=new Vector3(1.25f/tile.bounds.size.x,.85f/tile.bounds.size.y,1);return g;
    }
    private static void CreateArchiveLensProp(Transform parent,Sprite tile,Vector3 pos)
    {
        for(int i=0;i<12;i++){float angle=2*Mathf.PI*i/12;var obj=NewObject("Bronze lens rim",parent,pos+new Vector3(Mathf.Cos(angle),Mathf.Sin(angle),0)*.62f);var sr=Undo.AddComponent<SpriteRenderer>(obj);sr.sprite=tile;sr.color=new Color(.95f,.72f,.34f);sr.sortingLayerName="Foreground";sr.sortingOrder=3;obj.transform.localScale=new Vector3(.34f/tile.bounds.size.x,.19f/tile.bounds.size.y,1);obj.transform.rotation=Quaternion.Euler(0,0,angle*Mathf.Rad2Deg+90);}
        var center=NewObject("Margin glass",parent,pos);var cr=Undo.AddComponent<SpriteRenderer>(center);cr.sprite=tile;cr.color=new Color(.56f,.86f,1f,.70f);cr.sortingLayerName="Foreground";cr.sortingOrder=2;center.transform.localScale=new Vector3(.98f/tile.bounds.size.x,.98f/tile.bounds.size.y,1);
        var handle=NewObject("Lens handle",parent,pos+new Vector3(.69f,-.69f,0));var hr=Undo.AddComponent<SpriteRenderer>(handle);hr.sprite=tile;hr.color=new Color(.81f,.55f,.23f);hr.sortingLayerName="Foreground";hr.sortingOrder=3;handle.transform.localScale=new Vector3(.28f/tile.bounds.size.x,.82f/tile.bounds.size.y,1);handle.transform.rotation=Quaternion.Euler(0,0,45);
    }

    private static GameObject NewObject(string name, Transform parent, Vector3 position)
    {
        GameObject go = new GameObject(name);
        Undo.RegisterCreatedObjectUndo(go, "Create " + name);
        if (parent != null)
            Undo.SetTransformParent(go.transform, parent, "Parent " + name);
        go.transform.position = position;
        return go;
    }

    private static GameObject InstantiatePrefab(GameObject prefab, Transform parent, Vector3 position)
    {
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        Undo.RegisterCreatedObjectUndo(instance, "Create " + prefab.name);
        instance.transform.position = position;
        PrefabUtility.RecordPrefabInstancePropertyModifications(instance.transform);
        return instance;
    }

    private static void SetDormant(GameObject target)
    {
        Undo.RecordObject(target, "Set encounter dormant");
        target.SetActive(false);
        PrefabUtility.RecordPrefabInstancePropertyModifications(target);
    }

    private static void CreateZone(Transform parent, string name, Vector3 position, Vector2 size, GameObject target)
    {
        GameObject zone = NewObject(name, parent, position);
        BoxCollider2D collider = Undo.AddComponent<BoxCollider2D>(zone);
        collider.isTrigger = true;
        collider.size = size;
        EncounterActivationZone activation = Undo.AddComponent<EncounterActivationZone>(zone);
        SerializedObject settings = new SerializedObject(activation);
        SerializedProperty targets = settings.FindProperty("encounterTargets");
        targets.arraySize = 1;
        targets.GetArrayElementAtIndex(0).objectReferenceValue = target;
        settings.ApplyModifiedProperties();
    }

    private static GameObject CreateLabel(Transform parent, string name, Vector3 position, string text,
        TMP_FontAsset font, Material material, float fontSize, float width)
    {
        GameObject label = NewObject(name, parent, position);
        TextMeshPro tmp = Undo.AddComponent<TextMeshPro>(label);
        tmp.font = font;
        tmp.fontSharedMaterial = material;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color32(230, 229, 223, 255);
        tmp.rectTransform.sizeDelta = new Vector2(width, 2f);
        MeshRenderer renderer = label.GetComponent<MeshRenderer>();
        renderer.sortingLayerName = "Foreground";
        renderer.sortingOrder = 15;
        return label;
    }
}
#endif
