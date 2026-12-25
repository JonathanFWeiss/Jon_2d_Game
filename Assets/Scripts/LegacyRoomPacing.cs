#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

/// <summary>Read-only map of legacy terrain, encounter positions, entrances and recovery space.</summary>
public static class LegacyRoomPacing
{
    private static T[] All<T>(Scene scene) where T:Component=>scene.GetRootGameObjects().SelectMany(x=>x.GetComponentsInChildren<T>(true)).Where(x=>x.gameObject.activeInHierarchy).ToArray();
    [MenuItem("Tools/Room Design/Author Crossroads Recovery Beacons")]
    private static void AuthorCrossroads(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty)){Debug.LogWarning("Exit Play Mode and save edits before authoring.");return;}
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");if(prefab==null){Debug.LogError("Checkpoint prefab missing");return;}
        var prior=SceneManager.GetActiveScene();const string path="Assets/Scenes/Castle2.unity";
        var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.IsValid()||!scene.isLoaded;
        try{
            if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            if(All<Checkpoint>(scene).Length!=0||scene.GetRootGameObjects().Any(x=>x.name=="Crossroads recovery pacing")){Debug.LogWarning("Crossroads already has authored recovery points; no duplicate changes.");return;}
            var flyer=All<RocketPack>(scene).SingleOrDefault();if(flyer==null){Debug.LogError("Expected one original aerial encounter");return;}
            var root=new GameObject("Crossroads recovery pacing");SceneManager.MoveGameObjectToScene(root,scene);
            var sites=new[]{("Western approach beacon",-75f,1f),("Junction shelf beacon",-45.4f,7f),("Eastern ledge beacon",49.9f,7f)};
            foreach(var site in sites){
                var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);obj.transform.SetParent(root.transform,true);obj.name=site.Item1;
                obj.transform.position=new Vector3(site.Item2,site.Item3+1.2f,0);
                var box=obj.GetComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(1.65f/Mathf.Abs(obj.transform.lossyScale.x),2.4f/Mathf.Abs(obj.transform.lossyScale.y));
                var settings=new SerializedObject(obj.GetComponent<Checkpoint>());settings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;settings.FindProperty("restoreHealthOnActivate").boolValue=false;SetAnchor(obj.GetComponent<Checkpoint>(),new Vector3(site.Item1=="Eastern ledge beacon"?50.25f:site.Item2,site.Item3+1.74f,0),settings);
                PrefabUtility.RecordPrefabInstancePropertyModifications(box);PrefabUtility.RecordPrefabInstancePropertyModifications(obj.transform);
            }
            // Prevent the original aerial foe from engaging before the player reaches its encounter.
            var zone=new GameObject("Crossroads aerial encounter zone");SceneManager.MoveGameObjectToScene(zone,scene);zone.transform.SetParent(root.transform,false);zone.transform.position=new Vector3(-64.5f,10.5f,0);
            var area=zone.AddComponent<BoxCollider2D>();area.isTrigger=true;area.size=new Vector2(10f,13f);
            var activation=zone.AddComponent<EncounterActivationZone>();var targets=new SerializedObject(activation);var list=targets.FindProperty("encounterTargets");list.arraySize=1;list.GetArrayElementAtIndex(0).objectReferenceValue=flyer.gameObject;targets.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("CROSSROADS PACING AUTHORED: three non-healing recovery beacons on existing clear shelves; original aerial enemy activates locally; no terrain or link changes.");
        }finally{if(opened&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
    }
    // Apply only to explicitly authored recovery beacons; leave all legacy prefab defaults intact.
    private static void SetAnchor(Checkpoint cp,Vector3 world,SerializedObject settings){
        var anchor=cp.transform.Find("Safe standing respawn");if(anchor==null){var obj=new GameObject("Safe standing respawn");SceneManager.MoveGameObjectToScene(obj,cp.gameObject.scene);anchor=obj.transform;anchor.SetParent(cp.transform,true);}
        anchor.position=world;settings.FindProperty("fixedRespawnAnchor").objectReferenceValue=anchor;settings.ApplyModifiedPropertiesWithoutUndo();
        PrefabUtility.RecordPrefabInstancePropertyModifications(cp);
    }
    [MenuItem("Tools/Room Design/Set Crossroads Safe Respawn Anchors")]
    private static void SetCrossroadsAnchors(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/Castle2.unity";var prior=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.IsValid()||!scene.isLoaded;
        try{if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            var sites=new[]{("Western approach beacon",-75f,2.74f),("Junction shelf beacon",-45.4f,8.74f),("Eastern ledge beacon",50.25f,8.74f)};
            var checkpoints=All<Checkpoint>(scene);if(sites.Any(x=>!checkpoints.Any(c=>c.name==x.Item1))){Debug.LogError("Expected authored Crossroads beacons not found");return;}
            foreach(var site in sites){var cp=checkpoints.Single(x=>x.name==site.Item1);SetAnchor(cp,new Vector3(site.Item2,site.Item3,0),new SerializedObject(cp));}
            EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("CROSSROADS SAFE ANCHORS SET: checkpoints now record centered safe standing positions, not the approach edge.");
        }finally{if(opened&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
    }
    [MenuItem("Tools/Room Design/Author Jellyworks Recovery Beacons")]
    private static void AuthorJellyworks(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");if(prefab==null)return;
        const string path="Assets/Scenes/Castle5.unity";var prior=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.IsValid()||!scene.isLoaded;
        try{if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            if(scene.GetRootGameObjects().Any(x=>x.name=="Jellyworks recovery pacing")){Debug.LogWarning("Recovery already authored");return;}
            if(All<Checkpoint>(scene).Length!=1){Debug.LogWarning("Expected original summit beacon; no changes");return;}
            var root=new GameObject("Jellyworks recovery pacing");SceneManager.MoveGameObjectToScene(root,scene);
            foreach(var site in new[]{("Jellyworks entrance beacon",-78f,1f),("Jellyworks midshaft beacon",-66.5f,37f)}){
                var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);obj.transform.SetParent(root.transform,true);obj.name=site.Item1;obj.transform.position=new Vector3(site.Item2,site.Item3+1.2f,0);
                var box=obj.GetComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(1.65f/Mathf.Abs(obj.transform.lossyScale.x),2.4f/Mathf.Abs(obj.transform.lossyScale.y));
                var settings=new SerializedObject(obj.GetComponent<Checkpoint>());settings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;settings.FindProperty("restoreHealthOnActivate").boolValue=false;SetAnchor(obj.GetComponent<Checkpoint>(),new Vector3(site.Item2,site.Item3+1.74f,0),settings);
                PrefabUtility.RecordPrefabInstancePropertyModifications(box);PrefabUtility.RecordPrefabInstancePropertyModifications(obj.transform);
            }
            EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("JELLYWORKS RECOVERY AUTHORED: two non-healing anchored beacons on existing entrance and midshaft shelves; summit and pogo geometry preserved.");
        }finally{if(opened&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
    }
    [MenuItem("Tools/Room Design/Author Outer Approach Recovery Beacon")]
    private static void AuthorOuterApproach(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");if(prefab==null)return;
        const string path="Assets/Scenes/CastleStart.unity";var prior=SceneManager.GetActiveScene();var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.IsValid()||!scene.isLoaded;
        try{if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            if(All<Checkpoint>(scene).Length!=1){Debug.LogWarning("Expected only original eastern beacon; no duplicate changes");return;}
            var standing=new Vector3(-46f,6.74f,0);
            foreach(var gauntlet in All<EnemyGauntletRoom>(scene)){
                var trigger=gauntlet.GetComponent<Collider2D>();if(trigger==null)continue;var b=trigger.bounds;Debug.Log($"Outer Approach gauntlet {gauntlet.name}: {b}");
                b.Expand(new Vector3(3,3,0));if(b.Contains(standing)){Debug.LogError("Candidate is too close to a gauntlet; no checkpoint authored.");return;}
            }
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab,scene);obj.name="Outer Approach broken stair beacon";obj.transform.position=new Vector3(-46f,6.2f,0);
            var box=obj.GetComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(1.65f/Mathf.Abs(obj.transform.lossyScale.x),2.4f/Mathf.Abs(obj.transform.lossyScale.y));
            var settings=new SerializedObject(obj.GetComponent<Checkpoint>());settings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;settings.FindProperty("restoreHealthOnActivate").boolValue=false;SetAnchor(obj.GetComponent<Checkpoint>(),standing,settings);
            PrefabUtility.RecordPrefabInstancePropertyModifications(box);PrefabUtility.RecordPrefabInstancePropertyModifications(obj.transform);
            EditorSceneManager.MarkSceneDirty(scene);if(EditorSceneManager.SaveScene(scene))Debug.Log("OUTER APPROACH RECOVERY AUTHORED: non-healing anchored beacon on existing shelf before traversal gap; original eastern checkpoint preserved.");
        }finally{if(opened&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
    }
    [MenuItem("Tools/Room Design/Inspect Legacy Room Pacing")]
    public static void Inspect(){
        if(EditorApplication.isPlayingOrWillChangePlaymode||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty)){Debug.LogWarning("Exit Play Mode and save edits before inspecting.");return;}
        var report=new StringBuilder("# Legacy room pacing inspection\n\nCoordinates are world-space approximations. Clear tile shelves are candidates, not proof of safe recovery.\n");
        var prior=SceneManager.GetActiveScene();
        try{foreach(string name in new[]{"CastleStart","Castle2","Castle5"}){
            string path="Assets/Scenes/"+name+".unity";var scene=SceneManager.GetSceneByPath(path);bool opened=!scene.IsValid()||!scene.isLoaded;
            try{if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
                report.AppendLine("\n## "+name);
                foreach(var entry in All<RoomEntryPoint>(scene))report.AppendLine($"Entry {entry.entryId} {entry.transform.position}");
                foreach(var door in All<RoomTransition>(scene))report.AppendLine($"Door {door.name} {door.transform.position}");
                foreach(var cp in All<Checkpoint>(scene))report.AppendLine($"Checkpoint {cp.name} {cp.transform.position}");
                foreach(var enemy in All<EnemyBase>(scene).OrderBy(x=>x.transform.position.x))report.AppendLine($"Enemy {enemy.name} ({enemy.GetType().Name}) {enemy.transform.position}");
                foreach(var tilemap in All<Tilemap>(scene))report.AppendLine($"Tilemap {tilemap.name} layer={LayerMask.LayerToName(tilemap.gameObject.layer)} cellbounds={tilemap.cellBounds} world={tilemap.transform.position}");
                var terrain=scene.GetRootGameObjects().SingleOrDefault(x=>x.name=="Ground")?.GetComponentInChildren<Tilemap>(true);
                if(terrain==null)continue;
                var bounds=terrain.cellBounds;var ledges=new List<(Vector3 a,Vector3 b)>();
                for(int y=bounds.yMin;y<bounds.yMax;y++){
                    int start=int.MinValue;
                    for(int x=bounds.xMin;x<=bounds.xMax;x++){
                        var c=new Vector3Int(x,y,0);bool clear=x<bounds.xMax&&terrain.HasTile(c)&&!terrain.HasTile(c+Vector3Int.up)&&!terrain.HasTile(c+2*Vector3Int.up)&&!terrain.HasTile(c+3*Vector3Int.up);
                        if(clear&&start==int.MinValue)start=x;
                        if(!clear&&start!=int.MinValue){if(x-start>=3){var a=terrain.CellToWorld(new Vector3Int(start,y+1,0));var b=terrain.CellToWorld(new Vector3Int(x,y+1,0));ledges.Add((a,b));}start=int.MinValue;}
                    }
                }
                foreach(var run in ledges.OrderBy(x=>x.a.x))report.AppendLine($"Clear ledge x={run.a.x:F1}..{run.b.x:F1} top={run.a.y:F1}");
            }finally{if(opened&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);}
        }}finally{if(prior.IsValid()&&prior.isLoaded)SceneManager.SetActiveScene(prior);}
        Directory.CreateDirectory("Docs");File.WriteAllText("Docs/LEGACY_ROOM_PACING.md",report.ToString());Debug.Log("Legacy room pacing inspection complete: Docs/LEGACY_ROOM_PACING.md");
    }
}
#endif
