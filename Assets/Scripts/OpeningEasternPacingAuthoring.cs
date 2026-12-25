#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Keep the original eastern ordinary warrior, but let the player
/// land from the three physical ferry rides before fighting on broad ground.</summary>
public static class OpeningEasternPacingAuthoring
{
    [MenuItem("Tools/Adventure QA/Polish Opening Eastern Landing")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/CastleStart.unity";string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","OpeningEasternPacing-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);File.Copy(path,Path.Combine(backup,"CastleStart.unity"),false);
        try{
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var enemy=All<EnemyBase>(scene).Single(e=>e.name=="PancakeWarrior (1)");var rest=All<Checkpoint>(scene).Single(c=>c.name=="Eastern crossing recovery");
            if(enemy.hp!=3||Vector2.Distance(enemy.transform.position,new Vector2(46.94785f,6.94315f))>.1f||rest.RestoresHealth||rest.FixedRespawnAnchor==null)throw new InvalidOperationException("Unexpected original eastern landing or recovery configuration.");
            var gauntlet=All<EnemyGauntletRoom>(scene).Single(g=>Mathf.Abs(g.transform.position.x-62.33535f)<.2f);Physics2D.SyncTransforms();
            var arena=gauntlet.GetComponent<Collider2D>().bounds;var conf=All<CinemachineConfiner2D>(scene).Single().BoundingShape2D;
            var floor=Physics2D.Raycast(new Vector2(76.5f,6),Vector2.down,3,LayerMask.GetMask("Ground"));
            if(floor.collider==null||Mathf.Abs(floor.point.y-4)>.15f||!conf.OverlapPoint(new Vector2(76.5f,5.74f))||rest.GetComponent<Collider2D>().bounds.max.x>=arena.min.x||73.4f<=arena.max.x)throw new InvalidOperationException("Expected clear broad post-arena patrol and separate pre-arena rest. arena="+arena+" floor="+floor.point);
            enemy.transform.position=new Vector3(76.5f,5.5f,0);enemy.startFacingRight=false;enemy.gameObject.SetActive(false);
            PrefabUtility.RecordPrefabInstancePropertyModifications(enemy);PrefabUtility.RecordPrefabInstancePropertyModifications(enemy.transform);PrefabUtility.RecordPrefabInstancePropertyModifications(enemy.gameObject);
            var zone=new GameObject("Eastern post-arena patrol approach");zone.transform.position=new Vector3(75f,5.75f,0);var box=zone.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(3.2f,4.0f);
            var activation=zone.AddComponent<EncounterActivationZone>();var a=new SerializedObject(activation);a.FindProperty("encounterTargets").arraySize=1;a.FindProperty("encounterTargets").GetArrayElementAtIndex(0).objectReferenceValue=enemy.gameObject;a.ApplyModifiedProperties();
            var settings=new SerializedObject(rest);settings.FindProperty("restoreHealthOnActivate").boolValue=true;settings.ApplyModifiedProperties();PrefabUtility.RecordPrefabInstancePropertyModifications(rest);
            var art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
            if(!CheckpointBeaconVisual.ConfigureEditorPreview(rest,art,font,outline))throw new InvalidOperationException("Eastern recovery rest preview failed.");
            foreach(string n in new[]{CheckpointBeaconVisual.BeaconChildName,CheckpointBeaconVisual.LabelChildName}){var c=rest.transform.Find(n);if(c!=null)foreach(var component in c.GetComponents<Component>())if(component!=null&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);}
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Eastern landing save failed.");
            Debug.Log("OPENING EASTERN PACING AUTHORED: same original three-HP warrior relocated to broad post-arena corridor, local activation; original eastern fixed checkpoint heals before actual gauntlet. No old terrain or encounter rewards changed. Backup "+backup);
        }catch(Exception e){Debug.LogError("OPENING EASTERN PACING FAILED: "+e+" backup="+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    [MenuItem("Tools/Adventure QA/Polish Eastern Rest Visibility")]
    static void ShowRest()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/CastleStart.unity";string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","EasternRestVisibility-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);File.Copy(path,Path.Combine(backup,"CastleStart.unity"),false);
        try{
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);var rest=All<Checkpoint>(scene).Single(c=>c.name=="Eastern crossing recovery");var marker=rest.GetComponent<SpriteRenderer>();
            if(!rest.RestoresHealth||rest.FixedRespawnAnchor==null||!rest.GetComponent<Collider2D>().enabled||marker==null||marker.enabled)throw new InvalidOperationException("Expected original hidden marker with now-valid healing trigger.");
            marker.enabled=true;marker.sprite=null;PrefabUtility.RecordPrefabInstancePropertyModifications(marker);
            var art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
            if(!CheckpointBeaconVisual.ConfigureEditorPreview(rest,art,font,outline)||rest.transform.Find(CheckpointBeaconVisual.BeaconChildName)==null||!rest.transform.Find(CheckpointBeaconVisual.BeaconChildName).GetComponent<SpriteRenderer>().enabled)throw new InvalidOperationException("Visible beacon preview failed.");
            foreach(string n in new[]{CheckpointBeaconVisual.BeaconChildName,CheckpointBeaconVisual.LabelChildName}){var c=rest.transform.Find(n);if(c!=null)foreach(var component in c.GetComponents<Component>())if(component!=null&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);}
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Eastern beacon visibility save failed.");
            Debug.Log("EASTERN REST VISIBILITY AUTHORED: original root visibility marker enabled only; no old star, actual REST child preview; trigger and anchor untouched. "+backup);
        }catch(Exception e){Debug.LogError("EASTERN REST VISIBILITY FAILED: "+e);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif
