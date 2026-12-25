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
using UnityEngine.Tilemaps;

/// <summary>Separate the original crossing's two overlapping ferries into
/// clear local carriers, preserving the lift, all three deck components,
/// original speeds, physical collider shapes, enemy roster and hazards.</summary>
public static class OpeningFerryCircuitAuthoring
{
    [MenuItem("Tools/Adventure QA/Polish Opening Ferry Circuit")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        const string path="Assets/Scenes/CastleStart.unity";
        string prior=SceneManager.GetActiveScene().path, backup=Path.Combine("Backups","OpeningFerryCircuit-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);File.Copy(path,Path.Combine(backup,"CastleStart.unity"),false);
        try{
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            var movers=All<MovingPlatform2D>(scene);var west=movers.Single(m=>m.name=="Moving Platform (2)");var east=movers.Single(m=>m.name=="Moving Platform");var lift=movers.Single(m=>m.name=="Moving Platform (1)");
            if(movers.Length!=3||movers.Any(m=>Mathf.Abs(m.speed-2)>.05f||m.GetComponent<Collider2D>()==null)||scene.GetRootGameObjects().Any(g=>g.name=="Central ferry transfer landing"))throw new InvalidOperationException("Original three passenger decks or expected pre-change arrangement missing.");
            var hazards=scene.GetRootGameObjects().Where(g=>g.name=="SpikeTile (6)"||g.name=="SpikeTile (7)").ToArray();
            if(hazards.Length!=2||hazards.Any(g=>Mathf.Abs(g.transform.position.y-9.93f)>.2f))throw new InvalidOperationException("Expected exact two original central spike hazards.");
            var conf=All<CinemachineConfiner2D>(scene).Single().BoundingShape2D;Physics2D.SyncTransforms();
            foreach(var p in new[]{new Vector2(23.7f,11.74f),new Vector2(27.3f,11.74f),new Vector2(17.5f,12.6f),new Vector2(21.8f,12.9f),new Vector2(29.1f,12.4f),new Vector2(35.8f,12.9f)})if(!conf.OverlapPoint(p))throw new InvalidOperationException("Proposed route would be outside local camera: "+p);
            var silver=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/SiegeTerrain/SilverTop.asset");var alt=AssetDatabase.LoadAssetAtPath<Tile>("Assets/Art/SiegeTerrain/SilverTopAlt.asset");
            var beacon=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
            var art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
            var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
            if(silver==null||alt==null||silver.sprite==null||alt.sprite==null||beacon==null||art==null||font==null||outline==null)throw new InvalidOperationException("Original art and beacon missing.");
            // New solid purpose-built transfer, preserving both old physical
            // Tilemaps and original cells. Separate routes stop short of it.
            var ground=new GameObject("Central ferry transfer landing");ground.layer=LayerMask.NameToLayer("Ground");ground.transform.position=new Vector3(25.5f,9.5f,0);
            var box=ground.AddComponent<BoxCollider2D>();box.size=new Vector2(4,1);box.isTrigger=false;
            for(int i=0;i<4;i++){var tile=new GameObject("Original silver slate "+i);tile.transform.SetParent(ground.transform,false);tile.transform.localPosition=new Vector3(-1.5f+i,0,0);var sr=tile.AddComponent<SpriteRenderer>();sr.sprite=(i%2==0?silver:alt).sprite;sr.sortingLayerName="Foreground";sr.sortingOrder=1;tile.transform.localScale=new Vector3(1/sr.sprite.bounds.size.x,1/sr.sprite.bounds.size.y,1);}
            var stops=new GameObject("Fixed ferry rail stations");
            SetRail(west,stops.transform,"WEST",new Vector2(17.5f,10f),new Vector2(20.1f,11.1f),new Vector2(21.8f,10.2f));
            SetRail(east,stops.transform,"EAST",new Vector2(29.1f,10.0f),new Vector2(32.6f,11.2f),new Vector2(35.8f,10.5f));
            // The two opposing spikes now guard the lower underside, not the
            // intermediate landing. Preserve their actual rotations/colliders.
            foreach(var spike in hazards){var p=spike.transform.position;p.y=6.0f;spike.transform.position=p;PrefabUtility.RecordPrefabInstancePropertyModifications(spike.transform);}
            var recovery=(GameObject)PrefabUtility.InstantiatePrefab(beacon,scene);recovery.name="Ferry transfer recovery";recovery.transform.position=new Vector3(25.5f,11.36f,0);var cp=recovery.GetComponent<Checkpoint>();
            var anchor=new GameObject("Safe standing anchor");anchor.transform.SetParent(recovery.transform,false);anchor.transform.position=new Vector3(25.5f,11.74f,0);
            var so=new SerializedObject(cp);so.FindProperty("minimumSpawnUpdateDistance").floatValue=0;so.FindProperty("restoreHealthOnActivate").boolValue=false;so.FindProperty("fixedRespawnAnchor").objectReferenceValue=anchor.transform;so.ApplyModifiedProperties();PrefabUtility.RecordPrefabInstancePropertyModifications(cp);
            if(!CheckpointBeaconVisual.ConfigureEditorPreview(cp,art,font,outline))throw new InvalidOperationException("Transfer beacon preview failed.");
            foreach(string n in new[]{CheckpointBeaconVisual.BeaconChildName,CheckpointBeaconVisual.LabelChildName}){var c=recovery.transform.Find(n);if(c!=null)foreach(var component in c.GetComponents<Component>())if(component!=null&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);}
            var sign=new GameObject("Transfer landing direction sign");sign.transform.position=new Vector3(25.5f,14.1f,0);
            var label=sign.AddComponent<TextMeshPro>();label.font=font;label.fontSharedMaterial=outline;label.alignment=TextAlignmentOptions.Center;label.fontSize=2.3f;label.rectTransform.sizeDelta=new Vector2(8,2.0f);label.text="<color=#F3C77A><b>TRANSFER LANDING</b></color>\n<size=85%>Wait for the eastbound ferry.</size>";label.GetComponent<MeshRenderer>().sortingLayerName="Foreground";label.GetComponent<MeshRenderer>().sortingOrder=14;
            Physics2D.SyncTransforms();var hit=Physics2D.Raycast(new Vector2(25.5f,11.74f),Vector2.down,2.2f,LayerMask.GetMask("Ground"));if(hit.collider!=box||Mathf.Abs(hit.point.y-10)>.08f)throw new InvalidOperationException("New transfer landing lacks actual ground collision.");
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Ferry circuit save failed.");
            Debug.Log("OPENING FERRY CIRCUIT AUTHORED: original vertical lift unchanged, original west/east passenger decks and speeds retained, isolated fixed rail stations, 4-unit solid safe transfer and recovery, both original lower spike hazards retained. Backup "+backup);
        }catch(Exception e){Debug.LogError("OPENING FERRY CIRCUIT FAILED: "+e+" backup="+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static void SetRail(MovingPlatform2D m,Transform parent,string name,Vector2 a,Vector2 b,Vector2 c)
    {
        Transform Stop(string n,Vector2 p){var g=new GameObject(name+" "+n);g.transform.SetParent(parent,false);g.transform.position=p;return g.transform;}
        m.waypoint1=Stop("west berth",a);m.waypoint2=Stop("raised midpoint",b);m.waypoint3=Stop("east berth",c);m.waypoint4=null;m.waypoint5=null;
        m.snapToFirstWaypointOnStart=true;m.transform.position=a;PrefabUtility.RecordPrefabInstancePropertyModifications(m);PrefabUtility.RecordPrefabInstancePropertyModifications(m.transform);
    }
    static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif
