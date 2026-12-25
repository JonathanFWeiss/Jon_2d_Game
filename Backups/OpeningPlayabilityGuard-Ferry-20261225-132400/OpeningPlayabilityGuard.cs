#if UNITY_EDITOR
using System;
using System.Linq;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Prevent reintroducing the verified off-camera original pickups,
/// shared reference boss configuration or missing local rest in a QA build.
/// Read-only inspection of actual saved scenes; no player or save data.</summary>
public static class OpeningPlayabilityGuard
{
    [MenuItem("Tools/Adventure QA/Validate Opening Playability")]
    static void Menu()=>ValidateSaved();
    public static bool ValidateSaved()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))return false;
        var old=SceneManager.GetActiveScene();
        try
        {
            var shared=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/StackWarrior.prefab");var captain=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemies/FirstStackCaptain.prefab");
            if(shared==null||captain==null||captain==shared||shared.GetComponent<BossBase>().hp!=30||captain.GetComponent<BossBase>().hp<=0||captain.GetComponent<FirstStackCaptainRules>()==null||PrefabUtility.GetPrefabAssetType(captain)!=PrefabAssetType.Variant)throw new InvalidOperationException("Original shared boss and scene-specific captain variant are not intact.");
            Inspect("CastleStart",scene=>
            {
                var conf=All<CinemachineConfiner2D>(scene).Single().BoundingShape2D;Physics2D.SyncTransforms();
                var wall=All<WallJumpPickup>(scene).Single();var dbl=All<DoubleJumpPickup>(scene).Single();var cache=All<CoinPickup>(scene).Single(c=>c.PersistentPickupId=="castlestart-former-dash-cache-01");
                foreach(var pickup in new[]{(Component)wall,dbl,cache})if(!conf.OverlapPoint(pickup.transform.position+Vector3.up))throw new InvalidOperationException("Original movement reward is outside actual camera polygon: "+pickup.name+" at "+pickup.transform.position);
                if(cache.coinValue!=8)throw new InvalidOperationException("Original converted reserve value changed.");
            });
            Inspect("Castle3",scene=>
            {
                var gauntlet=All<EnemyGauntletRoom>(scene).Single();var so=new SerializedObject(gauntlet);
                if(so.FindProperty("completionLogKey").stringValue!="castle3-first-stack"||so.FindProperty("waves").GetArrayElementAtIndex(0).FindPropertyRelative("enemies").GetArrayElementAtIndex(0).FindPropertyRelative("enemyPrefab").objectReferenceValue!=captain||All<DashPickup>(scene).Length!=1)throw new InvalidOperationException("Actual First Stack reward/identity is stale.");
                var rest=All<Checkpoint>(scene).Single(c=>c.name=="First Stack rest before duel");Physics2D.SyncTransforms();
                if(!rest.RestoresHealth||rest.FixedRespawnAnchor==null||rest.GetComponent<Collider2D>().bounds.max.x>=gauntlet.GetComponent<Collider2D>().bounds.min.x)throw new InvalidOperationException("Missing safe rest before original arena.");
                var doors=so.FindProperty("doors");if(doors.arraySize!=2)throw new InvalidOperationException("Original gauntlet doors missing.");
                for(int i=0;i<2;i++){var gate=(GameObject)doors.GetArrayElementAtIndex(i).objectReferenceValue;var renderer=gate.GetComponent<SpriteRenderer>();var mat=renderer.sharedMaterial;
                    if(gate.GetComponent<Collider2D>()==null||mat==null||mat.shader.name!="BreakfastWar/First Stack Arena Gate"||!mat.shader.isSupported||ShaderUtil.ShaderHasError(mat.shader))throw new InvalidOperationException("Original closed arena gate visual is missing.");}
            });
            Debug.Log("OPENING PLAYABILITY GUARD PASSED: unique visible movement pickups, persistent reserve, distinct captain variant, pre-duel rest, unique Dash and original solid gate visuals.");return true;
        }
        catch(Exception e){Debug.LogError("OPENING PLAYABILITY GUARD FAILED: "+e);return false;}
        finally{if(old.IsValid()&&old.isLoaded)SceneManager.SetActiveScene(old);}
    }
    static void Inspect(string name,Action<Scene> action)
    {string path="Assets/Scenes/"+name+".unity";var scene=SceneManager.GetSceneByPath(path);bool added=!scene.IsValid()||!scene.isLoaded;try{if(added)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);action(scene);}finally{if(added&&scene.IsValid()&&scene.isLoaded)EditorSceneManager.CloseScene(scene,true);}}
    static T[] All<T>(Scene s) where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif
