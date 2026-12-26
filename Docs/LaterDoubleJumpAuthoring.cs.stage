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

/// <summary>Relocate the existing unique Double Jump chest and teaching sign
/// to the Yeast Starter Vault after the Sourdough Keeper; don't reset old saves.</summary>
public static class LaterDoubleJumpAuthoring
{
    public const string Vault="YeastStarterVault";
    public const string RewardObject="Keeper's rising-dough harness";
    public static readonly Vector3 RewardPosition=new Vector3(-6.5f,1.7f,0);
    [MenuItem("Tools/Opening Chapter/Author Later Double Jump Reward")]
    static void Apply()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||
            SceneManager.sceneCount!=1||SceneManager.GetActiveScene().isDirty)return;
        const string opening="Assets/Scenes/CastleStart.unity",vault="Assets/Scenes/YeastStarterVault.unity";
        string prior=SceneManager.GetActiveScene().path,backup=Path.Combine("Backups","LaterDoubleJump-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"));
        Directory.CreateDirectory(backup);File.Copy(opening,Path.Combine(backup,"CastleStart.unity"),false);File.Copy(vault,Path.Combine(backup,"YeastStarterVault.unity"),false);
        try
        {
            var targetScene=EditorSceneManager.OpenScene(vault,OpenSceneMode.Single);
            var boss=All<SourdoughKeeper>(targetScene).Single();
            var conf=All<CinemachineConfiner2D>(targetScene).Single().BoundingShape2D;
            Physics2D.SyncTransforms();
            var floor=Physics2D.Raycast(new Vector2(RewardPosition.x,2.2f),Vector2.down,2f,LayerMask.GetMask("Ground"));
            if(All<DoubleJumpPickup>(targetScene).Length!=0||boss.rightLimit>=RewardPosition.x||
                floor.collider==null||Mathf.Abs(floor.point.y-1f)>.1f||!conf.OverlapPoint(RewardPosition+Vector3.up))
                throw new InvalidOperationException("Expected safe, grounded, camera-visible post-Keeper reward site.");
            var start=EditorSceneManager.OpenScene(opening,OpenSceneMode.Single);
            var pickup=All<DoubleJumpPickup>(start).Single();
            var firstWall=All<WallJumpPickup>(start).Single();
            if(Vector2.Distance(pickup.transform.position,new Vector2(-32,8.7f))>.08f||
                pickup.transform.parent!=null||firstWall==null)
                throw new InvalidOperationException("Unexpected original movement pickup configuration.");
            var sign=All<TextMeshPro>(start).Single(t=>t.name=="Double jump teaching sign");
            targetScene=EditorSceneManager.OpenScene(vault,OpenSceneMode.Additive);
            SceneManager.MoveGameObjectToScene(pickup.gameObject,targetScene);
            pickup.gameObject.name=RewardObject;pickup.transform.position=RewardPosition;
            var so=new SerializedObject(pickup);
            so.FindProperty("requiredInventoryItem").stringValue=SourdoughKeeper.PassageItem;
            so.ApplyModifiedPropertiesWithoutUndo();PrefabUtility.RecordPrefabInstancePropertyModifications(pickup);
            PrefabUtility.RecordPrefabInstancePropertyModifications(pickup.transform);
            PrefabUtility.RecordPrefabInstancePropertyModifications(pickup.gameObject);
            sign.transform.SetParent(null,true);SceneManager.MoveGameObjectToScene(sign.gameObject,targetScene);
            sign.transform.position=new Vector3(-6.5f,5.15f,0);
            sign.text="<color=#F3C77A><b>DOUBLE JUMP</b></color>\n<size=80%>Defeat the Keeper. Jump again in the air.</size>";
            // Existing Wall Jump teaching and old optional cache remain intact.
            EditorSceneManager.MarkSceneDirty(start);EditorSceneManager.MarkSceneDirty(targetScene);
            if(All<DoubleJumpPickup>(start).Length!=0||All<DoubleJumpPickup>(targetScene).Single()!=pickup||
                pickup.RequiredInventoryItem!=SourdoughKeeper.PassageItem)throw new InvalidOperationException("Unique reward was not moved correctly.");
            if(!EditorSceneManager.SaveScene(start)||!EditorSceneManager.SaveScene(targetScene))throw new IOException("Failed to save relocated unique reward.");
            Debug.Log("LATER DOUBLE JUMP AUTHORED: original chest and teaching sign moved from CastleStart to post-Keeper floor at "+RewardPosition+"; unique ID retained, requires "+SourdoughKeeper.PassageItem+". Backup "+backup);
        }
        catch(Exception e){Debug.LogError("LATER DOUBLE JUMP AUTHORING FAILED: "+e+" backup "+backup);}
        finally{if(!string.IsNullOrEmpty(prior)&&!Enumerable.Range(0,SceneManager.sceneCount).Any(i=>SceneManager.GetSceneAt(i).isDirty))EditorSceneManager.OpenScene(prior,OpenSceneMode.Single);}
    }
    static T[] All<T>(Scene s)where T:Component=>s.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<T>(true)).ToArray();
}
#endif