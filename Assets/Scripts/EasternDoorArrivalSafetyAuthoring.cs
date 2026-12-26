#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Camera prewarm exposed the original east return marker only 0.71
/// units from a three-heart patrol. Keep the encounter, move its approach and
/// return landing apart on the preexisting solid floor.</summary>
public static class EasternDoorArrivalSafetyAuthoring
{
    [MenuItem("Tools/Opening Chapter/Polish Eastern Door Arrival Safety")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||
            SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        const string path="Assets/Scenes/CastleStart.unity";
        string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","EasternDoorArrivalSafety-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);File.Copy(path,Path.Combine(backup,"CastleStart.unity"),false);
        try
        {
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            var enemy=All<EnemyBase>(scene).Single(e=>e.name=="PancakeWarrior (1)");
            var zone=All<EncounterActivationZone>(scene).Single(z=>z.name=="Eastern post-arena patrol approach");
            var entry=All<RoomEntryPoint>(scene).Single(e=>e.entryId=="Castle2ToCastleStart");
            var door=All<RoomTransition>(scene).Single(d=>d.sceneToLoad=="Castle2");
            var conf=All<CinemachineConfiner2D>(scene).Single().BoundingShape2D;
            if(enemy.hp!=3||Mathf.Abs(enemy.transform.position.x-76.5f)>.1f||Mathf.Abs(entry.transform.position.x-75.79f)>.1f||!door.RequiresInteraction)
                throw new InvalidOperationException("Expected just-converted original eastern doorway and patrol.");
            Physics2D.SyncTransforms();
            var arena=All<EnemyGauntletRoom>(scene).Single(g=>Mathf.Abs(g.transform.position.x-62.33535f)<.2f).GetComponent<Collider2D>().bounds;
            float patrolX=74.6f,arrivalX=80.25f;
            foreach(float x in new[]{patrolX,arrivalX})
            {
                var floor=Physics2D.Raycast(new Vector2(x,6),Vector2.down,3,LayerMask.GetMask("Ground"));
                if(floor.collider==null||Mathf.Abs(floor.point.y-4f)>.15f||!conf.OverlapPoint(new Vector2(x,5.74f)))
                    throw new InvalidOperationException("New endpoint not on original solid camera-visible floor "+x+" hit="+floor.point+" confiner="+conf.OverlapPoint(new Vector2(x,5.74f)));
            }
            if(patrolX<=arena.max.x+.4f||arrivalX-patrolX<5.5f)throw new InvalidOperationException("Cannot guarantee a clear post-arena approach and return separation.");
            var physics=EditorJsonUtility.ToJson(door.GetComponent<Collider2D>());
            enemy.transform.position=new Vector3(patrolX,enemy.transform.position.y,0);
            zone.transform.position=new Vector3(patrolX-1.5f,zone.transform.position.y,0);
            entry.transform.position=new Vector3(arrivalX,5.74f,0);
            PrefabUtility.RecordPrefabInstancePropertyModifications(enemy.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(entry.transform);
            if(physics!=EditorJsonUtility.ToJson(door.GetComponent<Collider2D>()))throw new InvalidOperationException("Original door geometry changed.");
            EditorSceneManager.MarkSceneDirty(scene);
            if(!EditorSceneManager.SaveScene(scene))throw new IOException("Cannot save eastern approach.");
            Debug.Log("EASTERN DOOR SAFETY PASSED: unchanged three-HP enemy now at "+patrolX+", grounded return marker at "+arrivalX+", 5.65-unit separation; original arena, portal, keys and collision preserved. "+backup);
        }
        catch(Exception e){Debug.LogError("EASTERN DOOR SAFETY FAILED: "+e);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif