#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Two mirrored architectural panels, with original artwork and
/// source collision, route, NPC and title objects left untouched.</summary>
public static class GarrisonRefugeBackdropAuthoring
{
    const string Room = "Assets/Scenes/Castle6.unity";
    const string Art = "Assets/Art/GarrisonRefugeBackdrop.png";
    const string Name = "Original Garrison refuge panorama";
    [MenuItem("Tools/Adventure QA/Author Original Garrison Refuge Panorama")]
    static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            Enumerable.Range(0, SceneManager.sceneCount).Any(i => SceneManager.GetSceneAt(i).isDirty)) return;
        var importer = AssetImporter.GetAtPath(Art) as TextureImporter;
        if (importer == null) { Debug.LogError("Missing original Garrison panorama."); return; }
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art);
        if (sprite == null || sprite.bounds.size.x <= 0 || sprite.bounds.size.y <= 0)
        { Debug.LogError("Original Garrison panorama is not a valid sprite."); return; }
        var previous = SceneManager.GetActiveScene().path;
        var scene = EditorSceneManager.OpenScene(Room, OpenSceneMode.Single);
        Undo.IncrementCurrentGroup(); int undo = Undo.GetCurrentGroup();
        Undo.SetCurrentGroupName("Original warm Garrison refuge panorama"); bool saved = false;
        try
        {
            var bounds = scene.GetRootGameObjects().Single(r => r.name == "CameraBounds").GetComponent<PolygonCollider2D>().bounds;
            if (Mathf.Abs(bounds.min.x + 87f) > .05f || Mathf.Abs(bounds.max.x - 31f) > .05f ||
                Mathf.Abs(bounds.min.y + 3f) > .05f || Mathf.Abs(bounds.max.y - 13f) > .05f)
                throw new InvalidOperationException("Unexpected Garrison camera bounds; reassess art coverage.");
            var legacy = scene.GetRootGameObjects().Single(r => r.name == "CaveBackground");
            var legacyRenderers = legacy.GetComponentsInChildren<SpriteRenderer>(true);
            if (legacyRenderers.Length == 0) throw new InvalidOperationException("Missing legacy cave renderers.");
            if (legacy.GetComponentsInChildren<Collider2D>(true).Length != 0)
                throw new InvalidOperationException("Unexpected physics in legacy backdrop; inspect before hiding renderers.");
            var backup = Path.Combine("Backups", "GarrisonRefugePanorama-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"));
            Directory.CreateDirectory(backup); File.Copy(Room, Path.Combine(backup, "Castle6.unity"), false);
            var root = scene.GetRootGameObjects().SingleOrDefault(r => r.name == Name);
            if (root != null) throw new InvalidOperationException("Panorama already present; no duplicate allowed.");
            root = new GameObject(Name); Undo.RegisterCreatedObjectUndo(root, "Add original warm refuge artwork");
            float left = bounds.min.x - 2f, width = (bounds.size.x + 4f) * .5f;
            float height = width * sprite.bounds.size.y / sprite.bounds.size.x;
            float centerY = 2f + height * .115f; // painted floor at ~61.5% from top
            for (int i = 0; i < 2; i++)
            {
                var panel = new GameObject(i == 0 ? "West stone hall" : "East mirrored stone hall");
                Undo.RegisterCreatedObjectUndo(panel, "Add contiguous panorama panel");
                panel.transform.SetParent(root.transform, false);
                panel.transform.position = new Vector3(left + (i + .5f) * width, centerY, 0);
                panel.transform.localScale = new Vector3(width / sprite.bounds.size.x, height / sprite.bounds.size.y, 1);
                var renderer = Undo.AddComponent<SpriteRenderer>(panel);
                renderer.sprite = sprite; renderer.sortingLayerName = "Background"; renderer.sortingOrder = 8;
                renderer.flipX = i == 1; renderer.color = new Color(.70f, .73f, .78f);
            }
            foreach (var renderer in legacyRenderers)
            {
                Undo.RecordObject(renderer, "Hide obsolete cave visual only");
                renderer.enabled = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
            }
            if (root.GetComponentsInChildren<Collider2D>(true).Length != 0 ||
                root.GetComponentsInChildren<SpriteRenderer>().Length != 2)
                throw new InvalidOperationException("Original panorama must be visual only.");
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new IOException("Cannot save Garrison refuge.");
            saved = true; Undo.CollapseUndoOperations(undo);
            Debug.Log("GARRISON REFUGE PANORAMA PASSED: two original mirrored panels; no new physics. Backup " + backup);
        }
        catch (Exception e)
        {
            if (!saved) Undo.RevertAllDownToGroup(undo);
            Debug.LogError("GARRISON REFUGE PANORAMA FAILED: "+e);
        }
        finally
        {
            if (!string.IsNullOrEmpty(previous) && SceneManager.GetActiveScene().path != previous &&
                !SceneManager.GetActiveScene().isDirty) EditorSceneManager.OpenScene(previous, OpenSceneMode.Single);
        }
    }
}
#endif
