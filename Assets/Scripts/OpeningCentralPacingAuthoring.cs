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

/// <summary>Stage original combat on a broad visible landing rather than on
/// the mandatory four-unit narrow shelf; add fair recovery before a long ride.
/// No original terrain, enemy species/HP, movement powers or rewards change.</summary>
public static class OpeningCentralPacingAuthoring
{
    [MenuItem("Tools/Adventure QA/Polish Opening Central Crossing")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return;
        string prior=SceneManager.GetActiveScene().path, path="Assets/Scenes/CastleStart.unity";
        string backup=Path.Combine("Backups","OpeningCentralPacing-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);File.Copy(path,Path.Combine(backup,"CastleStart.unity"),false);
        try{
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            var warrior=All<EnemyBase>(scene).Single(e=>e.name=="PancakeWarrior");
            var oldCheckpoint=All<Checkpoint>(scene).Single(c=>c.name=="Checkpoint");
            if(warrior.hp!=3||Vector2.Distance(warrior.transform.position,new Vector2(-9.53f,7.07f))>.1f||All<Checkpoint>(scene).Any(c=>c.name=="Central crossing rest")||Vector2.Distance(oldCheckpoint.transform.position,new Vector2(50.73f,3.65f))>.2f)throw new InvalidOperationException("Unexpected old shelf, patrol or checkpoint arrangement; no changes.");
            var conf=All<CinemachineConfiner2D>(scene).Single().BoundingShape2D;Physics2D.SyncTransforms();
            // Verify actual saved ground and camera, not chart approximations.
            float middle=Ground(3.15f,9,conf),combat=Ground(7.9f,9,conf),east=Ground(54.2f,4,conf);
            var beacon=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Checkpoint.prefab");
            var art=AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Resources/FieldCheckpointBeacon.png");
            var font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            var outline=AssetDatabase.LoadAssetAtPath<Material>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");
            if(beacon==null||art==null||font==null||outline==null)throw new InvalidOperationException("Missing original beacon presentation.");
            // Keep the same three-HP pancake, but give the player a full
            // platform to face it and time actual strikes. It activates locally.
            warrior.transform.position=new Vector3(7.9f,combat+1.5f,0);
            warrior.startFacingRight=false;PrefabUtility.RecordPrefabInstancePropertyModifications(warrior);PrefabUtility.RecordPrefabInstancePropertyModifications(warrior.transform);
            warrior.gameObject.SetActive(false);PrefabUtility.RecordPrefabInstancePropertyModifications(warrior.gameObject);
            var zone=new GameObject("Central parapet patrol approach");zone.transform.position=new Vector3(5.2f,11.0f,0);
            var box=zone.AddComponent<BoxCollider2D>();box.isTrigger=true;box.size=new Vector2(2.8f,4.0f);
            var activation=zone.AddComponent<EncounterActivationZone>();var a=new SerializedObject(activation);
            a.FindProperty("encounterTargets").arraySize=1;a.FindProperty("encounterTargets").GetArrayElementAtIndex(0).objectReferenceValue=warrior.gameObject;a.ApplyModifiedProperties();
            var rest=(GameObject)PrefabUtility.InstantiatePrefab(beacon,scene);rest.name="Central crossing rest";
            ConfigureRest(rest.GetComponent<Checkpoint>(),new Vector2(3.15f,middle+1.36f),new Vector2(3.15f,middle+1.74f),true,art,font,outline);
            // Original eastern checkpoint was on a narrow descent and had no
            // fixed anchor. Reuse the same prefab identity on safe broad floor.
            oldCheckpoint.name="Eastern crossing recovery";
            ConfigureRest(oldCheckpoint,new Vector2(54.2f,east+1.36f),new Vector2(54.2f,east+1.74f),false,art,font,outline);
            var hint=new GameObject("Central crossing sword sign");hint.transform.position=new Vector3(4.2f,13.5f,0);
            var t=hint.AddComponent<TextMeshPro>();t.font=font;t.fontSharedMaterial=outline;t.alignment=TextAlignmentOptions.Center;t.fontSize=2.5f;t.rectTransform.sizeDelta=new Vector2(10,2.25f);
            t.text="<color=#F3C77A><b>HOLD THE PARAPET</b></color>\n<size=82%>Strike when the patrol approaches.</size>";
            t.GetComponent<MeshRenderer>().sortingLayerName="Foreground";t.GetComponent<MeshRenderer>().sortingOrder=14;
            EditorSceneManager.MarkSceneDirty(scene);if(!EditorSceneManager.SaveScene(scene))throw new IOException("Central crossing save failed");
            Debug.Log("OPENING CENTRAL PACING AUTHORED: same 3-HP warrior moved to real broad shelf; local encounter; new fixed mid-rest; original eastern beacon reused on broad floor; no terrain change. Backup "+backup);
        }catch(Exception e){Debug.LogError("OPENING CENTRAL PACING FAILED: "+e+" backup "+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!SceneManager.GetActiveScene().isDirty&&SceneManager.GetActiveScene().path!=prior)EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static float Ground(float x,float y,Collider2D conf)
    {
        var h=Physics2D.Raycast(new Vector2(x,y+1.65f),Vector2.down,2.2f,LayerMask.GetMask("Ground"));
        if(h.collider==null||Mathf.Abs(h.point.y-y)>.66f||!conf.OverlapPoint(new Vector2(x,h.point.y+1.74f)))throw new InvalidOperationException("Expected visible upper surface at "+x+","+y+"; ray "+h.point); Debug.Log("Actual shelf floor at "+h.point);return h.point.y;
    }
    static void ConfigureRest(Checkpoint cp,Vector2 position,Vector2 stand,bool healing,Sprite art,TMP_FontAsset font,Material outline)
    {
        cp.transform.position=position;PrefabUtility.RecordPrefabInstancePropertyModifications(cp.transform);
        var anchor=new GameObject("Safe standing anchor");anchor.transform.SetParent(cp.transform,false);anchor.transform.position=stand;
        var settings=new SerializedObject(cp);settings.FindProperty("minimumSpawnUpdateDistance").floatValue=0;settings.FindProperty("restoreHealthOnActivate").boolValue=healing;settings.FindProperty("fixedRespawnAnchor").objectReferenceValue=anchor.transform;settings.ApplyModifiedProperties();
        PrefabUtility.RecordPrefabInstancePropertyModifications(cp);
        if(!CheckpointBeaconVisual.ConfigureEditorPreview(cp,art,font,outline))throw new InvalidOperationException("Beacon preview failed "+cp.name);
        foreach(string n in new[]{CheckpointBeaconVisual.BeaconChildName,CheckpointBeaconVisual.LabelChildName}){var c=cp.transform.Find(n);if(c!=null)foreach(var component in c.GetComponents<Component>())if(component!=null&&PrefabUtility.IsPartOfPrefabInstance(component))PrefabUtility.RecordPrefabInstancePropertyModifications(component);}
    }
    static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif
